namespace Supercell.Magic.Logic.Message.Account
{
    using Supercell.Magic.Titan.Message;

    public sealed class ClientDeviceInfoMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 30000;

        private string m_value144 = string.Empty;
        private string m_value160 = string.Empty;
        private string m_value176 = string.Empty;
        private string m_value192 = string.Empty;
        private string m_value208 = string.Empty;
        private string m_value240 = string.Empty;
        private string m_value256 = string.Empty;
        private string m_value272 = string.Empty;
        private string m_value288 = string.Empty;
        private string m_value304 = string.Empty;
        private string m_value320 = string.Empty;
        private string m_value336 = string.Empty;
        private int m_value368;
        private long m_value360;
        private long m_value352;
        private bool m_value373;
        private bool m_value372;
        private bool m_value374;
        private bool m_value375;
        private string m_value376 = string.Empty;
        private string m_value392 = string.Empty;
        private string m_value408 = string.Empty;
        private string m_value424 = string.Empty;
        private string m_value440 = string.Empty;
        private string m_value456 = string.Empty;
        private string m_value472 = string.Empty;
        private string m_value488 = string.Empty;
        private string m_value504 = string.Empty;
        private string m_value520 = string.Empty;
        private string m_value536 = string.Empty;
        private string m_value552 = string.Empty;
        private string m_value568 = string.Empty;
        private string m_value584 = string.Empty;
        private string m_value600 = string.Empty;
        private string m_value616 = string.Empty;
        private string m_value224 = string.Empty;
        private string m_value632 = string.Empty;
        private string m_value648 = string.Empty;
        private string m_value664 = string.Empty;
        private string m_value680 = string.Empty;
        private string m_value696 = string.Empty;
        private string m_value712 = string.Empty;
        private int m_value728;

        public ClientDeviceInfoMessage() : base(0) { }

        public override int GetMessageType() => MESSAGE_TYPE;

        public override int GetServiceNodeType() => 9;

        public string GetValue144() => this.m_value144;
        public void SetValue144(string value) => this.m_value144 = value;

        public string GetValue160() => this.m_value160;
        public void SetValue160(string value) => this.m_value160 = value;

        public string GetValue176() => this.m_value176;
        public void SetValue176(string value) => this.m_value176 = value;

        public string GetValue192() => this.m_value192;
        public void SetValue192(string value) => this.m_value192 = value;

        public string GetValue208() => this.m_value208;
        public void SetValue208(string value) => this.m_value208 = value;

        public string GetValue240() => this.m_value240;
        public void SetValue240(string value) => this.m_value240 = value;

        public string GetValue256() => this.m_value256;
        public void SetValue256(string value) => this.m_value256 = value;

        public string GetValue272() => this.m_value272;
        public void SetValue272(string value) => this.m_value272 = value;

        public string GetValue288() => this.m_value288;
        public void SetValue288(string value) => this.m_value288 = value;

        public string GetValue304() => this.m_value304;
        public void SetValue304(string value) => this.m_value304 = value;

        public string GetValue320() => this.m_value320;
        public void SetValue320(string value) => this.m_value320 = value;

        public string GetValue336() => this.m_value336;
        public void SetValue336(string value) => this.m_value336 = value;

        public int GetValue368() => this.m_value368;
        public void SetValue368(int value) => this.m_value368 = value;

        public long GetValue360() => this.m_value360;
        public void SetValue360(long value) => this.m_value360 = value;

        public long GetValue352() => this.m_value352;
        public void SetValue352(long value) => this.m_value352 = value;

        public bool GetValue373() => this.m_value373;
        public void SetValue373(bool value) => this.m_value373 = value;

        public bool GetValue372() => this.m_value372;
        public void SetValue372(bool value) => this.m_value372 = value;

        public bool GetValue374() => this.m_value374;
        public void SetValue374(bool value) => this.m_value374 = value;

        public bool GetValue375() => this.m_value375;
        public void SetValue375(bool value) => this.m_value375 = value;

        public string GetValue376() => this.m_value376;
        public void SetValue376(string value) => this.m_value376 = value;

        public string GetValue392() => this.m_value392;
        public void SetValue392(string value) => this.m_value392 = value;

        public string GetValue408() => this.m_value408;
        public void SetValue408(string value) => this.m_value408 = value;

        public string GetValue424() => this.m_value424;
        public void SetValue424(string value) => this.m_value424 = value;

        public string GetValue440() => this.m_value440;
        public void SetValue440(string value) => this.m_value440 = value;

        public string GetValue456() => this.m_value456;
        public void SetValue456(string value) => this.m_value456 = value;

        public string GetValue472() => this.m_value472;
        public void SetValue472(string value) => this.m_value472 = value;

        public string GetValue488() => this.m_value488;
        public void SetValue488(string value) => this.m_value488 = value;

        public string GetValue504() => this.m_value504;
        public void SetValue504(string value) => this.m_value504 = value;

        public string GetValue520() => this.m_value520;
        public void SetValue520(string value) => this.m_value520 = value;

        public string GetValue536() => this.m_value536;
        public void SetValue536(string value) => this.m_value536 = value;

        public string GetValue552() => this.m_value552;
        public void SetValue552(string value) => this.m_value552 = value;

        public string GetValue568() => this.m_value568;
        public void SetValue568(string value) => this.m_value568 = value;

        public string GetValue584() => this.m_value584;
        public void SetValue584(string value) => this.m_value584 = value;

        public string GetValue600() => this.m_value600;
        public void SetValue600(string value) => this.m_value600 = value;

        public string GetValue616() => this.m_value616;
        public void SetValue616(string value) => this.m_value616 = value;

        public string GetValue224() => this.m_value224;
        public void SetValue224(string value) => this.m_value224 = value;

        public string GetValue632() => this.m_value632;
        public void SetValue632(string value) => this.m_value632 = value;

        public string GetValue648() => this.m_value648;
        public void SetValue648(string value) => this.m_value648 = value;

        public string GetValue664() => this.m_value664;
        public void SetValue664(string value) => this.m_value664 = value;

        public string GetValue680() => this.m_value680;
        public void SetValue680(string value) => this.m_value680 = value;

        public string GetValue696() => this.m_value696;
        public void SetValue696(string value) => this.m_value696 = value;

        public string GetValue712() => this.m_value712;
        public void SetValue712(string value) => this.m_value712 = value;

        public int GetValue728() => this.m_value728;
        public void SetValue728(int value) => this.m_value728 = value;

        public override void Decode()
        {
            base.Decode();
            this.m_value144 = this.m_stream.ReadStringReference(900000);
            this.m_value160 = this.m_stream.ReadStringReference(900000);
            this.m_value176 = this.m_stream.ReadStringReference(900000);
            this.m_value192 = this.m_stream.ReadStringReference(900000);
            this.m_value208 = this.m_stream.ReadStringReference(900000);
            this.m_value240 = this.m_stream.ReadStringReference(900000);
            this.m_value256 = this.m_stream.ReadStringReference(900000);
            this.m_value272 = this.m_stream.ReadStringReference(900000);
            this.m_value288 = this.m_stream.ReadStringReference(900000);
            this.m_value304 = this.m_stream.ReadStringReference(900000);
            this.m_value320 = this.m_stream.ReadStringReference(900000);
            this.m_value336 = this.m_stream.ReadStringReference(900000);
            this.m_value368 = this.m_stream.ReadVInt();
            this.m_value360 = this.m_stream.ReadLongLong();
            this.m_value352 = this.m_stream.ReadLongLong();
            this.m_value373 = this.m_stream.ReadBoolean();
            this.m_value372 = this.m_stream.ReadBoolean();
            this.m_value374 = this.m_stream.ReadBoolean();
            this.m_value375 = this.m_stream.ReadBoolean();
            this.m_value376 = this.m_stream.ReadStringReference(900000);
            this.m_value392 = this.m_stream.ReadStringReference(900000);
            this.m_value408 = this.m_stream.ReadStringReference(900000);
            this.m_value424 = this.m_stream.ReadStringReference(900000);
            this.m_value440 = this.m_stream.ReadStringReference(900000);
            this.m_value456 = this.m_stream.ReadStringReference(900000);
            this.m_value472 = this.m_stream.ReadStringReference(900000);
            this.m_value488 = this.m_stream.ReadStringReference(900000);
            this.m_value504 = this.m_stream.ReadStringReference(900000);
            this.m_value520 = this.m_stream.ReadStringReference(900000);
            this.m_value536 = this.m_stream.ReadStringReference(900000);
            this.m_value552 = this.m_stream.ReadStringReference(900000);
            this.m_value568 = this.m_stream.ReadStringReference(900000);
            this.m_value584 = this.m_stream.ReadStringReference(900000);
            this.m_value600 = this.m_stream.ReadStringReference(900000);
            this.m_value616 = this.m_stream.ReadStringReference(900000);
            this.m_value224 = this.m_stream.ReadStringReference(900000);
            this.m_value632 = this.m_stream.ReadStringReference(900000);
            this.m_value648 = this.m_stream.ReadStringReference(900000);
            this.m_value664 = this.m_stream.ReadStringReference(900000);
            this.m_value680 = this.m_stream.ReadStringReference(900000);
            this.m_value696 = this.m_stream.ReadStringReference(900000);
            this.m_value712 = this.m_stream.ReadStringReference(900000);
            this.m_value728 = this.m_stream.ReadInt();
        }

        public override void Encode()
        {
            base.Encode();
            this.m_stream.WriteStringReference(this.m_value144 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value160 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value176 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value192 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value208 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value240 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value256 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value272 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value288 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value304 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value320 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value336 ?? string.Empty);
            this.m_stream.WriteVInt(this.m_value368);
            this.m_stream.WriteLongLong(this.m_value360);
            this.m_stream.WriteLongLong(this.m_value352);
            this.m_stream.WriteBoolean(this.m_value373);
            this.m_stream.WriteBoolean(this.m_value372);
            this.m_stream.WriteBoolean(this.m_value374);
            this.m_stream.WriteBoolean(this.m_value375);
            this.m_stream.WriteStringReference(this.m_value376 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value392 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value408 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value424 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value440 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value456 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value472 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value488 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value504 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value520 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value536 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value552 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value568 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value584 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value600 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value616 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value224 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value632 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value648 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value664 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value680 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value696 ?? string.Empty);
            this.m_stream.WriteStringReference(this.m_value712 ?? string.Empty);
            this.m_stream.WriteInt(this.m_value728);
        }
    }
}
