using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSetAccountFlagToLevelCommand : LogicCommand
	{
		private int i_flag;
		private bool b_value;

		public override void Decode(ByteStream stream)
		{
			i_flag = stream.ReadInt();
			b_value = stream.ReadBoolean();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_flag);
			encoder.WriteBoolean(b_value);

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
			switch (i_flag)
			{
				case 0:
					level.SetHelpOpened(b_value);
					break;
				case 1:
					level.SetEditModeShown();
					break;
				case 2:
					level.SetValue921(b_value);
					break;
				case 3:
					level.SetValue922(b_value);
					break;
				default:
					return -1;
			}

			return 0;
		}
	}
}