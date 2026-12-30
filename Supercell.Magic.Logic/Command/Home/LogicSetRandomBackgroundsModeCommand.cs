using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Lets a village show its chosen sceneries at random, or always the same one.</summary>
	public sealed class LogicSetRandomBackgroundsModeCommand : LogicCommand
	{
		private int i_homeType;
		private bool b_enabled;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_homeType = stream.ReadVInt();
			b_enabled = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_homeType);
			encoder.WriteBoolean(b_enabled);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_RANDOM_BACKGROUNDS_MODE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetRandomBackgroundsModeCommand::execute (0x1008FC270)
			if (i_homeType < LogicVillageBackgroundData.HOME_TYPE_HOME || i_homeType > LogicVillageBackgroundData.HOME_TYPE_CAPITAL)
			{
				return -1;
			}

			level.ToggleSelectBackgroundRandomMode(i_homeType, b_enabled);
			return 0;
		}
	}
}