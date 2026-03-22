using Uranium.Game.Enum;

namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class Siluet : PacketIn
    {
        public override void Handle()
        {
            var slt = XElement.Attribute("slt")?.Value;
            var man = XElement.Attribute("man")?.Value;
            var set = XElement.Attribute("set")?.Value;

            if (slt == "1")
                if ((man == "0" || man == "1") && !string.IsNullOrEmpty(set))
                {
                    Connection.User.Siluet = set;

                    Connection.User.UpdateInDb("Siluet", Connection.User.Siluet);

                    Connection.SendData(new Outgoing.GameServer.Character.Siluet().AddCode(SiluetEnum.Success));
                }
                else
                {
                    Connection.SendData(new Outgoing.GameServer.Character.Siluet().AddCode(SiluetEnum.Error));
                }
        }
    }
}