using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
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
			m_value336 = value336;
		}

		// LogicProjectileVisData::createReferences (0x100a62898).
		public override void CreateReferences()
		{
			base.CreateReferences();

			m_swf = GetValue("SWF", 0);
			m_exportName = GetValue("ExportName", 0);
			m_shadowSWF = GetValue("ShadowSWF", 0);
			m_shadowExportName = GetValue("ShadowExportName", 0);
			m_startHeight = GetIntegerValue("StartHeight", 0);
			m_particleEmitterData = GetParticleEmitter(GetValue("ParticleEmitter", 0));
			m_rotateEmitter = GetBooleanValue("RotateEmitter", 0);
			m_ballistic = GetBooleanValue("IsBallistic", 0);
			m_playOnce = GetBooleanValue("PlayOnce", 0);
			m_useRotate = GetBooleanValue("UseRotate", 0);
			m_useTopLayer = GetBooleanValue("UseTopLayer", 0);

			int scale = GetIntegerValue("Scale", 0);
			m_scale = scale != 0 ? scale : 100;
			m_ballisticHeight = GetIntegerValue("BallisticHeight", 0);
			m_trajectoryStyle = GetIntegerValue("TrajectoryStyle", 0);
			m_directionCount = GetIntegerValue("DirectionCount", 0);
			m_scaleTimeline = GetBooleanValue("ScaleTimeline", 0);
			m_directionFrame = GetBooleanValue("DirectionFrame", 0);

			m_effectData = GetEffect(GetValue("Effect", 0));
			m_rotateEffect = GetBooleanValue("RotateEffect", 0);
			m_spawnEffect = GetEffect(GetValue("SpawnEffect", 0));
			m_destroyedEffectData = GetEffect(GetValue("DestroyedEffect", 0));
			m_bounceEffectData = GetEffect(GetValue("BounceEffect", 0));
			m_startOffsetFromGunBone = GetBooleanValue("StartOffsetFromGunBone", 0);
			m_value256 = Get3D(GetValue("3D", 0));
			m_useParentAnimation3D = GetBooleanValue("UseParentAnimation3D", 0);
			m_depthBiasFront = GetIntegerValue("DepthBiasFront", 0);
			m_depthBiasBack = GetIntegerValue("DepthBiasBack", 0);
			m_ropeShoot = GetValue("RopeShoot", 0);
			m_ropePull = GetValue("RopePull", 0);
		}

		// 0x100a62ce8, 0x100a62d00 and 0x100a62d18 use the owning projectile when embedded.
		protected virtual LogicEffectData GetEffect(string name)
		{
			return LogicDataTables.GetEffectByName(name, m_value336 ?? this);
		}

		protected virtual LogicParticleEmitterData GetParticleEmitter(string name)
		{
			return LogicDataTables.GetParticleEmitterByName(name, m_value336 ?? this);
		}

		protected virtual LogicData Get3D(string name)
		{
			return LogicDataTables.GetTable(LogicDataType.DATA_3D).GetDataByName(name, m_value336 ?? this);
		}

		internal string GetRopeShoot()
		{
			return m_ropeShoot;
		}

		internal string GetRopePull()
		{
			return m_ropePull;
		}

		internal LogicEffectData GetEffect()
		{
			return m_effectData;
		}

		internal LogicEffectData GetDestroyedEffect()
		{
			return m_destroyedEffectData;
		}

		internal LogicEffectData GetBounceEffect()
		{
			return m_bounceEffectData;
		}

		internal LogicParticleEmitterData GetParticleEmiter()
		{
			return m_particleEmitterData;
		}

		internal string GetSwf()
		{
			return m_swf;
		}

		internal string GetExportName()
		{
			return m_exportName;
		}

		internal string GetShadowSWF()
		{
			return m_shadowSWF;
		}

		internal string GetShadowExportName()
		{
			return m_shadowExportName;
		}

		internal int GetStartHeight()
		{
			return m_startHeight;
		}

		internal int GetScale()
		{
			return m_scale;
		}

		internal int GetBallisticHeight()
		{
			return m_ballisticHeight;
		}

		internal int GetTrajectoryStyle()
		{
			return m_trajectoryStyle;
		}

		internal bool IsBallistic()
		{
			return m_ballistic;
		}

		internal bool GetPlayOnce()
		{
			return m_playOnce;
		}

		internal bool GetUseRotate()
		{
			return m_useRotate;
		}

		internal bool GetUseTopLayer()
		{
			return m_useTopLayer;
		}

		internal bool GetScaleTimeline()
		{
			return m_scaleTimeline;
		}

		internal bool GetDirectionFrame()
		{
			return m_directionFrame;
		}
	}
}