using SampleApi.Application.DTOs.Users;
using SampleApi.Application.Interfaces.Repositories;
using SampleApi.Application.Interfaces.Services;
using SampleApi.Application.Results;
using SampleApi.Domain.Entities.Identity;

namespace SampleApi.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<ServiceResult<int>> CreateAsync(CreateUserDto dto)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8)
                return ServiceResult<int>.Fail("Password must be at least 8 characters.");

            var passwordHash = _passwordHasher.HashPassword(dto.Password);
            var user = new User(dto.Username, passwordHash, createdById: null);

            var userId = await _userRepository.CreateAsync(user);
            return ServiceResult<int>.Ok(userId);
        }
        catch (ArgumentException ex)
        {
            return ServiceResult<int>.Fail(ex.Message);
        }
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id)
    {
        var deleted = await _userRepository.DeleteAsync(id);

        if (!deleted)
            return ServiceResult<bool>.Fail("User not found.");

        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<UserDto>> GetByIdAsync(int id)
    {
        var user = await _userRepository.GetByIdAsync(id);

        if (user == null)
            return ServiceResult<UserDto>.Fail("User not found.");

        var userDto = new UserDto
        {
            Id = user.Id,
            Username = user.Username,
            DateCreated = user.DateCreated,
            DateUpdated = user.DateUpdated
        };

        return ServiceResult<UserDto>.Ok(userDto);
    }

    public async Task<ServiceResult<bool>> UpdateAsync(
        int id,
        UpdateUserDto dto)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(id);

            if (user == null)
                return ServiceResult<bool>.Fail("User not found.");

            user.UpdateUsername(dto.Username);

            var updated = await _userRepository.UpdateAsync(user);

            return ServiceResult<bool>.Ok(updated);
        }
        catch (ArgumentException ex)
        {
            return ServiceResult<bool>.Fail(ex.Message);
        }
    }
}