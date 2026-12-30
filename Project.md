# Project.md — Termsy

## 1. Tożsamość

- **Nazwa:** Termsy
- **Opis:** wielokartowy klient SSH dla Windows (Linux w przyszłości po 1.0).
- **Wersja:** `RC Build 261230009` (przed RTM nie używamy wersji produktowych `0.x`)
- **Stack:** C# / .NET 10 / Avalonia 11.3.22 / SSH.NET 2026.0.0 / XTerm.NET 1.0.12
- **Repozytorium:** `https://github.com/bartku-eu/Termsy` (prywatne)
- **Status:** RC — zakres zamrożony, etap 3B + funkcje Beta
- **Platforma 1.0:** Windows x64 (Linux odłożony na przyszłość)

## 2. Zakres

### Must-have
- katalog hostów z CRUD, ulubionymi, wyszukiwaniem i historią,
- bezpieczne sekrety przez systemowy magazyn,
- SSH z hasłem lub kluczem prywatnym,
- PTY, resize, disconnect/reconnect, niezależne sesje kart,
- terminal VT (ANSI/VT, Unicode, kolory, kursor, scrollback),
- motywy Light/Dark/System/Midnight/Forest/Rose,
- PL/EN i trwałe preferencje,
- opcjonalne utrzymywanie kart między uruchomieniami („Utrzymywanie kart”, domyślnie wyłączone).

### Out of scope
- SSH agent, SFTP, transfer plików, lokalna powłoka, `exec`,
- Docker, WoL, panel webowy, obrazy Sixel/Kitty,
- Linux: buildy, testy, poprawki i pakiety (planowane po wersji 1.0).

## 3. Dane i integracje

- Windows: `%APPDATA%\Termsy`
- Linux: `$XDG_CONFIG_HOME/Termsy` albo `~/.config/Termsy`
- `hosts.json` schemat 2, `preferences.json` schemat 1
- `build-state.json` (camelCase): `schema`, `date`, `lastSequence`, `lastBuildId`
- sekrety wyłącznie w Credential Manager / Secret Service
- known-hosts z TOFU, bez parsera OpenSSH known_hosts

## 4. Platformy

- Rozwój i weryfikacja: Windows 11 (desktop oraz Surface Go 2, skalowanie 150%)
- Wersja 1.0: wyłącznie Windows x64
- Linux: odłożony do przyszłego planu po 1.0
- Bieżąca weryfikacja: Windows 11, w tym Surface Go 2 (dotyk/rysik), DPI, IME
- Linux/OpenSSH/DPI/dotyk: poza zakresem 1.0

## 5. Zasoby

- ikona aplikacji: `assets/icons/termsy.ico` (źródło), zasób Avalonia `Assets/termsy.ico`
- logo: `assets/images/termsy.png`, zasób Avalonia `Assets/termsy.png`
- favicon/OpenCode: `assets/images/favicon.png`
- zrzuty: `docs/screenshots/`
- dokumentacja referencyjna: `docs/reference/`
- ikona folderu Windows: `desktop.ini` → `assets/icons/termsy.ico`

## 5.1. Design tokens

- belka główna: **36 DIP** (w tym wyszukiwarka, karty i przyciski okna),
- okno i zakładki: **0 DIP**,
- zakładki: **180 × 36 DIP** (wspólny standard z Courier i Noteix), 3 DIP akcentu pod aktywną kartą,
- pasek kart: przy nadmiarze kart na końcu paska pojawiają się strzałki przewijania w lewo/prawo; aktywna karta jest automatycznie widoczna, obsługa rolki i gestu poziomego,
- karty, panele, pola i przyciski secondary: **4 DIP**,
- siatka ulubionych: minimalna szerokość karty **300 DIP**, odstęp **12 DIP**,
- karta hosta: **MinHeight 100 DIP**, padding wewnętrzny 12 DIP,
- standardowy padding kart: **16 DIP**,
- przyciski główne: ikona + tekst, bez tła i ramki (kolor akcentu),
- panel O aplikacji: karta 4 DIP z separatorem 1 DIP — lewa część (logo, nazwa, opis, osobne pola Wersja i Build z metadanych), prawa część (Twórca BARTKU.EU, linki Strona i GitHub, nieaktywne Facebook/X „wkrótce”, copyright © rok BARTKU.EU), poniżej przyciszone informacje System/.NET; poniżej 560 DIP układ pionowy,
- style kwadratowe i palety stonowane we wszystkich motywach.

## 6. Odchylenia od standardu universalnego

- większe okno i kontrolki niż baseline Design.md (terminal wymaga większej powierzchni),
- dodatkowe motywy Midnight/Forest/Rose,
- brak realnej weryfikacji Linux (Linux odłożony po 1.0),
- lokalny pakiet RC Windows x64 w folderze `artifacts/Termsy-RC-<BuildID>/` z wariantami `framework-dependent/` i `self-contained/`, opublikowany jako GitHub Release `rc-261230009` z dwoma archiwami ZIP; folder `Releases/` nie jest używany.

## 7. Etapy

- Etap 0: szablon i plan
- Etap 1: trwały katalog hostów i sekrety
- Etap 2: transport SSH i TOFU
- Etap 3A: silnik SSH
- Etap 3B: terminal SSH w kartach
- Etap 4: dostępność, DPI, dotyk, regresja
- Etap 5: RC/RTM

## 8. Kryteria akceptacji

- build Release bez ostrzeżeń,
- testy Release z `TERMSY_TEST_NODE`,
- brak połączeń z hostami użytkownika,
- brak sekretów w repo,
- dokumentacja i wersja spójne.
