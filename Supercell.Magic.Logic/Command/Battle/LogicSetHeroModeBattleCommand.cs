namespace Supercell.Magic.Logic.Command.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>The player changes the mode of a hero that is not in the battle yet.</summary>
    public sealed class LogicSetHeroModeBattleCommand : LogicCommand
    {
        private LogicHeroData m_heroData;
        private int m_mode;

        public override void Decode(ByteStream stream)
        {
            this.m_heroData = ByteStreamHelper.ReadDataReference(stream, LogicDataType.HERO) as LogicHeroData;
            this.m_mode = stream.ReadInt();

            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            ByteStreamHelper.WriteDataReference(encoder, this.m_heroData);
            encoder.WriteInt(this.m_mode);

            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_HERO_MODE_BATTLE;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetHeroModeBattleCommand::execute (0x1008EEB88)
            if (level.GetState() != 5 && level.GetState() != 2)
            {
                return -1;
            }

            if (this.m_heroData == null || !this.m_heroData.HasHasAltMode() || this.m_mode < 0 || this.m_mode > 1)
            {
                return -1;
            }

            if (level.GetBattleLog() == null || level.GetBattleLog().GetDeployedUnitCountByData(this.m_heroData) > 0)
            {
                return -3;
            }

            LogicAvatar visitorAvatar = level.GetVisitorAvatar();

            int previousMode = visitorAvatar.GetHeroMode(this.m_heroData);

            if (previousMode == this.m_mode)
            {
                return -2;
            }

            if (LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar()) != null && !visitorAvatar.HasPreviousHeroMode(this.m_heroData))
            {
                visitorAvatar.SetPreviousHeroMode(this.m_heroData, previousMode);
                visitorAvatar.GetChangeListener().CommodityCountChanged(6, this.m_heroData, previousMode);
            }

            visitorAvatar.SetHeroMode(this.m_heroData, this.m_mode);
            visitorAvatar.GetChangeListener().CommodityCountChanged(3, this.m_heroData, this.m_mode);
            level.GetGameListener().AttackUnitsChanged(null);
            return 0;
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = base.GetJSONForReplay();

            if (this.m_heroData != null)
            {
                jsonObject.Put("h", new LogicJSONNumber(this.m_heroData.GetGlobalID()));
            }

            jsonObject.Put("m", new LogicJSONNumber(this.m_mode));

            return jsonObject;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            base.LoadFromJSON(jsonRoot);
            this.m_heroData = LogicJSONHelper.GetDataFromObject(jsonRoot, "h", LogicDataType.HERO, null) as LogicHeroData;
            this.m_mode = LogicJSONHelper.GetInt(jsonRoot, "m", 0);
        }
    }
}
