# MS Game - Save Explorer

**MS Game Save Explorer** (`gpsave`) is a console app to **find**, **list**, and **copy** the saves of your Microsoft Store or Game Pass games. The app is distributed as a single executable and should work on any version of **Windows 10** and **Windows 11** with **.NET Runtime 10** installed.

**This app alone does not allow you to transfer a game save from the Microsoft platform to another platform like Steam or Epic. For more information about this topic, read the answer in the [FAQs: Is it possible to import a save into another platform like Steam or Epic?](#is-it-possible-to-import-a-save-into-another-platform-like-steam-or-epic).**

- **To download and use the app, read the [Usage](#usage) section.**
- If you encounter **issues** while using the app, read the [FAQs](#faqs) first. If you can't find an answer, open an issue in the [issues](https://github.com/Eryux/gpsave/issues) section.
- Information needed **to build** the app is in the [Build and development](#build-and-development) section.
- For library usage, see the [Using the `gpsave-lib` library in your project](#using-the-gpsave-lib-library-in-your-project) section and the [library documentation](./docs/gpsave-lib.md).

The solution also includes a separate library project (`gpsave-lib`) containing useful classes, methods, and structs for reading game save indexes and container files if you want to write your own app.


## Usage

- Go to the [Releases section](https://github.com/Eryux/gpsave/releases) and download the latest release matching your OS architecture.
- Unzip the downloaded archive on your computer.
- Open a terminal in the folder where `gpsave.exe` is located (`Shift + right click > Open PowerShell window here`).
- Run `gpsave.exe` directly to start **interactive mode**, or run `gpsave.exe [command] [options]` with one of the commands below.

*If the app doesn't start, make sure you have **.NET Runtime 10** installed on your system. Otherwise, you can [download the runtime](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) and install it.*


### Interactive mode

If you run `gpsave.exe` without any subcommand (or with only `--nocolor`), the app starts in interactive mode:

```text
.\gpsave.exe
```

```text
gpsave> list-app --offline
gpsave> find-saves -a "TUNIC"
gpsave> help
gpsave> quit
```

- Enter any command and its options normally, then press **Enter**.
- Wrap arguments containing spaces (such as game names or folder paths) in double quotes (`"..."`) or single quotes (`'...'`).
- Type `help` or `?` to display the list of available commands and options.
- Type `quit` or `exit`, or press `Ctrl+C`, to close the program.


### Commands

Available commands:

#### `list-app`: List installed games and applications on your system

```text
.\gpsave.exe list-app [options]
```

```text
.\gpsave.exe list-app

[Stardew Valley] ConcernedApe.StardewValleyPC_0c8vynj4cqe4e
[TUNIC] Finji.TUNIC_tys0ffscxatjj
[Age of Empires Definitive Edition] Microsoft.Darwin_8wekyb3d8bbwe
```

| Option | Description |
| --- | --- |
| `--all` | List all applications, not only games. |
| `--offline` | Offline mode. Does not make requests to retrieve game information. |
| `--no-index` | Do not store or use data from `indexes.db`. |

The value in `[]` is the product name on the Microsoft Store, followed by the package name. For unknown apps, `*` is displayed instead of the product name.


#### `find-saves`: List saves from a game or application

```text
.\gpsave.exe find-saves [options]
```

```text
.\gpsave.exe find-saves -a "TUNIC"

Search package: "TUNIC"... Finji.TUNIC_tys0ffscxatjj
Retrieving saves... 1 found(s)

Save: TunicSaves
Date: 09/12/2023 16:35:03.0
Folder: D2A4F50FD3FF46709C9BB77A039D1192
```

| Option | Description |
| --- | --- |
| `-a, --app <app-name or package-name>` | Game or application name. |


#### `export`: Copy a save from a game or application to a folder

```text
.\gpsave.exe export [options]
```

```text
.\gpsave.exe export -a "TUNIC" -s D2A4F50FD3FF46709C9BB77A039D1192 -o .

2 file(s) copied.
```

| Option | Description |
| --- | --- |
| `-a, --app <app-name or package-name>` | Game or application name. |
| `-s, --save <save>` | Folder name of the save to copy. Use `find-saves` to list saves and folders. |
| `-o, --output-dir <path>` | Directory where saves will be copied. |


#### `export-all`: Copy all saves from a game or application to a folder

```text
.\gpsave.exe export-all [options]
```

```text
.\gpsave.exe export-all -a "Stardew Valley" -o .

4 file(s) copied.
```

| Option | Description |
| --- | --- |
| `-a, --app <app-name or package-name>` | Game or application name. |
| `-o, --output-dir <path>` | Directory where saves will be copied. |


#### `help`: Show help and usage information

```text
.\gpsave.exe -h
.\gpsave.exe [command] -h
```

```text
Description:
  Browse & export your game saves installed from Xbox or Microsoft Store.

Usage:
  gpsave [command] [options]

Options:
  --nocolor       Disable colored console output.
  -?, -h, --help  Show help and usage information
  --version       Show version information

Commands:
  list-app    List installed games/applications on the system.
  find-saves  List saves from a game or application.
  export      Copy save from a game or application.
  export-all  Copy all saves from a game or application.
```


### Global options

Global options can be used with all commands (and in interactive mode).

| Option | Description |
| --- | --- |
| `--nocolor` | Disable colored console output. |
| `-?, -h, --help` | Show help and usage information. |
| `--version` | Show version information. |

---

## FAQs

### Will it work if my game appears as unknown in the app?

It might—give it a try. Product metadata is fetched online and cached locally in `indexes.db` when running `list-app`. If a game is not found online (or if you run with `--offline`), it will appear as unknown in the list, though it may still be compatible.


### A game is listed, but it is not supported by the app. Why?

Not every installed game uses the same save format. In general, games featuring **Xbox cloud saves** should be compatible, while others may use their own custom save methods.


### Is it possible to import a save into another platform like Steam or Epic?

It really depends on the game. Sometimes you only need to rename the exported save files with the right name and extension and copy them into the game's save folder on the other platform. For other games, extra steps or rewriting the save file may be required. If you want to import your save on another platform, check how saves work for your specific game and give it a try. Whether it works or not, we'd be happy to hear about it ;)


### Can I (re-)import a save into a game on the Microsoft platform?

You can re-import an exported save back into your game by overwriting an existing one. To do this, follow these steps:
- Use [`list-app`](#commands) to get the package name of your game, then open your file explorer.
- Go to `%LOCALAPPDATA%\Packages\<package_name>\SystemAppData\wgs` and locate the folder containing a file named `containers.index`.
- Use the [`find-saves`](#commands) command to list save folders and their names, then open a folder of the same type as the save you want to import.
- Rename your exported save files to match the names of the save files in that folder (you can compare file sizes or inspect the `container.x` file with a hex editor).

Importing a brand-new save into a game is technically possible, but it requires editing `containers.index` and creating a new `container.x` entry. Since save files are game-dependent, there is no generic way to automate this process.

---

## Build and development

The project targets **.NET 10**. To build your own version of the app, install the **.NET 10 SDK** (and optionally Visual Studio).

- Clone the repository to your computer and open the solution file (`.sln`) with Visual Studio, or use the `dotnet` CLI.

*In the solution, you will find two projects: `gpsave` and `gpsave-lib`. `gpsave` is the command-line tool and `gpsave-lib` is a set of classes and methods for reading save file indexes and containers. Building the command-line tool builds the library automatically.*

- Restore the NuGet packages and build the solution (`Build > Build Solution` in Visual Studio, or `dotnet build`).
- *(Optional)* To publish a single executable without separate `.dll` files, right-click the `gpsave` project and select **Publish**, choose your target runtime (e.g., `win-x64` or `win-x86`), and click **Publish**.

### Using the `gpsave-lib` library in your project

The solution includes a project named `gpsave-lib`. It is a .NET 10 library containing the core classes and methods used by the command-line tool to read indexes and save containers from Microsoft Store and Game Pass apps. This library can be built and used in other C# projects. For more information, check the [documentation](./docs/gpsave-lib.md).

### Dependencies

- .NET 10 - [dotnet.microsoft.com](https://dotnet.microsoft.com/en-us/download/dotnet/10.0)
- System.CommandLine - [github.com/dotnet/command-line-api](https://github.com/dotnet/command-line-api)
- Json.NET (`Newtonsoft.Json`) - [www.newtonsoft.com/json](https://www.newtonsoft.com/json)
- Microsoft.Data.Sqlite - [learn.microsoft.com/dotnet/standard/data/sqlite](https://learn.microsoft.com/dotnet/standard/data/sqlite)


## Contributing

Contributions are always welcome!
If you want to help with development, report bugs, flag mistakes, or share feedback, please use the [issues section](https://github.com/Eryux/gpsave/issues).


## See also

- Great post and reverse-engineering work on Game Pass saves by [@snoozbuster](https://github.com/snoozbuster): https://github.com/goatfungus/NMSSaveEditor/issues/306
- A Python tool with a similar purpose, focused more on exporting saves from Game Pass to other platforms like Steam or Epic: [XGP-save-extractor](https://github.com/Z1ni/XGP-save-extractor)


## License

This project is distributed under the **MIT License**. See the [LICENSE](LICENSE) file for more information.
