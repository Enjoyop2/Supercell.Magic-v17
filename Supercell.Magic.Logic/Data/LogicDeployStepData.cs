using Supercell.Magic.Logic.Helper;
using Supercell.Magic.Titan.CSV;
using Supercell.Magic.Titan.DataStream;
using Supercell.Magic.Titan.Math;
using Supercell.Magic.Titan.Util;

namespace Supercell.Magic.Logic.Data
{
	public sealed class LogicDeployStepData : LogicData
	{
		private int i_radius;
		private bool b_waitUntilDestroyed;
		private int i_duration;
		private bool b_forceLocation;
		private bool b_showObject;
		private bool b_useAbility;
		private bool b_waitForMoveCommand;
		private bool b_forceType;
		private string m_value136 = string.Empty;
		private LogicData m_deployType;
		private int i_slowdownPercentage;
		private bool b_forceExactLocation;
		private int i_objectGID;
		private bool b_pauseGame;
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

			i_radius = (GetIntegerValue("Radius", 0) << 9) / 100;
			string name = GetValue("DeployType", 0);
			if (!string.IsNullOrEmpty(name))
			{
				bool capital = GetBooleanValue("IsCapital", 0);
				m_deployType = LogicDataTables.GetTable(capital ? LogicDataType.CAPITAL_CHARACTER : LogicDataType.CHARACTER).GetDataByName(name, null) ??
									LogicDataTables.GetTable(capital ? LogicDataType.CAPITAL_SPELL : LogicDataType.SPELL).GetDataByName(name, null) ??
									(capital ? null : LogicDataTables.GetHeroByName(name, null));
			}

			int slowdown = GetIntegerValue("SlowdownPercentage", 0);
			i_slowdownPercentage = slowdown == 0 ? 100 : LogicMath.Clamp(slowdown, 10, 100);
			i_duration = GetIntegerValue("Duration", 0);
			i_objectGID = GetIntegerValue("ObjectGID", 0);
			b_waitUntilDestroyed = GetBooleanValue("WaitUntilDestroyed", 0);
			b_forceLocation = GetBooleanValue("ForceLocation", 0);
			b_showObject = GetBooleanValue("ShowObject", 0);
			b_useAbility = GetBooleanValue("UseAbility", 0);
			b_waitForMoveCommand = GetBooleanValue("WaitForMoveCommand", 0);
			b_forceType = GetBooleanValue("ForceType", 0);
			b_forceExactLocation = GetBooleanValue("ForceExactLocation", 0);
			b_pauseGame = GetBooleanValue("PauseGame", 0);
			b_forceLocation |= b_forceExactLocation;
		}

		// LogicDeployStepData::createReferences2 (0x100A27EF4).
		public override void CreateReferences2()
		{
			if (!b_useAbility || m_deployType is not LogicCombatItemData item)
				return;

			int type = item.GetCombatItemType();
			b_useAbility = type == LogicCombatItemData.COMBAT_ITEM_TYPE_HERO ||
								type == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE && ((LogicCharacterData)item).HasSpecialAbilities(0);
		}

		// LogicDeployStepData::clone (0x100A28A2C) copies the wire fields without the source CSV.
		public LogicDeployStepData Clone()
		{
			var copy = new LogicDeployStepData
			{
				i_radius = i_radius,
				b_waitUntilDestroyed = b_waitUntilDestroyed,
				i_duration = i_duration,
				b_forceLocation = b_forceLocation,
				b_showObject = b_showObject,
				b_useAbility = b_useAbility,
				b_waitForMoveCommand = b_waitForMoveCommand,
				b_forceType = b_forceType,
				m_value136 = m_value136,
				m_deployType = m_deployType,
				i_slowdownPercentage = i_slowdownPercentage,
				b_forceExactLocation = b_forceExactLocation,
				i_objectGID = i_objectGID,
				b_pauseGame = b_pauseGame
			};
			copy.m_posX.AddAll(m_posX);
			copy.m_posY.AddAll(m_posY);
			copy.m_deployCount.AddAll(m_deployCount);
			return copy;
		}

		public void Encode(ChecksumEncoder encoder)
		{
			encoder.WriteVInt(i_radius);
			encoder.WriteBoolean(b_waitUntilDestroyed);
			encoder.WriteVInt(i_duration);
			encoder.WriteBoolean(b_forceLocation);
			encoder.WriteBoolean(b_showObject);
			encoder.WriteBoolean(b_useAbility);
			encoder.WriteBoolean(b_waitForMoveCommand);
			encoder.WriteBoolean(b_forceType);
			encoder.WriteString(m_value136);
			ByteStreamHelper.WriteDataReference(encoder, m_deployType);
			encoder.WriteVInt(i_slowdownPercentage);
			encoder.WriteBoolean(b_forceExactLocation);
			encoder.WriteVInt(i_objectGID);
			encoder.WriteBoolean(b_pauseGame);
			ByteStreamHelper.WriteIntArrayList(encoder, m_posX);
			ByteStreamHelper.WriteIntArrayList(encoder, m_posY);
			ByteStreamHelper.WriteIntArrayList(encoder, m_deployCount);
		}

		public void Decode(ByteStream stream)
		{
			i_radius = stream.ReadVInt();
			b_waitUntilDestroyed = stream.ReadBoolean();
			i_duration = stream.ReadVInt();
			b_forceLocation = stream.ReadBoolean();
			b_showObject = stream.ReadBoolean();
			b_useAbility = stream.ReadBoolean();
			b_waitForMoveCommand = stream.ReadBoolean();
			b_forceType = stream.ReadBoolean();
			m_value136 = stream.ReadString(32);
			m_deployType = ByteStreamHelper.ReadDataReference(stream);
			i_slowdownPercentage = stream.ReadVInt();
			b_forceExactLocation = stream.ReadBoolean();
			i_objectGID = stream.ReadVInt();
			b_pauseGame = stream.ReadBoolean();
			ByteStreamHelper.ReadIntArrayList(stream, m_posX);
			ByteStreamHelper.ReadIntArrayList(stream, m_posY);
			ByteStreamHelper.ReadIntArrayList(stream, m_deployCount);
		}
	}
}