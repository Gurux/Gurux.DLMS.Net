// --------------------------------------------------------------------------
// Gurux Ltd
//
// Copyright (c) Gurux Ltd.
//
// This file is part of Gurux Device Framework.
//
// Commit: $Format:%H$
// Date:   $Format:%cI$
//
// This software is available under either of the following licenses:
//
// 1. GNU General Public License, version 2 only (GPL-2.0-only).
//    See the LICENSE file included with this distribution.
//
// 2. A commercial license granted by Gurux Ltd under a separate written
//    agreement. Use under this option requires a valid commercial license
//    and is governed by the terms of that agreement.
//
// If you have not obtained a commercial license from Gurux Ltd,
// use of this software is governed by GPL-2.0-only.
//
// Commercial licensing: https://www.gurux.fi/
//
// SPDX-License-Identifier: GPL-2.0-only OR LicenseRef-Gurux-Commercial
// --------------------------------------------------------------------------

using Gurux.DLMS.ASN;
using Gurux.DLMS.Ecdsa;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects.Enums;
using System;
using System.Collections.Generic;

namespace Gurux.DLMS.Secure
{
    /// <summary>
    /// Gurux DLMS/COSEM Transport security (Ciphering) settings.
    /// </summary>
    public class GXCiphering : GXICipher
    {
        /// <summary>
        /// Authentication key.
        /// </summary>
        private byte[] authenticationKey;

        /// <summary>
        /// System title.
        /// </summary>
        private byte[] systemTitle;

        /// <summary>
        /// Server System title.
        /// </summary>
        private byte[] _serverSystemTitle;

        /// <summary>
        /// Block ciphering key.
        /// </summary>
        private byte[] blockCipherKey;

        /// <summary>
        /// Broadcast block ciphering key.
        /// </summary>
        private byte[] broadcastBlockCipherKey;

        /// <summary>
        /// Dedicated key.
        /// </summary>
        private byte[] dedicatedKey;

        /// <summary>
        /// Gets or sets the transaction identifier used by general ciphering.
        /// </summary>
        private byte[] transactionId;

        /// <summary>
        /// Initializes ciphering settings without a system title.
        /// </summary>
        public GXCiphering()
        {

        }

        /// <summary>
        /// Initializes ciphering settings and the default keys for the supplied system title.
        /// </summary>
        /// <remarks>
        /// Default values are from the Green Book.
        /// </remarks>
        /// <param name="title">System title.</param>
        public GXCiphering(byte[] title)
        {
            Security = Security.None;
            SystemTitle = title;
            BlockCipherKey = new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F };
            AuthenticationKey = new byte[] { 0xD0, 0xD1, 0xD2, 0xD3, 0xD4, 0xD5, 0xD6, 0xD7, 0xD8, 0xD9, 0xDA, 0xDB, 0xDC, 0xDD, 0xDE, 0xDF };
        }

        /// <summary>
        /// Initializes ciphering settings with the supplied counter, system title, and security keys.
        /// </summary>
        /// <remarks>
        /// Default values are from the Green Book.
        /// </remarks>
        /// <param name="invocationCounter">The initial invocation counter for outgoing ciphered messages.</param>
        /// <param name="title">System title.</param>
        /// <param name="blockCipherKey">The block cipher key.</param>
        /// <param name="authenticationKey">The authentication key.</param>
        public GXCiphering(UInt32 invocationCounter, byte[] title, byte[] blockCipherKey, byte[] authenticationKey)
        {
            Security = Security.None;
            InvocationCounter = invocationCounter;
            SystemTitle = title;
            BlockCipherKey = blockCipherKey;
            AuthenticationKey = authenticationKey;
        }

        /// <summary>
        /// Copies these settings to the supplied target.
        /// </summary>
        /// <param name="target">The destination settings.</param>
        public void CopyTo(GXCiphering target)
        {
            target.Security = Security;
            target.SecuritySuite = SecuritySuite;
            target.Signing = Signing;
            target.InvocationCounter = InvocationCounter;
            target.SystemTitle = SystemTitle;
            target.BlockCipherKey = BlockCipherKey;
            target.AuthenticationKey = AuthenticationKey;
            target.TransactionId = TransactionId;
            target.ConfiguredRecipientSystemTitle = ConfiguredRecipientSystemTitle;
            target._serverSystemTitle = _serverSystemTitle;
        }

        /// <summary>
        /// Gets or sets whether to bypass normal system-title and key-length validation for testing.
        /// </summary>
        public bool TestMode
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the authentication and encryption level for outgoing messages.
        /// </summary>
        public Security Security
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether changes to the security level are checked during a connection.
        /// </summary>
        public bool SecurityChangeCheck
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the security policy applied to the association.
        /// </summary>
        public SecurityPolicy SecurityPolicy
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the DLMS security suite that selects cryptographic algorithms and key sizes.
        /// </summary>
        public SecuritySuite SecuritySuite
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the invocation counter used for outgoing ciphered messages.
        /// </summary>
        public UInt32 InvocationCounter
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the transaction identifier used by general ciphering.
        /// </summary>
        public byte[] TransactionId
        {
            get
            {
                return transactionId;
            }
            set
            {
                if (!TestMode && value != null && value.Length != 8 && value.Length != 0)
                {
                    throw new ArgumentOutOfRangeException("Invalid Transaction Id.");
                }
                transactionId = value;
            }
        }

        /// <summary>
        /// Gets the certificates available for signing and key agreement.
        /// </summary>
        public List<GXx509Certificate> Certificates
        {
            get;
            set;
        }

        /// <summary>
        /// Public/private key signing key pair.
        /// </summary>
        /// <remarks>
        /// Private key is for the initializer and Public key is for the target.
        /// </remarks>
        public KeyValuePair<GXPublicKey, GXPrivateKey> SigningKeyPair
        {
            get;
            set;
        }

        /// <summary>
        /// Public/private key TLS key pair.
        /// </summary>
        /// <remarks>
        /// Private key is for the initializer and Public key is for the target.
        /// </remarks>
        public KeyValuePair<GXPublicKey, GXPrivateKey> TlsKeyPair
        {
            get;
            set;
        }

        /// <summary>
        /// Ephemeral key pair.
        /// </summary>
        public KeyValuePair<GXPublicKey, GXPrivateKey> EphemeralKeyPair
        {
            get;
            set;
        }

        /// <summary>
        /// Public/private key key agreement key pair.
        /// </summary>
        public KeyValuePair<GXPublicKey, GXPrivateKey> KeyAgreementKeyPair
        {
            get;
            set;
        }

        /// <summary>
        /// The SystemTitle is a 8 bytes (64 bit) value that identifies a partner of the communication.
        /// First 3 bytes contains the three letters manufacturer ID.
        /// The remainder of the system title holds for example a serial number.
        /// </summary>
        /// <seealso href="http://www.dlms.com/organization/flagmanufacturesids">List of manufacturer ID.</seealso>
        public byte[] SystemTitle
        {
            get
            {
                return systemTitle;
            }
            set
            {
                if (value != null && value.Length == 0)
                {
                    value = null;
                }
                if (!TestMode && value != null && value.Length != 8)
                {
                    throw new ArgumentOutOfRangeException("Invalid System Title.");
                }
                systemTitle = value;
            }
        }

        /// <summary>
        /// Gets or sets the eight-byte recipient system title; an empty array clears the value.
        /// </summary>
        public byte[] RecipientSystemTitle
        {
            get
            {
                return _serverSystemTitle;
            }
            set
            {
                SetReceivedSystemTitle(value);
                ConfiguredRecipientSystemTitle = _serverSystemTitle;
            }
        }

        /// <summary>Explicit peer binding, independent of titles received during association.</summary>
        internal byte[] ConfiguredRecipientSystemTitle { get; private set; }

        internal void SetReceivedSystemTitle(byte[] value)
        {
            if (value != null && value.Length == 0)
            {
                value = null;
            }
            if (!TestMode && value != null && value.Length != 8)
            {
                throw new ArgumentOutOfRangeException("Invalid System Title.");
            }
            _serverSystemTitle = value;
        }

        /// <summary>
        /// Gets or sets the unicast block cipher key, containing 16 or 32 bytes according to the security suite.
        /// </summary>
        public byte[] BlockCipherKey
        {
            get
            {
                return blockCipherKey;
            }
            set
            {
                if (value != null && value.Length == 0)
                {
                    value = null;
                }
                if (!TestMode && value != null && value.Length != 16 && value.Length != 32)
                {
                    throw new ArgumentOutOfRangeException(Properties.Resources.InvalidBlockCipherKey);
                }
                blockCipherKey = value;
            }
        }

        /// <summary>
        /// Gets or sets the broadcast block cipher key, containing 16 or 32 bytes according to the security suite.
        /// </summary>
        public byte[] BroadcastBlockCipherKey
        {
            get
            {
                return broadcastBlockCipherKey;
            }
            set
            {
                if (value != null && value.Length == 0)
                {
                    value = null;
                }
                if (!TestMode && value != null && value.Length != 16 && value.Length != 32)
                {
                    throw new ArgumentOutOfRangeException(Properties.Resources.InvalidBlockCipherKey);
                }
                broadcastBlockCipherKey = value;
            }
        }

        /// <summary>
        /// Gets or sets the authentication key, containing 16 or 32 bytes according to the security suite.
        /// </summary>
        public byte[] AuthenticationKey
        {
            get
            {
                return authenticationKey;
            }
            set
            {
                if (value != null && value.Length == 0)
                {
                    value = null;
                }
                if (!TestMode && value != null && value.Length != 16 && value.Length != 32)
                {
                    throw new ArgumentOutOfRangeException(Properties.Resources.InvalidAuthenticationKey);
                }
                authenticationKey = value;
            }
        }

        /// <summary>
        /// Gets or sets the association-specific dedicated key, containing 16 or 32 bytes according to the security suite.
        /// </summary>
        public byte[] DedicatedKey
        {
            get
            {
                return dedicatedKey;
            }
            set
            {
                if (!TestMode && value != null && value.Length == 0)
                {
                    value = null;
                }
                if (!TestMode && value != null && value.Length != 16 && value.Length != 32)
                {
                    throw new ArgumentOutOfRangeException("Invalid DedicatedKey Key.");
                }
                dedicatedKey = value;
            }
        }

        /// <summary>
        /// Ephemeral private key of the client.
        /// </summary>
        public GXPkcs8 ClientEphemeralPrivateKey
        {
            get;
            set;
        }

        /// <summary>
        /// Ephemeral private key of the server.
        /// </summary>
        public GXPkcs8 ServerEphemeralPrivateKey
        {
            get;
            set;
        }

        /// <summary>Encrypts message data when security is enabled; otherwise returns the input unchanged.</summary>
        /// <param name="p">The ciphering controls, keys, and invocation counter.</param>
        /// <param name="data">The plaintext message.</param>
        /// <returns>The ciphered packet, or the original input when security is disabled.</returns>
        internal static byte[] Encrypt(AesGcmParameter p, byte[] data)
        {
            if (p.Security != Security.None)
            {
                if (p.Settings?.SigningCounterExhausted == true)
                {
                    throw new System.Security.Cryptography.CryptographicException("The signing context has exhausted its invocation counter.");
                }
                return GXSecure.EncryptAesGcm(p, data);
            }
            return data;
        }

        /// <summary>Decrypts a ciphered packet and replaces the buffer contents with the resulting plaintext.</summary>
        /// <param name="p">The ciphering settings and parsed envelope fields.</param>
        /// <param name="data">The input packet buffer, overwritten with plaintext.</param>
        /// <returns>The decrypted message bytes.</returns>
        internal static byte[] Decrypt(AesGcmParameter p, GXByteBuffer data)
        {
            byte[] tmp = GXSecure.DecryptAesGcm(p, data);
            data.Clear();
            data.Set(tmp);
            return tmp;
        }

        /// <summary>
        /// Disables ciphering and resets the invocation counter.
        /// </summary>
        public void Reset()
        {
            Signing = Signing.None;
            Security = Security.None;
            InvocationCounter = 0;
        }

        /// <summary>
        /// Generate GMAC password from given challenge.
        /// </summary>
        /// <param name="challenge">The authentication challenge.</param>
        /// <returns>The GMAC authentication response for the challenge.</returns>
        public byte[] GenerateGmacPassword(byte[] challenge)
        {
            AesGcmParameter p = new AesGcmParameter(0x10,
                null,
                Security.Authentication,
                SecuritySuite,
                InvocationCounter,
                systemTitle,
                BlockCipherKey,
                AuthenticationKey);
            p.Type = CountType.Tag;
            GXByteBuffer bb = new GXByteBuffer();
            byte[] data = GXSecure.EncryptAesGcm(p, challenge);
            bb.SetUInt8((byte)((byte)Security.Authentication | (byte)SecuritySuite));
            bb.SetUInt32(InvocationCounter);
            bb.Set(data);
            return bb.Array();
        }

        /// <summary>
        /// Gets or sets the digital-signature mode applied to DLMS messages.
        /// </summary>
        public Signing Signing
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether signing occurs before or after ciphering.
        /// </summary>
        public SignCipherOrder SignCipherOrder
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether association initiate requests and responses are digitally signed.
        /// </summary>
        public bool SignInitiateRequestResponse
        {
            get;
            set;
        }
    }
}
