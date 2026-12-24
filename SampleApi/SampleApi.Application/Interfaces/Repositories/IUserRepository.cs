using SampleApi.Domain.Entities.Identity;

namespace SampleApi.Application.Interfaces.Repositories;

public interface IUserRepository
{
    Task<int> CreateAsync(User user, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
    Task<User?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<User?> GetByUsernameAsync(string username, CancellationToken ct = default);
    Task<bool> UpdateAsync(User user, CancellationToken ct = default);
}