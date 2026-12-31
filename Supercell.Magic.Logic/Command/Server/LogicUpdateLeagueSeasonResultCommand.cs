namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicUpdateLeagueSeasonResultCommand : LogicServerCommand
    {
        private int m_leagueChangeReason;
        private bool m_value40;
        private int m_leagueTier;
        private long m_leagueSeasonId;
        private LogicLong m_previousGroupId;
        private long m_leaguePreviousSeasonId;
        private int m_score;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_leagueChangeReason = stream.ReadVInt();
            this.m_value40 = stream.ReadBoolean();
            this.m_leagueTier = stream.ReadVInt();
            this.m_leagueSeasonId = stream.ReadVLong();
            this.m_previousGroupId = stream.ReadBoolean() ? stream.ReadLong() : null;
            this.m_leaguePreviousSeasonId = stream.ReadVLong();
            this.m_score = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_leagueChangeReason);
            encoder.WriteBoolean(this.m_value40);
            encoder.WriteVInt(this.m_leagueTier);
            encoder.WriteVLong(this.m_leagueSeasonId);
            encoder.WriteBoolean(this.m_previousGroupId != null);
            if (this.m_previousGroupId != null)
                encoder.WriteLong(this.m_previousGroupId);
            encoder.WriteVLong(this.m_leaguePreviousSeasonId);
            encoder.WriteVInt(this.m_score);
        }

        public override int Execute(LogicLevel level)
        {
            if (level == null)
                return -1;
            if (level.GetState() != 1)
                return -6;

            LogicClientAvatar avatar = level.GetPlayerAvatar();
            if (avatar == null)
                return -2;

            int previousTier = avatar.GetLeagueTier();
            // Use the current tier.
            LogicDataTable tiers = LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER);
            if (tiers == null || (uint) previousTier >= tiers.GetItemCount() || tiers.GetItemAt(previousTier) is not LogicLeagueTierData tier)
                return -3;
            if (this.m_leagueTier > previousTier && !tier.GetPromoteEnabled())
                return -4;
            if (this.m_leagueTier < previousTier && !tier.GetDemoteEnabled())
                return -5;

            int lastTier = tiers.GetItemCount() - 1;
            avatar.SetLeagueTier(this.m_leagueTier);
            if (this.m_leagueTier > avatar.GetBestReachedLeagueTier())
                avatar.SetBestReachedLeagueTier(this.m_leagueTier);
            if (avatar.GetLeagueSeasonId() > 0)
                avatar.SetLeaguePreviousSeasonId(avatar.GetLeagueSeasonId());
            if (this.m_leaguePreviousSeasonId > 0)
                avatar.SetLeaguePreviousSeasonId(this.m_leaguePreviousSeasonId);
            if (this.m_previousGroupId != null)
                avatar.SetPreviousGroupId(this.m_previousGroupId.Clone());
            if (!avatar.GetVariableFlag(64) || this.m_leagueTier == lastTier)
                avatar.SetLeagueSignUp(0);

            avatar.SetLeagueSeasonId(this.m_leagueSeasonId);
            avatar.SetLeagueGroupId(null);
            avatar.SetAttackWinCount(0);
            avatar.SetAttackLoseCount(0);
            avatar.SetDefenseWinCount(0);
            avatar.SetDefenseLoseCount(0);

            int previousScore = avatar.GetScore();
            avatar.SetScore(this.m_score);
            avatar.SetVariableFlag(32, true);
            avatar.SetLeagueChangeReason(this.m_leagueChangeReason);
            if (this.m_leagueTier == lastTier)
                avatar.SetVariableFlag(128, false);

            avatar.GetChangeListener()?.LeagueSeasonResultReceived(this.m_leagueTier, this.m_value40);
            avatar.GetChangeListener()?.ScoreChanged(avatar.GetAllianceId(), avatar.GetScore() - previousScore, 0, true,
                                                     avatar.GetLeagueTier(), 0, 0, false, level.GetState());
            level.GetGameListener().LeagueSeasonTierChanged(previousTier, this.m_leagueTier);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_LEAGUE_SEASON_RESULT;
        }
    }
}
