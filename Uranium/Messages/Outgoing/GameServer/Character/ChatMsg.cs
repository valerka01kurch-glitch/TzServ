using System.Xml.Linq;
using Uranium.Game.Enum;

namespace Uranium.Messages.Outgoing.GameServer.Character
{
    internal class ChatMsg : PacketOut
    {
        public ChatMsg() : base("CHAT_MSG")
        {
        }

        public ChatMsg AddFrom(string from)
        {
            XElement.Add(new XAttribute("from", from));

            return this;
        }

        public ChatMsg AddText(string text)
        {
            XElement.Add(new XAttribute("text", text));

            return this;
        }

        public ChatMsg AddColor(ChatColorEnum color)
        {
            XElement.Add(new XAttribute("color", (short) color));

            return this;
        }

        public ChatMsg AddHtml(string html)
        {
            XElement.Add(new XAttribute("html", html));

            return this;
        }
    }
}