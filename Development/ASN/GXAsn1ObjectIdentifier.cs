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

using Gurux.DLMS.ASN.Enums;
using System;
using System.Text;

namespace Gurux.DLMS.ASN
{
    /// <summary>
    /// Represents an ASN.1 object identifier in dotted decimal notation.
    /// </summary>
    public class GXAsn1ObjectIdentifier
    {
        /// <summary>
        /// Gets or sets the ASN.1 object identifier as a dotted decimal string.
        /// </summary>
        public string ObjectIdentifier
        {
            get;
            private set;
        }

        /// <summary>
        /// Initializes an ASN.1 object identifier without an assigned value.
        /// </summary>
        public GXAsn1ObjectIdentifier()
        {

        }

        /// <summary>
        /// Initializes an ASN.1 object identifier from its dotted decimal representation.
        /// </summary>
        /// <param name="oid">Object identifier in dotted format. </param>
        public GXAsn1ObjectIdentifier(string oid)
        {
            ObjectIdentifier = oid;
        }

        //  Constructor.
        /// <summary>
        /// Decodes an object identifier from the supplied buffer.
        /// </summary>
        /// <param name="bb">The buffer containing the encoded identifier.</param>
        /// <param name="count">The number of encoded bytes to consume.</param>
        public GXAsn1ObjectIdentifier(GXByteBuffer bb, int count)
        {
            ObjectIdentifier = OidStringFromBytes(bb, count);
        }

        /// <summary>
        /// Get OID string from bytes.
        /// </summary>
        /// <param name="bb">converted bytes. </param>
        /// <param name="len">byte count. </param>
        /// <returns> OID string. </returns>
        private static string OidStringFromBytes(GXByteBuffer bb, int len)
        {
            long value = 0;
            StringBuilder sb = new StringBuilder();
            if (len != 0)
            {
                // Get first byte.
                int tmp = bb.GetUInt8();
                sb.Append(tmp / 40);
                sb.Append('.');
                sb.Append(tmp % 40);
                for (int pos = 1; pos != len; ++pos)
                {
                    tmp = bb.GetUInt8();
                    if ((tmp & 0x80) != 0)
                    {
                        value += (tmp & 0x7F);
                        value <<= 7;
                    }
                    else
                    {
                        value += tmp;
                        sb.Append('.');
                        sb.Append(value);
                        value = 0;
                    }
                }
            }
            return sb.ToString();
        }

        /// <summary>
        /// Convert OID string to bytes.
        /// </summary>
        /// <param name="oid">The oid.</param>
        internal static byte[] OidStringtoBytes(string oid)
        {
            Int64 value;
            string[] arr = oid.Trim().Split(new char[] { '.' });
            // Make first byte.
            GXByteBuffer tmp = new GXByteBuffer();
            value = Convert.ToInt32(arr[0]) * 40;
            value += Convert.ToInt32(arr[1]);
            tmp.SetUInt8((byte) value);
            for (int pos = 2; pos != arr.Length; ++pos)
            {
                value = Convert.ToInt32(arr[pos]);
                if (value < 0x80)
                {
                    tmp.SetUInt8((byte)value);
                }
                else if (value < 0x4000)
                {
                    tmp.SetUInt8((byte)(0x80 | (value >> 7)));
                    tmp.SetUInt8((byte)(value & 0x7F));
                }
                else if (value < 0x200000)
                {
                    tmp.SetUInt8((byte)(0x80 | (value >> 14)));
                    tmp.SetUInt8((byte)(0x80 | (value >> 7)));
                    tmp.SetUInt8((byte)(value & 0x7F));
                }
                else if (value < 0x10000000)
                {
                    tmp.SetUInt8((byte)(0x80 | (value >> 21)));
                    tmp.SetUInt8((byte)(0x80 | (value >> 14)));
                    tmp.SetUInt8((byte)(0x80 | (value >> 7)));
                    tmp.SetUInt8((byte)(value & 0x7F));
                }
                else if (value < 0x800000000L)
                {
                    tmp.SetUInt8((byte)(0x80 | (value >> 49)));
                    tmp.SetUInt8((byte)(0x80 | (value >> 42)));
                    tmp.SetUInt8((byte)(0x80 | (value >> 35)));
                    tmp.SetUInt8((byte)(0x80 | (value >> 28)));
                    tmp.SetUInt8((byte)(0x80 | (value >> 21)));
                    tmp.SetUInt8((byte)(0x80 | (value >> 14)));
                    tmp.SetUInt8((byte)(0x80 | (value >> 7)));
                    tmp.SetUInt8((byte)(value & 0x7F));
                }
                else
                {
                    throw new System.ArgumentException("Invalid OID.");
                }
            }
            return tmp.Array();
        }

        /// <summary>
        /// Returns a textual representation of this value.
        /// </summary>
        /// <returns>The formatted value.</returns>
        public override sealed string ToString()
        {
            return ObjectIdentifier;
        }

        /// <summary>Gets the ASN.1 DER content bytes of the object identifier.</summary>
        public byte[] Encoded
        {
            get
            {
                return OidStringtoBytes(ObjectIdentifier);
            }
        }

        /// <summary>
        /// Gets the recognized description of the object identifier.
        /// </summary>
        public string Description
        {
            get
            {
                object tmp = X509NameConverter.FromString(ObjectIdentifier);
                if ((X509Name) tmp != X509Name.None)
                {
                    return X509NameConverter.GetString((X509Name) tmp);
                }
                tmp = HashAlgorithmConverter.FromString(ObjectIdentifier);
                if ((HashAlgorithm) tmp != HashAlgorithm.None)
                {
                    return HashAlgorithmConverter.GetString((HashAlgorithm)tmp);
                }
                tmp = X9ObjectIdentifierConverter.FromString(ObjectIdentifier);
                if ((X9ObjectIdentifier)tmp != X9ObjectIdentifier.None)
                {
                    return X9ObjectIdentifierConverter.GetString((X9ObjectIdentifier)tmp);
                }
                tmp = PkcsObjectIdentifierConverter.FromString(ObjectIdentifier);
                if ((PkcsObjectIdentifier) tmp != PkcsObjectIdentifier.None)
                {
                    return PkcsObjectIdentifierConverter.GetString((PkcsObjectIdentifier) tmp);
                }
                tmp = X509CertificateTypeConverter.FromString(ObjectIdentifier);
                if ((X509CertificateType) tmp != X509CertificateType.None)
                {
                    return X509CertificateTypeConverter.GetString((X509CertificateType)tmp);
                }
                return null;
            }
        }
    }

}