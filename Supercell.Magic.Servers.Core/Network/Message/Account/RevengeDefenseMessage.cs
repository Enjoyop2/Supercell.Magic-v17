namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>End of one reserved defense. A withdrawal before deployment has no result.</summary>
    public sealed class RevengeDefenseMessage : ServerAccountMessage
    {
        public LogicLong LiveReplayId { get; set; }
        public LogicClientAvatar Defender { get; set; }
        public int RemainingShieldTime { get; set; }
        public int RemainingGuardTime { get; set; }
        public Dictionary<int, int> ProducerTimers { get; } = new();
        public int AttackStartTime { get; set; }
        public byte[] VillageAtAttackStart { get; set; }
        public string LootCartJSON { get; set; }

        public override void Encode(ByteStream stream)
        {
            stream.WriteLong(this.LiveReplayId);
            stream.WriteBoolean(this.Defender != null);
            if (this.Defender == null)
                return;
            this.Defender.Encode(stream);
            stream.WriteVInt(this.RemainingShieldTime);
            stream.WriteVInt(this.RemainingGuardTime);
            stream.WriteVInt(this.ProducerTimers.Count);
            foreach (var timer in this.ProducerTimers)
            {
                stream.WriteVInt(timer.Key);
                stream.WriteVInt(timer.Value);
            }
            if (this.ProducerTimers.Count > 0)
            {
                stream.WriteVInt(this.AttackStartTime);
                stream.WriteBytes(this.VillageAtAttackStart, this.VillageAtAttackStart.Length);
            }
            stream.WriteString(this.LootCartJSON);
        }

        public override void Decode(ByteStream stream)
        {
            this.LiveReplayId = stream.ReadLong();
            if (!stream.ReadBoolean())
                return;
            this.Defender = new LogicClientAvatar();
            this.Defender.Decode(stream);
            this.RemainingShieldTime = stream.ReadVInt();
            this.RemainingGuardTime = stream.ReadVInt();
            for (int i = stream.ReadVInt(); i > 0; i--)
                this.ProducerTimers.Add(stream.ReadVInt(), stream.ReadVInt());
            if (this.ProducerTimers.Count > 0)
            {
                this.AttackStartTime = stream.ReadVInt();
                this.VillageAtAttackStart = stream.ReadBytes(stream.ReadBytesLength(), 900000);
            }
            this.LootCartJSON = stream.ReadString(65536);
        }

        public override ServerMessageType GetMessageType() => ServerMessageType.REVENGE_DEFENSE;
    }
}
