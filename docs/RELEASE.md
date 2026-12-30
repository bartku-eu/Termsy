# Lokalne buildy, Build ID i artefakty

Aktualizacja 2026-12-30: bieżący kandydat RC korzysta ze standardu Build ID i lokalnych pakietów w `artifacts/`.

## Build ID

- Format: `YYMMDDNNN` — data lokalna + sekwencja dobowa.
- Bieżący build: `RC Build 261230009`.
- `tools/allocate_build_id.py` rezerwuje kolejny ID i zapisuje `build-state.json` przed kompilacją.
- Przykład: `python tools/allocate_build_id.py`, potem `dotnet build -c Release -p:BuildId=<ID>`.
- `build-state.json` jest śledzony w Git i nie może być resetowany ręcznie.
- `AssemblyVersion`/`FileVersion` = `1.0.0.0`; `InformationalVersion` = `RC Build <BuildID>` (przed RTM).

## Aktualny pakiet RC

- Lokalny folder: `artifacts/Termsy-RC-261230009/`
- GitHub Release: `rc-261230009` — https://github.com/bartku-eu/Termsy/releases/tag/rc-261230009
- Archiwa ZIP w wydaniu:
  - `Termsy-RC-261230009-windows-x64-framework-dependent.zip` — wariant framework-dependent,
  - `Termsy-RC-261230009-windows-x64-self-contained.zip` — wariant self-contained.
- Platforma: Windows 11 x64 (desktop + Surface Go 2, skalowanie 150%)
- Warianty:
  - `framework-dependent/` — wymaga Microsoft.NETCore.App `10.0.0` lub zgodnej nowszej poprawki `10.0.x` x64,
  - `self-contained/` — zawiera dołączony runtime .NET 10 x64 (nie wymaga instalacji .NET).
- Zawartość: `Termsy.Desktop.exe` i wymagane biblioteki/native runtime w katalogu wybranego wariantu; w katalogu głównym pakietu `START.txt`, `README-TEST.txt`, `THIRD-PARTY-NOTICES.txt`.

Uruchamiaj `Termsy.Desktop.exe` z folderu wybranego wariantu, razem z bibliotekami. Nie przenoś samego EXE.

Odtworzenie:

```bash
dotnet publish src/Termsy.Desktop -c Release -r win-x64 --self-contained false -p:BuildId=261230009 -o artifacts/Termsy-RC-261230009/framework-dependent
dotnet publish src/Termsy.Desktop -c Release -r win-x64 --self-contained true -p:BuildId=261230009 -o artifacts/Termsy-RC-261230009/self-contained
```

## Zasady

- Projekt **nie używa folderu `Releases/`** — lokalne pakiety RC/testowe są w `artifacts/` (folder jest ignorowany przez Git).
- Ordinary builds pozostają w `bin/` i `obj/`.
- Publikacja RC Build 261230009 (dwa ZIP-y) w GitHub Releases odbywa się na wyraźną zgodę właściciela; kolejne automatyczne publikacje wymagają osobnej zgody.
- RC jest kandydatem testowym, nie finalnym RTM.
- Wersja 1.0 jest Windows-only; Linux, testy Linux i buildy Linux są odłożone na po 1.0.
- CI: wyłącznie Windows, z loopbackowym fixture SSH.
- Poprzednie lokalne artefakty testowe są usuwane po przygotowaniu nowego.
