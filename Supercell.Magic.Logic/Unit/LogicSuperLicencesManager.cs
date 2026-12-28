namespace Supercell.Magic.Logic.Unit
{
    using System.Collections.Generic;
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;
    using Supercell.Magic.Titan.Util;

    /// <summary>The super licences that a home owns for a while. They decide which super troops it can use.</summary>
    public class LogicSuperLicencesManager
    {
        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicSuperLicenceData> m_licences = new LogicArrayList<LogicSuperLicenceData>();
        private readonly Dictionary<int, int> m_licenceEnds = new Dictionary<int, int>();

        public LogicSuperLicencesManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void Load(LogicJSONObject jsonObject)
        {
            LogicJSONHelper.CopyMapFromJSON(jsonObject.GetJSONArray("licence_ends"), this.m_licenceEnds);

            foreach (int licenceId in this.m_licenceEnds.Keys)
            {
                LogicSuperLicenceData licence = (LogicSuperLicenceData) LogicDataTables.GetDataById(licenceId, LogicDataType.SUPER_LICENCE);

                if (licence != null)
                {
                    this.m_licences.Add(licence);
                }
                else
                {
                    Debugger.Warning("Unknown Super Licence id in owned licences " + licenceId);
                }
            }
        }

        public LogicJSONObject Save()
        {
            LogicJSONObject jsonObject = new LogicJSONObject();
            jsonObject.Put("licence_ends", LogicJSONHelper.CreateJSONFromMap(this.m_licenceEnds));
            return jsonObject;
        }

        /// <summary>Whether the home can use the unit now. A super troop needs an own licence or an event that gives one for free.</summary>
        public bool IsAllowed(LogicCombatItemData data)
        {
            // v17.360.13 LogicSuperLicencesManager::isAllowed (0x100BC9640)
            if (!data.IsEnabledBySuperLicence())
            {
                return true;
            }

            for (int i = 0; i < this.m_licences.Size(); i++)
            {
                if (this.m_licences[i].GetReplacement() == data)
                {
                    return this.m_licences[i].IsEnabled(this.m_level.GetCalendar());
                }
            }

            return this.m_level.GetCalendar().IsFreeSuperLicenceGrantedForCombatItem(data, this.m_level);
        }

        /// <summary>Takes away the licences that ran out. Only the owner's own game does that.</summary>
        public void Tick()
        {
            // v17.360.13 LogicSuperLicencesManager::tick (0x100BC8E4C)
            for (int i = 0; this.m_level.GetState() == 1 && i < this.m_licences.Size(); i++)
            {
                if (this.GetRemainingLicenceDuration(this.m_licences[i]) <= 0)
                {
                    this.RemoveLicence(this.m_licences[i--]);
                }
            }
        }

        public bool HasActiveLicence(LogicSuperLicenceData licence)
        {
            return this.m_licences.IndexOf(licence) != -1;
        }

        public int GetRemainingLicenceDuration(LogicSuperLicenceData licence)
        {
            return LogicMath.Max(0, this.m_licenceEnds[licence.GetGlobalID()] - this.m_level.GetGameMode().GetCurrentTime());
        }

        public void AddLicence(LogicSuperLicenceData licence)
        {
            // v17.360.13 LogicSuperLicencesManager::addLicence (0x100BC990C)
            this.m_licences.Add(licence);
            this.m_licenceEnds[licence.GetGlobalID()] = this.m_level.GetGameMode().GetCurrentTime() + licence.GetDuration();
            this.m_level.GetActionsTracker().ActivatedSuperLicence();
        }

        /// <summary>The super troops of the licence leave the army. An event can still give them back.</summary>
        public void RemoveLicence(LogicSuperLicenceData licence)
        {
            // v17.360.13 LogicSuperLicencesManager::removeLicence (0x100BC9220)
            this.m_licences.Remove(this.m_licences.IndexOf(licence));
            this.m_licenceEnds.Remove(licence.GetGlobalID());

            if (this.m_level.GetLiveGlobalManager().IsArmyLoadoutsEnabled())
            {
                LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();
                int unitCount = playerAvatar.GetUnitCount(licence.GetReplacement());

                if (unitCount > 0)
                {
                    playerAvatar.CommodityCountChangeHelper(0, licence.GetReplacement(), -unitCount);
                    this.m_level.GetComponentManagerById(0).DivideAvatarUnitsToStorages(0);
                }

                this.m_level.ApplyActiveArmyLoadoutToUnits();
            }
        }

        /// <summary>v17.360.13 0x100BC9ADC. Unlike the expiry of one licence, this does not change the army.</summary>
        public void RemoveAllLicences()
        {
            this.m_licences.Clear();
            this.m_licenceEnds.Clear();
            this.m_level.GetGameListener()?.AvailableTroopsChanged();
        }

        public int GetActiveLicenceCount()
        {
            return this.m_licences.Size();
        }

        public int GetMaxActiveLicences()
        {
            return LogicSuperLicencesManager.GetMaxActiveLicences(this.m_level.GetTownHallLevel(0));
        }

        public static int GetMaxActiveLicences(int townHallLevel)
        {
            LogicGlobals globals = LogicDataTables.GetGlobals();
            return townHallLevel >= globals.GetMinTownHallLevelForSuperLicences() ? globals.GetMaxActiveSuperLicences() : 0;
        }

        /// <summary>Whether the home could get the licence for this unit.</summary>
        public bool CouldBeAllowed(LogicCombatItemData data)
        {
            // v17.360.13 LogicSuperLicencesManager::couldBeAllowed (0x100BC96D8)
            if (!data.IsEnabledBySuperLicence())
            {
                return true;
            }

            LogicSuperLicenceData licence = LogicSuperLicenceData.FindLicenceGivingItem(data);

            return licence != null && licence.IsEnabled(this.m_level.GetCalendar()) && this.MeetsLicenceUnlockRestriction(licence);
        }

        /// <summary>The town hall is high enough, and the home has the troop that becomes the super troop at the level it needs.</summary>
        public bool MeetsLicenceUnlockRestriction(LogicSuperLicenceData licence)
        {
            // v17.360.13 LogicSuperLicencesManager::meetsLicenceUnlockRestriction (0x100BC97C8)
            LogicCombatItemData original = licence.GetOriginal();
            int productionHouseLevel = this.m_level.GetGameObjectManagerAt(0).GetHighestBuildingLevel(original.GetProductionHouseData(), false);

            return this.m_level.GetTownHallLevel(original.GetVillageType()) >= LogicDataTables.GetGlobals().GetMinTownHallLevelForSuperLicences() &&
                   this.m_level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(original) >= licence.GetMinOriginalLevel() &&
                   original.IsUnlockedForProductionHouseLevel(productionHouseLevel, this.m_level);
        }

        /// <summary>Super troops that are left from an old licence take its place until they are gone.</summary>
        public bool MeetsTrainedItemRestriction(LogicSuperLicenceData licence)
        {
            // v17.360.13 LogicSuperLicencesManager::meetsTrainedItemRestriction (0x100BC9BA8)
            LogicDataTable table = LogicDataTables.GetTable(LogicDataType.SUPER_LICENCE);
            int usedLicences = 0;

            for (int i = 0; i < table.GetItemCount(); i++)
            {
                LogicSuperLicenceData other = (LogicSuperLicenceData) table.GetItemAt(i);
                LogicCombatItemData replacement = other.GetReplacement();

                if (this.HasActiveLicence(other) ||
                    !this.IsCurrentlyActivatedFromEvent(other) &&
                    (this.m_level.GetPlayerAvatar().GetUnitCount(replacement) > 0 ||
                     this.m_level.GetGameObjectManagerAt(replacement.GetVillageType()).GetUnitProduction(replacement.GetProductionQueueType()).IsInQueue(replacement)))
                {
                    if (other == licence)
                    {
                        return true;
                    }

                    usedLicences += 1;
                }
            }

            return usedLicences < this.GetMaxActiveLicences();
        }

        /// <summary>What the licence costs now. An event can make it cheaper.</summary>
        public int GetCost(LogicSuperLicenceData licence)
        {
            // v17.360.13 LogicSuperLicencesManager::getCost (0x100BC9B54)
            LogicSuperTroopDiscountEvent calendarEvent =
                (LogicSuperTroopDiscountEvent) this.m_level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicSuperTroopDiscountEvent.EVENT_TYPE);

            return calendarEvent != null ? (int) (calendarEvent.GetDiscountedCostPercent() * (long) licence.GetResourceCost() / 100) : licence.GetResourceCost();
        }

        /// <summary>The event that has the super troop on its track. The player must get it there and cannot buy the licence.</summary>
        public LogicCalendarEventProgressTrack CanBeActivatedFromEvent(LogicSuperLicenceData licence)
        {
            // v17.360.13 LogicSuperLicencesManager::canBeActivatedFromEvent (0x100BCA008)
            LogicProgressTrackEventManager progressTrackEventManager = this.m_level.GetProgressTrackEventManager();
            return progressTrackEventManager.GetEventSuperTroop() == licence.GetReplacement() ? progressTrackEventManager.GetActiveEvent() : null;
        }

        public bool IsCurrentlyActivatedFromEvent(LogicSuperLicenceData licence)
        {
            // v17.360.13 LogicSuperLicencesManager::isCurrentlyActivatedFromEvent (0x100BC9FD8)
            return this.m_level.GetCalendar().IsFreeSuperLicenceGrantedForCombatItem(licence.GetReplacement(), this.m_level);
        }
    }
}
