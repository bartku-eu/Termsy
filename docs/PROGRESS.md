# Postęp

## Etap 0

Początkowo tylko prompt, UI.png i logo. SDK 10.0.403, runtime 10.0.14, Git 2.54, gh 2.102. Autoryzowane prywatne repo baciany/Termsy, main, bez wcześniejszych commitów. Dostęp GitHub wymaga procesu z dostępem do systemowego magazynu poświadczeń; ograniczony proces błędnie zgłasza nieważny token.

## Etap 1 · 0.1.0-preview.1

Zbudowano Windows win-x64 framework-dependent Debug i Release. 14 testów logiki zaliczonych. Faktycznie uruchomiono na Windows; oglądano dashboard. Test nawigacji wykrył ponowne przypięcie panelu kart do drzewa widoku; poprawiono przez tworzenie nowego panelu przy odświeżaniu.

Ograniczenia względem makiety: uproszczone ikony i styl kart, brak rzeczywistych czasów ostatniego użycia, formularz z pionowymi polami zamiast zwartej siatki, uproszczona lista i statyczny terminal. Logo pochodzi z dostarczonego pliku. Kolor terminala konfiguruje tekst podglądu. Repozytorium pokazane jako tekst w O aplikacji.

Nie przeprowadzono pełnej macierzy DPI 100–200%, dotyku, małych ekranów ani testów Linux. Przeciąganie belki obsługiwane przez Avalonia BeginMoveDrag; zmiana rozmiaru używa mechanizmu okna platformy. Pełne testy dotyku wymagają urządzenia. Preferencje mają atomowy zapis, ale nie ma jeszcze migracji hostów ani magazynu sekretów.

## Kolejność dalszych etapów

1. Ocena wyglądu i poprawki po uwagach użytkownika — bez SSH.
2. Rzeczywisty magazyn hostów, historia, migracje, systemowe sekrety; akceptacja.
3. Wybór biblioteki SSH i VT, PTY, TOFU, izolowane testy; akceptacja.
4. Dostępność, DPI, dotyk, regresja Windows/Linux.
5. RC/RTM: cztery warianty publikacji po zatwierdzeniu.
