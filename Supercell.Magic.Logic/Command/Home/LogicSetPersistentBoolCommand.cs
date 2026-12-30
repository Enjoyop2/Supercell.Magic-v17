using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSetPersistentBoolCommand : LogicCommand
	{
		private int i_index;
		private bool b_value;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			b_value = stream.ReadBoolean();
			i_index = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(b_value);
			encoder.WriteVInt(i_index);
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
			switch (i_index)
			{
				case 0:
					level.SetPersistentBool(0, b_value);
					return 0;
				default:
					return -1;
			}
		}
	}
}