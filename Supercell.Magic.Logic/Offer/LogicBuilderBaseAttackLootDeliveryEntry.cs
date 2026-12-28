namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>The loot and the star bonus of a Builder Base attack. The trophies choose the league that pays.</summary>
    public sealed class LogicBuilderBaseAttackLootDeliveryEntry : LogicDeliveryEntry
    {
        private int m_trophies;
        private int m_stars;

        public LogicBuilderBaseAttackLootDeliveryEntry() : base(6)
        {
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_stars);
            encoder.WriteVInt(this.m_trophies);
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_stars = stream.ReadVInt();
            this.m_trophies = stream.ReadVInt();
        }

        public override int GetDeliveryEntryType()
        {
            return 8;
        }

        public override bool Deliver(LogicLevel level, LogicDeliveryResult result)
        {
            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (playerAvatar != null)
            {
                LogicLeagueVillage2Data leagueData = LogicGamePlayUtil.GetLeagueVillage2(this.m_trophies);
                int starBonusMultiplier = level.GetCalendar().GetBuilderBaseStarBonusMultiplier();

                playerAvatar.DeliverBuilderBaseAttackReward(leagueData.GetAttackGoldReward(this.m_stars), 0, leagueData.GetStarBonusGold() * starBonusMultiplier,
                                                            leagueData.GetStarBonusElixir() * starBonusMultiplier, this.m_stars, leagueData.GetStarBonusNumStars());
            }

            return true;
        }
    }
}
