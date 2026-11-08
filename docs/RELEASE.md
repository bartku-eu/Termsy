# Wersjonowanie i paczki

0.1.0-preview.N → 0.x → 1.0.0-rc.N → 1.0.0. Wersja wspólna w Directory.Build.props; informacja o commicie jest dopisywana przez SDK do InformationalVersion przy kompilacji z Git.

Pierwszy build Windows: `dotnet publish src/Termsy.Desktop -c Release --runtime win-x64 --self-contained false -o artifacts/win-x64-fd`. Debug w osobnym artifacts/debug-win-x64-fd.

ZIP: Termsy-0.1.0-preview.1-win-x64-fd.zip. Bez trimowania i bez PublishSingleFile. Katalog artifacts ignorowany przez Git. CI Windows/Linux: restore, build, test; artefakt Windows framework-dependent. CI musi faktycznie uruchomić się przed uznaniem Linux za sprawdzony.

RTM po akceptacji: Windows/Linux × framework-dependent/self-contained, osobne katalogi, sumy SHA256 i licencje. Publikacja release wymaga akceptacji użytkownika.
