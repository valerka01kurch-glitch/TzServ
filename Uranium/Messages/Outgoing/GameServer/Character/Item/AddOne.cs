using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.Character.Item
{
    internal class AddOne : PacketOut
    {
        public AddOne() : base("ADD_ONE")
        {
        }

        public AddOne AddItem(Game.Items.Item userItem)
        {
            XElement.Add(userItem.XElement);

            return this;
        }
    }
}