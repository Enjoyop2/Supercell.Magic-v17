using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class AutomatedAllianceMailAvatarStreamEntry : AvatarStreamEntry
	{
		private string m_message;
		private LogicLong m_allianceId;
		private string m_value56;
		private int m_value64;
		private string m_newLeaderCandidateName;
		private int m_leaderInactiveDays;
		private int m_daysToRotation;

		public AutomatedAllianceMailAvatarStreamEntry()
		{
			m_value64 = -1;
			m_leaderInactiveDays = -1;
			m_daysToRotation = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_message = stream.ReadString(900000);
			m_allianceId = stream.ReadLong();
			m_value56 = stream.ReadString(900000);
			m_value64 = stream.ReadInt();
			m_newLeaderCandidateName = stream.ReadString(900000);
			m_leaderInactiveDays = stream.ReadInt();
			m_daysToRotation = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(m_message);
			encoder.WriteLong(m_allianceId);
			encoder.WriteString(m_value56);
			encoder.WriteInt(m_value64);
			encoder.WriteString(m_newLeaderCandidateName);
			encoder.WriteInt(m_leaderInactiveDays);
			encoder.WriteInt(m_daysToRotation);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_message = null;
			m_allianceId = null;
			m_value56 = null;
			m_value64 = -1;
			m_newLeaderCandidateName = null;
			m_leaderInactiveDays = -1;
			m_daysToRotation = -1;
		}

		public string GetMessage()
		{
			return m_message;
		}

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public string GetNewLeaderCandidateName()
		{
			return m_newLeaderCandidateName;
		}

		public int GetLeaderInactiveDays()
		{
			return m_leaderInactiveDays;
		}

		public int GetDaysToRotation()
		{
			return m_daysToRotation;
		}

		public override AvatarStreamEntryType GetStreamEntryType()
		{
			return AvatarStreamEntryType.AUTOMATED_ALLIANCE_MAIL;
		}

		public override void UpdateStateFrom(AvatarStreamEntry entry)
		{
			if (entry.GetStreamEntryType() == AvatarStreamEntryType.AUTOMATED_ALLIANCE_MAIL)
			{
				AutomatedAllianceMailAvatarStreamEntry mailEntry = (AutomatedAllianceMailAvatarStreamEntry)entry;

				m_message = mailEntry.m_message;
				m_newLeaderCandidateName = mailEntry.m_newLeaderCandidateName;
				m_leaderInactiveDays = mailEntry.m_leaderInactiveDays;
				m_daysToRotation = mailEntry.m_daysToRotation;
			}
		}
	}
}