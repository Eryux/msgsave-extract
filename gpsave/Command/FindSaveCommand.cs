using System.CommandLine;

namespace gpsave.Command
{
    public class FindSaveCommand : System.CommandLine.Command
    {
        public FindSaveCommand()
            : base("find-saves", "List saves from a game or application.") 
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

            try
            {
                GamePass_SaveReader reader = new GamePass_SaveReader(packageName);
                index = reader.ReadIndex();
            }
            catch (Exception ex)
            {
                ConsoleUI.Error("failed#muted#");
                Console.Error.WriteLine(ex.Message);
                ConsoleUI.Error($"{packageName} does not have save folder or it is not supported.");
            }

            // Display saves
            // -------------
            if (index != null)
            {
                ConsoleUI.Text($"#muted#{index.Containers.Length} found(s)");
                Console.Write("\n");

                for (int i = 0; i < index.Containers.Length; ++i)
                {
                    ConsoleUI.Text($"Save: #highlight#{index.Containers[i].SaveName}");
                    ConsoleUI.Text($"Date: #secondary#{index.Containers[i].CreatedAt}.{index.Containers[i].CreatedAtPrecision}");
                    ConsoleUI.Text($"Folder: #secondary#{index.Containers[i].FileName}");
                    Console.Write("\n");
                }
            }
        }

    }
}
