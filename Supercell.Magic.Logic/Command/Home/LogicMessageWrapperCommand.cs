using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>A message of the client that has to stay in order with the commands.</summary>
	public sealed class LogicMessageWrapperCommand : LogicCommand
	{
		private const int MAX_LENGTH = 20;

		private int m_messageType;
		private int m_length;
		private byte[] m_bytes;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_messageType = stream.ReadVInt();
			m_length = LogicMath.Min(stream.ReadBytesLength(), LogicMessageWrapperCommand.MAX_LENGTH);
			m_bytes = stream.ReadBytes(m_length, 900000);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(m_messageType);
			encoder.WriteBytes(m_bytes, LogicMath.Min(m_length, LogicMessageWrapperCommand.MAX_LENGTH));
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.MESSAGE_WRAPPER;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicMessageWrapperCommand::execute (0x100889F40)
			if (m_bytes == null || m_length > LogicMessageWrapperCommand.MAX_LENGTH)
			{
				return -1;
			}

			if (!LogicMessageWrapperCommand.Supports(m_messageType))
			{
				return -2;
			}

			level.GetGameListener().Slot1912(m_messageType);
			return 0;
		}

		public static bool Supports(int messageType)
		{
			// v17.360.13 LogicMessageWrapperCommand::supports (0x10088A054)
			switch (messageType)
			{
				case 10400:
				case 11563:
				case 13261:
				case 14322:
				case 15717:
				case 15758:
				case 16008:
				case 17139:
				case 17420:
				case 17533:
				case 17602:
				case 18424:
				case 19269:
					return true;
				default:
					return false;
			}
		}
	}
}