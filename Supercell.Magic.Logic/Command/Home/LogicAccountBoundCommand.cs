using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicAccountBoundCommand : LogicCommand
	{
		private int i_accountBoundFlags;

		public override void Decode(ByteStream stream)
		{
			i_accountBoundFlags = stream.ReadInt();
			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteInt(i_accountBoundFlags);
			base.Encode(encoder);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ACCOUNT_BOUND;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public override int Execute(LogicLevel level)
		{
			level.GetPlayerAvatar().SetAccountBoundFlags(i_accountBoundFlags);
			level.GetActionsTracker().RefreshStatus();

			return 0;
		}
	}
}