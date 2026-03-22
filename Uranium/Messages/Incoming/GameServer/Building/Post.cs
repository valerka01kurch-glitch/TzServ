using System;
using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Post : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;
            bool owner = user.CheckBuildMaster(mapBuilding.X, mapBuilding.Y, mapBuilding.Z);
            
            if (mapBuilding?.Type != BuildingEnum.Post)
                return;
            var buildingData = (PostData) mapBuilding.BuildingData;
            
            if (XElement.Attribute("get") != null)
            {
                if (!owner) return;

                int get = Convert.ToInt32(XElement.Attribute("get")?.Value);

                if(mapBuilding.CashEdit(-get))
                {
                    user.CashEdit(get, 1);
                }
            }
            else if (XElement.Attribute("p1") != null)
            {
                double p1 = Convert.ToDouble(XElement.Attribute("p1")?.Value);
                double p2 = Convert.ToDouble(XElement.Attribute("p2")?.Value);
                double d1 = Convert.ToDouble(XElement.Attribute("d1")?.Value);

                buildingData.p1 = p1;
                buildingData.p2 = p2;
                buildingData.d1 = d1;
                mapBuilding.SaveData();
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.Post().AddInfo(buildingData, mapBuilding.Cash));
            }
        }
    }
}