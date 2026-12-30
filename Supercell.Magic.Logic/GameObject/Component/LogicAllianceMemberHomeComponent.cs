using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.GameObject.Component
{
	/// <summary>v17.360.13 LogicAllianceMemberHomeComponent: the clan member who lives in a player house of the Clan Capital.</summary>
	public class LogicAllianceMemberHomeComponent : LogicComponent
	{
		private LogicLong m_avatarId;
		private string m_name;
		private int m_slot;
		private bool m_occupied;

		public LogicAllianceMemberHomeComponent(LogicGameObject gameObject) : base(gameObject)
		{
			m_avatarId = new LogicLong();
			m_name = string.Empty;
			m_slot = -1;
		}

		public override LogicComponentType GetComponentType()
		{
			return LogicComponentType.ALLIANCE_MEMBER_HOME;
		}

		public LogicLong GetAvatarId()
		{
			return m_avatarId;
		}

		public string GetName()
		{
			return m_name;
		}

		public void SetName(string value)
		{
			m_name = value;
		}

		public bool IsOccupied()
		{
			return m_occupied;
		}

		public void Occupy(LogicLong avatarId)
		{
			m_avatarId = avatarId.Clone();
			m_occupied = true;
		}

		public void ClearOut()
		{
			m_avatarId = new LogicLong();
			m_name = string.Empty;
			m_occupied = false;
		}

		public override void Load(LogicJSONObject jsonObject)
		{
			// v17.360.13 LogicAllianceMemberHomeComponent::load (0x100B390AC)
			LogicJSONNumber avatarIdNumber = jsonObject.GetJSONNumber("avId");
			LogicJSONString nameString = jsonObject.GetJSONString("name");
			LogicJSONNumber slotNumber = jsonObject.GetJSONNumber("slot");
			LogicJSONBoolean occupiedBoolean = jsonObject.GetJSONBoolean("occ");

			if (avatarIdNumber != null)
			{
				m_avatarId = avatarIdNumber.GetLongValue();
			}

			if (nameString != null)
			{
				m_name = nameString.GetStringValue();
			}

			if (slotNumber != null)
			{
				m_slot = slotNumber.GetIntValue();
			}

			if (occupiedBoolean != null)
			{
				m_occupied = occupiedBoolean.IsTrue();
			}
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			Load(jsonObject);
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			jsonObject.Put("avId", new LogicJSONNumber((long)m_avatarId));
			jsonObject.Put("name", new LogicJSONString(m_name));
			jsonObject.Put("slot", new LogicJSONNumber(m_slot));
			jsonObject.Put("occ", new LogicJSONBoolean(m_occupied));
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			Save(jsonObject, m_parent.GetVillageType());
		}
	}
}