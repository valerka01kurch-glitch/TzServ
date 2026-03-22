using System;
using System.Linq;
using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Refinery : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;
            bool owner = user.CheckBuildMaster(mapBuilding.X, mapBuilding.Y, mapBuilding.Z);

            if (mapBuilding?.Type != BuildingEnum.Refinery)
                return;
            var buildingData = (RefineryData) mapBuilding.BuildingData;

            if (XElement.Attribute("get") != null)
            {
                if (!owner) return;

                int get = Convert.ToInt32(XElement.Attribute("get")?.Value);

                if(mapBuilding.CashEdit(-get))
                {
                    user.CashEdit(get, 1);
                }
            }
            else  if (XElement.Attribute("cost") != null)
            {
                if (!owner) return;

                string cost = (XElement.Attribute("cost")?.Value);

                var a = cost.Split(',');
                if(a.Length != 8) return;
                
                buildingData.cost = a.Select(double.Parse).ToArray();
                mapBuilding.SaveData();
            }
            else 
            {
                Connection.SendData(new Outgoing.GameServer.Building.Refinery().AddInfo(buildingData, mapBuilding.Cash, owner));
            }
        }
    }
}