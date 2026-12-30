using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class ArrangedWarRequestEntry : StreamEntry
	{
		private LogicLong m_allianceId;
		private int i_allianceBadgeData;
		private int i_allianceExpLevel;
		private int i_state;
		private int i_cwSize;
		private int i_warDuration;
		private int i_prepDuration;
		private int i_numberOfAttacks;
		private string s_allianceName;
		private string s_value144;
		private string s_responderName;
		private LogicData m_value160;

		public ArrangedWarRequestEntry()
		{
			i_state = 1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_allianceId = stream.ReadLong();
			i_allianceBadgeData = stream.ReadVInt();
			i_allianceExpLevel = stream.ReadVInt();
			i_state = stream.ReadVInt();
			i_cwSize = stream.ReadVInt();
			i_warDuration = stream.ReadVInt();
			i_prepDuration = stream.ReadVInt();
			i_numberOfAttacks = stream.ReadVInt();
			s_allianceName = stream.ReadString(900000);
			s_value144 = stream.ReadString(900000);
			s_responderName = stream.ReadString(900000);

			if (!stream.IsAtEnd())
			{
				m_value160 = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteLong(m_allianceId);
			encoder.WriteVInt(i_allianceBadgeData);
			encoder.WriteVInt(i_allianceExpLevel);
			encoder.WriteVInt(i_state);
			encoder.WriteVInt(i_cwSize);
			encoder.WriteVInt(i_warDuration);
			encoder.WriteVInt(i_prepDuration);
			encoder.WriteVInt(i_numberOfAttacks);
			encoder.WriteString(s_allianceName);
			encoder.WriteString(s_value144);
			encoder.WriteString(s_responderName);
			ByteStreamHelper.WriteDataReference(encoder, m_value160);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
			i_allianceBadgeData = 0;
			i_allianceExpLevel = 0;
			i_state = 1;
			i_cwSize = 0;
			i_warDuration = 0;
			i_prepDuration = 0;
			i_numberOfAttacks = 0;
			s_allianceName = null;
			s_value144 = null;
			s_responderName = null;
			m_value160 = null;
		}

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public void SetAllianceId(LogicLong value) => m_allianceId = value;

		public int GetAllianceBadgeData()
		{
			return i_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value) => i_allianceBadgeData = value;

		public int GetAllianceExpLevel()
		{
			return i_allianceExpLevel;
		}

		public void SetAllianceExpLevel(int value) => i_allianceExpLevel = value;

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

		public void SetValue144(string value) => s_value144 = value;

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

		public void SetValue160(LogicData value) => m_value160 = value;

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.ARRANGED_WAR_REQUEST;
		}
	}
}