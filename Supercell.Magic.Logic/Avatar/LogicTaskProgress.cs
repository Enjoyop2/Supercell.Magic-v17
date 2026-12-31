namespace Supercell.Magic.Logic.Avatar
{
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Math;

    public sealed class LogicTaskProgress
    {
        private int m_expirationTime;
        private int m_progressType = -1;
        private int m_progress;

        public void InitWithTask(LogicTask task)
        {
            this.m_progressType = ((LogicTaskData) task.GetData()).GetProgressType();
        }

        public int GetExpirationTime()
        {
            return this.m_expirationTime;
        }

        public void SetExpirationTime(int value)
        {
            this.m_expirationTime = value;
        }

        public int GetProgress()
        {
            return this.m_progress;
        }

        public void SetProgress(int value)
        {
            this.m_progress = value;
        }

        public void ReportProgress(LogicTask task, int progress)
        {
            switch (this.m_progressType)
            {
                case 0:
                    this.m_progress += progress;
                    break;
                case 1:
                    this.m_progress = progress != 0 ? this.m_progress + progress : 0;
                    break;
                case 2:
                    this.m_progress = LogicMath.Max(this.m_progress, progress);
                    break;
                default:
                    Debugger.Error("LogicTaskProgress::reportProgress Unknown progress type");
                    break;
            }

            this.m_progress = LogicMath.Min(this.m_progress, task.GetQuantity());
        }

        public bool IsTaskComplete(LogicTask task)
        {
            return this.m_progress >= task.GetQuantity();
        }

        public void Decode(ByteStream stream)
        {
            this.m_expirationTime = stream.ReadVInt();
            this.m_progressType = stream.ReadVInt();
            this.m_progress = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.m_expirationTime);
            encoder.WriteVInt(this.m_progressType);
            encoder.WriteVInt(this.m_progress);
        }

        internal void Load(LogicJSONObject json)
        {
            this.m_expirationTime = LogicJSONHelper.GetInt(json, "m_expirationTime", 0);
            this.m_progressType = LogicJSONHelper.GetInt(json, "m_progressType", 0);
            this.m_progress = LogicJSONHelper.GetInt(json, "m_progressCount", 0);
        }

        internal void Save(LogicJSONObject json)
        {
            LogicJSONHelper.SetInt(json, "m_expirationTime", this.m_expirationTime);
            LogicJSONHelper.SetInt(json, "m_progressType", this.m_progressType);
            LogicJSONHelper.SetInt(json, "m_progressCount", this.m_progress);
        }

        public int GetProgressType() => this.m_progressType;
        public void SetProgressType(int value) => this.m_progressType = value;
    }
}
