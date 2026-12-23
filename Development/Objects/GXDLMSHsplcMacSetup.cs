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

    /// <summary>Configures HS-PLC ISO/IEC 12139-1 station identities, encryption, and collision avoidance.</summary>
    public class GXDLMSHsplcMacSetup : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>Primary HS-PLC group identifier, represented using the COSEM unsigned 64-bit wire type.</summary>
        [XmlIgnore]
        public ulong GroupId { get; set; }

        /// <summary>Secondary HS-PLC group identifier, represented using the COSEM unsigned 64-bit wire type.</summary>
        [XmlIgnore]
        public ulong SecondaryGroupId { get; set; }

        /// <summary>Identifier of this HS-PLC station.</summary>
        [XmlIgnore]
        public ulong StationId { get; set; }

        /// <summary>Identifier of the directly neighbouring parent station towards the access point.</summary>
        [XmlIgnore]
        public ulong ParentStationId { get; set; }

        /// <summary>Whether the station currently operates as a repeater.</summary>
        [XmlIgnore]
        public bool RepeaterStatus { get; set; }

        /// <summary>Encryption algorithm selected by the HS-PLC MAC layer.</summary>
        [XmlIgnore]
        public HsplcEncryptionMode EncryptionMode { get; set; }

        /// <summary>Encryption key used during the initial PLC registration period.</summary>
        [XmlIgnore]
        public byte[] InitialEncryptionKey { get; set; }

        /// <summary>Whether Request To Send and Clear To Send collision avoidance is enabled.</summary>
        [XmlIgnore]
        public bool RtsCts { get; set; }

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSHsplcMacSetup() : this("0.0.33.0.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        public GXDLMSHsplcMacSetup(string ln) : this(ln, 0)
        {
        }

        /// <summary>Initializes a logical-name or short-name instance.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        /// <param name="sn">Base short name, or zero for logical-name referencing.</param>
        public GXDLMSHsplcMacSetup(string ln, ushort sn) : base(ObjectType.HsplcMacSetup, ln, sn)
        {
            Version = 0;
            InitialEncryptionKey = new byte[16];
        }

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, GroupId, SecondaryGroupId, StationId, ParentStationId, RepeaterStatus, EncryptionMode, InitialEncryptionKey, RtsCts];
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
            return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemPlcGroupId, Properties.Resources.CosemPlcSecondaryGroupId, Properties.Resources.CosemPlcStationId, Properties.Resources.CosemPlcParentStationId, Properties.Resources.CosemPlcRepeaterStatus, Properties.Resources.CosemPlcEncryptionMode, Properties.Resources.CosemPlcInitialEncryptionKey, Properties.Resources.CosemPlcRtsCts];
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
                3 => DataType.UInt64,
                4 => DataType.UInt64,
                5 => DataType.UInt64,
                6 => DataType.Boolean,
                7 => DataType.Enum,
                8 => DataType.OctetString,
                9 => DataType.Boolean,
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
                case 2: return GroupId;
                case 3: return SecondaryGroupId;
                case 4: return StationId;
                case 5: return ParentStationId;
                case 6: return RepeaterStatus;
                case 7: return EncryptionMode;
                case 8: return InitialEncryptionKey;
                case 9: return RtsCts;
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
                case 2: GroupId = Convert.ToUInt64(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 3: SecondaryGroupId = Convert.ToUInt64(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 4: StationId = Convert.ToUInt64(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 5: ParentStationId = Convert.ToUInt64(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 6: RepeaterStatus = Convert.ToBoolean(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 7: EncryptionMode = (HsplcEncryptionMode)Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 8: InitialEncryptionKey = (byte[])e.Value;
                    break;
                case 9: RtsCts = Convert.ToBoolean(e.Value, CultureInfo.InvariantCulture);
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
            GroupId = (ulong)reader.ReadElementContentAsULong("GroupId");
            SecondaryGroupId = (ulong)reader.ReadElementContentAsULong("SecondaryGroupId");
            StationId = (ulong)reader.ReadElementContentAsULong("StationId");
            ParentStationId = (ulong)reader.ReadElementContentAsULong("ParentStationId");
            RepeaterStatus = reader.ReadElementContentAsInt("RepeaterStatus") != 0;
            EncryptionMode = (HsplcEncryptionMode)reader.ReadElementContentAsInt("EncryptionMode");
            InitialEncryptionKey = GXCommon.HexToBytes(reader.ReadElementContentAsString("InitialEncryptionKey"));
            RtsCts = reader.ReadElementContentAsInt("RtsCts") != 0;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("GroupId", GroupId);
            writer.WriteElementString("SecondaryGroupId", SecondaryGroupId);
            writer.WriteElementString("StationId", StationId);
            writer.WriteElementString("ParentStationId", ParentStationId);
            writer.WriteElementString("RepeaterStatus", RepeaterStatus);
            writer.WriteElementString("EncryptionMode", (int)EncryptionMode);
            writer.WriteElementString("InitialEncryptionKey", GXCommon.ToHex(InitialEncryptionKey, false));
            writer.WriteElementString("RtsCts", RtsCts);
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
