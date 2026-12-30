<p align="center">
  <img src="assets/images/termsy.png" width="128" alt="Termsy" />
</p>

<h1 align="center">Termsy</h1>

<p align="center">
  Klient SSH dla Windows — kartowy terminal, zapisane hosty, weryfikacja klucza serwera i bezpieczne przechowywanie sekretów.
</p>

<p align="center">
  Status: <strong>RC</strong> · Build <strong>261230009</strong> · Windows 11 x64 (desktop + Surface Go 2 przy 150%)
</p>

<p align="center">
  <a href="README.md">English</a>
</p>

## Zrzuty ekranu

| Start — ciemny | Start — jasny |
| --- | --- |
| ![Start w ciemnym motywie](docs/screenshots/dashboard-dark.png) | ![Start w jasnym motywie](docs/screenshots/dashboard-light.png) |

| Wszystkie hosty | Nowe połączenie |
| --- | --- |
| ![Lista hostów](docs/screenshots/hosts-dark.png) | ![Formularz nowego połączenia](docs/screenshots/connection-form-dark.png) |

| Terminal SSH — ciemny | Terminal SSH — jasny |
| --- | --- |
| ![Terminal SSH w ciemnym motywie](docs/screenshots/terminal-dark.png) | ![Terminal SSH w jasnym motywie](docs/screenshots/terminal-light.png) |

| Ustawienia | Karty — hover |
| --- | --- |
| ![Ustawienia motywów, języka i terminala](docs/screenshots/settings-dark.png) | ![Jednolity hover całej karty](docs/screenshots/tabs-hover-dark.png) |

| Karty — strzałki przewijania | |
| --- | --- |
| ![Wiele kart ze strzałkami przewijania w lewo i prawo](docs/screenshots/tabs-overflow-dark.png) | |

Zrzuty wygenerowano w trybie headless (`Avalonia.Headless` + Skia) na fikcyjnych danych demonstracyjnych. Sesja terminala jest scenariuszem podglądu — harness nie otwiera połączenia sieciowego.

Regeneracja: `dotnet run --project tools/Termsy.Screenshots -c Release`.

## Wydania

**RC Build 261230009 — Windows 11 x64** jest dostępny na [stronie wydań](https://github.com/bartku-eu/Termsy/releases/tag/rc-261230009) jako dwa przenośne pakiety ZIP:

| Pakiet | Zawartość | Wymaga |
| --- | --- | --- |
| [`Termsy-RC-261230009-windows-x64-framework-dependent.zip`](https://github.com/bartku-eu/Termsy/releases/download/rc-261230009/Termsy-RC-261230009-windows-x64-framework-dependent.zip) | Plik Termsy i biblioteki | .NET Runtime 10 x64 |
| [`Termsy-RC-261230009-windows-x64-self-contained.zip`](https://github.com/bartku-eu/Termsy/releases/download/rc-261230009/Termsy-RC-261230009-windows-x64-self-contained.zip) | Termsy z dołączonym runtime .NET 10 | Wyłącznie Windows 11 x64 |

RC to kandydat do wydania, nie finalne RTM; pakiety nie są podpisane i nie zawierają instalatora.

## Funkcje

- **Hosty:** nowe połączenie zapisuje host lokalnie; menu `⋯` umożliwia edycję, duplikowanie i usuwanie z potwierdzeniem; gwiazdka zapisuje ulubione; wyszukiwanie offline i sortowanie po nazwie.
- **Karty:** stały rozmiar 180 × 36 DIP, przestawianie i zamykanie środkowym przyciskiem myszy, `Ctrl+T`, `Ctrl+W`, `Ctrl+Tab`; przy nadmiarze kart na końcu paska pojawiają się strzałki przewijania w lewo/prawo, a aktywna karta pozostaje widoczna; zamknięcie ostatniej karty innej niż Start otwiera Start, a zamknięcie jedynej karty Start zamyka aplikację z bezpiecznym sprzątaniem sesji SSH.
- **Sesje:** „Utrzymywanie kart” w Ustawieniach jest domyślnie wyłączone, więc po restarcie aplikacja startuje na karcie Start; po włączeniu przywraca otwarte karty, a terminale łączą się ponownie tylko na żądanie.
- **Terminal SSH:** przycisk Połącz zamienia kartę w terminal; hasło/passphrase lub zapisany sekret; porównanie i akceptacja fingerprintu przy pierwszym połączeniu, blokada po zmianie klucza; historia tylko rzeczywistych sesji; rozłącz/połącz ponownie w pasku stanu.
- **Bezpieczeństwo:** opcjonalne zapamiętanie hasła/passphrase wyłącznie w systemowym magazynie (Windows Credential Manager); bez tego zapisywane są tylko dane hosta; zmiana adresu, portu, użytkownika, metody lub ścieżki klucza wymaga ponownego podania sekretu.
- **Motywy:** systemowy, jasny, ciemny, Północ, Leśny i Różany dla całej aplikacji i terminala; zmiana motywu zachowuje działające sesje i zawartość terminala; kolor kursora konfigurowalny.
- **Dane:** `%APPDATA%/Termsy` (Windows), `hosts.json` i `preferences.json`; uszkodzony lub nowszy format blokuje zapis i pozostawia plik bez zmian; migracja tworzy kopię `.schemaN.bak`.
- **O aplikacji:** dwuczęściowy panel z logo, opisem, osobnymi polami Wersja i Build z metadanych builda, twórcą BARTKU.EU, aktywnymi linkami Strona/GitHub oraz nieaktywnymi slotami Facebook/X.

## Technologia

| Obszar | Szczegóły |
| --- | --- |
| Język | C# / .NET 10 |
| UI | Avalonia 11.3.22, XTerm.NET 1.0.12, Microsoft.Extensions.DependencyInjection 10.0.14 |
| SSH | SSH.NET 2026.0.0 |
| Platforma | Windows 11 x64 (desktop + Surface Go 2 przy 150%); Linux odłożony |
| Testy | xUnit, loopback SSH fixture |
| Build | `YYMMDDNNN` w `build-state.json`; obecnie `261230009` |

## Budowanie i testy

```bash
dotnet restore
dotnet build -c Release
dotnet test -c Release
dotnet run --project src/Termsy.Desktop
```

Zbudowany plik uruchamiasz z `src/Termsy.Desktop/bin/Release/net10.0/` (`Termsy.Desktop.exe`). Każda kompilacja otrzymuje nowy Build ID z `tools/allocate_build_id.py`. Testy używają wyłącznie lokalnego fixture SSH na loopbacku.

Pakiety RC Build 261230009 są opublikowane w GitHub Releases jako dwa archiwa ZIP dla Windows x64 wymienione powyżej; lokalne artefakty pozostają w `artifacts/Termsy-RC-261230009/` i są ignorowane przez Git.

## Ograniczenia

- Terminal testowany na izolowanym serwerze loopback; połączenia z realnymi serwerami i agent SSH (przechowywanie odblokowanych kluczy w pamięci) nie są jeszcze obsługiwane. Dostępne są hasło i plik klucza prywatnego. Linux poza zakresem 1.0. To kandydat RC z zamrożonym zakresem: weryfikacja sprzętowa Windows/Surface i akceptacja właściciela są wymagane przed RTM; brak podpisu i instalatora.

## Dokumentacja

[Project.md](Project.md) · [Release.md](Release.md) · [Structure.md](Structure.md) · [Github.md](Github.md) · [Design.md](Design.md) · [Environment.md](Environment.md) · [docs/SSH.md](docs/SSH.md) · [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md) · [docs/STORAGE.md](docs/STORAGE.md) · [docs/PROGRESS.md](docs/PROGRESS.md) · [docs/RELEASE.md](docs/RELEASE.md)

## Licencja

MIT — zobacz [LICENSE](LICENSE). Biblioteki zewnętrzne (Avalonia, SSH.NET, XTerm.NET i inne) mają własne licencje MIT; szczegóły w [Project.md](Project.md).

© 2026 BARTKU.EU · [bartku.eu](https://bartku.eu) · [github.bartku.eu](https://github.bartku.eu)
