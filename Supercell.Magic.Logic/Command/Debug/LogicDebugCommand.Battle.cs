namespace Supercell.Magic.Logic.Command.Debug
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Command.Battle;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Mode;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    public sealed partial class LogicDebugCommand
    {
        private static bool CanDeployUnit(LogicTileMap map, int x, int y, LogicVector2 position)
        {
            LogicTile tile = map.GetTile(x, y);
            if (tile == null)
                return false;

            position.m_x = x << 9;
            position.m_y = y << 9;
            return (tile.IsPassable() && map.IsValidAttackPos(x, y) ||
                    map.GetNearestPassablePosition(position.m_x, position.m_y, position, 512, null)) &&
                   map.IsPassablePathFinder(position.m_x >> 8, position.m_y >> 8);
        }

        private static void LoadTestDeployControllableHero(LogicLevel level)
        {
            LogicNpcAvatar trainer = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            if (trainer == null)
                return;

            LogicTileMap map = level.GetTileMap(0);
            LogicArrayList<LogicUnitSlot> army = trainer.GetFixedArmyUnits();
            LogicVector2 position = new LogicVector2();
            int width = level.GetWidth() >> 9;
            int height = level.GetHeight() >> 9;
            for (int i = 0; i < army.Size(); i++)
            {
                LogicUnitSlot slot = army[i];
                for (int n = slot.GetCount(); n > 0; n--)
                {
                    int x = 0;
                    int y = 0;
                    while (x < width && !map.IsValidAttackPos(x, y))
                    {
                        if (++y == height)
                        {
                            y = 0;
                            x++;
                        }
                    }

                    if (x == width || !LogicDebugCommand.CanDeployUnit(map, x, y, position) || slot.GetCount() < 1)
                        continue;

                    if (level.GetGameMode().IsInAttackPreparationMode())
                        level.GetGameMode().EndAttackPreparation();
                    if (slot.GetData() is LogicHeroData hero && !level.IsAttackerHeroPlaced(hero))
                        new LogicPlaceHeroCommand(hero, position.m_x, position.m_y).Execute(level);
                }
            }
        }

        private static void LoadTestMoveControllableHero(LogicLevel level)
        {
            LogicCharacter hero = level.GetGameObjectManager().GetValue848();
            if (hero == null)
                return;

            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            int dx = random.Rand(2) << 9;
            int dy = random.Rand(2) << 9;
            if (random.Rand(2) != 0)
                dx = -dx;
            if (random.Rand(2) != 0)
                dy = -dy;
            new LogicMoveControlledCommand(hero.GetX() + dx, hero.GetY() + dy).Execute(level);
        }

        private static void LoadTestDeployUnits(LogicLevel level)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            LogicGameMode mode = level.GetGameMode();
            int width = level.GetWidth() >> 9;
            int height = level.GetHeight() >> 9;
            int left = random.Rand(255) >= 128 ? width - 3 : 0;
            bool transpose = random.Rand(255) >= 128;
            LogicVector2 position = new LogicVector2();
            LogicTileMap map = level.GetTileMap(0);

            // A three-tile strip on a randomly chosen side. Each unit gets ten attempts.
            bool FindPosition()
            {
                for (int attempt = 0; attempt < 10; attempt++)
                {
                    int x = transpose ? random.Rand(height) : left + random.Rand(3);
                    int y = transpose ? left + random.Rand(3) : random.Rand(height);
                    if (LogicDebugCommand.CanDeployUnit(map, x, y, position))
                        return true;
                }
                return false;
            }

            LogicNpcAvatar trainer = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            if (trainer != null)
            {
                LogicArrayList<LogicUnitSlot> army = trainer.GetFixedArmyUnits();
                bool siege = false;
                for (int i = 0; i < army.Size(); i++)
                {
                    LogicUnitSlot slot = army[i];
                    if (slot.GetData() is not LogicCharacterData data || data.GetVillageType() != level.GetVillageType())
                        continue;

                    siege |= data.GetProductionQueueType() == LogicCombatItemData.COMBAT_ITEM_TYPE_SIEGE_MACHINE;
                    for (int n = slot.GetCount(); n > 0; n--)
                    {
                        if (!FindPosition() || slot.GetCount() < 1)
                            continue;

                        if (mode.IsInAttackPreparationMode())
                            mode.EndAttackPreparation();
                        if (data is LogicHeroData hero)
                        {
                            if (!level.IsAttackerHeroPlaced(hero))
                            {
                                int hp = hero.GetHeroHitpoints(0, slot.GetLevel());
                                level.SetAttackerHeroPlaced(hero, LogicPlaceHeroCommand.PlaceHero(avatar, hero, level, position.m_x, position.m_y,
                                                                                               hp, slot.GetLevel(), trainer, null, 0));
                            }
                        }
                        else
                        {
                            LogicPlaceAttackerCommand.PlaceAttacker(avatar, data, level, position.m_x, position.m_y);
                        }
                    }
                }
                if (!siege && level.GetBattleLog()?.GetValue456() == null && trainer.GetFixedArmyHasAllianceTroops() && FindPosition())
                {
                    LogicAlliancePortalData portal = LogicDataTables.GetAlliancePortalData("Portal", null);
                    if (portal != null)
                    {
                        if (mode.IsInAttackPreparationMode())
                            mode.EndAttackPreparation();
                        LogicPlaceAlliancePortalCommand.PlaceAlliancePortal(level, portal, position.m_x, position.m_y);
                    }
                }
                return;
            }

            LogicArrayList<LogicDataSlot> spells = avatar.GetSpells();
            for (int i = 0; i < spells.Size(); i++)
            {
                LogicSpellData data = (LogicSpellData) spells[i].GetData();
                for (int n = spells[i].GetCount(); n > 0; n--)
                {
                    if (mode.IsInAttackPreparationMode())
                        mode.EndAttackPreparation();
                    int x = width / 4 + random.Rand(3 * width / 4 - width / 4);
                    int y = height / 4 + random.Rand(3 * height / 4 - height / 4);
                    LogicCastSpellCommand.CastSpell(avatar, data, false, 0, level, x << 9, y << 9);
                }
            }

            LogicArrayList<LogicDataSlot> units = avatar.GetUnits();
            for (int i = 0; i < units.Size(); i++)
            {
                LogicCharacterData data = (LogicCharacterData) units[i].GetData();
                if (data.GetVillageType() != level.GetVillageType())
                    continue;

                for (int n = units[i].GetCount(); n > 0; n--)
                {
                    if (!FindPosition() || avatar.GetUnitCount(data) < 1)
                        continue;

                    if (mode.IsInAttackPreparationMode())
                        mode.EndAttackPreparation();
                    LogicPlaceAttackerCommand.PlaceAttacker(avatar, data, level, position.m_x, position.m_y);
                }
            }

            if (level.GetVillageType() == 0 && avatar.HasAllianceCastle() &&
                (avatar.GetAllianceCastleUsedCapacity() > 0 || avatar.GetAllianceCastleUsedSiegeMachineCapacity() > 0) && FindPosition())
            {
                if (avatar.GetAllianceCastleUsedSiegeMachineCapacity() < 1)
                {
                    LogicAlliancePortalData portal = LogicDataTables.GetAlliancePortalData("Portal", null);
                    if (portal != null)
                    {
                        if (mode.IsInAttackPreparationMode())
                            mode.EndAttackPreparation();
                        LogicPlaceAlliancePortalCommand.PlaceAlliancePortal(level, portal, position.m_x, position.m_y);
                    }
                }
                else if (avatar.GetAllianceSiegeUnitData(0)?.GetData() is LogicCharacterData siege)
                {
                    if (mode.IsInAttackPreparationMode())
                        mode.EndAttackPreparation();
                    LogicPlaceAttackerCommand.PlaceAttacker(avatar, siege, level, position.m_x, position.m_y, true);
                }
            }

            LogicDataTable heroes = LogicDataTables.GetTable(LogicDataType.HERO);
            for (int i = 0; i < heroes.GetItemCount(); i++)
            {
                LogicHeroData hero = (LogicHeroData) heroes.GetItemAt(i);
                if (hero.GetVillageType() != level.GetVillageType() || !avatar.IsHeroAvailableForAttack(hero) ||
                    level.IsAttackerHeroPlaced(hero) || !FindPosition())
                    continue;

                if (mode.IsInAttackPreparationMode())
                    mode.EndAttackPreparation();
                int upgrade = avatar.GetUnitUpgradeLevelWithBooster(hero);
                level.SetAttackerHeroPlaced(hero, LogicPlaceHeroCommand.PlaceHero(avatar, hero, level, position.m_x, position.m_y,
                                                                                hero.GetHeroHitpoints(0, upgrade), upgrade, null, null, 0));
            }
            if (level.GetValue1216())
                level.CheckForReengagementReinforcements();
        }

        private static void LoadTestDeployClanCapitalUnits(LogicLevel level)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            LogicCompoundArea areas = level.GetValue1296().GetDeployArea();
            LogicVector2 position = new LogicVector2();
            LogicNpcAvatar trainer = LogicNpcAvatar.GetTrainerAvatar(level.GetHomeOwnerAvatar());
            LogicArrayList<LogicUnitSlot> fixedArmy = trainer?.GetFixedArmyUnits();
            LogicArrayList<LogicDataSlot> units = avatar.GetUnits();
            if (areas.Size() == 0)
                return;

            for (int i = 0; i < (fixedArmy?.Size() ?? units.Size()); i++)
            {
                LogicData item = fixedArmy != null ? fixedArmy[i].GetData() : units[i].GetData();
                if (item is not LogicCharacterData data || data.GetDataType() != LogicDataType.CAPITAL_CHARACTER)
                    continue;

                int count = fixedArmy != null ? fixedArmy[i].GetCount() : units[i].GetCount();
                for (int n = 0; n < count; n++)
                {
                    for (int attempt = 0; attempt < 10; attempt++)
                    {
                        LogicRect area = areas[random.Rand(areas.Size())];
                        int x = area.GetStartX() + random.Rand(area.GetEndX() - area.GetStartX());
                        int y = area.GetStartY() + random.Rand(area.GetEndY() - area.GetStartY());
                        if (!LogicDebugCommand.CanDeployUnit(level.GetTileMap(0), x, y, position))
                            continue;

                        if (fixedArmy == null || fixedArmy[i].GetCount() > 0)
                        {
                            if (level.GetGameMode().IsInAttackPreparationMode())
                                level.GetGameMode().EndAttackPreparation();
                            LogicPlaceAttackerCommand.PlaceAttacker(avatar, data, level, position.m_x, position.m_y);
                        }
                        break;
                    }
                }
            }
        }

        private static void LoadTestDeployBuilderBaseUnits(LogicLevel level)
        {
            LogicClientAvatar avatar = level.GetPlayerAvatar();
            LogicRandom random = new LogicRandom(level.GetLogicTime().GetTick());
            LogicGameMode mode = level.GetGameMode();
            int height = level.GetHeight() >> 9;
            int left = random.Rand(100) < 50 ? (level.GetWidth() >> 9) - 3 : 0;
            bool transpose = random.Rand(100) < 50;
            LogicTileMap map = level.GetTileMap(level.GetStage());
            LogicVector2 position = new LogicVector2();
            LogicDataTable slots = LogicDataTables.GetTable(LogicDataType.BB_UNIT_SLOT);
            for (int i = 0; i < slots.GetItemCount(); i++)
            {
                LogicBuilderBaseUnitSlot slot = avatar.GetBuilderBaseUnitSlot(slots.GetItemAt(i));
                if (slot == null)
                    continue;

                for (int attempt = 0; attempt < 10; attempt++)
                {
                    int x = transpose ? random.Rand(height) : left + random.Rand(3);
                    int y = transpose ? left + random.Rand(3) : random.Rand(height);
                    if (!LogicDebugCommand.CanDeployUnit(map, x, y, position))
                        continue;

                    int count = slot.UnitCount;
                    if (slot.IsHeroSlot())
                    {
                        if (count > 0)
                        {
                            if (slot.Unit is LogicHeroData hero && avatar.IsHeroAvailableForAttack(hero))
                            {
                                int upgrade = avatar.GetUnitUpgradeLevelWithBooster(hero);
                                int hp = hero.GetHeroHitpoints(avatar.GetHeroRegenerationSecondsLeft(hero, true), upgrade);
                                if (mode.IsInAttackPreparationMode())
                                    mode.EndAttackPreparation();
                                level.SetAttackerHeroPlaced(hero, LogicPlaceHeroCommand.PlaceHero(avatar, hero, level, position.m_x, position.m_y,
                                                                                               hp, upgrade, null, slot, 0));
                            }
                            break;
                        }

                        bool placed = false;
                        LogicArrayList<LogicCharacter> characters = slot.GetUnits();
                        for (int j = 0; j < characters.Size(); j++)
                        {
                            LogicCharacter unit = characters[j];
                            if (unit.GetData() != slot.Unit || !unit.GetRecalled() || unit.GetValue394() || !unit.IsAlive())
                                continue;

                            if (mode.IsInAttackPreparationMode())
                                mode.EndAttackPreparation();
                            unit.SetStage(level.GetStage());
                            unit.SetInitialPosition(position.m_x, position.m_y);
                            unit.DeployRecalled(0);
                            unit.GetCombatComponent().RefreshTarget(true);
                            LogicPlaceHeroCommand.OnHeroDeploy(unit, level);
                            level.SetAttackerHeroPlaced((LogicHeroData) unit.GetData(), unit);
                            level.GetBattleLog().IncrementDeployedAttackerUnits(unit.GetCharacterData(), 1);
                            level.GetBattleLog().SetCombatItemLevel(unit.GetData(), unit.GetUpgradeLevel());
                            level.GetGameListener().RecalledAttackerPlaced(slot);
                            placed = true;
                        }
                        if (placed)
                            break;
                        continue;
                    }

                    while (slot.GetHighestHPRecalledUnit() is LogicCharacter recalled)
                    {
                        if (mode.IsInAttackPreparationMode())
                            mode.EndAttackPreparation();
                        recalled.SetStage(level.GetStage());
                        recalled.SetInitialPosition(position.m_x, position.m_y);
                        recalled.DeployRecalled(0);
                        recalled.GetCombatComponent().RefreshTarget(true);
                        level.GetBattleLog().IncrementDeployedAttackerUnits(recalled.GetCharacterData(), 1);
                        level.GetBattleLog().SetCombatItemLevel(recalled.GetData(), recalled.GetUpgradeLevel());
                        level.GetGameListener().RecalledAttackerPlaced(slot);
                    }

                    if (count > 0)
                    {
                        if (mode.IsInAttackPreparationMode())
                            mode.EndAttackPreparation();
                        for (int n = 0; n < count; n++)
                            LogicPlaceAttackerCommand.PlaceAttacker(avatar, (LogicCharacterData) slot.Unit, level, position.m_x, position.m_y, false, slot);
                    }
                    break;
                }
            }
        }
    }
}
