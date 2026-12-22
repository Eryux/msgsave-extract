using System.CommandLine;

namespace gpsave.Command
{
    public class ListAppCommand : System.CommandLine.Command
    {
        private readonly Option<bool> _allOption;

        private readonly Option<bool> _offlineOption;

        private readonly Option<bool> _noindexOption;

        public ListAppCommand() 
            : base("list-app", "List installed games/applications on the system.")
        {
            _allOption = new Option<bool>("--all")
            {
                Description = "List all applications, not games only."
            };
            Options.Add(_allOption);

            _offlineOption = new Option<bool>("--offline")
            {
                Description = "Offline mode. Does not make requests to retrieve games informations."
            };
            Options.Add(_offlineOption);

            _noindexOption = new Option<bool>("--no-index")
            {
                Description = "Do not store or use data from indexes.db"
            };
            Options.Add(_noindexOption);

            SetAction(Handle);
        }


        private void Handle(ParseResult parseResult)
        {
            Db db = new Db();

            // Browse installed packages
            // -------------------------
            ConsoleUI.Text($"Browse installed packages in #secondary#{GamePass_SaveReader.rootPath}...", "");

            string[] installedPackages = GamePass_SaveReader.ListAppFolder();

            ConsoleUI.Text($"#success# ok #muted#{installedPackages.Length} found(s)");

            // Build catalog
            // -------------
            bool useIndex = !parseResult.GetValue(_noindexOption);
            Dictionary<string, CatalogItem> catalogItems = null;

            if (useIndex)
            {
                db.Initialize();

                ConsoleUI.Text("Load local catalog...", "");

                catalogItems = Task_LoadCatalog(
                    db, installedPackages
                );

                ConsoleUI.Text($"#success# ok #muted# {catalogItems.Count()} found(s)");
            }
            else
            {
                catalogItems = new Dictionary<string, CatalogItem>();
            }

            // Add installed packages to catalog
            // ---------------------------------
            ConsoleUI.Text("Updating catalog...", "");

            foreach (string package in installedPackages)
            {
                string packageName = Path.GetFileName(package);

                if ( ! catalogItems.ContainsKey(packageName))
                {
                    catalogItems[packageName] = new CatalogItem(
                        packageName,
                        package
                    );

                    if (useIndex)
                    {
                        catalogItems[packageName].Save(db);
                    }
                }
            }

            ConsoleUI.Text("#success# ok");

            // Retrieve product data from API
            // ------------------------------
            if ( ! parseResult.GetValue(_offlineOption))
            {
                if (useIndex)
                {
                    Task_UpdateCatalogFromApi(db, catalogItems);
                }
                else
                {
                    Task_UpdateCatalogFromApi(null, catalogItems);
                }
            }

            Console.Write("\n");

            // Displaying results
            // ------------------
            bool displayNonGame = parseResult.GetValue(_allOption);

            foreach (CatalogItem item in catalogItems.Values)
            {
                if (item.ProductKind != "Game" && ! displayNonGame)
                {
                    continue;
                }

                ConsoleUI.Text("[", "");
                if (item.ProductName == null || item.ProductName.Length == 0)
                    ConsoleUI.Text("#success#*", "");
                else
                    ConsoleUI.Text($"#success#{item.ProductName}", "");

                ConsoleUI.Text($"] #highlight#{item.PackageName}");
            }
        }


        private Dictionary<string, CatalogItem> Task_LoadCatalog(Db db, string[] installedPackages)
        {
            List<CatalogItem> items = Catalog.GetAll(db);

            Dictionary<string, CatalogItem> catalogItems = new Dictionary<string, CatalogItem>();
            foreach (var item in items)
            {
                catalogItems[item.PackageName] = item;
            }

            // Remove all items in db that is not installed anymore
            HashSet<string> installedPackageName = new HashSet<string>();
            foreach (string package in installedPackages)
            {
                installedPackageName.Add(Path.GetFileName(package));
            }

            List<string> notPresent = catalogItems.Select(x => x.Key).Where(
                x => !installedPackageName.Contains(x)
            ).ToList();

            foreach (string item in notPresent)
            {
                catalogItems[item].Delete(db);
                catalogItems.Remove(item);
            }

            return catalogItems;
        }


        private void Task_UpdateCatalogFromApi(Db db, Dictionary<string, CatalogItem> catalogItems)
        {
            ConsoleUI.Text("Collecting online data...");

            int updated = 0;
            int failed = 0;

            Task task = Task.Run(async () =>
            {
                List<string> packages = catalogItems.Where(
                    x => (x.Value.ProductId == null || x.Value.ProductId == "") && x.Value.ProductKind != "Unknown"
                ).Select(x => x.Key).ToList();

                for (int i = 0; i < packages.Count; i++)
                {
                    string package = packages[i];

                    ConsoleUI.Text($"* {package} ({i + 1}/{packages.Count})", "");
                    CatalogItem item = await Catalog.SearchPackage(package);

                    if (item != null)
                    {
                        catalogItems[package].ProductId = item.ProductId;
                        catalogItems[package].ProductName = item.ProductName;
                        catalogItems[package].ProductKind = item.ProductKind;

                        if (db != null)
                        {
                            catalogItems[package].Save(db);
                        }

                        updated += 1;

                        ConsoleUI.Text(" [#success#found#text#]");
                        ConsoleUI.Text($"\t#secondary#ID: {item.ProductId}");
                        ConsoleUI.Text($"\t#secondary#Type: {item.ProductKind}");
                        ConsoleUI.Text($"\t#secondary#Name: {item.ProductName}");
                    }
                    else
                    {
                        catalogItems[package].ProductKind = "Unknown";

                        if (db != null)
                        {
                            catalogItems[package].Save(db);
                        }

                        failed += 1;
                        ConsoleUI.Text(" [#danger#failed#text#]");
                    }

                    await Task.Delay(500);
                }
            });

            task.Wait();

            ConsoleUI.Text($"Catalog is up to date. #muted#{updated} updated, {failed} failed");
        }
    }
}