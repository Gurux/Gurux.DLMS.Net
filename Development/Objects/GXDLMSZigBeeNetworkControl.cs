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

    /// <summary>Controls ZigBee PAN commissioning and authorized device management and reports device diagnostics.</summary>
    /// <remarks>Initializes the protocol attributes with standard defaults.</remarks>
    /// <param name="ln">Six-component logical name.</param>
    /// <param name="sn">Short name address.</param>
    public class GXDLMSZigBeeNetworkControl(string ln, ushort sn) : GXDLMSObject(ObjectType.ZigBeeNetworkControl, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        public GXDLMSZigBeeNetworkControl() : this("0.0.30.3.0.255", 0)
        {
        }

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        /// <param name="ln">Six-component logical name.</param>
        public GXDLMSZigBeeNetworkControl(string ln) : this(ln, 0)
        {
        }

        /// <summary>Whether new devices may join the network.</summary>
        [XmlIgnore]
        public bool EnableDisableJoining { get; set; } = false;

        /// <summary>Seconds during which joining is permitted.</summary>
        [XmlIgnore]
        public ushort JoinTimeout { get; set; } = 60;

        /// <summary>Currently authorized device diagnostics.</summary>
        [XmlIgnore]
        public List<GXDLMSZigBeeActiveDevice> ActiveDevices { get; set; } = [];

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, EnableDisableJoining, JoinTimeout, ActiveDevices];
        }

        /// <summary>Authorizes a device to join the PAN using a preconfigured link key or installation code.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <param name="ieeeAddress">Eight-octet device IEEE address.</param>
        /// <param name="keyType">Zero for link key, one for install code.</param>
        /// <param name="key">Link key or install code, at most sixteen octets.</param>
        /// <param name="deviceType">COSEM ZigBee device classification.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] RegisterDevice(GXDLMSClient client, byte[] ieeeAddress, byte keyType, byte[] key, byte deviceType)
        {
            return client.Method(this, 1, EncodeStructure([ieeeAddress, new GXEnum(keyType), key, new GXEnum(deviceType)]), DataType.Structure);
        }

        /// <summary>Requests that the identified device leave the ZigBee network.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <param name="data">Eight-octet IEEE address of the device to remove.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] UnregisterDevice(GXDLMSClient client, byte[] data)
        {
            return client.Method(this, 2, data, DataType.OctetString);
        }

        /// <summary>Requests that all authorized devices leave the ZigBee network.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] UnregisterAllDevices(GXDLMSClient client)
        {
            return client.Method(this, 3, (sbyte)0, DataType.Int8);
        }

        /// <summary>Requests a PAN backup and returns an action response describing the PAN and backed-up device keys.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] BackupPan(GXDLMSClient client)
        {
            return client.Method(this, 4, (sbyte)0, DataType.Int8);
        }

        /// <summary>Restores a PAN from its extended identifier and device trust-center link key hashes.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <param name="extendedPanId">Eight-octet PAN identifier.</param>
        /// <param name="devices">Device addresses and hashed trust center link keys.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] RestorePan(GXDLMSClient client, byte[] extendedPanId, IEnumerable<GXDLMSZigBeeBackupDevice> devices)
        {
            GXArray values = [];
            foreach (GXDLMSZigBeeBackupDevice device in devices)
            {
                values.Add(new GXStructure { device.MacAddress, device.HashedTrustCenterLinkKey });
            }
            return client.Method(this, 5, EncodeStructure([extendedPanId, values]), DataType.Structure);
        }

        /// <summary>Requests an on-site identification indication from the addressed device.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <param name="data">Eight-octet IEEE address of the device to identify.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] IdentifyDevice(GXDLMSClient client, byte[] data)
        {
            return client.Method(this, 6, data, DataType.OctetString);
        }

        /// <summary>Removes the addressed device mirror using companion-specific cleanup controls.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <param name="macAddress">Eight-octet mirrored device address.</param>
        /// <param name="mirrorControl">Companion-specific mirror removal controls.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] RemoveMirror(GXDLMSClient client, byte[] macAddress, GXBitString mirrorControl)
        {
            return client.Method(this, 7, EncodeStructure([macAddress, mirrorControl]), DataType.Structure);
        }

        /// <summary>Requests generation and propagation of a new network key to all PAN devices.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] UpdateNetworkKey(GXDLMSClient client)
        {
            return client.Method(this, 8, (sbyte)0, DataType.Int8);
        }

        /// <summary>Requests a new link key and propagation to the addressed device.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <param name="data">Eight-octet IEEE address of the device receiving the new link key.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] UpdateLinkKey(GXDLMSClient client, byte[] data)
        {
            return client.Method(this, 9, data, DataType.OctetString);
        }

        /// <summary>Creates a ZigBee PAN using the associated SAS startup configuration.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] CreatePan(GXDLMSClient client)
        {
            return client.Method(this, 10, (sbyte)0, DataType.Int8);
        }

        /// <summary>Destroys the PAN, disables the ZigBee radio, and removes associated settings.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] RemovePan(GXDLMSClient client)
        {
            return client.Method(this, 11, (sbyte)0, DataType.Int8);
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = [];
            for (int index = 1; index <= 4; ++index)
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
            return 4;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 11;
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
                2 => DataType.Boolean,
                3 => DataType.UInt16,
                4 => DataType.Array,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex, nameof(index)),
            };
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemEnableDisableJoining, Properties.Resources.CosemJoinTimeout, Properties.Resources.CosemActiveDevices];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [Properties.Resources.CosemRegisterDevice, Properties.Resources.CosemUnregisterDevice, Properties.Resources.CosemUnregisterAllDevices, Properties.Resources.CosemBackupPan, Properties.Resources.CosemRestorePan, Properties.Resources.CosemIdentifyDevice, Properties.Resources.CosemRemoveMirror, Properties.Resources.CosemUpdateNetworkKey, Properties.Resources.CosemUpdateLinkKey, Properties.Resources.CosemCreatePan, Properties.Resources.CosemRemovePan];
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1: return GXCommon.LogicalNameToBytes(LogicalName);
                case 2: return EnableDisableJoining;
                case 3: return JoinTimeout;
                case 4: return EncodeDevices(settings);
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
                case 2: EnableDisableJoining = Convert.ToBoolean(e.Value);
                    break;
                case 3: JoinTimeout = Convert.ToUInt16(e.Value);
                    break;
                case 4: DecodeDevices(e.Value);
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
            EnableDisableJoining = reader.ReadElementContentAsInt("EnableDisableJoining") != 0;
            JoinTimeout = (ushort)reader.ReadElementContentAsInt("JoinTimeout");
            DecodeDevices(reader.ReadElementContentAsObject("ActiveDevices", new GXArray(), null, 0));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("EnableDisableJoining", EnableDisableJoining);
            writer.WriteElementString("JoinTimeout", JoinTimeout);
            writer.WriteElementObject("ActiveDevices", DeviceValues());
        }


        /// <summary>Converts active diagnostics into typed wire structures.</summary>
        /// <returns>Array of active_device structures.</returns>
        private GXArray DeviceValues()
        {
            GXArray values = [];
            foreach (GXDLMSZigBeeActiveDevice device in ActiveDevices ?? [])
            {
                values.Add(device.ToStructure());
            }
            return values;
        }

        /// <summary>Serializes the complete device array.</summary>
        /// <param name="settings">Current serialization settings.</param>
        /// <returns>AXDR array encoding.</returns>
        private byte[] EncodeDevices(GXDLMSSettings settings)
        {
            GXByteBuffer data = new();
            GXCommon.SetData(settings, data, DataType.Array, DeviceValues());
            return data.Array();
        }

        /// <summary>Restores typed device diagnostic records.</summary>
        /// <param name="value">Decoded active_device array.</param>
        private void DecodeDevices(object value)
        {
            ActiveDevices = [];
            if (value != null)
            {
                foreach (object item in (IEnumerable<object>)value)
                {
                    ActiveDevices.Add(GXDLMSZigBeeActiveDevice.FromStructure(item));
                }
            }
        }


        /// <summary>Encodes a structured network management action parameter.</summary>
        /// <param name="value">Typed COSEM action structure.</param>
        /// <returns>Encoded AXDR structure including its tag.</returns>
        private static byte[] EncodeStructure(GXStructure value)
        {
            GXByteBuffer data = new();
            GXCommon.SetData(null, data, DataType.Structure, value);
            return data.Array();
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
