namespace Supercell.Magic.Servers.Core.Database
{
    using System;

    public interface IOperationResult
    {
        bool Success { get; }
        ResponseStatus Status { get; }
        ulong Cas { get; }
        string Message { get; }
        Exception Exception { get; }
    }

    public interface IOperationResult<T> : IOperationResult
    {
        T Value { get; }
    }
}
