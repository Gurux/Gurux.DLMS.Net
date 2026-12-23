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

using Gurux.DLMS.Internal;
using System;
using System.Text;

namespace Gurux.DLMS
{
    /// <summary>
    /// Represents a DLMS bit string as packed bytes and a count of unused trailing bits.
    /// </summary>
    public class GXBitString : IConvertible
    {
        /// <summary>Number of extra bits at the end of the string. </summary>
        private int padBits;

        /// <summary>
        /// Gets the number of unused trailing bits in the last byte.
        /// </summary>
        public int PadBits
        {
            get
            {
                return padBits;
            }
            private set
            {
                if (value < 0)
                {
                    throw new ArgumentException(nameof(PadBits));
                }
                padBits = value;
            }
        }

        /// <summary>
        /// Gets the packed bytes containing the bit string, excluding the padding count.
        /// </summary>
        public byte[] Value
        {
            get;
            private set;
        }

        /// <summary>Initializes a bit string without an assigned byte value.</summary>
        public GXBitString()
        {

        }

        /// <summary>Packs a sequence of binary digits into bytes, padding the final byte with trailing zero bits.</summary>
        /// <param name="bitString">The binary digits, with the most significant bit of each byte first.</param>
        public GXBitString(string bitString)
        {
            PadBits = 8 - (bitString.Length % 8);
            if (PadBits == 8)
            {
                PadBits = 0;
            }
            StringBuilder sb = new StringBuilder(bitString);
            AppendZeros(sb, PadBits);
            Value = new byte[sb.Length / 8];
            for (int pos = 0; pos != Value.Length; ++pos)
            {
                Value[pos] = (byte)Convert.ToInt32(sb.ToString().Substring(8 * pos, 8 * (pos + 1) - (8 * pos)), 2);
            }
        }

        /// <summary>Initializes a bit string from packed payload bytes and a separate unused-bit count.</summary>
        /// <param name="value">The payload bytes, excluding a leading padding-count byte; the array is stored by reference.</param>
        /// <param name="padCount">The number of unused low-order bits in the last payload byte.</param>
        public GXBitString(byte[] value, int padCount)
        {
            if (value == null)
            {
                throw new ArgumentException(nameof(value));
            }
            if (PadBits < 0 || PadBits > 7)
            {
                throw new ArgumentException("PadCount must be in the range 0 to 7");
            }
            Value = value;
            PadBits = padCount;
        }

        /// <summary>Initializes a bit string from an ASN.1 BIT STRING content value containing a leading padding-count byte.</summary>
        /// <param name="value">The unused-bit count (0 to 7), followed by the packed payload bytes, which are copied.</param>
        public GXBitString(byte[] value)
        {
            if (value == null)
            {
                throw new ArgumentException(nameof(value));
            }
            PadBits = value[0];
            if (PadBits < 0 || PadBits > 7)
            {
                throw new ArgumentException("PadCount must be in the range 0 to 7");
            }
            Value = new byte[value.Length - 1];
            Array.Copy(value, 1, Value, 0, value.Length - 1);
        }

        /// <summary>Packs an integer into bytes with the bits of each byte reversed for DLMS bit-string order.</summary>
        /// <param name="value">The integer whose low-order bytes are packed first.</param>
        /// <param name="padCount">The packing length parameter; its remainder modulo eight sets the unused trailing-bit count.</param>
        public GXBitString(UInt32 value, byte padCount)
        {
            PadBits = padCount % 8;
            Value = new byte[padCount / 8 + PadBits];
            for (byte pos = 0; pos != Value.Length; ++pos)
            {
                Value[pos] = GXCommon.SwapBits((byte)value);
                value >>= 8;
            }
        }

        /// <summary>
        /// Append zeroes to the buffer.
        /// </summary>
        /// <param name="sb">Buffer where zeros are added.</param>
        /// <param name="count">Amount of zeroes.</param>
        private static void AppendZeros(StringBuilder sb, int count)
        {
            for (int pos = 0; pos != count; ++pos)
            {
                sb.Append('0');
            }
        }

        /// <summary>
        /// Gets the number of meaningful bits, excluding unused trailing bits.
        /// </summary>
        public int Length
        {
            get
            {
                if (Value == null)
                {
                    return 0;
                }
                return (8 * Value.Length) - PadBits;
            }
        }

        /// <summary>Formats the meaningful bits as binary digits, excluding unused trailing bits.</summary>
        /// <returns>The binary digits, or an empty string when no value is assigned.</returns>
        public override sealed string ToString()
        {
            if (Value == null)
            {
                return "";
            }
            return ToString(false);
        }

        /// <summary>Formats the meaningful bits, optionally prefixed by their count.</summary>
        /// <param name="showBits">Whether to prefix the binary digits with their bit count.</param>
        /// <returns>The formatted binary digits, or an empty string when no value is assigned.</returns>
        public string ToString(bool showBits)
        {
            if (Value == null)
            {
                return "";
            }
            StringBuilder sb = new StringBuilder(8 * Value.Length);
            foreach (byte it in Value)
            {
                GXCommon.ToBitString(sb, it, 8);
            }
            sb.Length = sb.Length - PadBits;
            if (showBits)
            {
                sb.Insert(0, (8 * Value.Length) - PadBits + " bit ");
            }
            return sb.ToString();
        }

        /// <summary>Interprets the bit string as a 32-bit integer, reversing bits in each byte and placing the first byte in the lowest eight bits.</summary>
        /// <returns>Integer represented by the bit string.</returns>
        public int ToInteger()
        {
            UInt32 ret = 0;
            if (Value != null)
            {
                UInt16 bytePos = 0;
                foreach (byte it in Value)
                {
                    ret |= (UInt32)(GXCommon.SwapBits(it) << bytePos);
                    bytePos += 8;
                }
            }
            return (int)ret;
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        TypeCode IConvertible.GetTypeCode()
        {
            throw new NotImplementedException();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        bool IConvertible.ToBoolean(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        char IConvertible.ToChar(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        sbyte IConvertible.ToSByte(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>Converts the 32-bit bit-string integer to the requested numeric type.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The result of casting the value returned by <see cref="ToInteger"/>.</returns>
        byte IConvertible.ToByte(IFormatProvider provider)
        {
            return (byte)ToInteger();
        }

        /// <summary>Converts the 32-bit bit-string integer to the requested numeric type.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The result of casting the value returned by <see cref="ToInteger"/>.</returns>
        short IConvertible.ToInt16(IFormatProvider provider)
        {
            return (Int16)ToInteger();
        }

        /// <summary>Converts the 32-bit bit-string integer to the requested numeric type.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The result of casting the value returned by <see cref="ToInteger"/>.</returns>
        ushort IConvertible.ToUInt16(IFormatProvider provider)
        {
            return (UInt16)ToInteger();
        }

        /// <summary>Converts the 32-bit bit-string integer to the requested numeric type.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The result of casting the value returned by <see cref="ToInteger"/>.</returns>
        int IConvertible.ToInt32(IFormatProvider provider)
        {
            return (Int32)ToInteger();
        }

        /// <summary>Converts the 32-bit bit-string integer to the requested numeric type.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The result of casting the value returned by <see cref="ToInteger"/>.</returns>
        uint IConvertible.ToUInt32(IFormatProvider provider)
        {
            return (UInt32)ToInteger();
        }

        /// <summary>Converts the 32-bit bit-string integer to the requested numeric type.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The result of casting the value returned by <see cref="ToInteger"/>.</returns>
        long IConvertible.ToInt64(IFormatProvider provider)
        {
            return (Int64)ToInteger();
        }

        /// <summary>Converts the 32-bit bit-string integer to the requested numeric type.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The result of casting the value returned by <see cref="ToInteger"/>.</returns>
        ulong IConvertible.ToUInt64(IFormatProvider provider)
        {
            return (UInt64)ToInteger();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        float IConvertible.ToSingle(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        double IConvertible.ToDouble(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        decimal IConvertible.ToDecimal(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        DateTime IConvertible.ToDateTime(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>Formats the meaningful bits as binary digits.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The binary digits without a bit-count prefix.</returns>
        string IConvertible.ToString(IFormatProvider provider)
        {
            return ToString();
        }
        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="conversionType">The requested target type; this argument is not used.</param>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        object IConvertible.ToType(Type conversionType, IFormatProvider provider)
        {
            throw new NotImplementedException();
        }
    }
}