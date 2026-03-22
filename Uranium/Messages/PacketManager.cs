using System;
using System.Collections.Generic;
using Serilog;
using Uranium.Game.Enum;
using Uranium.Messages.Incoming.ChatServer;
using Uranium.Messages.Incoming.GameServer;
using Uranium.Messages.Incoming.GameServer.Battle;
using Uranium.Messages.Incoming.GameServer.Building;
using Uranium.Messages.Incoming.GameServer.Building.Arena;
using Uranium.Messages.Incoming.GameServer.Character;
using Uranium.Messages.Incoming.GameServer.Character.Item;
using Uranium.Messages.Incoming.GameServer.Character.Money;
using Uranium.Messages.Incoming.GameServer.Map;
using Uranium.Messages.Incoming.GameServer.PDA;
using Uranium.Messages.Incoming.MainServer;
using Uranium.Net;
using Action = Uranium.Messages.Incoming.GameServer.Character.Action;
using Drop = Uranium.Messages.Incoming.GameServer.Character.Item.Drop;
using Insert = Uranium.Messages.Incoming.GameServer.Character.Item.Insert;
using Join = Uranium.Messages.Incoming.GameServer.Character.Item.Join;
using Post = Uranium.Messages.Incoming.GameServer.Building.Post;
using Split = Uranium.Messages.Incoming.GameServer.Character.Item.Split;
using TakeOff = Uranium.Messages.Incoming.GameServer.Character.Item.TakeOff;
using TakeOn = Uranium.Messages.Incoming.GameServer.Character.Item.TakeOn;
using ToSection = Uranium.Messages.Incoming.GameServer.Character.Item.ToSection;
using Unload = Uranium.Messages.Incoming.GameServer.Character.Item.Unload;

namespace Uranium.Messages
{
    public static class PacketManager
    {
        private static Dictionary<string, Type> _chatRequestHandlers;
        private static Dictionary<string, Type> _gameRequestHandlers;
        private static Dictionary<string, Type> _mainRequestHandlers;

        public static void Initialize()
        {
            DateTime taskStarted = DateTime.Now;

            _mainRequestHandlers = new Dictionary<string, Type>
            {
                {"LIST", typeof(List)},
                {"CHAT", typeof(Chat)},
                {"LOGIN", typeof(Login)}
            };

            _chatRequestHandlers = new Dictionary<string, Type>
            {
                {"CHAT", typeof(Chat)},
                {"POST", typeof(Incoming.ChatServer.Post)},
                {"N", typeof(N)}
            };

            _gameRequestHandlers = new Dictionary<string, Type>
            {
                {"CHAT", typeof(Chat)},
                {"N", typeof(N)},
                {"GETME", typeof(GetMe)},
                {"GOLOC", typeof(GoLoc)},
                {"GOBLD", typeof(GoBld)},
                {"GOROOM", typeof(GoRoom)},
                {"MMP", typeof(Mmp)},
                {"CHANGE", typeof(Change)},
                {"CHECK_REG", typeof(CheckReg)},
                {"SKILL", typeof(Skill)},
                {"ACTION", typeof(Action)},
                {"REP", typeof(Rep)},
                {"TRANSFER", typeof(Transfer)},
                {"EX", typeof(Ex)},
                {"ED_TASK", typeof(EdTask)},
                {"RESET_CHIPS", typeof(ResetChips)},
                {"BGD", typeof(Bgd)},
                {"REFERAL", typeof(Referal)},
                {"BG", typeof(Bg)},
                {"PERK", typeof(Perk)},
                {"BUYPERKS", typeof(BuyPerks)},
                {"QUEST", typeof(Quest)},
                {"BIGMAP", typeof(BigMap)},
                {"TO_SECTION", typeof(ToSection)},
                {"TAKE_ON", typeof(TakeOn)},
                {"TAKE_OFF", typeof(TakeOff)},
                {"RECEIPT", typeof(Receipt)},
                {"STATUS", typeof(Status)},
                {"PSERVICE", typeof(Pservice)},
                {"ACCEPT_LICENSE", typeof(AcceptLicense)},
                {"GETINFO", typeof(GetInfo)},
                {"SILUET", typeof(Siluet)},
                {"TUTORIAL", typeof(Tutorial)},
                {"SPLIT", typeof(Split)},
                {"JOIN", typeof(Join)},
                {"DROP", typeof(Drop)},
                {"IN", typeof(Insert)},
                {"UN", typeof(Unload)},
                {"KICKASS", typeof(Kickass)},
                {"TELEPORT", typeof(Teleport)},
                {"BSTART", typeof(Bstart)},
                {"BEND", typeof(Bend)},
                {"PICKUP", typeof(Pickup)},
                {"BPET", typeof(Bpet)},
                {"FIRE", typeof(Fire)},
                {"BGO", typeof(Bgo)},
                {"RUN", typeof(Run)},
                {"BLOCK", typeof(Block)},
                {"NOP", typeof(Nop)},
                {"ESC", typeof(Esc)},
                {"GETALL", typeof(GetAll)},
                {"TURN", typeof(Turn)},
                {"RUPOR", typeof(Rupor)},

                //arena
                {"GETCHALLENGES", typeof(GetChallenges)},
                {"FIND", typeof(Find)},
                {"AR", typeof(Arsenal)},
                {"SH", typeof(Shop)},
                {"BK", typeof(Bank)},
                {"HL", typeof(Hospital)},
                {"MR", typeof(CityHall)},
                {"OF", typeof(Office)},
                {"PT", typeof(Post)},
                {"LB", typeof(Lab)},
                {"PR", typeof(Portal)},
                {"FC", typeof(Factory)},
                {"MN", typeof(Mine)},
                {"PB", typeof(Pub)},
                {"HD", typeof(Mine2)},
                {"UNI", typeof(University)},
                {"GH", typeof(Greenhouse)},
                {"RF", typeof(Refinery)},
                {"MI", typeof(Military)},
                {"FP", typeof(PublicPlant)},
                {"SB", typeof(RatingShop)},
                {"PH", typeof(Pharmancy)},
                {"CS", typeof(Casino)},
                {"NOF", typeof(OfficeCenter)},
                {"TPK", typeof(TPK)},

                {"GETH", typeof(GetH)},
                {"GETMYBATTLE", typeof(GetMyBattle)}
            };


            Log.Information("[{0}] Loaded in {1}", "MSG", DateTime.Now - taskStarted);
        }


        public static Type GetPacketHandler(string packet, ServerEnum serverType)
        {
            switch (serverType)
            {
                case ServerEnum.Main:
                    return _mainRequestHandlers.ContainsKey(packet)
                        ? _mainRequestHandlers[packet]
                        : null;
                case ServerEnum.Game:
                    return _gameRequestHandlers.ContainsKey(packet)
                        ? _gameRequestHandlers[packet]
                        : null;
                case ServerEnum.Chat:
                    return _chatRequestHandlers.ContainsKey(packet)
                        ? _chatRequestHandlers[packet]
                        : null;
                default:
                    return null;
            }
        }
    }
}