# Termsy — start dla nowego agenta

Czytaj kolejno: `01_APP_OVERVIEW.md`, `02_ARCHITECTURE.md`, `03_AGENT_WORKFLOW.md`, `04_USER_FEEDBACK_LOG.md`, `05_ROADMAP_AND_NEXT_STEPS.md`, potem `README.md`, `docs/PROGRESS.md`, `docs/SSH.md` i `docs/STORAGE.md`.

Na starcie sprawdź `git status`, `git log --oneline -8`, `dotnet --info`, `Directory.Build.props` i remote `https://github.com/bartku-eu/Termsy.git`. `Releases/` jest lokalną paczką ignorowaną przez Git.

Pierwszy krok: ustaw `TERMSY_TEST_NODE` na ścieżkę do Node i uruchom `dotnet test -c Release`. Jeśli testy przejdą, wybierz jeden mały problem z roadmapy. Nie łącz się z hostami użytkownika, nie wysyłaj komend SSH i nie ujawniaj sekretów. Po zmianie raportuj testy i zapytaj, czy zaktualizować GitHub.
