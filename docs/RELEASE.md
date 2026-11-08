# Lokalne buildy i wersjonowanie

Aktualne polecenie użytkownika: **bez ZIP-ów i publikowania wydań do ukończenia projektu**. Poprzednie archiwa pozostają historyczne; nowych nie tworzymy. CI nie udostępnia automatycznych archiwów ani artefaktów, wykonuje tylko restore/build/test na Windows i Linux.

Wersjonowanie: 0.1.0-preview.N → 0.x → 1.0.0-rc.N → 1.0.0. Wersja w Directory.Build.props; SHA kompilacji widoczny w O aplikacji.

Lokalny folder Windows: dotnet publish src/Termsy.Desktop -c Release --runtime win-x64 --self-contained false -o artifacts/stage2-win-x64-fd . To przygotowanie plików do uruchomienia na komputerze; nie publikuje nic w sieci. Wariant Debug: artifacts/stage2-debug-win-x64-fd. Brak trimowania i PublishSingleFile.

Publikacja GitHub pozostaje wstrzymana zgodnie z wcześniejszą kontrolą uprawnień. Lokalne commity są zachowywane. Nie tworzymy release ani prerelease.
