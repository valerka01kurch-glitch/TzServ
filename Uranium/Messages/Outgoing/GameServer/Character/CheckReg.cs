using System.Xml.Linq;
using Uranium.Game.Enum;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class CheckReg : PacketOut
    {
        public CheckReg() : base("CHECK_REG")
        {
        }

        public CheckReg AddCode(CheckRegEnum code)
        {
            XElement.Add(new XAttribute("code", (int) code));

            return this;
        }
    }
}