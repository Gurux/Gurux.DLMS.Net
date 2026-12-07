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
using Gurux.DLMS.Internal;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects.Enums;
using System.Net;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object holds the IPv4 network settings for a meter interface. It connects IP addressing and routing to the underlying communication link.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to assign a meter a fixed IPv4 address or enable automatic addressing on a local network.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSIp4Setup" />.</para>
    /// <para>COSEM interface class 42.</para>
    /// </remarks>
    public class GXDLMSIp4Setup : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIp4Setup" /> class.
        /// </summary>
        public GXDLMSIp4Setup()
        : this("0.0.25.1.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIp4Setup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSIp4Setup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIp4Setup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSIp4Setup(string ln, ushort sn)
        : base(ObjectType.Ip4Setup, ln, sn)
        {
        }

        /// <summary>
        /// <para>Identifies the setup object for the link that carries IPv4 traffic.</para>
        /// <para>For an Ethernet interface, the reference can identify the <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSMacAddressSetup">MAC address setup</see> object.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Data link layer reference).</para>
        /// </remarks>
        [XmlIgnore()]
        public string DataLinkLayerReference
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Holds the IPv4 address assigned to this interface.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (IP address).</para>
        /// </remarks>
        [XmlIgnore()]
        public IPAddress IPAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists multicast group addresses used by the interface to receive group traffic.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Multicast IP addresses).</para>
        /// </remarks>
        [XmlIgnore()]
        public IPAddress[] MulticastIPAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Holds optional IPv4 packet settings, with each option's type, length and data.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (IP options).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSIp4SetupIpOption[] IPOptions
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines which part of an IPv4 address identifies the local network.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Subnet mask).</para>
        /// </remarks>
        [XmlIgnore()]
        public IPAddress SubnetMask
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the router address used to reach destinations outside the local network.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Gateway IP address).</para>
        /// </remarks>
        [XmlIgnore()]
        public IPAddress GatewayIPAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects whether the interface obtains IPv4 configuration automatically through DHCP.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Use DHCP).</para>
        /// </remarks>
        [XmlIgnore()]
        public bool UseDHCP
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the preferred DNS server used to resolve host names.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Primary DNS address).</para>
        /// </remarks>
        [XmlIgnore()]
        public IPAddress PrimaryDNSAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets an additional DNS server for name resolution when the preferred server is unavailable.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (Secondary DNS address).</para>
        /// </remarks>
        [XmlIgnore()]
        public IPAddress SecondaryDNSAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Builds the request to invoke the add mc ip aaddress action.
        /// <para>Adds one multicast IP address to the multicast IP address array.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="address">New IP Address.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] AddMcIpAaddress(GXDLMSClient client, IPAddress address)
        {
            return client.Method(this, 1, FromAddressString(address));
        }

        /// <summary>
        /// Builds the request to invoke the delete mc ip aaddress action.
        /// <para>Removes a multicast IPv4 address from the multicast address list.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="address">Deleted IP Address.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] DeleteMcIpAaddress(GXDLMSClient client, IPAddress address)
        {
            return client.Method(this, 2, FromAddressString(address));
        }

        /// <summary>
        /// Builds the request to invoke the get mc ip address count action.
        /// <para>Requests the number of multicast IPv4 addresses.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="index">IP address index.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] GetMcIpAddressCount(GXDLMSClient client, byte index)
        {
            return client.Method(this, 3, index);
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, DataLinkLayerReference, IPAddress,
                              MulticastIPAddress, IPOptions, SubnetMask, GatewayIPAddress,
                              UseDHCP, PrimaryDNSAddress, SecondaryDNSAddress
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
            //DataLinkLayerReference
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            //IPAddress
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //MulticastIPAddress
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //IPOptions
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //SubnetMask
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //GatewayIPAddress
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //UseDHCP
            if (all || !base.IsRead(8))
            {
                attributes.Add(8);
            }
            //PrimaryDNSAddress
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //SecondaryDNSAddress
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             "Data LinkLayer Reference", "IP Address", "Multicast IP Address",
                             "IP Options", "Subnet Mask", "Gateway IP Address", "Use DHCP",
                             "Primary DNS Address", "Secondary DNS Address"
                            };

        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Add mc IP address", 
                "Delete mc IP address", 
                "Get nbof mc IP addresses" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 10;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 3;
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
                return DataType.OctetString;
            }
            if (index == 3)
            {
                return DataType.UInt32;
            }
            if (index == 4)
            {
                return DataType.Array;
            }
            if (index == 5)
            {
                return DataType.Array;
            }
            if (index == 6)
            {
                return DataType.UInt32;
            }
            if (index == 7)
            {
                return DataType.UInt32;
            }
            if (index == 8)
            {
                return DataType.Boolean;
            }
            if (index == 9)
            {
                return DataType.UInt32;
            }
            if (index == 10)
            {
                return DataType.UInt32;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <summary>
        /// Converts an IPv4 address to its unsigned 32-bit protocol representation.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The IPv4 address as an unsigned 32-bit protocol value.</returns>
        private static UInt32 FromAddressString(IPAddress value)
        {
            if (value == null)
            {
                return 0;
            }
            GXByteBuffer bb = new GXByteBuffer(value.GetAddressBytes());
            return bb.GetUInt32();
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
                return GXCommon.LogicalNameToBytes(DataLinkLayerReference);
            }
            if (e.Index == 3)
            {
                return FromAddressString(IPAddress);
            }
            if (e.Index == 4)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                if (MulticastIPAddress == null)
                {
                    //Object count is zero.
                    data.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(MulticastIPAddress.Length, data);
                    foreach (IPAddress it in MulticastIPAddress)
                    {
                        GXCommon.SetData(settings, data, DataType.UInt32, FromAddressString(it));
                    }
                }
                return data.Array();
            }
            if (e.Index == 5)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                if (IPOptions == null)
                {
                    //Object count is zero.
                    data.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(IPOptions.Length, data);
                    foreach (GXDLMSIp4SetupIpOption it in IPOptions)
                    {
                        data.SetUInt8((byte)DataType.Structure);
                        data.SetUInt8(3);
                        GXCommon.SetData(settings, data, DataType.UInt8, it.Type);
                        GXCommon.SetData(settings, data, DataType.UInt8, it.Length);
                        GXCommon.SetData(settings, data, DataType.OctetString, it.Data);
                    }
                }
                return data.Array();
            }
            if (e.Index == 6)
            {
                //If subnet mask is not given.
                return FromAddressString(SubnetMask);
            }
            if (e.Index == 7)
            {
                return FromAddressString(GatewayIPAddress);
            }
            if (e.Index == 8)
            {
                return this.UseDHCP;
            }
            if (e.Index == 9)
            {
                return FromAddressString(PrimaryDNSAddress);
            }
            if (e.Index == 10)
            {
                return FromAddressString(SecondaryDNSAddress);
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <summary>
        /// Converts a decoded IPv4 integer or address string to an IP address.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The IP address represented by the decoded value.</returns>
        private static IPAddress ToAddressString(object value)
        {
            if (value == null)
            {
                return null;
            }
            if (value is string)
            {
                return IPAddress.Parse((string)value);
            }
            GXByteBuffer bb = new GXByteBuffer();
            bb.Add(value);
            return new System.Net.IPAddress(bb.Array());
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
                DataLinkLayerReference = GXCommon.ToLogicalName(e.Value);
            }
            else if (e.Index == 3)
            {
                IPAddress = ToAddressString(e.Value);
            }
            else if (e.Index == 4)
            {
                List<IPAddress> data = new List<IPAddress>();
                if (e.Value is List<object>)
                {
                    foreach (object it in (List<object>)e.Value)
                    {
                        data.Add(ToAddressString(it));
                    }
                }
                else if (e.Value is UInt16[])
                {
                    //Some meters are returning wrong data here.
                    foreach (UInt16 it in (UInt16[])e.Value)
                    {
                        data.Add(ToAddressString(it));
                    }
                }
                MulticastIPAddress = data.ToArray();
            }
            else if (e.Index == 5)
            {
                List<GXDLMSIp4SetupIpOption> data = new List<GXDLMSIp4SetupIpOption>();
                if (e.Value is List<object>)
                {
                    foreach (List<object> it in (List<object>)e.Value)
                    {
                        GXDLMSIp4SetupIpOption item = new GXDLMSIp4SetupIpOption();
                        item.Type = (Ip4SetupIpOptionType)Convert.ToInt32(it[0]);
                        item.Length = Convert.ToByte(it[1]);
                        item.Data = (byte[])it[2];
                        data.Add(item);
                    }
                }
                IPOptions = data.ToArray();
            }
            else if (e.Index == 6)
            {
                SubnetMask = ToAddressString(e.Value);
            }
            else if (e.Index == 7)
            {
                GatewayIPAddress = ToAddressString(e.Value);
            }
            else if (e.Index == 8)
            {
                UseDHCP = Convert.ToBoolean(e.Value);
            }
            else if (e.Index == 9)
            {
                PrimaryDNSAddress = ToAddressString(e.Value);
            }
            else if (e.Index == 10)
            {
                SecondaryDNSAddress = ToAddressString(e.Value);
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }


        /// <summary>
        /// Parses an optional IPv4 address from persisted text.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The parsed IP address, or 0.0.0.0 when the text is null or empty.</returns>
        private static IPAddress GetIpaddress(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return IPAddress.Parse("0.0.0.0");
            }
            return IPAddress.Parse(value);
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            DataLinkLayerReference = reader.ReadElementContentAsString("DataLinkLayerReference");
            IPAddress = GetIpaddress(reader.ReadElementContentAsString("IPAddress"));
            List<IPAddress> list = new List<IPAddress>();
            if (reader.IsStartElement("MulticastIPAddress", true))
            {
                while (reader.IsStartElement("Value", false))
                {
                    list.Add(GetIpaddress(reader.ReadElementContentAsString("Value")));
                }
                reader.ReadEndElement("MulticastIPAddress");
            }
            MulticastIPAddress = list.ToArray();
            List<GXDLMSIp4SetupIpOption> ipOptions = new List<GXDLMSIp4SetupIpOption>();
            if (reader.IsStartElement("IPOptions", true))
            {
                while (reader.IsStartElement("IPOption", true))
                {
                    GXDLMSIp4SetupIpOption it = new GXDLMSIp4SetupIpOption();
                    it.Type = (Ip4SetupIpOptionType)reader.ReadElementContentAsInt("Type");
                    it.Length = (byte)reader.ReadElementContentAsInt("Length");
                    it.Data = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("Data"));
                    ipOptions.Add(it);
                }
                //OLD. This can remove in the future.
                while (reader.IsStartElement("IPOptions", true))
                {
                    GXDLMSIp4SetupIpOption it = new GXDLMSIp4SetupIpOption();
                    it.Type = (Ip4SetupIpOptionType)reader.ReadElementContentAsInt("Type");
                    it.Length = (byte)reader.ReadElementContentAsInt("Length");
                    it.Data = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("Data"));
                    ipOptions.Add(it);
                }
                reader.ReadEndElement("IPOptions");
            }
            IPOptions = ipOptions.ToArray();
            SubnetMask = GetIpaddress(reader.ReadElementContentAsString("SubnetMask"));
            GatewayIPAddress = GetIpaddress(reader.ReadElementContentAsString("GatewayIPAddress"));
            UseDHCP = reader.ReadElementContentAsInt("UseDHCP") != 0;
            PrimaryDNSAddress = GetIpaddress(reader.ReadElementContentAsString("PrimaryDNSAddress"));
            SecondaryDNSAddress = GetIpaddress(reader.ReadElementContentAsString("SecondaryDNSAddress"));
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("DataLinkLayerReference", DataLinkLayerReference);
            writer.WriteElementString("IPAddress", Convert.ToString(IPAddress));
            writer.WriteStartElement("MulticastIPAddress");
            if (MulticastIPAddress != null)
            {
                foreach (IPAddress it in MulticastIPAddress)
                {
                    writer.WriteElementString("Value", Convert.ToString(it));
                }
            }
            writer.WriteEndElement();
            writer.WriteStartElement("IPOptions");
            if (IPOptions != null)
            {
                foreach (GXDLMSIp4SetupIpOption it in IPOptions)
                {
                    writer.WriteStartElement("IPOption");
                    writer.WriteElementString("Type", (int)it.Type);
                    writer.WriteElementString("Length", it.Length);
                    writer.WriteElementString("Data", GXDLMSTranslator.ToHex(it.Data));
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteElementString("SubnetMask", Convert.ToString(SubnetMask));
            writer.WriteElementString("GatewayIPAddress", Convert.ToString(GatewayIPAddress));
            writer.WriteElementString("UseDHCP", UseDHCP);
            writer.WriteElementString("PrimaryDNSAddress", Convert.ToString(PrimaryDNSAddress));
            writer.WriteElementString("SecondaryDNSAddress", Convert.ToString(SecondaryDNSAddress));
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
