using System;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using OpenCodeJesk.Services;

// Проверка чистой логики сервисов расширения (без UI и без сервера).
public static class PureLogicSmoke
{
    public static int Main()
    {
        try
        {
            CheckSettingsApply();
            CheckSettingsDefaults();
            CheckStartDirectorySettings();
            CheckWorkspaceRootResolver();
            CheckSessionUrl();
            CheckChangelog();
            CheckLocalization();
            Console.WriteLine("PASS pure logic: settings, start directory resolver, session URL, changelog, localization");
            return 0;
        }
        catch (Exception ex)
        {
            var inner = ex is TargetInvocationException && ex.InnerException != null ? ex.InnerException : ex;
            Console.Error.WriteLine("FAIL " + inner.Message);
            return 1;
        }
    }

    private static void Assert(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void CheckSettingsApply()
    {
        // Объект без вызова конструктора: базовый тип DialogPage тянет за собой VS SDK.
        var settings = (SpendSettings)FormatterServices.GetUninitializedObject(typeof(SpendSettings));
        try
        {
            var form = new SettingsForm
            {
                PortText = "99999",
                ScrollbackText = "10",
                UpdateMinutesText = "0",
                InterfaceIndex = 1,
                RussianLanguage = true,
            };
            SettingsEditor.Apply(form, settings);

            Assert(settings.PreferredPort == 65535, "Порт 99999 должен клампиться в 65535, а не " + settings.PreferredPort);
            Assert(settings.TerminalScrollback == 500, "Scrollback 10 должен подняться до 500, а не " + settings.TerminalScrollback);
            Assert(settings.UpdateCheckMinutes == 5, "UpdateCheckMinutes 0 должен стать 5, а не " + settings.UpdateCheckMinutes);
            Assert(settings.InterfaceMode == InterfaceMode.CLI, "InterfaceIndex=1 должен дать CLI");
            Assert(settings.Language == "ru", "RussianLanguage=true должен дать ru, а не " + settings.Language);

            var bad = new SettingsForm { PortText = "abc" };
            SettingsEditor.Apply(bad, settings);
            Assert(settings.PreferredPort == 4096, "Нечисловой порт должен дать fallback 4096, а не " + settings.PreferredPort);
        }
        finally
        {
            GC.SuppressFinalize(settings);
        }
    }

    private static void CheckSettingsDefaults()
    {
        var form = SettingsEditor.FromSettings(null);
        Assert(form.WebZoom == 100, "Дефолтный WebZoom должен быть 100, а не " + form.WebZoom);
        Assert(form.PortText == "4096", "Дефолтный порт должен быть 4096, а не " + form.PortText);
        Assert(form.FontFamily == "Consolas", "Дефолтный шрифт должен быть Consolas, а не " + form.FontFamily);
    }

    private static void CheckStartDirectorySettings()
    {
        var empty = SettingsEditor.FromSettings(null);
        Assert(empty.StartDirectoryIndex == 0, "Дефолтный режим стартовой папки должен быть 0, а не " + empty.StartDirectoryIndex);
        Assert(empty.CustomStartDirectory == "", "Дефолтная своя папка должна быть пустой");

        var settings = (SpendSettings)FormatterServices.GetUninitializedObject(typeof(SpendSettings));
        try
        {
            var form = new SettingsForm
            {
                StartDirectoryIndex = (int)StartDirectoryMode.CustomDir,
                CustomStartDirectory = "  ..\\..  ",
            };
            SettingsEditor.Apply(form, settings);
            Assert(settings.StartDirectory == StartDirectoryMode.CustomDir, "Индекс 4 должен дать CustomDir");
            Assert(settings.CustomStartDirectory == "..\\..", "Своя папка должна тримиться, а не " + settings.CustomStartDirectory);

            var roundTrip = SettingsEditor.FromSettings(settings);
            Assert(roundTrip.StartDirectoryIndex == (int)StartDirectoryMode.CustomDir, "Round-trip режима CustomDir сломан");
            Assert(roundTrip.CustomStartDirectory == "..\\..", "Round-trip своей папки сломан");

            SettingsEditor.Apply(new SettingsForm { StartDirectoryIndex = 99 }, settings);
            Assert(settings.StartDirectory == StartDirectoryMode.GitRoot, "Неизвестный индекс должен откатываться к GitRoot");
        }
        finally
        {
            GC.SuppressFinalize(settings);
        }
    }

    private static void CheckWorkspaceRootResolver()
    {
        var baseDir = Path.Combine(Path.GetTempPath(), "OpenCodeJesk-Test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(baseDir);
        try
        {
            // .git папка, вложенный каталог
            var gitRoot = Path.Combine(baseDir, "git-dir");
            Directory.CreateDirectory(Path.Combine(gitRoot, ".git"));
            var gitDeep = Path.Combine(gitRoot, "src", "app");
            Directory.CreateDirectory(gitDeep);
            Assert(PathEquals(WorkspaceRootResolver.FindWorkspaceRoot(gitDeep), gitRoot), "Не найден .git-корень (папка)");

            // .git файл (worktree/submodule)
            var gitFileRoot = Path.Combine(baseDir, "git-file");
            Directory.CreateDirectory(gitFileRoot);
            File.WriteAllText(Path.Combine(gitFileRoot, ".git"), "gitdir: elsewhere");
            var gitFileDeep = Path.Combine(gitFileRoot, "a", "b");
            Directory.CreateDirectory(gitFileDeep);
            Assert(PathEquals(WorkspaceRootResolver.FindWorkspaceRoot(gitFileDeep), gitFileRoot), "Не найден .git-корень (файл)");

            // Остальные маркеры
            CheckMarker(baseDir, "$tf", "tfs");
            CheckMarker(baseDir, ".svn", "svn");
            CheckMarker(baseDir, ".hg", "hg");

            // Ближайший маркер
            var outer = Path.Combine(baseDir, "outer");
            Directory.CreateDirectory(Path.Combine(outer, ".git"));
            var inner = Path.Combine(outer, "inner");
            Directory.CreateDirectory(Path.Combine(inner, ".hg"));
            var innerDeep = Path.Combine(inner, "src");
            Directory.CreateDirectory(innerDeep);
            Assert(PathEquals(WorkspaceRootResolver.FindWorkspaceRoot(innerDeep), inner), "Должен выбираться ближайший маркер");

            // Нет маркеров
            var noMarkers = Path.Combine(baseDir, "no-markers", "a", "b");
            Directory.CreateDirectory(noMarkers);
            Assert(WorkspaceRootResolver.FindWorkspaceRoot(noMarkers) == null, "Без маркеров должен быть null");
            Assert(WorkspaceRootResolver.FindWorkspaceRoot("") == null, "Пустой путь должен давать null");

            // Custom path: абсолютный, относительный, кавычки, переменная окружения
            var solution = Path.Combine(baseDir, "work", "Main", "App.sln-dir");
            Directory.CreateDirectory(solution);
            var customAbs = Path.Combine(baseDir, "workspace-root");
            Directory.CreateDirectory(customAbs);
            Assert(PathEquals(WorkspaceRootResolver.ResolveCustomPath(solution, customAbs), customAbs), "Абсолютный custom-путь не разрешился");
            Assert(PathEquals(WorkspaceRootResolver.ResolveCustomPath(solution, "..\\.."), Path.Combine(baseDir, "work")), "Относительный custom-путь ..\\.. не разрешился");
            Assert(PathEquals(WorkspaceRootResolver.ResolveCustomPath(solution, "  \"..\\..\"  "), Path.Combine(baseDir, "work")), "Кавычки/пробелы в custom-пути не обработаны");
            Assert(WorkspaceRootResolver.ResolveCustomPath(null, "..\\..") == null, "Относительный путь без решения должен быть null");
            Assert(WorkspaceRootResolver.ResolveCustomPath(solution, "   ") == null, "Пустой custom-путь должен быть null");

            var envDir = Path.Combine(baseDir, "env-custom");
            Directory.CreateDirectory(envDir);
            Environment.SetEnvironmentVariable("OPENCODEJESK_TEST_ROOT", envDir);
            try
            {
                Assert(PathEquals(WorkspaceRootResolver.ResolveCustomPath(solution, "%OPENCODEJESK_TEST_ROOT%"), envDir), "Переменная окружения в custom-пути не раскрылась");
            }
            finally
            {
                Environment.SetEnvironmentVariable("OPENCODEJESK_TEST_ROOT", null);
            }

            // Поиск проекта: пропуск bin/obj/node_modules, поддержка разных расширений
            var projSolution = Path.Combine(baseDir, "proj-solution");
            Directory.CreateDirectory(Path.Combine(projSolution, "obj"));
            File.WriteAllText(Path.Combine(projSolution, "obj", "Ignored.csproj"), "");
            Directory.CreateDirectory(Path.Combine(projSolution, "node_modules", "pkg"));
            File.WriteAllText(Path.Combine(projSolution, "node_modules", "pkg", "Ignored.csproj"), "");
            var realProjectDir = Path.Combine(projSolution, "src", "App");
            Directory.CreateDirectory(realProjectDir);
            File.WriteAllText(Path.Combine(realProjectDir, "App.csproj"), "");
            Assert(PathEquals(WorkspaceRootResolver.FindProjectDirectory(projSolution), realProjectDir), "Поиск проекта не пропустил служебные каталоги или не нашёл csproj");

            var vbSolution = Path.Combine(baseDir, "vb-solution");
            var vbProjectDir = Path.Combine(vbSolution, "VbApp");
            Directory.CreateDirectory(vbProjectDir);
            File.WriteAllText(Path.Combine(vbProjectDir, "VbApp.vbproj"), "");
            Assert(PathEquals(WorkspaceRootResolver.FindProjectDirectory(vbSolution), vbProjectDir), "Поиск проекта не нашёл vbproj");

            Assert(WorkspaceRootResolver.FindProjectDirectory(Path.Combine(baseDir, "missing")) == null, "Несуществующий каталог проекта должен давать null");

            // Resolve: режимы и fallback-цепочка
            var resolveBase = Path.Combine(baseDir, "resolve");
            var workspaceRoot = Path.Combine(resolveBase, "repo");
            Directory.CreateDirectory(Path.Combine(workspaceRoot, "$tf"));
            var resolveSolution = Path.Combine(workspaceRoot, "Main", "App");
            Directory.CreateDirectory(resolveSolution);
            var customDir = Path.Combine(resolveBase, "custom");
            Directory.CreateDirectory(customDir);
            var lastDir = Path.Combine(resolveBase, "last");
            Directory.CreateDirectory(lastDir);
            var projectDir = Path.Combine(resolveSolution, "Proj");
            Directory.CreateDirectory(projectDir);
            var fallbackDir = Path.Combine(resolveBase, "fallback");
            Directory.CreateDirectory(fallbackDir);

            Assert(PathEquals(WorkspaceRootResolver.Resolve(StartDirectoryMode.GitRoot, resolveSolution, "", "", null, fallbackDir), workspaceRoot), "GitRoot/workspace должен найти $tf-корень");
            Assert(PathEquals(WorkspaceRootResolver.Resolve(StartDirectoryMode.SolutionDir, resolveSolution, "", "", null, fallbackDir), resolveSolution), "SolutionDir должен вернуть папку решения");
            Assert(PathEquals(WorkspaceRootResolver.Resolve(StartDirectoryMode.ProjectDir, resolveSolution, "", "", projectDir, fallbackDir), projectDir), "ProjectDir должен вернуть папку проекта");
            Assert(PathEquals(WorkspaceRootResolver.Resolve(StartDirectoryMode.LastUsed, resolveSolution, "", lastDir, null, fallbackDir), lastDir), "LastUsed должен вернуть сохранённый путь");
            Assert(PathEquals(WorkspaceRootResolver.Resolve(StartDirectoryMode.CustomDir, resolveSolution, customDir, "", null, fallbackDir), customDir), "CustomDir должен вернуть свою папку");
            Assert(PathEquals(WorkspaceRootResolver.Resolve(StartDirectoryMode.CustomDir, resolveSolution, "missing-folder", "", null, fallbackDir), workspaceRoot), "Неверный CustomDir должен откатываться к авто-корню");
            Assert(PathEquals(WorkspaceRootResolver.Resolve(StartDirectoryMode.SolutionDir, Path.Combine(resolveBase, "missing-solution"), "", "", null, fallbackDir), fallbackDir), "Несуществующая папка решения должна откатываться к fallback");
            Assert(PathEquals(WorkspaceRootResolver.Resolve(StartDirectoryMode.LastUsed, resolveSolution, "", Path.Combine(resolveBase, "missing-last"), null, fallbackDir), workspaceRoot), "Неверный LastUsed должен откатываться к авто-корню");
        }
        finally
        {
            try { if (Directory.Exists(baseDir)) Directory.Delete(baseDir, true); } catch { }
        }
    }

    private static void CheckMarker(string baseDir, string marker, string name)
    {
        var root = Path.Combine(baseDir, name + "-root");
        Directory.CreateDirectory(Path.Combine(root, marker));
        var deep = Path.Combine(root, "x", "y");
        Directory.CreateDirectory(deep);
        Assert(PathEquals(WorkspaceRootResolver.FindWorkspaceRoot(deep), root), "Не найден маркер " + marker);
    }

    private static bool PathEquals(string actual, string expected)
    {
        if (actual == null || expected == null) return false;
        return string.Equals(
            Path.GetFullPath(actual).TrimEnd('\\', '/'),
            Path.GetFullPath(expected).TrimEnd('\\', '/'),
            StringComparison.OrdinalIgnoreCase);
    }

    private static void CheckSessionUrl()
    {
        // SessionUrlParser внутренний — вызываем через рефлексию.
        var type = typeof(SettingsEditor).Assembly.GetType("OpenCodeJesk.Services.SessionUrlParser");
        Assert(type != null, "Тип SessionUrlParser не найден");
        var method = type.GetMethod("Parse", BindingFlags.Public | BindingFlags.Static);
        Assert(method != null, "Метод SessionUrlParser.Parse не найден");
        Func<string, string, Tuple<string, string>> parse = (url, baseUrl) =>
            (Tuple<string, string>)method.Invoke(null, new object[] { url, baseUrl });

        const string server = "http://127.0.0.1:4096";
        // Qzpc — base64 от "C:\".
        var ok = parse("http://127.0.0.1:4096/Qzpc/session/ses_abc", server);
        Assert(ok != null && ok.Item2 == "ses_abc", "Валидный URL должен дать session ses_abc");

        Assert(parse("http://evil.example/Qzpc/session/ses_abc", server) == null, "Чужой хост должен дать null");
        Assert(parse("http://127.0.0.1:4096/Qzpc/session/abc", server) == null, "URL без ses_ должен дать null");
    }

    private static void CheckChangelog()
    {
        var blocks = ChangelogService.Parse("[1.2.0]: https://example\n## [1.2.0]\n### Added\n- item");
        Assert(blocks.Count == 3, "Должно быть 3 блока (ссылка-сноска не считается), а не " + blocks.Count);
        Assert(blocks[0].Kind == ChangelogBlockKind.Version && blocks[0].Text == "[1.2.0]", "Первый блок должен быть версия [1.2.0]");
        Assert(blocks[1].Kind == ChangelogBlockKind.Category && blocks[1].Text == "Added", "Второй блок должен быть категория Added");
        Assert(blocks[2].Kind == ChangelogBlockKind.Bullet && blocks[2].Text == "item", "Третий блок должен быть пункт item");
    }

    private static void CheckLocalization()
    {
        Assert(Localization.Get("nonexistent.key") == "nonexistent.key", "Отсутствующий ключ должен вернуть сам ключ");

        var keys = new[]
        {
            "combo.startdir.0", "combo.startdir.1", "combo.startdir.2", "combo.startdir.3", "combo.startdir.4",
            "terminal.startdir.desc", "terminal.startdir.browse", "terminal.startdir.custom.hint",
            "terminal.startdir.current", "terminal.startdir.invalid"
        };
        var previous = Localization.IsRussian;
        try
        {
            foreach (var russian in new[] { false, true })
            {
                Localization.IsRussian = russian;
                foreach (var key in keys)
                {
                    var value = Localization.Get(key);
                    Assert(value != key && !string.IsNullOrWhiteSpace(value),
                        "Нет локализации для ключа " + key + " (ru=" + russian + ")");
                }
            }
        }
        finally
        {
            Localization.IsRussian = previous;
        }
    }
}
