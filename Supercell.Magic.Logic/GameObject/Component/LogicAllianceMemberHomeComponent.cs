using Supercell.Magic.Titan.Json;
using Supercell.Magic.Titan.Math;

namespace Supercell.Magic.Logic.GameObject.Component
{
	/// <summary>v17.360.13 LogicAllianceMemberHomeComponent: the clan member who lives in a player house of the Clan Capital.</summary>
	public class LogicAllianceMemberHomeComponent : LogicComponent
	{
		private LogicLong m_avatarId;
		private string s_name;
		private int i_slot;
		private bool b_occupied;

		public LogicAllianceMemberHomeComponent(LogicGameObject gameObject) : base(gameObject)
		{
			m_avatarId = new LogicLong();
			s_name = string.Empty;
			i_slot = -1;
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
			return s_name;
		}

		public void SetName(string value)
		{
			s_name = value;
		}

		public bool IsOccupied()
		{
			return b_occupied;
		}

		public void Occupy(LogicLong avatarId)
		{
			m_avatarId = avatarId.Clone();
			b_occupied = true;
		}

		public void ClearOut()
		{
			m_avatarId = new LogicLong();
			s_name = string.Empty;
			b_occupied = false;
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
				s_name = nameString.GetStringValue();
			}

			if (slotNumber != null)
			{
				i_slot = slotNumber.GetIntValue();
			}

			if (occupiedBoolean != null)
			{
				b_occupied = occupiedBoolean.IsTrue();
			}
		}

		public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
		{
			Load(jsonObject);
		}

		public override void Save(LogicJSONObject jsonObject, int villageType)
		{
			jsonObject.Put("avId", new LogicJSONNumber((long)m_avatarId));
			jsonObject.Put("name", new LogicJSONString(s_name));
			jsonObject.Put("slot", new LogicJSONNumber(i_slot));
			jsonObject.Put("occ", new LogicJSONBoolean(b_occupied));
		}

		public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
		{
			Save(jsonObject, m_parent.GetVillageType());
		}
	}
}