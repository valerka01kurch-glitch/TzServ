using System.Text;
using System.Xml.Linq;
using Uranium.Game.Users;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class Skills : PacketOut
    {
        public Skills() : base("SKILLS")
        {
        }

        public Skills AddS(User user)
        {
            var a = new StringBuilder();

            foreach (var skill in user.Skills)
            {
                a.Append(skill); //skill
                a.Append(',');
                a.Append(0); //profFactor
                a.Append(',');
                a.Append(skill); //total  maximum
                a.Append(';');

                int q = skill - (skill + 0);
            }

            XElement.Add(new XAttribute("s", a));

            return this;
        }
    }
}