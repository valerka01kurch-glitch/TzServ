using System;
using System.Linq;
using Serilog;
using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;
using Uranium.Messages.Outgoing.GameServer.Building;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Portal : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;
            bool owner = user.CheckBuildMaster(mapBuilding.X, mapBuilding.Y, mapBuilding.Z);

            if (mapBuilding?.Type != BuildingEnum.Portal)
                return;
            var buildingData = (PortalData) mapBuilding.BuildingData;

            if (XElement.Attribute("get") != null)
            {
                if (!owner) return;

                int get = Convert.ToInt32(XElement.Attribute("get")?.Value);

                if (mapBuilding.CashEdit(-get))
                {
                    user.CashEdit(get, 1);
                }
            }
            else if (XElement.Attribute("ds") != null)
            {
                if (!owner) return;
                double ds = Convert.ToDouble(XElement.Attribute("ds")?.Value);

                buildingData.Discount = ds;
                mapBuilding.SaveData();
            }
            else if (XElement.Attribute("comein") != null)
            {
                if (!owner) return;

                Connection.SendData(new Outgoing.GameServer.Building.Portal().AddComein(MapManager.PortalLinks.Values
                    .Where(p => p.To == mapBuilding).ToList()));
            }
            else if (XElement.Attribute("to") != null)
            {
                int to = Convert.ToInt32(XElement.Attribute("to")?.Value);

                PortalLink portalLink = MapManager.PortalLinks[to];
                if (portalLink == null) return;

                
                double finalCost = Math.Ceiling(portalLink.Cost * user.Massa/1000);

                if (((PortalData) portalLink.To.BuildingData).City == user.Citizen)
                {
                    finalCost = Math.Ceiling(finalCost * (100 - ((PortalData) portalLink.To.BuildingData).Discount) / 100);
                }

                int finalCostInt = (int) finalCost;
                
                if (user.CashEdit(-finalCostInt))
                {
                    portalLink.To.CashEdit(finalCostInt);
                    user.MoveUser(portalLink.To, 0, true);
                }
                else
                {
                    Connection.SendData(new Outgoing.GameServer.Building.Portal().AddErr(1));
                }
            }
            else if (XElement.Attribute("id") != null)
            {
                if (!owner) return;

                int id = Convert.ToInt32(XElement.Attribute("id")?.Value);

                PortalLink portalLink = MapManager.PortalLinks[id];
                if (portalLink == null) return;

                double newcost = Convert.ToDouble(XElement.Attribute("new_cost")?.Value);

                portalLink.Cost = newcost;
                portalLink.Save();
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.Portal().AddInfo(buildingData, mapBuilding.Cash)
                    .AddPortals(MapManager.PortalLinks.Values.Where(p => p.From == mapBuilding).ToList()));
            }
        }
    }
}