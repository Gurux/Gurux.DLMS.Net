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
using System.Numerics;


namespace Gurux.DLMS.ASN
{
    /// <summary>
    /// Stores an ASN.1 INTEGER as big-endian bytes and provides numeric conversions.
    /// </summary>
    public class GXAsn1Integer
    {
        /// <summary>
        /// Gets the big-endian bytes representing the integer value.
        /// </summary>
        public byte[] Value
        {
            get;
            private set;
        }

        /// <summary>
        /// Initializes an ASN.1 integer with no encoded value assigned.
        /// </summary>
        public GXAsn1Integer()
        {

        }

        /// <summary>
        /// Initializes an ASN.1 integer using the supplied big-endian byte array.
        /// </summary>
        /// <param name="data">Integer. </param>
        public GXAsn1Integer(byte[] data)
        {
            if (data == null)
            {
                throw new ArgumentException("data");
            }
            Value = data;
        }

        /// <summary>
        /// Initializes an ASN.1 integer from a signed arbitrary-precision value.
        /// </summary>
        /// <param name="data">Integer. </param>
        public GXAsn1Integer(BigInteger data)
        {
            Value = data.ToByteArray();
            Array.Reverse(Value);
        }

        /// <summary>
        /// Copies the selected byte range into the stored big-endian integer value.
        /// </summary>
        ///  <param name="data">Data.</param>
        ///  <param name="index">Index.</param>
        ///  <param name="count">Count.</param>
        public GXAsn1Integer(byte[] data, int index, int count)
        {
            if (data == null || data.Length < index + count)
            {
                throw new System.ArgumentException("data");
            }
            Value = new byte[count];
            Array.Copy(data, index, Value, 0, count);
        }

        /// <summary>
        /// Parses an unsigned decimal integer and stores it in eight big-endian bytes.
        /// </summary>
        /// <param name="data">Integer. </param>
        public GXAsn1Integer(string data)
        {
            if (data == null)
            {
                throw new System.ArgumentException("data");
            }
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt64(UInt64.Parse(data));
            Value = bb.Array();
        }

        /// <summary>
        /// Stores an unsigned 64-bit integer in eight big-endian bytes.
        /// </summary>
        /// <param name="data">Integer. </param>
        public GXAsn1Integer(UInt64 data)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt64(data);
            Value = bb.Array();
        }

        /// <summary>Returns the stored integer as a big integer.</summary>
        /// <returns>
        /// The signed integer represented by the stored bytes.
        /// </returns>
        public BigInteger ToBigInteger()
        {
            byte[] tmp = (byte[])Value.Clone();
            Array.Reverse(tmp);
            return new BigInteger(tmp);
        }

        /// <summary>Reads the stored value as a signed 8-bit integer.</summary>
        /// <returns>
        /// Get integer value as int.
        /// </returns>
        public sbyte ToByte()
        {
            GXByteBuffer bb = new GXByteBuffer(Value);
            return bb.GetInt8();
        }

        /// <summary>Reads the stored value as a signed 16-bit integer.</summary>
        /// <returns>
        /// The signed value read from the first two stored bytes.
        /// </returns>
        public short ToShort()
        {
            GXByteBuffer bb = new GXByteBuffer(Value);
            return bb.GetInt16();
        }

        /// <summary>Reads the stored value as a signed 32-bit integer.</summary>
        /// <returns>
        /// Get integer value as int.
        /// </returns>
        public int ToInt()
        {
            GXByteBuffer bb = new GXByteBuffer(Value);
            return bb.GetInt32();
        }

        /// <summary>Reads the stored value as a signed 64-bit integer.</summary>
        /// <returns>
        /// The signed value read from the first eight stored bytes.
        /// </returns>
        public long ToLong()
        {
            GXByteBuffer bb = new GXByteBuffer(Value);
            return bb.GetInt64();
        }

        /// <summary>
        /// Returns a textual representation of this value.
        /// </summary>
        /// <returns>The formatted value.</returns>
        public override sealed string ToString()
        {
            string str;
            switch (Value.Length)
            {
                case 1:
                    str = Convert.ToString(ToByte());
                    break;
                case 2:
                    str = Convert.ToString(ToShort());
                    break;
                case 4:
                    str = Convert.ToString(ToInt());
                    break;
                case 8:
                    str = Convert.ToString(ToLong());
                    break;
                default:
                    GXByteBuffer bb = new GXByteBuffer();
                    bb.Set(Value);
                    str = bb.GetUInt64().ToString();
                    break;
            }
            return str;
        }
    }
}