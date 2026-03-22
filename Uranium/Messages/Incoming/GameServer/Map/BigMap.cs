using Uranium.Game.Map;

namespace Uranium.Messages.Incoming.GameServer.Map
{
    internal class BigMap : PacketIn
    {
        public override void Handle()
        {
                var a = new Outgoing.GameServer.Map.BigMap();

            foreach (var city in MapManager.Cities)
            {
                a.AddCity(city);
            }
            foreach (var portal in MapManager.Portals)
            {
                a.AddPortal(portal);
            }
            
            Connection.SendData(a);
        }
    }
}