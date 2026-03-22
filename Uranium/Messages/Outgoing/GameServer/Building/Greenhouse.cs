using System;
using System.Collections.Generic;
using System.Linq;
using System.Xml.Linq;
using Uranium.Game.Items;
using Uranium.Messages.Incoming.MainServer;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Greenhouse : PacketOut
    {
        public Greenhouse() : base("GH")
        {
        }

        public Greenhouse AddSouvenir(string souvenir, List<Item> items)
        {
            XElement.Add(new XAttribute("souvenir", souvenir));

            foreach (var item in items)
            {
                XElement.Add(item.XElement);
            }
            return this;
        }

        public Greenhouse AddCode(int code)
        {
            XElement.Add(new XAttribute("code", code));
            
            return this;
        }
    }
}