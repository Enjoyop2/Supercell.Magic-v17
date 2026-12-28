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
        public int ExpirationTime { get; set; }
        public int ProgressType { get; set; } = -1;
        public int Progress { get; set; }

        public void InitWithTask(LogicTask task)
        {
            this.ProgressType = ((LogicTaskData) task.Data).GetProgressType();
        }

        public int GetExpirationTime()
        {
            return this.ExpirationTime;
        }

        public void SetExpirationTime(int value)
        {
            this.ExpirationTime = value;
        }

        public int GetProgress()
        {
            return this.Progress;
        }

        public void SetProgress(int value)
        {
            this.Progress = value;
        }

        /// <summary>Adds the progress, starts over when a chain breaks, or keeps the best result. The goal is the limit.</summary>
        public void ReportProgress(LogicTask task, int progress)
        {
            switch (this.ProgressType)
            {
                case 0:
                    this.Progress += progress;
                    break;
                case 1:
                    this.Progress = progress != 0 ? this.Progress + progress : 0;
                    break;
                case 2:
                    this.Progress = LogicMath.Max(this.Progress, progress);
                    break;
                default:
                    Debugger.Error("LogicTaskProgress::reportProgress Unknown progress type");
                    break;
            }

            this.Progress = LogicMath.Min(this.Progress, task.Quantity);
        }

        public bool IsTaskComplete(LogicTask task)
        {
            return this.Progress >= task.Quantity;
        }

        public void Decode(ByteStream stream)
        {
            this.ExpirationTime = stream.ReadVInt();
            this.ProgressType = stream.ReadVInt();
            this.Progress = stream.ReadVInt();
        }

        public void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteVInt(this.ExpirationTime);
            encoder.WriteVInt(this.ProgressType);
            encoder.WriteVInt(this.Progress);
        }

        internal void Load(LogicJSONObject json)
        {
            this.ExpirationTime = LogicJSONHelper.GetInt(json, "m_expirationTime", 0);
            this.ProgressType = LogicJSONHelper.GetInt(json, "m_progressType", 0);
            this.Progress = LogicJSONHelper.GetInt(json, "m_progressCount", 0);
        }

        internal void Save(LogicJSONObject json)
        {
            LogicJSONHelper.SetInt(json, "m_expirationTime", this.ExpirationTime);
            LogicJSONHelper.SetInt(json, "m_progressType", this.ProgressType);
            LogicJSONHelper.SetInt(json, "m_progressCount", this.Progress);
        }
    }
}
