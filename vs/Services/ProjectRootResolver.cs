using System;
using System.IO;
using EnvDTE;
using EnvDTE80;
using Microsoft.VisualStudio.Shell;

namespace OpenCodeJesk.Services
{
    public class ProjectRootResolver : IProjectRootResolver
    {
        private readonly IServiceProvider _serviceProvider;
        private string _cachedProjectSolutionDir;
        private string _cachedProjectDir;
        private DateTime _projectCacheExpiresUtc;
        private static string _lastWrittenRoot;
        private const int ProjectCacheSeconds = 30;

        public ProjectRootResolver(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        /// <inheritdoc />
        public string ResolveProjectRoot()
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            string solutionDir = GetSolutionDirectory();
            var settings = SpendSettings.Current;
            var mode = settings?.StartDirectory ?? StartDirectoryMode.GitRoot;
            string customPath = settings?.CustomStartDirectory;

            string projectDir = mode == StartDirectoryMode.ProjectDir
                ? FindProjectDirectoryCached(solutionDir)
                : null;

            string lastUsed = ReadRememberedRoot();
            string fallbackDir = GetFallbackDirectory();

            var resolved = WorkspaceRootResolver.Resolve(
                mode, solutionDir, customPath, lastUsed, projectDir, fallbackDir);

            if (string.IsNullOrEmpty(resolved))
                resolved = fallbackDir;

            var normalized = NormalizePath(resolved);
            RememberIfChanged(normalized);
            return normalized;
        }

        private string FindProjectDirectoryCached(string solutionDir)
        {
            if (string.IsNullOrEmpty(solutionDir) || !Directory.Exists(solutionDir))
            {
                _cachedProjectSolutionDir = solutionDir;
                _cachedProjectDir = null;
                _projectCacheExpiresUtc = DateTime.UtcNow.AddSeconds(ProjectCacheSeconds);
                return null;
            }

            var now = DateTime.UtcNow;
            if (string.Equals(_cachedProjectSolutionDir, solutionDir, StringComparison.OrdinalIgnoreCase)
                && now < _projectCacheExpiresUtc)
            {
                return _cachedProjectDir;
            }

            var found = WorkspaceRootResolver.FindProjectDirectory(solutionDir);
            _cachedProjectSolutionDir = solutionDir;
            _cachedProjectDir = found;
            _projectCacheExpiresUtc = now.AddSeconds(ProjectCacheSeconds);
            return found;
        }

        private static string GetFallbackDirectory()
        {
            var home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (!string.IsNullOrEmpty(home) && Directory.Exists(home))
                return home;

            var documents = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
            if (!string.IsNullOrEmpty(documents) && Directory.Exists(documents))
                return documents;

            return Environment.CurrentDirectory;
        }

        private static void RememberIfChanged(string root)
        {
            if (string.IsNullOrEmpty(root))
                return;

            try
            {
                if (_lastWrittenRoot == null)
                {
                    var existing = ReadRememberedRoot();
                    if (!string.IsNullOrEmpty(existing))
                    {
                        try { _lastWrittenRoot = NormalizePath(existing); }
                        catch { _lastWrittenRoot = existing; }
                    }
                }

                if (string.Equals(_lastWrittenRoot, root, StringComparison.OrdinalIgnoreCase))
                    return;

                Directory.CreateDirectory(OpenCodeEnvironment.StudioDir);
                File.WriteAllText(LastRootPath, root);
                _lastWrittenRoot = root;
            }
            catch
            {
                // Запоминание последнего пути — best-effort, ошибка не должна ломать запуск.
            }
        }

        public static string ReadRememberedRoot()
        {
            try
            {
                return File.Exists(LastRootPath) ? File.ReadAllText(LastRootPath).Trim() : null;
            }
            catch { return null; }
        }

        private static string LastRootPath => Path.Combine(
            OpenCodeEnvironment.StudioDir, "last-project.txt");

        private string GetSolutionDirectory()
        {
            ThreadHelper.ThrowIfNotOnUIThread();

            try
            {
                var svc = _serviceProvider;

                var dte = (svc?.GetService(typeof(DTE)) as DTE2) ??
                    Package.GetGlobalService(typeof(DTE)) as DTE2;
                if (dte?.Solution != null && !string.IsNullOrEmpty(dte.Solution.FullName))
                {
                    return Path.GetDirectoryName(dte.Solution.FullName);
                }

                // Open Folder / решение без .sln: ориентируемся на каталог активного документа.
                var activeFile = dte?.ActiveDocument?.FullName;
                if (!string.IsNullOrEmpty(activeFile))
                {
                    var dir = Path.GetDirectoryName(activeFile);
                    if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                        return dir;
                }
            }
            catch
            {
                // DTE может быть недоступен (например, в тестах)
            }

            return null;
        }

        /// <summary>
        /// Приводит путь к прямым слэшам и делает его полным.
        /// </summary>
        public static string NormalizePath(string path)
        {
            if (string.IsNullOrEmpty(path))
                return path;

            string fullPath = Path.GetFullPath(path);
            return fullPath.Replace('\\', '/');
        }
    }
}
