using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Security;
using System.Xml.Linq;
using Uranium.Game.Battles;
using Uranium.Game.Items;
using Uranium.Messages.Incoming.MainServer;

namespace Uranium.Messages.Outgoing.GameServer.Battle
{
    public class Action : PacketOut
    {
        public Action() : base("a")
        {
        }

        public Action AddSf(int sf)
        {
            XElement.Add(new XAttribute("sf", sf));

            return this;
        }

        public Action DirectUserTo(int direct)
        {
            XElement.Add(new XAttribute("t", 1));
            XElement.Add(new XAttribute("direct", direct));

            return this;
        }

        public Action GoUserTo()
        {
            XElement.Add(new XAttribute("t", 2));

            return this;
        }

        public Action GetWeapon(int type, string c)
        {
            XElement.Add(new XAttribute("t", 3));
            XElement.Add(new XAttribute("type", type));
            XElement.Add(new XAttribute("c", c)); //ammo

            return this;
        }

        public Action HideWeapon()
        {
            XElement.Add(new XAttribute("t", 4));

            return this;
        }

        public Action AddFire(FireType type, Point point, Dictionary<BattleUser, BattleDamage> damagedUsers,
            string map = "") //bact
        {
            XElement.Add(new XAttribute("t", 5));

            XElement.Add(new XAttribute("type", (int) type));

            if (map != "")
                XElement.Add(new XAttribute("map", map));

            XElement.Add(new XAttribute("xy", point.X + "," + point.Y));

            XElement.Add(new XAttribute("login", string.Join(',', damagedUsers.Keys.Select(user => user.Login))));

            XElement.Add(new XAttribute("HP",
                string.Join(',',
                    damagedUsers.Values.Select(itemDamage => itemDamage.Crit + ":" + itemDamage.Damage))));
/*
            XElement.Add(new XAttribute("p", ""));
            XElement.Add(new XAttribute("b", ""));
            XElement.Add(new XAttribute("txt", "Сила божия"));
            XElement.Add(new XAttribute("tb", ""));
*/
            return this;
        }

        public Action SitDown(int run)
        {
            XElement.Add(new XAttribute("t", 6));
            XElement.Add(new XAttribute("run", run));

            return this;
        }

        public Action UserDie(string login = "")
        {
            XElement.Add(new XAttribute("t", 7));
            if (login != "")
                XElement.Add(new XAttribute("login", login));

            return this;
        }

        public Action AddPickUp(string login)
        {
            XElement.Add(new XAttribute("t", 8));
            XElement.Add(new XAttribute("login", login));

            return this;
        }

        public Action UserHide(bool b)
        {
            XElement.Add(new XAttribute("t", 9));
            if (b)
            {
                XElement.Add(new XAttribute("b", 1));
            }

            return this;
        }

        public Action UserDublicate() // WORM
        {
            XElement.Add(new XAttribute("t", 10));

            return this;
        }

        public Action UserDelivery() //WORM
        {
            XElement.Add(new XAttribute("t", 11));

            return this;
        }

        public Action UserPoisoning()
        {
            XElement.Add(new XAttribute("t", 12));
            XElement.Add(new XAttribute("HP", "1:2:3"));

            return this;
        }

        public Action UserTeleport(int x, int y)
        {
            XElement.Add(new XAttribute("t", 13));
            XElement.Add(new XAttribute("xy", x + "," + y));

            return this;
        }

        public Action UserStels(int bst)
        {
            XElement.Add(new XAttribute("t", 14));
            XElement.Add(new XAttribute("bst", bst));

            return this;
        }

        public Action UserSay(string txt)
        {
            XElement.Add(new XAttribute("t", 15));
            XElement.Add(new XAttribute("txt", txt));

            return this;
        }

        public Action UserTakeon()
        {
            XElement.Add(new XAttribute("t", 16));

            return this;
        }

        public Action UserOpenPortal()
        {
            XElement.Add(new XAttribute("t", 17));

            return this;
        }

        public Action UserJump()
        {
            XElement.Add(new XAttribute("t", 18));

            return this;
        }

        public Action UserRank()
        {
            XElement.Add(new XAttribute("t", 19));

            return this;
        }

        public Action UserReputation()
        {
            XElement.Add(new XAttribute("t", 21));

            return this;
        }

        public Action UserSay()
        {
            XElement.Add(new XAttribute("t", 22));

            return this;
        }

        public Action AddTest(int t)
        {
            XElement.Add(new XAttribute("t", t));

            return this;
        }
    }
}