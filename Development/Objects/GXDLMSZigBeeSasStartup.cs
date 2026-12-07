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

    /// <summary>Configures ZigBee network identity, commissioning state, radio channels, and security keys.</summary>
    /// <remarks>Initializes the protocol attributes with standard defaults.</remarks>
    /// <param name="ln">Six-component logical name.</param>
    /// <param name="sn">Short name address.</param>
    public class GXDLMSZigBeeSasStartup(string ln, ushort sn) : GXDLMSObject(ObjectType.ZigBeeSasStartup, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        public GXDLMSZigBeeSasStartup() : this("0.0.30.0.0.255", 0)
        {
        }

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        /// <param name="ln">Six-component logical name.</param>
        public GXDLMSZigBeeSasStartup(string ln) : this(ln, 0)
        {
        }

        /// <summary>Assigned local ZigBee device address.</summary>
        [XmlIgnore]
        public ushort ShortAddress { get; set; } = 65535;

        /// <summary>Eight-octet extended network identifier.</summary>
        [XmlIgnore]
        public byte[] ExtendedPanId { get; set; } = new byte[8];

        /// <summary>Local 16-bit network identifier.</summary>
        [XmlIgnore]
        public ushort PanId { get; set; } = 65535;

        /// <summary>Permitted radio channels as a bit mask.</summary>
        [XmlIgnore]
        public uint ChannelMask { get; set; } = 0;

        /// <summary>ZigBee protocol version.</summary>
        [XmlIgnore]
        public byte ProtocolVersion { get; set; } = 2;

        /// <summary>Stack profile: one for ZigBee, two for ZigBee PRO.</summary>
        [XmlIgnore]
        public byte StackProfile { get; set; } = 2;

        /// <summary>Commissioning state: zero commissioned, two uncommissioned.</summary>
        [XmlIgnore]
        public byte StartUpControl { get; set; } = 2;

        /// <summary>Eight-octet trust center address.</summary>
        [XmlIgnore]
        public byte[] TrustCenterAddress { get; set; } = new byte[8];

        /// <summary>Point-to-point APS link key.</summary>
        [XmlIgnore]
        public byte[] LinkKey { get; set; } = new byte[16];

        /// <summary>Key securing network communications.</summary>
        [XmlIgnore]
        public byte[] NetworkKey { get; set; } = new byte[16];

        /// <summary>Whether a device may join without initial link-key protection.</summary>
        [XmlIgnore]
        public bool UseInsecureJoin { get; set; } = false;

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, ShortAddress, ExtendedPanId, PanId, ChannelMask, ProtocolVersion, StackProfile, StartUpControl, TrustCenterAddress, LinkKey, NetworkKey, UseInsecureJoin];
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = [];
            for (int index = 1; index <= 12; ++index)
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
            return 12;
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
                3 => DataType.OctetString,
                4 => DataType.UInt16,
                5 => DataType.UInt32,
                6 => DataType.UInt8,
                7 => DataType.Enum,
                8 => DataType.UInt8,
                9 => DataType.OctetString,
                10 => DataType.OctetString,
                11 => DataType.OctetString,
                12 => DataType.Boolean,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex, nameof(index)),
            };
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemShortAddress, Properties.Resources.CosemExtendedPanId, Properties.Resources.CosemPanId, Properties.Resources.CosemChannelMask, Properties.Resources.CosemProtocolVersion, Properties.Resources.CosemStackProfile, Properties.Resources.CosemStartUpControl, Properties.Resources.CosemTrustCenterAddress, Properties.Resources.CosemLinkKey, Properties.Resources.CosemNetworkKey, Properties.Resources.CosemUseInsecureJoin];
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
                case 2: return ShortAddress;
                case 3: return ExtendedPanId;
                case 4: return PanId;
                case 5: return ChannelMask;
                case 6: return ProtocolVersion;
                case 7: return StackProfile;
                case 8: return StartUpControl;
                case 9: return TrustCenterAddress;
                case 10: return LinkKey;
                case 11: return NetworkKey;
                case 12: return UseInsecureJoin;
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
                case 2: ShortAddress = Convert.ToUInt16(e.Value);
                    break;
                case 3: ExtendedPanId = (byte[])e.Value;
                    break;
                case 4: PanId = Convert.ToUInt16(e.Value);
                    break;
                case 5: ChannelMask = Convert.ToUInt32(e.Value);
                    break;
                case 6: ProtocolVersion = Convert.ToByte(e.Value);
                    break;
                case 7: StackProfile = Convert.ToByte(e.Value);
                    break;
                case 8: StartUpControl = Convert.ToByte(e.Value);
                    break;
                case 9: TrustCenterAddress = (byte[])e.Value;
                    break;
                case 10: LinkKey = (byte[])e.Value;
                    break;
                case 11: NetworkKey = (byte[])e.Value;
                    break;
                case 12: UseInsecureJoin = Convert.ToBoolean(e.Value);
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
            ShortAddress = (ushort)reader.ReadElementContentAsInt("ShortAddress");
            ExtendedPanId = GXCommon.HexToBytes(reader.ReadElementContentAsString("ExtendedPanId"));
            PanId = (ushort)reader.ReadElementContentAsInt("PanId");
            ChannelMask = (uint)reader.ReadElementContentAsLong("ChannelMask");
            ProtocolVersion = (byte)reader.ReadElementContentAsInt("ProtocolVersion");
            StackProfile = (byte)reader.ReadElementContentAsInt("StackProfile");
            StartUpControl = (byte)reader.ReadElementContentAsInt("StartUpControl");
            TrustCenterAddress = GXCommon.HexToBytes(reader.ReadElementContentAsString("TrustCenterAddress"));
            LinkKey = GXCommon.HexToBytes(reader.ReadElementContentAsString("LinkKey"));
            NetworkKey = GXCommon.HexToBytes(reader.ReadElementContentAsString("NetworkKey"));
            UseInsecureJoin = reader.ReadElementContentAsInt("UseInsecureJoin") != 0;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("ShortAddress", ShortAddress);
            writer.WriteElementString("ExtendedPanId", GXCommon.ToHex(ExtendedPanId, false));
            writer.WriteElementString("PanId", PanId);
            writer.WriteElementString("ChannelMask", ChannelMask);
            writer.WriteElementString("ProtocolVersion", ProtocolVersion);
            writer.WriteElementString("StackProfile", StackProfile);
            writer.WriteElementString("StartUpControl", StartUpControl);
            writer.WriteElementString("TrustCenterAddress", GXCommon.ToHex(TrustCenterAddress, false));
            writer.WriteElementString("LinkKey", GXCommon.ToHex(LinkKey, false));
            writer.WriteElementString("NetworkKey", GXCommon.ToHex(NetworkKey, false));
            writer.WriteElementString("UseInsecureJoin", UseInsecureJoin);
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
