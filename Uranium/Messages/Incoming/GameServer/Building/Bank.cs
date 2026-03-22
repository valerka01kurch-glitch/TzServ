using System;
using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;
using Uranium.Messages.Outgoing.GameServer.Character.Money;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Bank : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;
            bool owner = user.CheckBuildMaster(mapBuilding.X, mapBuilding.Y, mapBuilding.Z);

            if (mapBuilding?.Type != BuildingEnum.Bank)
                return;
            var buildingData = (BankData) mapBuilding.BuildingData;

            if (XElement.Attribute("cost") != null)
            {
                
                if (!owner) return;

                int cost = Convert.ToInt32(XElement.Attribute("cost")?.Value);
                int cost2 = Convert.ToInt32(XElement.Attribute("cost2")?.Value);

                buildingData.CellCost = cost;
                buildingData.MonthlyCost = cost2;
                mapBuilding.SaveData();
            }
            else if (XElement.Attribute("m") != null)
            {
                if (!owner) return;

                if (XElement.Attribute("put") != null)
                {
                    int put = Convert.ToInt32(XElement.Attribute("put")?.Value);


                    if (!user.CashEdit(-put, 1))
                    {
                        Connection.SendData(new Outgoing.GameServer.Building.Bank().AddCode(9));
                        return;
                    }

                    mapBuilding.CashEdit(put);
                }
                else if (XElement.Attribute("get") != null)
                {
                    int get = Convert.ToInt32(XElement.Attribute("get")?.Value);

                    if (!mapBuilding.CashEdit(-get))
                    {
                        Connection.SendData(new Outgoing.GameServer.Building.Bank().AddCode(9));
                        return;
                    }

                    user.CashEdit(get, 1);
                }

                Connection.SendData(new Outgoing.GameServer.Building.Bank().AddCode(0));
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.Bank().AddInfo(buildingData, mapBuilding.Cash));
            }
        }
    }
}