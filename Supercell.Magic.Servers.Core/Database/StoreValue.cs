namespace Supercell.Magic.Servers.Core.Database
{
    public readonly struct StoreValue
    {
        private readonly string m_value;

        public StoreValue(string value)
        {
            this.m_value = value;
        }

        public bool IsNull => this.m_value == null;
        public bool IsNullOrEmpty => string.IsNullOrEmpty(this.m_value);
        public bool HasValue => this.m_value != null;

        public static implicit operator string(StoreValue value) => value.m_value;
        public static implicit operator StoreValue(string value) => new StoreValue(value);

        public override string ToString() => this.m_value;
    }
}
