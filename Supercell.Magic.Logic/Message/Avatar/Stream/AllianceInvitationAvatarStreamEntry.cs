using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class AllianceInvitationAvatarStreamEntry : AvatarStreamEntry
	{
		private LogicLong m_allianceId;
		private string s_allianceName;
		private int i_allianceBadgeData;
		private LogicLong m_senderHomeId;
		private int i_allianceExpLevel;
		private bool b_friendRequest;

		public AllianceInvitationAvatarStreamEntry()
		{
			i_allianceBadgeData = -1;
			i_allianceExpLevel = 1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_allianceId = stream.ReadLong();
			s_allianceName = stream.ReadString(900000);
			i_allianceBadgeData = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_senderHomeId = stream.ReadLong();
			}

			i_allianceExpLevel = stream.ReadInt();
			b_friendRequest = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteLong(m_allianceId);
			encoder.WriteString(s_allianceName);
			encoder.WriteInt(i_allianceBadgeData);

			if (m_senderHomeId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_senderHomeId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteInt(i_allianceExpLevel);
			encoder.WriteBoolean(b_friendRequest);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
			s_allianceName = null;
			i_allianceBadgeData = -1;
			m_senderHomeId = null;
			i_allianceExpLevel = 1;
			b_friendRequest = false;
		}

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}

		public void SetAllianceId(LogicLong value)
		{
			m_allianceId = value;
		}

		public string GetAllianceName()
		{
			return s_allianceName;
		}

		public void SetAllianceName(string value)
		{
			s_allianceName = value;
		}

		public int GetAllianceBadgeData()
		{
			return i_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value)
		{
			i_allianceBadgeData = value;
		}

		public LogicLong GetSenderHomeId()
		{
			return m_senderHomeId;
		}

		public void SetSenderHomeId(LogicLong value)
		{
			m_senderHomeId = value;
		}

		public int GetAllianceExpLevel()
		{
			return i_allianceExpLevel;
		}

		public void SetAllianceExpLevel(int value)
		{
			i_allianceExpLevel = value;
		}

		public bool IsFriendRequest()
		{
			return b_friendRequest;
		}

		public void SetFriendRequest(bool value)
		{
			b_friendRequest = value;
		}

		public override AvatarStreamEntryType GetStreamEntryType()
		{
			return AvatarStreamEntryType.ALLIANCE_INVITATION;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("AllianceInvitationAvatarStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			LogicJSONNumber allianceIdHighNumber = jsonObject.GetJSONNumber("alli_id_high");
			LogicJSONNumber allianceIdLowNumber = jsonObject.GetJSONNumber("alli_id_low");

			if (allianceIdHighNumber != null && allianceIdLowNumber != null)
			{
				m_allianceId = new LogicLong(allianceIdHighNumber.GetIntValue(), allianceIdLowNumber.GetIntValue());
			}

			s_allianceName = jsonObject.GetJSONString("alli_name").GetStringValue();
			i_allianceBadgeData = jsonObject.GetJSONNumber("alli_badge_id").GetIntValue();
			i_allianceExpLevel = jsonObject.GetJSONNumber("alli_level").GetIntValue();

			LogicJSONBoolean friendRequestBoolean = jsonObject.GetJSONBoolean("friend_request");

			// Entries saved before the flag was stored were always sent with it set.
			b_friendRequest = friendRequestBoolean == null || friendRequestBoolean.IsTrue();

			LogicJSONNumber senderIdHighNumber = jsonObject.GetJSONNumber("sender_id_high");
			LogicJSONNumber senderIdLowNumber = jsonObject.GetJSONNumber("sender_id_low");

			if (senderIdHighNumber != null && senderIdLowNumber != null)
			{
				m_senderHomeId = new LogicLong(senderIdHighNumber.GetIntValue(), senderIdLowNumber.GetIntValue());
			}
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("alli_id_high", new LogicJSONNumber(m_allianceId.GetHigherInt()));
			jsonObject.Put("alli_id_low", new LogicJSONNumber(m_allianceId.GetLowerInt()));
			jsonObject.Put("alli_name", new LogicJSONString(s_allianceName));
			jsonObject.Put("alli_badge_id", new LogicJSONNumber(i_allianceBadgeData));
			jsonObject.Put("alli_level", new LogicJSONNumber(i_allianceExpLevel));
			jsonObject.Put("friend_request", new LogicJSONBoolean(b_friendRequest));

			if (m_senderHomeId != null)
			{
				jsonObject.Put("sender_id_high", new LogicJSONNumber(m_senderHomeId.GetHigherInt()));
				jsonObject.Put("sender_id_low", new LogicJSONNumber(m_senderHomeId.GetLowerInt()));
			}
		}
	}
}