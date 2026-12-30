# DopaGrid Chaos

Four always-on-top YouTube windows for Windows 10/11 x64. Keep a stream next to your game, pass clicks through to the game, or send all four players into orbit for 24 seconds.

![Animated preview of the four characters in Chaos mode](docs/chaos.gif)

[**Download for Windows x64**](https://github.com/333unknownslayer333-ui/DopaGrid/releases/latest/download/DopaGrid-Chaos.exe) · [Русская инструкция](#по-русски) · [Build from source](#build-from-source)

## Get started

1. Download **DopaGrid-Chaos.exe** from **Releases**. The executable is unsigned. You can also build it locally.
2. Run it, paste a YouTube link into a window and press **Enter**. New videos start muted. Each player has its own sound controls.
3. Move the pointer to the top edge to reveal the toolbar. Drag it to move the window, drag an edge to resize it, or use **⋯** for opacity and layout controls. The interface is in Russian.

| Shortcut | What happens |
| --- | --- |
| Ctrl + Shift + F8 | Toggle click-through for all windows, including the toolbar |
| Ctrl + Shift + F7 | Start or stop Chaos mode. Original positions return after 24 seconds |
| Enter / Esc | Load a link / cancel editing an existing link |

If a shortcut is busy, check the tray menu for the assigned keys. Left-click the tray icon to stop Chaos or regain mouse control. Use borderless windowed mode for games. Exclusive fullscreen may cover the windows.

Regular videos, Shorts and live links work when YouTube allows embedding. For a restricted embed, try **⋯ → Открыть страницу YouTube здесь**. YouTube requires an internet connection. Window settings, video IDs and WebView2 browser data are stored locally under `%LOCALAPPDATA%\DopaGrid`.

## Build from source

On Windows x64 with .NET Framework 4.8, PowerShell and [Microsoft Edge WebView2 Runtime](https://developer.microsoft.com/microsoft-edge/webview2/), run from the project root:

```powershell
.\build.ps1
```

The script downloads WebView2 SDK 1.0.3537.50 from NuGet, checks its SHA-256 and uses the .NET Framework compiler. Output goes to `dist\DopaGrid-Chaos.exe`.

## По-русски

Скачай **DopaGrid-Chaos.exe** из раздела [Releases](https://github.com/333unknownslayer333-ui/DopaGrid/releases/latest) или собери из исходников командой выше. Приложение без цифровой подписи. Вставь ссылку YouTube и нажми Enter. Звук включается отдельно в каждом окне.

- Наведи мышь на верхний край, чтобы показать панель. В меню **⋯** можно настроить прозрачность окна и панели, вернуть сетку 2×2 или нажать **МНЕ СКУЧНО**.
- **Ctrl + Shift + F8** переключает клики насквозь. Чтобы вернуть управление, нажми сочетание повторно или кликни левой кнопкой по значку в трее.
- **Ctrl + Shift + F7** запускает или останавливает хаос. Окна двигаются 24 секунды и возвращаются на место. В пустых окнах появляются анимированные рожицы.
- Если клавиши заняты, проверь сочетания в меню значка в трее. Для игр лучше использовать оконный режим без рамок.

## Credits

The toolbar highlights adapt the specular map from [Archis Vaze’s Liquid Glass](https://github.com/archisvaze/liquid-glass). See [MIT notice](third-party/LiquidGlass-LICENSE.txt) and [WebView2 license](third-party/WebView2-LICENSE.txt). DopaGrid is an independent project with no affiliation to YouTube.

If DopaGrid makes your setup more fun, a star helps others find it. For bug reports, include your Windows version, display scaling and steps to reproduce.

