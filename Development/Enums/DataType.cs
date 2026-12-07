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

namespace Gurux.DLMS.Enums
{
    /// <summary>
    /// Identifies an A-XDR data type used to encode COSEM attribute values, script parameters and compact-data type descriptions. The type does not define the meaning of an application-specific enum value.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum DataType : byte
    {
        /// <summary>
        /// Encodes an ordered array of data elements.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 1 (0x01).
        /// </remarks>
        Array = 1,
        /// <summary>
        /// Encodes a binary-coded decimal value.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 13 (0x0D).
        /// </remarks>
        Bcd = 13,
        /// <summary>
        /// Encodes a sequence of bits with an explicit bit length.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 4 (0x04).
        /// </remarks>
        BitString = 4,
        /// <summary>
        /// Encodes a true or false value.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 3 (0x03).
        /// </remarks>
        Boolean = 3,
        /// <summary>
        /// Encodes repeated data using a shared type description.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 19 (0x13).
        /// </remarks>
        CompactArray = 0x13,
        /// <summary>
        /// Encodes a COSEM date, without time-of-day, deviation or clock-status fields.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 26 (0x1A).
        /// </remarks>
        Date = 0x1a,

        /// <summary>
        /// Encodes a COSEM date-time with date, time, deviation and clock-status fields.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 25 (0x19).
        /// </remarks>
        DateTime = 0x19,

        /// <summary>
        /// Encodes an unsigned one-octet enumeration code; the attribute definition supplies the code meanings.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 22 (0x16).
        /// </remarks>
        Enum = 0x16,

        /// <summary>
        /// Encodes a 32-bit floating-point number.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 23 (0x17).
        /// </remarks>
        Float32 = 0x17,
        /// <summary>
        /// Encodes a 64-bit floating-point number.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 24 (0x18).
        /// </remarks>
        Float64 = 0x18,
        /// <summary>
        /// Encodes a 16-bit signed integer.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 16 (0x10).
        /// </remarks>
        Int16 = 0x10,
        /// <summary>
        /// Encodes a 32-bit signed integer.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 5 (0x05).
        /// </remarks>
        Int32 = 5,
        /// <summary>
        /// Encodes a 64-bit signed integer.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 20 (0x14).
        /// </remarks>
        Int64 = 20,
        /// <summary>
        /// Encodes a 8-bit signed integer.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 15 (0x0F).
        /// </remarks>
        Int8 = 15,
        /// <summary>
        /// Encodes null-data, with no associated value payload.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 0 (0x00).
        /// </remarks>
        None = 0,
        /// <summary>
        /// Encodes an uninterpreted sequence of octets; an attribute may define a more specific representation within it.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 9 (0x09).
        /// </remarks>
        OctetString = 9,
        /// <summary>
        /// Encodes a visible character string.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 10 (0x0A).
        /// </remarks>
        String = 10,
        /// <summary>
        /// Encodes a UTF-8 character string.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 12 (0x0C).
        /// </remarks>
        StringUTF8 = 12,
        /// <summary>
        /// Encodes a structure with ordered fields.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 2 (0x02).
        /// </remarks>
        Structure = 2,
        /// <summary>
        /// Encodes a COSEM time-of-day without date, deviation or clock-status fields.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 27 (0x1B).
        /// </remarks>
        Time = 0x1b,
        /// <summary>
        /// Encodes a 8-bit signed delta value relative to its reference value.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 28 (0x1C).
        /// </remarks>
        DeltaInt8 = 28,
        /// <summary>
        /// Encodes a 16-bit signed delta value relative to its reference value.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 29 (0x1D).
        /// </remarks>
        DeltaInt16 = 29,
        /// <summary>
        /// Encodes a 32-bit signed delta value relative to its reference value.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 30 (0x1E).
        /// </remarks>
        DeltaInt32 = 30,

        /// <summary>
        /// Encodes a 8-bit unsigned delta value relative to its reference value.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 31 (0x1F).
        /// </remarks>
        DeltaUInt8 = 31,
        /// <summary>
        /// Encodes a 16-bit unsigned delta value relative to its reference value.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 32 (0x20).
        /// </remarks>
        DeltaUInt16 = 32,
        /// <summary>
        /// Encodes a 32-bit unsigned delta value relative to its reference value.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 33 (0x21).
        /// </remarks>
        DeltaUInt32 = 33,
        /// <summary>
        /// Encodes a 16-bit unsigned integer.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 18 (0x12).
        /// </remarks>
        UInt16 = 0x12,
        /// <summary>
        /// Encodes a 32-bit unsigned integer.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 6 (0x06).
        /// </remarks>
        UInt32 = 6,
        /// <summary>
        /// Encodes a 64-bit unsigned integer.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 21 (0x15).
        /// </remarks>
        UInt64 = 0x15,
        /// <summary>
        /// Encodes a 8-bit unsigned integer.
        /// </summary>
        /// <remarks>
        /// COSEM data-type tag: 17 (0x11).
        /// </remarks>
        UInt8 = 0x11
    }
}