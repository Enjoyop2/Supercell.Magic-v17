using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Util;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Offer
{
	/// <summary>The loot and the star bonus of a Builder Base attack. The trophies choose the league that pays.</summary>
	public sealed class LogicBuilderBaseAttackLootDeliveryEntry : LogicDeliveryEntry
	{
		private int i_trophies;
		private int i_stars;

		public LogicBuilderBaseAttackLootDeliveryEntry() : base(6)
		{
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_stars);
			encoder.WriteVInt(i_trophies);
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_stars = stream.ReadVInt();
			i_trophies = stream.ReadVInt();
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
				LogicLeagueVillage2Data leagueData = LogicGamePlayUtil.GetLeagueVillage2(i_trophies);
				int starBonusMultiplier = level.GetCalendar().GetBuilderBaseStarBonusMultiplier();

				playerAvatar.DeliverBuilderBaseAttackReward(leagueData.GetAttackGoldReward(i_stars), 0, leagueData.GetStarBonusGold() * starBonusMultiplier,
															leagueData.GetStarBonusElixir() * starBonusMultiplier, i_stars, leagueData.GetStarBonusNumStars());
			}

			return true;
		}
	}
}