using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ApiControllers.Api.Data;

public sealed class ApplicationDbContextFactory : IDesignTimeDbContextFactory<ApplicationDbContext>
{
    public ApplicationDbContext CreateDbContext(string[] args)
    {
        var projectDirectory = Path.GetFullPath(Path.Combine(
            Path.GetDirectoryName(typeof(ApplicationDbContext).Assembly.Location)!,
            "..",
            "..",
            ".."));
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
            ?? "Data Source=api-controllers.db;Cache=Shared";
        var sqliteConnection = new SqliteConnectionStringBuilder(connectionString);
        if (sqliteConnection.DataSource != ":memory:"
            && !Path.IsPathRooted(sqliteConnection.DataSource))
        {
            sqliteConnection.DataSource = Path.GetFullPath(
                Path.Combine(projectDirectory, sqliteConnection.DataSource));
        }

        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseSqlite(sqliteConnection.ConnectionString)
            .Options;

        return new ApplicationDbContext(options);
    }
}
