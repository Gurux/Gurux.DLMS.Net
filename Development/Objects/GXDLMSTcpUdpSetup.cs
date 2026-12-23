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
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object configures the transport endpoint used for meter communication over an IP network. It links the listening port to IP settings and defines connection limits.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when setting the port on which a meter accepts remote connections and deciding how long idle TCP sessions can remain open.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSTcpUdpSetup" />.</para>
    /// <para>COSEM interface class 41.</para>
    /// </remarks>
    public class GXDLMSTcpUdpSetup : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSTcpUdpSetup" /> class.
        /// </summary>
        public GXDLMSTcpUdpSetup()
        : this("0.0.25.0.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSTcpUdpSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSTcpUdpSetup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSTcpUdpSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSTcpUdpSetup(string ln, ushort sn)
        : base(ObjectType.TcpUdpSetup, ln, sn)
        {
            Port = 4059;
            InactivityTimeout = 180;
            MaximumSegmentSize = 576;
        }     

        /// <summary>
        /// <para>Sets the TCP or UDP listening port for meter communication, or the UDP endpoint used by CoAP.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Port).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(4059)]
        public int Port
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the IPv4 or IPv6 setup object that supplies the underlying network configuration.</para>
        /// <para>See <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSIp4Setup">IPv4 setup</see> and <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSIp6Setup">IPv6 setup</see> for the underlying interface settings.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (IP reference).</para>
        /// </remarks>
        [XmlIgnore()]
        public string IPReference
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Advertises the maximum TCP receive segment size to the other endpoint during connection establishment.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Maximum segment size).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(576)]
        public int MaximumSegmentSize
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits how many transport connections the meter can support at once.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Maximum simultaneous connections).</para>
        /// </remarks>
        [XmlIgnore()]
        public int MaximumSimultaneousConnections
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how many seconds without received traffic cause an idle TCP connection to close. Zero disables this timeout.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Inactivity timeout).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(180)]
        public int InactivityTimeout
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Port, IPReference,
                              MaximumSegmentSize, MaximumSimultaneousConnections,
                              InactivityTimeout
                            };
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
            //Port
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            //IPReference
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //MaximumSegmentSize
            if (all || !base.IsRead(4))
            {
                attributes.Add(4);
            }
            //MaximumSimultaneousConnections
            if (all || !base.IsRead(5))
            {
                attributes.Add(5);
            }
            //InactivityTimeout
            if (all || !base.IsRead(6))
            {
                attributes.Add(6);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Port", "IP Reference",
                              "Maximum Segment Size", "Maximum Simultaneous Connections", "Inactivity Timeout"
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
            return 6;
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
                return DataType.UInt16;
            }
            if (index == 3)
            {
                return DataType.OctetString;
            }
            if (index == 4)
            {
                return DataType.UInt16;
            }
            if (index == 5)
            {
                return DataType.UInt8;
            }
            if (index == 6)
            {
                return DataType.UInt16;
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
                return Port;
            }
            if (e.Index == 3)
            {
                return GXCommon.LogicalNameToBytes(IPReference);
            }
            if (e.Index == 4)
            {
                return MaximumSegmentSize;
            }
            if (e.Index == 5)
            {
                return MaximumSimultaneousConnections;
            }
            if (e.Index == 6)
            {
                return InactivityTimeout;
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
                Port = Convert.ToInt32(e.Value);
            }
            else if (e.Index == 3)
            {
                IPReference = GXCommon.ToLogicalName(e.Value);
            }
            else if (e.Index == 4)
            {
                MaximumSegmentSize = Convert.ToInt32(e.Value);
            }
            else if (e.Index == 5)
            {
                MaximumSimultaneousConnections = Convert.ToInt32(e.Value);
            }
            else if (e.Index == 6)
            {
                InactivityTimeout = Convert.ToInt32(e.Value);
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            Port = reader.ReadElementContentAsInt("Port");
            IPReference = reader.ReadElementContentAsString("IPReference");
            MaximumSegmentSize = reader.ReadElementContentAsInt("MaximumSegmentSize");
            MaximumSimultaneousConnections = reader.ReadElementContentAsInt("MaximumSimultaneousConnections");
            InactivityTimeout = reader.ReadElementContentAsInt("InactivityTimeout");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Port", Port);
            writer.WriteElementString("IPReference", IPReference);
            writer.WriteElementString("MaximumSegmentSize", MaximumSegmentSize);
            writer.WriteElementString("MaximumSimultaneousConnections", MaximumSimultaneousConnections);
            writer.WriteElementString("InactivityTimeout", InactivityTimeout);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }


        #endregion
    }
}
