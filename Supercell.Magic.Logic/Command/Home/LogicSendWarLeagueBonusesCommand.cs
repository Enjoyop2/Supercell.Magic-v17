using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>The leader gives the bonuses of the war league to members.</summary>
	public sealed class LogicSendWarLeagueBonusesCommand : LogicCommand
	{
		private LogicLong m_warLeagueId;
		private LogicArrayList<LogicLong> m_playerIds;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_warLeagueId = stream.ReadLong();

			int count = LogicMath.Min(stream.ReadInt(), 50);

			if (count > 0)
			{
				m_playerIds = new LogicArrayList<LogicLong>(count);

				for (int i = 0; i < count; i++)
				{
					m_playerIds.Add(stream.ReadLong());
				}
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteLong(m_warLeagueId);

			encoder.WriteInt(m_playerIds != null ? m_playerIds.Size() : 0);

			for (int i = 0; m_playerIds != null && i < m_playerIds.Size(); i++)
			{
				encoder.WriteLong(m_playerIds[i]);
			}
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SEND_WAR_LEAGUE_BONUSES;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicSendWarLeagueBonusesCommand::execute (0x1008E0A6C)
			if (level.GetGameListener() == null)
			{
				return -1;
			}

			if (level.GetState() != 1)
			{
				return -2;
			}

			LogicAvatarAllianceRole allianceRole = level.GetPlayerAvatar().GetAllianceRole();

			if (allianceRole != LogicAvatarAllianceRole.CO_LEADER && allianceRole != LogicAvatarAllianceRole.LEADER)
			{
				return -3;
			}

			level.GetGameListener().StartSendWarLeagueBonuses(m_warLeagueId, m_playerIds);
			return 0;
		}
	}
}