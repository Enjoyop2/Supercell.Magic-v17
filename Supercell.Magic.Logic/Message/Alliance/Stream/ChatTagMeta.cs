using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class ChatTagMeta
	{
		private int m_value0;
		private bool m_value16;
		private LogicLong m_avatarId;

		public void Decode(ByteStream stream)
		{
			m_value0 = stream.ReadVInt();
			m_value16 = stream.ReadBoolean();

			m_avatarId = null;

			if (m_value0 == 0)
			{
				if (stream.ReadBoolean())
				{
					m_avatarId = stream.ReadLong();
				}
			}
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_value0);
			encoder.WriteBoolean(m_value16);

			if (m_value0 == 0)
			{
				encoder.WriteBoolean(m_avatarId != null);

				if (m_avatarId != null)
				{
					encoder.WriteLong(m_avatarId);
				}
			}
		}

		public void Destruct()
		{
			m_value0 = 0;
			m_value16 = false;
			m_avatarId = null;
		}

		public int GetValue0()
		{
			return m_value0;
		}

		public void SetValue0(int value)
		{
			m_value0 = value;
		}

		public bool GetValue16()
		{
			return m_value16;
		}

		public void SetValue16(bool value)
		{
			m_value16 = value;
		}

		public LogicLong GetAvatarId()
		{
			return m_avatarId;
		}

		public void SetAvatarId(LogicLong value)
		{
			m_avatarId = value;
		}

		public LogicJSONObject Save()
		{
			LogicJSONObject jsonObject = new LogicJSONObject();

			jsonObject.Put("value0", new LogicJSONNumber(m_value0));
			jsonObject.Put("value16", new LogicJSONBoolean(m_value16));

			if (m_avatarId != null)
			{
				jsonObject.Put("avatar_id_high", new LogicJSONNumber(m_avatarId.GetHigherInt()));
				jsonObject.Put("avatar_id_low", new LogicJSONNumber(m_avatarId.GetLowerInt()));
			}

			return jsonObject;
		}

		public void Load(LogicJSONObject jsonObject)
		{
			m_value0 = LogicJSONHelper.GetInt(jsonObject, "value0");
			m_value16 = LogicJSONHelper.GetBool(jsonObject, "value16");

			LogicJSONNumber avatarIdHighObject = jsonObject.GetJSONNumber("avatar_id_high");
			LogicJSONNumber avatarIdLowObject = jsonObject.GetJSONNumber("avatar_id_low");

			if (avatarIdHighObject != null && avatarIdLowObject != null)
			{
				m_avatarId = new LogicLong(avatarIdHighObject.GetIntValue(), avatarIdLowObject.GetIntValue());
			}
		}
	}
}