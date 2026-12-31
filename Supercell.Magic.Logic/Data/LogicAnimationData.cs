namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicAnimationData : LogicData
    {
        public LogicAnimationData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            // LogicAnimationData.
        }

        public override void CreateReferences()
        {
            base.CreateReferences();
        }

        public string GetAnimationName(int index) => GetValue("Name", index);
        public bool GetHasDirections(int index) => GetClampedBooleanValue("HasDirections", index);
        public int GetVariationWeight(int index) => GetClampedIntegerValue("VariationWeight", index);
        public int GetActionFrame(int index) => GetClampedIntegerValue("ActionFrame", index);
        public string GetExportName(int index) => GetClampedValue("ExportName", index);
        public bool GetLooping(int index) => GetClampedBooleanValue("Looping", index);
        public bool GetStopToLast(int index) => GetClampedBooleanValue("StopToLast", index);
        public string GetSWF(int index) => GetClampedValue("SWF", index);
        public int GetScale(int index) => GetClampedIntegerValue("Scale", index);
        public bool GetSyncChildAnimations(int index) => GetClampedBooleanValue("SyncChildAnimations", index);
        public int GetColorMulR(int index) => GetClampedIntegerValue("ColorMulR", index);
        public int GetColorMulG(int index) => GetClampedIntegerValue("ColorMulG", index);
        public int GetColorMulB(int index) => GetClampedIntegerValue("ColorMulB", index);
        public int GetColorAddR(int index) => GetClampedIntegerValue("ColorAddR", index);
        public int GetColorAddG(int index) => GetClampedIntegerValue("ColorAddG", index);
        public int GetColorAddB(int index) => GetClampedIntegerValue("ColorAddB", index);
        public int GetDirectionCount(int index) => GetClampedIntegerValue("DirectionCount", index);
        public int GetDepthBias(int index) => GetClampedIntegerValue("DepthBias", index);
        public int GetEffectFrame(int index) => GetClampedIntegerValue("EffectFrame", index);
        public string GetEffect(int index) => GetClampedValue("Effect", index);
        public int GetLoopStartFrame(int index) => GetClampedIntegerValue("LoopStartFrame", index);
        public string GetSCW(int index) => GetClampedValue("SCW", index);
        public bool GetLookAtCamera(int index) => GetClampedBooleanValue("LookAtCamera", index);
        public int GetEffect3DFrame(int index) => GetClampedIntegerValue("Effect3DFrame", index);
        public string GetParticleEffectSleep(int index) => GetClampedValue("ParticleEffectSleep", index);
        public int GetOffsetY(int index) => GetClampedIntegerValue("OffsetY", index);
        public string GetParticleEffect3D(int index) => GetClampedValue("ParticleEffect3D", index);
        public string GetHideGeometry(int index) => GetClampedValue("HideGeometry", index);
        public int GetHideGeometryFrame(int index) => GetClampedIntegerValue("HideGeometryFrame", index);
        public int GetStartFrame(int index) => GetClampedIntegerValue("StartFrame", index);
        public int GetEndFrame(int index) => GetClampedIntegerValue("EndFrame", index);
        public string GetParticleEffec3D(int index) => GetClampedValue("ParticleEffec3D", index);
        public int GetEffectFrame3D(int index) => GetClampedIntegerValue("Effect 3D Frame", index);
        public int GetHUDOffsetY(int index) => GetClampedIntegerValue("HUDOffsetY", index);
        public string GetTransitions(int index) => GetClampedValue("Transitions", index);
        public string GetAnimationBeginExpression(int index) => GetClampedValue("AnimationBeginExpression", index);
        public string GetAnimationEndExpression(int index) => GetClampedValue("AnimationEndExpression", index);
        public string GetAnimationExpression(int index) => GetClampedValue("AnimationExpression", index);
        public int GetEffect3dFrame(int index) => GetClampedIntegerValue("Effect3dFrame", index);
        public int GetParticleEffects3D(int index) => GetClampedIntegerValue("ParticleEffects3D", index);
        public string GetInterpolationMode(int index) => GetClampedValue("InterpolationMode", index);
    }
}