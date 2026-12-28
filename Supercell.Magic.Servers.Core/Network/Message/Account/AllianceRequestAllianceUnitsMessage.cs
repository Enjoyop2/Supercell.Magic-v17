namespace Supercell.Magic.Servers.Core.Network.Message.Account
{
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public class AllianceRequestAllianceUnitsMessage : ServerAccountMessage
    {
        public LogicLong MemberId { get; set; }
        public string Message { get; set; }
        public int CastleUpgradeLevel { get; set; }
        public int CastleUsedCapacity { get; set; }
        public int CastleTotalCapacity { get; set; }
        public int CastleSpellUsedCapacity { get; set; }
        public int CastleSpellTotalCapacity { get; set; }
        public int CastleSiegeMachineUsedCapacity { get; set; }
        public int CastleSiegeMachineTotalCapacity { get; set; }
        public LogicArrayList<LogicUnitSlot> AllianceUnits { get; set; } = new LogicArrayList<LogicUnitSlot>();
        public LogicArrayList<LogicDataSlot> RequiredUnits { get; set; } = new LogicArrayList<LogicDataSlot>();
        public bool RequiredUnitsMaxLevel { get; set; }

        public override void Encode(ByteStream stream)
        {
            stream.WriteLong(this.MemberId);
            stream.WriteString(this.Message);
            stream.WriteVInt(this.CastleUpgradeLevel);
            stream.WriteVInt(this.CastleUsedCapacity);
            stream.WriteVInt(this.CastleTotalCapacity);
            stream.WriteVInt(this.CastleSpellUsedCapacity);
            stream.WriteVInt(this.CastleSpellTotalCapacity);
            stream.WriteVInt(this.CastleSiegeMachineUsedCapacity);
            stream.WriteVInt(this.CastleSiegeMachineTotalCapacity);
            stream.WriteVInt(this.AllianceUnits.Size());

            for (int i = 0; i < this.AllianceUnits.Size(); i++)
            {
                this.AllianceUnits[i].Encode(stream);
            }

            stream.WriteVInt(this.RequiredUnits.Size());

            for (int i = 0; i < this.RequiredUnits.Size(); i++)
            {
                this.RequiredUnits[i].Encode(stream);
            }

            stream.WriteBoolean(this.RequiredUnitsMaxLevel);
        }

        public override void Decode(ByteStream stream)
        {
            this.MemberId = stream.ReadLong();
            this.Message = stream.ReadString(900000);
            this.CastleUpgradeLevel = stream.ReadVInt();
            this.CastleUsedCapacity = stream.ReadVInt();
            this.CastleTotalCapacity = stream.ReadVInt();
            this.CastleSpellUsedCapacity = stream.ReadVInt();
            this.CastleSpellTotalCapacity = stream.ReadVInt();
            this.CastleSiegeMachineUsedCapacity = stream.ReadVInt();
            this.CastleSiegeMachineTotalCapacity = stream.ReadVInt();

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                LogicUnitSlot unitSlot = new LogicUnitSlot(null, -1, 0);
                unitSlot.Decode(stream);
                this.AllianceUnits.Add(unitSlot);
            }

            for (int i = stream.ReadVInt(); i > 0; i--)
            {
                LogicDataSlot dataSlot = new LogicDataSlot(null, 0);
                dataSlot.Decode(stream);
                this.RequiredUnits.Add(dataSlot);
            }

            this.RequiredUnitsMaxLevel = stream.ReadBoolean();
        }

        public override ServerMessageType GetMessageType()
        {
            return ServerMessageType.ALLIANCE_REQUEST_ALLIANCE_UNITS;
        }
    }
}