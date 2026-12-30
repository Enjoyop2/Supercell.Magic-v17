using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSetAccountFlagToLevelCommand : LogicCommand
	{
		private int m_flag;
		private bool m_value;

		public override void Decode(ByteStream stream)
		{
			m_flag = stream.ReadInt();
			m_value = stream.ReadBoolean();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(m_flag);
			encoder.WriteBoolean(m_value);

			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_ACCOUNT_FLAG_TO_LEVEL;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			switch (m_flag)
			{
				case 0:
					level.SetHelpOpened(m_value);
					break;
				case 1:
					level.SetEditModeShown();
					break;
				case 2:
					level.SetValue921(m_value);
					break;
				case 3:
					level.SetValue922(m_value);
					break;
				default:
					return -1;
			}

			return 0;
		}
	}
}