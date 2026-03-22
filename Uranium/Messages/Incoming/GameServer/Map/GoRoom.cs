using System;
using Uranium.Game.Map;
using Uranium.Messages.Outgoing.GameServer.Building.Arena;

namespace Uranium.Messages.Incoming.GameServer.Map
{
    internal class GoRoom : PacketIn
    {
        public override void Handle()
        {
            var num = XElement.Attribute("num")?.Value;

            if (num == null) return;

            var room = Convert.ToInt16(num);

            var building = Connection.User.MapBuilding;

            if (building != null)
                Connection.User.MoveUser(building, room);
        }
    }
}