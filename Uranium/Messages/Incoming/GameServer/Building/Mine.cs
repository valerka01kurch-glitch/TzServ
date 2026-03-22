using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Mine : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;
            bool owner = user.CheckBuildMaster(mapBuilding.X, mapBuilding.Y, mapBuilding.Z);

            if (mapBuilding?.Type != BuildingEnum.Mine)
                return;
            var buildingData = (MineData) mapBuilding.BuildingData;

            if (XElement.Attribute("en") != null)
            {
                if(!buildingData.stop) return;
                
                Connection.SendData(new Outgoing.GameServer.Building.Mine().AddCost(buildingData));
            }
            else if (XElement.Attribute("en2") != null)
            {
                if(!buildingData.stop) return;
                
                if (false)
                {
                    Connection.SendData(new Outgoing.GameServer.Building.Mine().AddCode(1));
                }
                else if (user.CashEdit(-buildingData.cost, 1))
                {
                    buildingData.stop = false;
                    buildingData.p2 = buildingData.new_p2;
                    buildingData.cost += 10;
                    buildingData.new_p2 += 10;
                    mapBuilding.SaveData();
                    
                    Connection.SendData(new Outgoing.GameServer.Building.Mine().AddCode(0));
                }
                else
                {
                    Connection.SendData(new Outgoing.GameServer.Building.Mine().AddCode(-1));
                }
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.Mine().AddInfo(buildingData, owner));
            }
        }
    }
}