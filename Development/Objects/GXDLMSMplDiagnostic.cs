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

    /// <summary>Reports MPL proactive forwarding and data-message and control-message timer parameters for COSEM class 98.</summary>
    /// <remarks>Initializes an instance with logical and short names.</remarks>
    /// <param name="ln">The six-component OBIS logical name.</param>
    /// <param name="sn">The short-name base address.</param>
    public class GXDLMSMplDiagnostic(string ln, ushort sn) : GXDLMSObject(ObjectType.MplDiagnostic, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSMplDiagnostic() : this("0.0.34.3.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">The six-component OBIS logical name.</param>
        public GXDLMSMplDiagnostic(string ln) : this(ln, 0)
        {
        }

        /// <summary>Gets or sets the MPL PROACTIVE_FORWARDING flag defined by RFC 7774.</summary>
        [XmlIgnore]
        public bool ProactiveForwarding { get; set; }

        /// <summary>Gets or sets the reserved MPL field, transmitted as zero and ignored by receiving clients.</summary>
        [XmlIgnore]
        public byte Z { get; set; }

        /// <summary>Gets or sets the timer unit in milliseconds; zero and 255 are reserved.</summary>
        [XmlIgnore]
        public byte TimeUnit { get; set; }

        /// <summary>Gets or sets SEED_SET_ENTRY_LIFETIME divided by the configured timer unit.</summary>
        [XmlIgnore]
        public ushort SeedEntryLifetime { get; set; }

        /// <summary>Gets or sets the redundancy constant for the MPL data-message Trickle timer.</summary>
        [XmlIgnore]
        public byte DataMessageK { get; set; }

        /// <summary>Gets or sets the MPL data-message minimum interval divided by the configured timer unit.</summary>
        [XmlIgnore]
        public ushort DataMessageMinimumInterval { get; set; }

        /// <summary>Gets or sets the number of doublings of the MPL data-message minimum interval.</summary>
        [XmlIgnore]
        public byte DataMessageMaximumInterval { get; set; }

        /// <summary>Gets or sets the maximum number of expirations of the MPL data-message timer.</summary>
        [XmlIgnore]
        public ushort DataMessageTimerExpirations { get; set; }

        /// <summary>Gets or sets the redundancy constant for the MPL control-message Trickle timer.</summary>
        [XmlIgnore]
        public byte ControlMessageK { get; set; }

        /// <summary>Gets or sets the MPL control-message minimum interval divided by the timer unit.</summary>
        [XmlIgnore]
        public ushort ControlMessageMinimumInterval { get; set; }

        /// <summary>Gets or sets the number of doublings of the MPL control-message minimum interval.</summary>
        [XmlIgnore]
        public byte ControlMessageMaximumInterval { get; set; }

        /// <summary>Gets or sets the maximum number of expirations of the MPL control-message timer.</summary>
        [XmlIgnore]
        public ushort ControlMessageTimerExpirations { get; set; }

        /// <summary>Returns the logical name followed by typed attribute values in COSEM order.</summary>
        /// <returns>The current attribute values.</returns>
        public override object[] GetValues()
        {
            return [LogicalName, ProactiveForwarding, Z, TimeUnit, SeedEntryLifetime, DataMessageK, DataMessageMinimumInterval, DataMessageMaximumInterval, DataMessageTimerExpirations, ControlMessageK, ControlMessageMinimumInterval, ControlMessageMaximumInterval, ControlMessageTimerExpirations];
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
            for (int index = 2; index <= 13; ++index)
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
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemProactiveForwarding, Properties.Resources.CosemZ, Properties.Resources.CosemTimeUnit, Properties.Resources.CosemSeedEntryLifetime, Properties.Resources.CosemDataMessageK, Properties.Resources.CosemDataMessageMinimumInterval, Properties.Resources.CosemDataMessageMaximumInterval, Properties.Resources.CosemDataMessageTimerExpirations, Properties.Resources.CosemControlMessageK, Properties.Resources.CosemControlMessageMinimumInterval, Properties.Resources.CosemControlMessageMaximumInterval, Properties.Resources.CosemControlMessageTimerExpirations];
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
            return 13;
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
                2 => DataType.Boolean,
                3 => DataType.UInt8,
                4 => DataType.UInt8,
                5 => DataType.UInt16,
                6 => DataType.UInt8,
                7 => DataType.UInt16,
                8 => DataType.UInt8,
                9 => DataType.UInt16,
                10 => DataType.UInt8,
                11 => DataType.UInt16,
                12 => DataType.UInt8,
                13 => DataType.UInt16,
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
                2 => ProactiveForwarding,
                3 => Z,
                4 => TimeUnit,
                5 => SeedEntryLifetime,
                6 => DataMessageK,
                7 => DataMessageMinimumInterval,
                8 => DataMessageMaximumInterval,
                9 => DataMessageTimerExpirations,
                10 => ControlMessageK,
                11 => ControlMessageMinimumInterval,
                12 => ControlMessageMaximumInterval,
                13 => ControlMessageTimerExpirations,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex),
            };
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > 13)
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
                    case 2: ProactiveForwarding = Convert.ToBoolean(e.Value);
                        break;
                    case 3: Z = Convert.ToByte(e.Value);
                        break;
                    case 4: TimeUnit = Convert.ToByte(e.Value);
                        break;
                    case 5: SeedEntryLifetime = Convert.ToUInt16(e.Value);
                        break;
                    case 6: DataMessageK = Convert.ToByte(e.Value);
                        break;
                    case 7: DataMessageMinimumInterval = Convert.ToUInt16(e.Value);
                        break;
                    case 8: DataMessageMaximumInterval = Convert.ToByte(e.Value);
                        break;
                    case 9: DataMessageTimerExpirations = Convert.ToUInt16(e.Value);
                        break;
                    case 10: ControlMessageK = Convert.ToByte(e.Value);
                        break;
                    case 11: ControlMessageMinimumInterval = Convert.ToUInt16(e.Value);
                        break;
                    case 12: ControlMessageMaximumInterval = Convert.ToByte(e.Value);
                        break;
                    case 13: ControlMessageTimerExpirations = Convert.ToUInt16(e.Value);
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
                ProactiveForwarding = default;
                Z = default;
                TimeUnit = default;
                SeedEntryLifetime = default;
                DataMessageK = default;
                DataMessageMinimumInterval = default;
                DataMessageMaximumInterval = default;
                DataMessageTimerExpirations = default;
                ControlMessageK = default;
                ControlMessageMinimumInterval = default;
                ControlMessageMaximumInterval = default;
                ControlMessageTimerExpirations = default;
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
            ProactiveForwarding = Convert.ToBoolean(reader.ReadElementContentAsObject("ProactiveForwarding", null, null, 0));
            Z = Convert.ToByte(reader.ReadElementContentAsObject("Z", null, null, 0));
            TimeUnit = Convert.ToByte(reader.ReadElementContentAsObject("TimeUnit", null, null, 0));
            SeedEntryLifetime = Convert.ToUInt16(reader.ReadElementContentAsObject("SeedEntryLifetime", null, null, 0));
            DataMessageK = Convert.ToByte(reader.ReadElementContentAsObject("DataMessageK", null, null, 0));
            DataMessageMinimumInterval = Convert.ToUInt16(reader.ReadElementContentAsObject("DataMessageMinimumInterval", null, null, 0));
            DataMessageMaximumInterval = Convert.ToByte(reader.ReadElementContentAsObject("DataMessageMaximumInterval", null, null, 0));
            DataMessageTimerExpirations = Convert.ToUInt16(reader.ReadElementContentAsObject("DataMessageTimerExpirations", null, null, 0));
            ControlMessageK = Convert.ToByte(reader.ReadElementContentAsObject("ControlMessageK", null, null, 0));
            ControlMessageMinimumInterval = Convert.ToUInt16(reader.ReadElementContentAsObject("ControlMessageMinimumInterval", null, null, 0));
            ControlMessageMaximumInterval = Convert.ToByte(reader.ReadElementContentAsObject("ControlMessageMaximumInterval", null, null, 0));
            ControlMessageTimerExpirations = Convert.ToUInt16(reader.ReadElementContentAsObject("ControlMessageTimerExpirations", null, null, 0));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementObject("ProactiveForwarding", GetNativeValue(2), GetDataType(2), GetDataType(2));
            writer.WriteElementObject("Z", GetNativeValue(3), GetDataType(3), GetDataType(3));
            writer.WriteElementObject("TimeUnit", GetNativeValue(4), GetDataType(4), GetDataType(4));
            writer.WriteElementObject("SeedEntryLifetime", GetNativeValue(5), GetDataType(5), GetDataType(5));
            writer.WriteElementObject("DataMessageK", GetNativeValue(6), GetDataType(6), GetDataType(6));
            writer.WriteElementObject("DataMessageMinimumInterval", GetNativeValue(7), GetDataType(7), GetDataType(7));
            writer.WriteElementObject("DataMessageMaximumInterval", GetNativeValue(8), GetDataType(8), GetDataType(8));
            writer.WriteElementObject("DataMessageTimerExpirations", GetNativeValue(9), GetDataType(9), GetDataType(9));
            writer.WriteElementObject("ControlMessageK", GetNativeValue(10), GetDataType(10), GetDataType(10));
            writer.WriteElementObject("ControlMessageMinimumInterval", GetNativeValue(11), GetDataType(11), GetDataType(11));
            writer.WriteElementObject("ControlMessageMaximumInterval", GetNativeValue(12), GetDataType(12), GetDataType(12));
            writer.WriteElementObject("ControlMessageTimerExpirations", GetNativeValue(13), GetDataType(13), GetDataType(13));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
