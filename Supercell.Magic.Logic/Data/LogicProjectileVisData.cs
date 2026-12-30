using Supercell.Magic.Titan.CSV;

namespace Supercell.Magic.Logic.Data
{
	public class LogicProjectileVisData : LogicData
	{
		private bool
			b_rotateEffect,
			b_rotateEmitter,
			b_useParentAnimation3D,
			b_ballistic,
			b_playOnce,
			b_useRotate,
			b_useTopLayer,
			b_scaleTimeline,
			b_directionFrame,
			b_startOffsetFromGunBone;

		private int
			i_startHeight,
			i_scale,
			i_ballisticHeight,
			i_trajectoryStyle,
			i_directionCount,
			i_depthBiasFront,
			i_depthBiasBack;

		private string
			s_swf,
			s_exportName,
			s_shadowSWF,
			s_shadowExportName,
			s_ropeShoot,
			s_ropePull;

		private LogicEffectData m_effectData;
		private LogicEffectData m_destroyedEffectData;
		private LogicEffectData m_bounceEffectData;
		private LogicEffectData m_spawnEffect;
		private LogicParticleEmitterData m_particleEmitterData;
		private LogicData m_value256;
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
		protected virtual LogicEffectData GetEffect(string name) =>
			LogicDataTables.GetEffectByName(name, m_value336 ?? this);

		protected virtual LogicParticleEmitterData GetParticleEmitter(string name) =>
			LogicDataTables.GetParticleEmitterByName(name, m_value336 ?? this);

		protected virtual LogicData Get3D(string name) =>
			LogicDataTables.GetTable(LogicDataType.DATA_3D).GetDataByName(name, m_value336 ?? this);

		internal string GetRopeShoot() =>
			s_ropeShoot;

		internal string GetRopePull() =>
			s_ropePull;

		internal LogicEffectData GetEffect() =>
			m_effectData;

		internal LogicEffectData GetDestroyedEffect() =>
			m_destroyedEffectData;

		internal LogicEffectData GetBounceEffect() =>
			m_bounceEffectData;

		internal LogicParticleEmitterData GetParticleEmiter() =>
			m_particleEmitterData;

		internal string GetSwf() =>
			s_swf;

		internal string GetExportName() =>
			s_exportName;

		internal string GetShadowSWF() =>
			s_shadowSWF;

		internal string GetShadowExportName() =>
			s_shadowExportName;

		internal int GetStartHeight() =>
			i_startHeight;

		internal int GetScale() =>
			i_scale;

		internal int GetBallisticHeight() =>
			i_ballisticHeight;

		internal int GetTrajectoryStyle() =>
			i_trajectoryStyle;

		internal bool IsBallistic() =>
			b_ballistic;

		internal bool GetPlayOnce() =>
			b_playOnce;

		internal bool GetUseRotate() =>
			b_useRotate;

		internal bool GetUseTopLayer() =>
			b_useTopLayer;

		internal bool GetScaleTimeline() =>
			b_scaleTimeline;

		internal bool GetDirectionFrame() =>
			b_directionFrame;
	}
}