using System.Data;
using Microsoft.Data.SqlClient;
using NewBorn.Application.Interfaces.Repositories.Users;
using NewBorn.Domain.Entities.Users;
using NewBorn.Infrastructure.Data.Common;

namespace NewBorn.Infrastructure.Repositories.Users;

public sealed class UsersRepository : IUsersRepository
{
    private readonly SqlConnectionFactory _connectionFactory;

    public UsersRepository(SqlConnectionFactory connectionFactory)
    {
        _connectionFactory = connectionFactory;
    }

    public async Task<IReadOnlyList<User>> SearchAsync(string? search, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, FirstName, LastName, Username, [Password], IsActive,
                   ProfileImage, Createdate, Updatedate, Createby, Updateby,
                   Createdateutc, Updatedateutc
            FROM dbo.[User]
            WHERE @Search = N''
               OR FirstName LIKE @Pattern
               OR LastName LIKE @Pattern
               OR Username LIKE @Pattern
            ORDER BY Id DESC;
            """;
        string value = search ?? string.Empty;
        var users = new List<User>();
        await using SqlConnection connection = _connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Search", SqlDbType.NVarChar, 100).Value = value;
        command.Parameters.Add("@Pattern", SqlDbType.NVarChar, 202).Value = $"%{value}%";
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(cancellationToken);
        while (await reader.ReadAsync(cancellationToken))
        {
            users.Add(ReadUser(reader));
        }

        return users;
    }

    public async Task<User?> FindByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, FirstName, LastName, Username, [Password], IsActive,
                   ProfileImage, Createdate, Updatedate, Createby, Updateby,
                   Createdateutc, Updatedateutc
            FROM dbo.[User]
            WHERE Id = @Id;
            """;
        return await QuerySingleAsync(sql, command => command.Parameters.Add("@Id", SqlDbType.Int).Value = id, cancellationToken);
    }

    public async Task<User?> FindByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        const string sql = """
            SELECT Id, FirstName, LastName, Username, [Password], IsActive,
                   ProfileImage, Createdate, Updatedate, Createby, Updateby,
                   Createdateutc, Updatedateutc
            FROM dbo.[User]
            WHERE Username = @Username;
            """;
        return await QuerySingleAsync(sql, command => command.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = username, cancellationToken);
    }

    public async Task<int> InsertAsync(User user, CancellationToken cancellationToken = default)
    {
        const string sql = """
            INSERT INTO dbo.[User]
                (FirstName, LastName, Username, [Password], IsActive, ProfileImage, Createby, Updateby)
            OUTPUT INSERTED.Id
            VALUES (@FirstName, @LastName, @Username, @Password, @IsActive, @ProfileImage, @Createby, @Updateby);
            """;
        await using SqlConnection connection = _connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        AddUserParameters(command, user, includePassword: true);
        await connection.OpenAsync(cancellationToken);
        return Convert.ToInt32(await command.ExecuteScalarAsync(cancellationToken));
    }

    public async Task<bool> UpdateAsync(User user, bool updatePassword, CancellationToken cancellationToken = default)
    {
        string passwordClause = updatePassword ? ", [Password] = @Password" : string.Empty;
        string sql = $"""
            UPDATE dbo.[User]
            SET FirstName = @FirstName,
                LastName = @LastName,
                Username = @Username,
                IsActive = @IsActive,
                ProfileImage = @ProfileImage,
                Updateby = @Updateby,
                Updatedate = DATEADD(HOUR, 7, SYSUTCDATETIME()),
                Updatedateutc = SYSUTCDATETIME(){passwordClause}
            WHERE Id = @Id;
            """;
        await using SqlConnection connection = _connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        AddUserParameters(command, user, includePassword: updatePassword);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = user.Id;
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        const string sql = "DELETE FROM dbo.[User] WHERE Id = @Id;";
        await using SqlConnection connection = _connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await connection.OpenAsync(cancellationToken);
        return await command.ExecuteNonQueryAsync(cancellationToken) == 1;
    }

    private async Task<User?> QuerySingleAsync(string sql, Action<SqlCommand> addParameters, CancellationToken cancellationToken)
    {
        await using SqlConnection connection = _connectionFactory.Create();
        await using var command = new SqlCommand(sql, connection);
        addParameters(command);
        await connection.OpenAsync(cancellationToken);
        await using var reader = await command.ExecuteReaderAsync(CommandBehavior.SingleRow, cancellationToken);
        return await reader.ReadAsync(cancellationToken) ? ReadUser(reader) : null;
    }

    private static void AddUserParameters(SqlCommand command, User user, bool includePassword)
    {
        command.Parameters.Add("@FirstName", SqlDbType.NVarChar, 100).Value = user.FirstName;
        command.Parameters.Add("@LastName", SqlDbType.NVarChar, 100).Value = user.LastName;
        command.Parameters.Add("@Username", SqlDbType.NVarChar, 100).Value = user.Username;
        command.Parameters.Add("@IsActive", SqlDbType.Bit).Value = user.IsActive;
        command.Parameters.Add("@ProfileImage", SqlDbType.NVarChar, -1).Value = (object?)user.ProfileImage ?? DBNull.Value;
        command.Parameters.Add("@Createby", SqlDbType.NVarChar, 100).Value = (object?)user.Createby ?? DBNull.Value;
        command.Parameters.Add("@Updateby", SqlDbType.NVarChar, 100).Value = (object?)user.Updateby ?? DBNull.Value;
        if (includePassword)
        {
            command.Parameters.Add("@Password", SqlDbType.NVarChar, 200).Value = user.Password;
        }
    }

    private static User ReadUser(SqlDataReader reader) => new()
    {
        Id = reader.GetInt32(0),
        FirstName = reader.GetString(1),
        LastName = reader.GetString(2),
        Username = reader.GetString(3),
        Password = reader.GetString(4),
        IsActive = reader.GetBoolean(5),
        ProfileImage = reader.IsDBNull(6) ? null : reader.GetString(6),
        Createdate = reader.GetDateTime(7),
        Updatedate = reader.GetDateTime(8),
        Createby = reader.IsDBNull(9) ? null : reader.GetString(9),
        Updateby = reader.IsDBNull(10) ? null : reader.GetString(10),
        CreatedateUtc = reader.GetDateTime(11),
        UpdatedateUtc = reader.GetDateTime(12)
    };
}
