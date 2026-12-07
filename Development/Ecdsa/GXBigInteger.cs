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

namespace Gurux.DLMS.Ecdsa
{
    /// <summary>
    /// Big integer is used to save big integer values for ECDSA.
    /// https://en.wikipedia.org/wiki/Arbitrary-precision_arithmetic
    /// </summary>
    public class GXBigInteger
    {
        /// <summary>
        /// List of values. Least Significated is in the first item.
        /// </summary>
        private UInt32[] Data = new UInt32[48];

        /// <summary>
        /// Gets or sets the number of used 32-bit words in the data buffer.
        /// </summary>
        internal UInt16 Count
        {
            get;
            set;
        }

        /// <summary>
        /// Gets whether the stored value is negative.
        /// </summary>
        public bool IsNegative
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets whether the stored magnitude is zero.
        /// </summary>
        public bool IsZero
        {
            get
            {
                return Count == 0 || (Count == 1 && Data[0] == 0);
            }
        }

        /// <summary>
        /// Gets whether at least one word is stored and its least significant bit is zero.
        /// </summary>
        public bool IsEven
        {
            get
            {
                return Count != 0 && Data[0] % 2 == 0;
            }
        }

        /// <summary>
        /// Gets whether the stored magnitude is one.
        /// </summary>
        public bool IsOne
        {
            get
            {
                return Count == 1 && Data[0] == 1;
            }
        }

        /// <summary>
        /// Initializes an empty integer with a zero magnitude.
        /// </summary>
        public GXBigInteger()
        {
        }

        /// <summary>
        /// Gets the number of significant bits in the stored magnitude.
        /// </summary>
        public UInt16 UsedBits
        {
            get
            {
                UInt16 count = (UInt16)(32 * Count);
                if (Count != 0)
                {
                    UInt32 tmp = Data[Count - 1];
                    UInt32 mask = 0x80000000;
                    while ((tmp & mask) == 0)
                    {
                        mask >>= 1;
                        --count;
                    }
                }
                return count;
            }
        }

        /// <summary>
        /// This method checks if the bit is set.
        /// </summary>
        /// <param name="index">Bit index.</param>
        /// <returns>True if the specified bit is set; otherwise, false.</returns>
        public bool IsBitSet(UInt16 index)
        {
            UInt16 pos = (UInt16)(index / 32);
            if (index > 32)
            {
                index -= (UInt16)(32 * index);
            }
            UInt32 tmp = Data[pos];
            return (tmp & (1 << index)) != 0;
        }

        /// <summary>Appends one word to the internal unsigned word representation.</summary>
        private void Append(UInt32 value)
        {
            Data[Count] = value;
            ++Count;
        }

        /// <summary>Appends words to the internal unsigned word representation.</summary>
        private void Append(UInt32[] value)
        {
            Array.Copy(value, 0, Data, Count, value.Length);
            Count += (UInt16)value.Length;
        }


        /// <summary>
        /// Get values from byte buffer.
        /// </summary>
        /// <param name="value">The input value.</param>
        private void FromByteBuffer(GXByteBuffer value)
        {
            for (int pos = value.Size - 4; pos > -1; pos = pos - 4)
            {
                Append(value.GetUInt32(pos));
            }
            switch (value.Size % 4)
            {
                case 1:
                    Append(value.GetUInt8());
                    break;
                case 2:
                    Append(value.GetUInt16());
                    break;
                case 3:
                    // Data.Add(value.GetUInt24());
                    break;
                default:
                    break;
            }
        }

        /// <summary>
        /// Initializes an empty integer with a zero magnitude.
        /// </summary>
        /// <param name="value">Big integer value in MSB.</param>
        public GXBigInteger(string value)
        {
            IsNegative = value.StartsWith("-");
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetHexString(value);
            FromByteBuffer(bb);
        }

        /// <summary>
        /// Initializes an integer from the supplied value.
        /// </summary>
        /// <param name="value">The input value.</param>
        public GXBigInteger(UInt64 value) : this()
        {
            Append((UInt32)value);
            value >>= 32;
            Append((UInt32)value);
        }

        /// <summary>
        /// Initializes an integer from the supplied value.
        /// </summary>
        /// <param name="value">The input value.</param>
        public GXBigInteger(UInt32 value) : this()
        {
            Append(value);
        }

        /// <summary>
        /// Initializes an integer from the supplied value.
        /// </summary>
        /// <param name="value">The input value.</param>
        public GXBigInteger(int value) : this()
        {
            Append((UInt32)value);
        }

        /// <summary>
        /// Constructor value.
        /// </summary>
        /// <param name="values">Data in MSB format.</param>
        public GXBigInteger(UInt32[] values)
        {
            Append(values);
            Array.Reverse(Data, 0, values.Length);
        }

        /// <summary>
        /// Constructor value.
        /// </summary>
        /// <param name="value">Byte array Data in MSB format.</param>
        public GXBigInteger(byte[] value)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.Set(value);
            FromByteBuffer(bb);
        }

        /// <summary>
        /// Constructor value.
        /// </summary>
        /// <param name="value">Byte array Data in MSB format.</param>
        public GXBigInteger(GXByteBuffer value)
        {
            FromByteBuffer(value);
        }

        /// <summary>
        /// Initializes an integer from the supplied value.
        /// </summary>
        /// <param name="value">The input value.</param>
        public GXBigInteger(GXBigInteger value)
        {
            Append(value.Data);
            Count = value.Count;
            IsNegative = value.IsNegative;
        }

        /// <summary>
        /// Convert value to byte array.
        /// </summary>
        /// <returns>The integer bytes in most-significant-byte-first order.</returns>
        public byte[] ToArray()
        {
            return ToArray(true);
        }

        /// <summary>
        /// Convert value to byte array.
        /// </summary>
        /// <returns>The big-endian magnitude bytes.</returns>
        /// <param name="removeLeadingZeroes">Whether to omit leading zero bytes from the result.</param>
        internal byte[] ToArray(bool removeLeadingZeroes)
        {
            int pos;
            UInt32 value;
            GXByteBuffer bb = new GXByteBuffer();
            int zeroIndex = -1;
            for (pos = 0; pos != Count; ++pos)
            {
                value = Data[pos];
                if (value == 0)
                {
                    zeroIndex = pos;
                }
                else
                {
                    zeroIndex = -1;
                }
                bb.SetUInt32(value);
                Array.Reverse(bb.Data, 4 * pos, 4);
            }
            //Remove leading zeroes.
            if (removeLeadingZeroes && zeroIndex != -1)
            {
                bb.Size = zeroIndex * 4;
            }
            Array.Reverse(bb.Data, 0, bb.Size);
            return bb.Array();
        }

        /// <summary>
        /// Convert value to byte array.
        /// </summary>
        /// <returns>The integer bytes in most-significant-byte-first order.</returns>
        /// <param name="start">The start.</param>
        /// <param name="count">The number of items to process.</param>
        public byte[] ToArray(int start, int count)
        {
            int pos;
            GXByteBuffer bb = new GXByteBuffer();
            for (pos = start; pos != count; ++pos)
            {
                bb.SetUInt32(Data[pos]);
                Array.Reverse(bb.Data, 4 * pos, 4);
            }
            Array.Reverse(bb.Data, 0, bb.Size);
            return bb.Array();
        }

        /// <summary>
        /// Replaces this integer with its bitwise OR with the supplied integer.
        /// </summary>
        /// <param name="value">The input value.</param>
        public void Or(GXBigInteger value)
        {
            int pos;
            if (Count < value.Count)
            {
                Count = value.Count;
            }
            for (pos = 0; pos < value.Count; ++pos)
            {
                Data[pos] |= value.Data[pos];
            }
        }

        /// <summary>
        /// Adds the supplied integer to this integer.
        /// </summary>
        /// <param name="value">The input value.</param>
        public void Add(GXBigInteger value)
        {
            if (value.IsNegative)
            {
                value.IsNegative = false;
                try
                {
                    Sub(value);
                }
                finally
                {
                    value.IsNegative = true;
                }
            }
            else
            {
                while (Count < value.Count)
                {
                    Append(0);
                }
                UInt64 overflow = 0;
                for (int pos = 0; pos != Count; ++pos)
                {
                    UInt64 tmp = Data[pos];
                    if (pos < value.Count)
                    {
                        tmp += value.Data[pos];
                    }
                    tmp += overflow;
                    Data[pos] = (UInt32)(tmp);
                    overflow = tmp >> 32;
                }
                if (overflow != 0)
                {
                    Append((UInt32)overflow);
                }
            }
        }


        /// <summary>
        /// Subtracts the supplied integer from this integer.
        /// </summary>
        /// <param name="value">The input value.</param>
        public void Sub(GXBigInteger value)
        {
            int c = Compare(value);
            if (c == 0)
            {
                Clear();
            }
            else if (value.IsNegative || c == -1)
            {
                if (!value.IsNegative && !IsNegative)
                {
                    //If biger value is decreased from smaller value.
                    GXBigInteger tmp = new GXBigInteger(value);
                    tmp.Sub(this);
                    Clear();
                    Append(tmp.Data);
                    Count = tmp.Count;
                    IsNegative = true;
                }
                else
                {
                    //If IsNegative value is decreased from the value.
                    bool ret = value.IsNegative;
                    value.IsNegative = false;
                    try
                    {
                        Add(value);
                    }
                    finally
                    {
                        value.IsNegative = ret;
                        IsNegative = !ret;
                    }
                }
            }
            else
            {
                if (!value.IsZero)
                {
                    if (IsZero)
                    {
                        IsNegative = true;
                        Clear();
                        Append(value.Data);
                        Count = value.Count;
                    }
                    else
                    {
                        while (Count < value.Count)
                        {
                            Append(0);
                        }
                        byte borrow = 0;
                        UInt64 tmp;
                        int pos;
                        for (pos = 0; pos != value.Count; ++pos)
                        {
                            tmp = Data[pos];
                            tmp += 0x100000000;
                            tmp -= value.Data[pos];
                            tmp -= borrow;
                            Data[pos] = (UInt32)tmp;
                            borrow = (byte)((tmp < 0x100000000) ? 1 : 0);
                        }
                        if (borrow != 0)
                        {
                            for (; pos != Count; ++pos)
                            {
                                tmp = Data[pos];
                                tmp += 0x100000000;
                                tmp -= borrow;
                                Data[pos] = (UInt32)tmp;
                                borrow = (byte)((tmp < 0x100000000) ? 1 : 0);
                                if (borrow == 0)
                                {
                                    break;
                                }
                            }
                        }
                        //Remove empty last item(s).
                        while (Count != 1 && Data[Count - 1] == 0)
                        {
                            --Count;
                        }
                    }
                }
            }
        }

        /// <summary>Adds a word at the specified array position and propagates the carry.</summary>
        private static void AddValue(UInt32[] list, UInt32 value, int index)
        {
            UInt64 tmp;
            if (index < list.Length)
            {
                tmp = list[index];
                tmp += value;
                list[index] = (UInt32)tmp;
                UInt32 reminer = (UInt32)(tmp >> 32);
                if (reminer > 0)
                {
                    AddValue(list, reminer, index + 1);
                }
            }
            else
            {
                throw new ArgumentOutOfRangeException("Big integer value is too high.");
            }
        }

        /// <summary>
        /// Multiplies this integer by the supplied value.
        /// </summary>
        /// <param name="value">The input value.</param>
        public void Multiply(int value)
        {
            if (value == 0 || IsZero)
            {
                Count = 0;
            }
            else
            {
                UInt32[] ret = new UInt32[1 + 1 + Count];
                UInt32 overflow = 0;
                int index = 0;
                overflow = 0;
                for (int j = 0; j != Count; ++j)
                {
                    UInt64 result = (UInt64)value;
                    result *= Data[j];
                    result += overflow;
                    overflow = (UInt32)(result >> 32);
                    index = j;
                    AddValue(ret, (UInt32)result, index);
                }
                if (overflow > 0)
                {
                    AddValue(ret, overflow, 1 + index);
                }
                index = ret.Length - 1;
                while (index != 0 && ret[index] == 0)
                {
                    --index;
                }
                ++index;
                Array.Copy(ret, Data, index);
                Count = (UInt16)index;
            }
            if (value < 0 && !IsNegative)
            {
                IsNegative = true;
            }
            else if (IsNegative)
            {
                //If both values are negative.
                IsNegative = false;
            }
        }

        /// <summary>
        /// Multiplies this integer by the supplied value.
        /// </summary>
        /// <param name="value">The input value.</param>
        public void Multiply(GXBigInteger value)
        {
            if (value.IsZero || IsZero)
            {
                Count = 0;
            }
            else if (!value.IsOne)
            {
                UInt32[] ret = new UInt32[1 + value.Count + Count];
                UInt32 overflow = 0;
                int index = 0;
                for (int i = 0; i != value.Count; ++i)
                {
                    overflow = 0;
                    for (int j = 0; j != Count; ++j)
                    {
                        UInt64 result = value.Data[i];
                        result *= Data[j];
                        result += overflow;
                        overflow = (UInt32)(result >> 32);
                        index = i + j;
                        AddValue(ret, (UInt32)result, index);
                    }
                    if (overflow > 0)
                    {
                        AddValue(ret, overflow, 1 + index);
                    }
                }
                index = ret.Length - 1;
                while (index != 0 && ret[index] == 0)
                {
                    --index;
                }
                ++index;
                Array.Copy(ret, Data, index);
                Count = (UInt16)index;
            }
            if (value.IsNegative != IsNegative)
            {
                if (!IsNegative)
                {
                    IsNegative = true;
                }
            }
            else if (IsNegative)
            {
                //If both values are IsNegative.
                IsNegative = false;
            }
        }

        /// <summary>
        /// Compares this integer with the supplied integer.
        /// </summary>
        /// <param name="value">The input value.</param>
        /// <returns>A negative value, zero, or a positive value when this integer is less than, equal to, or greater than the other integer.</returns>
        public int Compare(GXBigInteger value)
        {
            int ret = 0;
            if (IsNegative != value.IsNegative)
            {
                //If other value is IsNegative.
                if (IsNegative)
                {
                    ret = -1;
                }
                else
                {
                    ret = 1;
                }
            }
            else if (IsZero && value.IsZero)
            {
                ret = 0;
            }
            else
            {
                int cntA = Count - 1;
                //Skip zero values.
                while (cntA != -1 && Data[cntA] == 0)
                {
                    --cntA;
                }
                int cntB = value.Count - 1;
                //Skip zero values.
                while (cntB != -1 && value.Data[cntB] == 0)
                {
                    --cntB;
                }
                if (cntA > cntB)
                {
                    ret = 1;
                }
                else if (cntA < cntB)
                {
                    ret = -1;
                }
                else
                {
                    do
                    {
                        if (Data[cntA] > value.Data[cntA])
                        {
                            ret = 1;
                            break;
                        }
                        else if (Data[cntA] < value.Data[cntA])
                        {
                            ret = -1;
                            break;
                        }
                        cntA -= 1;
                    }
                    while (cntA != -1);
                }
            }
            return ret;
        }

        /// <summary>
        /// Compare value to integer value.
        /// </summary>
        /// <param name="value">Returns 1 is compared value is bigger, -1 if smaller and 0 if values are equals.</param>
        /// <returns>A negative value, zero, or a positive value according to the comparison.</returns>
        public int Compare(int value)
        {
            if (Count == 0)
            {
                return -1;
            }
            if (Data[0] == value)
            {
                return 0;
            }
            return Data[0] < value ? -1 : 1;
        }

        /// <summary>
        /// Shifts this integer left by the specified number of bits.
        /// </summary>
        /// <param name="amount">The amount.</param>
        public void Lshift(int amount)
        {
            //Move dwords.
            UInt16 dwshift = (UInt16)(amount / (8 * sizeof(UInt32)));
            if (dwshift != 0)
            {
                Array.Copy(Data, 0, Data, dwshift, Count);
                Array.Clear(Data, 0, dwshift);
                Count += dwshift;
                amount -= dwshift * 8 * sizeof(UInt32);
            }
            if (amount != 0)
            {
                UInt32 overflow = 0;
                for (int pos = 0; pos != Count; ++pos)
                {
                    UInt64 tmp = Data[pos];
                    tmp <<= amount;
                    tmp |= overflow;
                    Data[pos] = (UInt32)tmp;
                    overflow = (UInt32)(tmp >> 32);
                }
                if (overflow != 0)
                {
                    Append(overflow);
                }
            }
        }

        /// <summary>
        /// Shifts this integer right by the specified number of bits.
        /// </summary>
        /// <param name="amount">The amount.</param>
        public void Rshift(int amount)
        {
            while (amount > 8 * sizeof(UInt32))
            {
                Rshift(8 * sizeof(UInt32));
                //--m_Count;
                amount -= 8 * sizeof(UInt32);
            }
            if (amount != 0)
            {
                UInt64 overflow = 0;
                UInt32 mask = 0xFFFFFFFF;
                mask = mask >> (32 - amount);
                int cnt = Count - 1;
                for (int pos = cnt; pos != -1; --pos)
                {
                    UInt64 tmp = Data[pos];
                    Data[pos] = (UInt32)((tmp >> amount) | overflow);
                    overflow = (tmp & mask) << (32 - amount);
                }
                //Remove last item if it's empty.
                while (Count != 1 && Data[cnt] == 0)
                {
                    --Count;
                    --cnt;
                }
            }
        }

        /// <summary>
        /// Reset value to Zero.
        /// </summary>
        public void Clear()
        {
            Count = 0;
            IsNegative = false;
        }

        /// <summary>
        /// Raises this integer to the specified power.
        /// </summary>
        /// <param name="exponent">The exponent.</param>
        public void Pow(int exponent)
        {
            if (exponent != 1)
            {
                int pos = 1;
                GXBigInteger tmp = new GXBigInteger(this);
                while (pos <= exponent / 2)
                {
                    Multiply(this);
                    pos <<= 1;
                }
                while (pos < exponent)
                {
                    Multiply(tmp);
                    ++pos;
                }
            }
        }

        /// <summary>
        /// Replaces this integer with the quotient of division by the supplied integer.
        /// </summary>
        /// <param name="value">The input value.</param>
        public void Div(GXBigInteger value)
        {
            GXBigInteger current = new GXBigInteger(1);
            GXBigInteger denom = new GXBigInteger(value);
            GXBigInteger tmp = new GXBigInteger(this);
            bool neq = IsNegative;
            IsNegative = false;
            try
            {
                // while denom < this.
                while (denom.Compare(this) == -1)
                {
                    int bits = UsedBits - denom.UsedBits;
                    if (bits != 0)
                    {
                        current.Lshift(bits);
                        denom.Lshift(bits);
                    }
                    else
                    {
                        current.Lshift(1);
                        denom.Lshift(1);
                    }
                }
                //If overflow.
                if (denom.Compare(this) == 1)
                {
                    if (current.IsOne)
                    {
                        Clear();
                        return;
                    }
                    Clear();
                    current.Rshift(1);
                    denom.Rshift(1);
                    while (!current.IsZero)
                    {
                        int r = tmp.Compare(denom);
                        if (r == 1)
                        {
                            tmp.Sub(denom);
                            Add(current);
                        }
                        else if (r == 0)
                        {
                            Add(current);
                            break;
                        }
                        UInt16 bits = current.UsedBits;
                        current.Rshift(bits);
                        denom.Rshift(bits);
                    }
                    current.Data = Data;
                }
            }
            finally
            {
                IsNegative = neq;
            }
            Data = current.Data;
        }

        /// <summary>
        /// Modulus.
        /// </summary>
        /// <param name="mod">Modulus.</param>
        public void Mod(GXBigInteger mod)
        {
            GXBigInteger current = new GXBigInteger(1);
            GXBigInteger denom = new GXBigInteger(mod);
            bool neq = IsNegative;
            IsNegative = false;
            // while denom < this.
            while (denom.Compare(this) == -1)
            {
                int bits = UsedBits - denom.UsedBits;
                if (bits == 0)
                {
         //           break;
                }
                current.Lshift(1);
                denom.Lshift(1);
            }
            //If overflow.
            if (denom.Compare(this) == 1)
            {
                if (current.IsOne)
                {
                    if (neq)
                    {
                        Sub(mod);
                        IsNegative = false;
                    }
                    return;
                }
                current.Rshift(1);
                denom.Rshift(1);
                while (!current.IsZero)
                {
                    int r = Compare(denom);
                    if (r == 1)
                    {
                        Sub(denom);
                    }
                    else if (r == 0)
                    {
                        break;
                    }
                    current.Rshift(1);
                    denom.Rshift(1);
                }
            }
            else
            {
                Clear();
            }
            if (neq)
            {
                Sub(mod);
                IsNegative = false;
            }
        }

        /// <summary>
        /// Replaces this integer with its multiplicative inverse modulo the supplied integer.
        /// </summary>
        /// <param name="value">The input value.</param>
        public void Inv(GXBigInteger value)
        {
            if (!IsZero)
            {
                GXBigInteger lm = new GXBigInteger(1);
                GXBigInteger hm = new GXBigInteger(0);
                GXBigInteger low = new GXBigInteger(this);
                low.Mod(value);
                GXBigInteger high = new GXBigInteger(value);
                while (!(low.IsZero || low.IsOne))
                {
                    GXBigInteger r = new GXBigInteger(high);
                    r.Div(low);
                    GXBigInteger tmp = new GXBigInteger(lm);
                    tmp.Multiply(r);
                    GXBigInteger nm = new GXBigInteger(hm);
                    nm.Sub(tmp);
                    tmp = new GXBigInteger(low);
                    tmp.Multiply(r);
                    high.Sub(tmp);
                    // lm, low, hm, high = nm, new, lm, low
                    tmp = low;
                    low = new GXBigInteger(high);
                    high = tmp;
                    hm = new GXBigInteger(lm);
                    lm = new GXBigInteger(nm);
                }
                Data = lm.Data;
                IsNegative = lm.IsNegative;
                Mod(value);
            }
        }

        /// <summary>
        /// Returns a textual representation of this value.
        /// </summary>
        /// <returns>The formatted value.</returns>
        public override string ToString()
        {
            string str = null;
            if (IsZero)
            {
                str = "0x00";
            }
            else
            {
                int pos, cnt = 0;
                GXByteBuffer bb = new GXByteBuffer();
                for (pos = Count - 1; pos != -1; --pos)
                {
                    bb.SetUInt32(Data[pos]);
                }
                for (pos = 0; pos != bb.Size; ++pos)
                {
                    if (bb.Data[pos] != 0)
                    {
                        cnt = bb.Size - pos;
                        break;
                    }
                }
                if (IsNegative)
                {
                    str = "-";
                }
                str += "0x";
                str += bb.ToHex(false, pos, cnt);
            }
            return str;
        }
    }
}
