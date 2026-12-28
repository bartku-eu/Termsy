# Changelog

## Beta · Build 261225002 — Windows

- Menedżer zaufanych kluczy hostów w Ustawieniach (lista, fingerprinty, usuwanie zaufania).
- Import i eksport hostów w formacie JSON bez sekretów i historii.
- Przywracanie kart i hostów po restarcie bez automatycznego łączenia.
- Wyszukiwanie w terminalu (`Ctrl+F`) oraz kopiowanie całego bufora i eksport scrollbacku.
- Obsługa dotyku i rysika na Surface Go 2: przesuwanie okna, karty, terminal i przewijanie.
- CI wyłącznie Windows z loopbackowym fixture SSH; usunięto plan i buildy Linux z zakresu 1.0.
- Build ID `261225002` i lokalny artefakt `artifacts/Termsy-Beta-261225002/` (bez folderu `Releases/`).

## 0.3.0-beta.1 · Beta

- Nowa ikona aplikacji Termsy: wielorozmiarowe ICO 16–256 dla EXE, okna i belki oraz PNG 1024 dla logo startowego.
- Lokalna paczka testowa Windows x64 framework-dependent w formacie ZIP, gotowa do testów produkcyjnych.
- Odświeżone zrzuty ekranu i dokumentacja ikony.

## 0.3.0-preview.5 · podgląd kursora i zamykanie kart

- Większe przyciski kolorów kursora (180 × 80 px), tekst terminala i kursor w wybranym kolorze, kod koloru oraz obramowanie aktualnego wyboru.
- Środkowy przycisk myszy zamyka wskazaną kartę. Zamknięcie ostatniej karty przez mysz, krzyżyk lub Ctrl+W zamyka aplikację i sprząta sesje.
- 71/71 testów Windows. Natywnie obejrzano ustawienia z podglądami kolorów w izolowanym harnessie QA.

## 0.3.0-preview.4 · poprawka kart

- Kliknięcie i przeciąganie działają na całej powierzchni karty, także poza tytułem. Przycisk zamykania pozostaje oddzielną akcją.
- Prawy margines zamknięcia zwiększony o 6 px dla równiejszych odstępów.
- 67/67 testów, w tym klikanie pustego obszaru i krawędzi, przeciąganie oraz zamknięcie nieaktywnej karty.

## 0.3.0-preview.3 · dopracowanie interfejsu

- Nieaktywne karty bez tła, subtelne separatory i hover; elastyczna szerokość, ciaśniejsze odstępy i aktywna karta połączona z treścią dolnymi łukami.
- Rozłącz i Połącz ponownie jako fioletowe ikony z tekstem, bez ramki, z subtelnym cieniem i podświetleniem.
- Wspólne tło karty i terminala, jasny terminal oraz motywy Północ, Leśny i Różany; zmiana wyglądu zachowuje sesję i bufor.
- Czytelniejsze podstawowe kolory ANSI w jasnych motywach, zaokrąglone pola i listy z wycentrowanym pionowo tekstem.
- Usunięta informacja o niedostępnym agencie z formularza; obsługiwane metody pozostają hasło i plik klucza.
- 66 testów, w tym zmiana motywu podczas rzeczywistej sesji SSH loopback i trwałość dodatkowych motywów.
## 0.3.0-preview.2 · etap 3B

- Przycisk Połącz uruchamia rzeczywistą sesję SSH w bieżącej karcie.
- Maskowane okno hasła/passphrase, odczyt magazynu systemowego, jawne potwierdzenie fingerprintu i ostrzeżenie o zmianie klucza.
- XTerm.NET 1.0.12 z adapterem renderowania i wejścia Avalonia, bez lokalnej powłoki i bez TextBoxa udającego terminal.
- ANSI/VT, Unicode, kolory, kursor, bufor alternatywny, klawisze specjalne, Ctrl+C, zaznaczenie/kopiowanie/wklejanie i przewijanie.
- Trwały widok i izolowana sesja każdej karty, stany połączenia, cancel/disconnect/reconnect, resize i cleanup przy zamykaniu.
- Historia zapisywana po rzeczywistym otwarciu PTY; ustawienia w osobnej karcie podczas trwania sesji.
- 58 testów, w tym pełna ścieżka UI → fingerprint → lokalne SSH → terminal → dwie sesje → reconnect → zamknięcie.

## 0.3.0-preview.1 · etap 3A

- Silnik SSH.NET: hasło/klucz, PTY, surowe bajty, resize i izolowane sesje.
- TOFU: jawna zgoda na nieznany klucz, fingerprint SHA256, blokada zmienionego klucza i pinning rekey.
- Timeout, anulowanie, ograniczona kolejka wyjścia i sprzątanie po zerwaniu połączenia.
- Izolowane testy rzeczywistego protokołu SSH na serwerze loopback; brak połączeń z hostami użytkownika.
- Integracja terminala i okien uwierzytelniania z UI pozostaje na podetap 3B.

## 0.2.0-preview.1 · etap 2

- Pusty stan pierwszego uruchomienia; brak danych demonstracyjnych w aplikacji.
- Trwałe hosty: tworzenie, edycja, usuwanie z potwierdzeniem, duplikowanie bez sekretów, ulubione, lokalne wyszukiwanie i sortowanie.
- Atomowy zapis, identyfikatory hostów, schemat danych, migracje z kopią bezpieczeństwa i wykrywanie konfliktów między oknami.
- Windows Credential Manager oraz backend Linux Secret Service przez secret-tool; jawne błędy bez fallbacku do plaintext.
- Dane hasła i passphrase nie trafiają do JSON; zmiana tożsamości hosta wymaga ponownego podania sekretu. Kolejka usuwania starych wpisów magazynu.
- Trwałe preferencje z migracją, ochroną przed uszkodzonym/nowszym formatem i konfliktem zapisu.
- SSH niedostępne do etapu 3; historia nie zawiera fikcyjnych połączeń.
- Wyłączono tworzenie archiwów/artefaktów CI oraz publikację wydań zgodnie z decyzją użytkownika. Tylko lokalne foldery z EXE.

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
