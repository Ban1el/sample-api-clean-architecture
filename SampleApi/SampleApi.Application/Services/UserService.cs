using SampleApi.Application.DTOs.Users;
using SampleApi.Application.Interfaces.Common;
using SampleApi.Application.Interfaces.Repositories;
using SampleApi.Application.Interfaces.Services;
using SampleApi.Application.Results;
using SampleApi.Domain.Entities.Identity;

namespace SampleApi.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IUnitOfWork _unitOfWork;

    public UserService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _unitOfWork = unitOfWork;
    }

    public async Task<ServiceResult<int>> CreateAsync(
        CreateUserDto dto,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 8)
            return ServiceResult<int>.Fail("Password must be at least 8 characters.");

        try
        {
            var passwordHash = _passwordHasher.HashPassword(dto.Password);
            var user = new User(dto.Username, passwordHash, createdById: null);

            await _unitOfWork.BeginAsync(ct);

            var userId = await _userRepository.CreateAsync(user, ct);

            await _unitOfWork.CommitAsync(ct);
            return ServiceResult<int>.Ok(userId);
        }
        catch (ArgumentException ex)
        {
            await _unitOfWork.RollbackAsync(CancellationToken.None);
            return ServiceResult<int>.Fail(ex.Message);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<ServiceResult<bool>> DeleteAsync(int id, CancellationToken ct = default)
    {
        var deleted = await _userRepository.DeleteAsync(id, ct);

        if (!deleted)
            return ServiceResult<bool>.Fail("User not found.");

        return ServiceResult<bool>.Ok(true);
    }

    public async Task<ServiceResult<UserDto>> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var user = await _userRepository.GetByIdAsync(id, ct);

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
        UpdateUserDto dto,
        CancellationToken ct = default)
    {
        try
        {
            var user = await _userRepository.GetByIdAsync(id, ct);

            if (user == null)
                return ServiceResult<bool>.Fail("User not found.");

            user.UpdateUsername(dto.Username);

            await _unitOfWork.BeginAsync(ct);
            var updated = await _userRepository.UpdateAsync(user, ct);
            await _unitOfWork.CommitAsync(ct);

            return ServiceResult<bool>.Ok(updated);
        }
        catch (ArgumentException ex)
        {
            await _unitOfWork.RollbackAsync(CancellationToken.None);
            return ServiceResult<bool>.Fail(ex.Message);
        }
        catch
        {
            await _unitOfWork.RollbackAsync(CancellationToken.None);
            throw;
        }
    }
}