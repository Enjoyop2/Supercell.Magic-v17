using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class ArrangedWarRequestSentEntry : StreamEntry
	{
		private LogicLong m_allianceId;
		private int i_value104;
		private int i_value108;
		private int i_state;
		private int i_cwSize;
		private int i_warDuration;
		private int i_prepDuration;
		private int i_numberOfAttacks;
		private string s_allianceName;
		private string s_responderName;
		private LogicData m_value168;

		public ArrangedWarRequestSentEntry()
		{
			i_state = 1;
			s_allianceName = string.Empty;
			s_responderName = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_allianceId = stream.ReadLong();
			i_value104 = stream.ReadVInt();
			i_value108 = stream.ReadVInt();
			i_state = stream.ReadVInt();
			i_cwSize = stream.ReadVInt();
			i_warDuration = stream.ReadVInt();
			i_prepDuration = stream.ReadVInt();
			i_numberOfAttacks = stream.ReadVInt();
			s_allianceName = stream.ReadStringReference(900000);
			s_responderName = stream.ReadStringReference(900000);

			if (!stream.IsAtEnd())
			{
				m_value168 = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteLong(m_allianceId);
			encoder.WriteVInt(i_value104);
			encoder.WriteVInt(i_value108);
			encoder.WriteVInt(i_state);
			encoder.WriteVInt(i_cwSize);
			encoder.WriteVInt(i_warDuration);
			encoder.WriteVInt(i_prepDuration);
			encoder.WriteVInt(i_numberOfAttacks);
			encoder.WriteStringReference(s_allianceName);
			encoder.WriteStringReference(s_responderName);
			ByteStreamHelper.WriteDataReference(encoder, m_value168);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
			i_value104 = 0;
			i_value108 = 0;
			i_state = 1;
			i_cwSize = 0;
			i_warDuration = 0;
			i_prepDuration = 0;
			i_numberOfAttacks = 0;
			s_allianceName = string.Empty;
			s_responderName = string.Empty;
			m_value168 = null;
		}

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public void SetAllianceId(LogicLong value) => m_allianceId = value;

		public void SetValue104(int value) => i_value104 = value;

		public void SetValue108(int value) => i_value108 = value;

		public int GetState()
		{
			return i_state;
		}

		public void SetState(int value)
		{
			i_state = value;
		}

		public int GetCwSize()
		{
			return i_cwSize;
		}

		public void SetCwSize(int value) => i_cwSize = value;

		public int GetWarDuration()
		{
			return i_warDuration;
		}

		public void SetWarDuration(int value) => i_warDuration = value;

		public int GetPrepDuration()
		{
			return i_prepDuration;
		}

		public void SetPrepDuration(int value) => i_prepDuration = value;

		public string GetAllianceName()
		{
			return s_allianceName;
		}

		public void SetAllianceName(string value) => s_allianceName = value;

		public string GetResponderName()
		{
			return s_responderName;
		}

		public void SetResponderName(string value)
		{
			s_responderName = value;
		}

		public int GetNumberOfAttacks()
		{
			return i_numberOfAttacks != 0 ? i_numberOfAttacks : LogicDataTables.GetGlobals().GetAllianceWarNumAttacks();
		}

		public void SetNumberOfAttacks(int value) => i_numberOfAttacks = value;

		public void SetValue168(LogicData value) => m_value168 = value;

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.ARRANGED_WAR_REQUEST_SENT;
		}
	}
}