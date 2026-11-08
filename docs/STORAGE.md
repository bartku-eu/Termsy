# Dane i sekrety · decyzja etapu 2

## Pliki lokalne

Windows: `%APPDATA%/Termsy`. Linux: absolutne `$XDG_CONFIG_HOME/Termsy`, w pozostałych przypadkach `~/.config/Termsy`. Testy przekazują własny katalog tymczasowy i nie korzystają z katalogu użytkownika.

`hosts.json`: schemat 2, lista Hosts oraz PendingSecretDeletes (identyfikatory sekretów oczekujących na usunięcie). Host zawiera Id, Name, Address, User, Port, Favorite, Auth (Password/Key), KeyPath, SecretId, LastConnectedAt. Nie zawiera hasła, klucza prywatnego ani passphrase. Ścieżka do pliku klucza jest metadanymi; sam klucz nie jest kopiowany ani analizowany w etapie 2.

`preferences.json`: schemat 1 z Value. Motyw, język, font, rozmiar i kolor podlegają walidacji. Nieznany format, błędny JSON lub nieprawidłowe wartości nie są zastępowane domyślnym plikiem.

Migracje: hosty 1 → 2 (nadanie brakujących Id, kolejka usuwania sekretów); preferencje 0 → 1. Kopia `.schemaN.bak` tworzona przed zamianą danych. Starszy etap UI nie tworzył pliku hostów, więc dane demo nie są migrowane. Nieznane właściwości modelu hosta (w tym hasło) odrzucane są przed migracją i utworzeniem kopii.

Każdy zapis: blokada przez plik .lock, porównanie SHA-256 poprzedniego stanu, zapis tymczasowy w tym samym katalogu, flush do dysku, zamiana pliku. Zmiana przez inne okno skutkuje konfliktem zamiast utraty danych. Linux: katalog 0700, pliki danych i kopie 0600. Nie ma synchronizacji sieciowej ani telemetrii.

## Magazyn sekretów

Windows: systemowy Credential Manager, typ Generic, zakres bieżącego użytkownika na tym komputerze (Persist LocalMachine, bez roamingu). Nazwa wpisu `Termsy/<losowe-GUID>`, etykieta użytkownika `Termsy`. CredWriteW, CredReadW, CredDeleteW. Bufor niezarządzany i pomocnicza tablica bajtów są zerowane; tekst w pamięci zarządzanej podlega GC, nie ma obietnicy jego natychmiastowego wymazania.

Linux: systemowe `/usr/bin/secret-tool` lub `/bin/secret-tool`, usługa Secret Service, argumenty opisują wyłącznie namespace i GUID. Sekret przekazywany jest przez stdin, nigdy jako argument polecenia. Brak powłoki; UTF-8; limit czasu 15 s. Wyjście lookup jest odczytywane wewnętrznie bez logowania i bez przycinania sekretu. Wymagana zainstalowana usługa i dostęp do magazynu. Backend jest zaimplementowany, ale nieprzetestowany na działającym Linux.

Źródła decyzji: [Microsoft: CREDENTIALW](https://learn.microsoft.com/en-us/windows/win32/api/wincred/ns-wincred-credentialw), [CredWriteW](https://learn.microsoft.com/en-us/windows/win32/api/wincred/nf-wincred-credwritew), [GNOME: implementacja secret-tool](https://github.com/GNOME/libsecret/blob/main/tool/secret-tool.c). Kod GNOME potwierdza przesyłanie pełnej zawartości stdin oraz brak dodatkowego znaku nowej linii w przekierowanym stdout. Brak wpisu przy lookup/clear jest traktowany idempotentnie; błąd usługi zgłasza niedostępność.

Zapamiętywanie jest dobrowolne. Bez niego zapisywane są tylko metadane hosta. Gdy magazyn odrzuci zapis, operacja jest przerywana i użytkownik może zapisać host bez sekretu. Nie ma automatycznego zapisu jawnego ani szyfrowania własnym kluczem obok danych.

## Zmiany i usuwanie

Sekret ma własne losowe Id, oddzielne od Id hosta. Nowa wartość zapisywana jest do nowego wpisu magazynu, a dopiero potem zatwierdzany jest JSON hostów. Przy błędzie zapisu JSON nowy wpis jest usuwany w ramach kompensacji. Jeżeli sam magazyn stanie się wtedy niedostępny albo proces nagle się zakończy, może pozostać osierocony wpis tylko w systemowym magazynie; nie powstaje jawny fallback. Nie istnieje transakcja obejmująca jednocześnie plik i magazyn OS.

Stare wpisy są dodawane do trwałej kolejki PendingSecretDeletes w tej samej transakcji plikowej co zmiana/usunięcie hosta. Usuwanie jest ponawiane przy odświeżeniu/ponownym uruchomieniu, a UI informuje o oczekiwaniu. Id wskazywane przez aktywny host nie może być w kolejce. Duplikowanie nie kopiuje SecretId ani historii.

Przy edycji pozostawienie pustego pola zachowuje dotychczasowy sekret tylko przy tej samej tożsamości hosta (adres, port, użytkownik, metoda, klucz). Zmiana tożsamości wymaga ponownego podania sekretu lub wyłączenia zapamiętywania. Odznaczenie zapamiętywania usuwa przypisanie i kolejkuje usunięcie starego wpisu.

## Granica etapu

Brak połączeń SSH, sprawdzania kluczy serwera, wykonywania poleceń i udawanej historii. Historia otrzyma wpisy dopiero po rzeczywistych udanych połączeniach w etapie 3. Sekrety przechowywane przez inne aplikacje nie są wyszukiwane ani modyfikowane. Test systemowego magazynu używa wyłącznie losowego wpisu w namespace Termsy i usuwa go w finally.
