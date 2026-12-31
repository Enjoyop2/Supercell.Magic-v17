namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public sealed class LogicParticle3DEffectData : LogicData
    {
        public LogicParticle3DEffectData(CSVRow row, LogicDataTable table) : base(row, table)
        {
        }

        public string GetEmitter(int index) => this.GetClampedValue("Emitter", index);
        public string GetAttachToBone(int index) => this.GetClampedValue("AttachToBone", index);
        public bool GetOnTop(int index) => this.GetClampedBooleanValue("OnTop", index);
        public bool GetBoundsCheck(int index) => this.GetClampedBooleanValue("BoundsCheck", index);
        public int GetParticleSizeForBoundsCheck(int index) => this.GetClampedIntegerValue("ParticleSizeForBoundsCheck", index);
        public int GetDepthBias(int index) => this.GetClampedIntegerValue("DepthBias", index);
        public string GetAttachTransform(int index) => this.GetClampedValue("AttachTransform", index);
        public string GetRotation(int index) => this.GetClampedValue("Rotation", index);
    }
}
