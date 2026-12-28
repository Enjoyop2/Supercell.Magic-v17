namespace Supercell.Magic.Servers.Proxy.Network
{
    using System;
    using System.Security.Cryptography;
    using Supercell.Magic.Logic.Message;
    using Supercell.Magic.Logic.Message.Account;
    using Supercell.Magic.Servers.Core;
    using Supercell.Magic.Servers.Proxy.Network.Message;
    using Supercell.Magic.Titan;
    using Supercell.Magic.Titan.Crypto;
    using Supercell.Magic.Titan.Message;
    using Supercell.Magic.Titan.Message.Security;

    public class Messaging
    {
        public const int HEADER_SIZE = 7;
        public const int SESSION_KEY_SIZE = 24;

        private readonly ClientConnection m_clientConnection;
        private readonly LogicMessageFactory m_messageFactory;
        private readonly Action<PiranhaMessage> m_receiveEnqueue;
        private readonly Action<PiranhaMessage> m_sendEnqueue;

        private StreamEncrypter m_receiveEncrypter;
        private StreamEncrypter m_sendEncrypter;

        private byte[] m_sessionKey;
        private byte[] m_clientNonce;
        private byte[] m_clientPublicKey;
        private byte[] m_loginKey;

        // The socket thread and the send thread hand the fields above to each other: they are written before the state and read after it.
        private volatile PepperState m_pepperState;

        public Messaging(ClientConnection clientConnection, bool encrypted)
            : this(clientConnection, encrypted, null, null)
        {
        }

        public Messaging(ClientConnection clientConnection, bool encrypted, Action<PiranhaMessage> receiveEnqueue, Action<PiranhaMessage> sendEnqueue)
        {
            this.m_pepperState = encrypted ? PepperState.CLIENT_HELLO : PepperState.DISABLED;
            this.m_clientConnection = clientConnection;
            this.m_messageFactory = LogicMagicMessageFactory.Instance;
            this.m_receiveEnqueue = receiveEnqueue ?? (message => MessageHandler.EnqueueReceive(message, this.m_clientConnection));
            this.m_sendEnqueue = sendEnqueue ?? (message => MessageHandler.EnqueueSend(message, this.m_clientConnection));
        }

        public bool IsEncrypted()
        {
            return this.m_pepperState != PepperState.DISABLED;
        }

        public int OnReceive(byte[] buffer, int length)
        {
            if (length >= Messaging.HEADER_SIZE)
            {
                Messaging.ReadHeader(buffer, out int messageType, out int messageLength, out int messageVersion);

                if (length - Messaging.HEADER_SIZE >= messageLength)
                {
                    byte[] encodingBytes = new byte[messageLength];
                    Buffer.BlockCopy(buffer, Messaging.HEADER_SIZE, encodingBytes, 0, messageLength);

                    // The client counts every message that it sends, so a message of an unknown type must be decrypted too.
                    encodingBytes = this.Decrypt(messageType, encodingBytes);

                    if (encodingBytes == null)
                    {
                        Logging.Warning(string.Format("Messaging::onReceive: closing the connection, message type={0}, length={1} does not fit the encryption", messageType, messageLength));
                        return -1;
                    }

                    PiranhaMessage piranhaMessage = this.m_messageFactory.CreateMessageByType(messageType);

                    if (piranhaMessage != null)
                    {
                        piranhaMessage.GetByteStream().SetByteArray(encodingBytes, encodingBytes.Length);
                        piranhaMessage.SetMessageVersion(messageVersion);

                        try
                        {
                            piranhaMessage.Decode();

                            if (!piranhaMessage.IsServerToClientMessage())
                            {
                                this.m_receiveEnqueue(piranhaMessage);
                            }
                        }
                        catch (Exception exception)
                        {
                            Logging.Error(string.Format("Messaging::onReceive: error while the decoding of message type {0}, trace: {1}", messageType, exception));
                        }
                    }
                    else
                    {
                        Logging.Warning(string.Format("Messaging::onReceive: ignoring unknown message type={0}, length={1}, version={2}", messageType, messageLength, messageVersion));
                    }

                    return messageLength + Messaging.HEADER_SIZE;
                }
                else
                {
                    int httpHeader = buffer[0] << 16 | buffer[1] << 8 | buffer[2];

                    if (httpHeader == 0x474554) // httpHeader == GET
                    {
                        return -1;
                    }
                }
            }

            return 0;
        }

        public void Send(PiranhaMessage message)
        {
            if (message.GetMessageType() == ServerHelloMessage.MESSAGE_TYPE && !this.IsEncrypted())
            {
                Logging.Warning("Messaging::send: blocking ServerHelloMessage because transport encryption is disabled (ADR-0003)");
                return;
            }

            if (message.IsServerToClientMessage())
            {
                this.m_sendEnqueue(message);
            }
        }

        public void InternalSend(PiranhaMessage message)
        {
            if (message.GetMessageType() == ServerHelloMessage.MESSAGE_TYPE && !this.IsEncrypted())
            {
                Logging.Warning("Messaging::internalSend: blocking ServerHelloMessage because transport encryption is disabled (ADR-0003)");
                return;
            }

            if (message.GetEncodingLength() == 0)
                message.Encode();

            byte[] encodingBytes = this.Encrypt(message, message.GetMessageBytes(), message.GetEncodingLength(), out int encodingLength);

            if (encodingBytes == null)
            {
                Logging.Warning(string.Format("Messaging::internalSend: dropping message type={0}, the client cannot read it before the login", message.GetMessageType()));
                return;
            }

            byte[] stream = new byte[encodingLength + Messaging.HEADER_SIZE];

            Messaging.WriteHeader(message, stream, encodingLength);
            Buffer.BlockCopy(encodingBytes, 0, stream, Messaging.HEADER_SIZE, encodingLength);

            this.m_clientConnection.Send(stream, encodingLength + Messaging.HEADER_SIZE);
        }

        /// <summary>Returns the plain bytes of a message of the client, or null when the client must not send it now or did not encrypt it properly.</summary>
        private byte[] Decrypt(int messageType, byte[] input)
        {
            switch (this.m_pepperState)
            {
                case PepperState.DISABLED:
                    return input;

                case PepperState.CLIENT_HELLO when messageType == ClientHelloMessage.MESSAGE_TYPE:
                    this.m_pepperState = PepperState.SERVER_HELLO;
                    return input;

                case PepperState.LOGIN when messageType == LoginMessage.MESSAGE_TYPE:
                    return this.OpenLogin(input);

                case PepperState.SESSION:
                    int length = input.Length - this.m_receiveEncrypter.GetOverheadEncryption();

                    if (length < 0)
                        return null;

                    byte[] output = new byte[length];
                    return this.m_receiveEncrypter.Decrypt(input, output, input.Length) == 0 ? output : null;

                default:
                    return null;
            }
        }

        /// <summary>Returns the bytes of a message as they go to the client, or null when the client cannot read the message now.</summary>
        private byte[] Encrypt(PiranhaMessage message, byte[] input, int length, out int outputLength)
        {
            int messageType = message.GetMessageType();
            outputLength = length;

            switch (this.m_pepperState)
            {
                case PepperState.DISABLED:
                    return input;

                case PepperState.SERVER_HELLO when messageType == ServerHelloMessage.MESSAGE_TYPE:
                    this.m_sessionKey = ((ServerHelloMessage) message).GetServerNonce();
                    this.m_pepperState = PepperState.LOGIN;
                    return input;

                case PepperState.SERVER_HELLO when messageType == LoginFailedMessage.MESSAGE_TYPE:
                    return input;

                case PepperState.LOGIN_RESPONSE when messageType == LoginOkMessage.MESSAGE_TYPE || messageType == LoginFailedMessage.MESSAGE_TYPE:
                    byte[] box = this.SealLoginResponse(input, length);
                    outputLength = box.Length;
                    return box;

                case PepperState.SESSION:
                    outputLength = length + this.m_sendEncrypter.GetOverheadEncryption();
                    byte[] output = new byte[outputLength];
                    this.m_sendEncrypter.Encrypt(input, output, length);
                    return output;

                default:
                    return null;
            }
        }

        /// <summary>
        /// The login of the client (0x101424AD0 of the client): the public key that the client made for this connection, and a box with the session key
        /// of ServerHelloMessage, the nonce of the client and the message.
        /// </summary>
        private byte[] OpenLogin(byte[] input)
        {
            const int PREFIX_SIZE = Messaging.SESSION_KEY_SIZE + CryptoBox.NONCE_SIZE;
            const int MIN_SIZE = CryptoBox.KEY_SIZE + CryptoBox.OVERHEAD + PREFIX_SIZE;

            if (input.Length < MIN_SIZE)
                return null;

            byte[] clientPublicKey = input.AsSpan(0, CryptoBox.KEY_SIZE).ToArray();
            byte[] box = input.AsSpan(CryptoBox.KEY_SIZE).ToArray();
            byte[] content = new byte[box.Length - CryptoBox.OVERHEAD];
            byte[] loginKey = CryptoBox.DeriveKey(clientPublicKey, PepperPrivateKey.SERVER_PRIVATE_KEY);

            Blake2b nonce = new Blake2b(CryptoBox.NONCE_SIZE);
            nonce.Update(clientPublicKey);
            nonce.Update(PepperKey.SERVER_PUBLIC_KEY);

            if (CryptoSecretBox.Decrypt(box, content, box.Length, nonce.Final(), loginKey) != 0)
                return null;
            if (!CryptographicOperations.FixedTimeEquals(content.AsSpan(0, Messaging.SESSION_KEY_SIZE), this.m_sessionKey))
                return null;

            this.m_sessionKey = null;
            this.m_clientNonce = content.AsSpan(Messaging.SESSION_KEY_SIZE, CryptoBox.NONCE_SIZE).ToArray();
            this.m_clientPublicKey = clientPublicKey;
            this.m_loginKey = loginKey;
            this.m_pepperState = PepperState.LOGIN_RESPONSE;

            return content.AsSpan(PREFIX_SIZE).ToArray();
        }

        /// <summary>
        /// The answer to the login (0x101425030 of the client): a box with the nonce of the server, the key of the session and the message.
        /// The session starts after it. One thread sends for all connections, so the box takes the key that OpenLogin made on the thread of the socket.
        /// </summary>
        private byte[] SealLoginResponse(byte[] input, int length)
        {
            byte[] serverNonce = RandomNumberGenerator.GetBytes(CryptoSecretBox.NONCE_SIZE);
            byte[] sharedKey = RandomNumberGenerator.GetBytes(CryptoSecretBox.KEY_SIZE);

            // The nonce of the client is even. Both directions have the same key, so an odd nonce here means that they never share a nonce.
            serverNonce[0] |= 1;

            byte[] content = new byte[serverNonce.Length + sharedKey.Length + length];
            byte[] box = new byte[content.Length + CryptoBox.OVERHEAD];

            serverNonce.CopyTo(content, 0);
            sharedKey.CopyTo(content, serverNonce.Length);
            Buffer.BlockCopy(input, 0, content, serverNonce.Length + sharedKey.Length, length);

            Blake2b nonce = new Blake2b(CryptoBox.NONCE_SIZE);
            nonce.Update(this.m_clientNonce);
            nonce.Update(this.m_clientPublicKey);
            nonce.Update(PepperKey.SERVER_PUBLIC_KEY);

            CryptoSecretBox.Encrypt(content, box, content.Length, nonce.Final(), this.m_loginKey);

            this.m_receiveEncrypter = new PepperEncrypter(sharedKey, this.m_clientNonce);
            this.m_sendEncrypter = new PepperEncrypter(sharedKey, serverNonce);
            this.m_clientNonce = null;
            this.m_clientPublicKey = null;
            this.m_loginKey = null;
            this.m_pepperState = PepperState.SESSION;

            return box;
        }

        private static void ReadHeader(byte[] stream, out int messageType, out int messageLength, out int messageVersion)
        {
            messageType = stream[0] << 8 | stream[1];
            messageLength = stream[2] << 16 | stream[3] << 8 | stream[4];
            messageVersion = stream[5] << 8 | stream[6];
        }

        private static void WriteHeader(PiranhaMessage message, byte[] stream, int length)
        {
            int messageType = message.GetMessageType();
            int messageVersion = message.GetMessageVersion();

            stream[0] = (byte)(messageType >> 8);
            stream[1] = (byte)(messageType);
            stream[2] = (byte)(length >> 16);
            stream[3] = (byte)(length >> 8);
            stream[4] = (byte)(length);
            stream[5] = (byte)(messageVersion >> 8);
            stream[6] = (byte)(messageVersion);

            if (length > 0xFFFFFF)
            {
                Logging.Error("NetworkMessaging::writeHeader trying to send too big message, type " + messageType);
            }
        }
    }
}
