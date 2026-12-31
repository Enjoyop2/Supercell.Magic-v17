namespace Supercell.Magic.Servers.Core.Database
{
    using System.Collections.Generic;

    public interface IQueryResult<T>
    {
        bool Success { get; }
        QueryStatus Status { get; }
        List<T> Rows { get; }
        string Message { get; }
    }
}
