using System;

namespace Uranium.Messages.Incoming.GameServer.Map
{
    internal class GoBld : PacketIn
    {
        public override void Handle()
        {
            var n = XElement.Attribute("n")?.Value;

            if (n == null) return;

            var id = Convert.ToInt16(n);

            var user = Connection.User;
            var location = user.Location;
            var building = id != 0 ? location.BuildingGet(id) : null;

            if (building != null)
            {
                user.MoveUser(building);
                Connection.SendData(new Outgoing.GameServer.Map.GoBld().AddHz(building.Type).AddFunc(building.Func).AddOwner(user.CheckBuildMaster(building.X,building.Y,building.Z)));
            }
            else
            {
                user.MoveUser(location);
                Connection.SendData(new Outgoing.GameServer.Map.GoBld().AddHz(0));
            }
        }
    }
}