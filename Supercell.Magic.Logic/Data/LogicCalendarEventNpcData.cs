namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    // Nested to allow the event codec to use the private NPC fields at their native offsets.
    public partial class LogicNpcData
    {
        public sealed class LogicCalendarEventNpcData : LogicNpcData
        {
            private readonly LogicArrayList<LogicDeployStepData> m_deployStepDatas = new();
            private int m_eventId;
            private LogicNpcData m_eventSlot;

            public LogicCalendarEventNpcData(CSVRow row, LogicDataTable table) : base(row, table)
            {
            }

            public void SetDeployStepDatas(LogicArrayList<LogicDeployStepData> steps)
            {
                this.m_deployStepDatas.Clear();
                for (int i = 0; i < steps.Size(); i++)
                    this.m_deployStepDatas.Add(steps[i].Clone());
            }

            public override void CreateReferences()
            {
                base.CreateReferences();
                this.m_deploySteps.Clear();
                for (int i = 0; i < this.m_deployStepDatas.Size(); i++)
                    this.m_deploySteps.Add(this.m_deployStepDatas[i]);
            }

            public void SetEventSlot(LogicNpcData slot) => this.m_eventSlot = slot;
            public LogicNpcData GetEventSlot() => this.m_eventSlot;
            public void SetEventId(int eventId) => this.m_eventId = eventId;

            public LogicCalendarEventNpcData() : this(null, null)
            {
            }

            // Copy the event payload owned by the NPC avatar (0x1009E0094).
            public LogicCalendarEventNpcData Clone()
            {
                var copy = new LogicCalendarEventNpcData
                {
                    m_type = TYPE_CHALLENGE,
                    m_eventId = this.m_eventId,
                    m_eventSlot = this.m_eventSlot,
                    m_goldCount = this.m_goldCount,
                    m_elixirCount = this.m_elixirCount,
                    m_darkElixirCount = this.m_darkElixirCount,
                    m_playerName = this.m_playerName,
                    m_allianceName = this.m_allianceName,
                    m_allianceBadge = this.m_allianceBadge,
                    m_useFullMapSize = this.m_useFullMapSize,
                    m_attackTimeSeconds = this.m_attackTimeSeconds,
                    m_villageType = this.m_villageType,
                    m_capitalDistrict = this.m_capitalDistrict,
                    m_directHeroControls = this.m_directHeroControls,
                    m_allowSpecialBuildings = this.m_allowSpecialBuildings
                };
                copy.m_unitCount.AddAll(this.GetClonedUnits());
                copy.m_allianceUnitCount.AddAll(this.GetClonedAllianceUnits());
                copy.m_fixedArmyUnits.AddAll(LogicUnitSlot.CloneArray(this.m_fixedArmyUnits));
                copy.m_fixedArmyAllianceUnits.AddAll(LogicUnitSlot.CloneArray(this.m_fixedArmyAllianceUnits));
                copy.m_fixedArmyPets.AddAll(LogicUnitSlot.CloneArray(this.m_fixedArmyPets));
                copy.m_fixedArmyGear.AddAll(LogicUnitSlot.CloneArray(this.m_fixedArmyGear));
                copy.m_defendingHeroLevels.AddAll(this.GetClonedDefendingHeroLevels());
                copy.m_fixedArmySkins.AddAll(this.m_fixedArmySkins);
                copy.m_defendingHeroSkins.AddAll(this.m_defendingHeroSkins);
                copy.m_villageBackgrounds.AddAll(this.m_villageBackgrounds);
                copy.SetDeployStepDatas(this.m_deployStepDatas);
                for (int i = 0; i < copy.m_deployStepDatas.Size(); i++)
                    copy.m_deploySteps.Add(copy.m_deployStepDatas[i]);
                return copy;
            }

            // LogicCalendarEventNpcData::encode (0x1009DF23C).
            public void Encode(ChecksumEncoder encoder)
            {
                encoder.WriteVInt(this.m_eventId);
                ByteStreamHelper.WriteDataReference(encoder, this.m_eventSlot);
                encoder.WriteVInt(this.m_goldCount);
                encoder.WriteVInt(this.m_elixirCount);
                encoder.WriteVInt(this.m_darkElixirCount);
                encoder.WriteString(this.m_playerName);
                encoder.WriteString(this.m_allianceName);
                encoder.WriteInt(this.m_allianceBadge);
                encoder.WriteBoolean(this.m_useFullMapSize);
                encoder.WriteVInt(this.m_attackTimeSeconds);
                encoder.WriteByte((byte) this.m_villageType);

                encoder.WriteVInt(this.m_unitCount.Size());
                for (int i = 0; i < this.m_unitCount.Size(); i++)
                    this.m_unitCount[i].Encode(encoder);

                encoder.WriteVInt(this.m_allianceUnitCount.Size());
                for (int i = 0; i < this.m_allianceUnitCount.Size(); i++)
                    this.m_allianceUnitCount[i].Encode(encoder);

                encoder.WriteVInt(this.m_fixedArmyUnits.Size());
                for (int i = 0; i < this.m_fixedArmyUnits.Size(); i++)
                    this.m_fixedArmyUnits[i].Encode(encoder);

                encoder.WriteVInt(this.m_fixedArmyAllianceUnits.Size());
                for (int i = 0; i < this.m_fixedArmyAllianceUnits.Size(); i++)
                    this.m_fixedArmyAllianceUnits[i].Encode(encoder);

                encoder.WriteVInt(this.m_fixedArmyPets.Size());
                for (int i = 0; i < this.m_fixedArmyPets.Size(); i++)
                    this.m_fixedArmyPets[i].Encode(encoder);

                encoder.WriteVInt(this.m_fixedArmyGear.Size());
                for (int i = 0; i < this.m_fixedArmyGear.Size(); i++)
                    this.m_fixedArmyGear[i].Encode(encoder);

                encoder.WriteVInt(this.m_defendingHeroLevels.Size());
                for (int i = 0; i < this.m_defendingHeroLevels.Size(); i++)
                    this.m_defendingHeroLevels[i].Encode(encoder);

                encoder.WriteVInt(this.m_fixedArmySkins.Size());
                for (int i = 0; i < this.m_fixedArmySkins.Size(); i++)
                    ByteStreamHelper.WriteDataReference(encoder, this.m_fixedArmySkins[i]);

                encoder.WriteVInt(this.m_defendingHeroSkins.Size());
                for (int i = 0; i < this.m_defendingHeroSkins.Size(); i++)
                    ByteStreamHelper.WriteDataReference(encoder, this.m_defendingHeroSkins[i]);

                encoder.WriteVInt(this.m_villageBackgrounds.Size());
                for (int i = 0; i < this.m_villageBackgrounds.Size(); i++)
                    ByteStreamHelper.WriteDataReference(encoder, this.m_villageBackgrounds[i]);

                encoder.WriteVInt(this.m_deployStepDatas.Size());
                for (int i = 0; i < this.m_deployStepDatas.Size(); i++)
                    this.m_deployStepDatas[i].Encode(encoder);

                ByteStreamHelper.WriteDataReference(encoder, this.m_capitalDistrict);
                encoder.WriteBoolean(this.m_directHeroControls);
                encoder.WriteBoolean(this.m_allowSpecialBuildings);
            }

            // LogicCalendarEventNpcData::decode (0x1009DF4CC).
            public void Decode(ByteStream stream)
            {
                this.m_type = TYPE_CHALLENGE;
                this.m_eventId = stream.ReadVInt();
                this.m_eventSlot = (LogicNpcData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.NPC);
                this.m_goldCount = stream.ReadVInt();
                this.m_elixirCount = stream.ReadVInt();
                this.m_darkElixirCount = stream.ReadVInt();
                this.m_playerName = stream.ReadString(900000);
                this.m_allianceName = stream.ReadString(900000);
                this.m_allianceBadge = stream.ReadInt();
                this.m_useFullMapSize = stream.ReadBoolean();
                this.m_attackTimeSeconds = stream.ReadVInt();
                this.m_villageType = stream.ReadByte();

                int count;
                count = stream.ReadVInt();
                this.m_unitCount.Clear();
                for (int i = 0; i < count && i < 1024; i++)
                {
                    var slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);
                    this.m_unitCount.Add(slot);
                }

                count = stream.ReadVInt();
                this.m_allianceUnitCount.Clear();
                for (int i = 0; i < count && i < 1024; i++)
                {
                    var slot = new LogicUnitSlot(null, 0, 0);
                    slot.Decode(stream);
                    this.m_allianceUnitCount.Add(slot);
                }

                count = stream.ReadVInt();
                this.m_fixedArmyUnits.Clear();
                for (int i = 0; i < count && i < 1024; i++)
                {
                    var slot = new LogicUnitSlot(null, 0, 0);
                    slot.Decode(stream);
                    this.m_fixedArmyUnits.Add(slot);
                }

                count = stream.ReadVInt();
                this.m_fixedArmyAllianceUnits.Clear();
                for (int i = 0; i < count && i < 1024; i++)
                {
                    var slot = new LogicUnitSlot(null, 0, 0);
                    slot.Decode(stream);
                    this.m_fixedArmyAllianceUnits.Add(slot);
                }

                count = stream.ReadVInt();
                this.m_fixedArmyPets.Clear();
                for (int i = 0; i < count && i < 1024; i++)
                {
                    var slot = new LogicUnitSlot(null, 0, 0);
                    slot.Decode(stream);
                    this.m_fixedArmyPets.Add(slot);
                }

                count = stream.ReadVInt();
                this.m_fixedArmyGear.Clear();
                for (int i = 0; i < count && i < 1024; i++)
                {
                    var slot = new LogicUnitSlot(null, 0, 0);
                    slot.Decode(stream);
                    this.m_fixedArmyGear.Add(slot);
                }

                count = stream.ReadVInt();
                this.m_defendingHeroLevels.Clear();
                for (int i = 0; i < count && i < 1024; i++)
                {
                    var slot = new LogicDataSlot(null, 0);
                    slot.Decode(stream);
                    this.m_defendingHeroLevels.Add(slot);
                }

                count = stream.ReadVInt();
                this.m_fixedArmySkins.Clear();
                for (int i = 0; i < count; i++)
                    this.m_fixedArmySkins.Add((LogicSkinData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.SKIN));

                count = stream.ReadVInt();
                this.m_defendingHeroSkins.Clear();
                for (int i = 0; i < count; i++)
                    this.m_defendingHeroSkins.Add((LogicSkinData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.SKIN));

                count = stream.ReadVInt();
                this.m_villageBackgrounds.Clear();
                for (int i = 0; i < count; i++)
                    this.m_villageBackgrounds.Add((LogicVillageBackgroundData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.VILLAGE_BACKGROUND));

                count = stream.ReadVInt();
                this.m_deployStepDatas.Clear();
                this.m_deploySteps.Clear();
                for (int i = 0; i < count; i++)
                {
                    var step = new LogicDeployStepData();
                    step.Decode(stream);
                    this.m_deployStepDatas.Add(step);
                    this.m_deploySteps.Add(step);
                }

                this.m_capitalDistrict = (LogicCapitalDistrictData) ByteStreamHelper.ReadDataReference(stream, LogicDataType.CAPITAL_DISTRICT);
                this.m_directHeroControls = stream.ReadBoolean();
                this.m_allowSpecialBuildings = stream.ReadBoolean();
            }
        }
    }
}
