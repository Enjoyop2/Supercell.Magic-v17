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

		private int i_secondsSinceLastMaintenance;
		private int i_currentTimestamp;
		private int i_secondsSinceLastSave;
		private int i_reengagementSeconds;

		private int i_mapId;
		private int i_layoutId;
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
			i_secondsSinceLastSave = m_stream.ReadInt();
			i_secondsSinceLastMaintenance = m_stream.ReadInt();
			i_currentTimestamp = m_stream.ReadInt();

			m_logicClientHome = new LogicClientHome();
			m_logicClientHome.Decode(m_stream);
			m_logicClientAvatar = new LogicClientAvatar();
			m_logicClientAvatar.Decode(m_stream);

			i_mapId = m_stream.ReadInt();
			i_layoutId = m_stream.ReadInt();

			this.HomeValue192 = m_stream.ReadLongLong();
			this.HomeValue200 = m_stream.ReadLongLong();
			this.HomeValue208 = m_stream.ReadLongLong();

			i_reengagementSeconds = m_stream.ReadInt();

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
			m_stream.WriteInt(i_secondsSinceLastSave);
			m_stream.WriteInt(i_secondsSinceLastMaintenance);
			m_stream.WriteInt(i_currentTimestamp);

			m_logicClientHome.Encode(m_stream);
			m_logicClientAvatar.Encode(m_stream);

			m_stream.WriteInt(i_mapId);
			m_stream.WriteInt(i_layoutId);

			m_stream.WriteLongLong(this.HomeValue192);
			m_stream.WriteLongLong(this.HomeValue200);
			m_stream.WriteLongLong(this.HomeValue208);

			m_stream.WriteInt(i_reengagementSeconds);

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
			return i_currentTimestamp;
		}

		public void SetCurrentTimestamp(int value)
		{
			i_currentTimestamp = value;
		}

		public int GetSecondsSinceLastSave()
		{
			return i_secondsSinceLastSave;
		}

		public void SetSecondsSinceLastSave(int value)
		{
			i_secondsSinceLastSave = value;
		}

		public int GetSecondsSinceLastMaintenance()
		{
			return i_secondsSinceLastMaintenance;
		}

		public void SetSecondsSinceLastMaintenance(int value)
		{
			i_secondsSinceLastMaintenance = value;
		}

		public int GetReengagementSeconds()
		{
			return i_reengagementSeconds;
		}

		public void SetReengagementSeconds(int value)
		{
			i_reengagementSeconds = value;
		}

		public int GetMapId()
		{
			return i_mapId;
		}

		public void SetMapId(int value)
		{
			i_mapId = value;
		}

		public int GetLayoutId()
		{
			return i_layoutId;
		}

		public void SetLayoutId(int value)
		{
			i_layoutId = value;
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