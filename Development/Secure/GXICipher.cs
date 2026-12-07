//
// --------------------------------------------------------------------------
//  Gurux Ltd
//
//
//
// Filename:        $HeadURL$
//
// Version:         $Revision$,
//                  $Date$
//                  $Author$
//
// Copyright (c) Gurux Ltd
//
//---------------------------------------------------------------------------
//
//  DESCRIPTION
//
// This file is a part of Gurux Device Framework.
//
// Gurux Device Framework is Open Source software; you can redistribute it
// and/or modify it under the terms of the GNU General Public License
// as published by the Free Software Foundation; version 2 of the License.
// Gurux Device Framework is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
// See the GNU General Public License for more details.
//
// More information of Gurux products: https://www.gurux.org
//
// This code is licensed under the GNU General Public License v2.
// Full text may be retrieved at http://www.gnu.org/licenses/gpl-2.0.txt
//---------------------------------------------------------------------------

using Gurux.DLMS.ASN;
using Gurux.DLMS.Ecdsa;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects.Enums;
using System;
using System.Collections.Generic;

namespace Gurux.DLMS.Secure
{
    /// <summary>Defines the security settings, key material, and lifecycle used by DLMS ciphering.</summary>
    internal interface GXICipher
    {
        /// <summary>
        /// Reset encrypt settings.
        /// </summary>
        void Reset();

        /// <summary>
        /// Gets or sets the message authentication and encryption level.
        /// </summary>
        Security Security
        {
            get;
            set;
        }

        /// <summary>
        /// Gets whether security-level changes are checked during the connection.
        /// </summary>
        bool SecurityChangeCheck
        {
            get;
        }

        /// <summary>
        /// Used security policy.
        /// </summary>
        SecurityPolicy SecurityPolicy
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the DLMS cryptographic security suite.
        /// </summary>
        SecuritySuite SecuritySuite
        {
            get;
            set;
        }

        /// <summary>
        /// System title.
        /// </summary>
        byte[] SystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Recipient system title.
        /// </summary>
        byte[] RecipientSystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Block cipher key.
        /// </summary>
        byte[] BlockCipherKey
        {
            get;
            set;
        }

        /// <summary>
        /// Broadcast block cipher key.
        /// </summary>
        byte[] BroadcastBlockCipherKey
        {
            get;
            set;
        }

        /// <summary>
        /// Authentication key.
        /// </summary>
        byte[] AuthenticationKey
        {
            get;
            set;
        }

        /// <summary>
        /// Dedicated key.
        /// </summary>
        byte[] DedicatedKey
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the invocation counter for outgoing ciphered messages.
        /// </summary>
        UInt32 InvocationCounter
        {
            get;
            set;
        }

        /// <summary>
        /// Transaction Id.
        /// </summary>
        byte[] TransactionId
        {
            get;
            set;
        }

        /// <summary>
        /// Ephemeral key pair.
        /// </summary>
        KeyValuePair<GXPublicKey, GXPrivateKey> EphemeralKeyPair
        {
            get;
            set;
        }

        /// <summary>
        /// Client's key agreement key pair.
        /// </summary>
        KeyValuePair<GXPublicKey, GXPrivateKey> KeyAgreementKeyPair
        {
            get;
            set;
        }

        /// <summary>
        /// Available certificates.
        /// </summary>
        List<GXx509Certificate> Certificates
        {
            get;
        }

        /// <summary>Gets or sets the peer public key and local private key used for digital signatures.</summary>
        KeyValuePair<GXPublicKey, GXPrivateKey> SigningKeyPair
        {
            get;
            set;
        }

        /// <summary>
        /// TLS signing key pair.
        /// </summary>
        KeyValuePair<GXPublicKey, GXPrivateKey> TlsKeyPair
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the digital-signature mode.
        /// </summary>
        Signing Signing
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the order in which signing and ciphering are applied.
        /// </summary>
        SignCipherOrder SignCipherOrder
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether association initiate requests and responses are signed.
        /// </summary>
        bool SignInitiateRequestResponse
        {
            get;
            set;
        }
    }
}
