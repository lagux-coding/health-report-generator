using Npgsql;

namespace CTMEDTECH.api.Configuration;

/// <summary>
/// Loads environment variables from a .env file in ancestor directories and builds the PostgreSQL connection string.
/// </summary>
public static class EnvLoader
{
    public static void LoadFromAncestor()
    {
        var seenDirs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var startDir in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            var dir = new DirectoryInfo(startDir);
            while (dir is not null)
            {
                if (!seenDirs.Add(dir.FullName))
                {
                    break;
                }

                var envPath = Path.Combine(dir.FullName, ".env");
                if (File.Exists(envPath))
                {
                    LoadFile(envPath);
                    return;
                }

                dir = dir.Parent;
            }
        }
    }

    public static string BuildPostgresConnectionString(IConfiguration configuration)
    {
        var configured = configuration.GetConnectionString("DefaultConnection");
        if (!string.IsNullOrWhiteSpace(configured) && !configured.Contains("${", StringComparison.Ordinal))
        {
            return configured;
        }

        var host = Environment.GetEnvironmentVariable("DB_HOST");
        var portRaw = Environment.GetEnvironmentVariable("DB_PORT");
        var database = Environment.GetEnvironmentVariable("DB_NAME");
        var username = Environment.GetEnvironmentVariable("DB_USER");
        var password = Environment.GetEnvironmentVariable("DB_PASSWORD");

        if (string.IsNullOrWhiteSpace(host) ||
            string.IsNullOrWhiteSpace(database) ||
            string.IsNullOrWhiteSpace(username) ||
            string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Database connection is not configured. Set DB_HOST, DB_NAME, DB_USER, DB_PASSWORD in .env or environment variables.");
        }

        var port = int.TryParse(portRaw, out var parsedPort) ? parsedPort : 5432;
        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = host,
            Port = port,
            Database = database,
            Username = username,
            Password = password
        };

        var sslModeRaw = Environment.GetEnvironmentVariable("DB_SSL_MODE");
        if (!string.IsNullOrWhiteSpace(sslModeRaw) && Enum.TryParse<SslMode>(sslModeRaw, ignoreCase: true, out var sslMode))
        {
            builder.SslMode = sslMode;
        }

        return builder.ConnectionString;
    }

    private static void LoadFile(string path)
    {
        foreach (var rawLine in File.ReadAllLines(path))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith('#'))
            {
                continue;
            }

            if (line.StartsWith("export ", StringComparison.OrdinalIgnoreCase))
            {
                line = line[7..].TrimStart();
            }

            var eqIndex = line.IndexOf('=');
            if (eqIndex <= 0)
            {
                continue;
            }

            var key = line[..eqIndex].Trim();
            var value = line[(eqIndex + 1)..].Trim();

            if (value.Length >= 2 &&
                ((value.StartsWith('"') && value.EndsWith('"')) ||
                 (value.StartsWith('\'') && value.EndsWith('\''))))
            {
                value = value[1..^1];
            }

            // Preserve real environment variables injected by the host/container.
            if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable(key)))
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }
}
