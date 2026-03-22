using System;
using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Office : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;

            if (mapBuilding?.Type != BuildingEnum.PoliceOffice && mapBuilding?.Type != BuildingEnum.CourtOffice &&
                mapBuilding?.Type != BuildingEnum.ClanOffice)
                return;
            var buildingData = (OfficeData) mapBuilding.BuildingData;

            if (XElement.Attribute("logins") != null)
            {
                Connection.SendData(new Outgoing.GameServer.Building.Office().AddLogins(""));
            }
            else if (XElement.Attribute("go") != null)
            {
                int go = Convert.ToInt32(XElement.Attribute("go")?.Value);

                if (go != 0)
                {
                    Connection.SendData(new Outgoing.GameServer.Building.Office().AddGo());
                }
            }
            else if (XElement.Attribute("courtroom") != null)
            {
                short courtroom = Convert.ToInt16((XElement.Attribute("courtroom")?.Value));

                user.MoveUser(courtroom);

                Connection.SendData(new Outgoing.GameServer.Building.Office().AddCode(0));
            }
            else if (XElement.Attribute("prison") != null)
            {
                short prison = Convert.ToInt16((XElement.Attribute("prison")?.Value));

                user.MoveUser(prison);

                Connection.SendData(new Outgoing.GameServer.Building.Office().AddCode(0));
            }
            else if (XElement.Attribute("del") != null)
            {
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.Office().AddInfo(buildingData));
            }
        }
    }
}