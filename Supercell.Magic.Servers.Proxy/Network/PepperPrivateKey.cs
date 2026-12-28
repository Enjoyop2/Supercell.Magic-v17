namespace Supercell.Magic.Servers.Proxy.Network
{
    using System;

    /// <summary>The other half of PepperKey.SERVER_PUBLIC_KEY. It stays in the proxy, because the clients and the tools do not need it.</summary>
    internal static class PepperPrivateKey
    {
        internal static readonly byte[] SERVER_PRIVATE_KEY = Convert.FromHexString("a62e6931865a14bd42cd803bab8201c74eb5f285747a9954e04c977d1902b337");
    }
}
