# Changelog

All notable user-facing changes since the last committed version.

## [1.0.0]

### ⚠️ Breaking Changes
- **.NET 10 required**: The app now requires **.NET 10** instead of .NET 6. Make sure the .NET 10 runtime is installed if the app fails to start.
- **`knowngames.json` and `update-games` removed**: You no longer need to keep `knowngames.json` next to the executable or run `update-games`. Installed games and apps are now looked up and cached automatically in a local file (`indexes.db`) when running `list-app`.
- **Scoped `--app` and `--output-dir` options**: These options are no longer available globally on every command, only on the commands that actually use them (`find-saves`, `export`, and `export-all`).

### ✨ Added
- **Interactive mode**: Running the program without any command now opens an interactive prompt (`> `) so you can run multiple commands in a row without restarting the app.
  - Enter commands normally (for example, `list-app --offline` or `find-saves -a "TUNIC"`).
  - Game names and folder paths containing spaces are supported inside quotes (`"..."` or `'...'`).
  - Type `help` or `?` to display available commands and options.
  - Type `quit` or `exit`, or press `Ctrl+C`, to close the program.
- **New `list-app` options**:
  - `--offline`: Skips online lookups for game information (useful without an Internet connection or for faster results).
  - `--no-index`: Does not read or update the local catalog (`indexes.db`).

### 🎨 Improved
- **New startup banner**: Added a small ASCII floppy disk icon next to the app details (version, author, GitHub link, and license).
- **Color-free output (`--nocolor`)**: The `--nocolor` option keeps the terminal's default text colors, both in direct command-line usage and in interactive mode.
- **Clearer terminal output**: Improved formatting and colors for progress messages, results, and errors.
- **Automatic catalog cleanup**: Games and apps that are no longer installed are automatically removed from the local catalog when running `list-app`.
- **Updated documentation**: `README.md` has been updated to reflect the latest usage changes.
