using System.Xml.Linq;
using Uranium.Game.Enum;

namespace Uranium.Messages.Outgoing.GameServer.Map
{
    internal class ErrGo : PacketOut
    {
        public ErrGo() : base("ERRGO")
        {
        }

        public ErrGo AddCode(ErrGoEnum code)
        {
            XElement.Add(new XAttribute("code", (int) code));

            return this;
        }

        public ErrGo AddTime(int t1)
        {
            XElement.Add(new XAttribute("t1", t1));

            return this;
        }
    }
}