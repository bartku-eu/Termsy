# Termsy · 0.1.0-preview.1

Wielokartowy klient SSH dla Windows i Linux, C# / .NET 10 / Avalonia 11.3.22. Obecnie **etap 1: demonstracyjny prototyp interfejsu**, bez transportu SSH. Hosty i historia są przykładowe, przechowywane tylko w pamięci. Hasła nie są zapisywane ani używane. Agent SSH jest niedostępny.

## Uruchomienie

Paczka Windows: rozpakuj całe archiwum i uruchom `Termsy.Desktop.exe`. Wymagany .NET Runtime 10 x64 (nie .NET Framework 4.x). Zachowaj wszystkie biblioteki w folderze.

Kod: `dotnet restore`, `dotnet build`, `dotnet test`, `dotnet run --project src/Termsy.Desktop`.

Na Linux wymagane są biblioteki graficzne Avalonia (X11, fontconfig, libICE, libSM); działanie nie zostało jeszcze przetestowane. CI zawiera niezależny runner Linux.

Nawigacja: karty na górze, + dodaje Start, host zastępuje bieżącą kartę terminalem demonstracyjnym. Ctrl+T, Ctrl+W, Ctrl+Tab. Zębatka otwiera ustawienia. Wybór systemowego motywu jest domyślny. Polski i angielski; ustawienia zapisują się lokalnie. Akcje hosta w menu ⋯. Dane hostów wracają do wartości demo po restarcie.

## Zależności i licencje

Avalonia / Avalonia.Desktop / Fluent Theme 11.3.22: MIT; Microsoft.Extensions.DependencyInjection 10.0.14: MIT; .NET 10: MIT. Zależności przechodnie Avalonia obejmują SkiaSharp (MIT), HarfBuzzSharp (MIT) i biblioteki natywne z własnymi licencjami; ich zawiadomienia należy zachować przy dystrybucji. Testy: xUnit 2.9.3 (Apache-2.0), runner VS 3.1.4 (Apache-2.0), Microsoft.NET.Test.Sdk 17.14.1 (MIT). Materiały logo i referencje dostarczone przez użytkownika; licencja produktu pozostaje do ustalenia przed publicznym wydaniem.

Dokumenty: [architektura](docs/ARCHITECTURE.md), [postęp](docs/PROGRESS.md), [wydania](docs/RELEASE.md).
