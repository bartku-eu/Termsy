<p align="center">
  <img src="assets/images/termsy.png" width="128" alt="Termsy" />
</p>

<h1 align="center">Termsy</h1>

<p align="center">
  <strong>PL:</strong> Klient SSH dla Windows — kartowy terminal, zapisane hosty, weryfikacja klucza serwera i bezpieczne przechowywanie sekretów.<br />
  <strong>EN:</strong> An SSH client for Windows — tabbed terminal, saved hosts, server-key verification and secure secret storage.
</p>

<p align="center">
  Status: <strong>Beta</strong> · Build <strong>261225002</strong> · Windows 11 x64 (desktop + Surface Go 2 at 150%)
</p>

## Zrzuty ekranu / Screenshots

| Start — ciemny / dark | Start — jasny / light |
| --- | --- |
| ![Start w ciemnym motywie](docs/screenshots/dashboard-dark.png) | ![Start w jasnym motywie](docs/screenshots/dashboard-light.png) |

| Wszystkie hosty / All hosts | Nowe połączenie / New connection |
| --- | --- |
| ![Lista hostów](docs/screenshots/hosts-dark.png) | ![Formularz nowego połączenia](docs/screenshots/connection-form-dark.png) |

| Terminal SSH — ciemny / dark | Terminal SSH — jasny / light |
| --- | --- |
| ![Terminal SSH w ciemnym motywie](docs/screenshots/terminal-dark.png) | ![Terminal SSH w jasnym motywie](docs/screenshots/terminal-light.png) |

| Ustawienia / Settings | |
| --- | --- |
| ![Ustawienia motywów, języka i terminala](docs/screenshots/settings-dark.png) | Zrzuty wygenerowano w trybie headless (`Avalonia.Headless` + Skia) na fikcyjnych danych demonstracyjnych. Sesja terminala jest scenariuszem podglądu — harness nie otwiera połączenia sieciowego. / Screenshots are headless renders with demo data; the terminal session is a preview scenario and makes no network connection. |

Regeneracja / regenerate: `dotnet run --project tools/Termsy.Screenshots -c Release`.

## Funkcje / Features

### Polski

- **Hosty:** nowe połączenie zapisuje host lokalnie; menu `⋯` umożliwia edycję, duplikowanie i usuwanie z potwierdzeniem; gwiazdka zapisuje ulubione; wyszukiwanie offline i sortowanie po nazwie.
- **Karty:** przestawianie i zamykanie środkowym przyciskiem myszy, `Ctrl+T`, `Ctrl+W`, `Ctrl+Tab`; zamknięcie ostatniej karty zamyka aplikację z bezpiecznym sprzątaniem sesji SSH.
- **Terminal SSH:** przycisk Połącz zamienia kartę w terminal; hasło/passphrase lub zapisany sekret; porównanie i akceptacja fingerprintu przy pierwszym połączeniu, blokada po zmianie klucza; historia tylko rzeczywistych sesji; rozłącz/połącz ponownie w pasku stanu.
- **Bezpieczeństwo:** opcjonalne zapamiętanie hasła/passphrase wyłącznie w systemowym magazynie (Windows Credential Manager); bez tego zapisywane są tylko dane hosta; zmiana adresu, portu, użytkownika, metody lub ścieżki klucza wymaga ponownego podania sekretu.
- **Motywy:** systemowy, jasny, ciemny, Północ, Leśny i Różany dla całej aplikacji i terminala; zmiana motywu zachowuje działające sesje i zawartość terminala; kolor kursora konfigurowalny.
- **Dane:** `%APPDATA%/Termsy` (Windows), `hosts.json` i `preferences.json`; uszkodzony lub nowszy format blokuje zapis i pozostawia plik bez zmian; migracja tworzy kopię `.schemaN.bak`.

### English

- **Hosts:** a new connection saves the host locally; the `⋯` menu supports edit, duplicate and confirmed delete; a star marks favourites; offline search and sort by name.
- **Tabs:** rearrange and close with the middle mouse button, `Ctrl+T`, `Ctrl+W`, `Ctrl+Tab`; closing the last tab exits with safe SSH session cleanup.
- **SSH terminal:** Connect turns the current tab into a terminal; password/passphrase or saved secret; fingerprint comparison and acceptance on first connect and blocking after a key change; history only of real sessions; disconnect/reconnect in the status bar.
- **Security:** optional password/passphrase storage only in the system credential vault (Windows Credential Manager); otherwise only host data is saved; changing address, port, user, method or key path requires re-entering the secret.
- **Themes:** system, light, dark, Midnight, Forest and Rose across the app and terminal; changing theme keeps live sessions and terminal content; configurable cursor colour.
- **Data:** `%APPDATA%/Termsy` (Windows), `hosts.json` and `preferences.json`; corrupt or newer formats block saving and leave files unchanged; migration creates a `.schemaN.bak` backup.

## Technologia / Tech stack

| Obszar / Area | Szczegóły / Details |
| --- | --- |
| Język / Language | C# / .NET 10 |
| UI | Avalonia 11.3.22, XTerm.NET 1.0.12, Microsoft.Extensions.DependencyInjection 10.0.14 |
| SSH | SSH.NET 2026.0.0 |
| Platforma / Platform | Windows 11 x64 (desktop + Surface Go 2 at 150%); Linux deferred |
| Testy / Tests | xUnit, loopback SSH fixture |
| Build | `YYMMDDNNN` w `build-state.json`; obecnie / current `261225002` |

## Budowanie i testy / Build and tests

```bash
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet run --project src/Termsy.Desktop
```

**PL:** Zbudowany plik uruchamiasz z `src/Termsy.Desktop/bin/Release/net10.0/` (`Termsy.Desktop.exe`). Każda kompilacja otrzymuje nowy Build ID z `tools/allocate_build_id.py`. Testy używają wyłącznie lokalnego fixture SSH na loopbacku.

**EN:** Run the built executable from `src/Termsy.Desktop/bin/Release/net10.0/` (`Termsy.Desktop.exe`). Every build gets a new Build ID from `tools/allocate_build_id.py`. Tests use only a local loopback SSH fixture.

## Ograniczenia / Limitations

- **PL:** Terminal testowany na izolowanym serwerze loopback; połączenia z realnymi serwerami i agent SSH (przechowywanie odblokowanych kluczy w pamięci) nie są jeszcze obsługiwane. Dostępne są hasło i plik klucza prywatnego. Linux poza zakresem 1.0. Brak weryfikacji Windows/Surface poza właścicielem; brak podpisu i instalatora.
- **EN:** The terminal is tested against an isolated loopback server; real remote servers and an SSH agent (in-memory unlocked keys) are not supported yet. Password and private-key file authentication are available. Linux is out of scope for 1.0. Windows/Surface verification remains owner-side; no code signing or installer yet.

## Dokumentacja / Documentation

[Project.md](Project.md) · [Release.md](Release.md) · [Structure.md](Structure.md) · [Github.md](Github.md) · [Design.md](Design.md) · [Environment.md](Environment.md) · [docs/SSH.md](docs/SSH.md) · [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) · [docs/STORAGE.md](docs/STORAGE.md) · [docs/PROGRESS.md](docs/PROGRESS.md) · [docs/RELEASE.md](docs/RELEASE.md)

## Licencja / License

MIT — zobacz [LICENSE](LICENSE). / MIT — see [LICENSE](LICENSE). Biblioteki zewnętrzne (Avalonia, SSH.NET, XTerm.NET i inne) mają własne licencje MIT; szczegóły w [Project.md](Project.md) / third-party libraries keep their own MIT licenses, see [Project.md](Project.md).

© 2026 Bartosz Kuźduba · [github.com/bartku-eu](https://github.com/bartku-eu)
