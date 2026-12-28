namespace Supercell.Magic.Servers.Core.Database
{
    public interface IDocumentResult<T>
    {
        bool Success { get; }
        ResponseStatus Status { get; }
        string Id { get; }
        T Content { get; }
        ulong Cas { get; }
    }
}
