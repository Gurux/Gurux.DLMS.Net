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
using System.ComponentModel;
using System.Xml.Serialization;
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object configures the meter's HDLC communication port. It defines the line speed, addressing, frame limits and timeouts used for a serial connection.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when matching a reading application's serial settings to a meter or adjusting frame sizes for a constrained link.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability depends on the object version reported by the meter (version 0: attributes 1-9; version 1: attributes 1-9). Use the version-specific descriptions above when an attribute's meaning or representation differs.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSIecHdlcSetup" />.</para>
    /// <para>COSEM interface class 23.</para>
    /// </remarks>
    public class GXDLMSHdlcSetup : GXDLMSObject, IGXDLMSBase
    {
        byte windowSizeTransmit = 1, windowSizeReceive = 1;
        UInt16 maximumInfoLengthTransmit = 128, maximumInfoLengthReceive = 128;

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSHdlcSetup" /> class.
        /// </summary>
        public GXDLMSHdlcSetup()
        : this("0.0.22.0.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSHdlcSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSHdlcSetup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSHdlcSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSHdlcSetup(string ln, ushort sn)
        : base(ObjectType.IecHdlcSetup, ln, sn)
        {
            CommunicationSpeed = BaudRate.Baudrate9600;
            WindowSizeReceive = WindowSizeTransmit = 1;
            MaximumInfoLengthTransmit = MaximumInfoLengthReceive = 128;
            InactivityTimeout = 120;
            InterCharachterTimeout = 30;
            Version = 1;
        }

        /// <summary>
        /// <para>Sets the port's communication rate. Another protocol's entry procedure may override this rate.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Communication speed).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(BaudRate.Baudrate9600)]
        public BaudRate CommunicationSpeed
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how many frames the meter may send before receiving an acknowledgement. Connection setup can negotiate another value.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Window size transmit).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(1)]
        public byte WindowSizeTransmit
        {
            get
            {
                return windowSizeTransmit;
            }
            set
            {
                if (value > 7)
                {
                    throw new ArgumentOutOfRangeException(nameof(WindowSizeTransmit));
                }
                windowSizeTransmit = value;
            }
        }

        /// <summary>
        /// <para>Sets how many frames the meter may receive before sending an acknowledgement. Connection setup can negotiate another value.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Window size receive).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(1)]
        public byte WindowSizeReceive
        {
            get
            {
                return windowSizeReceive;
            }
            set
            {
                if (value > 7)
                {
                    throw new ArgumentOutOfRangeException(nameof(WindowSizeReceive));
                }
                windowSizeReceive = value;
            }
        }

        /// <summary>
        /// <para><b>Maximum information length transmit (version 0)</b></para>
        /// <para>Limits the information field in transmitted frames to 32-128 bytes. A smaller size can be agreed during connection setup.</para>
        /// <para><b>Maximum information length transmit (version 1)</b></para>
        /// <para>Limits the information field in transmitted frames to 32-2030 bytes. A smaller size can be agreed during connection setup.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Maximum information length transmit).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(128)]
        public UInt16 MaximumInfoLengthTransmit
        {
            get
            {
                return maximumInfoLengthTransmit;
            }
            set
            {
                if (value > 2030)
                {
                    throw new ArgumentOutOfRangeException(nameof(MaximumInfoLengthTransmit));
                }
                maximumInfoLengthTransmit = value;
            }
        }

        /// <summary>
        /// <para><b>Maximum information length receive (version 0)</b></para>
        /// <para>Limits the information field in received frames to 32-128 bytes. A smaller size can be agreed during connection setup.</para>
        /// <para><b>Maximum information length receive (version 1)</b></para>
        /// <para>Limits the information field in received frames to 32-2030 bytes. A smaller size can be agreed during connection setup.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Maximum information length receive).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(128)]
        public UInt16 MaximumInfoLengthReceive
        {
            get
            {
                return maximumInfoLengthReceive;
            }
            set
            {
                if (value > 2030)
                {
                    throw new ArgumentOutOfRangeException(nameof(MaximumInfoLengthReceive));
                }
                maximumInfoLengthReceive = value;
            }
        }

        /// <summary>
        /// <para><b>Intercharacter timeout (version 0)</b></para>
        /// <para>Sets the gap in milliseconds after which received bytes are treated as a complete frame. The configured range is 20-1000 milliseconds.</para>
        /// <para><b>Intercharacter timeout (version 1)</b></para>
        /// <para>Sets the gap in milliseconds after which received bytes are treated as a complete frame. The configured range is 20-6000 milliseconds.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Intercharacter timeout).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(30)]
        public int InterCharachterTimeout
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how many seconds without a received frame cause disconnection. Zero disables this timeout.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Inactivity timeout).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(120)]
        public int InactivityTimeout
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Holds the physical HDLC address used to reach the device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Device address).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(0)]
        public int DeviceAddress
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, CommunicationSpeed,
                              WindowSizeTransmit, WindowSizeReceive,
                              MaximumInfoLengthTransmit, MaximumInfoLengthReceive,
                              InterCharachterTimeout, InactivityTimeout, DeviceAddress
                            };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = new List<int>();
            //LN is static and read only once.
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                attributes.Add(1);
            }
            //CommunicationSpeed
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            //WindowSizeTransmit
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //WindowSizeReceive
            if (all || !base.IsRead(4))
            {
                attributes.Add(4);
            }
            //MaximumInfoLengthTransmit
            if (all || !base.IsRead(5))
            {
                attributes.Add(5);
            }
            //MaximumInfoLengthReceive
            if (all || !base.IsRead(6))
            {
                attributes.Add(6);
            }
            //InterCharachterTimeout
            if (all || !base.IsRead(7))
            {
                attributes.Add(7);
            }
            //InactivityTimeout
            if (all || !base.IsRead(8))
            {
                attributes.Add(8);
            }
            //DeviceAddress
            if (all || !base.IsRead(9))
            {
                attributes.Add(9);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             "Communication Speed",
                             "Window Size Transmit",
                             "Window Size Receive",
                             "Maximum Info Length Transmit",
                             "Maximum Info Length Receive",
                             "InterCharachter Timeout",
                             "Inactivity Timeout",
                             "Device Address"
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
            return 1;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 9;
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
                return DataType.UInt8;
            }
            if (index == 4)
            {
                return DataType.UInt8;
            }
            if (index == 5)
            {
                return DataType.UInt16;
            }
            if (index == 6)
            {
                return DataType.UInt16;
            }
            if (index == 7)
            {
                return DataType.UInt16;
            }
            if (index == 8)
            {
                return DataType.UInt16;
            }
            if (index == 9)
            {
                return DataType.UInt16;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            object ret;
            switch (e.Index)
            {
                case 1:
                    ret = GXCommon.LogicalNameToBytes(LogicalName);
                    break;
                case 2:
                    ret = CommunicationSpeed;
                    break;
                case 3:
                    ret = WindowSizeTransmit;
                    break;
                case 4:
                    ret = WindowSizeReceive;
                    break;
                case 5:
                    ret = MaximumInfoLengthTransmit;
                    break;
                case 6:
                    ret = MaximumInfoLengthReceive;
                    break;
                case 7:
                    ret = InterCharachterTimeout;
                    break;
                case 8:
                    ret = InactivityTimeout;
                    break;
                case 9:
                    ret = DeviceAddress;
                    break;
                default:
                    ret = null;
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return ret;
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
                CommunicationSpeed = (BaudRate)Convert.ToInt32(e.Value);
            }
            else if (e.Index == 3)
            {
                WindowSizeTransmit = Convert.ToByte(e.Value);
            }
            else if (e.Index == 4)
            {
                WindowSizeReceive = Convert.ToByte(e.Value);
            }
            else if (e.Index == 5)
            {
                MaximumInfoLengthTransmit = Convert.ToUInt16(e.Value);
            }
            else if (e.Index == 6)
            {
                MaximumInfoLengthReceive = Convert.ToUInt16(e.Value);
            }
            else if (e.Index == 7)
            {
                InterCharachterTimeout = Convert.ToInt32(e.Value);
            }
            else if (e.Index == 8)
            {
                InactivityTimeout = Convert.ToInt32(e.Value);
            }
            else if (e.Index == 9)
            {
                DeviceAddress = Convert.ToInt32(e.Value);
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            CommunicationSpeed = (BaudRate)reader.ReadElementContentAsInt("Speed");
            WindowSizeTransmit = (byte)reader.ReadElementContentAsInt("WindowSizeTx");
            WindowSizeReceive = (byte)reader.ReadElementContentAsInt("WindowSizeRx");
            MaximumInfoLengthTransmit = (UInt16)reader.ReadElementContentAsInt("MaximumInfoLengthTx");
            MaximumInfoLengthReceive = (UInt16)reader.ReadElementContentAsInt("MaximumInfoLengthRx");
            InterCharachterTimeout = reader.ReadElementContentAsInt("InterCharachterTimeout");
            InactivityTimeout = reader.ReadElementContentAsInt("InactivityTimeout");
            DeviceAddress = reader.ReadElementContentAsInt("DeviceAddress");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Speed", (int)CommunicationSpeed, (int)BaudRate.Baudrate9600);
            writer.WriteElementString("WindowSizeTx", WindowSizeTransmit, 1);
            writer.WriteElementString("WindowSizeRx", WindowSizeReceive, 1);
            writer.WriteElementString("MaximumInfoLengthTx", MaximumInfoLengthTransmit, 0x80);
            writer.WriteElementString("MaximumInfoLengthRx", MaximumInfoLengthReceive, 0x80);
            writer.WriteElementString("InterCharachterTimeout", InterCharachterTimeout, 30);
            writer.WriteElementString("InactivityTimeout", InactivityTimeout, 120);
            writer.WriteElementString("DeviceAddress", DeviceAddress, 0);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
