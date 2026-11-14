# Etap 3A · transport SSH, bez integracji terminala

**Aktualizacja 3B (0.3.0-preview.2):** terminal i dialogi są już podłączone do interfejsu. Opis „Następny krok — 3B” na końcu dokumentu jest zapisem planu z poprzedniego podetapu. Aktualny wynik i ograniczenia opisuje PROGRESS.md.

Wybrano XTerm.NET 1.0.12 jako stabilny, niezależny od wersji Avalonia silnik VT ([źródło](https://github.com/tomlm/XTerm.NET)). Gotowy TerminalControl Iciclecreek w zgodnej linii był nastawiony na lokalny PTY i uruchamianie procesów, więc używamy bezpośrednio silnika z własnym adapterem renderowania/wejścia; nie uruchamiamy lokalnej powłoki. Wszystkie modyfikacje bufora i renderowanie odbywają się na wątku UI, a odbiór SSH czeka na ich przetworzenie. Silnik generuje sekwencje klawiszy i odpowiedzi VT, adapter nie sprowadza strumienia SSH do zwykłych linii tekstu.

Pełny test okna SSH wymaga ustawienia TERMSY_TEST_NODE **przed kompilacją** (także przy dotnet test). Włącza to symbol SSH_UI_TESTS; bez niego test jest oznaczony jako pominięty, a nie zaliczany bez wykonania. Trzy testy samego transportu zachowują runtime opt-in z poprzedniej wersji. Przykład: `$env:TERMSY_TEST_NODE=(Get-Command node).Source; dotnet test -c Release`.

Klawiatura: Ctrl+T/W/Tab to skróty aplikacji. Ctrl+C kopiuje aktywne zaznaczenie, w pozostałych przypadkach wysyła ETX do sesji. Ctrl+Shift+C kopiuje; Ctrl+V, Ctrl+Shift+V i Shift+Insert wklejają. Przy włączonym raportowaniu myszy Shift pozwala wybrać tekst lokalnie. Nie obsługujemy automatycznych żądań serwera odczytujących schowek ani manipulujących lokalnym oknem. Tytuł karty pochodzi z konfiguracji hosta, nie z niezweryfikowanego zdalnego OSC.

SSH.NET 2026.0.0 (MIT), stabilna wersja już dostępna w środowisku, wybrana po sprawdzeniu [NuGet](https://www.nuget.org/packages/SSH.NET/2026.0.0). Korzystamy z ConnectAsync, HostKeyReceived, CreateShellStream i ChangeWindowSize; [kod biblioteki](https://github.com/sshnet/SSH.NET) potwierdza żądania PTY/shell i obsługę window-change. Bez własnej implementacji kryptografii. Nie dodajemy SFTP, agentów SSH ani wykonywania komend exec.

## Bezpieczeństwo i transport

- Hasło lub klucz prywatny (również zaszyfrowany), sekret przekazywany wyłącznie w pamięci. Połączenia nie odczytują samoczynnie magazynu sekretów: wybór/pytanie użytkownika zostanie podłączone w 3B.
- known-hosts.json w katalogu danych aplikacji, schemat 1, adres + port, algorytm i pełny publiczny klucz. Normalizacja nazw DNS/IDN/IP; SHA256 fingerprint zgodny z formatem OpenSSH. To własny model TOFU, nie parser formatu OpenSSH known_hosts.
- HostKeyReceived domyślnie odmawia zaufania. Nieznany klucz wymaga asynchronicznej decyzji callbacka; odrzucenie/anulowanie nie zapisuje zaufania. Zmieniony klucz powoduje osobny błąd zawierający stary i nowy fingerprint; brak automatycznego zastępowania. Po zatwierdzeniu ponowny odczyt pod blokadą chroni przed podmianą w drugim procesie.
- Rekey akceptuje wyłącznie identyczny klucz i algorytm zaakceptowany przy rozpoczęciu sesji. Dla innego klucza połączenie jest odrzucane; nie wyświetlamy nowego pytania w środku sesji.
- Timeout obejmuje połączenie i callback akceptacji; anulowanie zamyka klienta. Typowane, oczyszczone błędy transportu/uwierzytelniania/klucza. Brak logowania sekretów i treści terminala.
- PTY xterm-256color, surowe bajty wejścia/wyjścia (ANSI i UTF-8 nie są usuwane), resize. Kolejka wyjścia ograniczona do ok. 1 MiB; przepełnienie kończy sesję zamiast bezgłośnie gubić bajty. Wpisy i resize są serializowane per sesja.
- Disposal i błąd sieci odblokowują odczyt ShellStream. Sprzątanie na wątku roboczym, niezależność obiektów sesji, możliwość ponownego połączenia przez nowy obiekt. Transport nie tworzy wpisów historii; zrobi to kontroler kart po skutecznym otwarciu terminala w 3B.

## Testy lokalne

Jednostkowe: zgoda, odmowa, anulowanie zgody, zmiana klucza, rozróżnienie portów i błędny plik TOFU; timeout/anulowanie wobec własnego niemego TcpListener na loopback.

Integracyjne: tests/ssh-server.cjs, tylko 127.0.0.1 i losowy port. SSH2 1.17.0 (MIT) jest zależnością wyłącznie testową w ignorowanym .local/ssh-tests. Klucze są generowane na nowo, hasło losowe, konfiguracja przekazywana stdin. Serwer nie uruchamia powłoki systemowej i nie ma handlera exec; terminal tylko odsyła bajty oraz raportuje resize. Żadne komendy nie trafiają do rzeczywistych serwerów.

Instalacja fixture w standardowym środowisku Node/npm: `npm install --prefix .local/ssh-tests --no-audit --no-fund ssh2@1.17.0`. Następnie PowerShell: `$env:TERMSY_TEST_NODE=(Get-Command node).Source; dotnet test`. Zmienna stanowi jawne włączenie testu loopback; bez niej trzy testy integracyjne są oznaczone jako pominięte. Bieżący komputer nie miał npm: przypięte zależności testowe pobrano bezpośrednio z npm registry, sprawdzając sumy z metadanych, bez skryptów instalacyjnych. Nie są dołączane do aplikacji.

Sprawdzone na Windows: hasło, zaszyfrowany PKCS8 RSA, PTY, ANSI/Unicode, Ctrl+C, resize, odmowa i zmiana klucza, błędne hasło, niezależność dwóch sesji, reconnect i zamknięcie serwera. Nie testowano jeszcze prawdziwego OpenSSH/Linux ani innych formatów kluczy.

## Następny krok — 3B

Wybór emulatora VT zgodnego z Avalonia 11, trwały widok per karta, pobranie sekretu/pytanie o hasło, okno zgody z fingerprintem, stany połączenia, reconnect/disconnect i historia udanych połączeń. Interfejs nadal nie pozwala łączyć się z zapisanymi hostami. Nie zastępujemy emulatora VT TextBoxem ani zwykłym tekstem. Kandydat Iciclecreek.Avalonia.Terminal wymaga dobrania zgodnej wersji — najnowsza główna linia wymaga Avalonia 12, więc nie dodano jej pochopnie do projektu.
