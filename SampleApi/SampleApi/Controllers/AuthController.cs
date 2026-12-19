using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SampleApi.Application.DTOs;
using SampleApi.Application.Interfaces.Services;
using SampleApi.Contracts.Responses;
using System.Security.Claims;

namespace SampleApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequestDto dto)
    {
        var result = await _authService.LoginAsync(dto);
        if (!result.Success || result.Data is null)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Authentication Failed",
                Detail = result.Error
            });
        }

        return Ok(new ApiResponse<AuthTokensDto>
        {
            Success = true,
            Message = "Authenticated successfully.",
            Data = result.Data
        });
    }

    [AllowAnonymous]
    [HttpPost("forgot-password")]
    public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequestDto dto, CancellationToken ct)
    {
        await _authService.RequestTemporaryPasswordAsync(dto, ct);
        return Ok(new { message = "If the account exists, a temporary password has been sent to its email." });
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<IActionResult> Refresh(RefreshTokenRequestDto dto)
    {
        var result = await _authService.RefreshAsync(dto);
        if (!result.Success || result.Data is null)
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Token Refresh Failed",
                Detail = result.Error
            });
        }

        return Ok(new ApiResponse<AuthTokensDto>
        {
            Success = true,
            Message = "Token refreshed successfully.",
            Data = result.Data
        });
    }

    [HttpPost("logout")]
    [Authorize]
    public async Task<IActionResult> Logout(RefreshTokenRequestDto dto)
    {
        var result = await _authService.LogoutAsync(dto.RefreshToken);
        if (!result.Success)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Logout Failed",
                Detail = result.Error
            });
        }

        return Ok(new ApiResponse<bool>
        {
            Success = true,
            Message = "Logged out successfully.",
            Data = true
        });
    }

    [HttpPost("action-tokens/issue")]
    [Authorize]
    public async Task<IActionResult> IssueActionToken(IssueActionTokenRequestDto dto)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _authService.IssueActionTokenAsync(userId, dto);
        if (!result.Success || result.Data is null)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Action Token Issuance Failed",
                Detail = result.Error
            });
        }

        return Ok(new ApiResponse<ActionTokenIssuedDto>
        {
            Success = true,
            Message = "One-time action token issued.",
            Data = result.Data
        });
    }

    [HttpPost("action-tokens/consume")]
    [Authorize]
    public async Task<IActionResult> ConsumeActionToken(ConsumeActionTokenRequestDto dto)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdValue, out var userId))
            return Unauthorized();

        var result = await _authService.ConsumeActionTokenAsync(userId, dto);
        if (!result.Success)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Action Token Consumption Failed",
                Detail = result.Error
            });
        }

        return Ok(new ApiResponse<bool>
        {
            Success = true,
            Message = "One-time action token consumed.",
            Data = true
        });
    }
}