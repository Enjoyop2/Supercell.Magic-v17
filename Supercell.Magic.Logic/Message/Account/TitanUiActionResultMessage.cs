namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Json;
    using Supercell.Magic.Titan.Message;

    public sealed class TitanUiActionResultMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 35001;

        private string m_deviceName;
        private string m_deviceId;
        private string m_deviceOs;
        private string m_deviceModel;
        private string m_deviceLanguage;
        private string m_loginToken;
        private string m_message;
        private int m_screenHeight = -1;
        private int m_screenWidth = -1;
        private int m_screenshotChunkIndex = -1;
        private int m_screenshotChunkCount = -1;
        private int m_requestId = -1;
        private bool m_isLogin;
        private int m_result = 20;
        private LogicJSONArray m_actionResult;
        private byte[] m_value144;

        private readonly LogicJSONObject[] m_objects = new LogicJSONObject[5];

        public LogicJSONObject GetObject(int index) => this.m_objects[index];
        public void SetObject(int index, LogicJSONObject value) => this.m_objects[index] = value;

        public TitanUiActionResultMessage() : base(4) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 70;

        public string GetDeviceName() => this.m_deviceName;
        public void SetDeviceName(string value) => this.m_deviceName = value;

        public string GetDeviceId() => this.m_deviceId;
        public void SetDeviceId(string value) => this.m_deviceId = value;

        public string GetDeviceOs() => this.m_deviceOs;
        public void SetDeviceOs(string value) => this.m_deviceOs = value;

        public string GetDeviceModel() => this.m_deviceModel;
        public void SetDeviceModel(string value) => this.m_deviceModel = value;

        public string GetDeviceLanguage() => this.m_deviceLanguage;
        public void SetDeviceLanguage(string value) => this.m_deviceLanguage = value;

        public string GetLoginToken() => this.m_loginToken;
        public void SetLoginToken(string value) => this.m_loginToken = value;

        public string GetMessage() => this.m_message;
        public void SetMessage(string value) => this.m_message = value;

        public int GetScreenHeight() => this.m_screenHeight;
        public void SetScreenHeight(int value) => this.m_screenHeight = value;

        public int GetScreenWidth() => this.m_screenWidth;
        public void SetScreenWidth(int value) => this.m_screenWidth = value;

        public int GetScreenshotChunkIndex() => this.m_screenshotChunkIndex;
        public void SetScreenshotChunkIndex(int value) => this.m_screenshotChunkIndex = value;

        public int GetScreenshotChunkCount() => this.m_screenshotChunkCount;
        public void SetScreenshotChunkCount(int value) => this.m_screenshotChunkCount = value;

        public int GetRequestId() => this.m_requestId;
        public void SetRequestId(int value) => this.m_requestId = value;

        public bool GetIsLogin() => this.m_isLogin;
        public void SetIsLogin(bool value) => this.m_isLogin = value;

        public int GetResult() => this.m_result;
        public void SetResult(int value) => this.m_result = value;

        public LogicJSONArray GetActionResult() => this.m_actionResult;
        public void SetActionResult(LogicJSONArray value) => this.m_actionResult = value;

        public byte[] GetValue144() => this.m_value144;
        public void SetValue144(byte[] value) => this.m_value144 = value;

        private void Serialize(TitanUiSerializer ui)
        {
            ui.Serialize(ref this.m_deviceName);
            ui.Serialize(ref this.m_deviceId);
            ui.Serialize(ref this.m_deviceOs);
            ui.Serialize(ref this.m_deviceModel);
            ui.Serialize(ref this.m_deviceLanguage);
            ui.Serialize(ref this.m_loginToken);
            ui.Serialize(ref this.m_message);
            ui.Serialize(ref this.m_screenHeight);
            ui.Serialize(ref this.m_screenWidth);
            ui.Serialize(ref this.m_screenshotChunkIndex);
            ui.Serialize(ref this.m_screenshotChunkCount);
            ui.Serialize(ref this.m_requestId);
            ui.Serialize(ref this.m_isLogin);
            ui.Serialize(ref this.m_result);
        }

        public override void Decode()
        {
            base.Decode();
            this.Serialize(new TitanUiReader(this.m_stream));

            for (int i = 0; i < this.m_objects.Length; i++)
            {
                this.m_objects[i] = this.m_stream.ReadInt() > 0
                    ? LogicJSONParser.ParseObject(this.m_stream.ReadString(900000))
                    : null;
            }

            this.m_actionResult = this.m_stream.ReadInt() > 0
                ? LogicJSONParser.ParseArray(this.m_stream.ReadString(900000))
                : null;
            int length = this.m_stream.ReadBytesLength();
            this.m_value144 = length > 0 ? this.m_stream.ReadBytes(length, length) : null;
        }

        public override void Encode()
        {
            base.Encode();
            this.Serialize(new TitanUiWriter(this.m_stream));

            foreach (var obj in this.m_objects)
            {
                int count = obj?.GetObjectCount() ?? 0;
                this.m_stream.WriteInt(count > 0 ? count : -1);
                if (count > 0)
                    this.m_stream.WriteString(LogicJSONParser.CreateJSONString(obj, 2048));
            }

            int size = this.m_actionResult?.Size() ?? 0;
            this.m_stream.WriteInt(size > 0 ? size : -1);
            if (size > 0)
                this.m_stream.WriteString(LogicJSONParser.CreateJSONString(this.m_actionResult, 2048));
            this.m_stream.WriteBytes(this.m_value144, this.m_value144?.Length ?? -1);
        }
    }
}
