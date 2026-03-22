using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Mine2 : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.Mine2 && mapBuilding?.Type != BuildingEnum.Mine3 &&
                mapBuilding?.Type != BuildingEnum.Mine4 && mapBuilding?.Type != BuildingEnum.Mine5 &&
                mapBuilding?.Type != BuildingEnum.Mine6)
                return;
            var buildingData = (Mine2Data) mapBuilding.BuildingData;

            if (XElement.Attribute("param") != null)
            {
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.Mine2().AddInfo(buildingData).AddM("2,1,100")
                    .AddR(user.Room));
            }
        }
    }
}