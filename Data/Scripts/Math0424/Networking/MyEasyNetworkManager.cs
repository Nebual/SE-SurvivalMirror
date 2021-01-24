using ProtoBuf;
using Sandbox.ModAPI;
using System;
using System.Collections.Generic;
using VRage.Game;
using VRage.Game.ModAPI;
using VRage.Utils;

namespace SurvivalMirror
{
    public class MyEasyNetworkManager
    {

        private readonly ushort CommsId;
        private List<IMyPlayer> tempPlayers = null;
        public Action<int, ulong, byte[], bool> OnRecievedPacket;

        public MyEasyNetworkManager(ushort CommsId)
        {
            this.CommsId = CommsId;
        }

        public void Register()
        {
            MyAPIGateway.Multiplayer.RegisterSecureMessageHandler(CommsId, RecivedPacket);
        }

        public void UnRegister()
        {
            MyAPIGateway.Multiplayer.UnregisterSecureMessageHandler(CommsId, RecivedPacket);
        }

        public void TransmitToServer(IPacket data, bool SendToAllPlayers = true, bool SendToSender = false)
        {
            PacketBase packet = new PacketBase(data.GetId(), SendToAllPlayers, SendToSender);
            packet.Wrap(data);
            MyAPIGateway.Multiplayer.SendMessageToServer(CommsId, MyAPIGateway.Utilities.SerializeToBinary(packet));
        }

        private void RecivedPacket(ushort handler, byte[] raw, ulong id, bool isFromServer)
        {
            try
            {
                PacketBase packet = MyAPIGateway.Utilities.SerializeFromBinary<PacketBase>(raw);

                if (packet.SendToAllPlayers && MyAPIGateway.Session.IsServer)
                {
                    TransmitPacketToAllPlayers(id, packet);
                }

                if ((!isFromServer && MyAPIGateway.Session.IsServer) || 
                    (isFromServer && (!MyAPIGateway.Session.IsServer || packet.SendToSender)))
                {
                    OnRecievedPacket?.Invoke(packet.Id, id, packet.Data, isFromServer);
                }

            }
            catch (Exception e)
            {
                MyLog.Default.WriteLineAndConsole($"{e.Message}\n{e.StackTrace}");

                if (MyAPIGateway.Session?.Player != null)
                    MyAPIGateway.Utilities.ShowNotification($"[ERROR: {GetType().FullName}: {e.Message} | Send SpaceEngineers.Log to mod author]", 10000, MyFontEnum.Red);
            }
        }

        private void TransmitPacketToAllPlayers(ulong sender, PacketBase packet)
        {
            if (tempPlayers == null)
                tempPlayers = new List<IMyPlayer>(MyAPIGateway.Session.SessionSettings.MaxPlayers);
            else
                tempPlayers.Clear();

            MyAPIGateway.Players.GetPlayers(tempPlayers);

            foreach (var p in tempPlayers)
            {
                if (p.IsBot || p.SteamUserId == MyAPIGateway.Multiplayer.ServerId || (!packet.SendToSender && p.SteamUserId == sender))
                    continue;

                MyAPIGateway.Multiplayer.SendMessageTo(CommsId, MyAPIGateway.Utilities.SerializeToBinary(packet), p.SteamUserId);
            }
        }

        [ProtoContract]
        private class PacketBase
        {
            [ProtoMember(1)]
            public readonly int Id;
            [ProtoMember(2)]
            public readonly bool SendToAllPlayers;
            [ProtoMember(3)]
            public readonly bool SendToSender;

            [ProtoMember(4)]
            public byte[] Data;

            public PacketBase() { }

            public PacketBase(int Id, bool SendToAllPlayers, bool SendToSender)
            {
                this.Id = Id;
                this.SendToAllPlayers = SendToAllPlayers;
                this.SendToSender = SendToSender;
            }

            public void Wrap(object data)
            {
                Data = MyAPIGateway.Utilities.SerializeToBinary(data);
            }

        }

        public interface IPacket 
        {
            int GetId();
        }

    }
}
