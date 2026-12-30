using System;
using System.IO;

using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class OwnHomeDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 25195;

		private int m_secondsSinceLastMaintenance;
		private int m_currentTimestamp;
		private int m_secondsSinceLastSave;
		private int m_reengagementSeconds;

		private int m_mapId;
		private int m_layoutId;
		public LegendsMatchmakingInfo LegendsMatchmakingInfo;
		public long HomeValue192
		{
			get; set;
		}
		public long HomeValue200
		{
			get; set;
		}
		public long HomeValue208
		{
			get; set;
		}
		public int[] ExtraInts { get; set; } = Array.Empty<int>();

		private LogicClientAvatar m_logicClientAvatar;
		private LogicClientHome m_logicClientHome;

		public OwnHomeDataMessage() : this(0)
		{
			// OwnHomeDataMessage.
		}

		public OwnHomeDataMessage(short messageVersion) : base(messageVersion)
		{
			// OwnHomeDataMessage.
		}

		public override void Decode()
		{
			base.Decode();

			// Matches v17.360.13 OwnHomeDataMessage::decode (0x100da3b88)
			m_secondsSinceLastSave = m_stream.ReadInt();
			m_secondsSinceLastMaintenance = m_stream.ReadInt();
			m_currentTimestamp = m_stream.ReadInt();

			m_logicClientHome = new LogicClientHome();
			m_logicClientHome.Decode(m_stream);
			m_logicClientAvatar = new LogicClientAvatar();
			m_logicClientAvatar.Decode(m_stream);

			m_mapId = m_stream.ReadInt();
			m_layoutId = m_stream.ReadInt();

			this.HomeValue192 = m_stream.ReadLongLong();
			this.HomeValue200 = m_stream.ReadLongLong();
			this.HomeValue208 = m_stream.ReadLongLong();

			m_reengagementSeconds = m_stream.ReadInt();

			if (m_logicClientAvatar.GetMatchmakingType() == 1)
			{
				LegendsMatchmakingInfo = new LegendsMatchmakingInfo();
				LegendsMatchmakingInfo.Decode(m_stream);
			}
			else
			{
				LegendsMatchmakingInfo = null;
			}

			int extraIntCount = Math.Clamp(m_stream.ReadInt(), 0, 1000);
			if (extraIntCount > (m_stream.GetLength() - m_stream.GetOffset()) / sizeof(int))
				throw new InvalidDataException("Invalid OwnHomeDataMessage extra integer count.");

			this.ExtraInts = new int[extraIntCount];
			for (int i = 0; i < extraIntCount; i++)
				this.ExtraInts[i] = m_stream.ReadInt();
		}

		public override void Encode()
		{
			base.Encode();

			// Matches v17.360.13 OwnHomeDataMessage::encode (0x100da3a84)
			m_stream.WriteInt(m_secondsSinceLastSave);
			m_stream.WriteInt(m_secondsSinceLastMaintenance);
			m_stream.WriteInt(m_currentTimestamp);

			m_logicClientHome.Encode(m_stream);
			m_logicClientAvatar.Encode(m_stream);

			m_stream.WriteInt(m_mapId);
			m_stream.WriteInt(m_layoutId);

			m_stream.WriteLongLong(this.HomeValue192);
			m_stream.WriteLongLong(this.HomeValue200);
			m_stream.WriteLongLong(this.HomeValue208);

			m_stream.WriteInt(m_reengagementSeconds);

			if (m_logicClientAvatar.GetMatchmakingType() == 1)
			{
				LegendsMatchmakingInfo.Encode(m_stream);
			}

			int extraIntCount = this.ExtraInts?.Length ?? 0;
			m_stream.WriteInt(extraIntCount);
			for (int i = 0; i < extraIntCount; i++)
				m_stream.WriteInt(this.ExtraInts[i]);
		}

		public override short GetMessageType()
		{
			return OwnHomeDataMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_logicClientHome = null;
			m_logicClientAvatar = null;
		}

		public int GetCurrentTimestamp()
		{
			return m_currentTimestamp;
		}

		public void SetCurrentTimestamp(int value)
		{
			m_currentTimestamp = value;
		}

		public int GetSecondsSinceLastSave()
		{
			return m_secondsSinceLastSave;
		}

		public void SetSecondsSinceLastSave(int value)
		{
			m_secondsSinceLastSave = value;
		}

		public int GetSecondsSinceLastMaintenance()
		{
			return m_secondsSinceLastMaintenance;
		}

		public void SetSecondsSinceLastMaintenance(int value)
		{
			m_secondsSinceLastMaintenance = value;
		}

		public int GetReengagementSeconds()
		{
			return m_reengagementSeconds;
		}

		public void SetReengagementSeconds(int value)
		{
			m_reengagementSeconds = value;
		}

		public int GetMapId()
		{
			return m_mapId;
		}

		public void SetMapId(int value)
		{
			m_mapId = value;
		}

		public int GetLayoutId()
		{
			return m_layoutId;
		}

		public void SetLayoutId(int value)
		{
			m_layoutId = value;
		}

		public LogicClientHome RemoveLogicClientHome()
		{
			LogicClientHome tmp = m_logicClientHome;
			m_logicClientHome = null;
			return tmp;
		}

		public void SetLogicClientHome(LogicClientHome logicClientHome)
		{
			m_logicClientHome = logicClientHome;
		}

		public LogicClientAvatar RemoveLogicClientAvatar()
		{
			LogicClientAvatar tmp = m_logicClientAvatar;
			m_logicClientAvatar = null;
			return tmp;
		}

		public void SetLogicClientAvatar(LogicClientAvatar logicClientAvatar)
		{
			m_logicClientAvatar = logicClientAvatar;
		}
	}
}