# Termsy — zasady pracy agenta

Agent może sam analizować repozytorium, poprawiać lokalne błędy, dodawać testy regresyjne, aktualizować dokumentację, budować i uruchamiać izolowane testy oraz przygotowywać lokalne foldery testowe.

Zapytaj przed breaking change danych, usuwaniem danych, zmianą magazynu sekretów, nową funkcją produktową, nową zależnością, zmianą wersji .NET/Avalonia/SSH.NET/XTerm.NET, połączeniem z hostem użytkownika albo publikacją GitHub/release/ZIP. Po każdej ukończonej poprawce lub etapie zapytaj, czy zaktualizować GitHub.

Weryfikacja: `dotnet build -c Release` i `dotnet test -c Release`; dla SSH/UI ustaw `TERMSY_TEST_NODE` przed buildem. Jeśli Node/Linux nie są dostępne, zgłoś pominięcie. Raportuj zmienione pliki, testy wykonane/pominięte, ograniczenia i hash commita tylko gdy commit wykonano.

Cykl: przeczytaj handoff, sprawdź status/SDK/gałąź/wersję, zaplanuj mały zakres i test regresyjny, zmień minimum modułów, zbuduj i przetestuj, zaktualizuj dokumentację, zapytaj o GitHub. Nie przepisuj działających warstw.
