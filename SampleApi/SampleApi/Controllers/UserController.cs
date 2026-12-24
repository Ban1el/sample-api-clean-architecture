using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SampleApi.Api.Attributes;
using SampleApi.Application.DTOs.Users;
using SampleApi.Application.Interfaces.Services;
using SampleApi.Contracts.Responses;

namespace SampleApi.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly IUserService _userService;

    public UserController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost]
    [Idempotency]
    public async Task<ActionResult<ApiResponse<int>>> Create(
        CreateUserDto dto,
        CancellationToken ct)
    {
        var result = await _userService.CreateAsync(dto, ct);
        if (!result.Success)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "User Creation Failed",
                Detail = result.Error
            });
        }

        var response = new ApiResponse<int>
        {
            Success = true,
            Message = "User created successfully.",
            Data = result.Data
        };

        return CreatedAtAction(nameof(GetById), new { id = result.Data }, response);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> Update(
        int id,
        UpdateUserDto dto,
        CancellationToken ct)
    {
        var result = await _userService.UpdateAsync(id, dto, ct);
        if (!result.Success)
        {
            return BadRequest(new ProblemDetails
            {
                Status = StatusCodes.Status400BadRequest,
                Title = "User Update Failed",
                Detail = result.Error
            });
        }

        return Ok(new ApiResponse<bool>
        {
            Success = true,
            Message = "User updated successfully.",
            Data = result.Data
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<ActionResult<ApiResponse<bool>>> Delete(
        int id,
        CancellationToken ct)
    {
        var result = await _userService.DeleteAsync(id, ct);
        if (!result.Success)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "User Not Found",
                Detail = result.Error
            });
        }

        return Ok(new ApiResponse<bool>
        {
            Success = true,
            Message = "User deleted successfully.",
            Data = result.Data
        });
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<UserDto>>> GetById(
        int id,
        CancellationToken ct)
    {
        var result = await _userService.GetByIdAsync(id, ct);
        if (!result.Success || result.Data is null)
        {
            return NotFound(new ProblemDetails
            {
                Status = StatusCodes.Status404NotFound,
                Title = "User Not Found",
                Detail = result.Error
            });
        }

        return Ok(new ApiResponse<UserDto>
        {
            Success = true,
            Message = "User retrieved successfully.",
            Data = result.Data
        });
    }
}