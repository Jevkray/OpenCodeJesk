<div align="center">

<img src="https://raw.githubusercontent.com/Jevkray/OpenCodeJesk/main/vs/Resources/PreviewImageJesk.png" width="240" alt="OpenCode Jesk — AI coding agent for Visual Studio" />

# 🔵 OpenCode Jesk — The AI Coding Agent That Lives Inside Visual Studio

**The OpenCode AI coding agent — natively inside Visual Studio 2022 and 2026.**

*Turn Visual Studio into an AI-powered development powerhouse. Chat with an AI coding assistant, refactor code, generate tests and ship features faster — with the real OpenCode agent, your own AI providers and models (OpenAI GPT / ChatGPT, Anthropic Claude, Google Gemini, xAI Grok, DeepSeek, Mistral, local LLMs and more), shared chat history with the OpenCode CLI, full Git / TFS / SVN workspace support and local-first privacy.*

[![Marketplace](https://img.shields.io/visual-studio-marketplace/v/jevkray.OpenCodeJesk?label=marketplace&color=2A78FC)](https://marketplace.visualstudio.com/items?itemName=jevkray.OpenCodeJesk)
[![Installs](https://img.shields.io/visual-studio-marketplace/i/jevkray.OpenCodeJesk?color=2A78FC)](https://marketplace.visualstudio.com/items?itemName=jevkray.OpenCodeJesk)
[![Rating](https://img.shields.io/visual-studio-marketplace/r/jevkray.OpenCodeJesk?color=2A78FC)](https://marketplace.visualstudio.com/items?itemName=jevkray.OpenCodeJesk)
![Visual Studio](https://img.shields.io/badge/Visual%20Studio-2022%20%7C%202026-2A78FC)
![License](https://img.shields.io/badge/license-MIT-2A78FC)
![.NET](https://img.shields.io/badge/.NET%20Framework-4.7.2-2A78FC)

**[English](README.md) · [Русский](README.ru.md)**

</div>

---

> **OpenCode + Visual Studio = OpenCode Jesk.** If you searched for **OpenCode extension for Visual Studio**, **AI coding agent for Visual Studio**, **AI code assistant inside VS**, **Claude / GPT / Gemini coding assistant in Visual Studio**, or a **privacy-first Copilot alternative for Visual Studio** — this is it. One click, no browser tab, no copy-paste: the real OpenCode agent right in your IDE.

> [!TIP]
> **One environment, everywhere.** OpenCode Jesk shares the same data as the OpenCode CLI and desktop app — your providers, settings, credentials and **every chat** are already there. No setup, no duplication.

---

## 📸 Preview

![OpenCode Jesk — all panel versions](https://raw.githubusercontent.com/Jevkray/OpenCodeJesk/main/docs/images/preview-collage.png)
*OpenCode Jesk — all panel versions.*

---

## 🆕 What's new

- **2.0.0.1** — **workspace-aware start folders** and reliability fixes:
  - **Repository / workspace root** detects `.git` (folder or worktree file), `$tf` (local TFS/TFVC workspace), `.svn` and `.hg` — TFS, Azure DevOps Server and other non-Git workspaces are supported automatically.
  - **Custom folder…** start directory with a path field, **Browse…** button and live **Current folder** preview. Accepts absolute paths or paths relative to the solution folder (`..\..`, quotes, `%ENV%` variables).
  - **Safe project folder search** (`.csproj`, `.vbproj`, `.fsproj`, `.vcxproj`) skips `bin`, `obj`, `node_modules`, `packages` and VCS folders, tolerates access errors and is cached.
  - **Open Folder fallback** uses the active document folder when there is no `.sln`.
  - **Start folder changes apply immediately** — the server restarts in the selected directory and the panel reloads in Web or CLI mode.
  - **Fixed** — server path check no longer overwrites the workspace root; cleaner fallbacks; no repeated writes to the last-used path; invalid saved values safely fall back to the repository/workspace root.
- **2.0.0.0** — **Quick Start** (opens on first run) with one-click **Install All** for OpenCode CLI **v2 + v1**, live npm log, non-linear progress bar, Cancel and green completion; **Sponsorship / Contacts** tab with TON/BTC/ETH QR wallets; **Updates** tab with review card, rating popup and “What's new” changelog; **blue palette**, icons and always-dark windows; deep internal refactor and fixes for v1↔v2 switching, CLI version switch, npm install and UI polish.
- **1.2.0** — **Desktop (Web)** and **CLI (terminal)** modes in the same panel; shared chat between modes; dedicated **Settings** window; auto-open on solution open; **web zoom**; terminal font/size/cursor/scrollback; server port/arguments/idle stop; marketplace updates; **v1 / v2 preview** support; safe import with backups.
- **1.1.5.1** — more reliable **Open Extension Manager** action; update window hides until the next Visual Studio restart on any action.
- **1.1.5** — closing the update window hides it until the next restart; “Open Extension Manager” opens the Visual Studio extension manager.
- **1.1.4** — background update checks for the extension and OpenCode CLI with a compact dark window and **Open Extension Manager / Marketplace page / Not now** actions; new **Check for new versions** setting.

**Full changelog (EN / RU):** [UPDATES.md](UPDATES.md)

---

## ✨ Why developers install OpenCode Jesk

- 🧠 **Real OpenCode, not a clone** — the complete official **OpenCode AI agent** web UI, rendered directly inside Visual Studio with WebView2. No toy chat sidebar, no reimplementation — the real agent, tools, MCP servers and provider ecosystem.
- 🤖 **Bring your own AI models** — works with **OpenAI (GPT / ChatGPT), Anthropic (Claude), Google (Gemini), xAI (Grok), DeepSeek, Mistral, OpenRouter, Ollama, LM Studio, local LLMs** and any other provider supported by OpenCode. Use your own API keys, subscriptions or local models — no vendor lock-in.
- 💬 **AI coding assistant in your IDE** — ask questions about the codebase, explain legacy code, generate features, refactor, write unit tests, fix bugs, review changes and run agentic coding tasks without leaving Visual Studio.
- 🎯 **C# / .NET / C++ / web development** — works on any Visual Studio solution: **.NET, ASP.NET, C#, C++, VB.NET, F#, Unity, MSBuild, CMake** and mixed-language repositories.
- 🔀 **OpenCode v1 and v2 (preview)** — a native switch in Settings and in **Tools → Options → OpenCode Jesk**; auto-detects `opencode2` and handles the v2 server's HTTP Basic Auth.
- 🔄 **Shared history with OpenCode CLI and Desktop** — the same chats, settings, providers and credentials across **OpenCode CLI**, **OpenCode desktop app** and every Visual Studio window. Continue a conversation started in the terminal right inside Visual Studio.
- 🗂️ **Workspace-aware start folder** — defaults to the open solution's repository/workspace root: **Git, GitHub, GitLab, Bitbucket, Azure DevOps, TFS/TFVC, SVN, Mercurial** — or the solution directory. Also supports project folder, custom folder and relative paths (`..\..`) for monorepos and nested workspaces.
- ⌨️ **Desktop (Web) or CLI (terminal)** — use the full **OpenCode Web UI** inside a dockable tool window, or a clean **built-in terminal** with OpenCode CLI already running inside the same panel. Both support v1 or v2.
- 📥 **One-click setup & import wizard** — install OpenCode CLI **v1 and v2** from Quick Start, import existing OpenCode settings, themes, providers, credentials and chat history with backups.
- 📈 **Usage & spend in one click** — open **OpenCode Console** inside the panel to see real token spend and account limits without switching to a browser.
- 🔁 **Auto-reconnect** — recovers the session automatically if the local server drops.
- 🔒 **Local-first & privacy-first** — server binds to `127.0.0.1` only, credentials stay in your OpenCode environment, **zero telemetry, zero analytics**. Works with local LLMs for offline-friendly workflows.
- 🪶 **Lightweight & free** — one small **VSIX** for **Visual Studio 2022 and Visual Studio 2026**, open-source under the **MIT License**, no telemetry and no vendor lock-in.
- 🚀 **Faster than switching windows** — no browser tabs, no terminal hunting, no copy-paste loops between IDE and ChatGPT/Claude. One dockable panel, one workflow, full project context.

---

## 🧩 Who is it for?

- Developers who want **OpenCode inside Visual Studio** instead of a separate terminal or browser.
- Teams using **Visual Studio 2022 / 2026**, **.NET**, **C#**, **C++** or mixed solutions.
- Developers using **Git, GitHub, Azure DevOps, TFS/TFVC, SVN or Mercurial** with nested repositories and monorepos.
- Users of **OpenAI GPT / ChatGPT, Anthropic Claude, Google Gemini, local LLMs (Ollama, LM Studio)** who want to use their own keys and models.
- Privacy-conscious developers looking for a **local-first AI coding assistant** with **no telemetry**.
- Fans of **agentic coding, vibe coding, AI pair programming, code generation, refactoring and test generation** directly in the IDE.

---

## 🚀 Quick start

```text
  View   →  Other Windows  →  OpenCode Jesk          🔹 the AI agent
  Tools  →  OpenCode Jesk Settings                   📥 Quick Start & settings
```

> **Requirement:** the [OpenCode CLI](https://opencode.ai) (v1 or v2 preview) must be installed and available on your `PATH`. The **Quick Start** tab installs it for you automatically.

1. Install **OpenCode Jesk** from the Visual Studio Marketplace and restart Visual Studio.
2. Open **Tools → OpenCode Jesk Settings** and use **Quick Start** to install OpenCode CLI and choose **v1** or **v2**.
3. Pick **Desktop (Web)** or **CLI**, press **Open the OpenCode panel**, and start your first AI coding session.

<details>
<summary><b>📦 Installation options</b></summary>

**From the Visual Studio Marketplace (recommended)**

1. In Visual Studio open **Extensions → Manage Extensions**.
2. Search for **OpenCode Jesk** and install it.
3. Restart Visual Studio.

**From a VSIX**

1. Download the latest `OpenCodeJesk-x.y.z.vsix` from [Releases](https://github.com/Jevkray/OpenCodeJesk/releases).
2. Close all Visual Studio instances and double-click the file.

</details>

---

## ⌨️ Web and CLI

Choose **Desktop (Web)** or **CLI** in **Settings → Interface**. There is no mode selector in the panel. The version switch **Use OpenCode v2.x (preview)** applies to both modes. CLI shows a plain terminal with OpenCode already running inside the same panel — no Visual Studio terminal chrome — started automatically in the current project directory. Visual Studio keeps the panel's docked position and size.

Both modes use the same authenticated OpenCode server. A chat selected in Web can be continued in CLI. History sharing is within the selected OpenCode version, without automatic conversion between v1 and v2 database formats.

---

## ⚙️ Start directory and workspaces

Configure the start folder in **Settings → Terminal → Start directory**:

- **Repository / workspace root** — walks up from the solution folder and finds the nearest `.git`, `$tf` (TFS/TFVC), `.svn` or `.hg` marker. Works with Git repos, GitHub/GitLab/Bitbucket clones, worktrees, local TFS/Azure DevOps workspaces and nested solutions.
- **Solution folder** — the folder containing the `.sln`.
- **Project folder (.csproj/…)** — the first project folder (`.csproj`, `.vbproj`, `.fsproj`, `.vcxproj`) found safely under the solution, skipping build output and dependency folders.
- **Custom folder…** — type an absolute path or a path relative to the solution folder (for example `..\..`), or click **Browse…**. A live preview shows the resolved folder and warns when the folder is missing.
- **Last used** — the last resolved start folder.

Changing the start directory restarts the OpenCode server in the new working directory and reloads the panel immediately. The saved choice is validated and falls back safely to the repository/workspace root if it becomes unavailable.

---

## 🔗 Syncing chat history

OpenCode stores every session **against the project directory it was created in**. Because OpenCode Jesk shares the same data as the OpenCode CLI and desktop app, all chats are already available — but grouped by project path.

> [!IMPORTANT]
> If a project lives at a **different absolute path** than when its chats were created (another drive, another user name, a moved or renamed folder), those sessions stay under the original path. **Line up the project paths and everything synchronizes.**

1. Open each project at the **same absolute path** it originally used — e.g. `C:\Users\<you>\source\repos\MyApp`.
2. If the path changed, move the project back, or import the old data via **Tools → OpenCode Jesk Settings**, pointing at the folder with the original `opencode.db`.
3. Reopen the tool window — the sessions appear under the matching project.

Once the paths match, **all chats sync** between the CLI, the desktop app and every Visual Studio window. 🎉

---

## ❓ FAQ

**How do I use OpenCode in Visual Studio?**  
Install OpenCode Jesk from the Visual Studio Marketplace, open **Tools → OpenCode Jesk Settings → Quick Start**, install the OpenCode CLI if needed, then open the panel via **View → Other Windows → OpenCode Jesk**.

**Is OpenCode Jesk a GitHub Copilot alternative?**  
It is a different kind of tool: OpenCode Jesk brings the open-source **OpenCode agent** into Visual Studio with your own providers and models, full agentic workflows and shared history with the OpenCode CLI. You can use OpenAI, Anthropic Claude, Google Gemini, local LLMs and other providers — or use it alongside other tools.

**Can I use Claude, GPT, Gemini or local LLMs?**  
Yes. It supports any provider/model OpenCode supports: OpenAI GPT / ChatGPT, Anthropic Claude, Google Gemini, xAI Grok, DeepSeek, Mistral, OpenRouter, Ollama, LM Studio, local models and custom OpenAI-compatible endpoints.

**Does it work with Visual Studio 2022 and 2026?**  
Yes — one VSIX supports both **Visual Studio 2022** and **Visual Studio 2026** on Windows.

**Does it support Git, TFS/TFVC, SVN and monorepos?**  
Yes. Repository/workspace root detects `.git`, `$tf`, `.svn` and `.hg`, and **Custom folder** accepts absolute or relative paths (`..\..`) for any TFS, SVN or monorepo structure.

**Is OpenCode Jesk free?**  
Yes — the extension is free and open-source under the MIT License. You only pay your AI provider or use local models for free.

**Is my code sent anywhere?**  
OpenCode Jesk runs locally on loopback and has **no telemetry and no analytics**. Requests to AI providers are made by OpenCode using your own account/keys; with local models everything can stay on your machine.

**Does it work offline?**  
With a local LLM provider (for example Ollama or LM Studio) and local models, yes — the extension and server run locally. Cloud models naturally require internet access.

**Where are chats stored?**  
In the same OpenCode data as the OpenCode CLI and desktop app, so history is shared automatically. Nothing is duplicated by OpenCode Jesk.

---

## ⚙️ Settings

![OpenCode Jesk — Settings: all tabs](https://raw.githubusercontent.com/Jevkray/OpenCodeJesk/main/docs/images/settings-collage.png)
*Settings: all tabs.*

Everything is configurable in one clean dark Settings window: interface mode, OpenCode v1/v2 version, web zoom, terminal font/size/cursor/scrollback, start directory, CLI arguments, server binary path, port, extra serve flags, idle stop, update channel and import.

---

## 🛡️ Privacy

- 🖧 the server binds to `127.0.0.1` only
- 🔑 credentials are stored by OpenCode itself in your own environment
- 🚫 no telemetry, no analytics
- 📈 the usage overlay signs in to the OpenCode Console and reads your usage and limits from `opencode.ai` using your own session cookie (stored encrypted with DPAPI) — no other data leaves your machine
- 🧠 bring your own models: cloud providers or **local LLMs** — your choice

---

## 🧱 Architecture

```text
 ┌──────────────────────────────────────────────────────────────┐
 │  OpenCodeJeskPackage            VS package & commands        │
 ├──────────────────────────────────────────────────────────────┤
 │  ServerController                server + session lifecycle  │
 │    ├── OpenCodeServerService      launches `opencode serve`  │
 │    ├── OpenCodeSessionService     /session, /project API     │
 │    ├── ConnectionMonitor          periodic health checks     │
 │    └── ProcessBinding             dies with Visual Studio    │
 ├──────────────────────────────────────────────────────────────┤
 │  OpenCodeToolWindowControl        WebView2 host              │
 │    └── opens http://127.0.0.1:<port>/ (the web UI home)      │
 ├──────────────────────────────────────────────────────────────┤
 │  WorkspaceRootResolver            .git / $tf / .svn / .hg    │
 │  SettingsWindow / ImportService   settings & import wizard   │
 │    └── OpenCodeEnvironment / Log                             │
 └──────────────────────────────────────────────────────────────┘
```

> [!TIP]
> **Design principles**
> - **No proxy** — WebView2 works with the real server address; the original UI stays intact.
> - **Shared data** — runs in your standard environment, in sync with CLI and desktop.
> - **One server per machine** — every Visual Studio window reuses the same OpenCode server.
> - **Local by default** — loopback only, no outgoing requests except your providers.

---

## 🔨 Build from source

| Component | Version |
|---|---|
| 🖥️ Visual Studio | 2022 and 2026 |
| ⚡ OpenCode CLI | v1 and v2 (preview), installed and in `PATH` |
| 🛠️ .NET SDK *(build from source)* | .NET 10 |
| 🌐 WebView2 Runtime | included in Windows 10/11 and VS |

```bash
git clone https://github.com/Jevkray/OpenCodeJesk.git
cd OpenCodeJesk
dotnet build vs/OpenCodeJesk.csproj -c Release
```

The VSIX is produced at `vs/bin/Release/net472/OpenCodeJesk.vsix`. For a debug run, open `OpenCodeJesk.sln` and press **F5** to launch the experimental instance. 🧪

**Verification:** build Release, then run:

```powershell
powershell -ExecutionPolicy Bypass -File tests/Run-PureLogicSmoke.ps1
powershell -ExecutionPolicy Bypass -File tests/Run-TerminalSmoke.ps1
```

`PureLogicSmoke` covers settings, the workspace root resolver, localization, session URL parsing and changelog parsing. `TerminalSmoke` uses isolated test data and covers the terminal (ConPTY), v1/v2 shared sessions and terminal rendering in WebView2.

---

## 💬 Contacts & Support

- 📨 Telegram: https://t.me/eugenekray
- ✉️ Email: krasovskyworks@gmail.com
- 💙 Support the project: https://boosty.to/jevkray
- 🐙 Source code and issues: https://github.com/Jevkray/OpenCodeJesk
- 📜 Full changelog: https://github.com/Jevkray/OpenCodeJesk/blob/main/UPDATES.md
- 🛒 Marketplace: https://marketplace.visualstudio.com/items?itemName=jevkray.OpenCodeJesk

---

## 📜 License

Released under the [MIT License](LICENSE).

---

**Search keywords & tags:** OpenCode, OpenCode Jesk, OpenCode Visual Studio, OpenCode extension, Visual Studio AI extension, Visual Studio AI coding agent, Visual Studio AI assistant, Visual Studio AI pair programmer, Visual Studio 2022 AI extension, Visual Studio 2026 AI extension, VS 2022 extension, VS 2026 extension, AI coding assistant, AI code assistant, AI pair programming, AI agent, agentic coding, agentic IDE, vibe coding, code generation, code refactoring, unit test generation, code review, legacy code explanation, LLM, large language model, local LLM, offline coding assistant, Ollama, LM Studio, OpenRouter, OpenAI, ChatGPT, GPT, Anthropic, Claude, Google Gemini, DeepSeek, Mistral, xAI Grok, custom provider, API keys, bring your own keys, Copilot alternative, Copilot-style AI assistant, chat inside IDE, AI chat in Visual Studio, WebView2, dockable tool window, CLI terminal, terminal agent, OpenCode CLI, OpenCode v1, OpenCode v2, MCP, Model Context Protocol, Git, GitHub, GitLab, Bitbucket, worktree, monorepo, TFS, TFVC, Azure DevOps, Azure DevOps Server, SVN, Subversion, Mercurial, workspace root, solution folder, custom folder, C#, .NET, ASP.NET, C++, VB.NET, F#, Unity, MSBuild, CMake, developer productivity, programming assistant, pair programmer, privacy-first, local-first, no telemetry, open source, MIT license, free Visual Studio extension, lightweight VSIX, Windows, codebase chat, repository chat, ask AI about code, coding agent for Windows, Visual Studio coding assistant.
