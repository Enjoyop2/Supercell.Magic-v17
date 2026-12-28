namespace Supercell.Magic.Servers.Proxy.Network
{
    /// <summary>The progress of the handshake of a connection. The client goes through the states 3, 4 and 5 of its Messaging meanwhile.</summary>
    internal enum PepperState
    {
        /// <summary>The encryption is off (MAGIC_PROXY_ENCRYPTION=0).</summary>
        DISABLED,

        /// <summary>The first message must be ClientHelloMessage, in plaintext.</summary>
        CLIENT_HELLO,

        /// <summary>The proxy owes the client ServerHelloMessage, or LoginFailedMessage in plaintext.</summary>
        SERVER_HELLO,

        /// <summary>The next message must be LoginMessage, in a box for the key of the server.</summary>
        LOGIN,

        /// <summary>The proxy owes the client LoginOkMessage or LoginFailedMessage, in a box for the key of the client.</summary>
        LOGIN_RESPONSE,

        /// <summary>Every message goes through the encrypters.</summary>
        SESSION
    }
}
