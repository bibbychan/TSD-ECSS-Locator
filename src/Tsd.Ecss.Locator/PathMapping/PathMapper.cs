using Tsd.Ecss.Locator.Configuration;

namespace Tsd.Ecss.Locator.PathMapping;

public sealed class PathMapper(IEnumerable<PathMapEntry> maps)
{
    private readonly List<PathMapEntry> _maps = maps
        .Where(m => !string.IsNullOrWhiteSpace(m.UncPrefix) && !string.IsNullOrWhiteSpace(m.MountPath))
        .OrderByDescending(m => NormalizeUnc(m.UncPrefix).Length)
        .ToList();

    public string Resolve(string inputPath)
    {
        if (string.IsNullOrWhiteSpace(inputPath))
        {
            throw new ArgumentException("Path is empty.", nameof(inputPath));
        }

        // Linux absolute path
        if (inputPath.StartsWith('/'))
        {
            return EnsureTrailingSlash(inputPath.Replace('\\', '/'));
        }

        var normalized = inputPath.Replace('/', '\\');
        var isUnc = normalized.StartsWith(@"\\", StringComparison.Ordinal);

        if (isUnc)
        {
            var unc = NormalizeUnc(normalized);
            foreach (var map in _maps)
            {
                var prefix = NormalizeUnc(map.UncPrefix);
                if (unc.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    var remainder = unc[prefix.Length..].Replace('\\', '/');
                    var mount = map.MountPath.Replace('\\', '/');
                    if (!mount.EndsWith('/'))
                    {
                        mount += "/";
                    }

                    return EnsureTrailingSlash(mount + remainder);
                }
            }

            throw new InvalidOperationException(
                $"No PathMaps entry matches UNC path '{inputPath}'. Configure PathMaps or pass a Linux absolute path.");
        }

        // Local rooted path (e.g. Windows C:\... or relative local for tests)
        return EnsureTrailingSlash(inputPath);
    }

    private static string NormalizeUnc(string path)
    {
        var p = path.Replace('/', '\\');
        while (p.Contains(@"\\\", StringComparison.Ordinal))
        {
            p = p.Replace(@"\\\", @"\\", StringComparison.Ordinal);
        }

        return p;
    }

    private static string EnsureTrailingSlash(string path)
    {
        if (path.EndsWith('/') || path.EndsWith('\\'))
        {
            return path;
        }

        // Preserve Windows backslash style when path looks Windows-rooted
        if (path.Contains('\\') || (path.Length >= 2 && path[1] == ':'))
        {
            return path + "\\";
        }

        return path + "/";
    }
}
