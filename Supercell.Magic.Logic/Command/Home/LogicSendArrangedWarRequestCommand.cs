using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Logic.GameObject.Component;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Command.Home
{
	public sealed class LogicSendArrangedWarRequestCommand : LogicCommand
	{
		private LogicArrayList<LogicLong> m_excludedPlayerIds;
		private LogicArrayList<LogicLong> m_includedPlayerIds;
		private LogicLong m_enemyClanId;
		private LogicData m_battleModifier;

		private string s_message;

		private int i_timeId1;
		private int i_timeId2;
		private int i_value56;

		public LogicSendArrangedWarRequestCommand()
		{
			m_excludedPlayerIds = new LogicArrayList<LogicLong>();
			m_includedPlayerIds = new LogicArrayList<LogicLong>();
		}

		public override void Decode(ByteStream stream)
		{
			base.Decode(stream);

			m_excludedPlayerIds = LogicStartAllianceWarCommand.DecodePlayerIds(stream, "Number of excluded players ({0}) is too high.");
			m_includedPlayerIds = LogicStartAllianceWarCommand.DecodePlayerIds(stream, "Number of included players ({0}) is too high.");
			m_enemyClanId = stream.ReadLong();
			i_timeId1 = stream.ReadInt();
			i_timeId2 = stream.ReadInt();
			i_value56 = stream.ReadInt();
			s_message = stream.ReadString(900000);
			m_battleModifier = ByteStreamHelper.ReadDataReference(stream, LogicDataType.BATTLE_MODIFIER);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			base.Encode(encoder);

			LogicStartAllianceWarCommand.EncodePlayerIds(encoder, m_excludedPlayerIds);
			LogicStartAllianceWarCommand.EncodePlayerIds(encoder, m_includedPlayerIds);
			encoder.WriteLong(m_enemyClanId);
			encoder.WriteInt(i_timeId1);
			encoder.WriteInt(i_timeId2);
			encoder.WriteInt(i_value56);
			encoder.WriteString(s_message);
			ByteStreamHelper.WriteDataReference(encoder, m_battleModifier);
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.SEND_ARRANGED_WAR_REQUEST;
		}

		public override void Destruct()
		{
			base.Destruct();

			m_excludedPlayerIds = null;
			m_includedPlayerIds = null;
			m_enemyClanId = null;
			m_battleModifier = null;
			s_message = null;
		}

		public override int Execute(LogicLevel level)
		{
			if (LogicStartAllianceWarCommand.HasTooManyPlayerIds(m_excludedPlayerIds, m_includedPlayerIds))
			{
				return -1;
			}

			if (m_enemyClanId == null)
			{
				return -4;
			}

			if (i_value56 != 1 && i_value56 != 2)
			{
				return -5;
			}

			if (m_battleModifier != null && !level.GetLiveGlobalManager().IsHardModeForWarEnabled())
			{
				return -6;
			}

			LogicAvatar homeOwnerAvatar = level.GetHomeOwnerAvatar();

			if (!homeOwnerAvatar.IsInAlliance())
			{
				return -2;
			}

			if (homeOwnerAvatar.GetAllianceRole() != LogicAvatarAllianceRole.LEADER && homeOwnerAvatar.GetAllianceRole() != LogicAvatarAllianceRole.CO_LEADER)
			{
				return -3;
			}

			LogicBuilding allianceCastle = level.GetGameObjectManagerAt(0).GetAllianceCastle();

			if (allianceCastle == null)
			{
				return -4;
			}

			LogicBunkerComponent bunkerComponent = allianceCastle.GetBunkerComponent();

			if (bunkerComponent == null || bunkerComponent.GetArrangedWarCooldownTime() != 0)
			{
				return -5;
			}

			bunkerComponent.StartArrangedWarCooldownTime();
			homeOwnerAvatar.GetChangeListener().StartArrangedWar(m_excludedPlayerIds, m_includedPlayerIds, m_enemyClanId, s_message,
																 i_timeId1, i_timeId2, i_value56, m_battleModifier);
			return 0;
		}
	}
}