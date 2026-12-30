using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Json;

namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
	public class ChatStreamEntry : StreamEntry
	{
		private string m_message;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);
			m_message = stream.ReadString(900000);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);
			encoder.WriteString(m_message);
		}

		public override void Destruct()
		{
			base.Destruct();

			m_message = null;
		}

		public string GetMessage()
		{
			return m_message;
		}

		public void SetMessage(string value)
		{
			m_message = value;
		}

		public override bool IsReactable()
		{
			return true;
		}

		public override StreamEntryType GetStreamEntryType()
		{
			return StreamEntryType.CHAT;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = jsonObject.GetJSONObject("base");

			if (baseObject == null)
			{
				Debugger.Error("ChatStreamEntry::load base is NULL");
			}

			base.Load(baseObject);

			LogicJSONString messageObject = jsonObject.GetJSONString("message");

			if (messageObject != null)
			{
				m_message = messageObject.GetStringValue();
			}
		}

		public override void Save(LogicJSONObject jsonObject)
		{
			LogicJSONObject baseObject = new LogicJSONObject();

			base.Save(baseObject);

			jsonObject.Put("base", baseObject);
			jsonObject.Put("message", new LogicJSONString(m_message));
		}
	}
}