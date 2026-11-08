# Changelog

## 0.1.0-preview.6

- Subtelne fioletowe podświetlenie ikon belki i zamknięcia karty po najechaniu; zamknięcie okna podświetla się na czerwono. Mocniejszy efekt przy wciśnięciu.
- Wklęsłe dolne łuki aktywnej karty, płynnie łączące ją z obszarem treści, jak w Edge.

## 0.1.0-preview.5

- Tytuły kart wyrównane do lewej; ikona zamknięcia karty zmniejszona o 50%.
- Wspólna oś pionowa ikon ustawień, sterowania oknem oraz dodawania karty; ustawienia mają ikonę wektorową.
- Uwzględnienie OffScreenMargin po maksymalizacji i zmiana narożników na proste, aby system nie przycinał belki.

## 0.1.0-preview.4

- Belka zmniejszona z 54 do 40 px, dopasowane wysokości kart i przycisków.
- Delikatnie fioletowa, półprzezroczysta belka z systemowym AcrylicBlur/Blur i nieprzezroczystym fallbackiem.
- Fioletowa ramka 1 px wokół całego okna; obszar treści pozostaje nieprzezroczysty.

## 0.1.0-preview.3

- Przeciąganie kart zmienia ich kolejność; okno przesuwa się wyłącznie za belkę poza kartami i przyciskami.
- Karty z zaokrągleniem tylko u góry, dochodzące do treści; aktywna karta ma kolor tła okna.
- Większe, rysowane wektorowo i wycentrowane ikony okna oraz zamykania karty.
- Naprawiony szablon widoku przewijania, rolka góra/dół i pojawianie się pasków podczas przewijania.
- 26 testów, w tym symulowane przeciąganie, wybór karty i przewijanie rolką.

## 0.1.0-preview.2

- Przeciąganie za wolną powierzchnię belki i tytuły kart; dwuklik maksymalizuje/przywraca.
- Zamykanie wewnątrz karty; ustawienia i kolorowe symbole okna bez ramek ani tła.
- Równe, elastyczne kafelki ulubionych z odstępem 14 px, zmienna liczba kolumn.
- Wycentrowanie pionowe tekstu wyszukiwarki i paski widoczne tylko podczas przewijania (znikają po 750 ms).
- Ikona aplikacji w belce; .ico pozostaje ikoną okna i zasobem EXE.
- 23 testy, w tym geometria kafelków i struktura karty.

## 0.1.0-preview.1

- Prototyp Avalonia .NET 10: dashboard, hosty demo, formularz, ustawienia, terminal demonstracyjny.
- Karty, polski/angielski, jasny/ciemny/systemowy motyw, zapis preferencji.
- Testy logiki kart, wyszukiwania i walidacji; CI Windows/Linux.
- Brak realnych połączeń SSH; wymagany przegląd wyglądu przed etapem 2.
