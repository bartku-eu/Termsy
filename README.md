# Termsy · 0.3.0-preview.5

Klient SSH dla Windows i Linux, C# / .NET 10 / Avalonia 11.3.22. Obecnie **etap 3B: działający terminal SSH w kartach**, z oknem hasła/passphrase i świadomą akceptacją klucza serwera. Przetestowany na izolowanym serwerze loopback. Dane demo istnieją wyłącznie w testach i harnessie zrzutów ekranu.

## Zrzuty ekranu

| | |
| --- | --- |
| **Start · motyw ciemny** | **Start · motyw jasny** |
| ![Start w ciemnym motywie](docs/screenshots/dashboard-dark.png) | ![Start w jasnym motywie](docs/screenshots/dashboard-light.png) |
| **Wszystkie hosty** | **Nowe połączenie** |
| ![Lista hostów](docs/screenshots/hosts-dark.png) | ![Formularz nowego połączenia](docs/screenshots/connection-form-dark.png) |
| **Terminal SSH · motyw ciemny** | **Terminal SSH · motyw jasny** |
| ![Terminal SSH w ciemnym motywie](docs/screenshots/terminal-dark.png) | ![Terminal SSH w jasnym motywie](docs/screenshots/terminal-light.png) |
| **Ustawienia** | |
| ![Ustawienia motywów, języka i terminala](docs/screenshots/settings-dark.png) | Zrzuty wygenerowano w trybie headless (Avalonia Headless + Skia) na fikcyjnych danych demonstracyjnych. Sesja terminala jest scenariuszem podglądu — harness nie otwiera połączenia sieciowego ani nie używa hostów użytkownika. |

Regeneracja: `dotnet run --project tools/Termsy.Screenshots -c Release` (zapis do `docs/screenshots`).

## Uruchomienie

Aktualny build Windows: artifacts/stage4-ui-preview5-win-x64-fd/Termsy.Desktop.exe. Uruchamiaj EXE w jego folderze, razem z bibliotekami. Wymagany .NET Runtime 10 x64, nie .NET Framework 4.x. Zgodnie z decyzją użytkownika nie tworzymy ZIP-ów ani wydań do ukończenia projektu.

Kod: dotnet restore, dotnet build, dotnet test; uruchomienie: dotnet run --project src/Termsy.Desktop.

Linux wymaga bibliotek graficznych Avalonia (X11, fontconfig, libICE, libSM). Zapamiętywanie sekretów wymaga secret-tool (libsecret-tools / libsecret) oraz działającej, dostępnej usługi Secret Service. Aplikacja nie była jeszcze uruchamiana lokalnie na Linux; na Linux działa natomiast harness headless generujący zrzuty ekranu. CI zawiera runner Windows i Linux, tylko restore/build/test.

## Obsługa

Nowe połączenie zapisuje host lokalnie. Lista hostów udostępnia menu ⋯ z edycją, duplikowaniem i usuwaniem (z potwierdzeniem). Gwiazdka zapisuje ulubione. Wyszukiwanie działa offline, sortowanie po nazwie. Karty można przestawiać i zamykać środkowym przyciskiem myszy; Ctrl+T, Ctrl+W, Ctrl+Tab. Zamknięcie ostatniej karty zamyka aplikację, z bezpiecznym sprzątaniem sesji SSH.

Przycisk Połącz zamienia bieżącą kartę w terminal. Podaj hasło/passphrase lub użyj zapisanego sekretu; porównaj i zaakceptuj fingerprint przy pierwszym połączeniu. Zmieniony klucz jest blokowany. Historia zawiera tylko rzeczywiście otwarte sesje. Rozłącz i Połącz ponownie znajdują się w pasku stanu terminala. Zamykanie karty rozłącza tylko jej sesję. Otwarcie ustawień nie zastępuje działającego terminala.

Opcja zapamiętania hasła/passphrase jest dobrowolna. Sekret trafia wyłącznie do systemowego magazynu. Bez tej opcji zapisujemy same dane hosta. Pusty sekret przy edycji zachowuje istniejący wpis tylko przy niezmienionym adresie, porcie, użytkowniku, metodzie i ścieżce klucza. Zmiana tych pól wymaga ponownego podania sekretu albo wyłączenia zapamiętywania. Duplikowanie nie kopiuje sekretów ani historii.

Motywy obejmują całą aplikację i terminal: systemowy, jasny, ciemny, Północ, Leśny i Różany. Zmiana motywu zachowuje działające sesje i zawartość terminala. Kolor w ustawieniach terminala określa kolor kursora; domyślny tekst i tło wynikają z motywu. Kolory jawnie wysłane przez program serwera pozostają obsługiwane.

Agent SSH (przechowywanie odblokowanych kluczy w pamięci) nie jest obecnie obsługiwany. Dostępne są hasło i plik klucza prywatnego.

## Dane i błędy

Windows: %APPDATA%/Termsy. Linux: $XDG_CONFIG_HOME/Termsy albo ~/.config/Termsy. hosts.json przechowuje metadane i odwołania do magazynu, preferences.json — motyw, język i preferencje terminala. Hasła nie są zapisywane w tych plikach.

Uszkodzony lub nowszy format blokuje zapis i pozostawia plik bez zmian. Nie usuwaj danych, aby obejść błąd: zachowaj kopię i zgłoś problem. Migracja tworzy kopię .schemaN.bak. Równoległe okno aplikacji nie nadpisze niezauważenie cudzych zmian; hosty można ponownie wczytać przyciskiem Odśwież, preferencje przez restart aplikacji.

## Zależności i licencje

Avalonia / Avalonia.Desktop / Fluent Theme 11.3.22: MIT; Microsoft.Extensions.DependencyInjection 10.0.14: MIT; .NET 10: MIT; SSH.NET 2026.0.0: MIT; XTerm.NET 1.0.12, Unicode.net 2.0.0 i Wcwidth 3.0.0: MIT. Zależności przechodnie Avalonia obejmują SkiaSharp (MIT), HarfBuzzSharp (MIT) i biblioteki natywne z własnymi licencjami. Testy: xUnit 2.9.3 i runner VS 3.1.4 (Apache-2.0), Microsoft.NET.Test.Sdk 17.14.1 (MIT), opcjonalny serwer Node ssh2 1.17.0 (MIT). Zewnętrzne narzędzie libsecret/secret-tool: LGPL-2.1-or-later, nie jest dołączane do builda Windows. Materiały logo dostarczone przez użytkownika; licencja produktu do ustalenia przed publikacją.

Dokumentacja: [SSH i testy](docs/SSH.md), [architektura](docs/ARCHITECTURE.md), [dane i sekrety](docs/STORAGE.md), [postęp](docs/PROGRESS.md), [buildy](docs/RELEASE.md).
