# Changelog

## RC · Build 261230009 — Windows

- Przebudowano panel „O aplikacji” według Design.md §5.7: dwuczęściowa karta 4 DIP z separatorem 1 DIP — po lewej logo, nazwa, opis, osobne pola Wersja (`RC`) i Build (`261230009`) czytane z metadanych; po prawej Twórca BARTKU.EU, klikalne linki Strona i GitHub z ikonami, tooltipem i nazwą dostępności, nieaktywne sloty Facebook/X z „wkrótce”/„Coming soon” oraz copyright. Poniżej przyciszone informacje System/.NET. Panel układa się pionowo poniżej 560 DIP. Dodano testy i zaktualizowano zrzut `settings-dark.png`.
- Build ID `261230009` i lokalny pakiet `artifacts/Termsy-RC-261230009/`; opublikowany GitHub Release `rc-261230009` z paczkami ZIP `framework-dependent` i `self-contained` dla Windows x64.

## RC · Build 261230007 — Windows

- Zaktualizowano sekcję O aplikacji: Developer: BARTKU.EU, strona internetowa: bartku.eu, GitHub: github.bartku.eu (klikalne odnośniki). Innych linków/ikon social media nie było, więc ich nie dodawano.
- Stopka README (EN/PL) pokazuje BARTKU.EU, bartku.eu i github.bartku.eu.
- Build ID `261230007` i lokalny pakiet `artifacts/Termsy-RC-261230007/`.

## RC · Build 261230006 — Windows

- Kandydat RC Windows x64 (framework-dependent oraz self-contained); zakres funkcji zamrożony.
- Karty: stały rozmiar 180 × 36 DIP, przewijanie strzałkami przy nadmiarze, poprawny hover bez wewnętrznego tła przycisku; delikatny separator 1 DIP pod belką i kolory belki/zakładek z Courier w Dark/System i Light; regularna ikona zębatki ustawień.
- Zamykanie kart: ostatnia karta inna niż Start otwiera Start; zamknięcie jedynej karty Start zamyka aplikację.
- Sesje: opcja „Utrzymywanie kart” w Ustawieniach (domyślnie wyłączona); bez niej restart startuje na karcie Start, z nią przywraca karty bez automatycznego łączenia terminali.
- Naprawiona nazwa „Terms y” → „Termsy”; testy i zrzuty ekranu zaktualizowane.
- Weryfikacja: build Release 0 ostrzeżeń/0 błędów; 86/87 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows).
- Lokalny pakiet: `artifacts/Termsy-RC-261230006/` (framework-dependent + self-contained), bez GitHub Release.

## Beta · Build 261230005 — Windows

- Zamknięcie ostatniej karty innej niż Start otwiera kartę Start; zamknięcie karty Start, gdy jest jedyną, zamyka aplikację.
- Przywracanie sesji jest opcjonalne: w Ustawieniach → Karty dodano przełącznik „Utrzymywanie kart” (domyślnie wyłączony). Gdy wyłączony, po zamknięciu i ponownym uruchomieniu aplikacja startuje na karcie Start; po włączeniu karty są przywracane jak dotychczas.
- Build ID `261230005` i lokalny artefakt `artifacts/Termsy-Beta-261230005/`.

## Beta · Build 261230004 — Windows

- Poprawiono ikonę zębatki ustawień w belce: nowy, regularny 8-zębowy kontur koła zębatego z okrągłym otworem zamiast zniekształconej wcześniejszej ścieżki.
- Build ID `261230004` i lokalny artefakt `artifacts/Termsy-Beta-261230004/`.

## Beta · Build 261230003 — Windows

- Naprawiono efekt hover na zakładkach: `TabCaption` nie używa już domyślnego szablonu Fluent Button z zaokrąglonym tłem; podświetlenie pochodzi wyłącznie z pełnej powierzchni karty `TabSurface`.
- Dodano test `TabHoverUsesSurfaceWithoutCaptionButtonChrome` i zrzut `docs/screenshots/tabs-hover-dark.png`.
- Build ID `261230003` i lokalny artefakt `artifacts/Termsy-Beta-261230003/`.

## Beta · Build 261230002 — Windows

- Dodano bardzo delikatny 1 DIP separator pod belką główną (kolor `Hairline`), z zachowaniem 36 DIP wysokości zawartości belki.
- Kolory belki i zakładek w motywach Dark/System i Light przejęte z Courier: belka `#162131` / `#EEF4FC`, aktywna zakładka i tło treści `#101824` / `#F5F9FF`.
- Build ID `261230002` i lokalny artefakt `artifacts/Termsy-Beta-261230002/`.

## Beta · Build 261229016 — Windows

- Poprawiono nazwę produktu na ekranie Start: „Terms y” → „Termsy”; dodano test regresyjny `HomeBrandUsesCorrectProductName`.
- Build ID `261229016` i lokalny artefakt `artifacts/Termsy-Beta-261229016/`.

## Beta · Build 261229015 — Windows

- Standard zakładek ujednolicony do **180 × 36 DIP** (wcześniej 200 × 36 DIP w Termsy); zaktualizowano testy i zrzuty ekranu.
- Przy nadmiarze kart na końcu paska pojawiają się strzałki przewijania w lewo/prawo; aktywna karta jest automatycznie przybliżana, obsługa rolki myszy i gestu poziomego. Bez nadmiaru strzałki są ukryte.
- Nowy zrzut `docs/screenshots/tabs-overflow-dark.png`; zaktualizowano porównanie w `docs/reference/tabs-comparison.png`.
- Build ID `261229015` i lokalny artefakt `artifacts/Termsy-Beta-261229015/` (bez folderu `Releases/`).

## Beta · Build 261229012 — Windows

- Belka główna zmniejszona do 36 DIP; dopasowane zakładki i przyciski ikon. Kwadratowe promienie: okno 0, karty 4, zakładki 0 DIP.
- Siatka ulubionych: minimalna szerokość karty 300 DIP, odstęp 12 DIP; karta hosta MinHeight 100 DIP; standardowy padding kart 16 DIP.
- `build-state.json` ujednolicone do camelCase (`schema`, `date`, `lastSequence`, `lastBuildId`) z zachowaniem wartości.
- Ekran Start w wariancie B: małe logo i nazwa po lewej, wyszukiwarka pośrodku, „Nowe połączenie” po prawej jako ikona + tekst bez ramki i tła.
- Kafelki ulubionych: „Połącz” na dole po prawej, panel skrócony do 100 DIP bez pustego miejsca; usunięto separator przed „Ostatnio używane”.
- „Kwadratowanie” interfejsu: panele, listy, pola i przyciski secondary mają 4 DIP promienia; okno i karty 0 DIP.
- Przyciski główne są bez tła i ramki: ikona + tekst w kolorze akcentu; stany hover/pressed/focus zachowują czytelność.
- Ujednolicona, mniej kontrastowa paleta we wszystkich motywach: bliższe powierzchnie, tła pól, pasków i paneli, delikatniejsze linie i hover.
- Nowy układ listy hostów: jeden płaski obszar zamiast paneli w panelach, pełnej szerokości wiersze o stałej wysokości, wspólny komponent dla dashboardu i „Wszystkich hostów”.
- Równe kafelki ulubionych, jeden poziomy pasek wyszukiwania i akcji, responsywne kolumny wierszy hosta.
- Płaska belka 40 DIP z logo i kartami w jednej linii, bez Mica/Acrylic/Glass, ostre narożniki.
- Nowy płaski styl okna: belka 40 DIP bez Mica/Acrylic/Glass, ostre narożniki, 1 DIP linii oddzielającej, spójne kolory motywu.
- Nowe karty w stylu Noteix: stała szerokość 200 DIP, 3 DIP akcentu pod aktywną kartą, przezroczyste nieaktywne karty, wektorowe ikony i minimalny przycisk zamknięcia.
- Nowy zestaw wektorowych ikon UI (Path, zaokrąglone końce) w belce, kartach, hostach, terminalu i wyszukiwaniu; ikona aplikacji bez zmian.
- Menedżer zaufanych kluczy hostów w Ustawieniach (lista, fingerprinty, usuwanie zaufania).
- Import i eksport hostów w formacie JSON bez sekretów i historii.
- Przywracanie kart i hostów po restarcie bez automatycznego łączenia.
- Wyszukiwanie w terminalu (`Ctrl+F`) oraz kopiowanie całego bufora i eksport scrollbacku.
- Obsługa dotyku i rysika na Surface Go 2: przesuwanie okna, karty, terminal i przewijanie.
- CI wyłącznie Windows z loopbackowym fixture SSH; usunięto plan i buildy Linux z zakresu 1.0.
- Build ID `261229012` i lokalny artefakt `artifacts/Termsy-Beta-261229012/` (bez folderu `Releases/`).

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
