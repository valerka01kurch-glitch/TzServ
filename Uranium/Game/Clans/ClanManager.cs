using System;
using System.Collections.Generic;
using Serilog;
using Uranium.Game.Items;

namespace Uranium.Game.Clans
{
    public static class ClanManager
    {
        public static Dictionary<int, ClanSystem> Clanz = new Dictionary<int, ClanSystem>();

        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;

            using (var mySqlCommand = Database.DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "SELECT * FROM clans";
                Database.DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                using (var reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var clansystem = new ClanSystem 
                        {
                            Id = reader.GetInt16("Id"),
                            namez = reader.GetString("namez"),
                            leader = reader.GetString("leader"),
                            list = reader.GetString("list"),
                            ustav = reader.GetString("ustav"),
                            volume = reader.GetInt32("volume")
                        };
                        Clanz.Add(clansystem.Id, clansystem);
                        

                    }
                }
            }

            Log.Information("[{0}] Loaded in {1}", "Clan Manager", DateTime.Now - taskStarted);
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;

            Log.Information("[{0}] Shut down in {1}", "Clan Manager", DateTime.Now - taskStarted);
        }

        public static ClanSystem PerkGet(int id)
        {
            if (id == 0) return null;
            if (Clanz.ContainsKey(id))
                return Clanz[id];
            return null;
        }
    }
}