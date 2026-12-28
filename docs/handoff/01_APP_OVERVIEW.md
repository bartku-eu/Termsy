# Termsy — przegląd aplikacji

Termsy to wielokartowy klient SSH dla Windows i Linux. Aktualna wersja `0.3.0-preview.5` jest w `Directory.Build.props`; SSH i terminal VT są podłączone, ale nie jest to zatwierdzone wydanie produkcyjne.

Działa: katalog hostów z CRUD, ulubionymi, wyszukiwaniem i historią; Credential Manager/Secret Service; SSH.NET 2026.0.0 z hasłem/kluczem, PTY, TOFU, resize, cancel, disconnect/reconnect; XTerm.NET 1.0.12 z ANSI/VT, Unicode, kolorami, kursorem, buforem alternatywnym, kopiowaniem, zaznaczaniem, scrollbackiem i klawiszami; niezależne sesje kart; reorder, pełna karta hit area, middle-click, Ctrl+T/W/Tab; motywy System/Light/Dark/Midnight/Forest/Rose; PL/EN i preferencje.

Częściowe/poza zakresem: SSH agent, SFTP, transfer plików, lokalna powłoka, `exec`, Docker, WoL, panel webowy, obrazy Sixel/Kitty i pełna walidacja Linux/OpenSSH/DPI/dotyku. Test UI SSH używa loopbackowego Node `ssh2`.

Stos: C#/.NET 10, Avalonia 11.3.22, Fluent, SSH.NET 2026.0.0, XTerm.NET 1.0.12, DI 10.0.14, xUnit/Avalonia Headless. `TERMSY_TEST_NODE` włącza test UI SSH przed kompilacją. Komendy: `dotnet restore`, `dotnet build -c Release`, `dotnet test -c Release`, `dotnet run --project src/Termsy.Desktop`, `dotnet publish ... -r win-x64 --self-contained false`.

Katalogi: `src/Termsy.Core` modele/kontrakty/workspace/paleta; `src/Termsy.Infrastructure` JSON, preferencje, known-hosts, sekrety i SSH; `src/Termsy.Desktop` Avalonia i UI; `tests/Termsy.Tests` testy; `docs` dokumentacja; `.github/workflows/build.yml` CI; `handoff` ta dokumentacja. `Releases/` to lokalna paczka ignorowana przez Git.
