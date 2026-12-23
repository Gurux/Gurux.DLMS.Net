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

    /// <summary>Configures Wi-SUN discovery, routing, regional channels and joining state for COSEM class 95.</summary>
    /// <remarks>Initializes an instance with logical and short names.</remarks>
    /// <param name="ln">The six-component OBIS logical name.</param>
    /// <param name="sn">The short-name base address.</param>
    public class GXDLMSWiSunSetup(string ln, ushort sn) : GXDLMSObject(ObjectType.WiSunSetup, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSWiSunSetup() : this("0.0.34.0.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">The six-component OBIS logical name.</param>
        public GXDLMSWiSunSetup(string ln) : this(ln, 0)
        {
        }

        /// <summary>Gets or sets the ASCII name of the Wi-SUN network to join, limited to 32 octets.</summary>
        [XmlIgnore]
        public byte[] NetworkName { get; set; } = [];

        /// <summary>Gets or sets whether packets use layer 2 or layer 3 routing; layer 3 is the default.</summary>
        [XmlIgnore]
        public WiSunRoutingMethod RoutingMethod { get; set; } = WiSunRoutingMethod.Layer3;

        /// <summary>Gets or sets the PAN identifier learned from the border router; 65535 is reserved for broadcast.</summary>
        [XmlIgnore]
        public ushort PanId { get; set; }

        /// <summary>Gets or sets the network discovery minimum timeout in seconds.</summary>
        [XmlIgnore]
        public byte DiscoveryMinimumInterval { get; set; }

        /// <summary>Gets or sets the number of doublings of the discovery timeout, from 1 through 8.</summary>
        [XmlIgnore]
        public byte DiscoveryMaximumInterval { get; set; }

        /// <summary>Gets or sets the minimum network broadcast timeout in seconds; the Wi-SUN default is 10.</summary>
        [XmlIgnore]
        public byte DataMessageMinimumInterval { get; set; } = 10;

        /// <summary>Gets or sets the number of doublings of the minimum broadcast timeout; the Wi-SUN default is 3.</summary>
        [XmlIgnore]
        public byte DataMessageMaximumInterval { get; set; } = 3;

        /// <summary>Gets or sets the exponent defining the RPL DIO minimum interval as two to this power in milliseconds.</summary>
        [XmlIgnore]
        public byte DefaultDioIntervalMinimum { get; set; }

        /// <summary>Gets or sets the number of doublings of the RPL DIO minimum interval, from 1 through 8.</summary>
        [XmlIgnore]
        public byte DefaultDioIntervalDoublings { get; set; }

        /// <summary>Gets or sets the regulatory domain and operating class selecting the regional PHY settings.</summary>
        [XmlIgnore]
        public GXWiSunChannelPlan ChannelPlan { get; set; } = new GXWiSunChannelPlan();

        /// <summary>Gets or sets the fixed-channel or hopping algorithm used by the transmitting node.</summary>
        [XmlIgnore]
        public WiSunChannelFunction ChannelFunction { get; set; }

        /// <summary>Gets or sets the mutually exclusive null, range-list or bit-mask exclusions from the hopping sequence.</summary>
        [XmlIgnore]
        public GXWiSunExcludedChannels ExcludedChannels { get; set; } = new GXWiSunExcludedChannels();

        /// <summary>Gets or sets the Wi-SUN join procedure state; applications exchange traffic only in the operational state.</summary>
        [XmlIgnore]
        public WiSunJoinState JoinState { get; set; }

        /// <summary>Gets or sets the permanent country-specific channel restrictions for the configured channel plan.</summary>
        [XmlIgnore]
        public GXWiSunChannelExclusions RegulatoryChannelExclusions { get; set; } = new GXWiSunChannelExclusions();

        /// <summary>Returns the logical name followed by typed attribute values in COSEM order.</summary>
        /// <returns>The current attribute values.</returns>
        public override object[] GetValues()
        {
            return [LogicalName, NetworkName, RoutingMethod, PanId, DiscoveryMinimumInterval, DiscoveryMaximumInterval, DataMessageMinimumInterval, DataMessageMaximumInterval, DefaultDioIntervalMinimum, DefaultDioIntervalDoublings, ChannelPlan, ChannelFunction, ExcludedChannels, JoinState, RegulatoryChannelExclusions];
        }

        /// <summary>Builds a request to return the Wi-SUN join state to initialization.</summary>
        /// <param name="client">The client used to encode the action request.</param>
        /// <returns>The request frames that the caller sends to the device.</returns>
        public byte[][] ResetJoinState(GXDLMSClient client)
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
            for (int index = 2; index <= 15; ++index)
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
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemNetworkName, Properties.Resources.CosemRoutingMethod, Properties.Resources.CosemPanId, Properties.Resources.CosemDiscoveryMinimumInterval, Properties.Resources.CosemDiscoveryMaximumInterval, Properties.Resources.CosemDataMessageMinimumInterval, Properties.Resources.CosemDataMessageMaximumInterval, Properties.Resources.CosemDefaultDioIntervalMinimum, Properties.Resources.CosemDefaultDioIntervalDoublings, Properties.Resources.CosemChannelPlan, Properties.Resources.CosemChannelFunction, Properties.Resources.CosemExcludedChannels, Properties.Resources.CosemJoinState, Properties.Resources.CosemRegulatoryChannelExclusions];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [Properties.Resources.CosemResetJoinState];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 15;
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
                2 => DataType.OctetString,
                3 => DataType.Enum,
                4 => DataType.UInt16,
                5 => DataType.UInt8,
                6 => DataType.UInt8,
                7 => DataType.UInt8,
                8 => DataType.UInt8,
                9 => DataType.UInt8,
                10 => DataType.UInt8,
                11 => DataType.Structure,
                12 => DataType.Enum,
                13 => GXDLMSConverter.GetDLMSDataType(ExcludedChannels.ToValue()),
                14 => DataType.Enum,
                15 => DataType.Structure,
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
                2 => NetworkName,
                3 => new GXEnum((byte)RoutingMethod),
                4 => PanId,
                5 => DiscoveryMinimumInterval,
                6 => DiscoveryMaximumInterval,
                7 => DataMessageMinimumInterval,
                8 => DataMessageMaximumInterval,
                9 => DefaultDioIntervalMinimum,
                10 => DefaultDioIntervalDoublings,
                11 => ChannelPlan.ToStructure(),
                12 => new GXEnum((byte)ChannelFunction),
                13 => ExcludedChannels.ToValue(),
                14 => new GXEnum((byte)JoinState),
                15 => RegulatoryChannelExclusions.ToStructure(),
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex),
            };
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > 15)
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
            object value = GetNativeValue(e.Index);
            DataType type = GetDataType(e.Index);
            if (type == DataType.Array || type == DataType.Structure || e.Index == 13)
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
                    case 2: NetworkName = (byte[])e.Value;
                        break;
                    case 3: RoutingMethod = (WiSunRoutingMethod)Convert.ToByte(e.Value);
                        break;
                    case 4: PanId = Convert.ToUInt16(e.Value);
                        break;
                    case 5: DiscoveryMinimumInterval = Convert.ToByte(e.Value);
                        break;
                    case 6: DiscoveryMaximumInterval = Convert.ToByte(e.Value);
                        break;
                    case 7: DataMessageMinimumInterval = Convert.ToByte(e.Value);
                        break;
                    case 8: DataMessageMaximumInterval = Convert.ToByte(e.Value);
                        break;
                    case 9: DefaultDioIntervalMinimum = Convert.ToByte(e.Value);
                        break;
                    case 10: DefaultDioIntervalDoublings = Convert.ToByte(e.Value);
                        break;
                    case 11: ChannelPlan = GXWiSunChannelPlan.FromStructure(e.Value);
                        break;
                    case 12: ChannelFunction = (WiSunChannelFunction)Convert.ToByte(e.Value);
                        break;
                    case 13: ExcludedChannels = GXWiSunExcludedChannels.FromValue(e.Value);
                        break;
                    case 14: JoinState = (WiSunJoinState)Convert.ToByte(e.Value);
                        break;
                    case 15: RegulatoryChannelExclusions = GXWiSunChannelExclusions.FromStructure(e.Value);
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
                JoinState = WiSunJoinState.Initialization;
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
            NetworkName = (byte[])reader.ReadElementContentAsObject("NetworkName", null, null, 0);
            RoutingMethod = (WiSunRoutingMethod)Convert.ToByte(reader.ReadElementContentAsObject("RoutingMethod", null, null, 0));
            PanId = Convert.ToUInt16(reader.ReadElementContentAsObject("PanId", null, null, 0));
            DiscoveryMinimumInterval = Convert.ToByte(reader.ReadElementContentAsObject("DiscoveryMinimumInterval", null, null, 0));
            DiscoveryMaximumInterval = Convert.ToByte(reader.ReadElementContentAsObject("DiscoveryMaximumInterval", null, null, 0));
            DataMessageMinimumInterval = Convert.ToByte(reader.ReadElementContentAsObject("DataMessageMinimumInterval", null, null, 0));
            DataMessageMaximumInterval = Convert.ToByte(reader.ReadElementContentAsObject("DataMessageMaximumInterval", null, null, 0));
            DefaultDioIntervalMinimum = Convert.ToByte(reader.ReadElementContentAsObject("DefaultDioIntervalMinimum", null, null, 0));
            DefaultDioIntervalDoublings = Convert.ToByte(reader.ReadElementContentAsObject("DefaultDioIntervalDoublings", null, null, 0));
            ChannelPlan = GXWiSunChannelPlan.FromStructure(reader.ReadElementContentAsObject("ChannelPlan", null, null, 0));
            ChannelFunction = (WiSunChannelFunction)Convert.ToByte(reader.ReadElementContentAsObject("ChannelFunction", null, null, 0));
            ExcludedChannels = GXWiSunExcludedChannels.FromValue(reader.ReadElementContentAsObject("ExcludedChannels", null, null, 0));
            JoinState = (WiSunJoinState)Convert.ToByte(reader.ReadElementContentAsObject("JoinState", null, null, 0));
            RegulatoryChannelExclusions = GXWiSunChannelExclusions.FromStructure(reader.ReadElementContentAsObject("RegulatoryChannelExclusions", null, null, 0));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementObject("NetworkName", GetNativeValue(2), GetDataType(2), GetDataType(2));
            writer.WriteElementObject("RoutingMethod", GetNativeValue(3), GetDataType(3), GetDataType(3));
            writer.WriteElementObject("PanId", GetNativeValue(4), GetDataType(4), GetDataType(4));
            writer.WriteElementObject("DiscoveryMinimumInterval", GetNativeValue(5), GetDataType(5), GetDataType(5));
            writer.WriteElementObject("DiscoveryMaximumInterval", GetNativeValue(6), GetDataType(6), GetDataType(6));
            writer.WriteElementObject("DataMessageMinimumInterval", GetNativeValue(7), GetDataType(7), GetDataType(7));
            writer.WriteElementObject("DataMessageMaximumInterval", GetNativeValue(8), GetDataType(8), GetDataType(8));
            writer.WriteElementObject("DefaultDioIntervalMinimum", GetNativeValue(9), GetDataType(9), GetDataType(9));
            writer.WriteElementObject("DefaultDioIntervalDoublings", GetNativeValue(10), GetDataType(10), GetDataType(10));
            writer.WriteElementObject("ChannelPlan", GetNativeValue(11), GetDataType(11), GetDataType(11));
            writer.WriteElementObject("ChannelFunction", GetNativeValue(12), GetDataType(12), GetDataType(12));
            writer.WriteElementObject("ExcludedChannels", GetNativeValue(13), GetDataType(13), GetDataType(13));
            writer.WriteElementObject("JoinState", GetNativeValue(14), GetDataType(14), GetDataType(14));
            writer.WriteElementObject("RegulatoryChannelExclusions", GetNativeValue(15), GetDataType(15), GetDataType(15));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
