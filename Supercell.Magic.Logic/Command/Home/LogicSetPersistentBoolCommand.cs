using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSetPersistentBoolCommand : LogicCommand
	{
		private int m_index;
		private bool m_value;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value = stream.ReadBoolean();
			m_index = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(m_value);
			encoder.WriteVInt(m_index);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_PERSISTENT_BOOL;
		}

		public override bool IsCapitalDistrictEditModeCommand()
		{
			return true;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			switch (m_index)
			{
				case 0:
					level.SetPersistentBool(0, m_value);
					return 0;
				default:
					return -1;
			}
		}
	}
}