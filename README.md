<p align="center">
  <img src="assets/images/termsy.png" width="128" alt="Termsy" />
</p>

<h1 align="center">Termsy</h1>

<p align="center">
  An SSH client for Windows — tabbed terminal, saved hosts, server-key verification and secure secret storage.
</p>

<p align="center">
  Status: <strong>Beta</strong> · Build <strong>261229016</strong> · Windows 11 x64 (desktop + Surface Go 2 at 150%)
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

| Settings | Tabs — overflow arrows |
| --- | --- |
| ![Theme, language and terminal settings](docs/screenshots/settings-dark.png) | ![Many tabs with left and right scroll arrows](docs/screenshots/tabs-overflow-dark.png) |

Screenshots are headless renders (`Avalonia.Headless` + Skia) with fictitious demo data. The terminal session is a preview scenario — the harness makes no network connection.

Regenerate: `dotnet run --project tools/Termsy.Screenshots -c Release`.

## Features

- **Hosts:** a new connection saves the host locally; the `⋯` menu supports edit, duplicate and confirmed delete; a star marks favourites; offline search and sort by name.
- **Tabs:** fixed 180 × 36 DIP, rearrange and close with the middle mouse button, `Ctrl+T`, `Ctrl+W`, `Ctrl+Tab`; when tabs overflow, left/right scroll arrows appear at the end of the strip and the active tab stays visible; closing the last tab exits with safe SSH session cleanup.
- **SSH terminal:** Connect turns the current tab into a terminal; password/passphrase or saved secret; fingerprint comparison and acceptance on first connect and blocking after a key change; history only of real sessions; disconnect/reconnect in the status bar.
- **Security:** optional password/passphrase storage only in the system credential vault (Windows Credential Manager); otherwise only host data is saved; changing address, port, user, method or key path requires re-entering the secret.
- **Themes:** system, light, dark, Midnight, Forest and Rose across the app and terminal; changing theme keeps live sessions and terminal content; configurable cursor colour.
- **Data:** `%APPDATA%/Termsy` (Windows), `hosts.json` and `preferences.json`; corrupt or newer formats block saving and leave files unchanged; migration creates a `.schemaN.bak` backup.

## Tech stack

| Area | Details |
| --- | --- |
| Language | C# / .NET 10 |
| UI | Avalonia 11.3.22, XTerm.NET 1.0.12, Microsoft.Extensions.DependencyInjection 10.0.14 |
| SSH | SSH.NET 2026.0.0 |
| Platform | Windows 11 x64 (desktop + Surface Go 2 at 150%); Linux deferred |
| Tests | xUnit, loopback SSH fixture |
| Build | `YYMMDDNNN` in `build-state.json`; current `261229016` |

## Build and tests

```bash
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet run --project src/Termsy.Desktop
```

Run the built executable from `src/Termsy.Desktop/bin/Release/net10.0/` (`Termsy.Desktop.exe`). Every build gets a new Build ID from `tools/allocate_build_id.py`. Tests use only a local loopback SSH fixture.

## Limitations

- The terminal is tested against an isolated loopback server; real remote servers and an SSH agent (in-memory unlocked keys) are not supported yet. Password and private-key file authentication are available. Linux is out of scope for 1.0. Windows/Surface verification remains owner-side; no code signing or installer yet.

## Documentation

[Project.md](Project.md) · [Release.md](Release.md) · [Structure.md](Structure.md) · [Github.md](Github.md) · [Design.md](Design.md) · [Environment.md](Environment.md) · [docs/SSH.md](docs/SSH.md) · [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) · [docs/STORAGE.md](docs/STORAGE.md) · [docs/PROGRESS.md](docs/PROGRESS.md) · [docs/RELEASE.md](docs/RELEASE.md)

## License

MIT — see [LICENSE](LICENSE). Third-party libraries (Avalonia, SSH.NET, XTerm.NET and others) keep their own MIT licenses; details in [Project.md](Project.md).

© 2026 Bartosz Kuźduba · [github.com/bartku-eu](https://github.com/bartku-eu)
