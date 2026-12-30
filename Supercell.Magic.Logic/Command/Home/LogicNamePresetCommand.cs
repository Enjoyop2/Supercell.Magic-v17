using System.Linq;

using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicNamePresetCommand : LogicCommand
	{
		private int m_presetId;
		private string m_name;

		public override void Decode(ByteStream stream)
		{
			m_presetId = stream.ReadInt();
			m_name = stream.ReadStringReference(900000);

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(m_presetId);
			encoder.WriteStringReference(m_name);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.NAME_PRESET;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_name = null;
		}

		public override int Execute(LogicLevel level)
		{
			if (m_presetId < 1)
			{
				return -1;
			}

			if (m_presetId > 6)
			{
				return -2;
			}

			if (m_name.EnumerateRunes().Count() > 16)
			{
				return -4;
			}

			level.SetArmyPresetName(m_presetId, m_name);
			return 0;
		}
	}
}