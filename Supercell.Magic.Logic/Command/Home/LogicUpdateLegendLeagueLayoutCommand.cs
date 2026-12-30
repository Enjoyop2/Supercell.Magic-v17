using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Copies a layout into the one that defends in the Legend League.</summary>
	public sealed class LogicUpdateLegendLeagueLayoutCommand : LogicCommand
	{
		private int i_layoutId;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_layoutId = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_layoutId);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.UPDATE_LEGEND_LEAGUE_LAYOUT;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicUpdateLegendLeagueLayoutCommand::execute (0x10094A65C)
			if (i_layoutId < 0 || i_layoutId > 12)
			{
				return -1;
			}

			if (i_layoutId == 6 || i_layoutId == 7)
			{
				return -2;
			}

			if (level.GetVillageType() != 0)
			{
				return -5;
			}

			if (!level.GetGameObjectManagerAt(0).IsLayoutValidForLegends(i_layoutId))
			{
				return -3;
			}

			if (level.GetPlayerAvatar().GetMatchmakingType() == 1 && level.GetGameMode().GetLegendLayoutCooldownTicks(level.GetLayoutCooldownEditTicks(i_layoutId)) >= 1)
			{
				return -4;
			}

			level.SaveLayout(i_layoutId, 12);
			level.GetGameListener()?.UpdatedLegendaryDefenceSetup();
			return 0;
		}
	}
}