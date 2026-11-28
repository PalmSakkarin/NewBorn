namespace NewBorn.Application.DTOs.Users;

public sealed class UserListItem
{
    public required int Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public required string Username { get; init; }
    public required bool IsActive { get; init; }
    public required bool HasPassword { get; init; }
    public string? ProfileImage { get; init; }
}
