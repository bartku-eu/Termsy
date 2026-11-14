# Architektura · etap 2

Aktualizacja 3B: MainWindow.Ssh obsługuje kontrolowane dialogi i cykl życia kart; TerminalPane przechowuje sesję i widok niezależnie od aktywnej karty. SshTerminalView jest adapterem renderowania/input do XTerm.NET. DI rejestruje rzeczywisty connector i magazyn sekretów. Stan i renderowanie wyłącznie na UI, sieć oraz disposal na workerach. Historyczny opis braku połączeń poniżej dotyczy etapu 2.

Aktualizacja 3A: Core dodaje ISshConnector/ISshSession i IHostKeyVerifier; Infrastructure dodaje SshConnector (SSH.NET) i KnownHostStore. Silnik nie jest jeszcze wywoływany z UI, aby nie uruchamiać połączenia bez emulatora VT i okien świadomej akceptacji. Szczegóły w SSH.md; poniższy opis interfejsu etapu 2 pozostaje aktualny.

Core: Workspace zarządza kartami i katalogiem hostów, udostępnia kolekcję tylko do odczytu oraz asynchroniczne operacje zapisu. Zmiany katalogu są serializowane, a widok aktualizuje się po udanym zapisie. Host ma stałe Id, metadane uwierzytelniania, opcjonalny SecretId oraz LastConnectedAt. Żadna właściwość modelu nie przechowuje hasła.

Infrastructure: JsonHostRepository, PreferencesStore, wspólny atomowy zapis plików, WindowsSecretStore oraz LinuxSecretStore. DI komponuje rzeczywiste usługi. VolatileHostRepository i próbki znajdują zastosowanie w testach; aplikacja używa JsonHostRepository.

Desktop: widoki obserwują Workspace. Obsługa formularza, walidacja lokalnego pliku klucza i komunikaty błędów pozostają w warstwie widoku. Zapis hostów, magazynów i preferencji odbywa się poza wątkiem UI; odczyt preferencji podczas tworzenia okna pozostaje krótką synchroniczną operacją startową. Logikę rozbudowywanego formularza warto wydzielić do osobnego ViewModelu przed etapem 3.

Brak transportu SSH i wykonywania komend. Przycisk Połącz wyświetla wyjaśnienie. Statyczny terminal prototypu jest zachowany dla testów regresji, ale nie jest otwierany przez interfejs produkcyjny. Historia nie jest dopisywana na podstawie kliknięć.

Testy obejmują taby, zmiany kolejności, motywy i języki, geometrię, hover, rolkę, formularz, trwałość CRUD, migracje, błędy danych, konflikty i sekrety. Test integracyjny Windows używa losowego wpisu Termsy i usuwa go w finally.

Avalonia 11.3.22 pozostaje stabilną wersją dostępną w środowisku: https://www.nuget.org/packages/Avalonia/11.3.22 .
