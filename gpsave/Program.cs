using gpsave;
using gpsave.Command;
using System.CommandLine;
using System.Reflection;
using System.Text;

// ----------------------------------------------

Console.OutputEncoding = Encoding.UTF8;

// Get application version
string appVersion = Assembly.GetExecutingAssembly().GetName().Version.ToString();

// Credits
string credits = $"""
     _________    M$ Save File Explorer: v{appVersion}
    | |___| | \   ===============================
    |         |   @author : Nicolas C. [https://github.com/Eryux]
    |  _____  |   @github : https://github.com/Eryux/gpsave
    |_|_____|_|   @license: MIT license, this program is distributed free of charge

    """;

// ----------------------------------------------

Option<string> appNameOption = new Option<string>("--app", "-a") {
    Description = "Game or application name."
};

Option<string> outputDirOption = new Option<string>("--output-dir", "-o")
{
    Description = "Directory where saves will be copied."
};


Option<bool> noColorOption = new Option<bool>("--nocolor")
{
    Description = "Disable colored console output.",
    Recursive = true
};


RootCommand rootCmd = new RootCommand(
    "Browse & export your game saves installed from Xbox or Microsoft Store."
);
rootCmd.Options.Add(noColorOption);
rootCmd.SetAction(_ =>
{
    InteractiveShell.Run(rootCmd, noColorOption, ConsoleUI.DisableColor);
});


Command listAppCmd = new ListAppCommand();
rootCmd.Subcommands.Add(listAppCmd);

Command findSaveCmd = new FindSaveCommand()
{
    appNameOption
};
rootCmd.Subcommands.Add(findSaveCmd);

Command exportCmd = new ExportCommand()
{
    appNameOption,
    outputDirOption
};
rootCmd.Subcommands.Add(exportCmd);

Command exportAllCmd = new ExportAllCommand()
{
    appNameOption,
    outputDirOption
};
rootCmd.Subcommands.Add(exportAllCmd);

// ----------------------------------------------

ParseResult parser = rootCmd.Parse(args);

ConsoleUI.DisableColor = parser.GetValue(noColorOption);

Console.WriteLine(credits);

parser.Invoke();

// ----------------------------------------------

if (!ConsoleUI.DisableColor)
{
    Console.ResetColor();
}