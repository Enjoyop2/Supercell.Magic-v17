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

		private string s_allianceName;

		private int i_allianceBadgeId;
		private int i_allianceExpLevel;
		private int i_allianceGamesTaskProgress;
		private int i_allianceGamesTaskExpirationTime;

		private bool b_allianceCreate;
		private bool b_allianceLeader;

		public override void Destruct()
		{
			base.Destruct();

			m_allianceId = null;
			s_allianceName = null;
			m_allianceGamesTask = null;
		}

		public override void Decode(ByteStream stream)
		{
			m_allianceId = stream.ReadLong();
			s_allianceName = stream.ReadString(900000);
			i_allianceBadgeId = stream.ReadInt();
			b_allianceCreate = stream.ReadBoolean();
			i_allianceExpLevel = stream.ReadInt();
			b_allianceLeader = stream.ReadBoolean();

			if (stream.ReadBoolean())
			{
				m_allianceGamesTask = new LogicTask();
				m_allianceGamesTask.Decode(stream);
				i_allianceGamesTaskProgress = stream.ReadInt();
				i_allianceGamesTaskExpirationTime = stream.ReadInt();
			}

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteLong(m_allianceId);
			encoder.WriteString(s_allianceName);
			encoder.WriteInt(i_allianceBadgeId);
			encoder.WriteBoolean(b_allianceCreate);
			encoder.WriteInt(i_allianceExpLevel);
			encoder.WriteBoolean(b_allianceLeader);

			encoder.WriteBoolean(m_allianceGamesTask != null);

			if (m_allianceGamesTask != null)
			{
				m_allianceGamesTask.Encode(encoder);
				encoder.WriteInt(i_allianceGamesTaskProgress);
				encoder.WriteInt(i_allianceGamesTaskExpirationTime);
			}

			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null)
			{
				if (b_allianceCreate)
				{
					LogicGlobals globals = LogicDataTables.GetGlobals();
					LogicResourceData resource = globals.GetAllianceCreateResourceData();

					int removeCount = LogicMath.Min(globals.GetAllianceCreateCost(), playerAvatar.GetResourceCount(resource));

					playerAvatar.CommodityCountChangeHelper(0, resource, -removeCount);
				}

				playerAvatar.SetAllianceId(m_allianceId.Clone());
				playerAvatar.SetAllianceName(s_allianceName);
				playerAvatar.SetAllianceBadgeInfo(i_allianceBadgeId);
				playerAvatar.SetAllianceExpLevel(i_allianceExpLevel);
				playerAvatar.SetAllianceRole(b_allianceLeader || b_allianceCreate ? LogicAvatarAllianceRole.LEADER : LogicAvatarAllianceRole.MEMBER);
				playerAvatar.SetAllianceGamesTask(m_allianceGamesTask);

				if (playerAvatar.GetAllianceGamesTaskProgress() != null)
				{
					playerAvatar.GetAllianceGamesTaskProgress().ExpirationTime = i_allianceGamesTaskExpirationTime;
					playerAvatar.GetAllianceGamesTaskProgress().Progress = i_allianceGamesTaskProgress;
				}

				playerAvatar.GetChangeListener().AllianceJoined(playerAvatar.GetAllianceId(), s_allianceName, i_allianceBadgeId, i_allianceExpLevel,
																playerAvatar.GetAllianceRole());

				LogicGameListener gameListener = level.GetGameListener();

				if (gameListener != null)
				{
					if (b_allianceCreate)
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
			s_allianceName = allianceName;
			i_allianceBadgeId = allianceBadgeId;
			i_allianceExpLevel = allianceExpLevel;
			b_allianceCreate = isNewAlliance;
		}

		public void SetAllianceGamesTask(LogicTask task) => m_allianceGamesTask = task;

		public void SetAllianceGamesTaskProgress(int progress) => i_allianceGamesTaskProgress = progress;

		public void SetAllianceGamesTaskExpirationTime(int time) => i_allianceGamesTaskExpirationTime = time;

		public LogicLong GetAllianceId()
		{
			return m_allianceId;
		}
	}
}