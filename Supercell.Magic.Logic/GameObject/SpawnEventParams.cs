using Supercell.Magic.Logic.Data;

namespace Supercell.Magic.Logic.GameObject
{
	/// <summary>v17.360.13 SpawnEventParams: what LogicGameObject::spawnEvent creates and where. Names follow the offsets where the binary has none.</summary>
	public class SpawnEventParams
	{
		private readonly LogicCharacterData m_data;

		private readonly int m_count;
		private readonly int m_upgLevel;

		private int i_shieldTime;
		private int i_x;
		private int i_y;
		private LogicSpecialAbilityData m_specialAbilityData;
		private int i_specialAbilityLevel;
		private int i_value44;
		private bool b_value48;
		private bool b_value49;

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
			return i_shieldTime;
		}

		public void SetShieldTime(int value)
		{
			i_shieldTime = value;
		}

		public int GetX()
		{
			return i_x;
		}

		public int GetY()
		{
			return i_y;
		}

		public void SetPosition(int x, int y)
		{
			i_x = x;
			i_y = y;
		}

		public LogicSpecialAbilityData GetSpecialAbilityData()
		{
			return m_specialAbilityData;
		}

		public int GetSpecialAbilityLevel()
		{
			return i_specialAbilityLevel;
		}

		public void SetSpecialAbility(LogicSpecialAbilityData data, int level)
		{
			m_specialAbilityData = data;
			i_specialAbilityLevel = level;
		}

		/// <summary>How the troops are arranged around the spawner.</summary>
		public int GetValue44()
		{
			return i_value44;
		}

		public void SetValue44(int value)
		{
			i_value44 = value;
		}

		public bool GetValue48()
		{
			return b_value48;
		}

		public void SetValue48(bool value)
		{
			b_value48 = value;
		}

		public bool GetValue49()
		{
			return b_value49;
		}

		public void SetValue49(bool value)
		{
			b_value49 = value;
		}
	}
}