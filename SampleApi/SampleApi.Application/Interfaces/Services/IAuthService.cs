using SampleApi.Application.DTOs;
using SampleApi.Application.Results;

namespace SampleApi.Application.Interfaces.Services;

public interface IAuthService
{
    Task<ServiceResult<AuthTokensDto>> LoginAsync(LoginRequestDto dto);
    Task<ServiceResult<AuthTokensDto>> RefreshAsync(RefreshTokenRequestDto dto);
    Task<ServiceResult<bool>> LogoutAsync(string refreshToken);
    Task<ServiceResult<ActionTokenIssuedDto>> IssueActionTokenAsync(int userId, IssueActionTokenRequestDto dto);
    Task<ServiceResult<bool>> ConsumeActionTokenAsync(int userId, ConsumeActionTokenRequestDto dto);
    Task<ServiceResult<bool>> RequestTemporaryPasswordAsync(ForgotPasswordRequestDto dto, CancellationToken ct = default);
}