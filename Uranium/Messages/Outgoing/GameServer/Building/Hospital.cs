using System.Xml.Linq;
using Uranium.Game.Map.Data;

namespace Uranium.Messages.Outgoing.GameServer.Building
{
    internal class Hospital : PacketOut
    {
        public Hospital() : base("HL")
        {
        }
        /*
         * a1
a2
c1
c2
cash
ds
err
go
ok
p1
p2
p3
rd
s1
s2
s3
slt
tm
         */

        public Hospital AddErr(int err)
        {
            XElement.Add(new XAttribute("err", err));

            return this;
        }

        public Hospital AddGo(int go)
        {
            XElement.Add(new XAttribute("go", go));

            return this;
        }

        public Hospital AddOk(int ok)
        {
            XElement.Add(new XAttribute("ok", ok));

            return this;
        }

        public Hospital AddTm(int tm)
        {
            XElement.Add(new XAttribute("tm", tm));

            return this;
        }

        public Hospital AddSlt(int slt)
        {
            XElement.Add(new XAttribute("slt", slt));

            return this;
        }

        public Hospital AddInfo(HospitalData hospitalData, int cash)
        {
            XElement.Add(new XAttribute("ds", hospitalData.Ds));
            XElement.Add(new XAttribute("rd3", hospitalData.rd3));
            XElement.Add(new XAttribute("gcost", string.Join(',', hospitalData.gcost)));
            XElement.Add(new XAttribute("slt", hospitalData.surgeryCost));
            XElement.Add(new XAttribute("cash", cash));
            
            XElement.Add(new XAttribute("p1", hospitalData.p1));
            XElement.Add(new XAttribute("p2", hospitalData.p2));
            XElement.Add(new XAttribute("p3", hospitalData.p3));
            
            /*
            XElement.Add(new XAttribute("s1", 2));
            XElement.Add(new XAttribute("s2", 4));
            XElement.Add(new XAttribute("s3", 6));
            */

            return this;
        }
    }
}