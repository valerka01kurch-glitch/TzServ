using System;
using System.Linq;
using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Pharmancy : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;
            bool owner = user.CheckBuildMaster(mapBuilding.X, mapBuilding.Y, mapBuilding.Z);

            if (mapBuilding?.Type != BuildingEnum.Pharmancy)
                return;
            var buildingData = (PharmancyData) mapBuilding.BuildingData;

            if (XElement.Attribute("get") != null)
            {
                if (!owner) return;

                int get = Convert.ToInt32(XElement.Attribute("get")?.Value);

                if (mapBuilding.CashEdit(-get))
                {
                    user.CashEdit(get, 1);
                }
            }
            else if (XElement.Attribute("res") != null)
            {
                if (!owner) return;

                string res = (XElement.Attribute("res")?.Value);

                var a = res.Split(',');
                if(a.Length != 8) return;
                
                buildingData.res = res;
                mapBuilding.SaveData();
            }
            else  if (XElement.Attribute("tb") != null)
            {
                if (!owner) return;
                
            }
            else  if (XElement.Attribute("box") != null)
            {
                if (!owner) return;
                
                Connection.SendData(new Outgoing.GameServer.Building.Pharmancy().AddBox());
            }
            else 
            {
                Connection.SendData(new Outgoing.GameServer.Building.Pharmancy().AddInfo(buildingData, mapBuilding.Cash, owner));
            }
        }
    }
}