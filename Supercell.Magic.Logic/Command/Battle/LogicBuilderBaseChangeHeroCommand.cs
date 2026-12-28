namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;

    /// <summary>The player attacks a Builder Base with another hero.</summary>
    public sealed class LogicBuilderBaseChangeHeroCommand : LogicCommand
    {
        private LogicHeroData m_heroData;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.BUILDER_BASE_CHANGE_HERO;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicBuilderBaseChangeHeroCommand::execute (0x100828C0C)
            if (this.m_heroData == null)
            {
                return -1;
            }

            LogicClientAvatar playerAvatar = level.GetPlayerAvatar();

            if (level.GetVillageType() != 1)
            {
                return -2;
            }

            if (level.GetMatchType() == 9)
            {
                return -3;
            }

            if (!playerAvatar.IsHeroAvailableForAttack(this.m_heroData))
            {
                return -4;
            }

            if (level.IsAnyAttackerHeroPlaced())
            {
                return -5;
            }

            LogicBuilderBaseUnitSlot slot = playerAvatar.GetBuilderBaseUnitSlot(LogicDataTables.GetBuilderBaseHeroSlot());

            if (slot == null)
            {
                return -6;
            }

            LogicData previousUnit = slot.Unit;

            // LogicBuilderBaseUnitSlot::containsUnitByData is only true for a hero of an earlier stage.
            slot.Unit = this.m_heroData;
            slot.UnitCount = slot.ContainsUnitByData(this.m_heroData) ? 0 : 1;
            level.GetGameListener().BuilderBaseUnitsChanged(slot, previousUnit);

            if (!slot.GetValue48())
            {
                playerAvatar.SetSelectedBuilderBaseHero(this.m_heroData);
            }

            return 0;
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();

            if (this.m_heroData != null)
            {
                jsonObject.Put("n", new LogicJSONNumber(this.m_heroData.GetGlobalID()));
            }

            jsonObject.Put("base", base.GetJSONForReplay());

            return jsonObject;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            LogicJSONObject baseObject = jsonRoot.GetJSONObject("base");

            if (baseObject == null)
            {
                Debugger.Error("Replay LogicChangeUnitVillage2Command load failed! Base missing!");
            }

            base.LoadFromJSON(baseObject);
            this.m_heroData = LogicJSONHelper.GetDataFromObject(jsonRoot, "n", LogicDataType.HERO, null) as LogicHeroData;
        }
    }
}
