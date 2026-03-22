using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class UpdateVer : PacketOut
    {
        public UpdateVer() : base("UPDATE_VER")
        {
        }

        public UpdateVer AddVer(int ver)
        {
            XElement.Add(new XAttribute("ver", ver));

            return this;
        }
    }
}