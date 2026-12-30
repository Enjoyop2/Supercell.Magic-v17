using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicProjectileVisData : LogicData
	{
		private string s_swf;
		private string s_exportName;
		private string s_shadowSWF;
		private string s_shadowExportName;
		private LogicEffectData m_effectData;
		private bool b_rotateEffect;
		private LogicEffectData m_destroyedEffectData;
		private LogicEffectData m_bounceEffectData;
		private LogicEffectData m_spawnEffect;
		private LogicParticleEmitterData m_particleEmitterData;
		private bool b_rotateEmitter;
		private LogicData m_value256;
		private bool b_useParentAnimation3D;
		private int i_startHeight;
		private int i_scale;
		private int i_ballisticHeight;
		private int i_trajectoryStyle;
		private int i_directionCount;
		private int i_depthBiasFront;
		private int i_depthBiasBack;
		private bool b_ballistic;
		private bool b_playOnce;
		private bool b_useRotate;
		private bool b_useTopLayer;
		private bool b_scaleTimeline;
		private bool b_directionFrame;
		private bool b_startOffsetFromGunBone;
		private string s_ropeShoot;
		private string s_ropePull;
		private readonly LogicData m_value336;

		public LogicProjectileVisData(CSVRow row, LogicDataTable table, LogicData value336 = null) : base(row, table)
		{
			m_value336 = value336;
		}

		// LogicProjectileVisData::createReferences (0x100a62898).
		public override void CreateReferences()
		{
			base.CreateReferences();

			s_swf = GetValue("SWF", 0);
			s_exportName = GetValue("ExportName", 0);
			s_shadowSWF = GetValue("ShadowSWF", 0);
			s_shadowExportName = GetValue("ShadowExportName", 0);
			i_startHeight = GetIntegerValue("StartHeight", 0);
			m_particleEmitterData = GetParticleEmitter(GetValue("ParticleEmitter", 0));
			b_rotateEmitter = GetBooleanValue("RotateEmitter", 0);
			b_ballistic = GetBooleanValue("IsBallistic", 0);
			b_playOnce = GetBooleanValue("PlayOnce", 0);
			b_useRotate = GetBooleanValue("UseRotate", 0);
			b_useTopLayer = GetBooleanValue("UseTopLayer", 0);

			int scale = GetIntegerValue("Scale", 0);
			i_scale = scale != 0 ? scale : 100;
			i_ballisticHeight = GetIntegerValue("BallisticHeight", 0);
			i_trajectoryStyle = GetIntegerValue("TrajectoryStyle", 0);
			i_directionCount = GetIntegerValue("DirectionCount", 0);
			b_scaleTimeline = GetBooleanValue("ScaleTimeline", 0);
			b_directionFrame = GetBooleanValue("DirectionFrame", 0);

			m_effectData = GetEffect(GetValue("Effect", 0));
			b_rotateEffect = GetBooleanValue("RotateEffect", 0);
			m_spawnEffect = GetEffect(GetValue("SpawnEffect", 0));
			m_destroyedEffectData = GetEffect(GetValue("DestroyedEffect", 0));
			m_bounceEffectData = GetEffect(GetValue("BounceEffect", 0));
			b_startOffsetFromGunBone = GetBooleanValue("StartOffsetFromGunBone", 0);
			m_value256 = Get3D(GetValue("3D", 0));
			b_useParentAnimation3D = GetBooleanValue("UseParentAnimation3D", 0);
			i_depthBiasFront = GetIntegerValue("DepthBiasFront", 0);
			i_depthBiasBack = GetIntegerValue("DepthBiasBack", 0);
			s_ropeShoot = GetValue("RopeShoot", 0);
			s_ropePull = GetValue("RopePull", 0);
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
			return s_ropeShoot;
		}

		internal string GetRopePull()
		{
			return s_ropePull;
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
			return s_swf;
		}

		internal string GetExportName()
		{
			return s_exportName;
		}

		internal string GetShadowSWF()
		{
			return s_shadowSWF;
		}

		internal string GetShadowExportName()
		{
			return s_shadowExportName;
		}

		internal int GetStartHeight()
		{
			return i_startHeight;
		}

		internal int GetScale()
		{
			return i_scale;
		}

		internal int GetBallisticHeight()
		{
			return i_ballisticHeight;
		}

		internal int GetTrajectoryStyle()
		{
			return i_trajectoryStyle;
		}

		internal bool IsBallistic()
		{
			return b_ballistic;
		}

		internal bool GetPlayOnce()
		{
			return b_playOnce;
		}

		internal bool GetUseRotate()
		{
			return b_useRotate;
		}

		internal bool GetUseTopLayer()
		{
			return b_useTopLayer;
		}

		internal bool GetScaleTimeline()
		{
			return b_scaleTimeline;
		}

		internal bool GetDirectionFrame()
		{
			return b_directionFrame;
		}
	}
}