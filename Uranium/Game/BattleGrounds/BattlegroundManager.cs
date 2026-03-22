using System;
using System.Collections.Generic;
using Serilog;

namespace Uranium.Game.BattleGrounds
{
    public static class BattleGroundManager
    {
        public static Dictionary<int, BattleGround> BattleGrounds = new Dictionary<int, BattleGround>();

        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;

            Log.Information("[{0}] Loaded in {1}", "BattleGroundManager", DateTime.Now - taskStarted);
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;

            Log.Information("[{0}] Shut down in {1}", "BattleGroundManager", DateTime.Now - taskStarted);
        }

        public static void BattleGroundAdd(BattleGround battleGround)
        {
            /*
            using (UraniumContext context = new UraniumContext())
            {
                context.BattleGrounds.Add(battleGround);
                context.SaveChanges();
            }*/
        }

        public static BattleGround BattleGroundGet(int id)
        {
            if (id == 0) return null;
            if (BattleGrounds.ContainsKey(id))
                return BattleGrounds[id];
            return null;
            /*
            using (var context = new UraniumContext())
            {
                BattleGround battleGround = context.BattleGrounds.FirstOrDefault(b => b.Id == id);

                if (battleGround != null)
                {
                    BattleGrounds.Add(id, battleGround);
                }
                return battleGround;
            }*/
        }
    }
}