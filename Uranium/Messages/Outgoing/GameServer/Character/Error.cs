using System.Xml.Linq;
using Uranium.Game.Enum;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Error : PacketOut
    {
        public Error() : base("ERROR")
        {
        }

        public Error AddCode(ErrorEnum code)
        {
            XElement.Add(new XAttribute("code", (int) code));

            return this;
        }

        public Error AddText(string text)
        {
            XElement.Add(new XAttribute("text", text));

            return this;
        }
    }
}