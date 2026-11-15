# TERMSY — MASTER PROMPT DLA CODEX

Jesteś autonomicznym inżynierem oprogramowania .NET, projektantem UI/UX i testerem. Zbuduj od podstaw aplikację **Termsy**, prosty, nowoczesny, wielokartowy terminal SSH na Windows 11 i Linux. Pracuj etapowo. Priorytetem pierwszego etapu jest **działający szablon wizualny**, nie implementacja połączeń SSH.

## 1. Podstawowe zasady

- Technologia: **C# / .NET 10, Avalonia UI**, architektura MVVM, modularny kod, jeden współdzielony projekt na Windows i Linux. Użyj stabilnych, zgodnych wersji pakietów dostępnych w środowisku; nie aktualizuj bez potrzeby do prerelease.
- Aplikacja ma wyglądać nowocześnie, jak natywne narzędzie Windows 11: zaokrąglone narożniki, staranne odstępy, subtelne obramowania, ciemne granatowo-grafitowe powierzchnie, fioletowy kolor akcentowy, czytelna typografia. Wersja jasna równie dopracowana.
- **Makiety graficzne przekazane w rozmowie stanowią referencję**. Jeśli nie masz do nich dostępu w repozytorium lub w kontekście, poproś o ich wskazanie; nie twierdź, że widziałeś pliki, których nie masz.
- **Żadnego sidebara**. Cała nawigacja odbywa się w kartach u góry. Wspólna belka aplikacji z kartami, przyciskiem `+`, zębatką ustawień i systemowymi przyciskami minimalizacji, maksymalizacji oraz zamykania.
- Przy starcie otwiera się jedna karta `Start` z dashboardem. Wybór hosta zamienia **bieżącą kartę Start** w terminal danego hosta. Przycisk `+` tworzy nową kartę `Start`; kolejne połączenia mogą działać równolegle w osobnych kartach. Nie przenoś kart na dół okna.
- To jest **wyłącznie klient SSH**. Nie implementuj SFTP, menedżera plików, Dockera, WoL, panelu webowego ani innych funkcji Portside.
- Interfejs w języku polskim jako domyślnym, z możliwością przełączenia na angielski. Wszystkie teksty UI lokalizowane z zasobów, nie wpisywane na sztywno w widokach.
- Domyślny motyw: zgodny z systemem. W ustawieniach: jasny, ciemny, systemowy.
- Preferuj prostotę użytkowania, niezawodność, bezpieczeństwo i możliwość dalszej rozbudowy bez komplikowania MVP.

## 2. Ekrany i zachowanie

### Dashboard w karcie Start

- Logo i nagłówek `Termsy`, podtytuł `Połącz się. Pracuj. Prosto.`
- Pole `Szukaj połączenia...` i przycisk `+ Nowe połączenie`.
- Sekcja `Ulubione`: kafelki zapisanych hostów, gwiazdka do oznaczania/odznaczania, odnośnik `Zobacz wszystkie`.
- Sekcja `Ostatnio używane`: lista hostów, adres, czas ostatniego użycia, możliwość szybkiego połączenia.
- `Zobacz wszystkie` otwiera w **tej samej karcie** widok pełnej listy hostów, z czytelnym powrotem do dashboardu. Bez sidebara.
- Pusty stan przy pierwszym uruchomieniu: zachęta do dodania pierwszego hosta. Przykładowe hosty są dozwolone tylko w trybie demonstracyjnym etapu UI, nie jako rzeczywiste dane użytkownika.

### Pełna lista hostów

- Wyszukiwanie, sortowanie, ulubione, nazwa, adres, port, użytkownik, akcje `Połącz`, `Edytuj`, `Duplikuj`, `Usuń`.
- Usunięcie wymaga potwierdzenia. Wyszukiwanie działa bez połączenia z internetem.

### Dodawanie/edycja hosta

- Pola: nazwa, hostname/IP, port (domyślnie 22), użytkownik, metoda uwierzytelniania: hasło, klucz prywatny lub SSH agent (jeśli obsługiwany i przetestowany na danej platformie).
- Opcja `Dodaj do ulubionych`, przyciski `Anuluj`, `Zapisz` i ewentualnie `Połącz`.
- Walidacja hosta, portu i wymaganych pól. Nie zapisuj haseł w plaintext.
- **Nie pokazuj zakładki SFTP** ani żadnych opcji transferu plików.

### Karta terminala

- Aktywna karta ma nazwę hosta i stan połączenia (łączę / połączono / błąd / rozłączono). Inne karty pozostają dostępne.
- Terminal zajmuje całą przestrzeń treści karty; nie dodawaj panelu bocznego ani ozdobnego dashboardu wokół terminala.
- Obsłuż interaktywny PTY, wejście i wyjście, ANSI/VT, kolory, Unicode, kopiuj/wklej, przewijanie, zmianę rozmiaru terminala, wysyłanie Ctrl+C, klawisze specjalne, poprawne rozłączenie i ponowne połączenie.
- Preferuj sprawdzony komponent terminala lub kompatybilną implementację emulatora VT. **Nie symuluj terminala zwykłym TextBoxem** i nie traktuj strumienia SSH jako prostego tekstu bez sekwencji sterujących.
- Zamknięcie aktywnej karty bezpiecznie zamyka sesję; pozostałe karty działają nadal. Jeśli zamknięto ostatnią kartę, otwórz nową kartę Start.

### Ustawienia

- Dostępne pod zębatką w prawej części belki, obok przycisków okna.
- Motyw: jasny / ciemny / systemowy.
- Język: polski / angielski.
- Terminal: czcionka monospace, rozmiar, kolorystyka terminala, opcjonalnie liczba linii historii i zachowanie kopiowania.
- Sekcja `O aplikacji`: nazwa, wersja, numer builda, commit Git, platforma, .NET, link do repozytorium.
- Ustawienia zachowują się po ponownym uruchomieniu.

## 3. Architektura

Zaproponuj prostą strukturę solution, np.:

- `src/Termsy.Desktop` — aplikacja Avalonia, widoki, style, zasoby lokalizacyjne.
- `src/Termsy.Core` — modele, kontrakty usług, logika kart, hostów i ustawień.
- `src/Termsy.Infrastructure` — trwałe przechowywanie danych, implementacja SSH, bezpieczne przechowywanie sekretów.
- `tests/Termsy.Tests` — testy jednostkowe i integracyjne.

Możesz zmodyfikować podział, jeśli jest to uzasadnione. Stosuj DI i MVVM, bez nadmiernego rozdrabniania klas. Hosty i preferencje zapisuj lokalnie w katalogach zgodnych z konwencjami systemu (Windows AppData; Linux XDG). Zastosuj bezpieczny zapis atomowy i migrację schematu danych. Hasła i passphrase przechowuj w odpowiednim systemowym magazynie sekretów, np. Windows Credential Manager/DPAPI oraz Linux Secret Service/libsecret, z jawną obsługą sytuacji, gdy bezpieczny magazyn nie jest dostępny. Nie wprowadzaj automatycznego fallbacku do jawnego tekstu. Nigdy nie zapisuj sekretów do logów, plików konfiguracyjnych ani repozytorium.

## 4. Silnik SSH i bezpieczeństwo

- Zbadaj aktualną, stabilną bibliotekę SSH kompatybilną z .NET 10 i Linux/Windows (np. SSH.NET), sprawdź wsparcie dla interaktywnych sesji shell/PTY, kluczy i algorytmów. Zapisz decyzję techniczną w dokumentacji.
- Obsłuż hasło i klucze prywatne; agent SSH tylko jeśli faktycznie jest wspierany i przetestowany na docelowej platformie. Funkcje niedostępne oznacz uczciwie, bez atrap.
- Implementuj weryfikację klucza hosta (known_hosts lub równoważny model TOFU), widoczny fingerprint i ostrzeżenie przy zmianie klucza. **Nigdy nie akceptuj automatycznie nieznanego lub zmienionego klucza bez decyzji użytkownika.**
- Timeout, anulowanie połączenia, obsługa błędów DNS, uwierzytelniania i zerwania sieci, bez zawieszania UI.
- Sesje izolowane per karta. Zadbaj o cleanup, disposal, brak wycieków pamięci i prawidłową aktualizację UI z wątków roboczych.
- Nie wykonuj automatycznie komend na serwerach poza kontrolowanymi testami z wyraźnie skonfigurowanym hostem testowym.

## 5. Etapy wykonania — obowiązkowa kolejność

### ETAP 0 — audyt środowiska i repozytorium

1. Sprawdź istniejący katalog projektu, SDK .NET, narzędzia Git, GitHub CLI i dostęp do repozytorium.
2. Poszukaj istniejącego repo `Termsy` w autoryzowanym koncie GitHub; jeśli istnieje, zweryfikuj jego zawartość i branch. Jeśli nie istnieje, zaproponuj utworzenie nowego repo i uzyskaj zgodę przed publikacją, jeśli nie jest ona już wyraźnie udzielona.
3. Nie nadpisuj cudzych zmian i nie rób force push. Przygotuj solution, README, `.gitignore`, plan etapów i dokument `docs/PROGRESS.md`.
4. Zdefiniuj schemat wersjonowania `0.1.0-preview.N` → `0.x` → `1.0.0-rc.N` → `1.0.0`.

### ETAP 1 — WYŁĄCZNIE SZABLON WIZUALNY (najważniejszy)

1. Utwórz uruchamialną aplikację Avalonia .NET 10 z własną belką i kartami na górze.
2. Odtwórz makiety: ciemny dashboard, jasny terminal Debian, formularz hosta, pełną listę, ustawienia.
3. Stwórz działające przełączanie kart, dodawanie i zamykanie kart, przejścia między widokami, zmianę motywu i języka.
4. Wykorzystaj **wyłącznie dane demonstracyjne i mock terminala**, wyraźnie oznaczone jako demo. Bez realnych połączeń SSH w tym etapie.
5. Sprawdź layout na różnych rozdzielczościach, DPI 100–200%, mniejszych ekranach i obsłudze dotykiem; okna muszą być możliwe do przesuwania i zmiany rozmiaru także na urządzeniach dotykowych, z poprawnym fallbackiem dla platformy.
6. Uruchom aplikację, jeśli środowisko pozwala, i sprawdź wygląd względem makiet. Jeśli dostępne są narzędzia zrzutów ekranu, wykonaj zrzuty; nie deklaruj wizualnego testu bez jego przeprowadzenia.
7. Zbuduj testowy **Windows 11 framework-dependent** `win-x64` w Debug/Release i przygotuj folder do uruchomienia.
8. Wykonaj commit/push, podaj wersję, SHA, ścieżkę do builda, testy i listę różnic względem makiet.
9. **ZATRZYMAJ SIĘ I POPROŚ O AKCEPTACJĘ WYGLĄDU** przed implementacją SSH.

### ETAP 2 — hosty i trwałość danych

Zastąp dane demo rzeczywistym magazynem hostów, CRUD, ulubionymi, historią, wyszukiwaniem, ustawieniami, walidacją i bezpiecznym zarządzaniem sekretami. Dodaj testy migracji danych i trwałości ustawień. Build Windows, commit/push, raport. Zaczekaj na akceptację przed kolejnym głównym etapem.

### ETAP 3 — rzeczywiste połączenia SSH

Zaimplementuj transport SSH, logowanie, PTY, interaktywny terminal z emulacją ANSI/VT, równoległe karty, rozłączanie, reconnect, błędy i weryfikację fingerprintów. Testy integracyjne prowadź na izolowanym, jawnie wskazanym serwerze testowym lub lokalnym kontenerze SSH, nigdy przypadkowo na produkcji. Build Windows, commit/push, raport. Zaczekaj na akceptację.

### ETAP 4 — dopracowanie produktu

Skróty klawiszowe (np. Ctrl+T nowa karta, Ctrl+W zamknij, Ctrl+Tab przełącz), kopiowanie/wklejanie, czcionki, kolory, dostępność, obsługa DPI i dotyku, lokalizacja, diagnostyka bez sekretów, stabilność i testy regresji. Sprawdź działanie na Windows 11 oraz Linux. Build Windows, commit/push, raport.

### ETAP 5 — Release Candidate i RTM

1. Uporządkuj błędy, dokumentację, licencje zależności i bezpieczeństwo.
2. Przeprowadź testy jednostkowe, integracyjne i smoke testy na obu systemach; oznacz brakujące testy, nie deklaruj nieprzeprowadzonych jako zaliczonych.
3. Zbuduj macierz wydań **Windows x64 i Linux x64** × **framework-dependent i self-contained** (4 warianty). Opcjonalnie później ARM64.
4. Framework-dependent: wymaga zgodnego środowiska .NET Runtime i odpowiednich zależności desktopowych; self-contained: zawiera .NET Runtime, ale może wymagać bibliotek systemowych, np. na Linux.
5. Użyj jawnych parametrów `--runtime win-x64/linux-x64`, `--self-contained true/false`, Release, osobnych katalogów publikacji. Nie używaj `PublishSingleFile` ani trimowania domyślnie bez potwierdzonej zgodności z Avalonia i zależnościami. Self-contained nie jest równoznaczne z jednym plikiem.
6. Dla Windows przygotuj folder ZIP gotowy do uruchomienia, a jeśli środowisko umożliwia, także opcjonalny instalator. Dla Linux archiwum tar.gz z plikiem wykonywalnym i instrukcją instalacji wymaganych bibliotek. Paczki instalacyjne typu MSI/MSIX/deb/AppImage traktuj jako osobny, uzgodniony zakres.
7. Nadaj wersję `1.0.0`, przygotuj `CHANGELOG.md`, sumy SHA-256, informacje o wymaganiach systemowych i instrukcje uruchomienia.
8. Opublikuj release na GitHub wraz z czterema paczkami tylko po zatwierdzeniu RTM i po upewnieniu się, że repozytorium oraz uprawnienia są właściwe.

## 6. CI, buildy testowe i GitHub

- Przy każdym zakończonym, kompilowalnym kroku roboczym uruchom przynajmniej `dotnet restore`, `dotnet build` i odpowiednie `dotnet test`.
- Po **każdym udanym buildzie przeznaczonym do udostępnienia/testów** aktualizuj repo GitHub: commit opisujący zmiany i push do właściwego brancha. Nie wykonuj pustych commitów ani nie commituj wygenerowanych `bin/`, `obj/`, sekretów i lokalnych ustawień.
- Wczesne buildy: przede wszystkim Windows 11 `win-x64` **framework-dependent**. Testuj rzeczywisty start na Windows 11 z odpowiednim .NET Runtime; nie zakładaj, że sam zainstalowany SDK lub .NET Framework 4.x oznacza zgodność z aplikacją .NET 10.
- Rozdziel build developerski od paczki testowej. Wypuszczaj numerowane archiwa testowe, np. `Termsy-0.1.0-preview.1-win-x64-fd.zip`, jako artefakty CI lub prerelease GitHub; nie zaśmiecaj repo binariami.
- Zbuduj GitHub Actions z macierzą Windows/Linux, restore/build/test i kontrolowanym publish. Nie polegaj na cross-compilation do oceny działania Linux: wykonuj testy na runnerze Linux.
- W repo trzymaj `README.md`, `docs/ARCHITECTURE.md`, `docs/PROGRESS.md`, `CHANGELOG.md`, `docs/RELEASE.md` oraz instrukcje uruchomienia i testowania.
- Każdy build ma mieć jednoznaczną wersję, widoczną w `O aplikacji`; wersja aplikacji i artefaktu musi być spójna.
- W przypadku błędu builda lub testów: popraw przyczynę i ponów testy. Nie publikuj jako poprawnego wydania paczki, która nie przeszła wymaganych testów.
- Nigdy nie wypychaj zmian do obcego repo lub niezidentyfikowanego remote. Jeśli GitHub jest niedostępny, pracuj lokalnie, zachowaj commity i zgłoś blokadę.

## 7. Wymagania jakościowe

- Brak błędów kompilacji, brak atrap udających działające funkcje poza jasno oznaczonym etapem mock UI.
- UI responsywne, bez blokowania głównego wątku przez sieć i I/O.
- Dostępność: kontrast, fokus klawiatury, tooltips, skalowanie, czytelne błędy.
- Testy obejmują zarządzanie kartami, wyszukiwanie hostów, CRUD, lokalizację, motywy, migracje danych, bezpieczeństwo kluczy hostów, zerwanie połączenia i wielosesyjność.
- Utrzymuj projekt prosty: bez telemetrii, reklam, kont online, synchronizacji w chmurze ani zbędnych funkcji.
- Zapisz w README licencje i wymagania wszystkich bibliotek.

## 8. Sposób raportowania po każdym etapie

Podaj: ukończone funkcje, zmienione pliki/moduły, numer wersji, wynik buildów i testów, systemy faktycznie przetestowane, GitHub repo/branch/commit, lokalizację paczki testowej, znane ograniczenia i proponowany następny krok. Wyraźnie oddziel „zbudowano” od „uruchomiono i przetestowano”.

## 9. Pierwsze zadanie — rozpocznij teraz

Rozpocznij od ETAPU 0 i ETAPU 1. Najpierw sprawdź środowisko i repozytorium, następnie zbuduj **wizualnie dopracowany, uruchamialny prototyp** z górnymi kartami, dashboardem, formularzem hosta, ustawieniami i jasnym widokiem terminala demonstracyjnego. Przygotuj pierwszy framework-dependent build Windows 11, testy, commit/push na autoryzowany GitHub i raport. **Nie implementuj jeszcze SSH. Po etapie 1 poczekaj na ocenę wyglądu.**
