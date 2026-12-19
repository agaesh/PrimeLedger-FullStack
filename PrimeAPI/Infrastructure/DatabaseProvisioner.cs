using Microsoft.Data.SqlClient;

namespace PrimeAPI.Infrastructure;

public static class DatabaseProvisioner
{
    public static string BuildConnectionString(
        string server,
        string database,
        string userName,
        string password)
    {
        return new SqlConnectionStringBuilder
        {
            DataSource = server,
            InitialCatalog = database,
            UserID = userName,
            Password = password,
            Encrypt = true,
            TrustServerCertificate = true,
            MultipleActiveResultSets = true
        }.ConnectionString;
    }

    public static async Task ProvisionAsync(
        string server,
        string saPassword,
        string appPassword,
        string migratorPassword)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(server);
        ArgumentException.ThrowIfNullOrWhiteSpace(saPassword);
        ArgumentException.ThrowIfNullOrWhiteSpace(appPassword);
        ArgumentException.ThrowIfNullOrWhiteSpace(migratorPassword);

        var adminConnectionString = BuildConnectionString(server, "master", "sa", saPassword);
        await using (var adminConnection = new SqlConnection(adminConnectionString))
        {
            await adminConnection.OpenAsync();

            await using var createDatabase = adminConnection.CreateCommand();
            createDatabase.CommandText =
                "IF DB_ID(N'PrimeLedger') IS NULL CREATE DATABASE [PrimeLedger];";
            await createDatabase.ExecuteNonQueryAsync();

            await EnsureLoginAsync(adminConnection, "primeledger_app", appPassword);
            await EnsureLoginAsync(adminConnection, "primeledger_migrator", migratorPassword);
        }

        var databaseConnectionString = BuildConnectionString(server, "PrimeLedger", "sa", saPassword);
        await using var databaseConnection = new SqlConnection(databaseConnectionString);
        await databaseConnection.OpenAsync();

        await EnsureDatabaseUserAsync(databaseConnection, "primeledger_app", "db_datareader");
        await EnsureDatabaseUserAsync(databaseConnection, "primeledger_app", "db_datawriter");
        await EnsureDatabaseUserAsync(databaseConnection, "primeledger_migrator", "db_owner");
    }

    private static async Task EnsureLoginAsync(
        SqlConnection connection,
        string loginName,
        string password)
    {
        var escapedPassword = password.Replace("'", "''", StringComparison.Ordinal);
        await using var command = connection.CreateCommand();
        command.CommandText = $"""
            IF SUSER_ID(N'{loginName}') IS NULL
                CREATE LOGIN [{loginName}] WITH PASSWORD = N'{escapedPassword}';
            """;
        await command.ExecuteNonQueryAsync();
    }

    private static async Task EnsureDatabaseUserAsync(
        SqlConnection connection,
        string userName,
        string roleName)
    {
        await using var command = connection.CreateCommand();
        command.CommandText = $"""
            IF DATABASE_PRINCIPAL_ID(N'{userName}') IS NULL
                CREATE USER [{userName}] FOR LOGIN [{userName}];

            IF NOT EXISTS (
                SELECT 1
                FROM sys.database_role_members AS members
                JOIN sys.database_principals AS roles ON roles.principal_id = members.role_principal_id
                JOIN sys.database_principals AS users ON users.principal_id = members.member_principal_id
                WHERE roles.name = N'{roleName}' AND users.name = N'{userName}'
            )
                ALTER ROLE [{roleName}] ADD MEMBER [{userName}];
            """;
        await command.ExecuteNonQueryAsync();
    }
}
