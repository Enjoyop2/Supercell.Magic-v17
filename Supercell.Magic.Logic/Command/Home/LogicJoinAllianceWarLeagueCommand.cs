using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Debug;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	/// <summary>The clan takes part in the war league.</summary>
	public sealed class LogicJoinAllianceWarLeagueCommand : LogicCommand
	{
		private int i_value32;
		private LogicArrayList<LogicLong> m_excludedPlayerIds;
		private LogicArrayList<LogicLong> m_includedPlayerIds;

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			i_value32 = stream.ReadVInt();

			m_excludedPlayerIds = null;

			if (stream.ReadBoolean())
			{
				int count = stream.ReadVInt();

				if (count > 50)
				{
					Debugger.Error("Too many items in array decode, var:tmpvar__6");
				}

				m_excludedPlayerIds = new LogicArrayList<LogicLong>();

				for (int i = 0; i < count; i++)
				{
					m_excludedPlayerIds.Add(stream.ReadBoolean() ? stream.ReadLong() : null);
				}
			}

			m_includedPlayerIds = null;

			if (stream.ReadBoolean())
			{
				int count = stream.ReadVInt();

				if (count > 50)
				{
					Debugger.Error("Too many items in array decode, var:tmpvar__16");
				}

				m_includedPlayerIds = new LogicArrayList<LogicLong>();

				for (int i = 0; i < count; i++)
				{
					m_includedPlayerIds.Add(stream.ReadBoolean() ? stream.ReadLong() : null);
				}
			}
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			encoder.WriteVInt(i_value32);

			encoder.WriteBoolean(m_excludedPlayerIds != null);

			if (m_excludedPlayerIds != null)
			{
				encoder.WriteVInt(m_excludedPlayerIds.Size());

				for (int i = 0; i < m_excludedPlayerIds.Size(); i++)
				{
					encoder.WriteBoolean(m_excludedPlayerIds[i] != null);

					if (m_excludedPlayerIds[i] != null)
					{
						encoder.WriteLong(m_excludedPlayerIds[i]);
					}
				}
			}

			encoder.WriteBoolean(m_includedPlayerIds != null);

			if (m_includedPlayerIds != null)
			{
				encoder.WriteVInt(m_includedPlayerIds.Size());

				for (int i = 0; i < m_includedPlayerIds.Size(); i++)
				{
					encoder.WriteBoolean(m_includedPlayerIds[i] != null);

					if (m_includedPlayerIds[i] != null)
					{
						encoder.WriteLong(m_includedPlayerIds[i]);
					}
				}
			}
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.JOIN_ALLIANCE_WAR_LEAGUE;
		}

		public override int Execute(LogicLevel level)
		{
			// v17.360.13 LogicJoinAllianceWarLeagueCommand::execute (0x100884D3C)
			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

			if (!homeOwnerAvatar.IsInAlliance())
			{
				level.GetGameListener().StartAllianceWarFailed(5);
				return -1;
			}

			LogicAvatarAllianceRole allianceRole = homeOwnerAvatar.GetAllianceRole();

			if (allianceRole != LogicAvatarAllianceRole.CO_LEADER && allianceRole != LogicAvatarAllianceRole.LEADER)
			{
				level.GetGameListener().StartAllianceWarFailed(1);
				return -2;
			}

			homeOwnerAvatar.GetChangeListener().Slot872(i_value32, m_excludedPlayerIds, m_includedPlayerIds);
			return 0;
		}
	}
}