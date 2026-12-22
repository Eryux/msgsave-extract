using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

using Microsoft.Data.Sqlite;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace gpsave
{
    public sealed class CatalogItem
    {
        public int Id { get; set; } = 0;

        public string ProductId { get; set; }
        
        public string ProductName { get; set; }

        public string ProductKind { get; set; }

        public string PackageName { get; set; }

        public string DirectoryPath { get; set; }

        
        public CatalogItem(
            string packageName, string directoryPath = "", string productId = "",
            string productName = "", string productKind = ""
        ) {
            PackageName = packageName;
            DirectoryPath = directoryPath;
            ProductId = productId;
            ProductName = productName;
            ProductKind = productKind;
        }


        public void Save(Db db)
        {
            if (db == null)
            {
                throw new ArgumentNullException(nameof(db));
            }

            db.Connect();

            try
            {
                using (SqliteCommand command = db.Connection.CreateCommand())
                {
                    if (Id > 0)
                    {
                        command.CommandText = """
                            UPDATE catalog
                            SET product_id = $productId,
                                product_name = $productName,
                                product_kind = $productKind,
                                package_name = $packageName,
                                directory_path = $directoryPath
                            WHERE id = $id;
                            """;
                        command.Parameters.AddWithValue("$id", Id);
                    }
                    else
                    {
                        command.CommandText = """
                            INSERT INTO catalog (product_id, product_name, product_kind, package_name, directory_path)
                            VALUES ($productId, $productName, $productKind, $packageName, $directoryPath);
                            SELECT last_insert_rowid();
                            """;
                    }

                    command.Parameters.AddWithValue("$productId", ProductId ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("$productName", ProductName ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("$productKind", ProductKind ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("$packageName", PackageName ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("$directoryPath", DirectoryPath ?? (object)DBNull.Value);

                    if (Id > 0)
                    {
                        command.ExecuteNonQuery();
                    }
                    else
                    {
                        Id = Convert.ToInt32(command.ExecuteScalar());
                    }
                }
            }
            finally
            {
                db.Disconnect();
            }
        }


        public void Delete(Db db)
        {
            if (db == null)
            {
                throw new ArgumentNullException(nameof(db));
            }

            if (Id <= 0)
            {
                throw new InvalidOperationException("Cannot delete a CatalogItem without a valid Id.");
            }

            db.Connect();

            try
            {
                using (SqliteCommand command = db.Connection.CreateCommand())
                {
                    command.CommandText = "DELETE FROM catalog WHERE id = $id;";
                    command.Parameters.AddWithValue("$id", Id);
                    command.ExecuteNonQuery();
                }

                Id = 0;
            }
            finally
            {
                db.Disconnect();
            }
        }
    }


    public sealed class Catalog
    {
        public const string catalog_PackageSearchUrl = "https://displaycatalog.md.mp.microsoft.com/v7.0/products/lookup?market=US&languages=en-US&alternateId=PackageFamilyName&value={0}";

        private Catalog() { }


        public async static Task<CatalogItem> SearchPackage(string packageName)
        {
            HttpClient http = new HttpClient();

            string content = await http.GetStringAsync(
                string.Format(catalog_PackageSearchUrl, packageName)
            );

            JObject json = JObject.Parse(content);

            CatalogItem item = null;

            try
            {
                item = new(
                    packageName,
                    "",
                    (string)json["Products"][0]["ProductId"],
                    (string)json["Products"][0]["LocalizedProperties"][0]["ProductTitle"],
                    (string)json["Products"][0]["ProductKind"]
                );
            }
            catch (Exception) { }

            return item;
        }


        public static List<CatalogItem> GetAll(Db db)
        {
            if (db == null)
            {
                throw new ArgumentNullException(nameof(db));
            }

            List<CatalogItem> items = new List<CatalogItem>();

            db.Connect();

            try
            {
                using (SqliteCommand command = db.Connection.CreateCommand())
                {
                    command.CommandText = """
                        SELECT id, product_id, product_name, product_kind, package_name, directory_path
                        FROM catalog
                        ORDER BY id ASC;
                        """;

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CatalogItem item = new CatalogItem(
                                reader.IsDBNull(4) ? "" : reader.GetString(4),
                                reader.IsDBNull(5) ? "" : reader.GetString(5),
                                reader.IsDBNull(1) ? "" : reader.GetString(1),
                                reader.IsDBNull(2) ? "" : reader.GetString(2),
                                reader.IsDBNull(3) ? "" : reader.GetString(3)
                            )
                            {
                                Id = reader.GetInt32(0)
                            };

                            items.Add(item);
                        }
                    }
                }
            }
            finally
            {
                db.Disconnect();
            }

            return items;
        }


        public static List<CatalogItem> Search(Db db, string search)
        {
            if (db == null)
            {
                throw new ArgumentNullException(nameof(db));
            }

            List<CatalogItem> items = new List<CatalogItem>();

            if (string.IsNullOrWhiteSpace(search))
            {
                return items;
            }

            db.Connect();

            try
            {
                using (SqliteCommand command = db.Connection.CreateCommand())
                {
                    command.CommandText = """
                        SELECT DISTINCT id, product_id, product_name, product_kind, package_name, directory_path
                        FROM catalog
                        WHERE package_name LIKE $search
                           OR product_name LIKE $search
                        ORDER BY id ASC;
                        """;
                    command.Parameters.AddWithValue("$search", $"%{search}%");

                    using (SqliteDataReader reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            CatalogItem item = new CatalogItem(
                                reader.IsDBNull(4) ? "" : reader.GetString(4),
                                reader.IsDBNull(5) ? "" : reader.GetString(5),
                                reader.IsDBNull(1) ? "" : reader.GetString(1),
                                reader.IsDBNull(2) ? "" : reader.GetString(2),
                                reader.IsDBNull(3) ? "" : reader.GetString(3)
                            )
                            {
                                Id = reader.GetInt32(0)
                            };

                            items.Add(item);
                        }
                    }
                }
            }
            finally
            {
                db.Disconnect();
            }

            return items;
        }
    }
}
