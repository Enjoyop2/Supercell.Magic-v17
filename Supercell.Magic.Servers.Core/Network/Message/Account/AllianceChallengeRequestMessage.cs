namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class AllianceChallengeRequestMessage : ServerAccountMessage
    {
        public LogicLong MemberId { get; set; }
        public string Message { get; set; }
        // A withdrawal carries only the posting member, without a snapshot.
        public byte[] HomeJSON { get; set; }
        public bool WarLayout { get; set; }
        public LogicData BattleModifier { get; set; }
        // 1 is the Builder Base. HomeJSON is a BuilderBaseChallengeSnapshot then.
        public int VillageType { get; set; }

        public override void Encode(ByteStream stream)
        {
            stream.WriteLong(this.MemberId);
            stream.WriteBoolean(this.HomeJSON != null);
            if (this.HomeJSON == null)
                return;
            stream.WriteString(this.Message);
            stream.WriteBytes(this.HomeJSON, this.HomeJSON.Length);
            stream.WriteBoolean(this.WarLayout);
            ByteStreamHelper.WriteDataReference(stream, this.BattleModifier);
            stream.WriteVInt(this.VillageType);
        }

        public override void Decode(ByteStream stream)
        {
            this.MemberId = stream.ReadLong();
            if (!stream.ReadBoolean())
                return;
            this.Message = stream.ReadString(900000);
            this.HomeJSON = stream.ReadBytes(stream.ReadBytesLength(), 900000);
            this.WarLayout = stream.ReadBoolean();
            this.BattleModifier = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
            this.VillageType = stream.ReadVInt();
        }

        public override ServerMessageType GetMessageType()
        {
            return ServerMessageType.ALLIANCE_CHALLENGE_REQUEST;
        }
    }
}