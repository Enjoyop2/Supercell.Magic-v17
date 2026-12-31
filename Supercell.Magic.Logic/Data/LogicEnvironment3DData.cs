namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicEnvironment3DData : LogicData
    {
        public LogicEnvironment3DData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetDiffuse() => this.GetValue("Diffuse", 0);
        public string GetDiffuseMultiplier() => this.GetValue("DiffuseMultiplier", 0);
        public string GetSpecular() => this.GetValue("Specular", 0);
        public string GetSpecularMultiplier() => this.GetValue("SpecularMultiplier", 0);
    }
}
