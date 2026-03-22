using System;
using Uranium.Game.Enum;
using Uranium.Game.Users;
using Uranium.Messages.Outgoing.GameServer.Character;
using Uranium.Net;
using Uranium.Util;

namespace Uranium.Messages.Incoming.GameServer.Character
{
    internal class Login : PacketIn
    {
        public override void Handle()
        {
            Connection.ServerType = ServerEnum.Game;

            var mpop = XElement.Attribute("mpop")?.Value;
            var login = XElement.Attribute("l")?.Value;
            var password = XElement.Attribute("p")?.Value;
            var language = XElement.Attribute("lang")?.Value; //{ru:"Russian",en:"English",de:"German"}
            var v = XElement.Attribute("v")?.Value;
            var clientVersion = XElement.Attribute("v2")?.Value;
            var ip = XElement.Attribute("v3")?.Value;

            if (XElement.Attribute("open_pssw") == null && false)
            {
                Connection.SendData(new Error().AddCode(ErrorEnum.NoCipher));
                return;
            }

            if (mpop != null)
            {
                var split = mpop.Split(':');
                int id = Convert.ToInt32(split[0]);
                var auth = split[1];


                var user = UserManager.UserGetVK(id);

                if (user == null)
                {
                    Connection.SendData(new Error().AddCode(ErrorEnum.WrongPassword));
                    return;
                }

                if (auth != Security.MD5Hash(Uranium.Configuration["vk:app_id"] + '_' + id + '_' +
                                             Uranium.Configuration["vk:app_secret_key"]))
                {
                    Connection.SendData(new Error().AddCode(ErrorEnum.WrongPassword));
                    return;
                }

                ConnectionManager.BindUserToConnection(Connection, user);

                user.SessionId = Uranium.RandomString(40);

                Connection.SendData(new Ok().AddLogin(user.Login).AddSession(user.SessionId));
                Connection.SendData(new ClientStatus().AddVal(16));
                Connection.SendData(new UpdateVer().AddVer(0));
            }
            else
            {
                var user = UserManager.UserGet(login);

                if (user == null)
                {
                    Connection.SendData(new Error().AddCode(ErrorEnum.WrongPassword));
                    return;
                }

                if (Security.EncodePassword(user.Password, Connection.Key) != password)
                {
                    Connection.SendData(new Error().AddCode(ErrorEnum.WrongPassword));
                    return;
                }

                ConnectionManager.BindUserToConnection(Connection, user);

                user.SessionId = Uranium.RandomString(40);

                Connection.SendData(new Ok().AddLogin(user.Login).AddSession(user.SessionId));
                Connection.SendData(new ClientStatus().AddVal(16));
                Connection.SendData(new UpdateVer().AddVer(0));
            }
        }
    }
}