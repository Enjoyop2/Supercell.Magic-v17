using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Lets a hero wear its chosen skins at random, or always the same one.</summary>
	public sealed class LogicSetRandomSkinsModeCommand : LogicCommand
	{
		private LogicHeroData m_heroData;
		private bool b_enabled;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
			b_enabled = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			ByteStreamHelper.WriteDataReference(encoder, m_heroData);
			encoder.WriteBoolean(b_enabled);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_RANDOM_SKINS_MODE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetRandomSkinsModeCommand::execute (0x1008FD214)
			if (m_heroData == null)
			{
				return -1;
			}

			if (m_heroData.GetDefaultSkin() == null)
			{
				return -2;
			}

			level.ToggleSelectRandomSkinsMode(m_heroData, b_enabled);
			return 0;
		}
	}
}