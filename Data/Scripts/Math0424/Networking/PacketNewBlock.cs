using ProtoBuf;
using VRage.Game;

namespace SurvivalMirror
{
    [ProtoContract]
    class PacketNewBlock : MyEasyNetworkManager.IPacket
    {

        [ProtoMember(1)]
        public MyObjectBuilder_CubeBlock Block { get; private set; }

        [ProtoMember(2)]
        public long GridId { get; private set; }

        public PacketNewBlock() { }

        public PacketNewBlock(long gridId, MyObjectBuilder_CubeBlock block)
        {
            this.GridId = gridId;
            this.Block = block;
        }

        public int GetId()
        {
            return 1;
        }

    }
}
