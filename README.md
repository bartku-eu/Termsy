# Termsy · 0.3.0-preview.1

Klient SSH dla Windows i Linux, C# / .NET 10 / Avalonia 11.3.22. Obecnie **etap 3A: silnik SSH i weryfikacja kluczy hosta**, przetestowany na izolowanym serwerze loopback. Integracja emulatora VT, pytań o hasło/fingerprint i sesji z kartami pozostaje na etap 3B. Interfejs nadal udostępnia funkcje etapu 2. Dane demo istnieją wyłącznie w testach.

## Uruchomienie

Aktualny build Windows: artifacts/stage3a-win-x64-fd/Termsy.Desktop.exe. Uruchamiaj EXE w jego folderze, razem z bibliotekami. Wymagany .NET Runtime 10 x64, nie .NET Framework 4.x. Zgodnie z decyzją użytkownika nie tworzymy ZIP-ów ani wydań do ukończenia projektu.

Kod: dotnet restore, dotnet build, dotnet test; uruchomienie: dotnet run --project src/Termsy.Desktop.

Linux wymaga bibliotek graficznych Avalonia (X11, fontconfig, libICE, libSM). Zapamiętywanie sekretów wymaga secret-tool (libsecret-tools / libsecret) oraz działającej, dostępnej usługi Secret Service. Linux nie był jeszcze uruchamiany lokalnie. CI zawiera runner Windows i Linux, tylko restore/build/test.

## Obsługa

Nowe połączenie zapisuje host lokalnie. Lista hostów udostępnia menu ⋯ z edycją, duplikowaniem i usuwaniem (z potwierdzeniem). Gwiazdka zapisuje ulubione. Wyszukiwanie działa offline, sortowanie po nazwie. Karty można przestawiać; Ctrl+T, Ctrl+W, Ctrl+Tab.

Przycisk Połącz pokazuje informację o niedostępnym SSH — nie tworzy pozornej sesji. Historia pozostaje pusta do pierwszego rzeczywistego udanego połączenia w etapie 3.

Opcja zapamiętania hasła/passphrase jest dobrowolna. Sekret trafia wyłącznie do systemowego magazynu. Bez tej opcji zapisujemy same dane hosta. Pusty sekret przy edycji zachowuje istniejący wpis tylko przy niezmienionym adresie, porcie, użytkowniku, metodzie i ścieżce klucza. Zmiana tych pól wymaga ponownego podania sekretu albo wyłączenia zapamiętywania. Duplikowanie nie kopiuje sekretów ani historii.

## Dane i błędy

Windows: %APPDATA%/Termsy. Linux: $XDG_CONFIG_HOME/Termsy albo ~/.config/Termsy. hosts.json przechowuje metadane i odwołania do magazynu, preferences.json — motyw, język i preferencje terminala. Hasła nie są zapisywane w tych plikach.

Uszkodzony lub nowszy format blokuje zapis i pozostawia plik bez zmian. Nie usuwaj danych, aby obejść błąd: zachowaj kopię i zgłoś problem. Migracja tworzy kopię .schemaN.bak. Równoległe okno aplikacji nie nadpisze niezauważenie cudzych zmian; hosty można ponownie wczytać przyciskiem Odśwież, preferencje przez restart aplikacji.

## Zależności i licencje

Avalonia / Avalonia.Desktop / Fluent Theme 11.3.22: MIT; Microsoft.Extensions.DependencyInjection 10.0.14: MIT; .NET 10: MIT; SSH.NET 2026.0.0: MIT. Zależności przechodnie Avalonia obejmują SkiaSharp (MIT), HarfBuzzSharp (MIT) i biblioteki natywne z własnymi licencjami. Testy: xUnit 2.9.3 i runner VS 3.1.4 (Apache-2.0), Microsoft.NET.Test.Sdk 17.14.1 (MIT), opcjonalny serwer Node ssh2 1.17.0 (MIT). Zewnętrzne narzędzie libsecret/secret-tool: LGPL-2.1-or-later, nie jest dołączane do builda Windows. Materiały logo dostarczone przez użytkownika; licencja produktu do ustalenia przed publikacją.

Dokumentacja: [SSH i testy](docs/SSH.md), [architektura](docs/ARCHITECTURE.md), [dane i sekrety](docs/STORAGE.md), [postęp](docs/PROGRESS.md), [buildy](docs/RELEASE.md).
