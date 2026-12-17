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

    /// <summary>Models LoRaWAN 1.0.3 joining, device class, regional settings and multicast receive sessions for COSEM class 128.</summary>
    /// <remarks>Initializes an instance with logical and short names.</remarks>
    /// <param name="ln">The six-component OBIS logical name.</param>
    /// <param name="sn">The short-name base address.</param>
    public class GXDLMSLoRaWanSetup(string ln, ushort sn) : GXDLMSObject(ObjectType.LoRaWanSetup, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSLoRaWanSetup() : this("0.0.25.14.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">The six-component OBIS logical name.</param>
        public GXDLMSLoRaWanSetup(string ln) : this(ln, 0)
        {
        }

        /// <summary>Gets or sets the device receive-window class reported by the network implementation.</summary>
        [XmlIgnore]
        public LoRaWanClass Class { get; set; }

        /// <summary>Gets or sets the current network joining state and prior-connection status.</summary>
        [XmlIgnore]
        public LoRaWanState State { get; set; }

        /// <summary>Gets or sets the read-only device transmission capability in dBm as reported by the modem.</summary>
        [XmlIgnore]
        public sbyte MaximumTransmitEirpSetting { get; set; }

        /// <summary>Gets or sets whether the network server may control device data rate and transmit power.</summary>
        [XmlIgnore]
        public bool AdaptiveDataRateMode { get; set; }

        /// <summary>Gets or sets the regulatory region selecting default radio channels, power and duty-cycle constraints.</summary>
        [XmlIgnore]
        public LoRaWanRegion RegionalParameters { get; set; }

        /// <summary>Gets or sets join request counts and elapsed times used to diagnose connection problems.</summary>
        [XmlIgnore]
        public GXLoRaWanDeviceOperation DeviceOperation { get; set; } = new GXLoRaWanDeviceOperation();

        /// <summary>Gets or sets the modem hardware, software, regional-parameter and protocol version identifiers.</summary>
        [XmlIgnore]
        public GXLoRaWanModemVersions ModemVersions { get; set; } = new GXLoRaWanModemVersions();

        /// <summary>Gets or sets the 32-bit network-assigned device address, which is zero while not joined.</summary>
        [XmlIgnore]
        public uint DeviceAddress { get; set; }

        /// <summary>Gets or sets the vendor-defined code selecting the joining algorithm, timing and data rate.</summary>
        [XmlIgnore]
        public byte JoinStrategy { get; set; }

        /// <summary>Gets or sets up to four multicast groups and their scheduled receive windows.</summary>
        [XmlIgnore]
        public List<GXLoRaWanMulticastParameters> MulticastParameters { get; set; } = [];

        /// <summary>Returns the logical name followed by typed attribute values in COSEM order.</summary>
        /// <returns>The current attribute values.</returns>
        public override object[] GetValues()
        {
            return [LogicalName, Class, State, MaximumTransmitEirpSetting, AdaptiveDataRateMode, RegionalParameters, DeviceOperation, ModemVersions, DeviceAddress, JoinStrategy, MulticastParameters];
        }

        /// <summary>Builds a request to initiate the LoRaWAN new-join procedure.</summary>
        /// <param name="client">The client used to encode the action request.</param>
        /// <returns>The request frames that the caller sends to the device.</returns>
        public byte[][] DisconnectFromNetwork(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0, DataType.Int8);
        }

        /// <summary>Builds a request to change the device class.</summary>
        /// <param name="client">The client used to encode the action request.</param>
        /// <param name="value">The requested protocol value.</param>
        /// <returns>The request frames that the caller sends to the device.</returns>
        public byte[][] ChangeClass(GXDLMSClient client, LoRaWanClass value)
        {
            return client.Method(this, 2, (byte)value, DataType.Enum);
        }

        /// <summary>Builds a request to change the region while disconnected.</summary>
        /// <param name="client">The client used to encode the action request.</param>
        /// <param name="value">The requested protocol value.</param>
        /// <returns>The request frames that the caller sends to the device.</returns>
        public byte[][] ChangeRegion(GXDLMSClient client, LoRaWanRegion value)
        {
            return client.Method(this, 3, (byte)value, DataType.Enum);
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> result = [];
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                result.Add(1);
            }
            for (int index = 2; index <= 11; ++index)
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
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemClass, Properties.Resources.CosemState, Properties.Resources.CosemMaximumTransmitEirpSetting, Properties.Resources.CosemAdaptiveDataRateMode, Properties.Resources.CosemRegionalParameters, Properties.Resources.CosemDeviceOperation, Properties.Resources.CosemModemVersions, Properties.Resources.CosemDeviceAddress, Properties.Resources.CosemJoinStrategy, Properties.Resources.CosemMulticastParameters];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [Properties.Resources.CosemDisconnectFromNetwork, Properties.Resources.CosemChangeClass, Properties.Resources.CosemChangeRegion];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 11;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 3;
        }

        /// <inheritdoc/>
        public override DataType GetDataType(int index)
        {
            return index switch
            {
                1 => DataType.OctetString,
                2 => DataType.Enum,
                3 => DataType.Enum,
                4 => DataType.Int8,
                5 => DataType.Boolean,
                6 => DataType.Enum,
                7 => DataType.Structure,
                8 => DataType.Structure,
                9 => DataType.UInt32,
                10 => DataType.Enum,
                11 => DataType.Array,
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
                2 => new GXEnum((byte)Class),
                3 => new GXEnum((byte)State),
                4 => MaximumTransmitEirpSetting,
                5 => AdaptiveDataRateMode,
                6 => new GXEnum((byte)RegionalParameters),
                7 => DeviceOperation.ToStructure(),
                8 => ModemVersions.ToStructure(),
                9 => DeviceAddress,
                10 => new GXEnum(JoinStrategy),
                11 => GXLpwanCodec.Array(MulticastParameters, item => item.ToStructure()),
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex),
            };
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > 11)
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
                    case 2: Class = (LoRaWanClass)Convert.ToByte(e.Value);
                        break;
                    case 3: State = (LoRaWanState)Convert.ToByte(e.Value);
                        break;
                    case 4: MaximumTransmitEirpSetting = Convert.ToSByte(e.Value);
                        break;
                    case 5: AdaptiveDataRateMode = Convert.ToBoolean(e.Value);
                        break;
                    case 6: RegionalParameters = (LoRaWanRegion)Convert.ToByte(e.Value);
                        break;
                    case 7: DeviceOperation = GXLoRaWanDeviceOperation.FromStructure(e.Value);
                        break;
                    case 8: ModemVersions = GXLoRaWanModemVersions.FromStructure(e.Value);
                        break;
                    case 9: DeviceAddress = Convert.ToUInt32(e.Value);
                        break;
                    case 10: JoinStrategy = Convert.ToByte(e.Value);
                        break;
                    case 11: MulticastParameters = GXLpwanCodec.List(e.Value, item => GXLoRaWanMulticastParameters.FromStructure(item));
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
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            Class = (LoRaWanClass)Convert.ToByte(reader.ReadElementContentAsObject("Class", null, null, 0));
            State = (LoRaWanState)Convert.ToByte(reader.ReadElementContentAsObject("State", null, null, 0));
            MaximumTransmitEirpSetting = Convert.ToSByte(reader.ReadElementContentAsObject("MaximumTransmitEirpSetting", null, null, 0));
            AdaptiveDataRateMode = Convert.ToBoolean(reader.ReadElementContentAsObject("AdaptiveDataRateMode", null, null, 0));
            RegionalParameters = (LoRaWanRegion)Convert.ToByte(reader.ReadElementContentAsObject("RegionalParameters", null, null, 0));
            DeviceOperation = GXLoRaWanDeviceOperation.FromStructure(reader.ReadElementContentAsObject("DeviceOperation", null, null, 0));
            ModemVersions = GXLoRaWanModemVersions.FromStructure(reader.ReadElementContentAsObject("ModemVersions", null, null, 0));
            DeviceAddress = Convert.ToUInt32(reader.ReadElementContentAsObject("DeviceAddress", null, null, 0));
            JoinStrategy = Convert.ToByte(reader.ReadElementContentAsObject("JoinStrategy", null, null, 0));
            object multicast;
            if (reader.IsStartElement("MulticastParameters", false) && !reader.HasTypeAttribute)
            {
                string hex = reader.ReadElementContentAsString("MulticastParameters");
                multicast = GXDLMSClient.GetValue(new GXByteBuffer(Gurux.DLMS.Internal.GXCommon.HexToBytes(hex)));
            }
            else
            {
                multicast = reader.ReadElementContentAsObject("MulticastParameters", null, null, 0);
            }
            MulticastParameters = GXLpwanCodec.List(multicast, item => GXLoRaWanMulticastParameters.FromStructure(item));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementObject("Class", GetNativeValue(2), GetDataType(2), GetDataType(2));
            writer.WriteElementObject("State", GetNativeValue(3), GetDataType(3), GetDataType(3));
            writer.WriteElementObject("MaximumTransmitEirpSetting", GetNativeValue(4), GetDataType(4), GetDataType(4));
            writer.WriteElementObject("AdaptiveDataRateMode", GetNativeValue(5), GetDataType(5), GetDataType(5));
            writer.WriteElementObject("RegionalParameters", GetNativeValue(6), GetDataType(6), GetDataType(6));
            writer.WriteElementObject("DeviceOperation", GetNativeValue(7), GetDataType(7), GetDataType(7));
            writer.WriteElementObject("ModemVersions", GetNativeValue(8), GetDataType(8), GetDataType(8));
            writer.WriteElementObject("DeviceAddress", GetNativeValue(9), GetDataType(9), GetDataType(9));
            writer.WriteElementObject("JoinStrategy", GetNativeValue(10), GetDataType(10), GetDataType(10));
            writer.WriteElementObject("MulticastParameters", GetNativeValue(11), GetDataType(11), GetDataType(11));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
