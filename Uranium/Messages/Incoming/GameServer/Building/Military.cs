using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Military : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.Military)
                return;
            var buildingData = (MilitaryData) mapBuilding.BuildingData;

            if (XElement.Attribute("param") != null)
            {
            }
            else
            {
                int no = 1;
                Connection.SendData(new Outgoing.GameServer.Building.Military().AddInfo(buildingData, no));
            }
        }
    }
}