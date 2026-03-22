using System.Xml.Linq;

namespace Uranium.Messages.Outgoing.GameServer.PDA
{
    internal class Receipt : PacketOut
    {
        public Receipt() : base("RECEIPT")
        {
        }

        public Receipt AddList(string date)
        {
            XElement.Add(new XAttribute("list", 1));
            XElement.Add(new XAttribute("date", date));

            return this;
        }

        public Receipt AddInfo(int receiptId, string date)
        {
            XElement.Add(new XAttribute("info", receiptId));
            XElement.Add(new XAttribute("date", date));

            return this;
        }

        /*
            case "0":
               _loc3_ = _global.LANG.cr_item_create;
               break;
            case "1":
               _loc3_ = _global.LANG.cr_item_create_err1;
               break;
            case "2":
               _loc3_ = _global.LANG.cr_item_create_err2;
               break;
            case "3":
               _loc3_ = _global.LANG.cr_item_create_err3;
               break;
            case "4":
               _loc3_ = _global.LANG.cr_item_create_err4;
               break;
            case "5":
               _loc3_ = _global.LANG.cr_item_create_err5 + _loc4_.attributes.cooldown + " сек.";
         */
        public Receipt AddUse(int code, int cooldown = 0)
        {
            XElement.Add(new XAttribute("info", 1));
            XElement.Add(new XAttribute("code", code));
            if (code == 5)
                XElement.Add(new XAttribute("cooldown", cooldown));

            return this;
        }

        /*
            case "0": _global.LANG.cr_receipt_read;
            case "2": _global.LANG.cr_receipt_read_err2;
            case "3": _global.LANG.cr_receipt_read_err3;
            case "1": _global.LANG.cr_receipt_read_err;
         */
        public Receipt AddRead(int code)
        {
            XElement.Add(new XAttribute("read", 1));
            XElement.Add(new XAttribute("code", code));

            return this;
        }
    }
}