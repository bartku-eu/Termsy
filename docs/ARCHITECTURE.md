# Architektura

- Core: stan kart, demonstracyjne modele hostów, walidacja i kontrakt preferencji; ObservableCollection + INotifyPropertyChanged.
- Desktop: kompozycja DI, widoki Avalonia, zasoby PL/EN. Programowo składane widoki obserwują Workspace; renderowanie i zdarzenia pozostają w warstwie widoku. Dalsza rozbudowa powinna wydzielać komendy i osobne widoki MVVM.
- Infrastructure: wersjonowany, atomowy zapis preferencji do AppData/Termsy lub XDG_CONFIG_HOME/Termsy. Schemat 1; nieznane schematy nie są interpretowane. Migracje starszych danych i magazyn hostów należą do etapu 2.
- Tests: karty, izolacja stanu, wyszukiwanie i walidacja portów/hosta.

Terminal to statyczny TextBlock, jednoznacznie podpisany jako demo. Nie jest emulatorem VT ani TextBoxem udającym interaktywny terminal. Nie ma sieci ani wykonywania poleceń. Docelowy transport, emulator VT, TOFU i magazyny systemowe sekretów zostaną wybrane i zweryfikowane dopiero w etapie 3; żadna biblioteka SSH nie jest obecnie dołączona.

Avalonia 11.3.22 wybrana jako stabilna wersja dostępna w lokalnym cache i zgodna z .NET 10. Źródło: https://www.nuget.org/packages/Avalonia/11.3.22 . Bez zmiany na nowszą główną wersję w trakcie prototypowania.
