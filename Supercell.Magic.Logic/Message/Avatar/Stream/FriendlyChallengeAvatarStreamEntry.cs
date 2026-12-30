using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class FriendlyChallengeAvatarStreamEntry : AvatarStreamEntry
	{
		private LogicLong m_value56;
		private string m_allianceName;
		private int m_allianceBadgeData;
		private int m_allianceExpLevel;
		private bool m_builderBase;
		private string m_message;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value56 = stream.ReadLong();
			m_allianceName = stream.ReadString(900000);
			m_allianceBadgeData = stream.ReadInt();
			m_allianceExpLevel = stream.ReadInt();
			m_builderBase = stream.ReadBoolean();
			m_message = stream.ReadString(900000);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteLong(m_value56);
			encoder.WriteString(m_allianceName);
			encoder.WriteInt(m_allianceBadgeData);
			encoder.WriteInt(m_allianceExpLevel);
			encoder.WriteBoolean(m_builderBase);
			encoder.WriteString(m_message);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value56 = null;
			m_allianceName = null;
			m_allianceBadgeData = 0;
			m_allianceExpLevel = 0;
			m_builderBase = false;
			m_message = null;
		}

		public string GetAllianceName()
		{
			return m_allianceName;
		}

		public int GetAllianceBadgeData()
		{
			return m_allianceBadgeData;
		}

		public int GetAllianceExpLevel()
		{
			return m_allianceExpLevel;
		}

		public bool GetBuilderBase()
		{
			return m_builderBase;
		}

		public string GetMessage()
		{
			return m_message;
		}

		public override AvatarStreamEntryType GetStreamEntryType()
		{
			return AvatarStreamEntryType.FRIENDLY_CHALLENGE;
		}

		public override void UpdateStateFrom(AvatarStreamEntry entry)
		{
			if (entry.GetStreamEntryType() == AvatarStreamEntryType.FRIENDLY_CHALLENGE)
			{
				m_message = ((FriendlyChallengeAvatarStreamEntry)entry).m_message;
			}
		}
	}
}