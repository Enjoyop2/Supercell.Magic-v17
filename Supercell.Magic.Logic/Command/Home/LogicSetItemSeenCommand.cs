using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Sets one of three flags for something that the player has seen.</summary>
	public sealed class LogicSetItemSeenCommand : LogicCommand
	{
		private static readonly int[] s_variableFlags = { 1, 8, 16 }; // 0x10163F970

		private int i_item;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_item = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_item);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_ITEM_SEEN;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetItemSeenCommand::execute (0x1008F0DB0)
			if (i_item < 0 || i_item >= LogicSetItemSeenCommand.s_variableFlags.Length)
			{
				return -1;
			}

			level.GetPlayerAvatar().SetVariableFlag(LogicSetItemSeenCommand.s_variableFlags[i_item], true);
			return 0;
		}
	}
}