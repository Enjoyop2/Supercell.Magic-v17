namespace Supercell.Magic.Logic.Message.Account
{
    internal abstract class TitanUiSerializer
    {
        public abstract void Serialize(ref bool value);
        public abstract void Serialize(ref int value);
        public abstract void Serialize(ref float value);
        public abstract void Serialize(ref string value);
    }
}
