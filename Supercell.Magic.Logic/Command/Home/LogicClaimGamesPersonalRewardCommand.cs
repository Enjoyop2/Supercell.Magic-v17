namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicClaimGamesPersonalRewardCommand : LogicCommand
    {
        private int m_threshold;
        private int m_index;
        private bool m_alternate;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_threshold = stream.ReadInt();
            this.m_index = stream.ReadInt();
            this.m_alternate = stream.ReadBoolean();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_threshold);
            encoder.WriteInt(this.m_index);
            encoder.WriteBoolean(this.m_alternate);
        }

        public override int Execute(LogicLevel level)
        {
            LogicAllianceGamesManager allianceGamesManager = level.GetAllianceGamesManager();

            if (!allianceGamesManager.HasEarnedPersonalReward())
            {
                return -1;
            }

            if (!allianceGamesManager.CheckCanClaimPersonalReward(this.m_threshold, this.m_index, this.m_alternate))
            {
                return -2;
            }

            return allianceGamesManager.ClaimPersonalReward(this.m_threshold, this.m_index, this.m_alternate) ? 0 : -3;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.CLAIM_GAMES_PERSONAL_REWARD;
        }
    }
}
