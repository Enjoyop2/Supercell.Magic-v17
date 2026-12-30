using Supercell.Magic.Logic.Avatar;
using Supercell.Magic.Logic.Data;
using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Logic.Level;
using Supercell.Magic.Titan.DataStream;

namespace Supercell.Magic.Logic.Command.Server
{
	public class LogicAllianceUnitReceivedCommand : LogicServerCommand
	{
		private LogicCombatItemData m_unitData;

		private int i_upgLevel;
		private string s_senderName;

		public void SetData(string senderName, LogicCombatItemData data, int upgLevel)
		{
			s_senderName = senderName;
			m_unitData = data;
			i_upgLevel = upgLevel;
		}

		public override void Destruct()
		{
			base.Destruct();
			m_unitData = null;
		}

		public override void Decode(ByteStream stream)
		{
			s_senderName = stream.ReadString(900000);
			int combatItemType = stream.ReadInt();
			m_unitData = (LogicCombatItemData)ByteStreamHelper.ReadDataReference(
				stream, combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_CHARACTER || combatItemType == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE
					? LogicDataType.CHARACTER
					: LogicDataType.SPELL);
			i_upgLevel = stream.ReadInt();

			base.Decode(stream);
		}

		public override void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteString(s_senderName);
			encoder.WriteInt(m_unitData.GetCombatItemType());
			ByteStreamHelper.WriteDataReference(encoder, m_unitData);
			encoder.WriteInt(i_upgLevel);

			base.Encode(encoder);
		}

		public override int Execute(LogicLevel level)
		{
			LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

			if (playerAvatar != null)
			{
				if (m_unitData != null)
				{
					playerAvatar.AddAllianceUnit(m_unitData, i_upgLevel);
					playerAvatar.GetChangeListener().AllianceUnitAdded(m_unitData, i_upgLevel);
					level.GetGameListener().UnitReceivedFromAlliance(s_senderName, m_unitData, i_upgLevel);

					if (level.GetState() == 1 || level.GetState() == 3)
					{
						level.GetComponentManagerById(0).AddAvatarAllianceUnitsToCastle();
					}

					return 0;
				}
			}

			return -1;
		}

		public override LogicCommandType GetCommandType()
		{
			return LogicCommandType.ALLIANCE_UNIT_RECEIVED;
		}
	}
}