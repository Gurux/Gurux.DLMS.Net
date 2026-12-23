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

    /// <summary>Identifies an ISO/IEC 14908 device, its subnet, domain, firmware, and physical communication module.</summary>
    public class GXDLMSIsoIec14908Identification : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>Node identifier within the configured subnet, in the range 1 to 127.</summary>
        [XmlIgnore]
        public byte NodeId { get; set; }

        /// <summary>Subnet identifier within the configured domain, in the range 1 to 255.</summary>
        [XmlIgnore]
        public byte SubnetId { get; set; }

        /// <summary>Three-byte network identifier.</summary>
        [XmlIgnore]
        public byte[] DomainId { get; set; }

        /// <summary>Eight-byte firmware functionality and version identifier.</summary>
        [XmlIgnore]
        public byte[] ProgramId { get; set; }

        /// <summary>Manufacturing-assigned 48-bit communication module identifier.</summary>
        [XmlIgnore]
        public byte[] UniqueNodeId { get; set; }

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSIsoIec14908Identification() : this("0.0.32.0.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        public GXDLMSIsoIec14908Identification(string ln) : this(ln, 0)
        {
        }

        /// <summary>Initializes a logical-name or short-name instance.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        /// <param name="sn">Base short name, or zero for logical-name referencing.</param>
        public GXDLMSIsoIec14908Identification(string ln, ushort sn) : base(ObjectType.IsoIec14908Identification, ln, sn)
        {
            Version = 0;
            NodeId = 1;
            SubnetId = 1;
            DomainId = new byte[3];
            ProgramId = new byte[8];
            UniqueNodeId = new byte[6];
        }

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, NodeId, SubnetId, DomainId, ProgramId, UniqueNodeId];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 6;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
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
            return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemPlcNodeId, Properties.Resources.CosemPlcSubnetId, Properties.Resources.CosemPlcDomainId, Properties.Resources.CosemPlcProgramId, Properties.Resources.CosemPlcUniqueNodeId];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [];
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
                2 => DataType.UInt8,
                3 => DataType.UInt8,
                4 => DataType.OctetString,
                5 => DataType.OctetString,
                6 => DataType.OctetString,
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
                case 2: return NodeId;
                case 3: return SubnetId;
                case 4: return DomainId;
                case 5: return ProgramId;
                case 6: return UniqueNodeId;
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
                case 2: NodeId = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 3: SubnetId = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 4: DomainId = (byte[])e.Value;
                    break;
                case 5: ProgramId = (byte[])e.Value;
                    break;
                case 6: UniqueNodeId = (byte[])e.Value;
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
            NodeId = (byte)reader.ReadElementContentAsInt("NodeId");
            SubnetId = (byte)reader.ReadElementContentAsInt("SubnetId");
            DomainId = GXCommon.HexToBytes(reader.ReadElementContentAsString("DomainId"));
            ProgramId = GXCommon.HexToBytes(reader.ReadElementContentAsString("ProgramId"));
            UniqueNodeId = GXCommon.HexToBytes(reader.ReadElementContentAsString("UniqueNodeId"));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("NodeId", NodeId);
            writer.WriteElementString("SubnetId", SubnetId);
            writer.WriteElementString("DomainId", GXCommon.ToHex(DomainId, false));
            writer.WriteElementString("ProgramId", GXCommon.ToHex(ProgramId, false));
            writer.WriteElementString("UniqueNodeId", GXCommon.ToHex(UniqueNodeId, false));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
