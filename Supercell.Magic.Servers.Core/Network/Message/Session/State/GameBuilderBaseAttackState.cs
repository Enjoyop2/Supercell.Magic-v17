namespace Supercell.Magic.Servers.Core.Network.Message.Session
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    /// <summary>Home receives one frozen defender for the entire attack, including the second stage.</summary>
    public sealed class GameBuilderBaseAttackState : GameState
    {
        public long BattleId { get; set; }
        public LogicClientAvatar HomeOwnerAvatar { get; set; }

        // Set for a friendly attack on a village posted in the clan chat. It changes neither player.
        public LogicLong ChallengeStreamId { get; set; }
        public LogicLong ChallengeAllianceId { get; set; }
        public LogicLong ChallengeAttemptId { get; set; }

        public override GameStateType GetGameStateType() => GameStateType.BUILDER_BASE_ATTACK;

        public override void Encode(ByteStream stream)
        {
            base.Encode(stream);
            stream.WriteLongLong(this.BattleId);
            this.HomeOwnerAvatar.Encode(stream);
            stream.WriteBoolean(this.ChallengeStreamId != null);
            if (this.ChallengeStreamId != null)
            {
                stream.WriteLong(this.ChallengeStreamId);
                stream.WriteLong(this.ChallengeAllianceId);
                stream.WriteLong(this.ChallengeAttemptId);
            }
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.BattleId = stream.ReadLongLong();
            this.HomeOwnerAvatar = new LogicClientAvatar();
            this.HomeOwnerAvatar.Decode(stream);
            if (stream.ReadBoolean())
            {
                this.ChallengeStreamId = stream.ReadLong();
                this.ChallengeAllianceId = stream.ReadLong();
                this.ChallengeAttemptId = stream.ReadLong();
            }
        }
    }
}
