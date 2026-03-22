using System;
using System.Globalization;
using System.Net.Http.Headers;
using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Map.Data;
using Uranium.Game.Users;

namespace Uranium.Messages.Incoming.GameServer.Building
{
    internal class Hospital : PacketIn
    {
        public override void Handle()
        {
            User user = Connection.User;
            Game.Map.MapBuilding mapBuilding = user.MapBuilding;
            bool owner = user.CheckBuildMaster(mapBuilding.X, mapBuilding.Y, mapBuilding.Z);

            if (mapBuilding?.Type != BuildingEnum.Hospital)
                return;
            var buildingData = (HospitalData) mapBuilding.BuildingData;

            if (XElement.Attribute("cure") != null)
            {
                Connection.SendData(new Outgoing.GameServer.Building.Hospital().AddOk(0));
            }
            else if (XElement.Attribute("room") != null)
            {
                short room = Convert.ToInt16(XElement.Attribute("room")?.Value);

                if (room == -1 || room == 1)
                {
                    Connection.User.MoveUser((short) (user.Room + room));
                }

                Connection.SendData(new Outgoing.GameServer.Building.Hospital().AddOk(1));
            }
            else if (XElement.Attribute("get") != null)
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
                if (!owner) return;

                double p1 = Convert.ToDouble(XElement.Attribute("p1")?.Value, CultureInfo.InvariantCulture);
                double p2 = Convert.ToDouble(XElement.Attribute("p2")?.Value, CultureInfo.InvariantCulture);
                double p3 = Convert.ToDouble(XElement.Attribute("p3")?.Value, CultureInfo.InvariantCulture);
                double ds = Convert.ToDouble(XElement.Attribute("ds")?.Value, CultureInfo.InvariantCulture);

                buildingData.p1 = p1;
                buildingData.p2 = p2;
                buildingData.p3 = p3;
                buildingData.Ds = ds;
                mapBuilding.SaveData();
            }
            else
            {
                Connection.SendData(new Outgoing.GameServer.Building.Hospital().AddInfo(buildingData, mapBuilding.Cash));
            }
        }
    }
}