using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Manager;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicClaimRewardFromIntermediateStorageCommand : LogicCommand
	{
		private int i_index;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			i_index = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteVInt(i_index);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.CLAIM_REWARD_FROM_INTERMEDIATE_STORAGE;
		}

		public override int Execute(LogicLevel level)
		{
			LogicIntermediateStorageManager intermediateStorageManager = level.GetIntermediateStorageManager();

			if (i_index < 0 || i_index >= intermediateStorageManager.GetItemCount())
			{
				return -2;
			}

			intermediateStorageManager.ClaimRewardFromIntermediateStorage(i_index, false);
			return 0;
		}
	}
}