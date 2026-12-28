namespace Supercell.Magic.Servers.Core.Util
{
    using System;
    using System.IO;

    public static class SolutionPathHelper
    {
        public static string FindAncestorDirectory(Func<string, bool> predicate)
        {
            if (predicate == null)
                return null;

            foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
            {
                if (string.IsNullOrWhiteSpace(start))
                    continue;

                DirectoryInfo dir = new DirectoryInfo(start);

                while (dir != null)
                {
                    if (predicate(dir.FullName))
                        return dir.FullName;

                    dir = dir.Parent;
                }
            }

            return null;
        }

        public static string FindSolutionRoot()
        {
            return SolutionPathHelper.FindAncestorDirectory(
                dir => File.Exists(Path.Combine(dir, "Supercell.Magic.sln")));
        }

        public static string ResolveExistingEnvDirectory(string envVarName, Func<string, bool> validator = null)
        {
            string envDir = Environment.GetEnvironmentVariable(envVarName);
            if (string.IsNullOrWhiteSpace(envDir))
                return null;

            bool IsMatch(string candidate) =>
                Directory.Exists(candidate) && (validator == null || validator(candidate));

            if (Path.IsPathRooted(envDir))
            {
                string fullPath = Path.GetFullPath(envDir);
                return IsMatch(fullPath) ? fullPath : null;
            }

            string cwdCandidate = Path.GetFullPath(envDir);
            if (IsMatch(cwdCandidate))
                return cwdCandidate;

            string solutionRoot = SolutionPathHelper.FindSolutionRoot();
            if (solutionRoot != null)
            {
                string rootCandidate = Path.GetFullPath(Path.Combine(solutionRoot, envDir));
                if (IsMatch(rootCandidate))
                    return rootCandidate;
            }

            return null;
        }

        public static string GetCanonicalPath(string path)
        {
            return SolutionPathHelper.GetCanonicalPath(path, 40);
        }

        private static string GetCanonicalPath(string path, int remainingHops)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            string fullPath = Path.GetFullPath(path).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            string root = Path.GetPathRoot(fullPath);

            if (string.IsNullOrEmpty(root))
                return fullPath;

            string relative = fullPath.Substring(root.Length);
            string current = root;
            string[] parts = relative.Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }, StringSplitOptions.RemoveEmptyEntries);

            for (int i = 0; i < parts.Length; i++)
            {
                current = Path.Combine(current, parts[i]);

                try
                {
                    FileSystemInfo linkTarget = Directory.Exists(current)
                        ? new DirectoryInfo(current).ResolveLinkTarget(true)
                        : File.Exists(current)
                            ? new FileInfo(current).ResolveLinkTarget(true)
                            : null;

                    if (linkTarget != null && remainingHops > 0)
                        current = SolutionPathHelper.GetCanonicalPath(linkTarget.FullName, remainingHops - 1);
                }
                catch
                {
                    // Fall back to unresolved segment if filesystem does not support symlink resolution.
                }
            }

            return current.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
        }

        public static bool AreSameDirectory(string pathA, string pathB)
        {
            if (string.IsNullOrWhiteSpace(pathA) || string.IsNullOrWhiteSpace(pathB))
                return false;

            StringComparison comparison = OperatingSystem.IsLinux()
                ? StringComparison.Ordinal
                : StringComparison.OrdinalIgnoreCase;

            return string.Equals(
                SolutionPathHelper.GetCanonicalPath(pathA),
                SolutionPathHelper.GetCanonicalPath(pathB),
                comparison);
        }
    }
}
