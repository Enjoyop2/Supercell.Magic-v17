namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;
    using Supercell.Magic.Titan.Debug;

    public class LogicProjectileData : LogicGameObjectData
    {
        private LogicSpellData m_hitSpellData;
        private int m_startOffset;
        private int m_speed;
        private int m_slowdownDefensePercent;
        private int m_hitSpellLevel;
        private int m_fixedTravelTime;
        private int m_damageDelay;
        private int m_targetPosRandomRadius;
        private bool m_trackTarget;
        private bool m_allowSkinOverride;
        private bool m_randomHitPositionOnCharacters;
        private bool m_smallRandomHitPositionOnBuildings;
        private bool m_hitSpellInheritAffectType;
        private int m_maxTravelTime;
        private bool m_useNormalizeLenghtFix;
        private int m_stopToTargetTime;
        private bool m_smoothDamage;
        private int m_penetratingHitBoxWidth;
        private int m_maxHitBuildings;
        private int m_maxHitObjects;
        private bool m_returningProjectile;
        private bool m_hasBunkerTroops;
        private bool m_hitsGroundAndAir;
        private bool m_pullTarget;
        private bool m_scaleDamageByDistance;
        private int m_maxBounceDistance;
        private int m_retargetRadius;
        private int m_retargetTimer;
        private readonly LogicProjectileVisData m_projectileVisData;

        public LogicProjectileData(CSVRow row, LogicDataTable table) : base(row, table)
        {
            this.m_projectileVisData = new LogicProjectileVisData(row, table, this);
        }

        public override void CreateReferences()
        {
            base.CreateReferences();

            this.m_startOffset = this.GetIntegerValue("StartOffset", 0);
            this.m_randomHitPositionOnCharacters = this.GetBooleanValue("RandomHitPositionOnCharacters", 0);
            this.m_smallRandomHitPositionOnBuildings = this.GetBooleanValue("SmallRandomHitPositionOnBuildings", 0);
            this.m_speed = (this.GetIntegerValue("Speed", 0) << 9) / 100;
            this.m_slowdownDefensePercent = this.GetIntegerValue("SlowdownDefencePercent", 0);
            this.m_hitSpellData = LogicDataTables.GetSpellByName(this.GetValue("HitSpell", 0), this);

            if (this.m_hitSpellData != null)
            {
                this.m_hitSpellLevel = this.GetIntegerValue("HitSpellLevel", 0) - 1;
                this.m_hitSpellInheritAffectType = this.GetBooleanValue("HitSpellInheritAffectType", 0);
            }

            this.m_trackTarget = this.GetBooleanValue("DontTrackTarget", 0) ^ true;
            this.m_fixedTravelTime = this.GetIntegerValue("FixedTravelTime", 0);
            this.m_maxTravelTime = this.GetIntegerValue("MaxTravelTime", 0);
            this.m_damageDelay = this.GetIntegerValue("DamageDelay", 0);
            this.m_targetPosRandomRadius = this.GetIntegerValue("TargetPosRandomRadius", 0);
            this.m_useNormalizeLenghtFix = this.GetBooleanValue("UseNormalizeLenghtFix", 0);
            this.m_stopToTargetTime = this.GetIntegerValue("StopToTargetTime", 0);

            int maxBounceDistance = this.GetIntegerValue("MaxBounceDistance", 0);

            this.m_maxBounceDistance = (maxBounceDistance << 9) / 100;

            if (maxBounceDistance > 9042)
            {
                Debugger.Warning(this.GetName() + ": MaxBounceDistance too big");
                this.m_maxBounceDistance = 0x7FFFFFFF;
            }
            else if (maxBounceDistance > 0)
            {
                this.m_maxBounceDistance *= this.m_maxBounceDistance;
            }

            this.m_smoothDamage = this.GetBooleanValue("SmoothDamage", 0);
            this.m_penetratingHitBoxWidth = (this.GetIntegerValue("PenetratingHitBoxWidth", 0) << 9) / 100;
            this.m_maxHitBuildings = this.GetIntegerValue("MaxHitBuildings", 0);
            this.m_maxHitObjects = this.GetIntegerValue("MaxHitObjects", 0);
            this.m_returningProjectile = this.GetBooleanValue("ReturningProjectile", 0);

            if (this.m_trackTarget)
            {
                this.m_retargetRadius = (this.GetIntegerValue("RetargetRadius", 0) << 9) / 100;

                if (this.m_retargetRadius > 0)
                {
                    this.m_retargetTimer = this.GetIntegerValue("RetargetTimer", 0);
                }
            }

            this.m_projectileVisData.SetCSVRow(this.m_row);
            this.m_projectileVisData.CreateReferences();

            this.m_hasBunkerTroops = this.GetBooleanValue("HasBunkerTroops", 0);
            this.m_hitsGroundAndAir = this.GetBooleanValue("HitsGroundAndAir", 0);
            this.m_allowSkinOverride = this.GetBooleanValue("AllowSkinOverride", 0);
            this.m_pullTarget = this.GetBooleanValue("PullTarget", 0);
            this.m_scaleDamageByDistance = this.GetBooleanValue("ScaleDamageByDistance", 0);
        }

        public bool GetAllowSkinOverride()
        {
            return this.m_allowSkinOverride;
        }

        public string GetRopeShoot()
        {
            return this.m_projectileVisData.GetRopeShoot();
        }

        public string GetRopePull()
        {
            return this.m_projectileVisData.GetRopePull();
        }

        public LogicSpellData GetHitSpell()
        {
            return this.m_hitSpellData;
        }

        public LogicEffectData GetEffect()
        {
            return this.m_projectileVisData.GetEffect();
        }

        public LogicEffectData GetDestroyedEffect()
        {
            return this.m_projectileVisData.GetDestroyedEffect();
        }

        public LogicEffectData GetBounceEffect()
        {
            return this.m_projectileVisData.GetBounceEffect();
        }

        public LogicParticleEmitterData GetParticleEmiter()
        {
            return this.m_projectileVisData.GetParticleEmiter();
        }

        public string GetSwf()
        {
            return this.m_projectileVisData.GetSwf();
        }

        public string GetExportName()
        {
            return this.m_projectileVisData.GetExportName();
        }

        public string GetShadowSWF()
        {
            return this.m_projectileVisData.GetShadowSWF();
        }

        public string GetShadowExportName()
        {
            return this.m_projectileVisData.GetShadowExportName();
        }

        public int GetStartHeight()
        {
            return this.m_projectileVisData.GetStartHeight();
        }

        public int GetStartOffset()
        {
            return this.m_startOffset;
        }

        public int GetSpeed()
        {
            return this.m_speed;
        }

        public int GetScale()
        {
            return this.m_projectileVisData.GetScale();
        }

        public int GetSlowdownDefensePercent()
        {
            return this.m_slowdownDefensePercent;
        }

        public int GetHitSpellLevel()
        {
            return this.m_hitSpellLevel;
        }

        public int GetBallisticHeight()
        {
            return this.m_projectileVisData.GetBallisticHeight();
        }

        public int GetTrajectoryStyle()
        {
            return this.m_projectileVisData.GetTrajectoryStyle();
        }

        public int GetFixedTravelTime()
        {
            return this.m_fixedTravelTime;
        }

        public int GetDamageDelay()
        {
            return this.m_damageDelay;
        }

        public int GetTargetPosRandomRadius()
        {
            return this.m_targetPosRandomRadius;
        }

        public bool IsBallistic()
        {
            return this.m_projectileVisData.IsBallistic();
        }

        public bool GetPlayOnce()
        {
            return this.m_projectileVisData.GetPlayOnce();
        }

        public bool GetUseRotate()
        {
            return this.m_projectileVisData.GetUseRotate();
        }

        public bool GetUseTopLayer()
        {
            return this.m_projectileVisData.GetUseTopLayer();
        }

        public bool GetTrackTarget()
        {
            return this.m_trackTarget;
        }

        public bool GetScaleTimeline()
        {
            return this.m_projectileVisData.GetScaleTimeline();
        }

        public bool GetDirectionFrame()
        {
            return this.m_projectileVisData.GetDirectionFrame();
        }

        public bool GetRandomHitPositionOnCharacters()
        {
            return this.m_randomHitPositionOnCharacters;
        }

        public bool GetSmallRandomHitPositionOnBuildings()
        {
            return this.m_smallRandomHitPositionOnBuildings;
        }

        public bool GetHitSpellInheritAffectType()
        {
            return this.m_hitSpellInheritAffectType;
        }

        public int GetMaxTravelTime()
        {
            return this.m_maxTravelTime;
        }

        public bool GetUseNormalizeLenghtFix()
        {
            return this.m_useNormalizeLenghtFix;
        }

        public int GetStopToTargetTime()
        {
            return this.m_stopToTargetTime;
        }

        public bool GetSmoothDamage()
        {
            return this.m_smoothDamage;
        }

        public int GetPenetratingHitBoxWidth()
        {
            return this.m_penetratingHitBoxWidth;
        }

        public int GetMaxHitBuildings()
        {
            return this.m_maxHitBuildings;
        }

        public int GetMaxHitObjects()
        {
            return this.m_maxHitObjects;
        }

        public bool GetReturningProjectile()
        {
            return this.m_returningProjectile;
        }

        public bool HasBunkerTroops()
        {
            return this.m_hasBunkerTroops;
        }

        public bool GetHitsGroundAndAir()
        {
            return this.m_hitsGroundAndAir;
        }

        public bool GetPullTarget()
        {
            return this.m_pullTarget;
        }

        public bool GetScaleDamageByDistance()
        {
            return this.m_scaleDamageByDistance;
        }

        public int GetMaxBounceDistance()
        {
            return this.m_maxBounceDistance;
        }

        public int GetRetargetRadius()
        {
            return this.m_retargetRadius;
        }

        public int GetRetargetTimer()
        {
            return this.m_retargetTimer;
        }

        public int GetDamageFalloffMin(int damageBoostPercent)
        {
            if (!this.m_smoothDamage)
            {
                return -1;
            }

            if (this.m_hitSpellData == null)
            {
                return 0;
            }

            int damage = this.m_hitSpellData.GetDamage(this.m_hitSpellLevel);

            return damageBoostPercent != 0 ? damage * damageBoostPercent / 100 + damage : damage;
        }

        public string GetScaleDamageByDistanceTimePercents() => GetValue("ScaleDamageByDistanceTimePercents", 0);
        public string GetScaleDamageByDistanceScalePercents() => GetValue("ScaleDamageByDistanceScalePercents", 0);
        public int GetBounceDamageReductionPercent() => GetIntegerValue("BounceDamageReductionPercent", 0);
        public int GetProjectileEffectOffset() => GetIntegerValue("ProjectileEffectOffset", 0);
        public bool GetSpellsBoostedByParent() => GetBooleanValue("SpellsBoostedByParent", 0);
        public bool GetClampNegativeGroundTargetZ() => GetBooleanValue("ClampNegativeGroundTargetZ", 0);
        public bool GetHitSpellEffectAtAirTargetHeight() => GetBooleanValue("HitSpellEffectAtAirTargetHeight", 0);
        public bool GetSnapTargetToPassable() => GetBooleanValue("SnapTargetToPassable", 0);
    }
}
