namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.GameObject.Component;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Time;
    using Supercell.Magic.Logic.Util;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Util;

    public class LogicGuardianManager
    {
        private readonly LogicLevel m_level;
        private readonly LogicArrayList<LogicGuardian> m_guardians = new LogicArrayList<LogicGuardian>();
        private int m_version = 1;
        private bool m_seenInfoScreen;

        public LogicGuardianManager(LogicLevel level)
        {
            this.m_level = level;
        }

        public void Clear()
        {
            for (int i = 0; i < this.m_guardians.Size(); i++)
                this.m_guardians[i].Destruct();
            this.m_guardians.Clear();
        }

        private LogicGameObject GetHousing()
        {
            var components = this.m_level.GetComponentManagerById(0).GetComponents(LogicComponentType.GUARDIAN);
            return components.Size() > 0 ? components[0].GetParent() : null;
        }

        public void Initialize()
        {
            if (this.m_level.IsNpcVillage() || this.m_level.GetCapitalDistrict() != null)
                return;

            var housing = this.GetHousing();
            var table = LogicDataTables.GetTable(LogicDataType.GUARDIAN);
            for (int i = 0; table != null && i < table.GetItemCount(); i++)
            {
                var data = (LogicGuardianData) table.GetItemAt(i);
                var guardian = this.GetGuardian(data);
                if (guardian != null && data.IsDeprecated())
                {
                    guardian.Destruct();
                    this.m_guardians.Remove(this.m_guardians.IndexOf(guardian));
                }
                else if (guardian == null && housing != null && !data.IsDeprecated())
                    this.m_guardians.Add(new LogicGuardian(this.m_level, data, housing));
            }
        }

        public LogicArrayList<LogicGuardianData> GetGuardians()
        {
            var result = new LogicArrayList<LogicGuardianData>(this.m_guardians.Size());
            for (int i = 0; i < this.m_guardians.Size(); i++)
                result.Add(this.m_guardians[i].GetData());
            return result;
        }

        private LogicGuardian GetGuardian(LogicGuardianData guardian)
        {
            for (int i = 0; guardian != null && i < this.m_guardians.Size(); i++)
                if (this.m_guardians[i].GetData() == guardian)
                    return this.m_guardians[i];
            return null;
        }

        public LogicGuardianData GetGuardianFromWorkerTarget(LogicGameObject workerTarget)
        {
            for (int i = 0; i < this.m_guardians.Size(); i++)
                if (this.m_guardians[i].GetWorkerTarget() == workerTarget)
                    return this.m_guardians[i].GetData();
            return null;
        }

        public virtual bool HasGuardian(LogicGuardianData guardian) => this.GetGuardian(guardian) != null;
        public virtual int GetUpgradeLevel(LogicGuardianData guardian) => this.GetGuardian(guardian)?.GetUpgradeLevel() ?? -1;
        public virtual bool IsUpgrading(LogicGuardianData guardian) => this.GetGuardian(guardian)?.IsUpgrading() == true;
        internal LogicGameObject GetWorkerTarget(LogicGuardianData guardian) => this.GetGuardian(guardian)?.GetWorkerTarget();
        internal LogicTimer GetUpgradeTimer(LogicGuardianData guardian) => this.GetGuardian(guardian)?.GetUpgradeTimer();

        public int GetRemainingUpgradeSeconds(LogicGuardianData guardian) => this.GetGuardian(guardian)?.GetRemainingUpgradeSeconds() ?? 0;
        public int GetUpgradeTime(LogicGuardianData guardian) => this.GetGuardian(guardian)?.GetUpgradeTime() ?? 0;
        public virtual void SetMenuSeen(bool seen) => this.m_seenInfoScreen = seen;

        public virtual bool CanStartUpgrading(LogicGuardianData guardian)
        {
            var entry = this.GetGuardian(guardian);
            var owner = this.m_level.GetHomeOwnerAvatar();
            if (entry == null || guardian.IsDeprecated() || entry.IsUpgrading() || this.GetHousing() == null || owner == null)
                return false;

            int townHall = owner.GetTownHallLevel(0);
            var upgrade = guardian.GetUpgradeData();
            int levels = System.Math.Max(guardian.GetArraySize("Level"), guardian.GetArraySize("Strength"));
            for (int i = levels - 1; i > entry.GetUpgradeLevel(); i--)
            {
                int required = upgrade != null && i <= upgrade.GetArraySize("UpgradeLevel") ? upgrade.GetRequiredTownHallLevel(i - 1) : 18;
                if (townHall >= required - 1)
                    return true;
            }
            return false;
        }

        public virtual void StartUpgrading(LogicGuardianData guardian) => this.GetGuardian(guardian)?.StartUpgrading();
        public virtual void FinishUpgrading(LogicGuardianData guardian) => this.GetGuardian(guardian)?.FinishUpgrading();
        public virtual void CancelUpgrade(LogicGuardianData guardian) => this.GetGuardian(guardian)?.CancelUpgrade();

        public virtual bool SpeedUpUpgrade(LogicGuardianData guardian, int costType)
        {
            var entry = this.GetGuardian(guardian);
            if (entry == null || !entry.IsUpgrading() || this.m_level.GetHomeOwnerAvatar() is not LogicClientAvatar player)
                return false;

            int next = entry.GetUpgradeLevel() + 1;
            if (costType == 0)
            {
                int cost = LogicGamePlayUtil.GetSpeedUpCost(entry.GetRemainingUpgradeSeconds(), 0, 0, this.m_level);
                if (!player.HasEnoughDiamonds(cost, true, this.m_level))
                    return false;
                player.UseDiamonds(cost);
                player.GetChangeListener().DiamondPurchaseMade(34, guardian.GetGlobalID(), next, cost, 0);
            }
            else if (costType == 1)
            {
                var book = LogicGamePlayUtil.GetSpeedupBoosterIfHasEnough(guardian.GetCharacter(), player, 1);
                if (book == null)
                    return false;
                player.CommodityCountChangeHelper(0, book, -1);
                player.GetChangeListener().GuardianUpgradeBoosterUsed(book, 16, guardian.GetGlobalID(), next, 1, player.GetBoosterCount(book), 0);
            }
            else
                return false;
            entry.FinishUpgrading();
            return true;
        }

        public void Tick()
        {
            for (int i = 0; i < this.m_guardians.Size(); i++)
                this.m_guardians[i].Tick();
        }

        public void FastForwardTime(int seconds)
        {
            for (int i = 0; i < this.m_guardians.Size(); i++)
                this.m_guardians[i].FastForwardTime(seconds);
        }

        public void LoadingFinished()
        {
            var housing = this.GetHousing();
            for (int i = 0; i < this.m_guardians.Size(); i++)
                this.m_guardians[i].LoadingFinished(housing);
            this.Initialize();
            this.m_version = 1;
        }

        public LogicJSONObject Save()
        {
            var json = new LogicJSONObject();
            json.Put("m_version", new LogicJSONNumber(this.m_version));
            json.Put("m_seenInfoScreen", new LogicJSONBoolean(this.m_seenInfoScreen));
            if (this.m_guardians.Size() > 0)
            {
                var array = new LogicJSONArray(this.m_guardians.Size());
                for (int i = 0; i < this.m_guardians.Size(); i++)
                    array.Add(this.m_guardians[i].Save());
                json.Put("m_pGuardians", array);
            }
            return json;
        }

        public void Load(LogicJSONObject json)
        {
            this.Clear();
            this.m_version = json.GetJSONNumber("m_version")?.GetIntValue() ?? 0;
            this.m_seenInfoScreen = json.GetJSONBoolean("m_seenInfoScreen")?.IsTrue() ?? false;
            var array = json.GetJSONArray("m_pGuardians");
            for (int i = 0; array != null && i < array.Size(); i++)
            {
                if (array.Get(i) is LogicJSONObject entry && entry.Get("m_pGuardian") is LogicJSONNumber id &&
                    LogicDataTables.GetDataById(id.GetIntValue()) is LogicGuardianData data)
                {
                    var guardian = new LogicGuardian(this.m_level, data, this.GetHousing());
                    guardian.Load(entry);
                    this.m_guardians.Add(guardian);
                }
            }
        }
    }
}
