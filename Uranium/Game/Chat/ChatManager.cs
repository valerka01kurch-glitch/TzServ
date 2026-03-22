using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Serilog;
using Uranium.Game.Map;

namespace Uranium.Game.Chat
{
    public static class ChatManager
    {
        public static Dictionary<string, ChatRoom> ChatRooms = new Dictionary<string, ChatRoom>();

        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;

            Log.Information("[{0}] Loaded in {1}", "ChatManager", DateTime.Now - taskStarted);
        }

        public static void Shutdown()
        {
            DateTime taskStarted = DateTime.Now;

            Log.Information("[{0}] Shut down in {1}", "ChatManager", DateTime.Now - taskStarted);
        }

        public static ChatRoom GetChatRoom(Users.User user)
        {
            string name = GerenateChatName(user);
            if (!ChatRooms.ContainsKey(name))
            {
                ChatRooms.Add(name, new ChatRoom(name));
            }

            return ChatRooms[name];
        }

        public static void Unload(ChatRoom chatRoom)
        {
            ChatRooms.Remove(chatRoom.Name);
        }

        private static string GerenateChatName(Users.User user)
        {
            Location location = user.Location;
            MapBuilding mapBuilding = user.MapBuilding;
            short room = user.Room;

            string name;

            name = location.X == 0 && location.Y == 0 ? "Central" : $"[{location.X}/{location.Y}]";

            name += $" {location.namez}";

            name += (mapBuilding != null ? $" | {mapBuilding.Txt}" : "");

            name += (room != 0 ? $" | Комната {room}" : "");

            return name;
        }
    }
}