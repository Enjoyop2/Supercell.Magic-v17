namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    public class LogicDeliverableDeco : LogicDeliverable
    {
        private LogicDecoData m_decoData;
        private int m_decoration;

        public override void Destruct()
        {
            base.Destruct();
            this.m_decoData = null;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_decoration = stream.ReadInt();
            this.m_decoData = (LogicDecoData) LogicDataTables.GetDataById(this.m_decoration, LogicDataType.DECO);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_decoData?.GetGlobalID() ?? this.m_decoration);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            jsonObject.Put("decoration", new LogicJSONString((this.m_decoData?.GetGlobalID() ?? this.m_decoration).ToString()));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);
            this.m_decoration = System.Math.Max(0, LogicJSONHelper.GetInt(jsonObject, "decoration", 0));
            this.m_decoData = (LogicDecoData) LogicDataTables.GetDataById(this.m_decoration, LogicDataType.DECO);
        }

        public override int GetDeliverableType()
        {
            return 3;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (this.m_decoData == null)
            {
                if (this.IsRevoke() || this.m_decoration == 0)
                    return false;

                level.AddDormantDecoration(this.m_decoration);
                return true;
            }

            if (this.IsRevoke())
            {
                return LogicRevokeHelper.RevokeDeco(level, this.m_decoData);
            }

            if (this.IsAvailable(level, 0))
            {
                level.AddUnplacedBuilding(new LogicDataSlot(this.m_decoData, 0));
                return true;
            }

            return false;
        }

        public override bool CanBeDeliver(LogicLevel level, bool checkLimits)
        {
            return this.m_decoData == null ? !this.IsRevoke() && this.m_decoration != 0 : this.IsAvailable(level, 0);
        }

        public override bool IsRevokable()
        {
            return true;
        }

        public override LogicData GetData()
        {
            return this.m_decoData;
        }

        public override bool IsAvailable(LogicLevel level, int count)
        {
            return this.m_decoData != null && level.GetPurchasedDecoCountPerData(this.m_decoData, this.m_decoData.GetVillageType()) < this.m_decoData.GetMaxCount();
        }

        public override LogicDeliverableBundle Compensate(LogicLevel level)
        {
            LogicDeliverableBundle logicDeliverableBundle = new LogicDeliverableBundle();
            if (this.m_decoData != null)
                LogicDeliverableBuilding.AddCost(logicDeliverableBundle, this.m_decoData.GetBuildResource(), this.m_decoData.GetBuildCost());
            return logicDeliverableBundle;
        }

        public LogicDecoData GetDecorationData()
        {
            return this.m_decoData;
        }

        public void SetDecorationData(LogicDecoData data)
        {
            this.m_decoData = data;
        }
    }
}