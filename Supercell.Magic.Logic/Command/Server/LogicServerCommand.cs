namespace Supercell.Magic.Logic.Command.Server
{
    using Supercell.Magic.Titan.DataStream;

    public class LogicServerCommand : LogicCommand
    {
        private int m_id;

        public LogicServerCommand()
        {
            this.m_id = -1;
        }

        public override void Destruct()
        {
            base.Destruct();
            this.m_id = -1;
        }

        public int GetId()
        {
            return this.m_id;
        }

        public void SetId(int id)
        {
            this.m_id = id;
        }

        public override void Decode(ByteStream stream)
        {
            // v17.360.13 LogicServerCommand::decode (0x10099f9e8): base first, then VInt id
            base.Decode(stream);
            this.m_id = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            // v17.360.13 LogicServerCommand::encode (0x10099f9b4): base first, then VInt id
            base.Encode(encoder);
            encoder.WriteVInt(this.m_id);
        }

        public sealed override bool IsServerCommand()
        {
            return true;
        }
    }
}