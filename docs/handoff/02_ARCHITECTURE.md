# Termsy — architektura i decyzje

Desktop tworzy `Workspace`, repozytorium hostów, preferencje i usługi infrastruktury. `MainWindow` obserwuje workspace, renderuje belkę/karty i widok aktywnej karty. `MainWindow.Ssh` tworzy `TerminalPane` dla `Tab`; pane ma własny `SshTerminalView`, kanał wejścia, sesję i cleanup.

Transport zwraca surowe bajty i stan. Pane przekazuje bajty do XTerm.NET; wejście idzie ograniczoną kolejką, resize timerem jako `window-change`. Workspace zarządza hostami/kartami, ale nie sesjami. MainWindow posiada pane i przy zamykaniu anuluje oraz oczekuje na sesje.

Hosty są atomowym JSON-em, sekrety są tylko w Credential Manager/Secret Service, a known-hosts używa TOFU. Nie zastępować VT TextBoxem, nie dodawać plaintext fallbacku i nie używać testów poza loopbackiem. `ThemePalette` jest źródłem prawdy dla tła; `Preferences.Color` to kolor kursora. Render nie może resetować terminala. Style pól są lokalne. `TabSurface` musi obsługiwać puste hit area, a `TabClose` musi być wyłączony z reorder.

Technical debt: brak pełnej walidacji Linux/DPI/dotyku/OpenSSH, SSH agent i obrazów terminala. Nie rozszerzać zakresu o SFTP bez decyzji produktowej.
