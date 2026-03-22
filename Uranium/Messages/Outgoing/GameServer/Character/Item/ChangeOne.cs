namespace Uranium.Messages.Outgoing.GameServer.Character.Item
{
    internal class ChangeOne : PacketOut
    {
        public ChangeOne() : base("CHANGE_ONE")
        {
        }

        public ChangeOne AddItem(Game.Items.Item userItem)
        {
            XElement.Add(userItem.XElement);

            return this;
        }
    }
}