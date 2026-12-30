using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class AdminMessageAvatarStreamEntry : AvatarStreamEntry
	{
		private bool m_value89;
		private string m_titleTID;
		private string m_descriptionTID;
		private string m_helpshiftLink;
		private string m_urlLink;
		private string m_buttonTID;
		private bool m_supportMessage;
		private int m_diamondCount;
		private bool m_claimed;
		private int m_value96;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_value89 = stream.ReadBoolean();
			m_titleTID = stream.ReadString(900000);
			m_descriptionTID = stream.ReadString(900000);
			m_helpshiftLink = stream.ReadString(900000);
			m_urlLink = stream.ReadString(900000);
			m_buttonTID = stream.ReadString(900000);
			m_supportMessage = stream.ReadBoolean();
			m_diamondCount = stream.ReadInt();
			m_claimed = stream.ReadBoolean();
			m_value96 = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(m_value89);
			encoder.WriteString(m_titleTID);
			encoder.WriteString(m_descriptionTID);
			encoder.WriteString(m_helpshiftLink);
			encoder.WriteString(m_urlLink);
			encoder.WriteString(m_buttonTID);
			encoder.WriteBoolean(m_supportMessage);
			encoder.WriteInt(m_diamondCount);
			encoder.WriteBoolean(m_claimed);
			encoder.WriteInt(m_value96);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_value89 = false;
			m_titleTID = null;
			m_descriptionTID = null;
			m_helpshiftLink = null;
			m_urlLink = null;
			m_buttonTID = null;
			m_supportMessage = false;
			m_diamondCount = 0;
			m_claimed = false;
			m_value96 = 0;
		}

		public string GetTitleTID()
		{
			return m_titleTID;
		}

		public void SetTitleTID(string value)
		{
			m_titleTID = value;
		}

		public string GetDescriptionTID()
		{
			return m_descriptionTID;
		}

		public void SetDescriptionTID(string value)
		{
			m_descriptionTID = value;
		}

		public string GetHelpshiftLink()
		{
			return m_helpshiftLink;
		}

		public void SetHelpshiftLink(string value)
		{
			m_helpshiftLink = value;
		}

		public string GetUrlLink()
		{
			return m_urlLink;
		}

		public void SetUrlLink(string value)
		{
			m_urlLink = value;
		}

		public string GetButtonTID()
		{
			return m_buttonTID;
		}

		public void SetButtonTID(string value)
		{
			m_buttonTID = value;
		}

		public bool IsSupportMessage()
		{
			return m_supportMessage;
		}

		public void SetSupportMessage(bool value)
		{
			m_supportMessage = value;
		}

		public int GetDiamondCount()
		{
			return m_diamondCount;
		}

		public void SetDiamondCount(int value)
		{
			m_diamondCount = value;
		}

		public bool IsClaimed()
		{
			return m_claimed;
		}

		public void SetClaimed(bool value)
		{
			m_claimed = value;
		}

		public override AvatarStreamEntryType GetStreamEntryType()
		{
			return AvatarStreamEntryType.ADMIN_MESSAGE;
		}

		public override void UpdateStateFrom(AvatarStreamEntry entry)
		{
			if (entry.GetStreamEntryType() == AvatarStreamEntryType.ADMIN_MESSAGE)
			{
				AdminMessageAvatarStreamEntry adminMessageEntry = (AdminMessageAvatarStreamEntry)entry;

				m_titleTID = adminMessageEntry.m_titleTID;
				m_descriptionTID = adminMessageEntry.m_descriptionTID;
				m_helpshiftLink = adminMessageEntry.m_helpshiftLink;
				m_urlLink = adminMessageEntry.m_urlLink;
				m_buttonTID = adminMessageEntry.m_buttonTID;
				m_value89 = adminMessageEntry.m_value89;
				m_claimed = adminMessageEntry.m_claimed;
				m_supportMessage = adminMessageEntry.m_supportMessage;
				m_diamondCount = adminMessageEntry.m_diamondCount;
				m_value96 = adminMessageEntry.m_value96;
			}
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("AdminMessageAvatarStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			m_titleTID = jsonObject.GetJSONString("title").GetStringValue();
			m_descriptionTID = jsonObject.GetJSONString("description").GetStringValue();

			LogicJSONString buttonString = jsonObject.GetJSONString("button");

			if (buttonString != null)
			{
				m_buttonTID = buttonString.GetStringValue();
			}

			LogicJSONString helpshiftUrlString = jsonObject.GetJSONString("helpshift_url");

			if (helpshiftUrlString != null)
			{
				m_helpshiftLink = helpshiftUrlString.GetStringValue();
			}

			LogicJSONString urlString = jsonObject.GetJSONString("url");

			if (urlString != null)
			{
				m_urlLink = urlString.GetStringValue();
			}

			LogicJSONNumber diamondsNumber = jsonObject.GetJSONNumber("diamonds");

			if (diamondsNumber != null)
			{
				m_diamondCount = diamondsNumber.GetIntValue();
			}

			LogicJSONBoolean supportMessageBoolean = jsonObject.GetJSONBoolean("support_msg");

			if (supportMessageBoolean != null)
			{
				m_supportMessage = supportMessageBoolean.IsTrue();
			}

			LogicJSONBoolean claimedBoolean = jsonObject.GetJSONBoolean("claimed");

			if (claimedBoolean != null)
			{
				m_claimed = claimedBoolean.IsTrue();
			}

			m_value89 = LogicJSONHelper.GetBool(jsonObject, "value89");
			m_value96 = LogicJSONHelper.GetInt(jsonObject, "value96", 0);
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("title", new LogicJSONString(m_titleTID));
			jsonObject.Put("description", new LogicJSONString(m_descriptionTID));

			if (m_buttonTID != null)
			{
				jsonObject.Put("button", new LogicJSONString(m_buttonTID));
			}

			if (m_helpshiftLink != null)
			{
				jsonObject.Put("helpshift_url", new LogicJSONString(m_helpshiftLink));
			}

			if (m_urlLink != null)
			{
				jsonObject.Put("url", new LogicJSONString(m_urlLink));
			}

			if (m_diamondCount != 0)
			{
				jsonObject.Put("diamonds", new LogicJSONNumber(m_diamondCount));
			}

			if (m_supportMessage)
			{
				jsonObject.Put("support_msg", new LogicJSONBoolean(m_supportMessage));
			}

			if (m_claimed)
			{
				jsonObject.Put("claimed", new LogicJSONBoolean(m_claimed));
			}

			if (m_value89)
			{
				jsonObject.Put("value89", new LogicJSONBoolean(m_value89));
			}

			if (m_value96 != 0)
			{
				jsonObject.Put("value96", new LogicJSONNumber(m_value96));
			}
		}
	}
}