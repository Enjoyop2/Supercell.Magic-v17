namespace Supercell.Magic.Logic.Message.Alliance.Stream
{
    using Supercell.Magic.Titan.DataStream;

    public class SharedLayoutStreamEntry : StreamEntry
    {
        private string m_sharedLayoutCode;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);
            this.m_sharedLayoutCode = stream.ReadString(900000);
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);
            encoder.WriteString(this.m_sharedLayoutCode);
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_sharedLayoutCode = null;
        }

        public string GetSharedLayoutCode()
        {
            return this.m_sharedLayoutCode;
        }

        public override bool IsReactable()
        {
            return true;
        }

        public override StreamEntryType GetStreamEntryType()
        {
            return StreamEntryType.SHARED_LAYOUT;
        }
    }
}
