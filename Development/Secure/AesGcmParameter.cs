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

using System;
using System.Text;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Secure
{
    /// <summary>Holds the keys, counters, security controls, and envelope fields for an AES-GCM operation.</summary>
    internal class AesGcmParameter
    {
        /// <summary>
        /// The authentication and encryption level applied to the message.
        /// </summary>
        private Security _security;

        /// <summary>Gets or sets the DLMS command tag used for the ciphered envelope.</summary>
        public byte Tag
        {
            get;
            set;
        }

        /// <summary>
        /// Used transaction ID.
        /// </summary>
        public UInt64 TransactionId
        {
            get;
            set;
        }


        /// <summary>Gets or sets the communication settings associated with the operation.</summary>
        public GXDLMSSettings Settings
        {
            get;
            set;
        }

        /// <summary>
        /// The authentication and encryption level applied to the message.
        /// </summary>
        public Security Security
        {
            get
            {
                return _security;
            }
            set
            {
                if (value > Security.AuthenticationEncryption)
                {
                    value = Security.AuthenticationEncryption;
                }
                _security = value;
            }
        }

        /// <summary>Gets or sets the invocation counter used with the originator system title to form the nonce.</summary>
        public UInt64 InvocationCounter
        {
            get;
            set;
        }

        /// <summary>The association parser validates the peer and policy before advancing the receive counter.</summary>
        internal bool DeferInvocationCounterUpdate { get; set; }

        byte[] systemTitle, blockCipherKey, authenticationKey, recipientSystemTitle;

        /// <summary>Gets or sets the originator system title used to construct the AES-GCM nonce.</summary>
        public byte[] SystemTitle
        {
            get
            {
                return systemTitle;
            }
            set
            {
                systemTitle = value;
            }
        }

        /// <summary>Gets or sets the AES key used to encrypt or decrypt message content.</summary>
        public byte[] BlockCipherKey
        {
            get
            {
                return blockCipherKey;
            }
            set
            {
                blockCipherKey = value;
            }
        }

        /// <summary>Gets or sets the authentication key included in the additional authenticated data.</summary>
        public byte[] AuthenticationKey
        {
            get
            {
                return authenticationKey;
            }
            set
            {
                authenticationKey = value;
            }
        }

        /// <summary>
        /// Gets or sets whether the message uses broadcast security.
        /// </summary>
        public bool Broadcast
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether the ciphered content uses V.44 compression.
        /// </summary>
        public bool Compression
        {
            get;
            set;
        }

        /// <summary>
        /// A-XDR encoded general-ciphering fields from transaction-id through
        /// other-information, authenticated in addition to SC and AK.
        /// Null for service-specific and general-glo/ded ciphering.
        /// </summary>
        public byte[] GeneralHeader { get; set; }

        /// <summary>Gets or sets which packet, data, and authentication-tag components to produce.</summary>
        public CountType Type
        {
            get;
            set;
        }
        /// <summary>Gets or sets the authentication tag calculated for the operation.</summary>
        public byte[] CountTag
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the eight-byte recipient system title; an empty array clears the title.
        /// </summary>
        public byte[] RecipientSystemTitle
        {
            get
            {
                return recipientSystemTitle;
            }
            set
            {
                if (value != null)
                {
                    if (value.Length == 0)
                    {
                        value = null;
                    }
                    else if (value.Length != 8)
                    {
                        throw new ArgumentOutOfRangeException("Invalid recipient system title. Recipient system title size is 8 bytes.");
                    }
                }
                recipientSystemTitle = value;
            }
        }

        /// <summary>
        /// Gets or sets the encoded date-time field of a general-ciphering message.
        /// </summary>
        public byte[] DateTime
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the optional other-information field of a general-ciphering message.
        /// </summary>
        public byte[] OtherInformation
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the key-agreement parameters carried by general ciphering.
        /// </summary>
        public int KeyParameters
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ciphered key-agreement data.
        /// </summary>
        public byte[] KeyCipheredData
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets the encrypted message content.
        /// </summary>
        public byte[] CipheredContent
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the digital signature associated with the ciphered message.
        /// </summary>
        public byte[] Signature
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets the DLMS security suite used for the operation.
        /// </summary>
        public SecuritySuite SecuritySuite
        {
            get;
            set;
        }

        ///<summary>
        /// Gets or sets the translator output used when parsing ciphered messages as XML.
        ///</summary>
        internal GXDLMSTranslatorStructure Xml
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether to omit the system title for a pre-established connection.
        /// </summary>
        public bool IgnoreSystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Initializes general-ciphering parameters with the security keys, counter, system titles, and optional envelope fields.
        /// </summary>
        /// <param name="tag">Tag.</param>
        /// <param name="settings">DLMS settings.</param>
        /// <param name="security">Security level.</param>
        /// <param name="securitySuite">Security suite.</param>
        /// <param name="invocationCounter">Invocation counter.</param>
        /// <param name="kdf">The derived block cipher key.</param>
        /// <param name="authenticationKey">Authentication key.</param>
        /// <param name="originatorSystemTitle">Originator system title.</param>
        /// <param name="recipientSystemTitle">Recipient system title.</param>
        /// <param name="dateTime"> Date and time.</param>
        /// <param name="otherInformation">Other information.</param>
        public AesGcmParameter(byte tag,
                GXDLMSSettings settings,
                Security security,
                SecuritySuite securitySuite,
                UInt64 invocationCounter,
                byte[] kdf,
                byte[] authenticationKey,
                byte[] originatorSystemTitle,
                byte[] recipientSystemTitle,
                byte[] dateTime,
                byte[] otherInformation)
        {
            Tag = tag;
            Settings = settings;
            Security = security;
            InvocationCounter = invocationCounter;
            SecuritySuite = securitySuite;
            BlockCipherKey = kdf;
            AuthenticationKey = authenticationKey;
            SystemTitle = originatorSystemTitle;
            RecipientSystemTitle = recipientSystemTitle;
            Type = CountType.Packet;
            DateTime = dateTime;
            OtherInformation = otherInformation;
        }

        /// <summary>
        /// Initializes service-specific ciphering parameters with the supplied security level, keys, and invocation counter.
        /// </summary>
        /// <param name="tag">Command.</param>
        /// <param name="security">Security level.</param>
        /// <param name="invocationCounter">Invocation counter.</param>
        /// <param name="systemTitle">The system title.</param>
        /// <param name="blockCipherKey">The block cipher key.</param>
        /// <param name="authenticationKey">The authentication key.</param>
        /// <param name="settings">The DLMS communication settings.</param>
        /// <param name="securitySuite">The cryptographic security suite.</param>
        public AesGcmParameter(
            byte tag,
            GXDLMSSettings settings,
            Security security,
            SecuritySuite securitySuite,
            UInt32 invocationCounter,
            byte[] systemTitle,
            byte[] blockCipherKey,
            byte[] authenticationKey)
        {
            Tag = tag;
            Settings = settings;
            Security = security;
            InvocationCounter = invocationCounter;
            SystemTitle = systemTitle;
            BlockCipherKey = blockCipherKey;
            AuthenticationKey = authenticationKey;
            Type = CountType.Packet;
            SecuritySuite = securitySuite;
            if (settings != null)
            {
                Broadcast = settings.Broacast;
            }
        }

        /// <summary>
        /// Initializes ciphering parameters using the security level and suite from the communication settings.
        /// </summary>
        /// <param name="settings">DLMS settings.</param>
        /// <param name="systemTitle">The system title.</param>
        /// <param name="blockCipherKey">The block cipher key.</param>
        /// <param name="authenticationKey">The authentication key.</param>
        public AesGcmParameter(
            GXDLMSSettings settings,
            byte[] systemTitle,
            byte[] blockCipherKey,
            byte[] authenticationKey)
        {
            Security = settings.Cipher.Security;
            Settings = settings;
            SystemTitle = systemTitle;
            BlockCipherKey = blockCipherKey;
            AuthenticationKey = authenticationKey;
            Type = CountType.Packet;
            SecuritySuite = settings.Cipher.SecuritySuite;
        }

        /// <summary>Formats the security level, invocation counter, system title, and keys for diagnostics.</summary>
        /// <returns>A diagnostic string that includes the authentication and block cipher keys.</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("Security: ");
            sb.Append(Security);
            sb.Append(" Invocation Counter: ");
            sb.Append(InvocationCounter);
            sb.Append(" SystemTitle: ");
            sb.Append(GXCommon.ToHex(SystemTitle, true));
            sb.Append(" AuthenticationKey: ");
            sb.Append(GXCommon.ToHex(AuthenticationKey, true));
            sb.Append(" BlockCipherKey: ");
            sb.Append(GXCommon.ToHex(BlockCipherKey, true));
            return sb.ToString();
        }
    }
}
