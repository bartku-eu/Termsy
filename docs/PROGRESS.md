# Postęp

## Panel O aplikacji według Design.md §5.7 · RC Build 261230009

Zastąpiono kartę About w Ustawieniach dwuczęściowym panelem z separatorem 1 DIP (karta 4 DIP): logo, nazwa, opis, osobne pola Wersja (`RC`) i Build (`261230009`) z `AssemblyInformationalVersion`, a po prawej Twórca BARTKU.EU, linki Strona/GitHub z ikonami, tooltipem i nazwą dostępności, nieaktywne sloty Facebook/X z „wkrótce”/„Coming soon” i copyright. Informacje System/.NET są przyciszone pod panelem. Poniżej 560 DIP panel przechodzi w układ pionowy. Dodano `AboutPanel`, `BuildIdentity`, ikony linków, teksty PL/EN i testy; zaktualizowano `Project.md` i zrzut `settings-dark.png`.

Weryfikacja automatyczna: build Release 261230009 bez ostrzeżeń i błędów; 91/92 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows). Weryfikacja Windows 11 desktop + Surface Go 2 150% pozostaje do wykonania przez użytkownika.

RC Build 261230009 opublikowano w GitHub Releases (`rc-261230009`) jako dwa przenośne ZIP-y Windows x64: `Termsy-RC-261230009-windows-x64-framework-dependent.zip` (wymaga .NET Runtime 10 x64) i `Termsy-RC-261230009-windows-x64-self-contained.zip` (z dołączonym runtime). Repozytorium udostępniono publicznie decyzją właściciela.

## Sekcja O aplikacji · RC Build 261230007

Zaktualizowano sekcję „O aplikacji” w Ustawieniach: `Developer: BARTKU.EU`, `Strona internetowa: bartku.eu` oraz `GitHub: github.bartku.eu` jako klikalne odnośniki otwierane w systemowej przeglądarce. Nie dodano innych social mediów, ponieważ wcześniej ich nie było. Zaktualizowano stopkę README (EN/PL), test `AboutSectionShowsBarkuDeveloperDetails` i zrzut `settings-dark.png`.

Weryfikacja automatyczna: build Release 261230007 bez ostrzeżeń i błędów; 87/88 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows). Weryfikacja Windows 11 desktop + Surface Go 2 150% pozostaje do wykonania przez użytkownika.

## Kandydat RC · RC Build 261230006

Przygotowano pierwszy kandydat RC dla Windows x64. Zakres funkcji jest zamrożony, a `InformationalVersion` zmieniono na `RC Build 261230006`. Uzupełniono README (EN/PL), changelog, dokumentację pakowania i zrzuty ekranu; w README pokazano też zrzut hover kart oraz nową kartę Ustawień „Karty” z przełącznikiem „Utrzymywanie kart”.

Pakiet lokalny: `artifacts/Termsy-RC-261230006/` z wariantami `framework-dependent/` (wymaga .NET Runtime 10 x64) i `self-contained/` (dołączony runtime .NET 10 x64). To lokalny kandydat testowy, nie GitHub Release; binaria pozostają poza Gitem.

Weryfikacja automatyczna: build Release 261230006 bez ostrzeżeń i błędów; 86/87 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows); zrzuty wygenerowane i sprawdzone. Weryfikacja Windows 11 desktop + Surface Go 2 150% oraz akceptacja właściciela pozostają wymagane przed RTM.

## Karty Start i opcjonalne utrzymywanie sesji · Beta Build 261230005

Zamknięcie ostatniej karty innej niż Start (np. Terminal, Ustawienia) otwiera teraz kartę Start zamiast zamykać aplikację. Zamknięcie karty Start, gdy jest jedyną kartą, nadal zamyka całą aplikację. W Ustawieniach w sekcji Karty dodano przełącznik „Utrzymywanie kart” (domyślnie wyłączony): po włączeniu aplikacja przywraca karty po restarcie (bez automatycznego łączenia terminali), a po wyłączeniu zawsze startuje na karcie Start. Preferencja jest zapisywana w `preferences.json`; starsze pliki bez pola `KeepTabs` ładują się z wartością `false`. Dodano testy zachowania zamykania kart, przywracania/ignorowania sesji i przełącznika w Ustawieniach.

Weryfikacja automatyczna: build Release 261230005 bez ostrzeżeń i błędów; 86/87 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows). Weryfikacja Windows 11 desktop + Surface Go 2 150% pozostaje do wykonania przez użytkownika.

## Poprawka ikony ustawień · Beta Build 261230004

Ikonę zębatki ustawień w prawej części belki zastąpiono czytelnym, regularnym 8-zębowym kołem zębatym z okrągłym otworem. Odświeżono zrzuty ekranu.

Weryfikacja automatyczna: build Release 261230004 bez ostrzeżeń i błędów; 82/83 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows). Weryfikacja Windows 11 desktop + Surface Go 2 150% pozostaje do wykonania przez użytkownika.

## Poprawka hover zakładek · Beta Build 261230003

Naprawiono uszkodzony efekt hover na zakładkach. Przyczyną było domyślne tło Fluent Button wewnątrz `TabCaption`, które nakładało zaokrąglony prostokąt tylko na obszar tytułu. `TabCaption` ma teraz własny, przezroczysty szablon `ContentPresenter`; hover rysuje wyłącznie `TabSurface` na pełnej szerokości karty. Dodano test `TabHoverUsesSurfaceWithoutCaptionButtonChrome` oraz zrzut `tabs-hover-dark.png`.

Weryfikacja automatyczna: build Release 261230003 bez ostrzeżeń i błędów; 82/83 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows). Weryfikacja Windows 11 desktop + Surface Go 2 150% pozostaje do wykonania przez użytkownika.

## Delikatny separator belki i kolory Courier · Beta Build 261230002

Pod belką główną dodano bardzo delikatną linię 1 DIP w kolorze `Hairline` (belka ma 36 DIP treści + 1 DIP linii). W motywach Dark/System i Light kolory belki oraz aktywnych zakładek przejęto z Courier: tło belki `#162131` / `#EEF4FC`, aktywnej zakładki i treści `#101824` / `#F5F9FF`. Dodano testy `TitlebarHasSubtleBottomSeparator` i `TitlebarAndTabColorsFollowCourierPalette`; zaktualizowano zrzuty ekranu.

Weryfikacja automatyczna: build Release 261230002 bez ostrzeżeń i błędów; 81/82 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows). Weryfikacja Windows 11 desktop + Surface Go 2 150% pozostaje do wykonania przez użytkownika.

## Poprawka nazwy produktu · Beta Build 261229016

Na ekranie Start przywrócono poprawną nazwę „Termsy” (wcześniej błędnie „Terms y”). Dodano test `HomeBrandUsesCorrectProductName`, zaktualizowano zrzuty i porównanie zakładek. Weryfikacja: build Release 261229016 bez ostrzeżeń i błędów; 79/80 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows).

## Standard zakładek 180 × 36 · Beta Build 261229015

Zakładki Termsy mają teraz stałą szerokość **180 DIP** i wysokość **36 DIP** — wspólny standard dla Termsy, Courier i Noteix (wdrożenie w Courier i Noteix do wykonania na podstawie przekazanego promptu). Przy nadmiarze kart na końcu paska pojawiają się przyciski strzałek w lewo/prawo; aktywna karta jest automatycznie przewijana do widoku, działają też rolka myszy i gest poziomy. Gdy wszystkie karty się mieszczą, strzałki pozostają ukryte i nieaktywne. Dodano testy `SingleTabHidesScrollArrows` i `OverflowingTabsShowArrowsAndScrollBothWays` oraz zrzut `tabs-overflow-dark.png`.

Weryfikacja automatyczna: build Release 261229015 bez ostrzeżeń i błędów; 78/79 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows). Weryfikacja Windows 11 desktop + Surface Go 2 150% pozostaje do wykonania przez użytkownika.

## Styl Noteix · Beta Build 261229012

Przebudowano warstwę wizualną bez zmiany funkcjonalności: płaska belka 40 DIP bez Mica/Acrylic/Glass, ostre narożniki okna, 1 DIP linii oddzielającej i spójne kolory motywu. Karty mają stałą szerokość 200 DIP, 3 DIP akcentu pod aktywną kartą, przezroczyste nieaktywne tła i minimalistyczny przycisk zamknięcia. Dodano `AppIcons` z wektorowymi ikonami Path i zastąpiono nimi znaki Unicode w belce, kartach, hoście, terminalu i wyszukiwaniu. Ikona aplikacji pozostała bez zmian. Zaktualizowano motywy System/Light/Dark/Midnight/Forest/Rose oraz wszystkie zrzuty ekranu.

Dodatkowo uproszczono układ dashboardu i listy hostów: usunięto panele w panelach, wszystkie wiersze hostów mają stałą wysokość i pełną szerokość, ulubione są równymi kafelkami, a wyszukiwanie i akcje mieszczą się w jednym poziomym pasku. Zaktualizowano zrzuty ekranu.

Wprowadzono „kwadratowanie” UI (4 DIP dla paneli, pól i przycisków secondary; 0 DIP dla okna i kart) oraz przyciski główne jako ikona + tekst bez tła i ramki. Ujednolicono palety System/Light/Dark/Midnight/Forest/Rose, zmniejszając kontrast między powierzchniami, panelami, polami i paskami.

Ekran Start zmieniono na wariant B: małe logo i nazwa po lewej, wyszukiwarka pośrodku, „Nowe połączenie” po prawej jako bezramkowy akcent. W kafelkach ulubionych „Połącz” jest na dole po prawej, a panel ma 100 DIP wysokości bez zbędnego pustego miejsca.

Belkę główną zmniejszono do 36 DIP i dopasowano zakładki oraz przyciski. Siatkę ulubionych ustawiono na minimum 300 DIP i odstęp 12 DIP, kartę hosta na MinHeight 100 DIP, a standardowy padding kart na 16 DIP. `build-state.json` i alokator Build ID używają camelCase (`schema`, `date`, `lastSequence`, `lastBuildId`) z zachowaniem bieżących wartości. Zaktualizowano `Project.md`, testy i zrzuty.

Weryfikacja automatyczna: build Release bez ostrzeżeń i błędów; 75/76 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows). Weryfikacja Windows 11 desktop + Surface Go 2 150% pozostaje do wykonania przez użytkownika.

## Funkcje Beta i poprawki Windows · Beta Build 261229012

Dodano menedżer zaufanych kluczy w Ustawieniach, import/eksport hostów JSON bez sekretów, przywracanie sesji/kart po restarcie bez auto-połączenia, wyszukiwanie w terminalu oraz kopiowanie/eksport scrollbacku. Dodano obsługę dotyku i rysika (przesuwanie okna, karty, terminal, przewijanie) z myślą o Surface Go 2. CI ograniczono do Windows i włączono loopbackowy fixture SSH. Linux i jego testy są odłożone poza wersję 1.0.

Wprowadzono nowy standard Build ID (`YYMMDDNNN`) z `build-state.json` i `tools/allocate_build_id.py`; bieżący build to `Beta Build 261229012`. Zrezygnowano z folderu `Releases/` na rzecz `artifacts/`; przygotowano lokalny artefakt `artifacts/Termsy-Beta-261229012/` (EXE i biblioteki w root, `START.txt`, `README-TEST.txt`, `THIRD-PARTY-NOTICES.txt`). Weryfikacja automatyczna: build Release bez ostrzeżeń i błędów; 75/76 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows). Weryfikacja sprzętowa Surface Go 2 i pełny test Windows pozostają do wykonania przez użytkownika.

## Paczka Beta i migracja struktury · 0.3.0-beta.1

Przekształcono projekt do zasad standardu: dodano `Project.md`, `Structure.md`, `Release.md`, `Github.md`, `Design.md` i zaktualizowano `AGENTS.md`; przeniesiono `handoff/` do `docs/handoff/`, `UI.png` i `Termsy_Codex_Prompt.md` do `docs/reference/`, a zasoby ikon/logo do `assets/icons` i `assets/images` (bez duplikatów w `src/.../Assets`). Zasoby Avalonia ładowane są przez `Link` do `Assets/...`.

Przygotowano lokalną paczkę Windows x64 w trybie framework-dependent: `Releases/Termsy-0.3.0-beta.1/`. Pakiet ma EXE i biblioteki w katalogu root, `START.txt`, `README-TEST.txt`, `THIRD-PARTY-NOTICES.txt`; bez `App/` i bez ZIP. Wymaga Microsoft.NETCore.App 10.0.x x64. Wersja projektu i README to `0.3.0-beta.1`.

Weryfikacja: build Release bez ostrzeżeń i błędów; 70/71 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows). Opublikowany EXE to PE x86-64 z osadzonymi wpisami ICO 16–256 i wersją `0.3.0-beta.1`. Usunięto poprzednią paczkę `0.3.0-preview.5`, katalogi `bin`/`obj` i pośrednie pliki budowania. Bez wydania GitHub.

## Nowa ikona aplikacji · 0.3.0-beta.1

Podmieniono ikonę Termsy na nowy zestaw z `PROJECTS/Icons`: wielorozmiarowe ICO 16–256 dla pliku EXE, okna i belki oraz PNG 1024 dla logo startowego. Zasoby zostały przeniesione do `assets/icons` i `assets/images`; kod ładuje je przez zasoby Avalonia `Assets/...`. Ikona projektu w OpenCode została zaktualizowana do PNG 256. Odświeżono wszystkie zrzuty w `docs/screenshots`, aby pokazywały nowe logo.

Weryfikacja: build Release bez ostrzeżeń i błędów, 70/71 testów (1 pominięty: `WindowsVaultRoundTripAndDeletion`, wymaga Windows). Bez ZIP-ów, wydań i publikacji.

## Zrzuty ekranu i dokumentacja · 0.3.0-preview.5

Dodano harness `tools/Termsy.Screenshots` oparty na Avalonia Headless + Skia. Generuje siedem zrzutów głównych widoków do `docs/screenshots`: start w motywie ciemnym i jasnym, listę hostów, formularz połączenia, ustawienia oraz terminal SSH w obu motywach. README zawiera galerię i polecenie regeneracji.

Harness używa wyłącznie fikcyjnych danych demonstracyjnych. Terminal korzysta z lokalnego, scenariuszowego `ISshSession` (bez sieci, bez hostów użytkownika); zrzuty nie są dowodem działania prawdziwego OpenSSH. Wygenerowano 7/7 plików na Linux. Testy: 70/71 zaliczonych, 1 pominięty (`WindowsVaultRoundTripAndDeletion`, wymaga Windows). Pierwszy pełny przebieg ujawnił sporadyczny timeout testu wpisywania tekstu w UI; pojedynczy test i powtórzony pełny przebieg były zielone.

## Podgląd kursora i zamykanie kart · 0.3.0-preview.5

Większe, zawijane przyciski wyboru koloru pokazują próbkę tekstu terminala i kolorowy kursor, kod koloru oraz obramowanie aktualnego wyboru. Kliknięcie zapisuje kolor w preferencjach. Środkowy przycisk myszy zamyka wskazaną kartę bez wcześniejszego przełączania. Zamknięcie ostatniej karty każdą obsługiwaną metodą zamyka okno przez istniejącą ścieżkę anulowania i sprzątania SSH.

Windows: 71/71 testów bez ostrzeżeń kompilacji, w tym środkowy przycisk na nieaktywnej karcie, ostatnia karta przez środkowy przycisk/krzyżyk/Ctrl+W oraz zapis wyboru koloru. Natywnie obejrzano ustawienia z próbkami w izolowanym harnessie QA. Bez testów Linux i bez połączeń z hostami użytkownika. Lokalny build: artifacts/stage4-ui-preview5-win-x64-fd/Termsy.Desktop.exe. Bez ZIP-ów, wydań i GitHub.

## Poprawka kart · 0.3.0-preview.4

Obsługa kliknięcia i przeciągania przeniesiona z przycisku tytułu na całą powierzchnię karty. Przezroczyste tło panelu zapewnia trafianie także w pustym obszarze; zamknięcie jest wyłączone z gestu karty. Przycisk zamknięcia ma dodatkowe 6 px od prawej krawędzi. 67/67 testów Windows z lokalnym fixture SSH, bez połączeń z hostami użytkownika. Nowy test odtwarza klikanie pustej przestrzeni i krawędzi, przeciąganie oraz zamknięcie nieaktywnej karty. Lokalny build: artifacts/stage4-ui-preview4-win-x64-fd/Termsy.Desktop.exe. Bez GitHub, ZIP-ów i wydań.

## Dopracowanie interfejsu · 0.3.0-preview.3

Nieaktywne karty są przezroczyste, z separatorami i delikatnym hover. Aktywna karta łączy się z treścią wklęsłymi łukami. Belka zachowuje 40 px, karty mają 36 px i dopasowują szerokość do okna. Przyciski sesji to fioletowe ikony z tekstem, bez stałego tła i ramki. Pola i listy mają promień 12 px oraz pionowo wycentrowany tekst.

Wspólna paleta dla okna, kart, dialogów i terminala: System, Light, Dark oraz Midnight (Północ), Forest (Leśny), Rose (Różany). Jasne palety mają jasny terminal i ciemniejszą podstawową paletę ANSI. Kolor w preferencjach steruje kursorem. Zmiana wyglądu nie resetuje emulatora ani sesji. Serwer nadal może jawnie ustawiać kolory ANSI/RGB. Nowe motywy zapisują się w dotychczasowym schemacie preferencji. Usunięto zbędny komunikat o nieobsługiwanym agencie SSH z formularza.

Windows: 66/66 testów z włączonym fixture, w tym rzeczywisty SSH loopback i zmiana palety podczas połączenia. Natywnie obejrzano jasny terminal, leśny formularz i różane ustawienia w oznaczonym lokalnym harnessie QA, bez danych użytkownika i połączeń z jego hostami. Linux, pełne DPI i dotyk nadal niezweryfikowane. To poprawki wyglądu, nie zakończenie całego etapu 4.

Lokalny build: artifacts/stage4-ui-win-x64-fd/Termsy.Desktop.exe. Bez ZIP-ów, GitHub i wydań.
## Etap 3B · 0.3.0-preview.2

Interfejs jest podłączony do silnika SSH. Host otwiera terminal w bieżącej karcie. Sekret odczytywany z systemowego magazynu lub podawany w maskowanym oknie (bez zapisu tymczasowego hasła). Po błędzie uwierzytelniania reconnect pozwala podać nowe dane zamiast ponownie wysyłać odrzucony zapisany sekret. Nieznany klucz wymaga osobnej, domyślnie nieakceptującej decyzji z fingerprintem; zmieniony klucz blokuje połączenie i pokazuje oba fingerprinty.

XTerm.NET 1.0.12 (MIT) jest silnikiem parsera/bufora VT. SshTerminalView rysuje bufor w Avalonia i generuje wejście zgodne z trybami emulatora. Brak lokalnych procesów powłoki, TextBoxa terminalowego i automatycznych komend. Obsługiwane: ANSI/kolory/truecolor, Unicode, nadpisywanie/kursor/czyszczenie, bufor alternatywny, klawisze specjalne, Ctrl+C, zaznaczanie, schowek, bracketed paste, rolka i resize PTY. Polecenia serwera dotyczące lokalnego okna/schowka nie są wykonywane.

TerminalPane pozostaje w pamięci per karta podczas nawigacji. Niezależne sesje i kolejki wejścia; disconnect/reconnect oraz cancel. Zamknięcie karty/okna anuluje dialogi i połączenia oraz oczekuje na sprzątanie. Ustawienia otwierają osobną kartę, aby nie zastępować terminala. Historia dopisywana po otwarciu rzeczywistej sesji; błąd zapisu historii nie zrywa SSH.

Weryfikacja Windows: 58 testów zaliczonych z włączonym fixture. Test UI prowadzi przez okno fingerprintu do prawdziwego serwera SSH loopback, wpisuje Unicode, przełącza karty, tworzy dwie niezależne sesje, rozłącza jedną, łączy ponownie i zamyka karty/okno. Testy anulowania hasła, parsera VT i schowka, historii oraz poprzedniej regresji pozostają zielone. Na natywnym Windows obejrzano renderer ze specjalną, oznaczoną próbką ANSI/Unicode (osobny harness QA, bez danych użytkownika). Nie nawiązywano połączeń z hostami użytkownika.

Brak walidacji na Linux/prawdziwym OpenSSH oraz vim/tmux. Pełna macierz DPI, sprzętowy dotyk, rozbudowana IME i nietypowe tryby klawiatury wymagają dalszych testów. Podstawowy renderer nie implementuje obrazów Sixel/Kitty ani specjalnych podwójnych wysokości linii DEC. Wklejanie ograniczone do 64 KB i zgłasza przekroczenie bez wysyłania fragmentu. Plik z zaufanym kluczem po zmianie nie jest automatycznie czyszczony/zastępowany; wymagana niezależna weryfikacja administratora.

Lokalny folder Windows: artifacts/stage3b-win-x64-fd. Bez GitHub, ZIP-ów i wydań. Następnie ocena realnych połączeń przez użytkownika i dopracowanie/testy platformowe w etapie 4.

## Etap 3A · 0.3.0-preview.1

Zakończony pierwszy podetap: kontrakty sesji SSH, SSH.NET 2026.0.0, magazyn zaufanych kluczy serwerów TOFU z jawną zgodą na nieznany klucz i blokowaniem zmiany, PTY, surowe wejście/wyjście, resize, timeout/anulowanie, błędy i sprzątanie po zerwaniu sieci. Szczegóły, zależności i uruchamianie testów: SSH.md.

54/54 testy zaliczone z włączonym serwerem loopback, w tym trzy rzeczywiste testy protokołu SSH. Zidentyfikowano i poprawiono blokujący odczyt po zerwaniu transportu; test wymusza zamknięcie serwera. Windows: kompilacja bez ostrzeżeń/błędów. Nie kontaktowano żadnego hosta użytkownika. Brak testów Linux/OpenSSH.

Zakres celowo ograniczony zgodnie z prośbą o pracę etapową i oszczędność limitu. Integracja z kartami, emulator VT oraz okna hasła/fingerprintu to następny podetap 3B. Obecny przycisk Połącz nadal pokazuje wyjaśnienie; nie prezentuje backendu jako kompletnego terminala. Bez GitHub, ZIP-ów, wydań. Lokalne pliki uruchomieniowe: artifacts/stage3a-win-x64-fd.

## Etap 2 · 0.2.0-preview.1

Gotowe: rzeczywisty, początkowo pusty katalog hostów; trwały CRUD, ulubione, wyszukiwanie offline i sortowanie, edycja metody hasło/klucz, walidacja pól i ścieżki klucza, potwierdzenie usuwania, duplikowanie bez sekretów. Metadane historii są obsługiwane, ale historia nie jest dopisywana przed rzeczywistym udanym połączeniem (etap 3). Przycisk Połącz pokazuje wyjaśnienie, nie otwiera terminala demonstracyjnego.

Windows Credential Manager: rzeczywisty zapis/odczyt/usunięcie; Linux Secret Service przez secret-tool: implementacja gotowa, jeszcze nieprzetestowana na docelowym Linux. Sekrety nie są polami modelu ani JSON. Niedostępny magazyn blokuje zapamiętanie; host można zapisać bez sekretu. Zmiana tożsamości hosta wymaga ponownego podania sekretu. Usuwanie starych wpisów ma trwałą kolejkę ponowień. Szczegóły i ograniczenia transakcji plik/magazyn opisuje STORAGE.md.

Hosty: schemat 2, migracja 1 → 2. Preferencje: schemat 1, migracja 0 → 1. Migracja z kopią .bak, atomowa zamiana pliku, blokada zapisu i wykrywanie konfliktu między instancjami. Nieczytelne/nowsze dane są zachowywane i blokują zapis. Nie ma automatycznej migracji danych demo — nie były wcześniej zapisywane.

Weryfikacja Windows 11: restore i build bez błędów/ostrzeżeń, 47/47 testów. Testy obejmują poprzednią regresję interfejsu oraz zapis hosta z formularza do katalogu tymczasowego i ponowne otwarcie, CRUD, ulubione, migracje, konflikty zapisu, błędne formaty, niekopiowanie sekretów i rollback. Test integracyjny Credential Manager użył losowego wpisu, sprawdził Unicode oraz znak nowej linii i usunął wpis testowy. Wizualnie obejrzano pusty stan rzeczywistej aplikacji oraz nowy formularz, bez dodawania hostów demonstracyjnych do danych użytkownika.

Lokalne buildy Windows framework-dependent: artifacts/stage2-win-x64-fd oraz artifacts/stage2-debug-win-x64-fd. Nie tworzono nowych ZIP-ów ani wydań. CI ograniczono do restore/build/test, bez automatycznych artefaktów. Lokalne commity; push pozostaje wstrzymany zgodnie z wcześniejszą blokadą uprawnień. Nie testowano Linux, sprzętowego dotyku ani pełnej macierzy DPI. Nie nawiązywano żadnych połączeń SSH.

Następny krok po ocenie etapu 2: etap 3, wybór transportu SSH i emulatora VT, weryfikacja kluczy hosta, PTY oraz testy na jawnie wskazanym serwerze testowym. Obecny etap kończy się przed tym zakresem.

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

Początkowo tylko prompt, UI.png i logo. SDK 10.0.403, runtime 10.0.14, Git 2.54, gh 2.102. Autoryzowane prywatne repo bartku-eu/Termsy, main, bez wcześniejszych commitów. Dostęp GitHub wymaga procesu z dostępem do systemowego magazynu poświadczeń; ograniczony proces błędnie zgłasza nieważny token.

## Etap 1 · 0.1.0-preview.1

Zbudowano Windows win-x64 framework-dependent Debug i Release. 14 testów logiki zaliczonych. Faktycznie uruchomiono na Windows; oglądano dashboard. Test nawigacji wykrył ponowne przypięcie panelu kart do drzewa widoku; poprawiono przez tworzenie nowego panelu przy odświeżaniu.

Ograniczenia względem makiety: uproszczone ikony i styl kart, brak rzeczywistych czasów ostatniego użycia, formularz z pionowymi polami zamiast zwartej siatki, uproszczona lista i statyczny terminal. Logo pochodzi z dostarczonego pliku. Kolor terminala konfiguruje tekst podglądu. Repozytorium pokazane jako tekst w O aplikacji.

Nie przeprowadzono pełnej macierzy DPI 100–200%, dotyku, małych ekranów ani testów Linux. Przeciąganie belki obsługiwane przez Avalonia BeginMoveDrag; zmiana rozmiaru używa mechanizmu okna platformy. Pełne testy dotyku wymagają urządzenia. Preferencje mają atomowy zapis, ale nie ma jeszcze migracji hostów ani magazynu sekretów.

## Końcowa weryfikacja

18/18 testów zaliczonych: 14 testów logiki oraz 4 testy Avalonia Headless obejmujące ponowną nawigację wszystkich widoków, karty, motywy Light/Dark/System i języki PL/EN przy 760×560. Build bez błędów i ostrzeżeń. Wizualnie obejrzano dashboard jasny oraz ustawienia jasne i ciemne na Windows 11 (build 26200); zmiana motywu i nawigacja działają po poprawce. Nie oznacza to pełnego audytu wszystkich ekranów ani DPI.

Push do bartku-eu/Termsy został odrzucony przez automatyczną kontrolę uprawnień: wymagana jest bezpośrednia zgoda użytkownika na eksport źródeł i grafik do tego repozytorium. Commit i paczka pozostają lokalnie; CI nie zostało uruchomione.

## Kolejność dalszych etapów

1. Ocena wyglądu i poprawki po uwagach użytkownika — bez SSH.
2. Rzeczywisty magazyn hostów, historia, migracje, systemowe sekrety; akceptacja.
3. Wybór biblioteki SSH i VT, PTY, TOFU, izolowane testy; akceptacja.
4. Dostępność, DPI, dotyk, regresja Windows/Linux.
5. RC/RTM: cztery warianty publikacji po zatwierdzeniu.
