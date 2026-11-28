using NewBorn.Application.DTOs.Users;
using NewBorn.Domain.Entities.Users;

namespace NewBorn.Application.Mappings.Users;

public static class UserMapper
{
    public static UserListItem ToListItem(this User user)
    {
        ArgumentNullException.ThrowIfNull(user);

        return new UserListItem
        {
            Id = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Username = user.Username,
            IsActive = user.IsActive,
            HasPassword = !string.IsNullOrWhiteSpace(user.Password),
            ProfileImage = user.ProfileImage
        };
    }
}
