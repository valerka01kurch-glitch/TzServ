namespace Uranium.Messages.Incoming.GameServer.PDA
{
    internal class Pservice : PacketIn
    {
        public override void Handle()
        {
            var priceList = XElement.Attribute("price_list")?.Value;
            var getQuest = XElement.Attribute("getQuest")?.Value;
            var a = XElement.Attribute("a")?.Value;

            if (priceList == "1")
            {
                Connection.SendData(new Outgoing.GameServer.PDA.Pservice().AddPriceList(""));
            }
            else if (getQuest == "1")
            {
            }
            else
            {
                switch (int.Parse(a))
                {
                    case 0:
                        break;
                    case 2:
                        break;
                    case 4:
                        break;
                    case 5:
                        break;
                }
            }
        }
    }
}