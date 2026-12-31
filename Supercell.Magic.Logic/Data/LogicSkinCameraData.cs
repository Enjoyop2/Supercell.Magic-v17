namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicSkinCameraData : LogicData
    {
        public LogicSkinCameraData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetViewName(int index) => this.GetValue("Name", index);
        public string GetAnimType(int index) => this.GetClampedValue("AnimType", index);
        public int GetDefaultModelRotation(int index) => this.GetClampedIntegerValue("DefaultModelRotation", index);
        public int GetFocusDistance(int index) => this.GetClampedIntegerValue("FocusDistance", index);
        public int GetFov(int index) => this.GetClampedIntegerValue("Fov", index);
        public string GetPosition(int index) => this.GetClampedValue("Position", index);
        public string GetRotation(int index) => this.GetClampedValue("Rotation", index);
        public string GetViewType(int index) => this.GetClampedValue("ViewType", index);
        public int GetDistance(int index) => this.GetClampedIntegerValue("Distance", index);
    }
}
