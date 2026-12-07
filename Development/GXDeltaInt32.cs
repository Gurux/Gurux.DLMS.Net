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

namespace Gurux.DLMS
{
    /// <summary>
    /// Preserves the DLMS delta-int32 data type and its signed 32-bit value during encoding and decoding.
    /// </summary>
    public class GXDeltaInt32 : IConvertible
    {
        /// <summary>
        /// Initializes a new instance of <see cref="GXDeltaInt32"/> with default values.
        /// </summary>
        public GXDeltaInt32()
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDeltaInt32" /> class with the specified value.
        /// </summary>
        /// <param name="value">The signed 32-bit delta value to store.</param>
        public GXDeltaInt32(Int32 value)
        {
            Value = value;
        }

        /// <summary>
        /// Gets or sets the signed 32-bit delta value.
        /// </summary>
        public Int32 Value
        {
            get;
            set;
        }

        /// <summary>
        /// Type code lookup is not implemented.
        /// </summary>
        /// <exception cref="NotImplementedException">This operation is not implemented.</exception>
        public TypeCode GetTypeCode()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Conversion to Boolean is not implemented.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <exception cref="NotImplementedException">This operation is not implemented.</exception>
        public bool ToBoolean(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Converts the stored value to an unsigned 8-bit integer.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <returns>The stored value converted to the requested type.</returns>
        /// <exception cref="OverflowException">The stored value is outside the range of the target type.</exception>
        public byte ToByte(IFormatProvider provider)
        {
            return Convert.ToByte(Value);
        }

        /// <summary>
        /// Conversion to character is not implemented.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <exception cref="NotImplementedException">This operation is not implemented.</exception>
        public char ToChar(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Conversion to date and time is not implemented.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <exception cref="NotImplementedException">This operation is not implemented.</exception>
        public DateTime ToDateTime(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Conversion to decimal number is not implemented.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <exception cref="NotImplementedException">This operation is not implemented.</exception>
        public decimal ToDecimal(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Conversion to double-precision number is not implemented.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <exception cref="NotImplementedException">This operation is not implemented.</exception>
        public double ToDouble(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Converts the stored value to an signed 16-bit integer.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <returns>The stored value converted to the requested type.</returns>
        /// <exception cref="OverflowException">The stored value is outside the range of the target type.</exception>
        public short ToInt16(IFormatProvider provider)
        {
            return Convert.ToInt16(Value);
        }

        /// <summary>
        /// Converts the stored value to an signed 32-bit integer.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <returns>The stored value converted to the requested type.</returns>
        public int ToInt32(IFormatProvider provider)
        {
            return Value;
        }

        /// <summary>
        /// Converts the stored value to an signed 64-bit integer.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <returns>The stored value converted to the requested type.</returns>
        public long ToInt64(IFormatProvider provider)
        {
            return Value;
        }

        /// <summary>
        /// Conversion to signed 8-bit integer is not implemented.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <exception cref="NotImplementedException">This operation is not implemented.</exception>
        public sbyte ToSByte(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Conversion to single-precision number is not implemented.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <exception cref="NotImplementedException">This operation is not implemented.</exception>
        public float ToSingle(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Returns the decimal string representation of the stored value.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <returns>Decimal string representation of the stored value.</returns>
        public string ToString(IFormatProvider provider)
        {
            return Value.ToString();
        }

        /// <summary>
        /// Converts the stored value to the specified CLR type.
        /// </summary>
        /// <param name="conversionType">Target CLR type.</param>
        /// <param name="provider">Format provider used by the conversion.</param>
        /// <returns>The stored value converted to the requested type.</returns>
        public object ToType(Type conversionType, IFormatProvider provider)
        {
            return Convert.ChangeType(Value, conversionType, provider);
        }

        /// <summary>
        /// Converts the stored value to an unsigned 16-bit integer.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <returns>The stored value converted to the requested type.</returns>
        /// <exception cref="OverflowException">The stored value is outside the range of the target type.</exception>
        public ushort ToUInt16(IFormatProvider provider)
        {
            return Convert.ToUInt16(Value);
        }

        /// <summary>
        /// Converts the stored value to an unsigned 32-bit integer.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <returns>The stored value converted to the requested type.</returns>
        /// <exception cref="OverflowException">The stored value is outside the range of the target type.</exception>
        public uint ToUInt32(IFormatProvider provider)
        {
            return Convert.ToUInt32(Value);
        }

        /// <summary>
        /// Converts the stored value to an unsigned 64-bit integer.
        /// </summary>
        /// <param name="provider">Not used by this method.</param>
        /// <returns>The stored value converted to the requested type.</returns>
        /// <exception cref="OverflowException">The stored value is outside the range of the target type.</exception>
        public ulong ToUInt64(IFormatProvider provider)
        {
            return Convert.ToUInt64(Value);
        }

        /// <summary>
        /// Returns the decimal string representation of the stored value.
        /// </summary>
        /// <returns>Decimal string representation of the stored value.</returns>
        public override string ToString()
        {
            return Value.ToString();
        }
    }
}
