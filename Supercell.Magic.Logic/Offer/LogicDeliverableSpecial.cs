namespace Supercell.Magic.Logic.Offer
{
    using Supercell.Magic.Logic.Avatar;
    using Supercell.Magic.Logic.Helper;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;
    using Supercell.Magic.Titan.Debug;
    using Supercell.Magic.Titan.Json;

    public class LogicDeliverableSpecial : LogicDeliverable
    {
        private int m_id;

        public LogicDeliverableSpecial()
        {
            this.m_id = -1;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_id = -1;
        }

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_id = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteVInt(this.m_id);
        }

        public override void WriteToJSON(LogicJSONObject jsonObject)
        {
            base.WriteToJSON(jsonObject);
            jsonObject.Put("id", new LogicJSONNumber(this.m_id));
        }

        public override void ReadFromJSON(LogicJSONObject jsonObject)
        {
            base.ReadFromJSON(jsonObject);
            this.m_id = LogicJSONHelper.GetInt(jsonObject, "id");
        }

        public override int GetDeliverableType()
        {
            return 4;
        }

        public override bool Deliver(LogicLevel level)
        {
            if (this.IsRevoke())
            {
                return true;
            }

            LogicClientAvatar avatar = (LogicClientAvatar) level.GetHomeOwnerAvatar();

            switch (this.m_id)
            {
                case 0:
                    avatar.SetRedPackageState(avatar.GetRedPackageState() | 0x13);
                    break;
                default:
                    Debugger.Warning("Unknown special delivery id " + this.m_id);
                    break;
            }

            return true;
        }

        public int GetId()
        {
            return this.m_id;
        }

        public void SetId(int value)
        {
            this.m_id = value;
        }
    }
}