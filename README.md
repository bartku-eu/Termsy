<p align="center">
  <img src="assets/images/termsy.png" width="128" alt="Termsy" />
</p>

<h1 align="center">Termsy</h1>

<p align="center">
  An SSH client for Windows — tabbed terminal, saved hosts, server-key verification and secure secret storage.
</p>

<p align="center">
  Status: <strong>RC</strong> · Build <strong>261230009</strong> · Windows 11 x64 (desktop + Surface Go 2 at 150%)
</p>

<p align="center">
  <a href="README.pl.md">Polski</a>
</p>

## Screenshots

| Start — dark | Start — light |
| --- | --- |
| ![Start in the dark theme](docs/screenshots/dashboard-dark.png) | ![Start in the light theme](docs/screenshots/dashboard-light.png) |

| All hosts | New connection |
| --- | --- |
| ![Host list](docs/screenshots/hosts-dark.png) | ![New connection form](docs/screenshots/connection-form-dark.png) |

| SSH terminal — dark | SSH terminal — light |
| --- | --- |
| ![SSH terminal in the dark theme](docs/screenshots/terminal-dark.png) | ![SSH terminal in the light theme](docs/screenshots/terminal-light.png) |

| Settings | Tabs — hover |
| --- | --- |
| ![Theme, language and terminal settings](docs/screenshots/settings-dark.png) | ![Flat full-tab hover state](docs/screenshots/tabs-hover-dark.png) |

| Tabs — overflow arrows | |
| --- | --- |
| ![Many tabs with left and right scroll arrows](docs/screenshots/tabs-overflow-dark.png) | |

Screenshots are headless renders (`Avalonia.Headless` + Skia) with fictitious demo data. The terminal session is a preview scenario — the harness makes no network connection.

Regenerate: `dotnet run --project tools/Termsy.Screenshots -c Release`.

## Releases

**RC Build 261230009 — Windows 11 x64** is available on the [Releases page](https://github.com/bartku-eu/Termsy/releases/tag/rc-261230009) as two portable ZIP packages:

| Package | Contents | Requires |
| --- | --- | --- |
| [`Termsy-RC-261230009-windows-x64-framework-dependent.zip`](https://github.com/bartku-eu/Termsy/releases/download/rc-261230009/Termsy-RC-261230009-windows-x64-framework-dependent.zip) | Termsy executable and libraries | .NET Runtime 10 x64 |
| [`Termsy-RC-261230009-windows-x64-self-contained.zip`](https://github.com/bartku-eu/Termsy/releases/download/rc-261230009/Termsy-RC-261230009-windows-x64-self-contained.zip) | Termsy with bundled .NET 10 runtime | Windows 11 x64 only |

RC is a release candidate, not final RTM; packages are unsigned and have no installer.

## Features

- **Hosts:** a new connection saves the host locally; the `⋯` menu supports edit, duplicate and confirmed delete; a star marks favourites; offline search and sort by name.
- **Tabs:** fixed 180 × 36 DIP, rearrange and close with the middle mouse button, `Ctrl+T`, `Ctrl+W`, `Ctrl+Tab`; when tabs overflow, left/right scroll arrows appear at the end of the strip and the active tab stays visible; closing the last non-Start tab opens Start, while closing the sole Start tab exits with safe SSH session cleanup.
- **Sessions:** “Keep tabs” in Settings is off by default, so the app starts on Start after a restart; when enabled it restores open tabs and terminals reconnect only on demand.
- **SSH terminal:** Connect turns the current tab into a terminal; password/passphrase or saved secret; fingerprint comparison and acceptance on first connect and blocking after a key change; history only of real sessions; disconnect/reconnect in the status bar.
- **Security:** optional password/passphrase storage only in the system credential vault (Windows Credential Manager); otherwise only host data is saved; changing address, port, user, method or key path requires re-entering the secret.
- **Themes:** system, light, dark, Midnight, Forest and Rose across the app and terminal; changing theme keeps live sessions and terminal content; configurable cursor colour.
- **Data:** `%APPDATA%/Termsy` (Windows), `hosts.json` and `preferences.json`; corrupt or newer formats block saving and leave files unchanged; migration creates a `.schemaN.bak` backup.
- **About:** two-pane panel with logo, description, separate Version and Build fields from build metadata, creator BARTKU.EU, active website/GitHub links and inactive Facebook/X slots.

## Tech stack

| Area | Details |
| --- | --- |
| Language | C# / .NET 10 |
| UI | Avalonia 11.3.22, XTerm.NET 1.0.12, Microsoft.Extensions.DependencyInjection 10.0.14 |
| SSH | SSH.NET 2026.0.0 |
| Platform | Windows 11 x64 (desktop + Surface Go 2 at 150%); Linux deferred |
| Tests | xUnit, loopback SSH fixture |
| Build | `YYMMDDNNN` in `build-state.json`; current `261230009` |

## Build and tests

```bash
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet run --project src/Termsy.Desktop
```

Run the built executable from `src/Termsy.Desktop/bin/Release/net10.0/` (`Termsy.Desktop.exe`). Every build gets a new Build ID from `tools/allocate_build_id.py`. Tests use only a local loopback SSH fixture.

The RC Build 261230009 packages are published in GitHub Releases as the two Windows x64 ZIPs listed above; local build outputs remain under `artifacts/Termsy-RC-261230009/` and are ignored by Git.

## Limitations

- The terminal is tested against an isolated loopback server; real remote servers and an SSH agent (in-memory unlocked keys) are not supported yet. Password and private-key file authentication are available. Linux is out of scope for 1.0. This is an RC candidate with frozen scope: Windows/Surface hardware verification and owner acceptance remain required before RTM; no code signing or installer yet.

## Documentation

[Project.md](Project.md) · [Release.md](Release.md) · [Structure.md](Structure.md) · [Github.md](Github.md) · [Design.md](Design.md) · [Environment.md](Environment.md) · [docs/SSH.md](docs/SSH.md) · [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) · [docs/STORAGE.md](docs/STORAGE.md) · [docs/PROGRESS.md](docs/PROGRESS.md) · [docs/RELEASE.md](docs/RELEASE.md)

## License

MIT — see [LICENSE](LICENSE). Third-party libraries (Avalonia, SSH.NET, XTerm.NET and others) keep their own MIT licenses; details in [Project.md](Project.md).

© 2026 BARTKU.EU · [bartku.eu](https://bartku.eu) · [github.bartku.eu](https://github.bartku.eu)
