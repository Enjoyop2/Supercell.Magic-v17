namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Json;

    /// <summary>Lets the paused army potion or hero potion go on.</summary>
    public sealed class LogicUnpauseMaxArmyBoostCommand : LogicCommand
    {
        private bool m_heroPotion;

        public override void Decode(ByteStream stream)
        {
            this.m_heroPotion = stream.ReadBoolean();
            base.Decode(stream);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            encoder.WriteBoolean(this.m_heroPotion);
            base.Encode(encoder);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.UNPAUSE_MAX_ARMY_BOOST;
        }

        public override int Execute(LogicLevel level)
        {
            int state = level.GetState();

            if (state != 1 && state != 2 && state != 5)
            {
                return -1;
            }

            if (state != 1 && level.GetValue1296() != null)
            {
                return -11;
            }

            LogicClientAvatar avatar = state == 1 ? level.GetPlayerAvatar() : (LogicClientAvatar) level.GetVisitorAvatar();

            if (avatar == null || (this.m_heroPotion ? avatar.GetHeroPotionRemainingPausedSeconds() : avatar.GetMaxArmyRemainingPausedSeconds()) < 1)
            {
                return -1;
            }

            if (state == 2 && !level.GetGameMode().IsInAttackPreparationMode())
            {
                return -4;
            }

            if (state != 5 && (level.GetBattleLog() == null || level.GetBattleLog().HasDeployedUnitsOrSpells()))
            {
                return -1;
            }

            if (this.m_heroPotion)
            {
                avatar.ResumeHeroPotionTimer();
            }
            else
            {
                avatar.ResumeMaxArmyTimer();
            }

            return 0;
        }

        public override void LoadFromJSON(LogicJSONObject jsonRoot)
        {
            base.LoadFromJSON(jsonRoot);
            this.m_heroPotion = LogicJSONHelper.GetBool(jsonRoot, "hp");
        }

        public override LogicJSONObject GetJSONForReplay()
        {
            LogicJSONObject jsonObject = base.GetJSONForReplay();

            if (this.m_heroPotion)
            {
                jsonObject.Put("hp", new LogicJSONBoolean(true));
            }

            return jsonObject;
        }
    }
}
