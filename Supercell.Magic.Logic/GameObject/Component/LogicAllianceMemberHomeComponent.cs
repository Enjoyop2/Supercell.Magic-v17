namespace Supercell.Magic.Logic.GameObject.Component
{
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    /// <summary>v17.360.13 LogicAllianceMemberHomeComponent: the clan member who lives in a player house of the Clan Capital.</summary>
    public class LogicAllianceMemberHomeComponent : LogicComponent
    {
        private LogicLong m_avatarId;
        private string m_name;
        private int m_slot;
        private bool m_occupied;

        public LogicAllianceMemberHomeComponent(LogicGameObject gameObject) : base(gameObject)
        {
            this.m_avatarId = new LogicLong();
            this.m_name = string.Empty;
            this.m_slot = -1;
        }

        public override LogicComponentType GetComponentType()
        {
            return LogicComponentType.ALLIANCE_MEMBER_HOME;
        }

        public LogicLong GetAvatarId()
        {
            return this.m_avatarId;
        }

        public string GetName()
        {
            return this.m_name;
        }

        public void SetName(string value)
        {
            this.m_name = value;
        }

        public bool IsOccupied()
        {
            return this.m_occupied;
        }

        public void Occupy(LogicLong avatarId)
        {
            this.m_avatarId = avatarId.Clone();
            this.m_occupied = true;
        }

        public void ClearOut()
        {
            this.m_avatarId = new LogicLong();
            this.m_name = string.Empty;
            this.m_occupied = false;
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
                this.m_avatarId = avatarIdNumber.GetLongValue();
            }

            if (nameString != null)
            {
                this.m_name = nameString.GetStringValue();
            }

            if (slotNumber != null)
            {
                this.m_slot = slotNumber.GetIntValue();
            }

            if (occupiedBoolean != null)
            {
                this.m_occupied = occupiedBoolean.IsTrue();
            }
        }

        public override void LoadFromSnapshot(LogicJSONObject jsonObject, bool loadState = false)
        {
            this.Load(jsonObject);
        }

        public override void Save(LogicJSONObject jsonObject, int villageType)
        {
            jsonObject.Put("avId", new LogicJSONNumber((long) this.m_avatarId));
            jsonObject.Put("name", new LogicJSONString(this.m_name));
            jsonObject.Put("slot", new LogicJSONNumber(this.m_slot));
            jsonObject.Put("occ", new LogicJSONBoolean(this.m_occupied));
        }

        public override void SaveToSnapshot(LogicJSONObject jsonObject, int layoutId, bool saveState = false)
        {
            this.Save(jsonObject, this.m_parent.GetVillageType());
        }
    }
}
