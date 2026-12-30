using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>Stores how many clan invitations the player refused.</summary>
	public sealed class LogicSetRejectedInviteCountCommand : LogicCommand
	{
		private int m_count;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_count = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt(m_count);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SET_REJECTED_INVITE_COUNT;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSetRejectedInviteCountCommand::execute (0x1008FF1C0)
			level.GetPlayerAvatar().SetRejectedClanInviteCount(m_count);
			return 0;
		}
	}
}