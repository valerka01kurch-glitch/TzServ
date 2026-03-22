using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Pub : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.Pub)
                return;
            var buildingData = (PubData) mapBuilding.BuildingData;

            if (XElement.Attribute("go") != null)
            {
                Connection.User.MoveUser(mapBuilding, 0);
                Connection.SendData(new Outgoing.GameServer.Building.Pub().AddGo(0));
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.Pub().AddInfo(buildingData));
            }
        }
    }
}