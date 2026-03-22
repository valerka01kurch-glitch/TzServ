using System.Xml.Linq;
using Uranium.Game.Battles;
using Uranium.Game.Users;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class MyParam : PacketOut
    {
        public MyParam() : base("MYPARAM")
        {
        }

        public MyParam AddUser(User user)
        {
            user.FillXElement(XElement, true);

            return this;
        }

        public MyParam AddPro(User user)
        {
            XElement.Add(new XAttribute("pro", user.Pro));
            XElement.Add(new XAttribute("uniquest", user.UniQuest));
            XElement.Add(new XAttribute("propwr", user.ProPwr));
            XElement.Add(new XAttribute("maxpropwr", 1));

            return this;
        }

        public MyParam AddFls(User user)
        {
            XElement.Add(new XAttribute("fls", user.Fls));

            return this;
        }

        public MyParam AddBdaysetted(User user)
        {
            XElement.Add(new XAttribute("bdayseted", user.Bday != string.Empty));

            return this;
        }

        public MyParam AddBattle(BattleUser battleUser)
        {
            XElement.Add(new XAttribute("OD", battleUser.OD));
            XElement.Add(new XAttribute("walkLimit", battleUser.WalkLimit));
            XElement.Add(new XAttribute("healhpleft", battleUser.HealHPLeft));
            XElement.Add(new XAttribute("gc", "2:8:8;3:1:1;4:5:5;6:1:1;7:1:1;9:1:1;"));

            return this;
        }

        public MyParam AddLocTime(long userLocTime, bool b, bool noUndress)
        {
            XElement.Add(new XAttribute("loc_time", userLocTime));
            XElement.Add(new XAttribute("b", b ? 1 : 0));
            XElement.Add(new XAttribute("noUndress", noUndress ? 1 : 0));

            return this;
        }
    }
}