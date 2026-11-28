using Microsoft.Data.SqlClient;
using System.Text.RegularExpressions;

namespace NewBorn.Infrastructure.Migrations;

public static class DatabaseMigrator
{
    public static async Task ApplyAsync(string connectionString, CancellationToken cancellationToken = default)
    {
        string[] resourceNames = typeof(DatabaseMigrator).Assembly
            .GetManifestResourceNames()
            .Where(name => Regex.IsMatch(name, @"v_\d+_\d+_\d+\.sql$", RegexOptions.IgnoreCase))
            .OrderBy(name => name, StringComparer.OrdinalIgnoreCase)
            .ToArray();
        if (resourceNames.Length == 0)
        {
            throw new InvalidOperationException("No database migration scripts could be loaded.");
        }

        var masterConnectionBuilder = new SqlConnectionStringBuilder(connectionString)
        {
            InitialCatalog = "master"
        };

        await using var connection = new SqlConnection(masterConnectionBuilder.ConnectionString);
        await connection.OpenAsync(cancellationToken);
        foreach (string resourceName in resourceNames)
        {
            await using Stream scriptStream = typeof(DatabaseMigrator).Assembly.GetManifestResourceStream(resourceName)
                ?? throw new InvalidOperationException($"The migration script '{resourceName}' could not be loaded.");
            using var reader = new StreamReader(scriptStream);
            string script = await reader.ReadToEndAsync(cancellationToken);
            string[] batches = Regex.Split(script, @"^\s*GO\s*$", RegexOptions.Multiline | RegexOptions.IgnoreCase);

            foreach (string batch in batches)
            {
                if (string.IsNullOrWhiteSpace(batch))
                {
                    continue;
                }

                await using var command = new SqlCommand(batch, connection);
                await command.ExecuteNonQueryAsync(cancellationToken);
            }
        }
    }
}
