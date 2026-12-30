using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Message.Avatar.Stream
{
	public class AdminMessageAvatarStreamEntry : AvatarStreamEntry
	{
		private bool b_value89;
		private string s_titleTID;
		private string s_descriptionTID;
		private string s_helpshiftLink;
		private string s_urlLink;
		private string s_buttonTID;
		private bool b_supportMessage;
		private int i_diamondCount;
		private bool b_claimed;
		private int i_value96;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			b_value89 = stream.ReadBoolean();
			s_titleTID = stream.ReadString(900000);
			s_descriptionTID = stream.ReadString(900000);
			s_helpshiftLink = stream.ReadString(900000);
			s_urlLink = stream.ReadString(900000);
			s_buttonTID = stream.ReadString(900000);
			b_supportMessage = stream.ReadBoolean();
			i_diamondCount = stream.ReadInt();
			b_claimed = stream.ReadBoolean();
			i_value96 = stream.ReadInt();
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteBoolean(b_value89);
			encoder.WriteString(s_titleTID);
			encoder.WriteString(s_descriptionTID);
			encoder.WriteString(s_helpshiftLink);
			encoder.WriteString(s_urlLink);
			encoder.WriteString(s_buttonTID);
			encoder.WriteBoolean(b_supportMessage);
			encoder.WriteInt(i_diamondCount);
			encoder.WriteBoolean(b_claimed);
			encoder.WriteInt(i_value96);
		}

		public override void Destruct()
		{
			base.Destruct();

			b_value89 = false;
			s_titleTID = null;
			s_descriptionTID = null;
			s_helpshiftLink = null;
			s_urlLink = null;
			s_buttonTID = null;
			b_supportMessage = false;
			i_diamondCount = 0;
			b_claimed = false;
			i_value96 = 0;
		}

		public string GetTitleTID()
		{
			return s_titleTID;
		}

		public void SetTitleTID(string value)
		{
			s_titleTID = value;
		}

		public string GetDescriptionTID()
		{
			return s_descriptionTID;
		}

		public void SetDescriptionTID(string value)
		{
			s_descriptionTID = value;
		}

		public string GetHelpshiftLink()
		{
			return s_helpshiftLink;
		}

		public void SetHelpshiftLink(string value)
		{
			s_helpshiftLink = value;
		}

		public string GetUrlLink()
		{
			return s_urlLink;
		}

		public void SetUrlLink(string value)
		{
			s_urlLink = value;
		}

		public string GetButtonTID()
		{
			return s_buttonTID;
		}

		public void SetButtonTID(string value)
		{
			s_buttonTID = value;
		}

		public bool IsSupportMessage()
		{
			return b_supportMessage;
		}

		public void SetSupportMessage(bool value)
		{
			b_supportMessage = value;
		}

		public int GetDiamondCount()
		{
			return i_diamondCount;
		}

		public void SetDiamondCount(int value)
		{
			i_diamondCount = value;
		}

		public bool IsClaimed()
		{
			return b_claimed;
		}

		public void SetClaimed(bool value)
		{
			b_claimed = value;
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

				s_titleTID = adminMessageEntry.s_titleTID;
				s_descriptionTID = adminMessageEntry.s_descriptionTID;
				s_helpshiftLink = adminMessageEntry.s_helpshiftLink;
				s_urlLink = adminMessageEntry.s_urlLink;
				s_buttonTID = adminMessageEntry.s_buttonTID;
				b_value89 = adminMessageEntry.b_value89;
				b_claimed = adminMessageEntry.b_claimed;
				b_supportMessage = adminMessageEntry.b_supportMessage;
				i_diamondCount = adminMessageEntry.i_diamondCount;
				i_value96 = adminMessageEntry.i_value96;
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

			s_titleTID = jsonObject.GetJSONString("title").GetStringValue();
			s_descriptionTID = jsonObject.GetJSONString("description").GetStringValue();

			LogicJSONString buttonString = jsonObject.GetJSONString("button");

			if (buttonString != null)
			{
				s_buttonTID = buttonString.GetStringValue();
			}

			LogicJSONString helpshiftUrlString = jsonObject.GetJSONString("helpshift_url");

			if (helpshiftUrlString != null)
			{
				s_helpshiftLink = helpshiftUrlString.GetStringValue();
			}

			LogicJSONString urlString = jsonObject.GetJSONString("url");

			if (urlString != null)
			{
				s_urlLink = urlString.GetStringValue();
			}

			LogicJSONNumber diamondsNumber = jsonObject.GetJSONNumber("diamonds");

			if (diamondsNumber != null)
			{
				i_diamondCount = diamondsNumber.GetIntValue();
			}

			LogicJSONBoolean supportMessageBoolean = jsonObject.GetJSONBoolean("support_msg");

			if (supportMessageBoolean != null)
			{
				b_supportMessage = supportMessageBoolean.IsTrue();
			}

			LogicJSONBoolean claimedBoolean = jsonObject.GetJSONBoolean("claimed");

			if (claimedBoolean != null)
			{
				b_claimed = claimedBoolean.IsTrue();
			}

			b_value89 = LogicJSONHelper.GetBool(jsonObject, "value89");
			i_value96 = LogicJSONHelper.GetInt(jsonObject, "value96", 0);
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("title", new LogicJSONString(s_titleTID));
			jsonObject.Put("description", new LogicJSONString(s_descriptionTID));

			if (s_buttonTID != null)
			{
				jsonObject.Put("button", new LogicJSONString(s_buttonTID));
			}

			if (s_helpshiftLink != null)
			{
				jsonObject.Put("helpshift_url", new LogicJSONString(s_helpshiftLink));
			}

			if (s_urlLink != null)
			{
				jsonObject.Put("url", new LogicJSONString(s_urlLink));
			}

			if (i_diamondCount != 0)
			{
				jsonObject.Put("diamonds", new LogicJSONNumber(i_diamondCount));
			}

			if (b_supportMessage)
			{
				jsonObject.Put("support_msg", new LogicJSONBoolean(b_supportMessage));
			}

			if (b_claimed)
			{
				jsonObject.Put("claimed", new LogicJSONBoolean(b_claimed));
			}

			if (b_value89)
			{
				jsonObject.Put("value89", new LogicJSONBoolean(b_value89));
			}

			if (i_value96 != 0)
			{
				jsonObject.Put("value96", new LogicJSONNumber(i_value96));
			}
		}
	}
}