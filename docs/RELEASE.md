# Lokalne buildy, Build ID i artefakty

Aktualizacja 2026-12-25: projekt korzysta z nowego standardu Build ID.

## Build ID

- Format: `YYMMDDNNN` — data lokalna + sekwencja dobowa.
- Bieżący build: `Beta Build 261229016`.
- `tools/allocate_build_id.py` rezerwuje kolejny ID i zapisuje `build-state.json` przed kompilacją.
- Przykład: `python tools/allocate_build_id.py`, potem `dotnet build -c Release -p:BuildId=<ID>`.
- `build-state.json` jest śledzony w Git i nie może być resetowany ręcznie.
- `AssemblyVersion`/`FileVersion` = `1.0.0.0`; `InformationalVersion` = `Beta Build <BuildID>`.

## Aktualny artefakt

- Folder: `artifacts/Termsy-Beta-261229016/`
- Platforma: Windows 11 x64 (desktop + Surface Go 2, skalowanie 150%)
- Tryb: framework-dependent
- Wymagany runtime: Microsoft.NETCore.App `10.0.0` lub zgodna nowsza poprawka `10.0.x` x64
- Zawartość: `Termsy.Desktop.exe` i wymagane biblioteki w katalogu root, `START.txt`, `README-TEST.txt`, `THIRD-PARTY-NOTICES.txt`

Uruchamiaj `Termsy.Desktop.exe` z tego folderu, razem z bibliotekami. Nie przenoś samego EXE.

Odtworzenie: `dotnet publish src/Termsy.Desktop -c Release -r win-x64 --self-contained false -p:BuildId=261229016 -o artifacts/Termsy-Beta-261229016`, następnie dodanie plików informacyjnych.

## Zasady

- Projekt **nie używa folderu `Releases/`** — lokalne artefakty testowe są w `artifacts/`.
- Ordinary builds pozostają w `bin/` i `obj/`.
- Brak ZIP, GitHub Release i automatycznych paczek bez zgody użytkownika.
- Wersja 1.0 jest Windows-only; Linux, testy Linux i buildy Linux są odłożone na po 1.0.
- CI: wyłącznie Windows, z loopbackowym fixture SSH.
- Poprzednie artefakty/artefakty testowe są usuwane po przygotowaniu nowego.
