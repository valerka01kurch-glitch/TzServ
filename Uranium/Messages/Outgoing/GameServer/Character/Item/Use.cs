namespace Uranium.Messages.Outgoing.GameServer.Character.Item
{
    internal class Use : PacketOut
    {
        public Use() : base("USE")
        {
        }

        public Use AddItem(Game.Items.Item userItem)
        {
            XElement.Add(userItem.XElement);

            return this;
        }
    }
}