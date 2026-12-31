namespace Supercell.Magic.Logic.Manager
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.Json;

    internal sealed class LogicHeroProgressionNode
    {
        internal const int TYPE_REWARD = 0;
        internal const int TYPE_QUEST = 1;

        internal const int STATE_LOCKED = 0;
        internal const int STATE_OPEN = 1;
        internal const int STATE_CLAIMED = 2;
        internal const int STATE_FAILED = 3;
        internal const int STATE_REACTIVATED = 4;
        internal const int STATE_DEAD = 5;

        // Rows of the event count from 0. Without a row the snapshot has the settings.
        internal const int ROW_REMOVED = -1;
        internal const int ROW_OLDER_EVENT = -2;

        private readonly int m_t;
        private readonly int m_th;
        private int m_rowIndex;
        private int m_ns;
        private int m_nat;
        private int m_nqp;
        private bool m_nro;
        private LogicHeroProgressionNodeSnapshot m_snap;
        private LogicTask m_task;

        internal LogicHeroProgressionNode(int type, int rowIndex, int threshold)
        {
            this.m_t = type;
            this.m_th = threshold;
            this.m_rowIndex = rowIndex;
            this.m_snap = new LogicHeroProgressionNodeSnapshot();
        }

        internal LogicHeroProgressionNode(LogicJSONObject json)
        {
            this.m_t = LogicJSONHelper.GetInt(json, "t", 0);
            this.m_th = LogicJSONHelper.GetInt(json, "th", 0);
            this.m_ns = LogicJSONHelper.GetInt(json, "ns", 0);
            this.m_nat = LogicJSONHelper.GetInt(json, "nat", 0);
            this.m_nqp = LogicJSONHelper.GetInt(json, "nqp", 0);
            this.m_nro = LogicJSONHelper.GetInt(json, "nro", 0) != 0;
            this.m_rowIndex = LogicJSONHelper.GetInt(json, "hist", 0) != 0 ? LogicHeroProgressionNode.ROW_OLDER_EVENT : LogicHeroProgressionNode.ROW_REMOVED;

            if (json.GetJSONObject("snap") is LogicJSONObject snapshot)
            {
                this.m_snap = new LogicHeroProgressionNodeSnapshot();
                this.m_snap.Load(snapshot, this.m_t);
            }
        }

        internal bool IsQuest() => this.m_t != LogicHeroProgressionNode.TYPE_REWARD;
        internal int GetNodeType() => this.m_t;
        internal int GetThreshold() => this.m_th;
        internal int GetRowIndex() => this.m_rowIndex;
        internal void SetRowIndex(int value) => this.m_rowIndex = value;
        internal int GetState() => this.m_ns;
        internal void SetState(int value) => this.m_ns = value;
        internal int GetActivationTime() => this.m_nat;
        internal void SetActivationTime(int value) => this.m_nat = value;
        internal int GetQuestProgress() => this.m_nqp;
        internal void SetQuestProgress(int value) => this.m_nqp = value;
        internal bool IsReactivated() => this.m_nro;
        internal void SetReactivated(bool value) => this.m_nro = value;
        internal LogicHeroProgressionNodeSnapshot GetSnapshot() => this.m_snap;
        internal LogicTask GetTask() => this.m_task;
        internal void SetTask(LogicTask value) => this.m_task = value;

        internal void Reset()
        {
            this.m_ns = LogicHeroProgressionNode.STATE_LOCKED;
            this.m_nat = 0;
            this.m_nqp = 0;
            this.m_nro = false;
        }

        internal void Restore(LogicHeroProgressionNode saved)
        {
            this.m_ns = saved.m_ns;
            this.m_nat = saved.m_nat;
            this.m_nqp = saved.m_nqp;
            this.m_nro = saved.m_nro;

            if (saved.m_snap != null)
            {
                this.m_snap = saved.m_snap;
            }

            if (saved.m_rowIndex == LogicHeroProgressionNode.ROW_OLDER_EVENT)
            {
                this.m_rowIndex = LogicHeroProgressionNode.ROW_OLDER_EVENT;
            }
        }

        internal LogicJSONObject Save()
        {
            LogicJSONObject json = new LogicJSONObject();
            json.Put("t", new LogicJSONNumber(this.m_t));
            json.Put("th", new LogicJSONNumber(this.m_th));
            json.Put("ns", new LogicJSONNumber(this.m_ns));
            json.Put("nat", new LogicJSONNumber(this.m_nat));
            json.Put("nqp", new LogicJSONNumber(this.m_nqp));
            json.Put("nro", new LogicJSONNumber(this.m_nro ? 1 : 0));

            if (this.m_rowIndex == LogicHeroProgressionNode.ROW_OLDER_EVENT)
            {
                json.Put("hist", new LogicJSONNumber(1));
            }

            if (this.m_ns != LogicHeroProgressionNode.STATE_LOCKED && this.m_snap != null)
            {
                json.Put("snap", this.m_snap.Save());
            }

            return json;
        }

        internal void GetChecksum(ChecksumHelper checksum)
        {
            checksum.StartObject("");
            checksum.WriteValue("t", this.m_t);
            checksum.WriteValue("th", this.m_th);
            checksum.WriteValue("ns", this.m_ns);
            checksum.WriteValue("nat", this.m_nat);
            checksum.WriteValue("nqp", this.m_nqp);
            checksum.WriteValue("nro", this.m_nro ? 1 : 0);
            checksum.EndObject();
        }
    }
}
