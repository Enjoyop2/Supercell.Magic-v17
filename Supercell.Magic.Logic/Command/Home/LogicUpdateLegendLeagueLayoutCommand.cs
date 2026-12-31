namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    public sealed class LogicUpdateLegendLeagueLayoutCommand : LogicCommand
    {
        private int m_layoutId = -1;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_layoutId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_layoutId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UPDATE_LEGEND_LEAGUE_LAYOUT;
        }

        public override int Execute(LogicLevel level)
        {
            var mode = level?.GetGameMode();
            if (mode == null)
                return -6;
            int layout = this.m_layoutId;
            if ((uint) layout >= LogicLevel.LAYOUT_COUNT)
                return -1;
            if (layout == 6 || layout == 7)
                return -2;
            if (level.GetVillageType() != 0)
                return -5;
            if (!level.GetGameObjectManagerAt(0).IsLayoutValidForLegends(layout))
                return -3;

            bool legend = level.GetPlayerAvatar()?.GetLeagueTier() == LogicDataTables.GetTable(LogicDataType.LEAGUE_TIER).GetItemCount() - 1;
            bool immediate = !legend || level.GetLayoutEditTimestamp(layout) < level.GetLegendMatchmakingStartTimestamp();
            SaveLayout(level, layout, 12);
            level.CopyLayoutCooldown(12, layout);
            if (immediate)
                SaveLayout(level, layout, 13);
            level.SetLegendDefenseLayout(layout, mode.GetCurrentTime());
            level.GetGameListener()?.UpdatedLegendaryDefenceSetup();
            return 0;
        }

        private static void SaveLayout(LogicLevel level, int source, int destination)
        {
            level.SaveLayout(source, destination);
            var components = level.GetComponentManagerById(0).GetComponents(LogicComponentType.LAYOUT);
            for (int i = 0; i < components.Size(); i++)
            {
                var building = components[i].GetParent();
                if (building.GetGameObjectType() != LogicGameObjectType.BUILDING)
                    continue;
                var component = level.GetGuardianComponent(building);
                if (component == null)
                    continue;

                var guardian = component.GetGuardian(source, false);
                if (guardian != component.GetGuardian(destination, false))
                    component.SetGuardian(guardian, destination, false);
                var draft = component.GetGuardian(source, true);
                if (draft != component.GetGuardian(destination, true))
                    component.SetGuardian(draft, destination, true);
            }
        }
    }
}
