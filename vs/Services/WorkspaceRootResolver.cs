using System;
using System.Collections.Generic;
using System.IO;

namespace OpenCodeJesk.Services
{
    /// <summary>
    /// Чистая логика поиска корня воркспейса: без DTE, WPF и настроек.
    /// Используется резолвером расширения и тестами.
    /// </summary>
    public static class WorkspaceRootResolver
    {
        private static readonly string[] WorkspaceMarkers = { ".git", "$tf", ".svn", ".hg" };

        private static readonly HashSet<string> SkippedDirectories = new HashSet<string>(
            new[] { "bin", "obj", "node_modules", "packages", ".vs", ".git", ".svn", ".hg", "$tf" },
            StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> ProjectExtensions = new HashSet<string>(
            new[] { ".csproj", ".vbproj", ".fsproj", ".vcxproj" },
            StringComparer.OrdinalIgnoreCase);

        private const int MaxVisitedDirectories = 5000;

        /// <summary>
        /// Поднимается вверх от каталога и возвращает ближайший каталог с маркером
        /// репозитория/воркспейса: .git (папка или файл), $tf, .svn или .hg.
        /// </summary>
        public static string FindWorkspaceRoot(string startDir)
        {
            if (string.IsNullOrWhiteSpace(startDir))
                return null;

            string current;
            try
            {
                current = Path.GetFullPath(startDir.Trim());
            }
            catch
            {
                return null;
            }

            while (!string.IsNullOrEmpty(current))
            {
                foreach (var marker in WorkspaceMarkers)
                {
                    var markerPath = Path.Combine(current, marker);
                    if (Directory.Exists(markerPath) || File.Exists(markerPath))
                        return current;
                }

                string parent;
                try
                {
                    parent = Path.GetDirectoryName(current);
                }
                catch
                {
                    break;
                }

                if (string.IsNullOrEmpty(parent) ||
                    string.Equals(parent, current, StringComparison.OrdinalIgnoreCase))
                    break;

                current = parent;
            }

            return null;
        }

        /// <summary>
        /// Разрешает путь своей папки: абсолютный либо относительный от папки решения.
        /// Пустая строка, отсутствие базы для относительного пути или некорректный путь — null.
        /// </summary>
        public static string ResolveCustomPath(string solutionDir, string customPath)
        {
            if (string.IsNullOrWhiteSpace(customPath))
                return null;

            var raw = customPath.Trim().Trim('"').Trim();
            if (string.IsNullOrEmpty(raw))
                return null;

            try
            {
                raw = Environment.ExpandEnvironmentVariables(raw);
                if (Path.IsPathRooted(raw))
                    return Path.GetFullPath(raw);

                if (string.IsNullOrWhiteSpace(solutionDir))
                    return null;

                return Path.GetFullPath(Path.Combine(solutionDir.Trim().Trim('"'), raw));
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Безопасно ищет каталог первого проекта (.csproj/.vbproj/.fsproj/.vcxproj)
        /// от папки решения. Пропускает служебные каталоги и не падает на ошибках доступа.
        /// </summary>
        public static string FindProjectDirectory(string solutionDir)
        {
            if (string.IsNullOrWhiteSpace(solutionDir))
                return null;

            string root;
            try
            {
                root = Path.GetFullPath(solutionDir.Trim());
            }
            catch
            {
                return null;
            }

            if (!Directory.Exists(root))
                return null;

            var queue = new Queue<string>();
            queue.Enqueue(root);
            var visited = 0;

            while (queue.Count > 0 && visited < MaxVisitedDirectories)
            {
                var dir = queue.Dequeue();
                visited++;

                try
                {
                    var files = Directory.GetFiles(dir);
                    Array.Sort(files, StringComparer.OrdinalIgnoreCase);
                    foreach (var file in files)
                    {
                        if (ProjectExtensions.Contains(Path.GetExtension(file)))
                            return dir;
                    }
                }
                catch
                {
                    // Недоступный каталог не должен ломать поиск остальных проектов.
                }

                try
                {
                    var children = Directory.GetDirectories(dir);
                    Array.Sort(children, StringComparer.OrdinalIgnoreCase);
                    foreach (var child in children)
                    {
                        var name = Path.GetFileName(child);
                        if (SkippedDirectories.Contains(name))
                            continue;

                        try
                        {
                            var attributes = File.GetAttributes(child);
                            if ((attributes & FileAttributes.ReparsePoint) != 0)
                                continue;
                        }
                        catch
                        {
                            continue;
                        }

                        queue.Enqueue(child);
                    }
                }
                catch
                {
                    // Аналогично: ошибка чтения подкаталогов не прерывает обход.
                }
            }

            return null;
        }

        /// <summary>
        /// Выбирает стартовую папку по режиму и цепочке fallback:
        /// режим → автокорень → папка решения → последняя → финальный fallback.
        /// </summary>
        public static string Resolve(
            StartDirectoryMode mode,
            string solutionDir,
            string customPath,
            string lastUsed,
            string projectDir,
            string fallbackDir)
        {
            var autoRoot = FindWorkspaceRoot(solutionDir);

            switch (mode)
            {
                case StartDirectoryMode.LastUsed:
                    var last = FirstExisting(lastUsed);
                    if (last != null) return last;
                    break;

                case StartDirectoryMode.SolutionDir:
                    var solution = FirstExisting(solutionDir);
                    if (solution != null) return solution;
                    break;

                case StartDirectoryMode.ProjectDir:
                    var project = FirstExisting(projectDir);
                    if (project != null) return project;
                    break;

                case StartDirectoryMode.CustomDir:
                    var custom = FirstExisting(ResolveCustomPath(solutionDir, customPath));
                    if (custom != null) return custom;
                    break;

                case StartDirectoryMode.GitRoot:
                    var root = FirstExisting(autoRoot);
                    if (root != null) return root;
                    break;
            }

            var fallbackAuto = FirstExisting(autoRoot);
            if (fallbackAuto != null) return fallbackAuto;

            var fallbackSolution = FirstExisting(solutionDir);
            if (fallbackSolution != null) return fallbackSolution;

            var fallbackLast = FirstExisting(lastUsed);
            if (fallbackLast != null) return fallbackLast;

            return FirstExisting(fallbackDir);
        }

        private static string FirstExisting(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            try
            {
                var full = Path.GetFullPath(path.Trim());
                return Directory.Exists(full) ? full : null;
            }
            catch
            {
                return null;
            }
        }
    }
}
