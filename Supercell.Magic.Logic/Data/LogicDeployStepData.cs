using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public sealed class LogicDeployStepData : LogicData
	{
		private int m_radius;
		private bool m_waitUntilDestroyed;
		private int m_duration;
		private bool m_forceLocation;
		private bool m_showObject;
		private bool m_useAbility;
		private bool m_waitForMoveCommand;
		private bool m_forceType;
		private string m_value136 = string.Empty;
		private LogicData m_deployType;
		private int m_slowdownPercentage;
		private bool m_forceExactLocation;
		private int m_objectGID;
		private bool m_pauseGame;
		private readonly LogicArrayList<int> m_posX = new();
		private readonly LogicArrayList<int> m_posY = new();
		private readonly LogicArrayList<int> m_deployCount = new();

		public LogicDeployStepData() : this(null, null)
		{
		}

		public LogicDeployStepData(CSVRow row, LogicDataTable table) : base(row, table)
		{
		}

		public override void CreateReferences()
		{
			base.CreateReferences();
			// The campaign parser copies the row TID to offset 136 before releasing the CSV (0x1009E11B0).
			m_value136 = GetTID();
			for (int i = 0; i < GetArraySize("DeployCount"); i++)
			{
				m_posX.Add(GetIntegerValue("PosX", i));
				m_posY.Add(GetIntegerValue("PosY", i));
				m_deployCount.Add(GetIntegerValue("DeployCount", i));
			}

			m_radius = (GetIntegerValue("Radius", 0) << 9) / 100;
			string name = GetValue("DeployType", 0);
			if (!string.IsNullOrEmpty(name))
			{
				bool capital = GetBooleanValue("IsCapital", 0);
				m_deployType = LogicDataTables.GetTable(capital ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER).GetDataByName(name, null) ??
									LogicDataTables.GetTable(capital ? LogicDataType.CAPITAL_SPELL : LogicDataType.SPELL).GetDataByName(name, null) ??
									(capital ? null : LogicDataTables.GetHeroByName(name, null));
			}

			int slowdown = GetIntegerValue("SlowdownPercentage", 0);
			m_slowdownPercentage = slowdown == 0 ? 100 : LogicMath.Clamp(slowdown, 10, 100);
			m_duration = GetIntegerValue("Duration", 0);
			m_objectGID = GetIntegerValue("ObjectGID", 0);
			m_waitUntilDestroyed = GetBooleanValue("WaitUntilDestroyed", 0);
			m_forceLocation = GetBooleanValue("ForceLocation", 0);
			m_showObject = GetBooleanValue("ShowObject", 0);
			m_useAbility = GetBooleanValue("UseAbility", 0);
			m_waitForMoveCommand = GetBooleanValue("WaitForMoveCommand", 0);
			m_forceType = GetBooleanValue("ForceType", 0);
			m_forceExactLocation = GetBooleanValue("ForceExactLocation", 0);
			m_pauseGame = GetBooleanValue("PauseGame", 0);
			m_forceLocation |= m_forceExactLocation;
		}

		// LogicDeployStepData::createReferences2 (0x100A27EF4).
		public override void CreateReferences2()
		{
			if (!m_useAbility || m_deployType is not LogicCombatItemData item)
				return;

			int type = item.GetCombatItemType();
			m_useAbility = type == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO ||
								type == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE && ((LogicCharacterData)item).HasSpecialAbilities(0);
		}

		// LogicDeployStepData::clone (0x100A28A2C) copies the wire fields without the source CSV.
		public LogicDeployStepData Clone()
		{
			var copy = new LogicDeployStepData
			{
				m_radius = m_radius,
				m_waitUntilDestroyed = m_waitUntilDestroyed,
				m_duration = m_duration,
				m_forceLocation = m_forceLocation,
				m_showObject = m_showObject,
				m_useAbility = m_useAbility,
				m_waitForMoveCommand = m_waitForMoveCommand,
				m_forceType = m_forceType,
				m_value136 = m_value136,
				m_deployType = m_deployType,
				m_slowdownPercentage = m_slowdownPercentage,
				m_forceExactLocation = m_forceExactLocation,
				m_objectGID = m_objectGID,
				m_pauseGame = m_pauseGame
			};
			copy.m_posX.AddAll(m_posX);
			copy.m_posY.AddAll(m_posY);
			copy.m_deployCount.AddAll(m_deployCount);
			return copy;
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(m_radius);
			encoder.WriteBoolean(m_waitUntilDestroyed);
			encoder.WriteVInt(m_duration);
			encoder.WriteBoolean(m_forceLocation);
			encoder.WriteBoolean(m_showObject);
			encoder.WriteBoolean(m_useAbility);
			encoder.WriteBoolean(m_waitForMoveCommand);
			encoder.WriteBoolean(m_forceType);
			encoder.WriteString(m_value136);
			ByteStreamHelper.WriteDataReference(encoder, m_deployType);
			encoder.WriteVInt(m_slowdownPercentage);
			encoder.WriteBoolean(m_forceExactLocation);
			encoder.WriteVInt(m_objectGID);
			encoder.WriteBoolean(m_pauseGame);
			ByteStreamHelper.WriteIntArrayList(encoder, m_posX);
			ByteStreamHelper.WriteIntArrayList(encoder, m_posY);
			ByteStreamHelper.WriteIntArrayList(encoder, m_deployCount);
		}

		public void Decode(ByteStream stream)
		{
			m_radius = stream.ReadVInt();
			m_waitUntilDestroyed = stream.ReadBoolean();
			m_duration = stream.ReadVInt();
			m_forceLocation = stream.ReadBoolean();
			m_showObject = stream.ReadBoolean();
			m_useAbility = stream.ReadBoolean();
			m_waitForMoveCommand = stream.ReadBoolean();
			m_forceType = stream.ReadBoolean();
			m_value136 = stream.ReadString(32);
			m_deployType = ByteStreamHelper.ReadDataReference(stream);
			m_slowdownPercentage = stream.ReadVInt();
			m_forceExactLocation = stream.ReadBoolean();
			m_objectGID = stream.ReadVInt();
			m_pauseGame = stream.ReadBoolean();
			ByteStreamHelper.ReadIntArrayList(stream, m_posX);
			ByteStreamHelper.ReadIntArrayList(stream, m_posY);
			ByteStreamHelper.ReadIntArrayList(stream, m_deployCount);
		}
	}
}