using Uranium.Game.Perks;

namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class Perk : PacketIn
    {
        public override void Handle()
        {
            if (XElement.Attribute("list") != null)
            {
                Connection.SendData(new Outgoing.GameServer.Character.Perk().AddList(PerkManager.Perks));
            }

            /*
            else if (XElement.Attribute("add") != null)
            {
                var id = int.Parse(add);

                var packet = new Outgoing.GameServer.Character.Perk();

                packet.AddAdd(id);

                Connection.SendData(packet);
            }
            else if (XElement.Attribute("del") != null)
            {
                var id = int.Parse(del);

                var packet = new Outgoing.GameServer.Character.Perk();

                packet.AddDel(id);

                Connection.SendData(packet);
            }
            else if (XElement.Attribute("del_cost") != null)
            {
                var id = int.Parse(del_cost);

                var packet = new Outgoing.GameServer.Character.Perk();

                packet.AddDelCost(id);

                Connection.SendData(packet);
            }*/
        }
    }
}