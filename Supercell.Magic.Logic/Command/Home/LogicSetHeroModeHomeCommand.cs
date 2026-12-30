using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Changes the mode of a hero in the village.</summary>
	public sealed class LogicSetHeroModeHomeCommand : LogicCommand
	{
		private int i_mode;
		private LogicHeroData m_heroData;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_mode = stream.ReadVInt();
			m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_mode);
			ByteStreamHelper.WriteDataReference(encoder, m_heroData);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_HERO_MODE_HOME;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetHeroModeHomeCommand::execute (0x1008EFD48)
			if (m_heroData == null)
			{
				return -1;
			}

			if (!m_heroData.HasHasAltMode())
			{
				return -2;
			}

			if (i_mode < 0 || i_mode > 1)
			{
				return -3;
			}

			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

			if (homeOwnerAvatar.GetHeroMode(m_heroData) == i_mode)
			{
				return -4;
			}

			homeOwnerAvatar.SetHeroMode(m_heroData, i_mode);
			homeOwnerAvatar.GetChangeListener().CommodityCountChanged(3, m_heroData, i_mode);
			level.GetGameListener().OnHeroModeChanged(m_heroData, i_mode);
			return 0;
		}
	}
}