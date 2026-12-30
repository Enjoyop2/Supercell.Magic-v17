using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class BuilderBaseChallengeStreamEntry : StreamEntry
	{
		private string m_message;
		private string m_value104;
		private int m_value120;
		private int m_value128;
		private bool m_closed;
		private int m_validityInSeconds;

		public BuilderBaseChallengeStreamEntry()
		{
			m_value104 = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_message = stream.ReadString(900000);
			m_value104 = stream.ReadStringReference(900000);
			m_value120 = stream.ReadVInt();
			m_value128 = stream.ReadVInt();
			m_closed = stream.ReadBoolean();
			m_validityInSeconds = stream.ReadVInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(m_message);
			encoder.WriteStringReference(m_value104);
			encoder.WriteVInt(m_value120);
			encoder.WriteVInt(m_value128);
			encoder.WriteBoolean(m_closed);
			encoder.WriteVInt(m_validityInSeconds);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_message = null;
			m_value104 = string.Empty;
			m_value120 = 0;
			m_value128 = 0;
			m_closed = false;
			m_validityInSeconds = 0;
		}

		public string GetMessage()
		{
			return m_message;
		}

		public void SetMessage(string value)
		{
			m_message = value;
		}

		public bool GetClosed()
		{
			return m_closed;
		}

		public void SetClosed(bool value)
		{
			m_closed = value;
		}

		public int GetValidityInSeconds()
		{
			return m_validityInSeconds;
		}

		public void SetValidityInSeconds(int value)
		{
			m_validityInSeconds = value;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.BUILDER_BASE_CHALLENGE;
		}
	}
}