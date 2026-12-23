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
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>Configures the speed and address of a device responding as an M-Bus slave.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, set a meter address so an M-Bus master can select it individually.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSMBusSlavePortSetup" />.</para>
    /// <para>COSEM interface class 25.</para>
    /// </remarks>
    public class GXDLMSMBusSlavePortSetup : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusSlavePortSetup" /> class.
        /// </summary>
        public GXDLMSMBusSlavePortSetup()
        : base(ObjectType.MBusSlavePortSetup)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusSlavePortSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSMBusSlavePortSetup(string ln)
        : base(ObjectType.MBusSlavePortSetup, ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusSlavePortSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSMBusSlavePortSetup(string ln, ushort sn)
        : base(ObjectType.MBusSlavePortSetup, ln, sn)
        {
        }

        /// <summary>
        /// <para>Selects the baud rate used when the port starts or returns to its default state.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Default Baud Rate).</para>
        /// </remarks>
        [XmlIgnore()]
        public BaudRate DefaultBaud
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the communication speed available for operation on the port.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Available Baud rate).</para>
        /// </remarks>
        [XmlIgnore()]
        public BaudRate AvailableBaud
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports whether an address has been assigned to the device since power up.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Address State).</para>
        /// </remarks>
        [XmlIgnore()]
        public AddressState AddressState
        {
            get;
            set;
        }


        /// <summary>
        /// <para>Contains the bus address used by the master to select this slave.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Bus Address).</para>
        /// </remarks>
        [XmlIgnore()]
        public int BusAddress
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new Object[] { LogicalName, DefaultBaud, AvailableBaud, AddressState, BusAddress };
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
            //DefaultBaud
            if (all || !IsRead(2))
            {
                attributes.Add(2);
            }
            //AvailableBaud
            if (all || !IsRead(3))
            {
                attributes.Add(3);
            }
            //AddressState
            if (all || !IsRead(4))
            {
                attributes.Add(4);
            }
            //BusAddress
            if (all || !IsRead(5))
            {
                attributes.Add(5);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Default Baud Rate",
                              "Available Baud rate", "Address State", "Bus Address"
                            };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 5;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            if (index == 1)
            {
                return DataType.OctetString;
            }
            if (index == 2)
            {
                return DataType.Enum;
            }
            if (index == 3)
            {
                return DataType.Enum;
            }
            if (index == 4)
            {
                return DataType.Enum;
            }
            if (index == 5)
            {
                return DataType.UInt8;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                return GXCommon.LogicalNameToBytes(LogicalName);
            }
            if (e.Index == 2)
            {
                return DefaultBaud;
            }
            if (e.Index == 3)
            {
                return AvailableBaud;
            }
            if (e.Index == 4)
            {
                return AddressState;
            }
            if (e.Index == 5)
            {
                return BusAddress;
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                LogicalName = GXCommon.ToLogicalName(e.Value);
            }
            else if (e.Index == 2)
            {
                if (e.Value == null)
                {
                    DefaultBaud = BaudRate.Baudrate300;
                }
                else
                {
                    DefaultBaud = (BaudRate)Convert.ToInt32(e.Value);
                }
            }
            else if (e.Index == 3)
            {
                if (e.Value == null)
                {
                    AvailableBaud = BaudRate.Baudrate300;
                }
                else
                {
                    AvailableBaud = (BaudRate)Convert.ToInt32(e.Value);
                }
            }
            else if (e.Index == 4)
            {
                if (e.Value == null)
                {
                    AddressState = AddressState.None;
                }
                else
                {
                    AddressState = (AddressState)Convert.ToInt32(e.Value);
                }
            }
            else if (e.Index == 5)
            {
                if (e.Value == null)
                {
                    BusAddress = 0;
                }
                else
                {
                    BusAddress = Convert.ToInt32(e.Value);
                }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            DefaultBaud = (BaudRate)reader.ReadElementContentAsInt("DefaultBaud");
            AvailableBaud = (BaudRate)reader.ReadElementContentAsInt("AvailableBaud");
            AddressState = (AddressState)reader.ReadElementContentAsInt("AddressState");
            BusAddress = reader.ReadElementContentAsInt("BusAddress");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("DefaultBaud", (int)DefaultBaud);
            writer.WriteElementString("AvailableBaud", (int)AvailableBaud);
            writer.WriteElementString("AddressState", (int)AddressState);
            writer.WriteElementString("BusAddress", BusAddress);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}