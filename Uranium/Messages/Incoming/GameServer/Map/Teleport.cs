using System;
using Uranium.Game.Map;
using Uranium.Game.Users;
using Uranium.Messages.Outgoing.GameServer;
using Uranium.Messages.Outgoing.GameServer.Building;

namespace Uranium.Messages.Incoming.GameServer.Map
{
    internal class Teleport : PacketIn
    {
        public override void Handle()
        {
            if (!Connection.User.God) return;

            if (XElement.Attribute("jump") != null)
            {
                var jump = XElement.Attribute("jump")?.Value;
                var where = UserManager.UserGet(jump);
                var who = Connection.User;

                who.MoveUser(where.MapBuilding, where.Room, true);
            }
            else
            {
                var login = XElement.Attribute("login")?.Value;
                int x = Convert.ToInt32(XElement.Attribute("X")?.Value);
                int y = Convert.ToInt32(XElement.Attribute("Y")?.Value);
                short z = Convert.ToInt16(XElement.Attribute("Z")?.Value);
                short room = Convert.ToInt16(XElement.Attribute("ROOM")?.Value);

                var who = login != null ? UserManager.UserGet(login) : Connection.User;

                var location = MapManager.LocationGet(x, y);
                var building = location.BuildingGet(z);

                if (building == null)
                    who.MoveUser(location, true);
                else
                    who.MoveUser(building, room, true);
            }
        }
    }
}