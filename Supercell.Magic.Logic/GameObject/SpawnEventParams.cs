using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.GameObject
{
	/// <summary>v17.360.13 SpawnEventParams: what LogicGameObject::spawnEvent creates and where. Names follow the offsets where the binary has none.</summary>
	public class SpawnEventParams
	{
		private readonly LogicCharacterData m_data;

		private readonly int m_count;
		private readonly int m_upgLevel;

		private int m_shieldTime;
		private int m_x;
		private int m_y;
		private LogicSpecialAbilityData m_specialAbilityData;
		private int m_specialAbilityLevel;
		private int m_value44;
		private bool m_value48;
		private bool m_value49;

		public SpawnEventParams(LogicCharacterData data, int count, int upgLevel)
		{
			m_data = data;
			m_count = count;
			m_upgLevel = upgLevel;
		}

		public LogicCharacterData GetData()
		{
			return m_data;
		}

		public int GetCount()
		{
			return m_count;
		}

		public int GetUpgradeLevel()
		{
			return m_upgLevel;
		}

		public int GetShieldTime()
		{
			return m_shieldTime;
		}

		public void SetShieldTime(int value)
		{
			m_shieldTime = value;
		}

		public int GetX()
		{
			return m_x;
		}

		public int GetY()
		{
			return m_y;
		}

		public void SetPosition(int x, int y)
		{
			m_x = x;
			m_y = y;
		}

		public LogicSpecialAbilityData GetSpecialAbilityData()
		{
			return m_specialAbilityData;
		}

		public int GetSpecialAbilityLevel()
		{
			return m_specialAbilityLevel;
		}

		public void SetSpecialAbility(LogicSpecialAbilityData data, int level)
		{
			m_specialAbilityData = data;
			m_specialAbilityLevel = level;
		}

		/// <summary>How the troops are arranged around the spawner.</summary>
		public int GetValue44()
		{
			return m_value44;
		}

		public void SetValue44(int value)
		{
			m_value44 = value;
		}

		public bool GetValue48()
		{
			return m_value48;
		}

		public void SetValue48(bool value)
		{
			m_value48 = value;
		}

		public bool GetValue49()
		{
			return m_value49;
		}

		public void SetValue49(bool value)
		{
			m_value49 = value;
		}
	}
}