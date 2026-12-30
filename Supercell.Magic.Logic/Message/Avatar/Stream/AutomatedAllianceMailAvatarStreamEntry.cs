using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class AutomatedAllianceMailAvatarStreamEntry : AvatarStreamEntry
	{
		private string s_message;
		private LogicLong m_allianceId;
		private string s_value56;
		private int i_value64;
		private string s_newLeaderCandidateName;
		private int i_leaderInactiveDays;
		private int i_daysToRotation;

		public AutomatedAllianceMailAvatarStreamEntry()
		{
			i_value64 = -1;
			i_leaderInactiveDays = -1;
			i_daysToRotation = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			s_message = stream.ReadString(900000);
			m_allianceId = stream.ReadLong();
			s_value56 = stream.ReadString(900000);
			i_value64 = stream.ReadInt();
			s_newLeaderCandidateName = stream.ReadString(900000);
			i_leaderInactiveDays = stream.ReadInt();
			i_daysToRotation = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(s_message);
			encoder.WriteLong(m_allianceId);
			encoder.WriteString(s_value56);
			encoder.WriteInt(i_value64);
			encoder.WriteString(s_newLeaderCandidateName);
			encoder.WriteInt(i_leaderInactiveDays);
			encoder.WriteInt(i_daysToRotation);
		}

		public override void Destruct()
		{
			base.Destruct();

			s_message = null;
			m_allianceId = null;
			s_value56 = null;
			i_value64 = -1;
			s_newLeaderCandidateName = null;
			i_leaderInactiveDays = -1;
			i_daysToRotation = -1;
		}

		public string GetMessage()
		{
			return s_message;
		}

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public string GetNewLeaderCandidateName()
		{
			return s_newLeaderCandidateName;
		}

		public int GetLeaderInactiveDays()
		{
			return i_leaderInactiveDays;
		}

		public int GetDaysToRotation()
		{
			return i_daysToRotation;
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

				s_message = mailEntry.s_message;
				s_newLeaderCandidateName = mailEntry.s_newLeaderCandidateName;
				i_leaderInactiveDays = mailEntry.i_leaderInactiveDays;
				i_daysToRotation = mailEntry.i_daysToRotation;
			}
		}
	}
}