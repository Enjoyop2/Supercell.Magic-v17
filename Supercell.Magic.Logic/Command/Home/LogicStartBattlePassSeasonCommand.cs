namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Logic.Manager;
    using Supercell.Magic.Titan.DataStream;

    public class LogicStartBattlePassSeasonCommand : LogicCommand
    {
        private int m_seasonId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_seasonId = stream.ReadInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteInt(this.m_seasonId);
        }

        public override int Execute(LogicLevel level)
        {
            LogicBattlePassManager battlePassManager = level.GetBattlePassManager();
            LogicBattlePassSeason season = battlePassManager.FindSeasonById(this.m_seasonId);
            int timestamp = level.GetGameMode().GetCurrentTime();

            if (season == null)
            {
                return -1;
            }

            if (!season.IsActive(timestamp))
            {
                return -2;
            }

            if (!battlePassManager.CanStartSeason(season))
            {
                return -3;
            }

            battlePassManager.StartSeason(season, timestamp);
            return 0;
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.START_BATTLE_PASS_SEASON;
        }
    }
}
