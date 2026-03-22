using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class EdTask : PacketOut
    {
        public EdTask() : base("ED_TASK")
        {
        }

        public EdTask AddCd(int cd)
        {
            XElement.Add(new XAttribute("cd", cd));

            return this;
        }
    }
}