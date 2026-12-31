namespace Supercell.Magic.Servers.Core.Network.Message.Session
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Message.Alliance;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public class GameMatchedAttackState : GameState
    {
        public CapitalLoadingContext CapitalContext { get; set; }
        public LogicLong RaidId { get; set; }
        public LogicLong RevengeId { get; set; }
        public LogicLong LiveReplayId { get; set; }
        public LogicClientAvatar HomeOwnerAvatar { get; set; }
        public int MaintenanceTime { get; set; }
        public bool Ranked { get; set; }
        public bool GameDefenderLocked { get; set; }

        public override void Encode(ByteStream stream)
        {
            base.Encode(stream);
            this.HomeOwnerAvatar.Encode(stream);

            stream.WriteVInt(this.MaintenanceTime);
            stream.WriteBoolean(this.GameDefenderLocked);
            stream.WriteBoolean(this.Ranked);
            stream.WriteLong(this.LiveReplayId);
            stream.WriteBoolean(this.RevengeId != null);
            if (this.RevengeId != null)
                stream.WriteLong(this.RevengeId);
            stream.WriteBoolean(this.CapitalContext != null);
            if (this.CapitalContext != null)
            {
                stream.WriteLong(this.RaidId);
                this.CapitalContext.Encode(stream);
            }
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.HomeOwnerAvatar = new LogicClientAvatar();
            this.HomeOwnerAvatar.Decode(stream);
            this.MaintenanceTime = stream.ReadVInt();
            this.GameDefenderLocked = stream.ReadBoolean();
            this.Ranked = stream.ReadBoolean();
            this.LiveReplayId = stream.ReadLong();
            this.RevengeId = stream.ReadBoolean() ? stream.ReadLong() : null;
            if (stream.ReadBoolean())
            {
                this.RaidId = stream.ReadLong();
                this.CapitalContext = new CapitalLoadingContext();
                this.CapitalContext.Decode(stream);
            }
        }

        public override GameStateType GetGameStateType()
        {
            return GameStateType.MATCHED_ATTACK;
        }
    }
}