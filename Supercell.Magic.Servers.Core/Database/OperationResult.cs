namespace Supercell.Magic.Servers.Core.Database
{
    using System;

    public sealed class OperationResult : IOperationResult
    {
        public bool Success { get; set; }
        public ResponseStatus Status { get; set; }
        public ulong Cas { get; set; }
        public string Message { get; set; }
        public Exception Exception { get; set; }
    }

    public sealed class OperationResult<T> : IOperationResult<T>
    {
        public bool Success { get; set; }
        public ResponseStatus Status { get; set; }
        public ulong Cas { get; set; }
        public T Value { get; set; }
        public string Message { get; set; }
        public Exception Exception { get; set; }
    }
}
