using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Shop : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.Shop)
                return;
            var buildingData = (ShopData) mapBuilding.BuildingData;

            if (XElement.Attribute("full") != null)
            {
                Connection.SendData(new Outgoing.GameServer.Building.Shop().AddFull(buildingData));
            }
            else if (XElement.Attribute("license") != null)
            {
                Connection.SendData(new Outgoing.GameServer.Building.Shop().AddLicense(buildingData));
            }
        }
    }
}