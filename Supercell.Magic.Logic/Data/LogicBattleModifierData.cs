using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>A battle modifier (hard mode): every row of it changes the damage and the hitpoints of one group of objects of one side.</summary>
	public class LogicBattleModifierData : LogicData
	{
		private int m_modifierCount;

		private bool[] m_attacker;
		private bool[] m_defender;
		private LogicBuildingClassData[] m_buildingClass;
		private bool[] m_spells;
		private bool[] m_heroes;
		private int[] m_damageMultiplier;
		private int[] m_hpMultiplier;
		private int[] m_commonEquipmentLevelCap;
		private int[] m_epicEquipmentLevelCap;

		public LogicBattleModifierData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicBattleModifierData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			int count = m_row.GetBiggestArraySize();

			m_modifierCount = count;
			m_attacker = new bool[count];
			m_defender = new bool[count];
			m_buildingClass = new LogicBuildingClassData[count];
			m_spells = new bool[count];
			m_heroes = new bool[count];
			m_damageMultiplier = new int[count];
			m_hpMultiplier = new int[count];
			m_commonEquipmentLevelCap = new int[count];
			m_epicEquipmentLevelCap = new int[count];

			for (int i = 0; i < count; i++)
			{
				m_attacker[i] = i < GetArraySize("Attacker") && GetBooleanValue("Attacker", i);
				m_defender[i] = i < GetArraySize("Defender") && GetBooleanValue("Defender", i);
				m_spells[i] = i < GetArraySize("Spells") && GetBooleanValue("Spells", i);
				m_heroes[i] = i < GetArraySize("Heroes") && GetBooleanValue("Heroes", i);

				if (i < GetArraySize("BuildingClass") && GetValue("BuildingClass", i).Length != 0)
				{
					m_buildingClass[i] = LogicDataTables.GetBuildingClassByName(GetValue("BuildingClass", i), this);
				}

				m_damageMultiplier[i] = i < GetArraySize("DamageMultiplier") ? GetIntegerValue("DamageMultiplier", i) : 0;
				m_hpMultiplier[i] = i < GetArraySize("HPMultiplier") ? GetIntegerValue("HPMultiplier", i) : 0;
				m_commonEquipmentLevelCap[i] = i < GetArraySize("CommonEquipmentLevelCap") ? GetIntegerValue("CommonEquipmentLevelCap", i) - 1 : -1;
				m_epicEquipmentLevelCap[i] = i < GetArraySize("EpicEquipmentLevelCap") ? GetIntegerValue("EpicEquipmentLevelCap", i) - 1 : -1;
			}
		}

		private void ApplyInternal(LogicGameObjectData data, int team, ref int damage, ref int hitpoints)
		{
			if (damage <= 0 && hitpoints == 0)
			{
				return;
			}

			for (int i = 0; i < m_modifierCount; i++)
			{
				bool applies = team == 0 && m_attacker[i] || team == 1 && m_defender[i];

				if (data.GetDataType() == LogicDataType.BUILDING && m_buildingClass[i] != null)
				{
					LogicBuildingData buildingData = (LogicBuildingData)data;
					applies = applies && (m_buildingClass[i].IsAnyBuilding() && !buildingData.IsWall() || buildingData.GetBuildingClass().IsA(m_buildingClass[i]));
				}
				else if (data.GetDataType() == LogicDataType.SPELL)
				{
					applies = applies && m_spells[i];
				}
				else if (data.GetDataType() == LogicDataType.HERO)
				{
					applies = applies && m_heroes[i];
				}
				else
				{
					applies = false;
				}

				if (applies)
				{
					if (m_damageMultiplier[i] != 0)
					{
						damage = (damage * m_damageMultiplier[i] + 50) / 100;
					}

					if (m_hpMultiplier[i] != 0)
					{
						hitpoints = (hitpoints * m_hpMultiplier[i] + 50) / 100;
					}
				}
			}
		}

		public int ApplyDamage(LogicGameObjectData data, int damage)
		{
			int hitpoints = 0;
			ApplyInternal(data, 1, ref damage, ref hitpoints);
			return damage;
		}

		public int ApplyDamage(LogicGameObject gameObject, int damage)
		{
			int hitpoints = 0;
			int team = gameObject.GetGameObjectType() == LogicGameObjectType.SPELL ? ((LogicSpell)gameObject).GetTeam() : gameObject.GetHitpointComponent().GetTeam();

			ApplyInternal((LogicGameObjectData)gameObject.GetData(), team, ref damage, ref hitpoints);
			return damage;
		}

		public int ApplyHitPoints(LogicGameObjectData data, int hitpoints)
		{
			int damage = 0;
			ApplyInternal(data, 1, ref damage, ref hitpoints);
			return hitpoints;
		}

		public int ApplyHitPoints(LogicGameObject gameObject, int hitpoints)
		{
			int damage = 0;
			ApplyInternal((LogicGameObjectData)gameObject.GetData(), gameObject.GetHitpointComponent().GetTeam(), ref damage, ref hitpoints);
			return hitpoints;
		}

		public int ApplyEquipmentLevelCap(LogicCharacterItemData data, int level)
		{
			int[] levelCaps = data.GetRarity() == 0 ? m_commonEquipmentLevelCap : data.GetRarity() == 1 ? m_epicEquipmentLevelCap : null;

			for (int i = 0; levelCaps != null && i < levelCaps.Length; i++)
			{
				if (levelCaps[i] >= 0 && level >= levelCaps[i])
				{
					level = levelCaps[i];
				}
			}

			return level;
		}
	}
}