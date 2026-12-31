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

        public bool IsAllowed(LogicCombatItemData data)
        {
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

        public void Tick()
        {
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
            this.m_licences.Add(licence);
            this.m_licenceEnds[licence.GetGlobalID()] = this.m_level.GetGameMode().GetCurrentTime() + licence.GetDuration();
            this.m_level.GetActionsTracker().ActivatedSuperLicence();
        }

        public void RemoveLicence(LogicSuperLicenceData licence)
        {
            this.m_licences.Remove(this.m_licences.IndexOf(licence));
            this.m_licenceEnds.Remove(licence.GetGlobalID());
            this.m_level.GetGameListener()?.AvailableTroopsChanged();

            LogicClientAvatar playerAvatar = this.m_level.GetPlayerAvatar();

            if (!licence.GetReplacement().IsEnabledByEvent(playerAvatar))
            {
                int unitCount = playerAvatar.GetUnitCount(licence.GetReplacement());

                if (unitCount > 0)
                {
                    playerAvatar.CommodityCountChangeHelper(0, licence.GetReplacement(), -unitCount);
                    this.m_level.GetComponentManagerById(0).DivideAvatarUnitsToStorages(0);
                }

                this.m_level.ApplyActiveArmyLoadoutToUnits();
            }
        }

        // Clearing all licences leaves the army intact.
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

        public bool CouldBeAllowed(LogicCombatItemData data)
        {
            if (!data.IsEnabledBySuperLicence())
            {
                return true;
            }

            LogicSuperLicenceData licence = LogicSuperLicenceData.FindLicenceGivingItem(data);

            return licence != null && licence.IsEnabled(this.m_level.GetCalendar()) && this.MeetsLicenceUnlockRestriction(licence);
        }

        public bool MeetsLicenceUnlockRestriction(LogicSuperLicenceData licence)
        {
            LogicCombatItemData original = licence.GetOriginal();
            int productionHouseLevel = this.m_level.GetGameObjectManagerAt(0).GetHighestBuildingLevel(original.GetProductionHouseData(), false);

            return this.m_level.GetTownHallLevel(original.GetVillageType()) >= LogicDataTables.GetGlobals().GetMinTownHallLevelForSuperLicences() &&
                   this.m_level.GetHomeOwnerAvatar().GetUnitUpgradeLevel(original) >= licence.GetMinOriginalLevel() &&
                   original.IsUnlockedForProductionHouseLevel(productionHouseLevel, this.m_level);
        }

        public bool MeetsTrainedItemRestriction(LogicSuperLicenceData licence)
        {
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

        public int GetCost(LogicSuperLicenceData licence)
        {
            LogicSuperTroopDiscountEvent calendarEvent =
                (LogicSuperTroopDiscountEvent) this.m_level.GetCalendar().GetFirstActiveCalendarEventOfType(LogicSuperTroopDiscountEvent.EVENT_TYPE);

            return calendarEvent != null ? (int) (calendarEvent.GetDiscountedCostPercent() * (long) licence.GetResourceCost() / 100) : licence.GetResourceCost();
        }

        public LogicCalendarEventProgressTrack CanBeActivatedFromEvent(LogicSuperLicenceData licence)
        {
            LogicProgressTrackEventManager progressTrackEventManager = this.m_level.GetProgressTrackEventManager();
            return progressTrackEventManager.GetEventSuperTroop() == licence.GetReplacement() ? progressTrackEventManager.GetActiveEvent() : null;
        }

        public bool IsCurrentlyActivatedFromEvent(LogicSuperLicenceData licence)
        {
            return this.m_level.GetCalendar().IsFreeSuperLicenceGrantedForCombatItem(licence.GetReplacement(), this.m_level);
        }
    }
}
