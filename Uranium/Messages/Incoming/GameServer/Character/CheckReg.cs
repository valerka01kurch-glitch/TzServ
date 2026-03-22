using Uranium.Game.Enum;
using Uranium.Messages.Outgoing.GameServer.Character;

namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class CheckReg : PacketIn
    {
        public override void Handle()
        {
            var param = XElement.Attribute("param")?.Value;
            var value = XElement.Attribute("value")?.Value;

            if (param == null || value == null) return;

            switch (param)
            {
                case "bday":
                    var question = (int) char.GetNumericValue(value[0]);
                    var answer = value.Substring(1);
                    if (question < 1 || question > 8)
                    {
                        Connection.SendData(new Outgoing.GameServer.Character.CheckReg().AddCode(CheckRegEnum.Error));
                        return;
                    }
                    else if (answer.Length < 3 || answer.Length > 24)
                    {
                        Connection.SendData(new Outgoing.GameServer.Character.CheckReg().AddCode(CheckRegEnum.Error));
                        return;
                    }

                    Connection.User.Bday = value;
                    Connection.User.UpdateInDb("Bday", Connection.User.Bday);

                    Connection.SendData(new MyParam().AddBdaysetted(Connection.User));
                    Connection.SendData(new Outgoing.GameServer.Character.CheckReg().AddCode(CheckRegEnum.Success));

                    break;
            }
        }
    }
}