using System;
using Uranium.Game.Enum;

namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class Change : PacketIn
    {
        public override void Handle()
        {
            var param = XElement.Attribute("param")?.Value;
            var txt = XElement.Attribute("txt")?.Value;
            var quest = XElement.Attribute("quest")?.Value;

            if (param == null || txt == null) return;

            switch (param)
            {
                case "gametips_add":
                    Connection.User.Gametips += $"{txt} ";
                    Connection.User.UpdateInDb("Gametips", Connection.User.Gametips);
                    break;
                case "gameflags_del":
                    Connection.User.Gametips = Connection.User.Gametips.Replace($"{txt} ", "");
                    Connection.User.UpdateInDb("Gameflags", Connection.User.Gameflags);
                    break;
                case "god":
                    Connection.User.God = txt == "1";
                    Connection.User.UpdateInDb("God", Connection.User.God);
                    break;
                case "bd":
                    break;
                case "quest":
                    break;
                case "email":
                    break;
                case "pssw":
                    break;
                case "about":
                    Connection.User.About = txt;
                    Connection.User.UpdateInDb("About", Connection.User.About);
                    break;
                case "name":
                    Connection.User.Name = txt;
                    Connection.User.UpdateInDb("Name", Connection.User.Name);
                    break;
                case "city":
                    Connection.User.City = txt;
                    Connection.User.UpdateInDb("City", Connection.User.City);
                    break;
                case "hint":
                    Connection.User.Hint = int.Parse(txt);
                    Connection.User.UpdateInDb("Hint", Connection.User.Hint);
                    break;
                case "plist":
                    Connection.User.Plist = txt;
                    Connection.User.UpdateInDb("Plist", Connection.User.Plist);
                    break;
                case "list":
                    Connection.User.List = txt;
                    Connection.User.UpdateInDb("List", Connection.User.List);
                    break;
                case "clr":
                    Connection.User.ChatColor = Convert.ToInt16(txt);
                    Connection.User.UpdateInDb("ChatColor", Connection.User.ChatColor);
                    break;
                case "noduel":
                    Connection.User.NoDuel = byte.Parse(txt) == 1;
                    Connection.User.UpdateInDb("NoDuel", Connection.User.NoDuel);
                    break;
                case "note":
                    Connection.User.Note = txt;
                    Connection.User.UpdateInDb("Note", Connection.User.Note);
                    break;
            }
        }
    }
}