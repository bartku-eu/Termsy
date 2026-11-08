# Postęp

## Poprawki prototypu · 0.1.0-preview.6

Ikony belki (nowa karta, ustawienia, minimalizacja, maksymalizacja i zamknięcie), a także zamykanie kart mają podświetlenie po najechaniu i mocniejsze przy wciśnięciu. Standardowo tło jest przezroczyste; hover jest fioletowy, dla zamknięcia okna czerwony. Nowy kształt aktywnej karty ma wklęsłe dolne łuki o promieniu 8 px. Łuki są rysowane w kolorze treści, ponad sąsiadującymi kartami i z zapasem miejsca dla pierwszej karty.

Obejrzano dolne łuki i czerwony hover zamknięcia w działającym oknie Windows 11. Dodano test najechania i opuszczenia wszystkich sześciu rodzajów ikon; zachowano testy przeciągania, wyboru kart, wspólnej osi i przewijania. Publikacja GitHub oraz testy Linux i pełnej macierzy DPI nadal pozostają otwarte.

## Poprawki prototypu · 0.1.0-preview.5

Tytuły kart wyrównane do lewej. Symbol zamknięcia ma skalę 50%, z pozostawionym wygodniejszym obszarem kliknięcia. Przycisk dodawania karty i wszystkie kontrolki po prawej mają wspólną oś; zębatka jest wektorowa, niezależna od metryki czcionki. Ramka okna uwzględnia OffScreenMargin przy maksymalizacji i zeruje zaokrąglenia; ponownie aktualizuje się przy zmianie stanu, położenia i skali.

Obejrzano normalne i zmaksymalizowane okno Windows 11 — pełna wysokość belki pozostaje widoczna. Dodano test wspólnej osi przycisków, rozszerzono sprawdzenie wyrównania tytułu i skali zamknięcia. Testy Linux i pełna macierz DPI nadal nieprzeprowadzone; publikacja GitHub pozostaje wstrzymana.

## Poprawki prototypu · 0.1.0-preview.4

Belka zmniejszona z 54 do 40 px (26%); wysokości kart i kontrolek dostosowane. Delikatnie fioletowa belka o częściowej przezroczystości, fioletowa ramka 1 px na całym obwodzie. Okno prosi system o AcrylicBlur, następnie Blur, a przy braku obsługi używa nieprzezroczystego tła. Treść oraz stopka są zawsze nieprzezroczyste. Efekt zależy od ustawień przezroczystości i kompozytora systemowego.

26/26 testów zaliczonych; kompilacja bez ostrzeżeń i błędów. Obejrzano cieńszą belkę, odcień i ramkę w działającym oknie Windows. Test Linux i pełna macierz DPI nadal nieprzeprowadzone. Publikacja GitHub pozostaje wstrzymana zgodnie z wcześniejszą blokadą.

## Poprawki prototypu · 0.1.0-preview.3

Przeciąganie kart służy teraz do zmiany kolejności bez zmiany aktywnej sesji. Kliknięcie wybiera kartę. Kontrolki i całe powierzchnie kart są wyłączone z obszaru przesuwania okna. Karty dochodzą do treści i mają tylko górne zaokrąglenia, aktywna karta przyjmuje tło okna. Ikony okna i zamykania karty są wektorowe i centrowane geometrycznie.

Przyczyną niedziałającej rolki był brak StyleKeyOverride w klasie pochodnej ScrollViewer: brak właściwego szablonu Fluent. Naprawiono szablon oraz ograniczono pokazywanie pasków do bieżącego widoku przewijania, bez zmieniania pasków zagnieżdżonych kontrolek.

26/26 testów zaliczonych. Nowe testy generują zdarzenia myszy: przeciągnięcie zmienia kolejność, kliknięcie wybiera kartę, rolka przesuwa treść w obie strony i pokazuje pionowy pasek. W działającym oknie Windows 11 obejrzano nowy wygląd, dodano kartę, przeciągnięto aktywną kartę w lewo i potwierdzono nową kolejność; przewinięto dashboard rolką i zaobserwowano pionowy pasek. Ograniczenia platformowe i blokada publikacji z poprzednich raportów pozostają aktualne.

## Poprawki prototypu · 0.1.0-preview.2

Poprawiono przeciąganie belki, zintegrowano zamykanie wewnątrz kart, usunięto ramki i tła z ustawień i kontrolek okna (ikony: minimalizuj niebieska, maksymalizuj zielona, zamknij czerwona). Kafelki ulubionych mają 14 px odstępu, równą elastyczną szerokość i zmienną liczbę kolumn. Wyszukiwarka centruje tekst pionowo. Paski przewijania są schowane w spoczynku i znikają 750 ms po ostatniej zmianie pozycji. Dodano ikonę w belce; plik .ico jest osadzany także w EXE.

Build Debug bez błędów i ostrzeżeń; 23/23 testy (logika, nawigacja, PL/EN, motywy, geometria siatki oraz przycisk zamknięcia wewnątrz karty). Obejrzano działający ciemny dashboard na Windows 11, sprawdzono przesunięcie okna za środek belki. Brak nowych testów Linux i sprzętowego dotyku. Repozytorium pozostaje lokalne do czasu bezpośredniej zgody na push zgodnie z wcześniejszą blokadą.

## Etap 0

Początkowo tylko prompt, UI.png i logo. SDK 10.0.403, runtime 10.0.14, Git 2.54, gh 2.102. Autoryzowane prywatne repo baciany/Termsy, main, bez wcześniejszych commitów. Dostęp GitHub wymaga procesu z dostępem do systemowego magazynu poświadczeń; ograniczony proces błędnie zgłasza nieważny token.

## Etap 1 · 0.1.0-preview.1

Zbudowano Windows win-x64 framework-dependent Debug i Release. 14 testów logiki zaliczonych. Faktycznie uruchomiono na Windows; oglądano dashboard. Test nawigacji wykrył ponowne przypięcie panelu kart do drzewa widoku; poprawiono przez tworzenie nowego panelu przy odświeżaniu.

Ograniczenia względem makiety: uproszczone ikony i styl kart, brak rzeczywistych czasów ostatniego użycia, formularz z pionowymi polami zamiast zwartej siatki, uproszczona lista i statyczny terminal. Logo pochodzi z dostarczonego pliku. Kolor terminala konfiguruje tekst podglądu. Repozytorium pokazane jako tekst w O aplikacji.

Nie przeprowadzono pełnej macierzy DPI 100–200%, dotyku, małych ekranów ani testów Linux. Przeciąganie belki obsługiwane przez Avalonia BeginMoveDrag; zmiana rozmiaru używa mechanizmu okna platformy. Pełne testy dotyku wymagają urządzenia. Preferencje mają atomowy zapis, ale nie ma jeszcze migracji hostów ani magazynu sekretów.

## Końcowa weryfikacja

18/18 testów zaliczonych: 14 testów logiki oraz 4 testy Avalonia Headless obejmujące ponowną nawigację wszystkich widoków, karty, motywy Light/Dark/System i języki PL/EN przy 760×560. Build bez błędów i ostrzeżeń. Wizualnie obejrzano dashboard jasny oraz ustawienia jasne i ciemne na Windows 11 (build 26200); zmiana motywu i nawigacja działają po poprawce. Nie oznacza to pełnego audytu wszystkich ekranów ani DPI.

Push do baciany/Termsy został odrzucony przez automatyczną kontrolę uprawnień: wymagana jest bezpośrednia zgoda użytkownika na eksport źródeł i grafik do tego repozytorium. Commit i paczka pozostają lokalnie; CI nie zostało uruchomione.

## Kolejność dalszych etapów

1. Ocena wyglądu i poprawki po uwagach użytkownika — bez SSH.
2. Rzeczywisty magazyn hostów, historia, migracje, systemowe sekrety; akceptacja.
3. Wybór biblioteki SSH i VT, PTY, TOFU, izolowane testy; akceptacja.
4. Dostępność, DPI, dotyk, regresja Windows/Linux.
5. RC/RTM: cztery warianty publikacji po zatwierdzeniu.
