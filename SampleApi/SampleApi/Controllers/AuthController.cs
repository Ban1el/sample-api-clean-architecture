using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SampleApi.Application.DTOs;
using SampleApi.Application.Interfaces.Services;
using SampleApi.Contracts.Responses;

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
    public async Task<ActionResult<ApiResponse<AuthTokensDto>>> Login(LoginRequestDto dto)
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

    [HttpPost("forgot-password")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<object?>>> ForgotPassword(
        [FromBody] ForgotPasswordRequestDto dto,
        CancellationToken ct)
    {
        var result = await _authService.RequestTemporaryPasswordAsync(dto, ct);
        if (!result.Success)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "Password Reset Failed",
                Detail = result.Error
            });
        }

        return Ok(new ApiResponse<object?>
        {
            Success = true,
            Message = "If the account exists, a temporary password has been sent to its email.",
            Data = null
        });
    }

    [HttpPost("refresh")]
    [AllowAnonymous]
    public async Task<ActionResult<ApiResponse<AuthTokensDto>>> Refresh(RefreshTokenRequestDto dto)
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
    public async Task<ActionResult<ApiResponse<bool>>> Logout(RefreshTokenRequestDto dto)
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
    public async Task<ActionResult<ApiResponse<ActionTokenIssuedDto>>> IssueActionToken(
        IssueActionTokenRequestDto dto)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid Token",
                Detail = "User identifier claim is missing or invalid."
            });
        }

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
    public async Task<ActionResult<ApiResponse<bool>>> ConsumeActionToken(
        ConsumeActionTokenRequestDto dto)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!int.TryParse(userIdValue, out var userId))
        {
            return Unauthorized(new ProblemDetails
            {
                Status = StatusCodes.Status401Unauthorized,
                Title = "Invalid Token",
                Detail = "User identifier claim is missing or invalid."
            });
        }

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