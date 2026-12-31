namespace Supercell.Magic.Servers.Core.Database
{
    using System.Collections.Generic;

    public interface IViewResult<T>
    {
        bool Success { get; }
        string Error { get; }
        IEnumerable<T> Values { get; }
    }
}
