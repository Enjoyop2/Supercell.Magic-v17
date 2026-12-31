namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Util;

    public sealed class LogicSelectSkinInteractionStateCommand : LogicCommand
    {
        private int m_characterItemId;
        private int m_heroId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_characterItemId = stream.ReadVInt();
            this.m_heroId = stream.ReadInt();
            if (!LogicHomeDataReference.IsValid(this.m_heroId, 27))
                this.m_heroId = 0;
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_characterItemId);
            encoder.WriteInt(this.m_heroId);
        }

        public override int Execute(LogicLevel level)
        {
            var hero = LogicDataTables.GetDataById(this.m_heroId) as LogicHeroData;
            if (hero == null)
                return -1;
            if (hero != LogicDataTables.GetHeroByName("Archer Queen", null))
                return -2;

            var player = level.GetHomeOwnerAvatar();
            if (this.m_characterItemId != 0)
            {
                var item = LogicDataTables.GetDataById(this.m_characterItemId) as LogicCharacterItemData;
                if (!CanSelect(player, hero, item))
                    return -3;
            }
            player.SetVariableById(173, this.m_characterItemId);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SELECT_SKIN_INTERACTION_STATE;
        }

        internal static bool CanSelect(LogicAvatar owner, LogicHeroData hero, LogicCharacterItemData item)
        {
            if (item == null || item.IsDeprecated() || !owner.IsCharacterItemClaimed(item) || !item.IsAllowedForCharacter(hero))
                return false;

            for (int i = 0; i < item.GetUpgradeLevelCount(); i++)
            {
                if (OverridesProjectile(item.GetMainAbilities(i), item.GetMainAbilityLevels(i)) ||
                    OverridesProjectile(item.GetExtraAbilities(i), item.GetExtraAbilityLevels(i)))
                    return true;
            }
            return false;
        }

        private static bool OverridesProjectile(LogicArrayList<LogicSpecialAbilityData> abilities, LogicArrayList<int> levels)
        {
            if (abilities == null || levels == null)
                return false;
            for (int i = 0; i < abilities.Size() && i < levels.Size(); i++)
            {
                if (abilities[i] != null && levels[i] >= 0 && !string.IsNullOrEmpty(abilities[i].GetProjectileVisOverride(levels[i])))
                    return true;
            }
            return false;
        }
    }
}
