using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;

namespace Event_Map.Infrastructure;

internal static class Env
{
    private static int _loaded;

    internal static void LoadDotEnvIfPresent()
    {
        if (Interlocked.Exchange(ref _loaded, 1) == 1)
        {
            return;
        }

        foreach (var candidatePath in GetCandidateDotEnvPaths())
        {
            if (File.Exists(candidatePath))
            {
                LoadDotEnvFile(candidatePath);
                break;
            }
        }
    }

    private static IEnumerable<string> GetCandidateDotEnvPaths()
    {
        var candidates = new List<string>();
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void AddPathAndParents(string startDir)
        {
            if (string.IsNullOrWhiteSpace(startDir))
            {
                return;
            }

            try
            {
                var dir = new DirectoryInfo(startDir);
                for (var i = 0; i < 8 && dir != null; i++)
                {
                    var path = Path.Combine(dir.FullName, ".env");
                    if (seen.Add(path))
                    {
                        candidates.Add(path);
                    }

                    dir = dir.Parent;
                }
            }
            catch
            {
                // ignore invalid paths
            }
        }

        // Prefer the process working directory first.
        AddPathAndParents(Directory.GetCurrentDirectory());

        // Then try the executable directory.
        AddPathAndParents(AppContext.BaseDirectory);

        return candidates;
    }

    private static void LoadDotEnvFile(string path)
    {
        foreach (var rawLine in File.ReadAllLines(path))
        {
            var line = rawLine.Trim();
            if (line.Length == 0 || line.StartsWith("#", StringComparison.Ordinal))
            {
                continue;
            }

            var idx = line.IndexOf('=');
            if (idx <= 0)
            {
                continue;
            }

            var key = line.Substring(0, idx).Trim();
            var value = line.Substring(idx + 1).Trim();

            if (key.Length == 0)
            {
                continue;
            }

            value = Unquote(value);

            // Do not override existing process/machine/user env vars.
            if (Environment.GetEnvironmentVariable(key) == null)
            {
                Environment.SetEnvironmentVariable(key, value);
            }
        }
    }

    private static string Unquote(string value)
    {
        if (value.Length >= 2)
        {
            if ((value[0] == '"' && value[^1] == '"') || (value[0] == '\'' && value[^1] == '\''))
            {
                return value.Substring(1, value.Length - 2);
            }
        }

        return value;
    }
}