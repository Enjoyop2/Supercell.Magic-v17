using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class WarSignupStreamEntry : StreamEntry
	{
		private string m_value104;
		private AllianceStreamEntryWarSignupSet m_value96;

		public WarSignupStreamEntry()
		{
			m_value104 = string.Empty;
			m_value96 = new AllianceStreamEntryWarSignupSet();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value104 = stream.ReadStringReference(900000);

			if (stream.ReadBoolean())
			{
				m_value96 = new AllianceStreamEntryWarSignupSet();
				m_value96.Decode(stream);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteStringReference(m_value104);

			if (m_value96 != null)
			{
				encoder.WriteBoolean(true);
				m_value96.Encode(encoder);
			}
			else
			{
				encoder.WriteBoolean(false);
			}
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value104 = string.Empty;
			m_value96 = new AllianceStreamEntryWarSignupSet();
		}

		public AllianceStreamEntryWarSignupSet GetValue96() => m_value96;

		public void SetValue96(AllianceStreamEntryWarSignupSet value) => m_value96 = value;

		public void SetValue104(string value) => m_value104 = value;

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.WAR_SIGNUP;
		}
	}
}