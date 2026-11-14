# Etap 3A · transport SSH, bez integracji terminala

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
