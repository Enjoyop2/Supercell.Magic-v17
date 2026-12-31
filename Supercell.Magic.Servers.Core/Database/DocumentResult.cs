namespace Supercell.Magic.Servers.Core.Database
{
    public sealed class DocumentResult<T> : IDocumentResult<T>
    {
        public bool Success { get; set; }
        public ResponseStatus Status { get; set; }
        public string Id { get; set; }
        public T Content { get; set; }
        public ulong Cas { get; set; }
    }
}
