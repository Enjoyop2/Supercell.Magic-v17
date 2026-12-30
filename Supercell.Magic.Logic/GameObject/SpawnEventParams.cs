using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.GameObject
{
	/// <summary>v17.360.13 SpawnEventParams: what LogicGameObject::spawnEvent creates and where. Names follow the offsets where the binary has none.</summary>
	public class SpawnEventParams
	{
		private bool
			b_value48,
			b_value49;

		private int
			i_shieldTime,
			i_x,
			i_y,
			i_specialAbilityLevel,
			i_value44;
		private readonly int
			m_count,
			m_upgLevel;

		private readonly LogicCharacterData m_data;

		private LogicSpecialAbilityData m_specialAbilityData;

		public SpawnEventParams(LogicCharacterData data, int count, int upgLevel)
		{
			m_data = data;
			m_count = count;
			m_upgLevel = upgLevel;
		}

		public LogicCharacterData GetData() =>
			m_data;

		public int GetCount() =>
			m_count;

		public int GetUpgradeLevel() =>
			m_upgLevel;

		public int GetShieldTime() =>
			i_shieldTime;

		public void SetShieldTime(int value)
		{
			i_shieldTime = value;
		}

		public int GetX() =>
			i_x;

		public int GetY() =>
			i_y;

		public void SetPosition(int x, int y)
		{
			i_x = x;
			i_y = y;
		}

		public LogicSpecialAbilityData GetSpecialAbilityData() =>
			m_specialAbilityData;

		public int GetSpecialAbilityLevel() =>
			i_specialAbilityLevel;

		public void SetSpecialAbility(LogicSpecialAbilityData data, int level)
		{
			m_specialAbilityData = data;
			i_specialAbilityLevel = level;
		}

		/// <summary>How the troops are arranged around the spawner.</summary>
		public int GetValue44() =>
			i_value44;

		public void SetValue44(int value)
		{
			i_value44 = value;
		}

		public bool GetValue48() =>
			b_value48;

		public void SetValue48(bool value)
		{
			b_value48 = value;
		}

		public bool GetValue49() =>
			b_value49;

		public void SetValue49(bool value)
		{
			b_value49 = value;
		}
	}
}