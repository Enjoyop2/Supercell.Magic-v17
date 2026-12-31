namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicObject3DData : LogicData
    {
        public LogicObject3DData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetGeometry() => this.GetValue("Geometry", 0);
        public string GetTexture() => this.GetValue("Texture", 0);
        public string GetNormalMap() => this.GetValue("NormalMap", 0);
        public string GetMaterialMap() => this.GetValue("MaterialMap", 0);
        public string GetEmissionMap() => this.GetValue("EmissionMap", 0);
        public string GetOpacityMap() => this.GetValue("OpacityMap", 0);
        public int GetCameraDistance() => this.GetIntegerValue("CameraDistance", 0);
        public int GetViewportWidth() => this.GetIntegerValue("ViewportWidth", 0);
        public int GetViewportHeight() => this.GetIntegerValue("ViewportHeight", 0);
        public string GetParticleEffect3D() => this.GetValue("ParticleEffect3D", 0);
        public string GetEnvironment() => this.GetValue("Environment", 0);
        public int GetOutlineSize() => this.GetIntegerValue("OutlineSize", 0);
    }
}
