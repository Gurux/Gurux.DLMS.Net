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

    /// <summary>Controls scan attempts and retry intervals used to discover and rejoin a ZigBee network.</summary>
    /// <remarks>Initializes the protocol attributes with standard defaults.</remarks>
    /// <param name="ln">Six-component logical name.</param>
    /// <param name="sn">Short name address.</param>
    public class GXDLMSZigBeeSasJoin(string ln, ushort sn) : GXDLMSObject(ObjectType.ZigBeeSasJoin, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        public GXDLMSZigBeeSasJoin() : this("0.0.30.1.0.255", 0)
        {
        }

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        /// <param name="ln">Six-component logical name.</param>
        public GXDLMSZigBeeSasJoin(string ln) : this(ln, 0)
        {
        }

        /// <summary>Maximum consecutive network discovery scans.</summary>
        [XmlIgnore]
        public byte ScanAttempts { get; set; } = 3;

        /// <summary>Delay between discovery scans in seconds.</summary>
        [XmlIgnore]
        public ushort TimeBetweenScans { get; set; } = 1;

        /// <summary>Delay before attempting to rejoin in seconds.</summary>
        [XmlIgnore]
        public ushort RejoinInterval { get; set; } = 60;

        /// <summary>Delay after unsuccessful network rejoin in seconds.</summary>
        [XmlIgnore]
        public ushort RejoinRetryInterval { get; set; } = 900;

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, ScanAttempts, TimeBetweenScans, RejoinInterval, RejoinRetryInterval];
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
                2 => DataType.UInt8,
                3 => DataType.UInt16,
                4 => DataType.UInt16,
                5 => DataType.UInt16,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex, nameof(index)),
            };
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemScanAttempts, Properties.Resources.CosemTimeBetweenScans, Properties.Resources.CosemRejoinInterval, Properties.Resources.CosemRejoinRetryInterval];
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
                case 2: return ScanAttempts;
                case 3: return TimeBetweenScans;
                case 4: return RejoinInterval;
                case 5: return RejoinRetryInterval;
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
                case 2: ScanAttempts = Convert.ToByte(e.Value);
                    break;
                case 3: TimeBetweenScans = Convert.ToUInt16(e.Value);
                    break;
                case 4: RejoinInterval = Convert.ToUInt16(e.Value);
                    break;
                case 5: RejoinRetryInterval = Convert.ToUInt16(e.Value);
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
            ScanAttempts = (byte)reader.ReadElementContentAsInt("ScanAttempts");
            TimeBetweenScans = (ushort)reader.ReadElementContentAsInt("TimeBetweenScans");
            RejoinInterval = (ushort)reader.ReadElementContentAsInt("RejoinInterval");
            RejoinRetryInterval = (ushort)reader.ReadElementContentAsInt("RejoinRetryInterval");
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("ScanAttempts", ScanAttempts);
            writer.WriteElementString("TimeBetweenScans", TimeBetweenScans);
            writer.WriteElementString("RejoinInterval", RejoinInterval);
            writer.WriteElementString("RejoinRetryInterval", RejoinRetryInterval);
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
