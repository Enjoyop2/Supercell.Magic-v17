namespace Supercell.Magic.Servers.Core.Database
{
    using System;
    using System.Collections.Generic;

    public sealed class ViewResult<T> : IViewResult<T>
    {
        public bool Success { get; set; }
        public string Error { get; set; }
        public IEnumerable<T> Values { get; set; } = Array.Empty<T>();
    }
}
