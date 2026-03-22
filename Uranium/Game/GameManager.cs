using System;
using Serilog;
using Uranium.Game.BattleGrounds;
using Uranium.Game.Battles;
using Uranium.Game.Chat;
using Uranium.Game.Items;
using Uranium.Game.Map;
using Uranium.Game.Perks;
using Uranium.Game.Quests;
using Uranium.Game.Users;
using Uranium.Game.Clans;

namespace Uranium.Game
{
    public static class GameManager
    {
        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;

            ItemManager.Initialize();
            MapManager.Initialize();
            PerkManager.Initialize();
            QuestManager.Initialize();
            BattleGroundManager.Initialize();
            UserManager.Initialize();
            ChatManager.Initialize();
            BattleManager.Initialize();
            ClanManager.Initialize();

            Log.Information("[{0}] Loaded in {1}", "GAME", DateTime.Now - taskStarted);
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;

            MapManager.Shutdown();
            PerkManager.Shutdown();
            ItemManager.Shutdown();
            QuestManager.Shutdown();
            BattleGroundManager.Shutdown();
            UserManager.Shutdown();
            ChatManager.Shutdown();
            BattleManager.Shutdown();
            ClanManager.Shutdown();

            Log.Information("[{0}] Shut down in {1}", "GAME", DateTime.Now - taskStarted);
        }
    }
}