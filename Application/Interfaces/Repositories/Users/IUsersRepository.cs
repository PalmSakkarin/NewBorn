using NewBorn.Domain.Entities.Users;

namespace NewBorn.Application.Interfaces.Repositories.Users;

public interface IUsersRepository
{
    Task<IReadOnlyList<User>> SearchAsync(string? search, CancellationToken cancellationToken = default);
    Task<User?> FindByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default);
    Task<int> InsertAsync(User user, CancellationToken cancellationToken = default);
    Task<bool> UpdateAsync(User user, bool updatePassword, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
