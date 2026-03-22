using System;
using System.Collections.Generic;
using Serilog;
using Uranium.Game.Items;

namespace Uranium.Game.Perks
{
    public static class PerkManager
    {
        public static Dictionary<long, Item> Perks = new Dictionary<long, Item>();

        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;

            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "SELECT * FROM perks";
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                using (var reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var item = new Item
                        {
                            Id = reader.GetInt64("Id"),
                            ItemDesign = ItemManager.ItemDesignGet(reader.GetInt32("Design")),
                            Cost = reader.GetInt32("Cost")
                        };
                        Perks.Add(item.Id, item);
                    }
                }
            }

            Log.Information("[{0}] Loaded in {1}", "PerkManager", DateTime.Now - taskStarted);
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;

            Log.Information("[{0}] Shut down in {1}", "PerkManager", DateTime.Now - taskStarted);
        }

        public static Item PerkGet(int id)
        {
            if (id == 0) return null;
            if (Perks.ContainsKey(id))
                return Perks[id];
            return null;
        }
    }
}