using System;
using System.Collections.Generic;
using Serilog;

namespace Uranium.Game.Quests
{
    public static class QuestManager
    {
        public static Dictionary<int, Quest> Quests = new Dictionary<int, Quest>();

        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;

            Log.Information("[{0}] Loaded in {1}", "QuestManager", DateTime.Now - taskStarted);
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;

            Log.Information("[{0}] Shut down in {1}", "QuestManager", DateTime.Now - taskStarted);
        }

        public static void QuestAdd(Quest quest)
        {
        }

        public static Quest QuestGet(int id)
        {
            if (id == 0) return null;
            if (Quests.ContainsKey(id))
                return Quests[id];
            return null;
        }
    }
}