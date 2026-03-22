using System;
using System.Collections.Generic;
using System.Text;
using Uranium.Database;
using Uranium.Game;
using Uranium.Messages;
using Uranium.Net;
using Uranium.Util;
using Serilog;
using Uranium.Messages.Outgoing.ChatServer;


namespace Uranium.Game.Clans

{
    public class ClanSystem
    {
        public string namez { get; set; }
        public string leader { get; set; }
        public string list  { get; set; }
        public string ustav { get; set; }
        public int volume { get; set; }
        public int Id { get; set; }
        //public string rules { get; set; }
        //public string clanLvl { get; set; }
        //public string upPrice { get; set; }
        //public string discount { get; set; }
        //public string treas { get; set; }
        //public string aln_offers { get; set; }

    }
}
