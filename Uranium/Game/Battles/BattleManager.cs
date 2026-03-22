using System;
using System.Collections.Generic;
using Serilog;
using Uranium.Database;

namespace Uranium.Game.Battles
{
    public static class BattleManager
    {
        public static long BattleGeneratorId { get; set; }
        public static Dictionary<long, Battle> Battles = new Dictionary<long, Battle>();
        public static Dictionary<int, BattleMap> BattleMaps = new Dictionary<int, BattleMap>();

        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;


            using (var mySqlCommand = DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "SELECT BattleGeneratorId FROM settings";
                DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                BattleGeneratorId = (long)mySqlCommand.ExecuteScalar();

                mySqlCommand.CommandText = "SELECT * FROM battlemaps";
                DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                using (var reader = mySqlCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        var battleMap = new BattleMap()
                        {
                            Id = reader.GetInt32("Id"),
                            F = reader.GetString("F"),
                            //V = reader.GetString("VVV"),
                        };

                        BattleMaps.Add(battleMap.Id, battleMap);
                    }
                }
            }

            Log.Information("[{0}] Loaded in {1}", "BattleManager", DateTime.Now - taskStarted);
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;

            using (var mySqlCommand = DatabaseManager.GetMySqlCommand())
            {
                mySqlCommand.CommandText = "UPDATE settings SET BattleGeneratorId = @BattleGeneratorId";
                mySqlCommand.Parameters.AddWithValue("@BattleGeneratorId", BattleGeneratorId);
                DatabaseManager.PrepareMySqlCommand(mySqlCommand);
                mySqlCommand.ExecuteNonQuery();
            }

            Log.Information("[{0}] Shut down in {1}", "BattleManager", DateTime.Now - taskStarted);
        }

        public static Battle BattleGet(long id)
        {
            if (id == 0) return null;
            if (Battles.ContainsKey(id))
                return Battles[id];
            return null;
        }

        public static Battle BattleCreate()
        {
            Battle battle = new Battle { Id = GetBattleGeneratorId(), BattleMap = BattleMapGet(1) };

            Battles.Add(battle.Id, battle);
            return battle;
        }

        public static void BattleRemove(int id)
        {
            if (Battles.ContainsKey(id))
                Battles.Remove(id);
        }

        public static BattleMap BattleMapGet(int id)
        {
            if (id == 0) return null;
            if (BattleMaps.ContainsKey(id))
                return BattleMaps[id];
            return null;
        }

        public static long GetBattleGeneratorId()
        {
            return BattleGeneratorId++;
        }
    }
}