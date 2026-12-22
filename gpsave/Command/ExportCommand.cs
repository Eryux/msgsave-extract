using System.CommandLine;

namespace gpsave.Command
{
    public class ExportCommand : System.CommandLine.Command
    {
        private readonly Option<string> _saveNameOption;

        public ExportCommand()
            : base("export", "Copy save from a game or application.")
        {
            _saveNameOption = new Option<string>("--save", "-s")
            {
                Description = "Folder of the save to copy, use find-saves to list saves and folders.",
                Required = true
            };
            Options.Add(_saveNameOption);

            SetAction(Handle);
        }


        private void Handle(ParseResult parseResult)
        {
            Db db = new Db();

            string appName = parseResult.GetValue<string>("--app");
            if (appName == null || appName.Length == 0) {
                ConsoleUI.Text("Option --app or -a is required.");
                return;
            }

            string saveName = parseResult.GetValue(_saveNameOption);

            string outputDir = parseResult.GetValue<string>("--output-dir");
            if (outputDir == null || outputDir.Length == 0) {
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
            }

            ConsoleUI.Text($"#success#done #muted#{index.Containers.Length} found(s)");

            // Copying save
            // ------------
            if (index != null)
            {
                GamePass_SaveContainer container = null;
                for (int i = 0; i < index.Containers.Length; ++i)
                {
                    if (index.Containers[i].FileName == saveName)
                    {
                        container = index.Containers[i];
                        break;
                    }
                }

                if (container != null)
                {
                    ConsoleUI.Text($"Copying #highlight#{saveName}#text# to #secondary#{outputDir}#text#...", "");

                    try
                    {
                        int fileSaved = reader.ExportSave(container, outputDir);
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
                else
                {
                    ConsoleUI.Error($"Save #secondary#{saveName}#danger# not found for #secondary#{appName}");
                }
            }
        }
    }
}
