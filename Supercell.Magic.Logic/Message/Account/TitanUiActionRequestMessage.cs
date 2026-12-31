namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class TitanUiActionRequestMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 45001;

        private int m_kind;
        private int m_requestId = -1;
        private int m_objectId = -1;
        private int m_objectType = 70;
        private int m_requestType = 90;
        private int m_action = 10;
        private int m_debugActionId = -1;
        private int m_debugActionIntParameter;
        private string m_debugActionStringParameter;
        private string m_debugMenuActionCategory;
        private string m_debugMenuActionName;
        private string m_textInputString;
        private float m_normalizedTouchPositionX = -1f;
        private float m_normalizedTouchPositionY = -1f;
        private float m_normalizedEndPositionX = -1f;
        private float m_normalizedEndPositionY = -1f;
        private float m_durationSeconds = -1f;
        private float m_normalizedScrollPositionX = -1f;
        private float m_normalizedScrollPositionY = -1f;
        private int m_verification = 30;
        private int m_verificationValue = 60;
        private bool m_verifyPrimaryValue;
        private string m_verificationAttributeName;
        private bool m_verificationBool;
        private float m_verificationFloat;
        private int m_verificationInt;
        private string m_verificationString;

        public TitanUiActionRequestMessage() : base(5) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 70;

        public int GetKind() => this.m_kind;
        public void SetKind(int value) => this.m_kind = value;

        public int GetRequestId() => this.m_requestId;
        public void SetRequestId(int value) => this.m_requestId = value;

        public int GetObjectId() => this.m_objectId;
        public void SetObjectId(int value) => this.m_objectId = value;

        public int GetObjectType() => this.m_objectType;
        public void SetObjectType(int value) => this.m_objectType = value;

        public int GetRequestType() => this.m_requestType;
        public void SetRequestType(int value) => this.m_requestType = value;

        public int GetAction() => this.m_action;
        public void SetAction(int value) => this.m_action = value;

        public int GetDebugActionId() => this.m_debugActionId;
        public void SetDebugActionId(int value) => this.m_debugActionId = value;

        public int GetDebugActionIntParameter() => this.m_debugActionIntParameter;
        public void SetDebugActionIntParameter(int value) => this.m_debugActionIntParameter = value;

        public string GetDebugActionStringParameter() => this.m_debugActionStringParameter;
        public void SetDebugActionStringParameter(string value) => this.m_debugActionStringParameter = value;

        public string GetDebugMenuActionCategory() => this.m_debugMenuActionCategory;
        public void SetDebugMenuActionCategory(string value) => this.m_debugMenuActionCategory = value;

        public string GetDebugMenuActionName() => this.m_debugMenuActionName;
        public void SetDebugMenuActionName(string value) => this.m_debugMenuActionName = value;

        public string GetTextInputString() => this.m_textInputString;
        public void SetTextInputString(string value) => this.m_textInputString = value;

        public float GetNormalizedTouchPositionX() => this.m_normalizedTouchPositionX;
        public void SetNormalizedTouchPositionX(float value) => this.m_normalizedTouchPositionX = value;

        public float GetNormalizedTouchPositionY() => this.m_normalizedTouchPositionY;
        public void SetNormalizedTouchPositionY(float value) => this.m_normalizedTouchPositionY = value;

        public float GetNormalizedEndPositionX() => this.m_normalizedEndPositionX;
        public void SetNormalizedEndPositionX(float value) => this.m_normalizedEndPositionX = value;

        public float GetNormalizedEndPositionY() => this.m_normalizedEndPositionY;
        public void SetNormalizedEndPositionY(float value) => this.m_normalizedEndPositionY = value;

        public float GetDurationSeconds() => this.m_durationSeconds;
        public void SetDurationSeconds(float value) => this.m_durationSeconds = value;

        public float GetNormalizedScrollPositionX() => this.m_normalizedScrollPositionX;
        public void SetNormalizedScrollPositionX(float value) => this.m_normalizedScrollPositionX = value;

        public float GetNormalizedScrollPositionY() => this.m_normalizedScrollPositionY;
        public void SetNormalizedScrollPositionY(float value) => this.m_normalizedScrollPositionY = value;

        public int GetVerification() => this.m_verification;
        public void SetVerification(int value) => this.m_verification = value;

        public int GetVerificationValue() => this.m_verificationValue;
        public void SetVerificationValue(int value) => this.m_verificationValue = value;

        public bool GetVerifyPrimaryValue() => this.m_verifyPrimaryValue;
        public void SetVerifyPrimaryValue(bool value) => this.m_verifyPrimaryValue = value;

        public string GetVerificationAttributeName() => this.m_verificationAttributeName;
        public void SetVerificationAttributeName(string value) => this.m_verificationAttributeName = value;

        public bool GetVerificationBool() => this.m_verificationBool;
        public void SetVerificationBool(bool value) => this.m_verificationBool = value;

        public float GetVerificationFloat() => this.m_verificationFloat;
        public void SetVerificationFloat(float value) => this.m_verificationFloat = value;

        public int GetVerificationInt() => this.m_verificationInt;
        public void SetVerificationInt(int value) => this.m_verificationInt = value;

        public string GetVerificationString() => this.m_verificationString;
        public void SetVerificationString(string value) => this.m_verificationString = value;

        private void Serialize(TitanUiSerializer ui)
        {
            ui.Serialize(ref this.m_kind);
            ui.Serialize(ref this.m_requestId);
            ui.Serialize(ref this.m_objectId);
            ui.Serialize(ref this.m_objectType);

            switch (this.m_kind)
            {
                case 1:
                    ui.Serialize(ref this.m_requestType);
                    break;
                case 2:
                    ui.Serialize(ref this.m_action);
                    ui.Serialize(ref this.m_debugActionId);
                    ui.Serialize(ref this.m_debugActionIntParameter);
                    ui.Serialize(ref this.m_debugActionStringParameter);
                    ui.Serialize(ref this.m_debugMenuActionCategory);
                    ui.Serialize(ref this.m_debugMenuActionName);
                    ui.Serialize(ref this.m_textInputString);
                    ui.Serialize(ref this.m_normalizedTouchPositionX);
                    ui.Serialize(ref this.m_normalizedTouchPositionY);
                    ui.Serialize(ref this.m_normalizedEndPositionX);
                    ui.Serialize(ref this.m_normalizedEndPositionY);
                    ui.Serialize(ref this.m_durationSeconds);
                    ui.Serialize(ref this.m_normalizedScrollPositionX);
                    ui.Serialize(ref this.m_normalizedScrollPositionY);
                    break;
                case 3:
                    ui.Serialize(ref this.m_verification);
                    ui.Serialize(ref this.m_verificationValue);
                    ui.Serialize(ref this.m_verifyPrimaryValue);
                    ui.Serialize(ref this.m_verificationAttributeName);
                    switch (this.m_verificationValue)
                    {
                        case 61:
                            ui.Serialize(ref this.m_verificationBool);
                            break;
                        case 62:
                            ui.Serialize(ref this.m_verificationFloat);
                            break;
                        case 63:
                            ui.Serialize(ref this.m_verificationInt);
                            break;
                        case 64:
                            ui.Serialize(ref this.m_verificationString);
                            break;
                    }
                    break;
            }
        }

        public override void Decode()
        {
            base.Decode();
            this.Serialize(new TitanUiReader(this.m_stream));
        }

        public override void Encode()
        {
            base.Encode();
            this.Serialize(new TitanUiWriter(this.m_stream));
        }
    }
}
