using SampleApi.Application.DTOs.Users;
using SampleApi.Application.Results;

namespace SampleApi.Application.Interfaces.Services;

public interface IUserService
{
    Task<ServiceResult<int>> CreateAsync(CreateUserDto dto, CancellationToken ct = default);
    Task<ServiceResult<bool>> UpdateAsync(int id, UpdateUserDto dto, CancellationToken ct = default);
    Task<ServiceResult<UserDto>> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken ct = default);
}