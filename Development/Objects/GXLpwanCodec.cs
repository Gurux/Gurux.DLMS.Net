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
using System.Collections.Generic;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>Preserves normative nested DLMS types when encoding LPWAN structures and XML state.</summary>
    internal static class GXLpwanCodec
    {

        /// <summary>Recognizes the integer-zero parameter required by local reset actions without throwing on malformed input.</summary>
        /// <param name="value">The decoded action parameter.</param>
        /// <returns>True when the parameter is an integer representation of zero.</returns>
        internal static bool IsResetParameter(object value)
        {
            return (value is sbyte || value is byte || value is short || value is ushort || value is int) && Convert.ToInt32(value) == 0;
        }

        /// <summary>Checks the octet-string or visible-string alternatives permitted for modem version identifiers.</summary>
        /// <param name="value">The modem version identifier.</param>
        /// <returns>The identifier with its selected wire alternative unchanged.</returns>
        /// <exception cref="ArgumentException">The value is neither an octet string nor a visible string.</exception>
        internal static object VersionValue(object value)
        {
            if (value is not byte[] && value is not string)
            {
                throw new ArgumentException(Properties.Resources.CosemLpwanInvalidStructure);
            }
            return value;
        }

        /// <summary>Checks the exact number of fields in a decoded COSEM structure.</summary>
        /// <param name="value">The decoded structure.</param>
        /// <param name="count">The normative field count.</param>
        /// <returns>The indexed structure fields.</returns>
        /// <exception cref="ArgumentException">The value is not a structure with the required fields.</exception>
        internal static IList<object> Fields(object value, int count)
        {
            if (value is not IList<object> fields || fields.Count != count)
            {
                throw new ArgumentException(Properties.Resources.CosemLpwanInvalidStructure);
            }
            return fields;
        }

        /// <summary>Encodes a typed collection as a DLMS array.</summary>
        /// <typeparam name="T">The public item model type.</typeparam>
        /// <param name="items">The ordered model items.</param>
        /// <param name="convert">Converts each item into its native wire structure.</param>
        /// <returns>The typed DLMS array.</returns>
        internal static GXArray Array<T>(IEnumerable<T> items, Func<T, object> convert)
        {
            GXArray result = [];
            if (items != null)
            {
                foreach (T item in items)
                {
                    result.Add(convert(item));
                }
            }
            return result;
        }

        /// <summary>Decodes each array element using its typed model converter.</summary>
        /// <typeparam name="T">The public item model type.</typeparam>
        /// <param name="value">The decoded DLMS array.</param>
        /// <param name="convert">Converts each decoded structure.</param>
        /// <returns>The ordered model items.</returns>
        /// <exception cref="ArgumentException">The value is not an array.</exception>
        internal static List<T> List<T>(object value, Func<object, T> convert)
        {
            IEnumerable<object> items = value as IEnumerable<object> ?? throw new ArgumentException(Properties.Resources.CosemLpwanInvalidStructure);
            List<T> result = [];
            foreach (object item in items)
            {
                result.Add(convert(item));
            }
            return result;
        }

        /// <summary>Converts an incoming bit-string without losing its bit length.</summary>
        /// <param name="value">The bit-string or its textual bit representation.</param>
        /// <returns>The typed bit-string.</returns>
        internal static GXBitString BitString(object value)
        {
            return value as GXBitString ?? new GXBitString(Convert.ToString(value));
        }

        /// <summary>Converts date-time values returned by the DLMS decoder.</summary>
        /// <param name="value">The decoded date-time or twelve-octet date-time value.</param>
        /// <returns>The COSEM date-time including skipped components.</returns>
        internal static GXDateTime DateTime(object value)
        {
            if (value is byte[] bytes)
            {
                return (GXDateTime)GXDLMSClient.ChangeType(bytes, DataType.DateTime, false);
            }
            return (GXDateTime)value;
        }

        /// <summary>Encodes a complete AXDR value using the requested top-level type.</summary>
        /// <param name="settings">The optional DLMS context.</param>
        /// <param name="type">The normative top-level data type.</param>
        /// <param name="value">The typed value to encode.</param>
        /// <returns>The complete AXDR value.</returns>
        internal static byte[] Encode(GXDLMSSettings settings, DataType type, object value)
        {
            GXByteBuffer data = new();
            WriteValue(settings, data, type, value);
            return data.Array();
        }

        /// <summary>Encodes nested structures while preserving the exact bit count of nonaligned bit strings.</summary>
        /// <param name="settings">The optional DLMS context.</param>
        /// <param name="data">The destination byte buffer.</param>
        /// <param name="type">The wire data type.</param>
        /// <param name="value">The value whose nested types are preserved.</param>
        private static void WriteValue(GXDLMSSettings settings, GXByteBuffer data, DataType type, object value)
        {
            if (value is GXSchcTargetValue target)
            {
                type = target.Type;
                value = target.Value;
            }
            if (type == DataType.CompactArray)
            {
                if (value is not byte[] encoded || encoded.Length < 3 || encoded[0] != (byte)DataType.CompactArray)
                {
                    throw new ArgumentException(Properties.Resources.CosemLpwanInvalidStructure);
                }
                GXByteBuffer check = new(encoded);
                ReadValue(check);
                if (check.Position != check.Size)
                {
                    throw new ArgumentException(Properties.Resources.CosemLpwanInvalidStructure);
                }
                data.Set(encoded);
                return;
            }
            if (type == DataType.Array || type == DataType.Structure)
            {
                IList<object> fields = value as IList<object> ?? throw new ArgumentException(Properties.Resources.CosemLpwanInvalidStructure);
                data.SetUInt8((byte)type);
                GXCommon.SetObjectCount(fields.Count, data);
                foreach (object field in fields)
                {
                    WriteValue(settings, data, field is not GXSchcTargetValue choice ? GXDLMSConverter.GetDLMSDataType(field) : choice.Type, field);
                }
            }
            else
            {
                if (type == DataType.BitString && value is GXBitString bits)
                {
                    value = bits.ToString();
                }
                GXCommon.SetData(settings, data, type, value);
            }
        }

        /// <summary>Saves SCHC compression rules as canonical AXDR to preserve arbitrary nested target CHOICE tags.</summary>
        /// <param name="writer">The XML destination.</param>
        /// <param name="name">The attribute element name.</param>
        /// <param name="value">The compression rule array containing arbitrary target values.</param>
        internal static void WriteChoiceXml(GXXmlWriter writer, string name, object value)
        {
            writer.WriteElementString(name, GXCommon.ToHex(Encode(null, DataType.Array, value), false));
        }

        /// <summary>Restores SCHC compression rules with every nested target CHOICE type intact.</summary>
        /// <param name="reader">The XML source.</param>
        /// <param name="name">The attribute element name.</param>
        /// <returns>The rule array preserving array, structure, UTF-8, BCD and compact-array choices.</returns>
        internal static object ReadChoiceXml(GXXmlReader reader, string name)
        {
            GXByteBuffer data = new(GXCommon.HexToBytes(reader.ReadElementContentAsString(name)));
            object value = ReadValue(data);
            if (data.Position != data.Size)
            {
                throw new ArgumentException(Properties.Resources.CosemLpwanInvalidStructure);
            }
            return value;
        }

        /// <summary>Decodes AXDR while retaining explicit UTF-8, BCD and compact-array choices.</summary>
        /// <param name="data">The encoded value positioned at its type tag.</param>
        /// <returns>The native value, or an explicit wrapper for wire types that share a CLR representation.</returns>
        /// <exception cref="ArgumentException">The encoded value is incomplete.</exception>
        private static object ReadValue(GXByteBuffer data)
        {
            int start = data.Position;
            DataType type = (DataType)data.GetUInt8();
            if (type == DataType.Array || type == DataType.Structure)
            {
                int count = GXCommon.GetObjectCount(data);
                object collection = type == DataType.Array ? new GXArray() : new GXStructure();
                IList<object> items = (IList<object>)collection;
                for (int pos = 0; pos < count; ++pos)
                {
                    items.Add(ReadValue(data));
                }
                return items;
            }
            data.Position = start;
            GXDataInfo info = new();
            object value = GXCommon.GetData(null, data, info);
            if (!info.Complete)
            {
                throw new ArgumentException(Properties.Resources.CosemLpwanInvalidStructure);
            }
            if (type == DataType.StringUTF8 || type == DataType.Bcd)
            {
                return new GXSchcTargetValue { Type = type, Value = value };
            }
            if (type == DataType.CompactArray)
            {
                return new GXSchcTargetValue { Type = type, Value = data.SubArray(start, data.Position - start) };
            }
            return value;
        }
    }
}
