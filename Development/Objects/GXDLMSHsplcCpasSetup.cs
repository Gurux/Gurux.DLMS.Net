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

    /// <summary>Configures HS-PLC CPAS addresses and the sublayer EtherType.</summary>
    public class GXDLMSHsplcCpasSetup : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>Address assigned to this station at the CPAS sublayer.</summary>
        [XmlIgnore]
        public ulong CpasAddress { get; set; }

        /// <summary>EtherType identifying the CPAS sublayer protocol.</summary>
        [XmlIgnore]
        public ushort CpasEtherType { get; set; }

        /// <summary>CPAS address of the destination master station.</summary>
        [XmlIgnore]
        public ulong MasterStationCpasAddress { get; set; }

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSHsplcCpasSetup() : this("0.0.33.1.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        public GXDLMSHsplcCpasSetup(string ln) : this(ln, 0)
        {
        }

        /// <summary>Initializes a logical-name or short-name instance.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        /// <param name="sn">Base short name, or zero for logical-name referencing.</param>
        public GXDLMSHsplcCpasSetup(string ln, ushort sn) : base(ObjectType.HsplcCpasSetup, ln, sn)
        {
            Version = 0;
        }

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, CpasAddress, CpasEtherType, MasterStationCpasAddress];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 4;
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
            return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemPlcCpasAddress, Properties.Resources.CosemPlcCpasEtherType, Properties.Resources.CosemPlcMasterStationCpasAddress];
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
                2 => DataType.UInt64,
                3 => DataType.UInt16,
                4 => DataType.UInt64,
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
                case 2: return CpasAddress;
                case 3: return CpasEtherType;
                case 4: return MasterStationCpasAddress;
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
                case 2: CpasAddress = Convert.ToUInt64(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 3: CpasEtherType = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 4: MasterStationCpasAddress = Convert.ToUInt64(e.Value, CultureInfo.InvariantCulture);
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
            CpasAddress = (ulong)reader.ReadElementContentAsULong("CpasAddress");
            CpasEtherType = (ushort)reader.ReadElementContentAsInt("CpasEtherType");
            MasterStationCpasAddress = (ulong)reader.ReadElementContentAsULong("MasterStationCpasAddress");
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("CpasAddress", CpasAddress);
            writer.WriteElementString("CpasEtherType", CpasEtherType);
            writer.WriteElementString("MasterStationCpasAddress", MasterStationCpasAddress);
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
