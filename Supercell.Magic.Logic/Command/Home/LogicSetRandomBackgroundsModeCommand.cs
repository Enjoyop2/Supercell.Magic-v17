using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Lets a village show its chosen sceneries at random, or always the same one.</summary>
	public sealed class LogicSetRandomBackgroundsModeCommand : LogicCommand
	{
		private int m_homeType;
		private bool m_enabled;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_homeType = stream.ReadVInt();
			m_enabled = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_homeType);
			encoder.WriteBoolean(m_enabled);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_RANDOM_BACKGROUNDS_MODE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetRandomBackgroundsModeCommand::execute (0x1008FC270)
			if (m_homeType < LogicVillageBackgroundData.HOME_TYPE_HOME || m_homeType > LogicVillageBackgroundData.HOME_TYPE_CAPITAL)
			{
				return -1;
			}

			level.ToggleSelectBackgroundRandomMode(m_homeType, m_enabled);
			return 0;
		}
	}
}