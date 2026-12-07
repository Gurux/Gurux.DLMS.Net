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

using Gurux.DLMS.Ecdsa;
using Gurux.DLMS.Internal;
using System;
#if !WINDOWS_UWP
using System.Security.Cryptography.X509Certificates;
#endif //!WINDOWS_UWP


namespace Gurux.DLMS.ASN
{

    /// <summary>
    /// Represents an ASN.1-encoded RSA public key.
    /// </summary>
    public class GXAsn1PublicKey
    {
        /// <summary>
        /// Gets the encoded RSA public-key bytes.
        /// </summary>
        public byte[] Value
        {
            get;
            private set;
        }

        /// <summary>Validates the expected 270-byte RSA public-key encoding and stores a copy.</summary>
        private void Init(byte[] key)
        {
            if (key == null || key.Length != 270)
            {
                throw new System.ArgumentException("data");
            }
            Value = new byte[key.Length];
            Array.Copy(key, 0, Value, 0, key.Length);
        }

        /// <summary>
        /// Initializes an RSA public-key value without encoded data.
        /// </summary>
        public GXAsn1PublicKey()
        {

        }

        /// <summary>
        /// Constructor for RSA Public Key (PKCS#1). This is read from PEM file.
        /// </summary>
        ///  <param name="data">(PKCS#1) Public key. </param>
        ///
        public GXAsn1PublicKey(GXBitString data)
        {
            if (data == null)
            {
                throw new System.ArgumentException("key");
            }
            GXAsn1Sequence seq = (GXAsn1Sequence)GXAsn1Converter.FromByteArray(data.Value);
            Init(GXAsn1Converter.ToByteArray(new object[] { seq[0], seq[1] }));
        }

        /// <summary>
        /// Initializes an RSA public key from its encoded ASN.1 bytes.
        /// </summary>
        ///  <param name="key">Public key. </param>
        public GXAsn1PublicKey(byte[] key)
        {
            Init(key);
        }

        /// <summary>
        /// Returns a textual representation of this value.
        /// </summary>
        /// <returns>The formatted value.</returns>
        public override sealed string ToString()
        {
            if (Value == null)
            {
                return "";
            }
            return GXCommon.ToHex(Value, false);
        }
    }

}