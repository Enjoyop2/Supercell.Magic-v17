using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Logic.Mode;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicJoinAllianceCommand : LogicServerCommand
	{
		private LogicLong m_allianceId;
		private LogicTask m_allianceGamesTask;

		private string m_allianceName;

		private int m_allianceBadgeId;
		private int m_allianceExpLevel;
		private int m_allianceGamesTaskProgress;
		private int m_allianceGamesTaskExpirationTime;

		private bool m_allianceCreate;
		private bool m_allianceLeader;

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
			m_allianceName = null;
			m_allianceGamesTask = null;
		}

		public override void Decode(ByteStream stream)
		{
			m_allianceId = stream.ReadLong();
			m_allianceName = stream.ReadString(900000);
			m_allianceBadgeId = stream.ReadInt();
			m_allianceCreate = stream.ReadBoolean();
			m_allianceExpLevel = stream.ReadInt();
			m_allianceLeader = stream.ReadBoolean();

			if (stream.ReadBoolean())
			{
				m_allianceGamesTask = new LogicTask();
				m_allianceGamesTask.Decode(stream);
				m_allianceGamesTaskProgress = stream.ReadInt();
				m_allianceGamesTaskExpirationTime = stream.ReadInt();
			}

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteLong(m_allianceId);
			encoder.WriteString(m_allianceName);
			encoder.WriteInt(m_allianceBadgeId);
			encoder.WriteBoolean(m_allianceCreate);
			encoder.WriteInt(m_allianceExpLevel);
			encoder.WriteBoolean(m_allianceLeader);

			encoder.WriteBoolean(m_allianceGamesTask != null);

			if (m_allianceGamesTask != null)
			{
				m_allianceGamesTask.Encode(encoder);
				encoder.WriteInt(m_allianceGamesTaskProgress);
				encoder.WriteInt(m_allianceGamesTaskExpirationTime);
			}

			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null)
			{
				if (m_allianceCreate)
				{
					LogicGlobals globals = LogicDataTables.GetGlobals();
					LogicResourceData resource = globals.GetAllianceCreateResourceData();

					int removeCount = LogicMath.Min(globals.GetAllianceCreateCost(), playerAvatar.GetResourceCount(resource));

					playerAvatar.CommodityCountChangeHelper(0, resource, -removeCount);
				}

				playerAvatar.SetAllianceId(m_allianceId.Clone());
				playerAvatar.SetAllianceName(m_allianceName);
				playerAvatar.SetAllianceBadgeInfo(m_allianceBadgeId);
				playerAvatar.SetAllianceExpLevel(m_allianceExpLevel);
				playerAvatar.SetAllianceRole(m_allianceLeader || m_allianceCreate ? LogicAvatarAllianceRole.LEADER : LogicAvatarAllianceRole.MEMBER);
				playerAvatar.SetAllianceGamesTask(m_allianceGamesTask);

				if (playerAvatar.GetAllianceGamesTaskProgress() != null)
				{
					playerAvatar.GetAllianceGamesTaskProgress().ExpirationTime = m_allianceGamesTaskExpirationTime;
					playerAvatar.GetAllianceGamesTaskProgress().Progress = m_allianceGamesTaskProgress;
				}

				playerAvatar.GetChangeListener().AllianceJoined(playerAvatar.GetAllianceId(), m_allianceName, m_allianceBadgeId, m_allianceExpLevel,
																playerAvatar.GetAllianceRole());

				LogicGameListener gameListener = level.GetGameListener();

				if (gameListener != null)
				{
					if (m_allianceCreate)
					{
						gameListener.AllianceCreated();
					}
					else
					{
						gameListener.AllianceJoined();
					}
				}

				level.GetOfferManager().RefreshStatus();
				level.GetActionsTracker().RefreshStatus();
				playerAvatar.SetVariableByName("ClanChatRulesVersion", 0);
				playerAvatar.SetVariableByName("ClanChatRulesVersionTimestamp", 0);

				return 0;
			}

			return -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.JOIN_ALLIANCE;
		}

		public void SetAllianceData(LogicLong allianceId, string allianceName, int allianceBadgeId, int allianceExpLevel, bool isNewAlliance)
		{
			m_allianceId = allianceId;
			m_allianceName = allianceName;
			m_allianceBadgeId = allianceBadgeId;
			m_allianceExpLevel = allianceExpLevel;
			m_allianceCreate = isNewAlliance;
		}

		public void SetAllianceGamesTask(LogicTask task) => m_allianceGamesTask = task;

		public void SetAllianceGamesTaskProgress(int progress) => m_allianceGamesTaskProgress = progress;

		public void SetAllianceGamesTaskExpirationTime(int time) => m_allianceGamesTaskExpirationTime = time;

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}
	}
}