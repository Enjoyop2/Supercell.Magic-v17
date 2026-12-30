using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class JoinRequestAllianceStreamEntry : StreamEntry
	{
		private string s_message;
		private string s_responderName;
		private int i_state;
		private int i_value128;
		private LogicLong m_value136;

		public JoinRequestAllianceStreamEntry()
		{
			s_responderName = string.Empty;
			i_state = 1;
			i_value128 = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			s_message = stream.ReadString(900000);
			s_responderName = stream.ReadStringReference(900000);
			i_state = stream.ReadInt();
			i_value128 = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_value136 = stream.ReadLong();
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(s_message);
			encoder.WriteStringReference(s_responderName);
			encoder.WriteInt(i_state);
			encoder.WriteInt(i_value128);

			if (m_value136 != null)
			{
				encoder.WriteBoolean(true);
				encoder.WriteLong(m_value136);
			}
			else
			{
				encoder.WriteBoolean(false);
			}
		}

		public override void Destruct()
		{
			base.Destruct();

			s_message = null;
			s_responderName = string.Empty;
			i_state = 1;
			i_value128 = -1;
			m_value136 = null;
		}

		public string GetMessage()
		{
			return s_message;
		}

		public void SetMessage(string value)
		{
			s_message = value;
		}

		public string GetResponderName()
		{
			return s_responderName;
		}

		public void SetResponderName(string value)
		{
			s_responderName = value;
		}

		public int GetState()
		{
			return i_state;
		}

		public void SetState(int value)
		{
			i_state = value;
		}

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.JOIN_REQUEST;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("JoinRequestAllianceStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			s_message = jsonObject.GetJSONString("message").GetStringValue();
			i_state = jsonObject.GetJSONNumber("state").GetIntValue();

			if (i_state != 1)
			{
				s_responderName = jsonObject.GetJSONString("responder_name").GetStringValue();
			}

			i_value128 = LogicJSONHelper.GetInt(jsonObject, "value128", -1, false);

			LogicJSONNumber value136HighObject = jsonObject.GetJSONNumber("value136_high");

			if (value136HighObject != null)
			{
				m_value136 = new LogicLong(value136HighObject.GetIntValue(), jsonObject.GetJSONNumber("value136_low").GetIntValue());
			}
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("message", new LogicJSONString(s_message));
			jsonObject.Put("state", new LogicJSONNumber(i_state));

			if (i_state != 1)
			{
				jsonObject.Put("responder_name", new LogicJSONString(s_responderName));
			}

			jsonObject.Put("value128", new LogicJSONNumber(i_value128));

			if (m_value136 != null)
			{
				jsonObject.Put("value136_high", new LogicJSONNumber(m_value136.GetHigherInt()));
				jsonObject.Put("value136_low", new LogicJSONNumber(m_value136.GetLowerInt()));
			}
		}
	}
}