using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class AllianceMailAvatarStreamEntry : AvatarStreamEntry
	{
		private string s_message;
		private LogicLong m_senderHomeId;
		private LogicLong m_allianceId;
		private string s_allianceName;
		private int i_allianceBadgeData;

		public AllianceMailAvatarStreamEntry()
		{
			i_allianceBadgeData = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			s_message = stream.ReadString(900000);

			if (stream.ReadBoolean())
			{
				m_senderHomeId = stream.ReadLong();
			}

			m_allianceId = stream.ReadLong();
			s_allianceName = stream.ReadString(900000);
			i_allianceBadgeData = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(s_message);

			if (m_senderHomeId != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_senderHomeId);
			}
			else
			{
				encoder.WriteBoolean(false);
			}

			encoder.WriteLong(m_allianceId);
			encoder.WriteString(s_allianceName);
			encoder.WriteInt(i_allianceBadgeData);
		}

		public override void Destruct()
		{
			base.Destruct();

			s_message = null;
			m_senderHomeId = null;
			m_allianceId = null;
			s_allianceName = null;
			i_allianceBadgeData = -1;
		}

		public string GetMessage()
		{
			return s_message;
		}

		public void SetMessage(string value)
		{
			s_message = value;
		}

		public LogicLong GetSenderHomeId()
		{
			return m_senderHomeId;
		}

		public void SetSenderHomeId(LogicLong value)
		{
			m_senderHomeId = value;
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

		public override AvatarStreamEntryType GetStreamEntryType()
		{
			return AvatarStreamEntryType.ALLIANCE_MAIL;
		}

		public override void UpdateStateFrom(AvatarStreamEntry entry)
		{
			if (entry.GetStreamEntryType() == AvatarStreamEntryType.ALLIANCE_MAIL)
			{
				s_message = ((AllianceMailAvatarStreamEntry)entry).s_message;
			}
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("AllianceMailAvatarStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			LogicJSONNumber allianceIdHighNumber = jsonObject.GetJSONNumber("alli_id_high");
			LogicJSONNumber allianceIdLowNumber = jsonObject.GetJSONNumber("alli_id_low");

			if (allianceIdHighNumber != null && allianceIdLowNumber != null)
			{
				m_allianceId = new LogicLong(allianceIdHighNumber.GetIntValue(), allianceIdLowNumber.GetIntValue());
			}

			s_allianceName = LogicJSONHelper.GetString(jsonObject, "alli_name");
			i_allianceBadgeData = LogicJSONHelper.GetInt(jsonObject, "alli_badge_id");
			s_message = LogicJSONHelper.GetString(jsonObject, "message");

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
			jsonObject.Put("message", new LogicJSONString(s_message));

			if (m_senderHomeId != null)
			{
				jsonObject.Put("sender_id_high", new LogicJSONNumber(m_senderHomeId.GetHigherInt()));
				jsonObject.Put("sender_id_low", new LogicJSONNumber(m_senderHomeId.GetLowerInt()));
			}
		}
	}
}