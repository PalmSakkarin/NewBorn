namespace NewBorn.Domain.Entities.Users;

public sealed class User
{
    public int Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public required string Username { get; set; }
    public required string Password { get; set; }
    public bool IsActive { get; set; }
    public string? ProfileImage { get; set; }
    public DateTime Createdate { get; set; }
    public DateTime Updatedate { get; set; }
    public string? Createby { get; set; }
    public string? Updateby { get; set; }
    public DateTime CreatedateUtc { get; set; }
    public DateTime UpdatedateUtc { get; set; }
}
