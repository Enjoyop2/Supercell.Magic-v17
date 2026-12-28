namespace Supercell.Magic.Logic.Message.Alliance.War
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Util;

    /// <summary>Game.i64 encode/decode at 0x100cc650c / 0x100cc6644.</summary>
    public sealed class AllianceWarAttackVillageHiddenObjectDataMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 22804;

        private LogicJSONArray m_buildingList;
        private LogicJSONArray m_trapList;
        private LogicArrayList<LogicUnitSlot> m_unitList;

        public AllianceWarAttackVillageHiddenObjectDataMessage() : base(0)
        {
        }

        public override void Decode()
        {
            base.Decode();

            string buildingListJson = this.m_stream.ReadInt() >= 0 ? this.m_stream.ReadString(900000) : null;
            this.m_buildingList = string.IsNullOrEmpty(buildingListJson) ? null : LogicJSONParser.ParseArray(buildingListJson);

            string trapListJson = this.m_stream.ReadInt() >= 0 ? this.m_stream.ReadString(900000) : null;
            this.m_trapList = string.IsNullOrEmpty(trapListJson) ? null : LogicJSONParser.ParseArray(trapListJson);

            int count = this.m_stream.ReadInt();

            this.m_unitList = null;

            if (count >= 0)
            {
                this.m_unitList = new LogicArrayList<LogicUnitSlot>();

                for (int i = 0; i < count; i++)
                {
                    LogicUnitSlot entry = new LogicUnitSlot(null, 0, 0);
                    entry.Decode(this.m_stream);
                    this.m_unitList.Add(entry);
                }
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteInt(this.m_buildingList?.Size() ?? -1);

            if (this.m_buildingList != null)
            {
                this.m_stream.WriteString(LogicJSONParser.CreateJSONString(this.m_buildingList, 1024));
            }

            this.m_stream.WriteInt(this.m_trapList?.Size() ?? -1);

            if (this.m_trapList != null)
            {
                this.m_stream.WriteString(LogicJSONParser.CreateJSONString(this.m_trapList, 1024));
            }

            this.m_stream.WriteInt(this.m_unitList?.Size() ?? -1);

            if (this.m_unitList != null)
            {
                for (int i = 0; i < this.m_unitList.Size(); i++)
                {
                    this.m_unitList[i].Encode(this.m_stream);
                }
            }
        }

        public override short GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 25;

        public override void Destruct()
        {
            base.Destruct();

            this.m_buildingList = null;
            this.m_trapList = null;
            this.m_unitList = null;
        }

        public LogicJSONArray RemoveBuildingList()
        {
            LogicJSONArray value = this.m_buildingList;
            this.m_buildingList = null;
            return value;
        }

        public void SetBuildingList(LogicJSONArray value) => this.m_buildingList = value;

        public LogicJSONArray RemoveTrapList()
        {
            LogicJSONArray value = this.m_trapList;
            this.m_trapList = null;
            return value;
        }

        public void SetTrapList(LogicJSONArray value) => this.m_trapList = value;

        public LogicArrayList<LogicUnitSlot> RemoveUnitList()
        {
            LogicArrayList<LogicUnitSlot> value = this.m_unitList;
            this.m_unitList = null;
            return value;
        }

        public void SetUnitList(LogicArrayList<LogicUnitSlot> value) => this.m_unitList = value;
    }
}
