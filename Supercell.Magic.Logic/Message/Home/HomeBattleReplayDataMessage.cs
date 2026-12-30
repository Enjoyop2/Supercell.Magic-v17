using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class HomeBattleReplayDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 20537;

		private byte[] m_compressedReplayDataJSON;

		public HomeBattleReplayDataMessage() : this(0)
		{
			// HomeBattleReplayDataMessage.
		}

		public HomeBattleReplayDataMessage(short messageVersion) : base(messageVersion)
		{
			// HomeBattleReplayDataMessage.
		}

		public override void Decode()
		{
			base.Decode();
			m_compressedReplayDataJSON = m_stream.ReadBytes(m_stream.ReadBytesLength(), 900000);
		}

		public override void Encode()
		{
			base.Encode();
			m_stream.WriteBytes(m_compressedReplayDataJSON, GetCompressedReplayDataJSONLength());
		}

		public override short GetMessageType()
		{
			return HomeBattleReplayDataMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 9;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_compressedReplayDataJSON = null;
		}

		public byte[] RemoveCompressedReplayDataJSON()
		{
			byte[] tmp = m_compressedReplayDataJSON;
			m_compressedReplayDataJSON = null;
			return tmp;
		}

		public void SetCompressedReplayDataJSON(byte[] value)
		{
			m_compressedReplayDataJSON = value;
		}

		public int GetCompressedReplayDataJSONLength()
		{
			return m_compressedReplayDataJSON != null ? m_compressedReplayDataJSON.Length : 0;
		}
	}
}