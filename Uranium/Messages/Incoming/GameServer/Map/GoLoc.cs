using System;
using System.Collections.Generic;
using Uranium.Game.Enum;
using Uranium.Game.Map;
using Uranium.Game.Users;
using Uranium.Messages.Incoming.GameServer.Character.Item;
using Uranium.Messages.Outgoing.GameServer;
using Uranium.Messages.Outgoing.GameServer.Character;
using Uranium.Messages.Outgoing.GameServer.Map;

namespace Uranium.Messages.Incoming.GameServer.Map
{
    internal class GoLoc : PacketIn
    {
        public override void Handle()
        {
            var napravlenie = XElement.Attribute("n")?.Value;
            var slow = XElement.Attribute("slow")?.Value;
            var force = XElement.Attribute("force")?.Value;
            var pay = XElement.Attribute("pay")?.Value;
            
            long time = Convert.ToInt64(XElement.Attribute("t1")?.Value);
            long loc_time = Convert.ToInt64(XElement.Attribute("t2")?.Value);
            long now = DateTimeOffset.Now.ToUnixTimeSeconds();

            var user = Connection.User;
            byte n = 0;

            int newX = user.X;
            int newY = user.Y;

            var response = new Outgoing.GameServer.Map.GoLoc();
            
            if (XElement.Attribute("n") != null)
            {
                n = Convert.ToByte(napravlenie);
            }

            MapUtils.GetNewCoords(user.X, user.Y, n, out newX, out newY);

            if (XElement.Attribute("d") != null)
            {
                var discover = XElement.Attribute("d")?.Value;

                var locations = new List<Location>();

                foreach (var d in discover)
                {
                    var tile = Convert.ToByte(d.ToString());

                    MapUtils.GetNewCoords(newX, newY, tile, out var x2, out var y2);

                    var location = MapManager.LocationGet(x2, y2);

                    if (location != null)
                        locations.Add(location);
                }

                response.AddLocations(locations);
            }


            if (n == 0)
            {
                Connection.SendData(response);
            }
            else
            {

                if (user.LocTime >= now)
                {
                    Connection.SendData(new ErrGo().AddCode(ErrGoEnum.LocWait));
                    return;
                }
                var newLocation = MapManager.LocationGet(newX, newY);

                if (newLocation == null)
                {
                    Connection.SendData(new ErrGo().AddCode(ErrGoEnum.LocUnwalkable));
                    return;
                }

                user.LocTime = now + newLocation.timez;
                user.UpdateInDb("LocTime", user.LocTime);
                
                Connection.SendData(new MyParam().AddLocTime(user.LocTime, newLocation.b, newLocation.noUndress));

                Connection.SendData(response.AddN(n));
                user.MoveUser(newLocation);
            }
        }
    }
}