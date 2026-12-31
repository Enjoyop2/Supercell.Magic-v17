namespace Supercell.Magic.Logic.Battle
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Logic.Command;
    using Supercell.Magic.Logic.Data;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.Json;

    public class LogicReplay
    {
        private readonly LogicLevel m_level;
        private readonly LogicBattleModifierData m_battleModifierData;
        private LogicJSONObject m_replayObject;
        private LogicJSONNumber m_endTickNumber;

        private readonly int m_commandLimit = 10000;
        private bool m_commandLimitReached;

        public LogicReplay(LogicLevel level, LogicBattleModifierData battleModifierData)
        {
            this.m_level = level;
            this.m_battleModifierData = battleModifierData;
            this.StartRecord();
        }

        public void Destruct()
        {
            this.m_replayObject = null;
            this.m_endTickNumber = null;
        }

        public void StartRecord()
        {
            this.m_replayObject = new LogicJSONObject();
            this.m_endTickNumber = new LogicJSONNumber();

            LogicJSONObject levelObject = new LogicJSONObject();
            LogicJSONObject visitorObject = new LogicJSONObject();
            LogicJSONObject homeOwnerAvatarObject = new LogicJSONObject();

            if (this.m_level.GetCapitalDistrict() != null)
            {
                this.m_level.SaveClanCapitalToJSON(levelObject, -1);
            }
            else
            {
                this.m_level.SaveToJSON(levelObject);
            }

            if (this.m_level.RecordNpcReplay())
            {
                LogicNpcAvatar.GetTrainerAvatar(this.m_level.GetHomeOwnerAvatar()).SaveToReplay((LogicClientAvatar) this.m_level.GetVisitorAvatar(), this.m_level.GetHomeOwnerAvatar(),
                                                                                                visitorObject, homeOwnerAvatarObject, levelObject);
            }
            else
            {
                this.m_level.GetVisitorAvatar().SaveToReplay(visitorObject);
                this.m_level.GetHomeOwnerAvatar().SaveToReplay(homeOwnerAvatarObject);
            }

            this.m_replayObject.Put("level", levelObject);
            this.m_replayObject.Put("attacker", visitorObject);
            this.m_replayObject.Put("defender", homeOwnerAvatarObject);
            this.m_replayObject.Put("end_tick", this.m_endTickNumber);
            this.m_replayObject.Put("timestamp", new LogicJSONNumber(this.m_level.GetGameMode().GetStartTime()));

            if (this.m_battleModifierData != null)
            {
                this.m_replayObject.Put("battleModifier", new LogicJSONNumber(this.m_battleModifierData.GetGlobalID()));
            }

            this.m_replayObject.Put("cmd", new LogicJSONArray());
            this.m_replayObject.Put("calendar", LogicCalendar.CreateJsonObject(this.m_level.GetCalendar().GetActiveCalendarEventsForReplay()));

            if (this.m_level.GetGameMode().GetConfiguration().GetJson() != null)
            {
                this.m_replayObject.Put("globals", LogicJSONParser.ParseObject(LogicJSONParser.CreateJSONString(this.m_level.GetGameMode().GetConfiguration().GetJson())));
            }
        }

        public void SubTick()
        {
            this.m_endTickNumber.SetIntValue(this.m_level.GetLogicTime().GetTick() + 1);
        }

        public void RecordCommand(LogicCommand command)
        {
            LogicJSONArray commandArray = this.m_replayObject.GetJSONArray("cmd");
            if (commandArray.Size() >= this.m_commandLimit)
            {
                if (!this.m_commandLimitReached)
                    this.m_commandLimitReached = true;
                return;
            }

            LogicJSONObject commandObject = new LogicJSONObject();
            LogicCommandManager.SaveCommandToJSON(commandObject, command);

            commandArray.Add(commandObject);
        }

        public LogicJSONObject GetJson()
        {
            return this.m_replayObject;
        }
    }
}