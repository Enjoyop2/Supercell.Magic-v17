namespace Supercell.Magic.Servers.Core.Database
{
    using System.Collections.Generic;

    public sealed class QueryResult<T> : IQueryResult<T>
    {
        public bool Success { get; set; }
        public QueryStatus Status { get; set; }
        public List<T> Rows { get; set; } = new List<T>();
        public string Message { get; set; }
    }
}
