using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class WaitingToGoHomeMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 20695;

		private int i_estimatedTimeSeconds;

		public WaitingToGoHomeMessage() : this(0)
		{
			// WaitingToGoHomeMessage.
		}

		public WaitingToGoHomeMessage(short messageVersion) : base(messageVersion)
		{
			// WaitingToGoHomeMessage.
		}

		public override void Decode()
		{
			base.Decode();
			i_estimatedTimeSeconds = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteInt(i_estimatedTimeSeconds);
		}

		public override short GetMessageType()
		{
			return WaitingToGoHomeMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();
		}

		public int GetEstimatedTimeSeconds()
		{
			return i_estimatedTimeSeconds;
		}

		public void SetEstimatedTimeSeconds(int value)
		{
			i_estimatedTimeSeconds = value;
		}
	}
}