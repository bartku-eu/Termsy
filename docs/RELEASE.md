# Lokalne buildy i wersjonowanie

Aktualizacja 2026-11-15: użytkownik zlecił przesłanie źródeł i lokalnej historii do prywatnego repozytorium baciany/Termsy. Po każdej kolejnej poprawce lub etapie należy zapytać o aktualizację GitHuba. Paczki pozostają lokalnie; nie tworzymy wydań ani archiwów bez osobnego polecenia.

Aktualny lokalny folder testowy: `Releases/Termsy-0.3.0-preview.5/`, z `Termsy.lnk` obok `App/Termsy.Desktop.exe`. Konfiguracja Release, Windows x64, framework dependent; wymagany Microsoft.NETCore.App 10.0.0 lub zgodna nowsza poprawka 10.0.x x64. Nie zmieniano wersji projektu na RC. Folder Releases jest ignorowany przez Git.

Odtworzenie plików aplikacji: `dotnet publish src/Termsy.Desktop -c Release -r win-x64 --self-contained false -o Releases/Termsy-0.3.0-preview.5/App`.

Poniższe informacje opisują wcześniejsze ustalenia i historyczne foldery testowe; stare foldery artifacts zostały usunięte podczas porządkowania.

Aktualne polecenie użytkownika: **bez ZIP-ów i publikowania wydań do ukończenia projektu**. Poprzednie archiwa pozostają historyczne; nowych nie tworzymy. CI nie udostępnia automatycznych archiwów ani artefaktów, wykonuje tylko restore/build/test na Windows i Linux.

Wersjonowanie: 0.1.0-preview.N → 0.x → 1.0.0-rc.N → 1.0.0. Wersja w Directory.Build.props; SHA kompilacji widoczny w O aplikacji.

Lokalny folder Windows: dotnet publish src/Termsy.Desktop -c Release --runtime win-x64 --self-contained false -o artifacts/stage2-win-x64-fd . To przygotowanie plików do uruchomienia na komputerze; nie publikuje nic w sieci. Wariant Debug: artifacts/stage2-debug-win-x64-fd. Brak trimowania i PublishSingleFile.

Publikacja GitHub pozostaje wstrzymana zgodnie z wcześniejszą kontrolą uprawnień. Lokalne commity są zachowywane. Nie tworzymy release ani prerelease.
