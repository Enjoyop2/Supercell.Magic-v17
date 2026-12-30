using Supercell.Magic.Logic.GameObject;
using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	/// <summary>A battle modifier (hard mode): every row of it changes the damage and the hitpoints of one group of objects of one side.</summary>
	public class LogicBattleModifierData : LogicData
	{
		private int i_modifierCount;

		private bool[] ab_attacker;
		private bool[] ab_defender;
		private LogicBuildingClassData[] m_buildingClass;
		private bool[] ab_spells;
		private bool[] ab_heroes;
		private int[] ai_damageMultiplier;
		private int[] ai_hpMultiplier;
		private int[] ai_commonEquipmentLevelCap;
		private int[] ai_epicEquipmentLevelCap;

		public LogicBattleModifierData(CSVRow row, LogicDataTable table) : base(row, table)
		{
			// LogicBattleModifierData.
		}

		public override void CreateReferences()
		{
			base.CreateReferences();

			int count = m_row.GetBiggestArraySize();

			i_modifierCount = count;
			ab_attacker = new bool[count];
			ab_defender = new bool[count];
			m_buildingClass = new LogicBuildingClassData[count];
			ab_spells = new bool[count];
			ab_heroes = new bool[count];
			ai_damageMultiplier = new int[count];
			ai_hpMultiplier = new int[count];
			ai_commonEquipmentLevelCap = new int[count];
			ai_epicEquipmentLevelCap = new int[count];

			for (int i = 0; i < count; i++)
			{
				ab_attacker[i] = i < GetArraySize("Attacker") && GetBooleanValue("Attacker", i);
				ab_defender[i] = i < GetArraySize("Defender") && GetBooleanValue("Defender", i);
				ab_spells[i] = i < GetArraySize("Spells") && GetBooleanValue("Spells", i);
				ab_heroes[i] = i < GetArraySize("Heroes") && GetBooleanValue("Heroes", i);

				if (i < GetArraySize("BuildingClass") && GetValue("BuildingClass", i).Length != 0)
				{
					m_buildingClass[i] = LogicDataTables.GetBuildingClassByName(GetValue("BuildingClass", i), this);
				}

				ai_damageMultiplier[i] = i < GetArraySize("DamageMultiplier") ? GetIntegerValue("DamageMultiplier", i) : 0;
				ai_hpMultiplier[i] = i < GetArraySize("HPMultiplier") ? GetIntegerValue("HPMultiplier", i) : 0;
				ai_commonEquipmentLevelCap[i] = i < GetArraySize("CommonEquipmentLevelCap") ? GetIntegerValue("CommonEquipmentLevelCap", i) - 1 : -1;
				ai_epicEquipmentLevelCap[i] = i < GetArraySize("EpicEquipmentLevelCap") ? GetIntegerValue("EpicEquipmentLevelCap", i) - 1 : -1;
			}
		}

		private void ApplyInternal(LogicGameObjectData data, int team, ref int damage, ref int hitpoints)
		{
			if (damage <= 0 && hitpoints == 0)
			{
				return;
			}

			for (int i = 0; i < i_modifierCount; i++)
			{
				bool applies = team == 0 && ab_attacker[i] || team == 1 && ab_defender[i];

				if (data.GetDataType() == LogicDataType.BUILDING && m_buildingClass[i] != null)
				{
					LogicBuildingData buildingData = (LogicBuildingData)data;
					applies = applies && (m_buildingClass[i].IsAnyBuilding() && !buildingData.IsWall() || buildingData.GetBuildingClass().IsA(m_buildingClass[i]));
				}
				else if (data.GetDataType() == LogicDataType.SPELL)
				{
					applies = applies && ab_spells[i];
				}
				else if (data.GetDataType() == LogicDataType.HERO)
				{
					applies = applies && ab_heroes[i];
				}
				else
				{
					applies = false;
				}

				if (applies)
				{
					if (ai_damageMultiplier[i] != 0)
					{
						damage = (damage * ai_damageMultiplier[i] + 50) / 100;
					}

					if (ai_hpMultiplier[i] != 0)
					{
						hitpoints = (hitpoints * ai_hpMultiplier[i] + 50) / 100;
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
			int[] levelCaps = data.GetRarity() == 0 ? ai_commonEquipmentLevelCap : data.GetRarity() == 1 ? ai_epicEquipmentLevelCap : null;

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