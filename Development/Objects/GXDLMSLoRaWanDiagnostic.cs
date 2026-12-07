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

    /// <summary>Reports LoRaWAN 1.0.3 frame counters, MAC faults and recent downlink radio quality for COSEM class 129.</summary>
    /// <remarks>Initializes an instance with logical and short names.</remarks>
    /// <param name="ln">The six-component OBIS logical name.</param>
    /// <param name="sn">The short-name base address.</param>
    public class GXDLMSLoRaWanDiagnostic(string ln, ushort sn) : GXDLMSObject(ObjectType.LoRaWanDiagnostic, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSLoRaWanDiagnostic() : this("0.0.25.15.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">The six-component OBIS logical name.</param>
        public GXDLMSLoRaWanDiagnostic(string ln) : this(ln, 0)
        {
        }

        /// <summary>Gets or sets the vendor-defined fault-condition code reported by the modem.</summary>
        [XmlIgnore]
        public byte InternalErrorCode { get; set; }

        /// <summary>Gets or sets the number of unconfirmed frames sent by the device.</summary>
        [XmlIgnore]
        public uint OutFramesUnconfirmedCounter { get; set; }

        /// <summary>Gets or sets the number of confirmed frames sent by the device.</summary>
        [XmlIgnore]
        public uint OutFramesConfirmedCounter { get; set; }

        /// <summary>Gets or sets the number of unconfirmed frames received by the device.</summary>
        [XmlIgnore]
        public uint InFramesUnconfirmedCounter { get; set; }

        /// <summary>Gets or sets the number of confirmed frames received by the device.</summary>
        [XmlIgnore]
        public uint InFramesConfirmedCounter { get; set; }

        /// <summary>Gets or sets the number of MAC commands received from the network.</summary>
        [XmlIgnore]
        public uint InMacCommandCounter { get; set; }

        /// <summary>Gets or sets the number of MAC answers sent with an error indication.</summary>
        [XmlIgnore]
        public uint InMacAnswerErrorCounter { get; set; }

        /// <summary>Gets or sets the number of received MAC commands ignored by the device.</summary>
        [XmlIgnore]
        public uint InMacIgnoredCounter { get; set; }

        /// <summary>Gets or sets the packet error rate in percent computed over the last five downlinks.</summary>
        [XmlIgnore]
        public sbyte PacketErrorRate { get; set; }

        /// <summary>Gets or sets the mean received signal strength in dBm over the last five RX1 downlinks.</summary>
        [XmlIgnore]
        public sbyte MeanRssiRx1 { get; set; }

        /// <summary>Gets or sets the mean signal-to-noise ratio in dB over the last five RX1 downlinks.</summary>
        [XmlIgnore]
        public sbyte MeanSnrRx1 { get; set; }

        /// <summary>Gets or sets the mean received signal strength in dBm over the last five RX2 downlinks.</summary>
        [XmlIgnore]
        public sbyte MeanRssiRx2 { get; set; }

        /// <summary>Gets or sets the mean signal-to-noise ratio in dB over the last five RX2 downlinks.</summary>
        [XmlIgnore]
        public sbyte MeanSnrRx2 { get; set; }

        /// <summary>Returns the logical name followed by typed attribute values in COSEM order.</summary>
        /// <returns>The current attribute values.</returns>
        public override object[] GetValues()
        {
            return [LogicalName, InternalErrorCode, OutFramesUnconfirmedCounter, OutFramesConfirmedCounter, InFramesUnconfirmedCounter, InFramesConfirmedCounter, InMacCommandCounter, InMacAnswerErrorCounter, InMacIgnoredCounter, PacketErrorRate, MeanRssiRx1, MeanSnrRx1, MeanRssiRx2, MeanSnrRx2];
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
            for (int index = 2; index <= 14; ++index)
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
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemInternalErrorCode, Properties.Resources.CosemOutFramesUnconfirmedCounter, Properties.Resources.CosemOutFramesConfirmedCounter, Properties.Resources.CosemInFramesUnconfirmedCounter, Properties.Resources.CosemInFramesConfirmedCounter, Properties.Resources.CosemInMacCommandCounter, Properties.Resources.CosemInMacAnswerErrorCounter, Properties.Resources.CosemInMacIgnoredCounter, Properties.Resources.CosemPacketErrorRate, Properties.Resources.CosemMeanRssiRx1, Properties.Resources.CosemMeanSnrRx1, Properties.Resources.CosemMeanRssiRx2, Properties.Resources.CosemMeanSnrRx2];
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
            return 14;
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
                2 => DataType.Enum,
                3 => DataType.UInt32,
                4 => DataType.UInt32,
                5 => DataType.UInt32,
                6 => DataType.UInt32,
                7 => DataType.UInt32,
                8 => DataType.UInt32,
                9 => DataType.UInt32,
                10 => DataType.Int8,
                11 => DataType.Int8,
                12 => DataType.Int8,
                13 => DataType.Int8,
                14 => DataType.Int8,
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
                2 => new GXEnum(InternalErrorCode),
                3 => OutFramesUnconfirmedCounter,
                4 => OutFramesConfirmedCounter,
                5 => InFramesUnconfirmedCounter,
                6 => InFramesConfirmedCounter,
                7 => InMacCommandCounter,
                8 => InMacAnswerErrorCounter,
                9 => InMacIgnoredCounter,
                10 => PacketErrorRate,
                11 => MeanRssiRx1,
                12 => MeanSnrRx1,
                13 => MeanRssiRx2,
                14 => MeanSnrRx2,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex),
            };
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > 14)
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
                    case 2: InternalErrorCode = Convert.ToByte(e.Value);
                        break;
                    case 3: OutFramesUnconfirmedCounter = Convert.ToUInt32(e.Value);
                        break;
                    case 4: OutFramesConfirmedCounter = Convert.ToUInt32(e.Value);
                        break;
                    case 5: InFramesUnconfirmedCounter = Convert.ToUInt32(e.Value);
                        break;
                    case 6: InFramesConfirmedCounter = Convert.ToUInt32(e.Value);
                        break;
                    case 7: InMacCommandCounter = Convert.ToUInt32(e.Value);
                        break;
                    case 8: InMacAnswerErrorCounter = Convert.ToUInt32(e.Value);
                        break;
                    case 9: InMacIgnoredCounter = Convert.ToUInt32(e.Value);
                        break;
                    case 10: PacketErrorRate = Convert.ToSByte(e.Value);
                        break;
                    case 11: MeanRssiRx1 = Convert.ToSByte(e.Value);
                        break;
                    case 12: MeanSnrRx1 = Convert.ToSByte(e.Value);
                        break;
                    case 13: MeanRssiRx2 = Convert.ToSByte(e.Value);
                        break;
                    case 14: MeanSnrRx2 = Convert.ToSByte(e.Value);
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
                OutFramesUnconfirmedCounter = default;
                OutFramesConfirmedCounter = default;
                InFramesUnconfirmedCounter = default;
                InFramesConfirmedCounter = default;
                InMacCommandCounter = default;
                InMacAnswerErrorCounter = default;
                InMacIgnoredCounter = default;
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
            InternalErrorCode = Convert.ToByte(reader.ReadElementContentAsObject("InternalErrorCode", null, null, 0));
            OutFramesUnconfirmedCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("OutFramesUnconfirmedCounter", null, null, 0));
            OutFramesConfirmedCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("OutFramesConfirmedCounter", null, null, 0));
            InFramesUnconfirmedCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("InFramesUnconfirmedCounter", null, null, 0));
            InFramesConfirmedCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("InFramesConfirmedCounter", null, null, 0));
            InMacCommandCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("InMacCommandCounter", null, null, 0));
            InMacAnswerErrorCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("InMacAnswerErrorCounter", null, null, 0));
            InMacIgnoredCounter = Convert.ToUInt32(reader.ReadElementContentAsObject("InMacIgnoredCounter", null, null, 0));
            PacketErrorRate = Convert.ToSByte(reader.ReadElementContentAsObject("PacketErrorRate", null, null, 0));
            MeanRssiRx1 = Convert.ToSByte(reader.ReadElementContentAsObject("MeanRssiRx1", null, null, 0));
            MeanSnrRx1 = Convert.ToSByte(reader.ReadElementContentAsObject("MeanSnrRx1", null, null, 0));
            MeanRssiRx2 = Convert.ToSByte(reader.ReadElementContentAsObject("MeanRssiRx2", null, null, 0));
            MeanSnrRx2 = Convert.ToSByte(reader.ReadElementContentAsObject("MeanSnrRx2", null, null, 0));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementObject("InternalErrorCode", GetNativeValue(2), GetDataType(2), GetDataType(2));
            writer.WriteElementObject("OutFramesUnconfirmedCounter", GetNativeValue(3), GetDataType(3), GetDataType(3));
            writer.WriteElementObject("OutFramesConfirmedCounter", GetNativeValue(4), GetDataType(4), GetDataType(4));
            writer.WriteElementObject("InFramesUnconfirmedCounter", GetNativeValue(5), GetDataType(5), GetDataType(5));
            writer.WriteElementObject("InFramesConfirmedCounter", GetNativeValue(6), GetDataType(6), GetDataType(6));
            writer.WriteElementObject("InMacCommandCounter", GetNativeValue(7), GetDataType(7), GetDataType(7));
            writer.WriteElementObject("InMacAnswerErrorCounter", GetNativeValue(8), GetDataType(8), GetDataType(8));
            writer.WriteElementObject("InMacIgnoredCounter", GetNativeValue(9), GetDataType(9), GetDataType(9));
            writer.WriteElementObject("PacketErrorRate", GetNativeValue(10), GetDataType(10), GetDataType(10));
            writer.WriteElementObject("MeanRssiRx1", GetNativeValue(11), GetDataType(11), GetDataType(11));
            writer.WriteElementObject("MeanSnrRx1", GetNativeValue(12), GetDataType(12), GetDataType(12));
            writer.WriteElementObject("MeanRssiRx2", GetNativeValue(13), GetDataType(13), GetDataType(13));
            writer.WriteElementObject("MeanSnrRx2", GetNativeValue(14), GetDataType(14), GetDataType(14));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
