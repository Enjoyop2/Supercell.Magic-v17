namespace Supercell.Magic.Logic.Message.Home
{
    using Supercell.Magic.Logic.Calendar;
    using Supercell.Magic.Titan.Message;

    public class AttackMatchedHomeMessage : PiranhaMessage
    {
        public const int MESSAGE_TYPE = 17782;

        private bool m_value144;
        private LogicReengagementReducedDifficulty m_reducedDifficulty;

        public AttackMatchedHomeMessage() : this(0)
        {
            // AttackMatchedHomeMessage.
        }

        public AttackMatchedHomeMessage(short messageVersion) : base(messageVersion)
        {
            // AttackMatchedHomeMessage.
        }

        public override void Decode()
        {
            base.Decode();

            this.m_value144 = this.m_stream.ReadBoolean();

            if (this.m_stream.ReadBoolean())
            {
                this.m_reducedDifficulty = new LogicReengagementReducedDifficulty();
                this.m_reducedDifficulty.Decode(this.m_stream);
            }
        }

        public override void Encode()
        {
            base.Encode();

            this.m_stream.WriteBoolean(this.m_value144);

            if (this.m_reducedDifficulty != null)
            {
                this.m_stream.WriteBoolean(true);
                this.m_reducedDifficulty.Encode(this.m_stream);
            }
            else
            {
                this.m_stream.WriteBoolean(false);
            }
        }

        public override int GetMessageType()
        {
            return AttackMatchedHomeMessage.MESSAGE_TYPE;
        }

        public override int GetServiceNodeType()
        {
            return 10;
        }

        public override void Destruct()
        {
            base.Destruct();

            this.m_value144 = false;
            this.m_reducedDifficulty = null;
        }

        public bool GetValue144()
        {
            return this.m_value144;
        }

        public void SetValue144(bool value)
        {
            this.m_value144 = value;
        }

        public LogicReengagementReducedDifficulty GetReducedDifficulty()
        {
            return this.m_reducedDifficulty;
        }

        public void SetReducedDifficulty(LogicReengagementReducedDifficulty value)
        {
            this.m_reducedDifficulty = value;
        }
    }
}