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
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>Counts SCHC packets, fragments and acknowledgement frames for COSEM class 127.</summary>
    /// <remarks>Initializes an instance with logical and short names.</remarks>
    /// <param name="ln">The six-component OBIS logical name.</param>
    /// <param name="sn">The short-name base address.</param>
    public class GXDLMSSchcLpwanDiagnostic(string ln, ushort sn) : GXDLMSObject(ObjectType.SchcLpwanDiagnostic, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSSchcLpwanDiagnostic() : this("0.0.25.13.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">The six-component OBIS logical name.</param>
        public GXDLMSSchcLpwanDiagnostic(string ln) : this(ln, 0)
        {
        }

        /// <summary>Gets or sets the number of nonfragmented SCHC packets transmitted by the device.</summary>
        [XmlIgnore]
        public uint PacketsTxCounter { get; set; }

        /// <summary>Gets or sets the number of nonfragmented SCHC packets received by the device.</summary>
        [XmlIgnore]
        public uint PacketsRxCounter { get; set; }

        /// <summary>Gets or sets the number of SCHC fragments transmitted by the device.</summary>
        [XmlIgnore]
        public uint FragmentsTxCounter { get; set; }

        /// <summary>Gets or sets the number of SCHC fragments received by the device.</summary>
        [XmlIgnore]
        public uint FragmentsRxCounter { get; set; }

        /// <summary>Gets or sets the number of SCHC acknowledgement frames transmitted by the device.</summary>
        [XmlIgnore]
        public uint AckTxCounter { get; set; }

        /// <summary>Gets or sets the number of SCHC acknowledgement frames received by the device.</summary>
        [XmlIgnore]
        public uint AckRxCounter { get; set; }

        /// <summary>Returns the logical name followed by typed attribute values in COSEM order.</summary>
        /// <returns>The current attribute values.</returns>
        public override object[] GetValues()
        {
            return [LogicalName, PacketsTxCounter, PacketsRxCounter, FragmentsTxCounter, FragmentsRxCounter, AckTxCounter, AckRxCounter];
        }

        /// <summary>Builds a request to reset the diagnostic attributes defined by this interface.</summary>
        /// <param name="client">The client used to encode the action request.</param>
        /// <returns>The request frames that the caller sends to the device.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0, DataType.Int8);
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> result = [];
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                result.Add(1);
            }
            for (int index = 2; index <= 7; ++index)
            {
                if (all || CanRead(index))
                {
                    result.Add(index);
                }
            }
            return [.. result];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemPacketsTxCounter, Properties.Resources.CosemPacketsRxCounter, Properties.Resources.CosemFragmentsTxCounter, Properties.Resources.CosemFragmentsRxCounter, Properties.Resources.CosemAckTxCounter, Properties.Resources.CosemAckRxCounter];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [Properties.Resources.ResetLabel];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 7;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
        }

        /// <inheritdoc/>
        public override DataType GetDataType(int index)
        {
            return index switch
            {
                1 => DataType.OctetString,
                2 => DataType.UInt32,
                3 => DataType.UInt32,
                4 => DataType.UInt32,
                5 => DataType.UInt32,
                6 => DataType.UInt32,
                7 => DataType.UInt32,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex),
            };
        }

        /// <summary>Gets the native AXDR value before complex values are encoded.</summary>
        /// <param name="index">The one-based COSEM attribute index.</param>
        /// <returns>The value with nested structure and enumeration types preserved.</returns>
        private object GetNativeValue(int index)
        {
            return index switch
            {
                1 => GXCommon.LogicalNameToBytes(LogicalName),
                2 => PacketsTxCounter,
                3 => PacketsRxCounter,
                4 => FragmentsTxCounter,
                5 => FragmentsRxCounter,
                6 => AckTxCounter,
                7 => AckRxCounter,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex),
            };
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > 7)
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
            object value = GetNativeValue(e.Index);
            DataType type = GetDataType(e.Index);
            if (type == DataType.Array || type == DataType.Structure || e.Index == 0)
            {
                e.ByteArray = true;
                return GXLpwanCodec.Encode(settings, type, value);
            }
            return value;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            try
            {
                switch (e.Index)
                {
                    case 1: LogicalName = GXCommon.ToLogicalName(e.Value);
                        break;
                    case 2: PacketsTxCounter = Convert.ToUInt32(e.Value);
                        break;
                    case 3: PacketsRxCounter = Convert.ToUInt32(e.Value);
                        break;
                    case 4: FragmentsTxCounter = Convert.ToUInt32(e.Value);
                        break;
                    case 5: FragmentsRxCounter = Convert.ToUInt32(e.Value);
                        break;
                    case 6: AckTxCounter = Convert.ToUInt32(e.Value);
                        break;
                    case 7: AckRxCounter = Convert.ToUInt32(e.Value);
                        break;
                    default: e.Error = ErrorCode.ReadWriteDenied;
                        break;
                }
            }
            catch (ArgumentException)
            {
                e.Error = ErrorCode.UnmatchedType;
            }
            catch (InvalidCastException)
            {
                e.Error = ErrorCode.UnmatchedType;
            }
            catch (FormatException)
            {
                e.Error = ErrorCode.UnmatchedType;
            }
            catch (OverflowException)
            {
                e.Error = ErrorCode.UnmatchedType;
            }
        }

        /// <inheritdoc/>
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1 && GXLpwanCodec.IsResetParameter(e.Parameters))
            {
                PacketsTxCounter = default;
                PacketsRxCounter = default;
                FragmentsTxCounter = default;
                FragmentsRxCounter = default;
                AckTxCounter = default;
                AckRxCounter = default;
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            return null;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            PacketsTxCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("PacketsTxCounter", null, null, 0));
            PacketsRxCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("PacketsRxCounter", null, null, 0));
            FragmentsTxCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("FragmentsTxCounter", null, null, 0));
            FragmentsRxCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("FragmentsRxCounter", null, null, 0));
            AckTxCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("AckTxCounter", null, null, 0));
            AckRxCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("AckRxCounter", null, null, 0));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementObject("PacketsTxCounter", GetNativeValue(2), GetDataType(2), GetDataType(2));
            writer.WriteElementObject("PacketsRxCounter", GetNativeValue(3), GetDataType(3), GetDataType(3));
            writer.WriteElementObject("FragmentsTxCounter", GetNativeValue(4), GetDataType(4), GetDataType(4));
            writer.WriteElementObject("FragmentsRxCounter", GetNativeValue(5), GetDataType(5), GetDataType(5));
            writer.WriteElementObject("AckTxCounter", GetNativeValue(6), GetDataType(6), GetDataType(6));
            writer.WriteElementObject("AckRxCounter", GetNativeValue(7), GetDataType(7), GetDataType(7));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
