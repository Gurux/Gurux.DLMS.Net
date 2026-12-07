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

using System;
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Ecdsa;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS
{

    /// <summary>
    /// Carries key identifiers, key material and security settings for a cryptographic callback.
    /// </summary>
    public class GXCryptoKeyParameter
    {
        /// <summary>Gets the type of key requested by the cryptographic callback.</summary>
        public CryptoKeyType KeyType
        {
            get;
            internal set;
        }

        /// <summary>Gets whether the callback is processing outgoing data (true) or incoming data (false).</summary>
        public bool Encrypt
        {
            get;
            internal set;
        }

        /// <summary>Gets or sets the ciphertext supplied for decryption or returned by encryption.</summary>
        public byte[] Encrypted
        {
            get;
            set;
        }

        /// <summary>Gets or sets the plaintext supplied for encryption or returned by decryption.</summary>
        public byte[] PlainText
        {
            get;
            set;
        }

        /// <summary>Gets the DLMS security suite selecting the cryptographic algorithms and key sizes.</summary>
        public SecuritySuite SecuritySuite
        {
            get;
            internal set;
        }

        /// <summary>Gets the security policy associated with the cryptographic operation.</summary>
        public SecurityPolicy SecurityPolicy
        {
            get;
            internal set;
        }

        /// <summary>Gets the certificate purpose used to select signing or key-agreement keys.</summary>
        public CertificateType CertificateType
        {
            get;
            internal set;
        }

        /// <summary>Gets the system title identifying the requested key or the local ciphering party.</summary>
        public byte[] SystemTitle
        {
            get;
            internal set;
        }

        /// <summary>Gets the peer system title supplied for the cryptographic operation.</summary>
        public byte[] RecipientSystemTitle
        {
            get;
            internal set;
        }

        /// <summary>Gets or sets the symmetric AES key used for message encryption and decryption.</summary>
        public byte[] BlockCipherKey
        {
            get;
            set;
        }

        /// <summary>Gets or sets the authentication key used to authenticate DLMS messages.</summary>
        public byte[] AuthenticationKey
        {
            get;
            set;
        }

        /// <summary>Gets or sets the invocation counter combined with the system title to form the message nonce.</summary>
        public UInt32 InvocationCounter
        {
            get;
            set;
        }

        /// <summary>Gets or sets the transaction identifier used by general ciphering.</summary>
        public byte[] TransactionId
        {
            get;
            set;
        }

        /// <summary>Gets or sets the local elliptic-curve private key used for signing or key agreement.</summary>
        public GXPrivateKey PrivateKey
        {
            get;
            set;
        }
        /// <summary>Gets or sets the peer elliptic-curve public key used for signature verification or key agreement.</summary>
        public GXPublicKey PublicKey
        {
            get;
            set;
        }
    }
}
