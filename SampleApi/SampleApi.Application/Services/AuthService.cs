using SampleApi.Application.DTOs;
using SampleApi.Application.Interfaces.Repositories;
using SampleApi.Application.Interfaces.Services;
using SampleApi.Application.Results;
using SampleApi.Domain.Entities.Identity;

namespace SampleApi.Application.Services;

public class AuthService : IAuthService
{
    private const int RefreshTokenDays = 7;

    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IActionTokenRepository _actionTokenRepository;
    private readonly ITokenService _tokenService;
    private readonly IPasswordHasher _passwordHasher;

    public AuthService(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        IActionTokenRepository actionTokenRepository,
        ITokenService tokenService,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _actionTokenRepository = actionTokenRepository;
        _tokenService = tokenService;
        _passwordHasher = passwordHasher;
    }

    public async Task<ServiceResult<AuthTokensDto>> LoginAsync(LoginRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Username) || string.IsNullOrWhiteSpace(dto.Password))
            return ServiceResult<AuthTokensDto>.Fail("Username and password are required.");

        var user = await _userRepository.GetByUsernameAsync(dto.Username);
        if (user is null || string.IsNullOrWhiteSpace(user.PasswordHash))
            return ServiceResult<AuthTokensDto>.Fail("Invalid credentials.");

        var isPasswordValid = _passwordHasher.VerifyPassword(dto.Password, user.PasswordHash);
        if (!isPasswordValid)
            return ServiceResult<AuthTokensDto>.Fail("Invalid credentials.");

        var now = DateTimeOffset.UtcNow;
        var tokens = await IssueTokenPairAsync(user.Id, user.Username, now);

        return ServiceResult<AuthTokensDto>.Ok(tokens);
    }

    public async Task<ServiceResult<AuthTokensDto>> RefreshAsync(RefreshTokenRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.RefreshToken))
            return ServiceResult<AuthTokensDto>.Fail("Refresh token is required.");

        var now = DateTimeOffset.UtcNow;
        var tokenHash = _tokenService.HashToken(dto.RefreshToken);
        var existing = await _refreshTokenRepository.GetByHashAsync(tokenHash);

        if (existing is null)
            return ServiceResult<AuthTokensDto>.Fail("Invalid refresh token.");

        // Reuse detection: if an already-revoked/rotated token is replayed, revoke all active refresh tokens for that user.
        if (existing.IsRevoked)
        {
            await _refreshTokenRepository.RevokeAllForUserAsync(existing.UserId, now);
            return ServiceResult<AuthTokensDto>.Fail("Refresh token reuse detected. Session revoked.");
        }

        if (existing.IsExpired(now))
        {
            await _refreshTokenRepository.RevokeByHashAsync(tokenHash, now);
            return ServiceResult<AuthTokensDto>.Fail("Refresh token has expired.");
        }

        var user = await _userRepository.GetByIdAsync(existing.UserId);
        if (user is null)
            return ServiceResult<AuthTokensDto>.Fail("User not found.");

        var newTokens = await IssueTokenPairAsync(user.Id, user.Username, now);
        var newRefreshHash = _tokenService.HashToken(newTokens.RefreshToken);

        await _refreshTokenRepository.MarkRotatedAsync(tokenHash, now, newRefreshHash);

        return ServiceResult<AuthTokensDto>.Ok(newTokens);
    }

    public async Task<ServiceResult<bool>> LogoutAsync(string refreshToken)
    {
        if (string.IsNullOrWhiteSpace(refreshToken))
            return ServiceResult<bool>.Fail("Refresh token is required.");

        var tokenHash = _tokenService.HashToken(refreshToken);
        await _refreshTokenRepository.RevokeByHashAsync(tokenHash, DateTimeOffset.UtcNow);

        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<ActionTokenIssuedDto>> IssueActionTokenAsync(int userId, IssueActionTokenRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.Purpose))
            return ServiceResult<ActionTokenIssuedDto>.Fail("Action purpose is required.");

        var ttlMinutes = Math.Clamp(dto.ExpiresInMinutes, 1, 60);
        var now = DateTimeOffset.UtcNow;
        var expiresAt = now.AddMinutes(ttlMinutes);

        var rawActionToken = _tokenService.GenerateOpaqueToken();
        var tokenHash = _tokenService.HashToken(rawActionToken);

        await _actionTokenRepository.CreateAsync(userId, tokenHash, dto.Purpose, expiresAt, now);

        return ServiceResult<ActionTokenIssuedDto>.Ok(
            new ActionTokenIssuedDto(rawActionToken, dto.Purpose, expiresAt));
    }

    public async Task<ServiceResult<bool>> ConsumeActionTokenAsync(int userId, ConsumeActionTokenRequestDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.ActionToken) || string.IsNullOrWhiteSpace(dto.Purpose))
            return ServiceResult<bool>.Fail("Action token and purpose are required.");

        var tokenHash = _tokenService.HashToken(dto.ActionToken);
        var consumed = await _actionTokenRepository.ConsumeAsync(userId, tokenHash, dto.Purpose, DateTimeOffset.UtcNow);

        if (!consumed)
            return ServiceResult<bool>.Fail("Action token is invalid, expired, or already used.");

        return ServiceResult<bool>.Ok(true);
    }

    private async Task<AuthTokensDto> IssueTokenPairAsync(int userId, string username, DateTimeOffset now)
    {
        var access = _tokenService.GenerateAccessToken(userId, username);
        var rawRefreshToken = _tokenService.GenerateOpaqueToken();
        var refreshHash = _tokenService.HashToken(rawRefreshToken);
        var refreshExpiresAt = now.AddDays(RefreshTokenDays);

        await _refreshTokenRepository.CreateAsync(new RefreshToken
        {
            UserId = userId,
            TokenHash = refreshHash,
            JwtId = access.JwtId,
            CreatedAt = now,
            ExpiresAt = refreshExpiresAt
        });

        return new AuthTokensDto(
            access.Token,
            access.ExpiresAt,
            rawRefreshToken,
            refreshExpiresAt
        );
    }
}