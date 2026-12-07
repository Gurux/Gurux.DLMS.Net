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
using System.Xml.Serialization;
using System.Collections.Generic;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{

    /// <summary>Configures maximum tunnel payloads, protocol addressing, and idle tunnel expiration.</summary>
    /// <remarks>Initializes the protocol attributes with standard defaults.</remarks>
    /// <param name="ln">Six-component logical name.</param>
    /// <param name="sn">Short name address.</param>
    public class GXDLMSZigBeeTunnelSetup(string ln, ushort sn) : GXDLMSObject(ObjectType.ZigBeeTunnelSetup, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        public GXDLMSZigBeeTunnelSetup() : this("0.0.30.4.0.255", 0)
        {
        }

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        /// <param name="ln">Six-component logical name.</param>
        public GXDLMSZigBeeTunnelSetup(string ln) : this(ln, 0)
        {
        }

        /// <summary>Largest incoming tunnel payload in octets.</summary>
        [XmlIgnore]
        public ushort MaximumIncomingTransferSize { get; set; } = 1500;

        /// <summary>Largest outgoing tunnel payload in octets.</summary>
        [XmlIgnore]
        public ushort MaximumOutgoingTransferSize { get; set; } = 1500;

        /// <summary>Six-octet protocol address defined by the companion specification.</summary>
        [XmlIgnore]
        public byte[] ProtocolAddress { get; set; } = new byte[6];

        /// <summary>Seconds of inactivity before releasing the tunnel.</summary>
        [XmlIgnore]
        public ushort CloseTunnelTimeout { get; set; } = 65535;

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, MaximumIncomingTransferSize, MaximumOutgoingTransferSize, ProtocolAddress, CloseTunnelTimeout];
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = [];
            for (int index = 1; index <= 5; ++index)
            {
                if (all || (index == 1 ? string.IsNullOrEmpty(LogicalName) : CanRead(index)))
                {
                    attributes.Add(index);
                }
            }
            return [.. attributes];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 5;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc/>
        public override DataType GetDataType(int index)
        {
            return index switch
            {
                1 => DataType.OctetString,
                2 => DataType.UInt16,
                3 => DataType.UInt16,
                4 => DataType.OctetString,
                5 => DataType.UInt16,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex, nameof(index)),
            };
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemMaximumIncomingTransferSize, Properties.Resources.CosemMaximumOutgoingTransferSize, Properties.Resources.CosemProtocolAddress, Properties.Resources.CosemCloseTunnelTimeout];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [];
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1: return GXCommon.LogicalNameToBytes(LogicalName);
                case 2: return MaximumIncomingTransferSize;
                case 3: return MaximumOutgoingTransferSize;
                case 4: return ProtocolAddress;
                case 5: return CloseTunnelTimeout;
                default: e.Error = ErrorCode.ReadWriteDenied; return null;
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1: LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2: MaximumIncomingTransferSize = Convert.ToUInt16(e.Value);
                    break;
                case 3: MaximumOutgoingTransferSize = Convert.ToUInt16(e.Value);
                    break;
                case 4: ProtocolAddress = (byte[])e.Value;
                    break;
                case 5: CloseTunnelTimeout = Convert.ToUInt16(e.Value);
                    break;
                default: e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc/>
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            MaximumIncomingTransferSize = (ushort)reader.ReadElementContentAsInt("MaximumIncomingTransferSize");
            MaximumOutgoingTransferSize = (ushort)reader.ReadElementContentAsInt("MaximumOutgoingTransferSize");
            ProtocolAddress = GXCommon.HexToBytes(reader.ReadElementContentAsString("ProtocolAddress"));
            CloseTunnelTimeout = (ushort)reader.ReadElementContentAsInt("CloseTunnelTimeout");
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("MaximumIncomingTransferSize", MaximumIncomingTransferSize);
            writer.WriteElementString("MaximumOutgoingTransferSize", MaximumOutgoingTransferSize);
            writer.WriteElementString("ProtocolAddress", GXCommon.ToHex(ProtocolAddress, false));
            writer.WriteElementString("CloseTunnelTimeout", CloseTunnelTimeout);
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
