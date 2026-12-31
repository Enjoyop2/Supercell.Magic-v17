namespace Supercell.Magic.Logic.Data
{
    using Supercell.Magic.Titan.CSV;

    public class LogicTutorialStep
    {
        private readonly string m_tutorialText;
        private readonly string m_alternateText;
        private readonly string m_alternateTextCondition;
        private readonly string m_tutorialTextBox;
        private readonly string m_speechBubble;
        private readonly string m_buttonText;
        private readonly string m_tutorialMusic;
        private readonly string m_tutorialSound;
        private readonly string m_tutorialCharacter;
        private readonly string m_characterSWF;
        private readonly string m_highlightArrowPath;
        private readonly string m_clientCondition;
        private readonly string m_autoCompleteCondition;
        private readonly string m_clientAction;
        private readonly string m_stepStartAction;
        private readonly bool m_loopAnim;
        private readonly bool m_rightAlignTextBox;
        private readonly bool m_darken;
        private readonly bool m_rewindOnConditionFail;
        private readonly bool m_progressWithCondition;
        private readonly bool m_disableGameInput;
        private readonly bool m_disableCameraInput;
        private readonly bool m_disableObjectSelection;
        private readonly bool m_alternateAgeGateFlow;
        private readonly int m_autoProgressAfterDelay;
        private readonly int m_highlightArrowDirection;
        private readonly int m_hudVisible;

        public LogicTutorialStep(CSVRow row, int index)
        {
            this.m_tutorialText = row.GetValue("TutorialText", index);
            this.m_alternateText = row.GetValue("AlternateText", index);
            this.m_alternateTextCondition = row.GetValue("AlternateTextCondition", index);
            this.m_tutorialTextBox = row.GetValue("TutorialTextBox", index);
            this.m_speechBubble = row.GetValue("SpeechBubble", index);
            this.m_buttonText = row.GetValue("ButtonText", index);
            this.m_tutorialMusic = row.GetValue("TutorialMusic", index);
            this.m_tutorialSound = row.GetValue("TutorialSound", index);
            this.m_tutorialCharacter = row.GetValue("TutorialCharacter", index);
            this.m_characterSWF = row.GetValue("CharacterSWF", index);
            this.m_highlightArrowPath = row.GetValue("HighlightArrowPath", index);
            this.m_clientCondition = row.GetValue("ClientCondition", index);
            this.m_autoCompleteCondition = row.GetValue("AutoCompleteCondition", index);
            this.m_clientAction = row.GetValue("ClientAction", index);
            this.m_stepStartAction = row.GetValue("StepStartAction", index);
            this.m_loopAnim = row.GetBooleanValue("LoopAnim", 0);
            this.m_rightAlignTextBox = row.GetBooleanValue("RightAlignTextBox", index);
            this.m_darken = row.GetBooleanValue("Darken", index);
            this.m_rewindOnConditionFail = row.GetBooleanValue("RewindOnConditionFail", index);
            this.m_progressWithCondition = row.GetBooleanValue("ProgressWithCondition", index);
            this.m_disableGameInput = row.GetBooleanValue("DisableGameInput", index);
            this.m_disableCameraInput = row.GetBooleanValue("DisableCameraInput", index);
            this.m_disableObjectSelection = row.GetBooleanValue("DisableObjectSelection", index);
            this.m_alternateAgeGateFlow = row.GetBooleanValue("AlternateAgeGateFlow", index);
            this.m_autoProgressAfterDelay = row.GetIntegerValue("AutoProgressAfterDelay", index);

            if (row.GetValue("HudVisible", 0).Length > 0)
                this.m_hudVisible = row.GetBooleanValue("HudVisible", 0) ? 1 : 2;

            if (this.m_highlightArrowPath.Length > 0)
            {
                this.m_highlightArrowDirection = row.GetValue("HighlightArrowDirection", index).ToUpperInvariant() switch
                {
                    "DOWN_LEFT" => 1,
                    "LEFT" => 2,
                    "UP_LEFT" => 3,
                    "UP" => 4,
                    "UP_RIGHT" => 5,
                    "RIGHT" => 6,
                    "DOWN_RIGHT" => 7,
                    "DOWN_TARGET_XY" => 8,
                    "SPOTLIGHT" => 9,
                    _ => 0
                };
            }
        }

        public string GetTutorialText() => this.m_tutorialText;
        public string GetAlternateText() => this.m_alternateText;
        public string GetAlternateTextCondition() => this.m_alternateTextCondition;
        public string GetTutorialTextBox() => this.m_tutorialTextBox;
        public string GetSpeechBubble() => this.m_speechBubble;
        public string GetButtonText() => this.m_buttonText;
        public string GetTutorialMusic() => this.m_tutorialMusic;
        public string GetTutorialSound() => this.m_tutorialSound;
        public string GetTutorialCharacter() => this.m_tutorialCharacter;
        public string GetCharacterSWF() => this.m_characterSWF;
        public string GetHighlightArrowPath() => this.m_highlightArrowPath;
        public string GetClientCondition() => this.m_clientCondition;
        public string GetAutoCompleteCondition() => this.m_autoCompleteCondition;
        public string GetClientAction() => this.m_clientAction;
        public string GetStepStartAction() => this.m_stepStartAction;
        public bool GetLoopAnim() => this.m_loopAnim;
        public bool GetRightAlignTextBox() => this.m_rightAlignTextBox;
        public bool GetDarken() => this.m_darken;
        public bool GetRewindOnConditionFail() => this.m_rewindOnConditionFail;
        public bool GetProgressWithCondition() => this.m_progressWithCondition;
        public bool GetDisableGameInput() => this.m_disableGameInput;
        public bool GetDisableCameraInput() => this.m_disableCameraInput;
        public bool GetDisableObjectSelection() => this.m_disableObjectSelection;
        public bool GetAlternateAgeGateFlow() => this.m_alternateAgeGateFlow;
        public int GetAutoProgressAfterDelay() => this.m_autoProgressAfterDelay;
        public int GetHighlightArrowDirection() => this.m_highlightArrowDirection;
        public int GetHudVisible() => this.m_hudVisible;
    }
}
