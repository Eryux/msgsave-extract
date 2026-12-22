using System.CommandLine;

namespace gpsave.Command
{
    public class ExportAllCommand : System.CommandLine.Command
    {
        public ExportAllCommand()
            : base("export-all", "Copy all saves from a game or application.")
        {
            SetAction(Handle);
        }


        private void Handle(ParseResult parseResult)
        {
            Db db = new Db();

            string appName = parseResult.GetValue<string>("--app");
            if (appName == null || appName.Length == 0)
            {
                ConsoleUI.Text("Option --app or -a is required.");
                return;
            }

            string outputDir = parseResult.GetValue<string>("--output-dir");
            if (outputDir == null || outputDir.Length == 0)
            {
                ConsoleUI.Text("Option --output-dir or -o is required.");
                return;
            }

            // Retrieve all installed packages
            // -------------------------------
            ConsoleUI.Text($"Search package: #secondary#\"{appName}\"... ", "");
            string[] installedPackages = GamePass_SaveReader.ListAppFolder();

            // Search for package == appName
            // -----------------------------
            string packageName = installedPackages.Select(
                x => Path.GetFileName(x)
            ).Where(
                x => x == appName
            ).FirstOrDefault();

            if (packageName == null)
            {
                try
                {
                    CatalogItem package = Catalog.Search(db, appName).FirstOrDefault();

                    if (package != null)
                    {
                        packageName = package.PackageName;
                    }
                }
                catch (Exception) { }
            }

            if (packageName == null)
            {
                ConsoleUI.Text("#muted#not found");
                ConsoleUI.Error($"No installed game or application match: #secondary#{appName}.");
                return;
            }

            ConsoleUI.Text($"#muted#{packageName}");
            ConsoleUI.Text("Retrieving saves... ", "");

            // Read package indexes
            // --------------------
            GamePass_SaveIndex index = null;
            GamePass_SaveReader reader = new GamePass_SaveReader(packageName);

            try
            {
                index = reader.ReadIndex();
            }
            catch (Exception ex)
            {
                ConsoleUI.Error("failed#muted#");
                Console.Error.WriteLine(ex.Message);
                ConsoleUI.Error($"{packageName} does not have save folder or it is not supported.");
                return;
            }

            ConsoleUI.Text($"#success#done #muted#{index.Containers.Length} found(s)");

            // Copying saves
            // -------------
            if (index != null)
            {
                ConsoleUI.Text($"Copying saves to #secondary#{outputDir}#text#...", "");

                try
                {
                    int fileSaved = reader.ExportSaveAll(index, outputDir);
                    ConsoleUI.Text($"#success# done #muted#{fileSaved} copied");
                }
                catch (IOException ex)
                {
                    ConsoleUI.Error("failed");
                    ConsoleUI.Text($"#secondary#{ex.Message}");
                    ConsoleUI.Error("Unable to copy save files, verify your output folder and permissions.");
                }
                catch (Exception ex)
                {
                    ConsoleUI.Error("failed");
                    ConsoleUI.Text($"#secondary#{ex.Message}");
                    ConsoleUI.Error("Unable to copy save files, check the game or application.");
                }
            }
        }
    }
}
