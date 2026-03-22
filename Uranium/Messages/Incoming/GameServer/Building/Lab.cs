using System;
using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Lab : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.Lab)
                return;
            var buildingData = (LabData) mapBuilding.BuildingData;

            if (XElement.Attribute("param") != null)
            {
                bool fe = XElement.Attribute("fe")?.Value == "1";

                buildingData.fe = fe;
                mapBuilding.SaveData();
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.Lab().AddInfo(buildingData));
            }
        }
    }
}
