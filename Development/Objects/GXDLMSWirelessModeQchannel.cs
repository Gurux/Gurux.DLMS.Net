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

namespace Gurux.DLMS.Objects
{

    /// <summary>
    /// Reports whether the device has been assigned an address since its last power-up.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum AddressState : byte
    {

        /// <summary>
        /// No address has been assigned since the device powered up.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        None,

        /// <summary>
        /// An address has been assigned. The member name retains the library's original spelling for compatibility.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        Assined
    }

    /// <summary>
    /// <para>Configures the device and group addressing used by a wireless mode Q communication channel.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, verify an assigned device address and its group address when individual requests work but group requests do not.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability in the supplied component help depends on the object version (version 0: attributes 1-4; version 1: attributes 1-4). Use the version-specific descriptions above where provided.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSWirelessModeQchannel" />.</para>
    /// <para>COSEM interface class 73.</para>
    /// </remarks>
    public class GXDLMSWirelessModeQchannel : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSWirelessModeQchannel" /> class.
        /// </summary>
        public GXDLMSWirelessModeQchannel()
        : this(null, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSWirelessModeQchannel" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSWirelessModeQchannel(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSWirelessModeQchannel" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSWirelessModeQchannel(string ln, ushort sn)
        : base(ObjectType.WirelessModeQchannel, ln, sn)
        {
            Version = 1;
        }

        /// <summary>
        /// <para>Reports whether the device has been assigned an address since power up.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Address State).</para>
        /// </remarks>
        [XmlIgnore()]
        public AddressState AddressState
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the current network address assigned to this device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Device Address).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] DeviceAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the group address to which the device responds when short form addressing is used.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Address Mask).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] AddressMask
        {
            get;
            set;
        }


        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, AddressState, DeviceAddress, AddressMask };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = new List<int>();
            //LN is static and read only once.
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                attributes.Add(1);
            }
            //AddressState
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //DeviceAddress
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //AddressMask
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), Properties.Resources.CosemAddressState, Properties.Resources.CosemDeviceAddress, Properties.Resources.CosemAddressMask };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 1;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 4;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            switch (index)
            {
                case 1:
                    return DataType.OctetString;
                case 2:
                    return DataType.Enum;
                case 3:
                    return DataType.OctetString;
                case 4:
                    return DataType.OctetString;
                default:
                    throw new ArgumentException(Properties.Resources.GetDataTypeFailedInvalidAttributeIndex);
            }
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    return AddressState;
                case 3:
                    return DeviceAddress;
                case 4:
                    return AddressMask;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2:
                    AddressState = (AddressState)Convert.ToInt32(e.Value);
                    break;
                case 3:
                    DeviceAddress = (byte[])e.Value;
                    break;
                case 4:
                    AddressMask = (byte[])e.Value;
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            AddressState = (AddressState)reader.ReadElementContentAsInt("AddressState");
            DeviceAddress = GXCommon.HexToBytes(reader.ReadElementContentAsString("DeviceAddress"));
            AddressMask = GXCommon.HexToBytes(reader.ReadElementContentAsString("AddressMask"));
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("AddressState", (int)AddressState);
            writer.WriteElementString("DeviceAddress", GXCommon.ToHex(DeviceAddress, false));
            writer.WriteElementString("AddressMask", GXCommon.ToHex(AddressMask, false));
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
