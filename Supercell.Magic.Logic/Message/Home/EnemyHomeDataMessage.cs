using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Home;
using Supercell.Magic.Logic.Message.Alliance;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Message;

namespace Supercell.Magic.Logic.Message.Home
{
	public class EnemyHomeDataMessage : PiranhaMessage
	{
		public const int MESSAGE_TYPE = 21940;

		private int i_secondsSinceLastSave;
		private int i_secondsToLatestMaintenance;
		private int i_currentTimeInSecondsSinceEpoch;
		private LogicClientHome m_logicClientHome;
		private LogicClientAvatar m_ownerLogicClientAvatar;
		private LogicClientAvatar m_attackerLogicClientAvatar;
		private int i_attackSource;
		private int i_layoutType;
		private LogicLong m_avatarStreamEntryId;
		private CapitalLoadingContext m_capitalContext;
		private LogicData m_battleModifierData;

		public EnemyHomeDataMessage() : this(0)
		{
			// EnemyHomeDataMessage.
		}

		public EnemyHomeDataMessage(short messageVersion) : base(messageVersion)
		{
			i_secondsToLatestMaintenance = -1;
			i_currentTimeInSecondsSinceEpoch = -1;
			i_attackSource = -1;
		}

		public override void Decode()
		{
			base.Decode();

			i_secondsSinceLastSave = m_stream.ReadInt();
			i_secondsToLatestMaintenance = m_stream.ReadInt();
			i_currentTimeInSecondsSinceEpoch = m_stream.ReadInt();

			m_logicClientHome = new LogicClientHome();
			m_logicClientHome.Decode(m_stream);

			m_ownerLogicClientAvatar = new LogicClientAvatar();
			m_ownerLogicClientAvatar.Decode(m_stream);

			m_attackerLogicClientAvatar = new LogicClientAvatar();
			m_attackerLogicClientAvatar.Decode(m_stream);

			i_attackSource = m_stream.ReadInt();
			i_layoutType = m_stream.ReadInt();

			if (m_stream.ReadBoolean())
			{
				m_avatarStreamEntryId = m_stream.ReadLong();
			}

			if (m_stream.ReadBoolean())
			{
				m_capitalContext = new CapitalLoadingContext();
				m_capitalContext.Decode(m_stream);
			}

			if (!m_stream.IsAtEnd())
			{
				m_battleModifierData = ByteStreamHelper.ReadDataReference(m_stream, LogicDataType.BATTLE_MODIFIER);
			}
		}

		public override void Encode()
		{
			base.Encode();

			m_stream.WriteInt(i_secondsSinceLastSave);
			m_stream.WriteInt(i_secondsToLatestMaintenance);
			m_stream.WriteInt(i_currentTimeInSecondsSinceEpoch);
			m_logicClientHome.Encode(m_stream);
			m_ownerLogicClientAvatar.Encode(m_stream);
			m_attackerLogicClientAvatar.Encode(m_stream);
			m_stream.WriteInt(i_attackSource);
			m_stream.WriteInt(i_layoutType);

			if (m_avatarStreamEntryId != null)
			{
				m_stream.WriteBoolean(true);
				m_stream.WriteLong(m_avatarStreamEntryId);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}

			if (m_capitalContext != null)
			{
				m_stream.WriteBoolean(true);
				m_capitalContext.Encode(m_stream);
			}
			else
			{
				m_stream.WriteBoolean(false);
			}

			ByteStreamHelper.WriteDataReference(m_stream, m_battleModifierData);
		}

		public override short GetMessageType()
		{
			return EnemyHomeDataMessage.MESSAGE_TYPE;
		}

		public override int GetServiceNodeType()
		{
			return 10;
		}

		public override void Destruct()
		{
			base.Destruct();

			i_secondsSinceLastSave = 0;
			i_secondsToLatestMaintenance = -1;
			i_currentTimeInSecondsSinceEpoch = -1;
			m_logicClientHome = null;
			m_ownerLogicClientAvatar = null;
			m_attackerLogicClientAvatar = null;
			i_attackSource = -1;
			i_layoutType = 0;
			m_avatarStreamEntryId = null;
			m_capitalContext = null;
			m_battleModifierData = null;
		}

		public int GetSecondsSinceLastSave()
		{
			return i_secondsSinceLastSave;
		}

		public void SetSecondsSinceLastSave(int value)
		{
			i_secondsSinceLastSave = value;
		}

		public int GetSecondsToLatestMaintenance()
		{
			return i_secondsToLatestMaintenance;
		}

		public void SetSecondsToLatestMaintenance(int value)
		{
			i_secondsToLatestMaintenance = value;
		}

		public int GetCurrentTimeInSecondsSinceEpoch()
		{
			return i_currentTimeInSecondsSinceEpoch;
		}

		public void SetCurrentTimeInSecondsSinceEpoch(int value)
		{
			i_currentTimeInSecondsSinceEpoch = value;
		}

		public LogicClientHome RemoveLogicClientHome()
		{
			LogicClientHome tmp = m_logicClientHome;
			m_logicClientHome = null;
			return tmp;
		}

		public void SetLogicClientHome(LogicClientHome value)
		{
			m_logicClientHome = value;
		}

		public LogicClientAvatar RemoveOwnerLogicClientAvatar()
		{
			LogicClientAvatar tmp = m_ownerLogicClientAvatar;
			m_ownerLogicClientAvatar = null;
			return tmp;
		}

		public void SetOwnerLogicClientAvatar(LogicClientAvatar value)
		{
			m_ownerLogicClientAvatar = value;
		}

		public LogicClientAvatar RemoveAttackerLogicClientAvatar()
		{
			LogicClientAvatar tmp = m_attackerLogicClientAvatar;
			m_attackerLogicClientAvatar = null;
			return tmp;
		}

		public void SetAttackerLogicClientAvatar(LogicClientAvatar value)
		{
			m_attackerLogicClientAvatar = value;
		}

		public int GetAttackSource()
		{
			return i_attackSource;
		}

		public void SetAttackSource(int value)
		{
			i_attackSource = value;
		}

		public int GetLayoutType()
		{
			return i_layoutType;
		}

		public void SetLayoutType(int value)
		{
			i_layoutType = value;
		}

		public LogicLong RemoveAvatarStreamEntryId()
		{
			LogicLong tmp = m_avatarStreamEntryId;
			m_avatarStreamEntryId = null;
			return tmp;
		}

		public void SetAvatarStreamEntryId(LogicLong value)
		{
			m_avatarStreamEntryId = value;
		}

		public CapitalLoadingContext RemoveCapitalContext()
		{
			CapitalLoadingContext tmp = m_capitalContext;
			m_capitalContext = null;
			return tmp;
		}

		public void SetCapitalContext(CapitalLoadingContext value)
		{
			m_capitalContext = value;
		}

		public LogicData GetBattleModifierData()
		{
			return m_battleModifierData;
		}

		public void SetBattleModifierData(LogicData value)
		{
			m_battleModifierData = value;
		}
	}
}