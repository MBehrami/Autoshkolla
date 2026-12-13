using System.Reflection;
using DbUp;
using DbUp.Engine;
using DbUp.Support;
using Hangfire.SqlServer;
using Microsoft.Data.SqlClient;

namespace AdminApi.Database;

/// <summary>
/// Applies the SQL scripts embedded from Database/Scripts with DbUp.
///   Migrations/       run once, in file-name order, recorded in dbo.SchemaVersions. Never edit a merged script; add a new one.
///   Programmability/  procedures/views (CREATE OR ALTER), re-applied on every run, not recorded.
/// Usage: dotnet AdminApi.dll db [status|migrate|baseline &lt;scriptName&gt;]
/// </summary>
public static class DatabaseMigrator
{
    private const string MigrationsFolder = ".Database.Scripts.Migrations.";
    private const string ProgrammabilityFolder = ".Database.Scripts.Programmability.";
    public const string HangfireSchema = "HangFire"; // Hangfire's default schema name

    public static bool IsDbCommand(string[] args) => args.Length > 0 && args[0] == "db";

    public static int Run(string[] args, IConfiguration config)
    {
        // A DDL-capable login can be given separately so the API's own login needs only read/write rights.
        var connectionString = config.GetConnectionString("MigratorConnStringMssql")
            ?? config.GetConnectionString("ApiConnStringMssql")
            ?? throw new InvalidOperationException("Connection string 'ApiConnStringMssql' is not configured.");

        switch (args.ElementAtOrDefault(1) ?? "status")
        {
            case "status":
                var pending = Build(connectionString, includeProgrammability: false).GetScriptsToExecute();
                Console.WriteLine(pending.Count == 0 ? "Database is up to date." : $"{pending.Count} migration(s) pending:");
                pending.ForEach(s => Console.WriteLine("  " + s.Name));
                return 0;

            case "migrate":
                EnsureDatabase.For.SqlDatabase(connectionString);
                var code = Report(Build(connectionString).PerformUpgrade());
                if (code == 0)
                {
                    // Hangfire's own tables. Installed here so the app login needs no DDL rights.
                    // Idempotent: Hangfire versions its schema and only applies what is missing.
                    using var connection = new SqlConnection(connectionString);
                    connection.Open();
                    SqlServerObjectsInstaller.Install(connection, HangfireSchema, enableHeavyMigrations: true);
                    Console.WriteLine("Hangfire schema is up to date.");
                }
                return code;

            case "baseline" when args.Length > 2:
                // Records scripts up to and including the given one as applied, without running them.
                // DbUp walks the pending scripts and marks all of them if the name matches none, so resolve it first.
                var engine = Build(connectionString, includeProgrammability: false);
                var pendingNames = engine.GetScriptsToExecute().Select(s => s.Name).ToList();
                var name = args[2].EndsWith(".sql", StringComparison.OrdinalIgnoreCase) ? args[2] : args[2] + ".sql";
                var match = pendingNames.Where(n => n == name || n.EndsWith(MigrationsFolder + name)).ToList();
                if (match.Count != 1)
                {
                    Console.Error.WriteLine($"'{args[2]}' is not a pending migration script. Nothing was marked. Pending scripts:");
                    pendingNames.ForEach(n => Console.Error.WriteLine("  " + n));
                    return 2;
                }
                return Report(engine.MarkAsExecuted(match[0]));

            default:
                Console.Error.WriteLine("Usage: db [status|migrate|baseline <scriptName>]");
                return 2;
        }
    }

    /// <summary>Names of migration scripts not yet applied. Used at startup to warn about a forgotten `db migrate`.</summary>
    public static List<string> GetPendingMigrations(string connectionString) =>
        Build(connectionString, includeProgrammability: false).GetScriptsToExecute().Select(s => s.Name).ToList();

    private static UpgradeEngine Build(string connectionString, bool includeProgrammability = true)
    {
        var assembly = Assembly.GetExecutingAssembly();
        var builder = DeployChanges.To
            .SqlDatabase(connectionString)
            .JournalToSqlTable("dbo", "SchemaVersions")
            .WithScriptsEmbeddedInAssembly(assembly, name => name.Contains(MigrationsFolder),
                new SqlScriptOptions { ScriptType = ScriptType.RunOnce, RunGroupOrder = 1 })
            .WithTransactionPerScript()
            .WithExecutionTimeout(TimeSpan.FromMinutes(5))
            .WithVariablesDisabled()
            .LogToConsole();

        if (includeProgrammability)
            builder.WithScriptsEmbeddedInAssembly(assembly, name => name.Contains(ProgrammabilityFolder),
                new SqlScriptOptions { ScriptType = ScriptType.RunAlways, RunGroupOrder = 2 });

        return builder.Build();
    }

    private static int Report(DatabaseUpgradeResult result)
    {
        if (result.Successful)
            return 0;
        Console.Error.WriteLine($"Failed in script '{result.ErrorScript?.Name}': {result.Error}");
        return 1; // non-zero so a deployment script stops here
    }
}
