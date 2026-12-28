namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicProjectileVisData : LogicData
    {
        private string m_swf;
        private string m_exportName;
        private string m_shadowSWF;
        private string m_shadowExportName;
        private LogicEffectData m_effectData;
        private bool m_rotateEffect;
        private LogicEffectData m_destroyedEffectData;
        private LogicEffectData m_bounceEffectData;
        private LogicEffectData m_spawnEffect;
        private LogicParticleEmitterData m_particleEmitterData;
        private bool m_rotateEmitter;
        private LogicData m_value256;
        private bool m_useParentAnimation3D;
        private int m_startHeight;
        private int m_scale;
        private int m_ballisticHeight;
        private int m_trajectoryStyle;
        private int m_directionCount;
        private int m_depthBiasFront;
        private int m_depthBiasBack;
        private bool m_ballistic;
        private bool m_playOnce;
        private bool m_useRotate;
        private bool m_useTopLayer;
        private bool m_scaleTimeline;
        private bool m_directionFrame;
        private bool m_startOffsetFromGunBone;
        private string m_ropeShoot;
        private string m_ropePull;
        private readonly LogicData m_value336;

        public LogicProjectileVisData(CSVRow row, LogicDataTable table, LogicData value336 = null) : base(row, table)
        {
            this.m_value336 = value336;
        }

        // LogicProjectileVisData::createReferences (0x100a62898).
        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_swf = this.GetValue("SWF", 0);
            this.m_exportName = this.GetValue("ExportName", 0);
            this.m_shadowSWF = this.GetValue("ShadowSWF", 0);
            this.m_shadowExportName = this.GetValue("ShadowExportName", 0);
            this.m_startHeight = this.GetIntegerValue("StartHeight", 0);
            this.m_particleEmitterData = this.GetParticleEmitter(this.GetValue("ParticleEmitter", 0));
            this.m_rotateEmitter = this.GetBooleanValue("RotateEmitter", 0);
            this.m_ballistic = this.GetBooleanValue("IsBallistic", 0);
            this.m_playOnce = this.GetBooleanValue("PlayOnce", 0);
            this.m_useRotate = this.GetBooleanValue("UseRotate", 0);
            this.m_useTopLayer = this.GetBooleanValue("UseTopLayer", 0);

            int scale = this.GetIntegerValue("Scale", 0);
            this.m_scale = scale != 0 ? scale : 100;
            this.m_ballisticHeight = this.GetIntegerValue("BallisticHeight", 0);
            this.m_trajectoryStyle = this.GetIntegerValue("TrajectoryStyle", 0);
            this.m_directionCount = this.GetIntegerValue("DirectionCount", 0);
            this.m_scaleTimeline = this.GetBooleanValue("ScaleTimeline", 0);
            this.m_directionFrame = this.GetBooleanValue("DirectionFrame", 0);

            this.m_effectData = this.GetEffect(this.GetValue("Effect", 0));
            this.m_rotateEffect = this.GetBooleanValue("RotateEffect", 0);
            this.m_spawnEffect = this.GetEffect(this.GetValue("SpawnEffect", 0));
            this.m_destroyedEffectData = this.GetEffect(this.GetValue("DestroyedEffect", 0));
            this.m_bounceEffectData = this.GetEffect(this.GetValue("BounceEffect", 0));
            this.m_startOffsetFromGunBone = this.GetBooleanValue("StartOffsetFromGunBone", 0);
            this.m_value256 = this.Get3D(this.GetValue("3D", 0));
            this.m_useParentAnimation3D = this.GetBooleanValue("UseParentAnimation3D", 0);
            this.m_depthBiasFront = this.GetIntegerValue("DepthBiasFront", 0);
            this.m_depthBiasBack = this.GetIntegerValue("DepthBiasBack", 0);
            this.m_ropeShoot = this.GetValue("RopeShoot", 0);
            this.m_ropePull = this.GetValue("RopePull", 0);
        }

        // 0x100a62ce8, 0x100a62d00 and 0x100a62d18 use the owning projectile when embedded.
        protected virtual LogicEffectData GetEffect(string name)
        {
            return LogicDataTables.GetEffectByName(name, this.m_value336 ?? this);
        }

        protected virtual LogicParticleEmitterData GetParticleEmitter(string name)
        {
            return LogicDataTables.GetParticleEmitterByName(name, this.m_value336 ?? this);
        }

        protected virtual LogicData Get3D(string name)
        {
            return LogicDataTables.GetTable(LogicDataType.DATA_3D).GetDataByName(name, this.m_value336 ?? this);
        }

        internal string GetRopeShoot()
        {
            return this.m_ropeShoot;
        }

        internal string GetRopePull()
        {
            return this.m_ropePull;
        }

        internal LogicEffectData GetEffect()
        {
            return this.m_effectData;
        }

        internal LogicEffectData GetDestroyedEffect()
        {
            return this.m_destroyedEffectData;
        }

        internal LogicEffectData GetBounceEffect()
        {
            return this.m_bounceEffectData;
        }

        internal LogicParticleEmitterData GetParticleEmiter()
        {
            return this.m_particleEmitterData;
        }

        internal string GetSwf()
        {
            return this.m_swf;
        }

        internal string GetExportName()
        {
            return this.m_exportName;
        }

        internal string GetShadowSWF()
        {
            return this.m_shadowSWF;
        }

        internal string GetShadowExportName()
        {
            return this.m_shadowExportName;
        }

        internal int GetStartHeight()
        {
            return this.m_startHeight;
        }

        internal int GetScale()
        {
            return this.m_scale;
        }

        internal int GetBallisticHeight()
        {
            return this.m_ballisticHeight;
        }

        internal int GetTrajectoryStyle()
        {
            return this.m_trajectoryStyle;
        }

        internal bool IsBallistic()
        {
            return this.m_ballistic;
        }

        internal bool GetPlayOnce()
        {
            return this.m_playOnce;
        }

        internal bool GetUseRotate()
        {
            return this.m_useRotate;
        }

        internal bool GetUseTopLayer()
        {
            return this.m_useTopLayer;
        }

        internal bool GetScaleTimeline()
        {
            return this.m_scaleTimeline;
        }

        internal bool GetDirectionFrame()
        {
            return this.m_directionFrame;
        }
    }
}
