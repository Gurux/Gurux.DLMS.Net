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
using System.Globalization;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>Records G3 hybrid RF MAC transmission, reception, integrity, and security counters.</summary>
    public class GXDLMSG3PlcHybridRfMacLayerCounters : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>Count of transmitted RF data packets acknowledged after exactly one retry.</summary>
        [XmlIgnore]
        public uint MacRetryCountRf { get; set; }

        /// <summary>Count of transmitted RF data packets acknowledged after more than one retry.</summary>
        [XmlIgnore]
        public uint MacMultipleRetryCountRf { get; set; }

        /// <summary>Count of transmitted RF data packets that exhausted the frame retry limit.</summary>
        [XmlIgnore]
        public uint MacTxFailCountRf { get; set; }

        /// <summary>Count of RF data packets acknowledged after the initial transmission.</summary>
        [XmlIgnore]
        public uint MacTxSuccessCountRf { get; set; }

        /// <summary>Count of RF data packets discarded because their frame check sequence was incorrect.</summary>
        [XmlIgnore]
        public uint MacFcsErrorCountRf { get; set; }

        /// <summary>Count of RF data packets for which incoming security processing did not succeed.</summary>
        [XmlIgnore]
        public uint MacSecurityFailureCountRf { get; set; }

        /// <summary>Count of RF data packets with a previously received sequence number.</summary>
        [XmlIgnore]
        public uint MacDuplicateFrameCountRf { get; set; }

        /// <summary>Count of RF data packets received correctly.</summary>
        [XmlIgnore]
        public uint MacRxSuccessCountRf { get; set; }

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSG3PlcHybridRfMacLayerCounters() : this("0.0.29.3.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        public GXDLMSG3PlcHybridRfMacLayerCounters(string ln) : this(ln, 0)
        {
        }

        /// <summary>Initializes a logical-name or short-name instance.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        /// <param name="sn">Base short name, or zero for logical-name referencing.</param>
        public GXDLMSG3PlcHybridRfMacLayerCounters(string ln, ushort sn) : base(ObjectType.G3PlcHybridRfMacLayerCounters, ln, sn)
        {
            Version = 0;
            MacRetryCountRf = 0;
            MacMultipleRetryCountRf = 0;
            MacTxFailCountRf = 0;
            MacTxSuccessCountRf = 0;
            MacFcsErrorCountRf = 0;
            MacSecurityFailureCountRf = 0;
            MacDuplicateFrameCountRf = 0;
            MacRxSuccessCountRf = 0;
        }

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, MacRetryCountRf, MacMultipleRetryCountRf, MacTxFailCountRf, MacTxSuccessCountRf, MacFcsErrorCountRf, MacSecurityFailureCountRf, MacDuplicateFrameCountRf, MacRxSuccessCountRf];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 9;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> indices = [];
            for (int index = 1; index <= ((IGXDLMSBase)this).GetAttributeCount(); ++index)
            {
                if (all || (index == 1 ? string.IsNullOrEmpty(LogicalName) : CanRead(index)))
                {
                    indices.Add(index);
                }
            }
            return [.. indices];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemPlcMacRetryCountRf, Properties.Resources.CosemPlcMacMultipleRetryCountRf, Properties.Resources.CosemPlcMacTxFailCountRf, Properties.Resources.CosemPlcMacTxSuccessCountRf, Properties.Resources.CosemPlcMacFcsErrorCountRf, Properties.Resources.CosemPlcMacSecurityFailureCountRf, Properties.Resources.CosemPlcMacDuplicateFrameCountRf, Properties.Resources.CosemPlcMacRxSuccessCountRf];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [Properties.Resources.ResetLabel];
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentOutOfRangeException">The attribute is not supported by this object version.</exception>
        public override DataType GetDataType(int index)
        {
            if (index < 1 || index > ((IGXDLMSBase)this).GetAttributeCount())
            {
                throw new ArgumentOutOfRangeException(nameof(index), Properties.Resources.CosemPlcInvalidAttributeIndex);
            }
            return index switch
            {
                1 => DataType.OctetString,
                2 => DataType.UInt32,
                3 => DataType.UInt32,
                4 => DataType.UInt32,
                5 => DataType.UInt32,
                6 => DataType.UInt32,
                7 => DataType.UInt32,
                8 => DataType.UInt32,
                9 => DataType.UInt32,
                _ => throw new ArgumentOutOfRangeException(nameof(index), Properties.Resources.CosemPlcInvalidAttributeIndex),
            };
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > ((IGXDLMSBase)this).GetAttributeCount())
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
            switch (e.Index)
            {
                case 1: return GXCommon.LogicalNameToBytes(LogicalName);
                case 2: return MacRetryCountRf;
                case 3: return MacMultipleRetryCountRf;
                case 4: return MacTxFailCountRf;
                case 5: return MacTxSuccessCountRf;
                case 6: return MacFcsErrorCountRf;
                case 7: return MacSecurityFailureCountRf;
                case 8: return MacDuplicateFrameCountRf;
                case 9: return MacRxSuccessCountRf;
                default: e.Error = ErrorCode.ReadWriteDenied; return null;
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > ((IGXDLMSBase)this).GetAttributeCount())
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return;
            }
            switch (e.Index)
            {
                case 1: LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2: MacRetryCountRf = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 3: MacMultipleRetryCountRf = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 4: MacTxFailCountRf = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 5: MacTxSuccessCountRf = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 6: MacFcsErrorCountRf = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 7: MacSecurityFailureCountRf = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 8: MacDuplicateFrameCountRf = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 9: MacRxSuccessCountRf = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                    break;
                default: e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>Builds a request to restore the object's counters to their configured defaults.</summary>
        /// <param name="client">Client that builds the action request.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0, DataType.Int8);
        }

        /// <inheritdoc/>
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index != 1 || ((IGXDLMSBase)this).GetMethodCount() == 0)
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
            if (e.Parameters == null || Convert.ToInt32(e.Parameters, CultureInfo.InvariantCulture) != 0)
            {
                e.Error = ErrorCode.UnmatchedType;
                return null;
            }
            MacRetryCountRf = 0;
            MacMultipleRetryCountRf = 0;
            MacTxFailCountRf = 0;
            MacTxSuccessCountRf = 0;
            MacFcsErrorCountRf = 0;
            MacSecurityFailureCountRf = 0;
            MacDuplicateFrameCountRf = 0;
            MacRxSuccessCountRf = 0;
            return null;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            MacRetryCountRf = (uint)reader.ReadElementContentAsULong("MacRetryCountRf");
            MacMultipleRetryCountRf = (uint)reader.ReadElementContentAsULong("MacMultipleRetryCountRf");
            MacTxFailCountRf = (uint)reader.ReadElementContentAsULong("MacTxFailCountRf");
            MacTxSuccessCountRf = (uint)reader.ReadElementContentAsULong("MacTxSuccessCountRf");
            MacFcsErrorCountRf = (uint)reader.ReadElementContentAsULong("MacFcsErrorCountRf");
            MacSecurityFailureCountRf = (uint)reader.ReadElementContentAsULong("MacSecurityFailureCountRf");
            MacDuplicateFrameCountRf = (uint)reader.ReadElementContentAsULong("MacDuplicateFrameCountRf");
            MacRxSuccessCountRf = (uint)reader.ReadElementContentAsULong("MacRxSuccessCountRf");
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("MacRetryCountRf", MacRetryCountRf);
            writer.WriteElementString("MacMultipleRetryCountRf", MacMultipleRetryCountRf);
            writer.WriteElementString("MacTxFailCountRf", MacTxFailCountRf);
            writer.WriteElementString("MacTxSuccessCountRf", MacTxSuccessCountRf);
            writer.WriteElementString("MacFcsErrorCountRf", MacFcsErrorCountRf);
            writer.WriteElementString("MacSecurityFailureCountRf", MacSecurityFailureCountRf);
            writer.WriteElementString("MacDuplicateFrameCountRf", MacDuplicateFrameCountRf);
            writer.WriteElementString("MacRxSuccessCountRf", MacRxSuccessCountRf);
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
