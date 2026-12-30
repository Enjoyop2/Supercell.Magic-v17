using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class AllianceEventStreamEntry : StreamEntry
	{
		private AllianceEventStreamEntryType m_eventType;
		private LogicLong m_eventAvatarId;
		private string m_eventAvatarName;

		public AllianceEventStreamEntry()
		{
			m_eventAvatarId = new LogicLong();
			m_eventAvatarName = string.Empty;
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_eventType = (AllianceEventStreamEntryType)stream.ReadInt();
			m_eventAvatarId = stream.ReadLong();
			m_eventAvatarName = stream.ReadStringReference(900000);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteInt((int)m_eventType);
			encoder.WriteLong(m_eventAvatarId);
			encoder.WriteStringReference(m_eventAvatarName);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_eventType = 0;
			m_eventAvatarId = new LogicLong();
			m_eventAvatarName = string.Empty;
		}

		public AllianceEventStreamEntryType GetEventType()
		{
			return m_eventType;
		}

		public void SetEventType(AllianceEventStreamEntryType value)
		{
			m_eventType = value;
		}

		public LogicLong GetEventAvatarId()
		{
			return m_eventAvatarId;
		}

		public void SetEventAvatarId(LogicLong value)
		{
			m_eventAvatarId = value;
		}

		public string GetEventAvatarName()
		{
			return m_eventAvatarName;
		}

		public void SetEventAvatarName(string value)
		{
			m_eventAvatarName = value;
		}

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.ALLIANCE_EVENT;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("AllianceEventStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			m_eventType = (AllianceEventStreamEntryType)jsonObject.GetJSONNumber("event_type").GetIntValue();

			LogicJSONNumber eventAvatarIdHighObject = jsonObject.GetJSONNumber("event_avatar_id_high");
			LogicJSONNumber eventAvatarIdLowObject = jsonObject.GetJSONNumber("event_avatar_id_low");

			if (eventAvatarIdHighObject != null && eventAvatarIdLowObject != null)
			{
				m_eventAvatarId = new LogicLong(eventAvatarIdHighObject.GetIntValue(), eventAvatarIdLowObject.GetIntValue());
				LogicJSONString eventAvatarNameObject = jsonObject.GetJSONString("event_avatar_name");

				if (eventAvatarNameObject != null)
				{
					m_eventAvatarName = eventAvatarNameObject.GetStringValue();
				}
			}
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("event_type", new LogicJSONNumber((int)m_eventType));

			if (!m_eventAvatarId.IsZero())
			{
				jsonObject.Put("event_avatar_id_high", new LogicJSONNumber(m_eventAvatarId.GetHigherInt()));
				jsonObject.Put("event_avatar_id_low", new LogicJSONNumber(m_eventAvatarId.GetLowerInt()));
				jsonObject.Put("event_avatar_name", new LogicJSONString(m_eventAvatarName));
			}
		}
	}
}