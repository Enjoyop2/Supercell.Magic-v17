namespace Supercell.Magic.Servers.Core.Database
{
    public readonly struct StoreKey
    {
        private readonly string m_key;

        public StoreKey(string key)
        {
            this.m_key = key;
        }

        public static implicit operator string(StoreKey key) => key.m_key;
        public static implicit operator StoreKey(string key) => new StoreKey(key);

        public override string ToString() => this.m_key;
    }
}
