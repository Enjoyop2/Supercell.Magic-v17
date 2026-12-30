using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class AllianceInvitationAvatarStreamEntry : AvatarStreamEntry
	{
		private LogicLong m_allianceId;
		private string m_allianceName;
		private int m_allianceBadgeData;
		private LogicLong m_senderHomeId;
		private int m_allianceExpLevel;
		private bool m_friendRequest;

		public AllianceInvitationAvatarStreamEntry()
		{
			m_allianceBadgeData = -1;
			m_allianceExpLevel = 1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_allianceId = stream.ReadLong();
			m_allianceName = stream.ReadString(900000);
			m_allianceBadgeData = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_senderHomeId = stream.ReadLong();
			}

			m_allianceExpLevel = stream.ReadInt();
			m_friendRequest = stream.ReadBoolean();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteLong(m_allianceId);
			encoder.WriteString(m_allianceName);
			encoder.WriteInt(m_allianceBadgeData);

			if (m_senderHomeId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_senderHomeId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteInt(m_allianceExpLevel);
			encoder.WriteBoolean(m_friendRequest);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
			m_allianceName = null;
			m_allianceBadgeData = -1;
			m_senderHomeId = null;
			m_allianceExpLevel = 1;
			m_friendRequest = false;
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
			return m_allianceName;
		}

		public void SetAllianceName(string value)
		{
			m_allianceName = value;
		}

		public int GetAllianceBadgeData()
		{
			return m_allianceBadgeData;
		}

		public void SetAllianceBadgeData(int value)
		{
			m_allianceBadgeData = value;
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
			return m_allianceExpLevel;
		}

		public void SetAllianceExpLevel(int value)
		{
			m_allianceExpLevel = value;
		}

		public bool IsFriendRequest()
		{
			return m_friendRequest;
		}

		public void SetFriendRequest(bool value)
		{
			m_friendRequest = value;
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

			m_allianceName = jsonObject.GetJSONString("alli_name").GetStringValue();
			m_allianceBadgeData = jsonObject.GetJSONNumber("alli_badge_id").GetIntValue();
			m_allianceExpLevel = jsonObject.GetJSONNumber("alli_level").GetIntValue();

			LogicJSONBoolean friendRequestBoolean = jsonObject.GetJSONBoolean("friend_request");

			// Entries saved before the flag was stored were always sent with it set.
			m_friendRequest = friendRequestBoolean == null || friendRequestBoolean.IsTrue();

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
			jsonObject.Put("alli_name", new LogicJSONString(m_allianceName));
			jsonObject.Put("alli_badge_id", new LogicJSONNumber(m_allianceBadgeData));
			jsonObject.Put("alli_level", new LogicJSONNumber(m_allianceExpLevel));
			jsonObject.Put("friend_request", new LogicJSONBoolean(m_friendRequest));

			if (m_senderHomeId != null)
			{
				jsonObject.Put("sender_id_high", new LogicJSONNumber(m_senderHomeId.GetHigherInt()));
				jsonObject.Put("sender_id_low", new LogicJSONNumber(m_senderHomeId.GetLowerInt()));
			}
		}
	}
}