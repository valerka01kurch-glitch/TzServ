using System;
using System.Collections.Generic;
using System.Xml.Linq;
using MySql.Data.MySqlClient;
using Serilog;
//using Uranium.Game.Items;

namespace Uranium.Game.Items
{
    public static class ItemManager
    {
        private static long ItemGeneratorId { get; set; }
        public const long PasspordId = 1779;

        private static readonly Dictionary<long, ItemDesign> ItemDesigns = new Dictionary<long, ItemDesign>();
        public static readonly Dictionary<long, Item> ItemsGreenHouse = new Dictionary<long, Item>();
        public static readonly Dictionary<long, Item> ItemsPublicFactory = new Dictionary<long, Item>();

        public static void Initialize()
        {
            var taskStarted = DateTime.Now;

            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "SELECT ItemGeneratorId FROM settings";
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                ItemGeneratorId = (long)mySqlCommand.ExecuteScalar();

                mySqlCommand.CommandText = "SELECT * FROM itemdesigns";
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                using (var reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var itemDesign = new ItemDesign(reader);

                        ItemDesigns.Add(itemDesign.Id, itemDesign);
                    }
                }

                mySqlCommand.CommandText = "SELECT * FROM items_greenhouse";
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                using (var reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new Item
                        {
                            Id = reader.GetInt64("Id"),
                            ItemDesign = ItemDesignGet(reader.GetInt32("Design")),
                            Cost = reader.GetInt32("Cost"),
                            PriceType = reader.GetByte("PriceType")
                        };

                        ItemsGreenHouse.Add(item.Id, item);
                    }
                }

                mySqlCommand.CommandText = "SELECT * FROM items_publicfactory";
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                using (var reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new Item
                        {
                            Id = reader.GetInt64("Id"),
                            ItemDesign = ItemDesignGet(reader.GetInt32("Design")),
                            Resources = new int[]
                            {
                                reader.GetInt32("Res1"), reader.GetInt32("Res2"), reader.GetInt32("Res3"),
                                reader.GetInt32("Res4"), reader.GetInt32("Res5"), reader.GetInt32("Res6"),
                                reader.GetInt32("Res7"), reader.GetInt32("Res8")
                            },
                            Cost = reader.GetInt32("Cost"),
                        };

                        ItemsPublicFactory.Add(item.Id, item);
                    }
                }
            }

            Log.Information("[{0}] Loaded in {1}", "ItemManager", DateTime.Now - taskStarted);
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;

            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "UPDATE settings SET ItemGeneratorId = @ItemGeneratorId";
                mySqlCommand.Parameters.AddWithValue("@ItemGeneratorId", ItemGeneratorId);
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                mySqlCommand.ExecuteNonQuery();
            }

            Log.Information("[{0}] Shut down in {1}", "ItemManager", DateTime.Now - taskStarted);
        }

        public static ItemDesign ItemDesignGet(long id)
        {
            if (id == 0) return null;
            return ItemDesigns.ContainsKey(id) ? ItemDesigns[id] : null;
        }

        public static Item ItemCreate(ItemDesign itemDesign, bool addInDb = false)
        {
            Item item = new Item
            {
                Id = ItemGeneratorId++,
                ItemDesign = itemDesign,
                Section = "0",
                Quality = itemDesign.MaxQuality
            };

            if (addInDb)
            {
                ItemCreateInDb(item);
            }

            return item;
        }


        public static Item ItemCreateFromDb(MySqlDataReader reader)
        {
            var item = new Item
            {
                Id = reader.GetInt64("Id"),
                ItemDesign = ItemDesignGet(reader.GetInt32("Design")),
                Section = reader.GetString("Section"),
                Cost = reader.GetInt32("Cost"),
                Count = reader.GetInt32("Count"),
                Quality = reader.GetInt32("Quality"),
                Made = reader.GetString("Made"),
                Hz = reader.GetString("Hz"),
                Dt = reader.GetInt64("Dt"),
                s3 = reader.GetString("s3"),
                Res = reader.GetString("Res")
            };

            return item;
        }

        public static void ItemCreateInDb(Item item)
        {
            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText =
                    "INSERT INTO items(Id, Design, Section, Quality, Hz, Made, Count) VALUES (@Id, @Design, @Section, @Quality, @Hz, @Made, @Count)"
                    ;
                mySqlCommand.Parameters.AddWithValue("@Id", item.Id);
                mySqlCommand.Parameters.AddWithValue("@Design", item.ItemDesign.Id);
                mySqlCommand.Parameters.AddWithValue("@Section", item.Section);
                mySqlCommand.Parameters.AddWithValue("@Quality", item.Quality);
                mySqlCommand.Parameters.AddWithValue("@Hz", item.Hz);
                mySqlCommand.Parameters.AddWithValue("@Made", item.Made);
                mySqlCommand.Parameters.AddWithValue("@Count", item.Count);
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                mySqlCommand.ExecuteNonQuery();
            }
        }

        public static void ItemSave(Item item)
        {
            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText =
                    "UPDATE items SET Design = @Design, Section = @Section, Quality = @Quality, Hz = @Hz, Made = @Made, Count = @Count WHERE Id = @Id"
                    ;
                mySqlCommand.Parameters.AddWithValue("@Id", item.Id);
                mySqlCommand.Parameters.AddWithValue("@Design", item.ItemDesign.Id);
                mySqlCommand.Parameters.AddWithValue("@Section", item.Section);
                mySqlCommand.Parameters.AddWithValue("@Quality", item.Quality);
                mySqlCommand.Parameters.AddWithValue("@Hz", item.Hz);
                mySqlCommand.Parameters.AddWithValue("@Made", item.Made);
                mySqlCommand.Parameters.AddWithValue("@Count", item.Count);
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                mySqlCommand.ExecuteNonQuery();
            }
        }

        public static void ItemInItemAdd(Item item, Item item2)
        {
            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "INSERT INTO items_items VALUES (@Id, @Id2)";
                mySqlCommand.Parameters.AddWithValue("@Id", item.Id);
                mySqlCommand.Parameters.AddWithValue("@Id2", item2.Id);
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                mySqlCommand.ExecuteNonQuery();
            }
        }

        public static void ItemInItemRemove(Item item)
        {
            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "DELETE FROM items_items WHERE id = @Id";
                mySqlCommand.Parameters.AddWithValue("@Id", item.Id);
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                mySqlCommand.ExecuteNonQuery();
            }
        }

        public static long GetItemGeneratorId()
        {
            ItemGeneratorId += 100;
            return ItemGeneratorId;
        }

        public static long GetItemId()
        {
            ItemGeneratorId += 1;
            return ItemGeneratorId;
        }
    }
}