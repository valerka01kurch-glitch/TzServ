using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class TPK : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.TPK)
                return;
            var buildingData = (TPKData) mapBuilding.BuildingData;

            if (XElement.Attribute("param") != null)
            {
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.TPK().AddInfo(buildingData));
            }
        }
    }
}