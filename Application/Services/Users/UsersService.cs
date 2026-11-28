using NewBorn.Application.DTOs.Users;
using NewBorn.Application.Helpers.Common;
using NewBorn.Application.Interfaces.Repositories.Users;
using NewBorn.Application.Interfaces.Services.Users;
using NewBorn.Application.Mappings.Users;
using NewBorn.Domain.Entities.Users;

namespace NewBorn.Application.Services.Users;

public sealed class UsersService : IUsersService
{
    private readonly IUsersRepository _usersRepository;
    private readonly IPasswordHasher _passwordHasher;

    public UsersService(IUsersRepository usersRepository, IPasswordHasher passwordHasher)
    {
        _usersRepository = usersRepository;
        _passwordHasher = passwordHasher;
    }

    public async Task<IReadOnlyList<UserListItem>> SearchAsync(string? search, CancellationToken cancellationToken = default)
    {
        IReadOnlyList<User> users = await _usersRepository.SearchAsync(search?.Trim(), cancellationToken);
        return users.Select(user => user.ToListItem()).ToArray();
    }

    public async Task<UserListItem?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        User? user = await _usersRepository.FindByIdAsync(id, cancellationToken);
        return user?.ToListItem();
    }

    public async Task<(UserListItem? User, string? Error)> CreateAsync(UserUpsertRequest request, string? actor, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        string username = request.Username.Trim();
        if (await _usersRepository.FindByUsernameAsync(username, cancellationToken) is not null)
        {
            return (null, "ชื่อผู้ใช้นี้ถูกใช้แล้ว");
        }

        if (string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(request.ConfirmPassword))
        {
            return (null, "กรุณากรอกรหัสผ่านและยืนยันรหัสผ่าน");
        }

        if (!string.Equals(request.Password, request.ConfirmPassword, StringComparison.Ordinal))
        {
            return (null, "รหัสผ่านและยืนยันรหัสผ่านไม่ตรงกัน");
        }

        var user = new User
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Username = username,
            Password = _passwordHasher.Hash(request.Password),
            IsActive = request.IsActive,
            ProfileImage = request.ProfileImage,
            Createby = actor,
            Updateby = actor
        };
        user.Id = await _usersRepository.InsertAsync(user, cancellationToken);
        return (user.ToListItem(), null);
    }

    public async Task<(UserListItem? User, string? Error)> UpdateAsync(int id, UserUpsertRequest request, string? actor, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(request);
        User? user = await _usersRepository.FindByIdAsync(id, cancellationToken);
        if (user is null)
        {
            return (null, null);
        }

        string username = request.Username.Trim();
        User? duplicate = await _usersRepository.FindByUsernameAsync(username, cancellationToken);
        if (duplicate is not null && duplicate.Id != id)
        {
            return (null, "ชื่อผู้ใช้นี้ถูกใช้แล้ว");
        }

        bool hasPassword = !string.IsNullOrWhiteSpace(request.Password);
        bool hasConfirmPassword = !string.IsNullOrWhiteSpace(request.ConfirmPassword);
        bool updatePassword = hasPassword && hasConfirmPassword;
        if (hasPassword != hasConfirmPassword)
        {
            return (null, "กรุณากรอกรหัสผ่านและยืนยันรหัสผ่านให้ครบ");
        }

        if (updatePassword && !string.Equals(request.Password, request.ConfirmPassword, StringComparison.Ordinal))
        {
            return (null, "รหัสผ่านและยืนยันรหัสผ่านไม่ตรงกัน");
        }
        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.Username = username;
        user.IsActive = request.IsActive;
        user.ProfileImage = request.ProfileImage;
        user.Updateby = actor;
        if (updatePassword)
        {
            user.Password = _passwordHasher.Hash(request.Password!);
        }

        if (!await _usersRepository.UpdateAsync(user, updatePassword, cancellationToken))
        {
            return (null, null);
        }

        return (user.ToListItem(), null);
    }

    public Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
        => _usersRepository.DeleteAsync(id, cancellationToken);
}
