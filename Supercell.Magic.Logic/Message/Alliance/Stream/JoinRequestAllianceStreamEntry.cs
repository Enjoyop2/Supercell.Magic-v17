using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class JoinRequestAllianceStreamEntry : StreamEntry
	{
		private string m_message;
		private string m_responderName;
		private int m_state;
		private int m_value128;
		private LogicLong m_value136;

		public JoinRequestAllianceStreamEntry()
		{
			m_responderName = string.Empty;
			m_state = 1;
			m_value128 = -1;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_message = stream.ReadString(900000);
			m_responderName = stream.ReadStringReference(900000);
			m_state = stream.ReadInt();
			m_value128 = stream.ReadInt();

			if (stream.ReadBoolean())
			{
				m_value136 = stream.ReadLong();
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteString(m_message);
			encoder.WriteStringReference(m_responderName);
			encoder.WriteInt(m_state);
			encoder.WriteInt(m_value128);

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

			m_message = null;
			m_responderName = string.Empty;
			m_state = 1;
			m_value128 = -1;
			m_value136 = null;
		}

		public string GetMessage()
		{
			return m_message;
		}

		public void SetMessage(string value)
		{
			m_message = value;
		}

		public string GetResponderName()
		{
			return m_responderName;
		}

		public void SetResponderName(string value)
		{
			m_responderName = value;
		}

		public int GetState()
		{
			return m_state;
		}

		public void SetState(int value)
		{
			m_state = value;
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

			m_message = jsonObject.GetJSONString("message").GetStringValue();
			m_state = jsonObject.GetJSONNumber("state").GetIntValue();

			if (m_state != 1)
			{
				m_responderName = jsonObject.GetJSONString("responder_name").GetStringValue();
			}

			m_value128 = LogicJSONHelper.GetInt(jsonObject, "value128", -1, false);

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
			jsonObject.Put("message", new LogicJSONString(m_message));
			jsonObject.Put("state", new LogicJSONNumber(m_state));

			if (m_state != 1)
			{
				jsonObject.Put("responder_name", new LogicJSONString(m_responderName));
			}

			jsonObject.Put("value128", new LogicJSONNumber(m_value128));

			if (m_value136 != null)
			{
				jsonObject.Put("value136_high", new LogicJSONNumber(m_value136.GetHigherInt()));
				jsonObject.Put("value136_low", new LogicJSONNumber(m_value136.GetLowerInt()));
			}
		}
	}
}