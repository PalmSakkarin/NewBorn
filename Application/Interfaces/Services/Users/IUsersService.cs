using NewBorn.Application.DTOs.Users;

namespace NewBorn.Application.Interfaces.Services.Users;

public interface IUsersService
{
    Task<IReadOnlyList<UserListItem>> SearchAsync(string? search, CancellationToken cancellationToken = default);
    Task<UserListItem?> FindByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(UserListItem? User, string? Error)> CreateAsync(UserUpsertRequest request, string? actor, CancellationToken cancellationToken = default);
    Task<(UserListItem? User, string? Error)> UpdateAsync(int id, UserUpsertRequest request, string? actor, CancellationToken cancellationToken = default);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
