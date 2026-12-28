namespace Supercell.Magic.Titan
{
    using System;

    public static class PepperKey
    {
        public const int VERSION = 144; // PepperKey::VERSION (0x10185D9D0) of the client

        /// <summary>The public key of the server. The client must have the same one in its library.</summary>
        public static readonly byte[] SERVER_PUBLIC_KEY = Convert.FromHexString("269b966c1cb015f3cbf4b1b165d6f49a1eb1f28c56d3552b04ffe0fafe1be418");
    }
}
