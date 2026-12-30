using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>The player has seen the discount bubble.</summary>
	public sealed class LogicDiscountBubbleSeenCommand : LogicCommand
	{
		private int m_timestamp;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_timestamp = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_timestamp);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.DISCOUNT_BUBBLE_SEEN;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicDiscountBubbleSeenCommand::execute (0x100874320)
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar == null)
			{
				return -1;
			}

			playerAvatar.MarkDiscountBubbleAsSeen(m_timestamp);
			return 0;
		}
	}
}