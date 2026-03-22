using System;
using System.Collections.Generic;
using Uranium.Game.Map;

namespace Uranium.Messages.Incoming.GameServer.Map
{
    internal class Mmp : PacketIn
    {
        public override void Handle()
        {
            var paramsList = XElement.Attribute("param")?.Value;

            if (paramsList != null)
            {
                var locations = new List<Location>();

                var user = Connection.User;
                var x = MapUtils.NormalizeLoc(user.X);
                var y = MapUtils.NormalizeLoc(user.Y);

                foreach (var p in paramsList.Split(','))
                {
                    var tile = Convert.ToByte(p);

                    MapUtils.GetNewCoords(x, y, tile, out var xNew, out var yNew);

                    locations.Add(MapManager.LocationGet(xNew, yNew));
                }

                Connection.SendData(new Outgoing.GameServer.Map.Mmp().AddLocations(locations));
            }
        }
    }
}