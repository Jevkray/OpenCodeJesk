<div align="center">

<img src="https://raw.githubusercontent.com/Jevkray/OpenCodeJesk/main/vs/Resources/PreviewImageJesk.png" width="240" alt="OpenCode Jesk — ИИ-агент для программирования в Visual Studio" />

# 🔵 OpenCode Jesk — ИИ-агент для кода прямо внутри Visual Studio

**OpenCode AI-агент — нативно внутри Visual Studio 2022 и 2026.**

*Превратите Visual Studio в мощную площадку для разработки с ИИ. Общайтесь с ИИ-ассистентом по коду, рефакторите, генерируйте тесты и выпускайте фичи быстрее — с настоящим агентом OpenCode, своими AI-провайдерами и моделями (OpenAI GPT / ChatGPT, Anthropic Claude, Google Gemini, xAI Grok, DeepSeek, Mistral, локальные LLM и другие), общей историей чатов с OpenCode CLI, поддержкой рабочих пространств Git / TFS / SVN и приватностью local-first.*

[![Marketplace](https://img.shields.io/visual-studio-marketplace/v/jevkray.OpenCodeJesk?label=marketplace&color=2A78FC)](https://marketplace.visualstudio.com/items?itemName=jevkray.OpenCodeJesk)
[![Установки](https://img.shields.io/visual-studio-marketplace/i/jevkray.OpenCodeJesk?color=2A78FC)](https://marketplace.visualstudio.com/items?itemName=jevkray.OpenCodeJesk)
[![Рейтинг](https://img.shields.io/visual-studio-marketplace/r/jevkray.OpenCodeJesk?color=2A78FC)](https://marketplace.visualstudio.com/items?itemName=jevkray.OpenCodeJesk)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-2022%20%7C%202026-2A78FC)
![Лицензия](https://img.shields.io/badge/license-MIT-2A78FC)
![.NET](https://img.shields.io/badge/.NET%20Framework-4.7.2-2A78FC)

**[English](README.md) · [Русский](README.ru.md)**

</div>

---

> **OpenCode + Visual Studio = OpenCode Jesk.** Если вы искали **расширение OpenCode для Visual Studio**, **ИИ-агента для программирования в Visual Studio**, **ИИ-ассистента по коду внутри VS**, **нейросеть для кода Claude / GPT / Gemini в Visual Studio** или **приватную альтернативу Copilot для Visual Studio** — это оно. Один клик, без вкладок браузера и копипаста: настоящий агент OpenCode прямо в вашей IDE.

> [!TIP]
> **Одно окружение — везде.** OpenCode Jesk использует те же данные, что OpenCode CLI и desktop-приложение — провайдеры, настройки, ключи и **все чаты** уже на месте. Никакой настройки и дублирования.

---

## 📸 Превью

![OpenCode Jesk — все версии панели](https://raw.githubusercontent.com/Jevkray/OpenCodeJesk/main/docs/images/preview-collage.png)
*OpenCode Jesk — все версии панели.*

---

## 🆕 Что нового

- **2.0.0.1** — **стартовая папка с учётом воркспейса** и исправления надёжности:
  - **Корень репозитория / воркспейса** определяет `.git` (папка или файл worktree), `$tf` (локальный TFS/TFVC-воркспейс), `.svn` и `.hg` — TFS, Azure DevOps Server и другие не-Git воркспейсы поддерживаются автоматически.
  - **Своя папка…** — режим стартовой папки с полем пути, кнопкой **Обзор…** и живым превью **Текущая папка**. Принимает абсолютный путь или путь относительно папки решения (`..\..`, кавычки, переменные `%ENV%`).
  - **Безопасный поиск папки проекта** (`.csproj`, `.vbproj`, `.fsproj`, `.vcxproj`) пропускает `bin`, `obj`, `node_modules`, `packages` и VCS-каталоги, устойчив к ошибкам доступа и кэшируется.
  - **Fallback для Open Folder** — если `.sln` нет, используется папка активного документа.
  - **Смена стартовой папки применяется сразу** — сервер перезапускается в выбранном каталоге, панель перезагружается в режиме Web или CLI.
  - **Исправлено** — проверка пути сервера больше не перезаписывает корень воркспейса; более понятные fallback’и; нет повторных записей последнего пути; неверные сохранённые значения безопасно откатываются к корню репозитория/воркспейса.
- **2.0.0.0** — **Quick Start** (открывается при первом запуске) с установкой OpenCode CLI **v2 + v1** в один клик, живым логом npm, нелинейным прогресс-баром, кнопкой Cancel и зелёным завершением; вкладка **Sponsorship / Contacts** с QR-кошельками TON/BTC/ETH; вкладка **Updates** с карточкой отзыва, попапом оценки и журналом «What's new»; **синяя палитра**, иконки и всегда тёмные окна; глубокий внутренний рефакторинг и исправления переключения v1↔v2, смены версии CLI, установки npm и полировки UI.
- **1.2.0** — режимы **Desktop (Web)** и **CLI (терминал)** в одной панели; общий чат между режимами; отдельное окно **Settings**; авто-открытие при открытии решения; **масштаб веб-панели**; шрифт/размер/курсор/история терминала; порт/аргументы/остановка сервера по простою; обновления из Marketplace; поддержка **v1 / v2 preview**; безопасный импорт с резервными копиями.
- **1.1.5.1** — надёжнее **Open Extension Manager**; окно обновления скрывается до следующего перезапуска Visual Studio при любом действии.
- **1.1.5** — закрытие окна обновления скрывает его до следующего перезапуска; «Open Extension Manager» открывает менеджер расширений Visual Studio.
- **1.1.4** — фоновая проверка обновлений расширения и OpenCode CLI с компактным тёмным окном и кнопками **Open Extension Manager / Marketplace page / Not now**; новая настройка **Check for new versions**.

**Полная история изменений (EN / RU):** [UPDATES.md](UPDATES.md)

---

## ✨ Почему ставят OpenCode Jesk

- 🧠 **Настоящий OpenCode, а не клон** — полный официальный веб-UI **OpenCode AI-агента**, встроенный в Visual Studio через WebView2. Никаких игрушечных чат-сайдбаров и переписывания — настоящий агент, инструменты, MCP-серверы и экосистема провайдеров.
- 🤖 **Свои AI-модели** — работает с **OpenAI (GPT / ChatGPT), Anthropic (Claude), Google (Gemini), xAI (Grok), DeepSeek, Mistral, OpenRouter, Ollama, LM Studio, локальными LLM** и любыми другими провайдерами OpenCode. Свои API-ключи, подписки или локальные модели — без привязки к одному вендору.
- 💬 **ИИ-ассистент по коду в IDE** — спрашивайте о кодовой базе, объясняйте legacy-код, генерируйте фичи, рефакторите, пишите юнит-тесты, исправляйте баги, делайте code review и запускайте agentic-задачи, не покидая Visual Studio.
- 🎯 **C# / .NET / C++ / веб-разработка** — работает с любым решением Visual Studio: **.NET, ASP.NET, C#, C++, VB.NET, F#, Unity, MSBuild, CMake** и смешанные репозитории.
- 🔀 **OpenCode v1 и v2 (preview)** — переключение в настройках и в **Tools → Options → OpenCode Jesk**; автоопределение `opencode2` и HTTP Basic Auth сервера v2.
- 🔄 **Общая история с OpenCode CLI и Desktop** — те же чаты, настройки, провайдеры и ключи в **OpenCode CLI**, **OpenCode desktop** и каждом окне Visual Studio. Продолжайте диалог, начатый в терминале, прямо в Visual Studio.
- 🗂️ **Стартовая папка с учётом воркспейса** — по умолчанию корень репозитория/воркспейса открытого решения: **Git, GitHub, GitLab, Bitbucket, Azure DevOps, TFS/TFVC, SVN, Mercurial** — либо папка решения. Также доступны папка проекта, своя папка и относительные пути (`..\..`) для монорепозиториев и вложенных воркспейсов.
- ⌨️ **Desktop (Web) или CLI (терминал)** — полный **OpenCode Web UI** в док-панели или чистый **встроенный терминал** с уже запущенным OpenCode CLI в той же панели. Оба режима поддерживают v1 и v2.
- 📥 **Быстрая настройка и импорт** — установка OpenCode CLI **v1 и v2** из Quick Start, импорт настроек, тем, провайдеров, ключей и истории чатов с резервными копиями.
- 📈 **Расход и лимиты в один клик** — **OpenCode Console** прямо в панели: реальные траты токенов и лимиты аккаунта без переключения в браузер.
- 🔁 **Авто-переподключение** — само восстанавливает сессию при обрыве связи с локальным сервером.
- 🔒 **Local-first и privacy-first** — сервер слушает только `127.0.0.1`, ключи остаются в окружении OpenCode, **ноль телеметрии и аналитики**. С локальными LLM можно работать в офлайн-дружелюбном режиме.
- 🪶 **Лёгкий и бесплатный** — один небольшой **VSIX** для **Visual Studio 2022 и Visual Studio 2026**, открытый исходный код по **MIT License**, без телеметрии и вендор-лока.
- 🚀 **Быстрее, чем переключать окна** — без вкладок браузера, поиска терминала и копипаста между IDE и ChatGPT/Claude. Одна док-панель, один рабочий процесс, полный контекст проекта.

---

## 🧩 Кому подходит

- Разработчикам, которые хотят **OpenCode внутри Visual Studio**, а не в отдельном терминале или браузере.
- Командам на **Visual Studio 2022 / 2026**, **.NET**, **C#**, **C++** и смешанных решениях.
- Тем, кто использует **Git, GitHub, Azure DevOps, TFS/TFVC, SVN или Mercurial** с вложенными репозиториями и монорепозиториями.
- Пользователям **OpenAI GPT / ChatGPT, Anthropic Claude, Google Gemini, локальных LLM (Ollama, LM Studio)** со своими ключами и моделями.
- Тем, кто ценит приватность и ищет **local-first ИИ-ассистента** с **нулевой телеметрией**.
- Любителям **agentic coding, vibe coding, ИИ-парного программирования, генерации кода, рефакторинга и тестов** прямо в IDE.

---

## 🚀 Быстрый старт

```text
  Вид      →  Другие окна        →  OpenCode Jesk          🔹 ИИ-агент
  Сервис   →  OpenCode Jesk Settings                       📥 Quick Start и настройки
```

> **Требование:** [OpenCode CLI](https://opencode.ai) (v1 или v2 preview) должен быть установлен и доступен в `PATH`. Вкладка **Quick Start** установит его за вас.

1. Установите **OpenCode Jesk** из Visual Studio Marketplace и перезапустите Visual Studio.
2. Откройте **Tools → OpenCode Jesk Settings**, установите OpenCode CLI через **Quick Start** и выберите **v1** или **v2**.
3. Выберите **Desktop (Web)** или **CLI**, нажмите **Открыть панель OpenCode** и начните первую ИИ-сессию.

<details>
<summary><b>📦 Варианты установки</b></summary>

**Из Visual Studio Marketplace (рекомендуется)**

1. В Visual Studio откройте **Расширения → Управление расширениями**.
2. Найдите **OpenCode Jesk** и установите.
3. Перезапустите Visual Studio.

**Из VSIX-файла**

1. Скачайте последний `OpenCodeJesk-x.y.z.vsix` в [Releases](https://github.com/Jevkray/OpenCodeJesk/releases).
2. Закройте все окна Visual Studio и дважды кликните по файлу.

</details>

---

## ⌨️ Web и CLI

Режим выбирается в **Settings → Interface**: **Desktop (Web)** или **CLI**. Переключателя в самой панели нет. Настройка **Use OpenCode v2.x (preview)** независима и действует на оба режима. CLI показывает простое окно терминала с уже запущенным OpenCode — без хрома терминала Visual Studio — запускаемого автоматически в каталоге текущего проекта. Visual Studio сохраняет положение и размер док-панели.

Оба режима подключаются к одному аутентифицированному серверу. Чат, выбранный в Web, можно продолжить в CLI. История общая в пределах выбранной версии OpenCode; автоматической конвертации БД v1/v2 нет.

---

## ⚙️ Стартовая папка и воркспейсы

Настройка в **Settings → Terminal → Start directory**:

- **Корень репозитория / воркспейса** — поднимается вверх от папки решения и находит ближайший маркер `.git`, `$tf` (TFS/TFVC), `.svn` или `.hg`. Работает с Git, GitHub/GitLab/Bitbucket, worktree, локальными TFS/Azure DevOps-воркспейсами и вложенными решениями.
- **Папка решения** — папка, где лежит `.sln`.
- **Папка проекта (.csproj/…)** — первая папка проекта (`.csproj`, `.vbproj`, `.fsproj`, `.vcxproj`), найденная безопасно под решением, с пропуском `bin`/`obj` и папок зависимостей.
- **Своя папка…** — абсолютный путь или путь относительно папки решения (например `..\..`), либо кнопка **Обзор…**. Живое превью показывает итоговую папку и предупреждает, если её нет.
- **Последняя** — последний вычисленный корень.

Смена стартовой папки перезапускает сервер OpenCode в новом рабочем каталоге и сразу перезагружает панель. Сохранённое значение проверяется и безопасно откатывается к корню репозитория/воркспейса, если папка недоступна.

---

## 🔗 Синхронизация истории чатов

OpenCode хранит каждую сессию **в привязке к каталогу проекта**, в котором она создана. OpenCode Jesk использует те же данные, что OpenCode CLI и desktop-приложение, поэтому все чаты уже доступны — но сгруппированы по пути проекта.

> [!IMPORTANT]
> Если проект находится по **другому абсолютному пути**, чем при создании чатов (другой диск, другое имя пользователя, перемещённая или переименованная папка), сессии останутся привязаны к исходному пути. **Приведите пути проектов в соответствие — и всё синхронизируется.**

1. Открывайте каждый проект по **тому же абсолютному пути**, что использовался изначально — например `C:\Users\<вы>\source\repos\MyApp`.
2. Если путь изменился — верните проект на место либо перенесите старые данные через **Tools → OpenCode Jesk Settings**, указав папку с исходным `opencode.db`.
3. Переоткройте окно-инструмент — сессии появятся у нужного проекта.

Как только пути совпадают, **все чаты синхронизируются** между CLI, desktop-приложением и всеми окнами Visual Studio. 🎉

---

## ❓ FAQ

**Как использовать OpenCode в Visual Studio?**  
Установите OpenCode Jesk из Visual Studio Marketplace, откройте **Tools → OpenCode Jesk Settings → Quick Start**, установите OpenCode CLI при необходимости и откройте панель через **View → Other Windows → OpenCode Jesk**.

**OpenCode Jesk — это альтернатива GitHub Copilot?**  
Это инструмент другого типа: OpenCode Jesk встраивает открытый **агент OpenCode** в Visual Studio с вашими провайдерами и моделями, полноценными agentic-сценариями и общей историей с OpenCode CLI. Можно использовать OpenAI, Anthropic Claude, Google Gemini, локальные LLM и других провайдеров — или работать вместе с другими инструментами.

**Можно использовать Claude, GPT, Gemini или локальные LLM?**  
Да. Поддерживаются любые провайдеры и модели OpenCode: OpenAI GPT / ChatGPT, Anthropic Claude, Google Gemini, xAI Grok, DeepSeek, Mistral, OpenRouter, Ollama, LM Studio, локальные модели и кастомные OpenAI-совместимые эндпоинты.

**Работает с Visual Studio 2022 и 2026?**  
Да — один VSIX поддерживает **Visual Studio 2022** и **Visual Studio 2026** на Windows.

**Поддерживаются Git, TFS/TFVC, SVN и монорепозитории?**  
Да. Режим корня репозитория/воркспейса определяет `.git`, `$tf`, `.svn` и `.hg`, а **Своя папка** принимает абсолютные и относительные пути (`..\..`) для любых TFS, SVN и монорепозиториев.

**OpenCode Jesk бесплатный?**  
Да — расширение бесплатное, с открытым исходным кодом по MIT License. Платить нужно только AI-провайдеру либо использовать локальные модели бесплатно.

**Мой код куда-то отправляется?**  
OpenCode Jesk работает локально на loopback и **не имеет телеметрии и аналитики**. Запросы к AI-провайдерам делает OpenCode с вашими аккаунтом/ключами; с локальными моделями всё может оставаться на вашей машине.

**Работает офлайн?**  
С локальным LLM-провайдером (например Ollama или LM Studio) и локальными моделями — да, расширение и сервер работают локально. Облачным моделям нужен интернет.

**Где хранятся чаты?**  
В тех же данных OpenCode, что у OpenCode CLI и desktop-приложения, поэтому история общая автоматически. OpenCode Jesk ничего не дублирует.

---

## ⚙️ Настройки

![OpenCode Jesk — Настройки: все вкладки](https://raw.githubusercontent.com/Jevkray/OpenCodeJesk/main/docs/images/settings-collage.png)
*Настройки: все вкладки.*

Всё настраивается в одном аккуратном тёмном окне Settings: режим интерфейса, версия OpenCode v1/v2, масштаб веб-панели, шрифт/размер/курсор/история терминала, стартовая папка, аргументы CLI, путь к бинарнику сервера, порт, дополнительные аргументы serve, остановка по простою, канал обновлений и импорт.

---

## 🛡️ Приватность

- 🖧 сервер слушает только `127.0.0.1`
- 🔑 ключи хранит сам OpenCode в вашем окружении
- 🚫 нет телеметрии и аналитики
- 📈 оверлей использования входит в OpenCode Console и читает расход и лимиты с `opencode.ai` по вашей сессионной cookie (хранится зашифрованной через DPAPI) — другие данные наружу не уходят
- 🧠 свои модели: облачные провайдеры или **локальные LLM** — на ваш выбор

---

## 🧱 Архитектура

```text
 ┌──────────────────────────────────────────────────────────────┐
 │  OpenCodeJeskPackage            пакет VS и команды           │
 ├──────────────────────────────────────────────────────────────┤
 │  ServerController                жизненный цикл сервера       │
 │    ├── OpenCodeServerService      запускает `opencode serve`  │
 │    ├── OpenCodeSessionService     API /session, /project      │
 │    ├── ConnectionMonitor          периодические проверки      │
 │    └── ProcessBinding             завершается вместе с VS     │
 ├──────────────────────────────────────────────────────────────┤
 │  OpenCodeToolWindowControl        хост WebView2               │
 │    └── открывает http://127.0.0.1:<port>/ (главная веб-UI)   │
 ├──────────────────────────────────────────────────────────────┤
 │  WorkspaceRootResolver            .git / $tf / .svn / .hg     │
 │  SettingsWindow / ImportService   настройки и мастер импорта  │
 │    └── OpenCodeEnvironment / Log                              │
 └──────────────────────────────────────────────────────────────┘
```

> [!TIP]
> **Принципы дизайна**
> - **Без прокси** — WebView2 работает с реальным адресом сервера, оригинальный UI не ломается.
> - **Общие данные** — запуск в вашем стандартном окружении, синхронно с CLI и desktop.
> - **Один сервер на машину** — все окна Visual Studio используют один сервер OpenCode.
> - **Локально по умолчанию** — только loopback, исходящих запросов нет, кроме ваших провайдеров.

---

## 🔨 Сборка из исходников

| Компонент | Версия |
|---|---|
| 🖥️ Visual Studio | 2022 и 2026 |
| ⚡ OpenCode CLI | v1 и v2 (preview), установлен и в `PATH` |
| 🛠️ .NET SDK *(сборка из исходников)* | .NET 10 |
| 🌐 WebView2 Runtime | входит в Windows 10/11 и VS |

```bash
git clone https://github.com/Jevkray/OpenCodeJesk.git
cd OpenCodeJesk
dotnet build vs/OpenCodeJesk.csproj -c Release
```

VSIX появится в `vs/bin/Release/net472/OpenCodeJesk.vsix`. Для отладки откройте `OpenCodeJesk.sln` и нажмите **F5** (экспериментальный экземпляр). 🧪

**Проверка:** соберите Release, затем выполните:

```powershell
powershell -ExecutionPolicy Bypass -File tests/Run-PureLogicSmoke.ps1
powershell -ExecutionPolicy Bypass -File tests/Run-TerminalSmoke.ps1
```

`PureLogicSmoke` проверяет настройки, резолвер корня воркспейса, локализацию, разбор URL сессий и changelog. `TerminalSmoke` использует изолированные тестовые данные и покрывает терминал (ConPTY), общие сессии v1/v2 и отображение терминала в WebView2.

---

## 💬 Контакты и поддержка

- 📨 Telegram: https://t.me/eugenekray
- ✉️ Email: krasovskyworks@gmail.com
- 💙 Поддержать проект: https://boosty.to/jevkray
- 🐙 Исходники и issues: https://github.com/Jevkray/OpenCodeJesk
- 📜 Полная история изменений: https://github.com/Jevkray/OpenCodeJesk/blob/main/UPDATES.md
- 🛒 Marketplace: https://marketplace.visualstudio.com/items?itemName=jevkray.OpenCodeJesk

---

## 📜 Лицензия

Распространяется по лицензии [MIT](LICENSE).

---

**Поисковые ключевые слова и теги:** OpenCode, OpenCode Jesk, OpenCode Visual Studio, расширение OpenCode, ИИ-расширение Visual Studio, ИИ-агент для Visual Studio, ИИ-ассистент Visual Studio, ИИ-парное программирование, Visual Studio 2022, Visual Studio 2026, VS 2022, VS 2026, AI coding assistant, AI code assistant, AI pair programming, ИИ-агент, agentic coding, vibe coding, генерация кода, рефакторинг кода, генерация юнит-тестов, code review, объяснение legacy-кода, нейросеть для кода, ИИ для программирования, LLM, большая языковая модель, локальная LLM, локальные модели, офлайн-ассистент, Ollama, LM Studio, OpenRouter, OpenAI, ChatGPT, GPT, Anthropic, Claude, Google Gemini, DeepSeek, Mistral, xAI Grok, свои API-ключи, альтернатива Copilot, аналог GitHub Copilot, чат с ИИ в IDE, AI-чат в Visual Studio, WebView2, док-панель, терминал, CLI, терминальный агент, OpenCode CLI, OpenCode v1, OpenCode v2, MCP, Model Context Protocol, Git, GitHub, GitLab, Bitbucket, worktree, монорепозиторий, TFS, TFVC, Azure DevOps, Azure DevOps Server, SVN, Subversion, Mercurial, корень воркспейса, папка решения, своя папка, C#, .NET, ASP.NET, C++, VB.NET, F#, Unity, MSBuild, CMake, продуктивность разработчика, помощник программиста, pair programmer, privacy-first, local-first, без телеметрии, открытый исходный код, MIT, бесплатное расширение Visual Studio, лёгкий VSIX, Windows, чат по кодовой базе, ИИ по коду, агент для написания кода.
