namespace Supercell.Magic.Logic.Command.Home
{
    using Supercell.Magic.Logic.GameObject;
    using Supercell.Magic.Logic.Level;
    using Supercell.Magic.Titan.DataStream;

    /// <summary>Changes the look of a decoration that has several.</summary>
    public sealed class LogicSetDecoSelectedAnimIndexCommand : LogicCommand
    {
        private int m_animIndex;
        private int m_gameObjectId;

        public override void Decode(ByteStream stream)
        {
            base.Decode(stream);

            this.m_animIndex = stream.ReadVInt();
            this.m_gameObjectId = stream.ReadVInt();
        }

        public override void Encode(ChecksumEncoder encoder)
        {
            base.Encode(encoder);

            encoder.WriteVInt(this.m_animIndex);
            encoder.WriteVInt(this.m_gameObjectId);
        }

        public override LogicCommandType GetCommandType()
        {
            return LogicCommandType.SET_DECO_SELECTED_ANIM_INDEX;
        }

        public override int Execute(LogicLevel level)
        {
            // v17.360.13 LogicSetDecoSelectedAnimIndexCommand::execute (0x1008EB7A8)
            LogicGameObject gameObject = level.GetGameObjectManager().GetGameObjectByID(this.m_gameObjectId);

            if (gameObject == null)
            {
                return -2;
            }

            if (gameObject.GetGameObjectType() != LogicGameObjectType.DECO)
            {
                return -3;
            }

            LogicDeco deco = (LogicDeco) gameObject;

            if (this.m_animIndex < 0)
            {
                return -10;
            }

            if (this.m_animIndex != 0 && this.m_animIndex >= deco.GetDecoData().GetAnimConfig().GetIdleAnimStart().Size())
            {
                return -11;
            }

            deco.SetSelectedAnimIndex(this.m_animIndex);
            return 0;
        }
    }
}
