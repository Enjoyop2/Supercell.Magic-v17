using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class FriendlyChallengeAvatarStreamEntry : AvatarStreamEntry
	{
		private bool b_builderBase;

		private int
			i_allianceBadgeData,
			i_allianceExpLevel;

		private string
			s_allianceName,
			s_message;

		private LogicLong m_value56;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value56 = stream.ReadLong();
			s_allianceName = stream.ReadString(900000);
			i_allianceBadgeData = stream.ReadInt();
			i_allianceExpLevel = stream.ReadInt();
			b_builderBase = stream.ReadBoolean();
			s_message = stream.ReadString(900000);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteLong(m_value56);
			encoder.WriteString(s_allianceName);
			encoder.WriteInt(i_allianceBadgeData);
			encoder.WriteInt(i_allianceExpLevel);
			encoder.WriteBoolean(b_builderBase);
			encoder.WriteString(s_message);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value56 = null;
			s_allianceName = null;
			i_allianceBadgeData = 0;
			i_allianceExpLevel = 0;
			b_builderBase = false;
			s_message = null;
		}

		public string GetAllianceName() =>
			s_allianceName;

		public int GetAllianceBadgeData() =>
			i_allianceBadgeData;

		public int GetAllianceExpLevel() =>
			i_allianceExpLevel;

		public bool GetBuilderBase() =>
			b_builderBase;

		public string GetMessage() =>
			s_message;

		public override AvatarStreamEntryType GetStreamEntryType() =>
			AvatarStreamEntryType.FRIENDLY_CHALLENGE;

		public override void UpdateStateFrom(AvatarStreamEntry entry)
		{
			if (entry.GetStreamEntryType() == AvatarStreamEntryType.FRIENDLY_CHALLENGE)
			{
				s_message = ((FriendlyChallengeAvatarStreamEntry)entry).s_message;
			}
		}
	}
}