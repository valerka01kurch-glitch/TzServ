using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Factory : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.Factory)
                return;
            var buildingData = (FactoryData) mapBuilding.BuildingData;

            if (XElement.Attribute("param") != null)
            {
                bool fe = XElement.Attribute("fe")?.Value == "1";
                bool pack = XElement.Attribute("pack")?.Value == "1";

                buildingData.fe = fe;
                buildingData.pack = pack;
                mapBuilding.SaveData();
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.Factory().AddInfo(buildingData));
            }
        }
    }
}