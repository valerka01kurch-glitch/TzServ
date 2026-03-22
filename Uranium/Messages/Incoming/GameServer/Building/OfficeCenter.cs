using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class OfficeCenter : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.OfficeCenter)
                return;
            var buildingData = (OfficeCenterData) mapBuilding.BuildingData;

            if (XElement.Attribute("setclan") != null)
            {
                string clan= XElement.Attribute("setclan")?.Value;

                Connection.SendData(new Outgoing.GameServer.Building.OfficeCenter().AddSetClan(clan));
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.OfficeCenter().AddInfo(buildingData).AddSetClan(""));
            }
        }
    }
}