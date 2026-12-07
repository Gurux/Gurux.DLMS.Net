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
using System.Text;

namespace Gurux.DLMS.Objects
{   
    /// <summary>
    /// <para>This object holds IPv6 addressing and network behavior for a meter interface. An interface can have several addresses and gateway entries.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to configure a meter on an IPv6 network and check how its addresses are assigned.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSIp6Setup" />.</para>
    /// <para>COSEM interface class 48.</para>
    /// </remarks>
    public class GXDLMSIp6Setup : GXDLMSObject, IGXDLMSBase
    {


        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIp6Setup" /> class.
        /// </summary>
        public GXDLMSIp6Setup()
        : this("0.0.25.7.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIp6Setup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSIp6Setup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIp6Setup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSIp6Setup(string ln, ushort sn)
        : base(ObjectType.Ip6Setup, ln, sn)
        {
        }

        /// <summary>
        /// <para>Identifies the setup object for the link that carries IPv6 traffic.</para>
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
        /// <para>Selects how IPv6 addresses are obtained, such as automatic configuration, DHCPv6 or manual settings.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Address configuration mode).</para>
        /// </remarks>
        [XmlIgnore()]
        public AddressConfigMode AddressConfigMode
        {
            get;
            set;
        }


        /// <summary>
        /// <para>Lists the interface's individual IPv6 addresses, including local or global addresses.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Unicast IP addresses).</para>
        /// </remarks>
        [XmlIgnore()]
        public IPAddress[] UnicastIPAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the IPv6 multicast groups used by the interface.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Multicast IP addresses).</para>
        /// </remarks>
        [XmlIgnore()]
        public IPAddress[] MulticastIPAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists IPv6 router addresses used to reach other networks.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Gateway IP addresses).</para>
        /// </remarks>
        [XmlIgnore()]
        public IPAddress[] GatewayIPAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the preferred IPv6 DNS server for resolving host names.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Primary DNS address).</para>
        /// </remarks>
        [XmlIgnore()]
        public IPAddress PrimaryDNSAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets an additional IPv6 DNS server for name resolution.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Secondary DNS address).</para>
        /// </remarks>
        [XmlIgnore()]
        public IPAddress SecondaryDNSAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the IPv6 traffic class field used to identify traffic treatment or priority.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Traffic class).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte TrafficClass
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the maximum router solicitation retries, the wait between retries and the interval for sending router advertisements.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (Neighbor discovery setup).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXNeighborDiscoverySetup[] NeighborDiscoverySetup
        {
            get;
            set;
        }

        /// <summary>
        /// Builds the request to invoke the add address action.
        /// <para>Add IPv6 address.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="type">Address type.</param>
        /// <param name="address">IP v6 Address to add.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] AddAddress(GXDLMSClient client, IPv6AddressType type, IPAddress address)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            GXCommon.SetData(null, bb, DataType.Enum, type);
            GXCommon.SetData(null, bb, DataType.OctetString, address.GetAddressBytes());
            return client.Method(this, 1, bb.Array(), DataType.Structure);
        }

        /// <summary>
        /// Builds the request to invoke the remove address action.
        /// <para>Remove IPv6 address.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="type">Address type.</param>
        /// <param name="address">IP v6 Address to remove.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] RemoveAddress(GXDLMSClient client, IPv6AddressType type, IPAddress address)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            GXCommon.SetData(null, bb, DataType.Enum, type);
            GXCommon.SetData(null, bb, DataType.OctetString, address.GetAddressBytes());
            return client.Method(this, 2, bb.Array(), DataType.Structure);
        }


        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, DataLinkLayerReference,
        AddressConfigMode, UnicastIPAddress, MulticastIPAddress,
        GatewayIPAddress, PrimaryDNSAddress, SecondaryDNSAddress,
        TrafficClass, NeighborDiscoverySetup};
        }
        #region IGXDLMSBase Members

        /// <summary>
        /// Remove address from the list.
        /// </summary>
        /// <param name="list">The IPv6 address list to update.</param>
        /// <param name="address">The IPv6 address to remove from the list.</param>
        private void Remove(List<IPAddress> list, IPAddress address)
        {
            foreach (IPAddress it in list)
            {
                if (it.Equals(address))
                {
                    list.Remove(it);
                    return;
                }
            }
            throw new Exception("IP address not found.");
        }

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            GXStructure val = (GXStructure)e.Parameters;
            IPv6AddressType type = (IPv6AddressType)Convert.ToByte(val[0]);
            IPAddress address = new IPAddress((byte[])val[1]);
            List<IPAddress> list;
            if (e.Index == 1)
            {
                switch (type)
                {
                    case IPv6AddressType.Unicast:
                        list = new List<IPAddress>();
                        if (UnicastIPAddress != null)
                        {
                            list.AddRange(UnicastIPAddress);
                        }
                        list.Add(address);
                        UnicastIPAddress = list.ToArray();
                        break;
                    case IPv6AddressType.Multicast:
                        list = new List<IPAddress>();
                        if (MulticastIPAddress != null)
                        {
                            list.AddRange(MulticastIPAddress);
                        }
                        list.Add(address);
                        MulticastIPAddress = list.ToArray();
                        break;
                    case IPv6AddressType.Gateway:
                        list = new List<IPAddress>();
                        if (GatewayIPAddress != null)
                        {
                            list.AddRange(GatewayIPAddress);
                        }
                        list.Add(address);
                        GatewayIPAddress = list.ToArray();
                        break;
                    default:
                        e.Error = ErrorCode.ReadWriteDenied;
                        break;
                }
            }
            else if (e.Index == 2)
            {
                switch (type)
                {
                    case IPv6AddressType.Unicast:
                        list = new List<IPAddress>(UnicastIPAddress);
                        Remove(list, address);
                        UnicastIPAddress = list.ToArray();
                        break;
                    case IPv6AddressType.Multicast:
                        list = new List<IPAddress>(MulticastIPAddress);
                        Remove(list, address);
                        MulticastIPAddress = list.ToArray();
                        break;
                    case IPv6AddressType.Gateway:
                        list = new List<IPAddress>(GatewayIPAddress);
                        Remove(list, address);
                        GatewayIPAddress = list.ToArray();
                        break;
                    default:
                        e.Error = ErrorCode.ReadWriteDenied;
                        break;
                }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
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
            //AddressConfigMode
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //UnicastIPAddress
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //MulticastIPAddress
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //GatewayIPAddress
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //PrimaryDNSAddress
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //SecondaryDNSAddress
            if (all || !base.IsRead(8))
            {
                attributes.Add(8);
            }
            //TrafficClass
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //NeighborDiscoverySetup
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
                             "Data LinkLayer Reference",
        "Address Config Mode", "Unicast IP Address", "Multicast IP Address",
        "Gateway IP Address", "Primary DNS Address", "Secondary DNS Address",
        "Traffic Class", "Neighbor Discovery Setup"};
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Add IP v6 address", "Remove IP v6 address" };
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
            return 2;
        }

        /// <inheritdoc />
        public override DataType GetUIDataType(int index)
        {
            if (index == 7 || index == 8)
            {
                //Primary and secondry address are shown as a string.
                return DataType.String;
            }
            return base.GetUIDataType(index);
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
                return DataType.Enum;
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
                return DataType.Array;
            }
            if (index == 7)
            {
                return DataType.OctetString;
            }
            if (index == 8)
            {
                return DataType.OctetString;
            }
            if (index == 9)
            {
                return DataType.UInt8;
            }
            if (index == 10)
            {
                return DataType.Array;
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
                return GXCommon.LogicalNameToBytes(DataLinkLayerReference);
            }
            if (e.Index == 3)
            {
                return AddressConfigMode;
            }
            if (e.Index == 4)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                if (UnicastIPAddress == null)
                {
                    //Object count is zero.
                    data.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(UnicastIPAddress.Length, data);
                    foreach (IPAddress it in UnicastIPAddress)
                    {
                        GXCommon.SetData(settings, data, DataType.OctetString, it.GetAddressBytes());
                    }
                }
                return data.Array();
            }
            if (e.Index == 5)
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
                        GXCommon.SetData(settings, data, DataType.OctetString, it.GetAddressBytes());
                    }
                }
                return data.Array();
            }
            if (e.Index == 6)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                if (GatewayIPAddress == null)
                {
                    //Object count is zero.
                    data.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(GatewayIPAddress.Length, data);
                    foreach (IPAddress it in GatewayIPAddress)
                    {
                        GXCommon.SetData(settings, data, DataType.OctetString, it.GetAddressBytes());
                    }
                }
                return data.Array();
            }
            if (e.Index == 7)
            {
                if (PrimaryDNSAddress == null)
                {
                    return null;
                }
                return PrimaryDNSAddress.GetAddressBytes();
            }
            if (e.Index == 8)
            {
                if (SecondaryDNSAddress == null)
                {
                    return null;
                }
                return SecondaryDNSAddress.GetAddressBytes();
            }
            if (e.Index == 9)
            {
                return TrafficClass;
            }
            if (e.Index == 10)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                if (NeighborDiscoverySetup == null)
                {
                    //Object count is zero.
                    data.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(NeighborDiscoverySetup.Length, data);
                    foreach (GXNeighborDiscoverySetup it in NeighborDiscoverySetup)
                    {
                        data.SetUInt8((byte)DataType.Structure);
                        data.SetUInt8(3);
                        GXCommon.SetData(settings, data, DataType.UInt8, it.MaxRetry);
                        GXCommon.SetData(settings, data, DataType.UInt16, it.RetryWaitTime);
                        GXCommon.SetData(settings, data, DataType.UInt32, it.SendPeriod);
                    }
                }
                return data.Array();
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <summary>
        /// Converts a decoded address byte array to an IPv6 address.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The IPv6 address represented by the decoded bytes.</returns>
        private static IPAddress ToIP6Address(object value)
        {
            if (value is IPAddress ip)
            {
                return ip;
            }
            if (value is string str)
            {
                if (str == string.Empty)
                {
                    return null;
                }
                return IPAddress.Parse(str);
            }
            if (value is GXByteBuffer bb)
            {
                value = bb.Array();
            }
            if (value is byte[] ba)
            {
                if (ba.Length == 0)
                {
                    return null;
                }
                if (ba.Length == 16)
                {
                    return new IPAddress(ba);
                }
                StringBuilder sb = new StringBuilder();
                for (int pos = 0; pos <= ba.Length; pos += 2)
                {
                    sb.Append(GXDLMSTranslator.ToHex(ba, false, pos, 2));
                    sb.Append(':');
                }
                //Remove last ':'
                --sb.Length;
                return IPAddress.Parse(sb.ToString());
            }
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
                if (e.Value is string)
                {
                    DataLinkLayerReference = e.Value.ToString();
                }
                else
                {
                    DataLinkLayerReference = GXCommon.ToLogicalName(e.Value);
                }
            }
            else if (e.Index == 3)
            {
                AddressConfigMode = (AddressConfigMode)Convert.ToInt32(e.Value);
            }
            else if (e.Index == 4)
            {
                List<IPAddress> data = new List<IPAddress>();
                if (e.Value != null)
                {
                    foreach (object it in (IEnumerable<object>)e.Value)
                    {
                        try
                        {
                            data.Add(ToIP6Address(it));
                        }
                        catch (Exception)
                        {
                            try
                            {
                                data.Add(IPAddress.Parse(ASCIIEncoding.ASCII.GetString((byte[])it)));
                            }
                            catch (Exception)
                            {
                                //It's ok if this fails. Some meters are adding strange values here.
                            }
                        }
                    }
                }
                UnicastIPAddress = data.ToArray();
            }
            else if (e.Index == 5)
            {
                List<IPAddress> data = new List<IPAddress>();
                if (e.Value != null)
                {
                    foreach (object it in (IEnumerable<object>)e.Value)
                    {
                        data.Add(ToIP6Address(it));
                    }
                }
                MulticastIPAddress = data.ToArray();
            }
            else if (e.Index == 6)
            {
                List<IPAddress> data = new List<IPAddress>();
                if (e.Value != null)
                {
                    foreach (object it in (IEnumerable<object>)e.Value)
                    {
                        data.Add(ToIP6Address(it));
                    }
                }
                GatewayIPAddress = data.ToArray();
            }
            else if (e.Index == 7)
            {
                PrimaryDNSAddress = ToIP6Address(e.Value);
            }
            else if (e.Index == 8)
            {
                SecondaryDNSAddress = ToIP6Address(e.Value);
            }
            else if (e.Index == 9)
            {
                TrafficClass = Convert.ToByte(e.Value);
            }
            else if (e.Index == 10)
            {
                List<GXNeighborDiscoverySetup> data = new List<GXNeighborDiscoverySetup>();
                if (e.Value != null)
                {
                    foreach (object tmp in (IEnumerable<object>)e.Value)
                    {
                        List<object> it;
                        if (tmp is List<object>)
                        {
                            it = (List<object>)tmp;
                        }
                        else
                        {
                            it = new List<object>((object[])tmp);
                        }
                        GXNeighborDiscoverySetup v = new GXNeighborDiscoverySetup();
                        v.MaxRetry = Convert.ToByte(it[0]);
                        v.RetryWaitTime = Convert.ToUInt16(it[1]);
                        v.SendPeriod = Convert.ToUInt32(it[2]);
                        data.Add(v);
                    }
                }
                NeighborDiscoverySetup = data.ToArray();
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <summary>
        /// Reads IPv6 address entries from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <param name="name">The enclosing XML element name.</param>
        /// <returns>The entries decoded from the XML content.</returns>
        private IPAddress[] LoadIPAddress(GXXmlReader reader, string name)
        {
            List<IPAddress> list = new List<IPAddress>();
            if (reader.IsStartElement(name, true))
            {
                while (reader.IsStartElement("Value", false))
                {
                    list.Add(IPAddress.Parse(reader.ReadElementContentAsString("Value")));
                }
                reader.ReadEndElement(name);
            }
            return list.ToArray();
        }

        /// <summary>
        /// Reads IPv6 neighbour-discovery settings from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <param name="name">The enclosing XML element name.</param>
        /// <returns>The entries decoded from the XML content.</returns>
        private GXNeighborDiscoverySetup[] LoadNeighborDiscoverySetup(GXXmlReader reader, string name)
        {
            List<GXNeighborDiscoverySetup> list = new List<GXNeighborDiscoverySetup>();
            if (reader.IsStartElement(name, true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXNeighborDiscoverySetup it = new GXNeighborDiscoverySetup();
                    list.Add(it);
                    it.MaxRetry = (byte)reader.ReadElementContentAsInt("MaxRetry");
                    it.RetryWaitTime = (UInt16)reader.ReadElementContentAsInt("RetryWaitTime");
                    it.SendPeriod = (UInt32)reader.ReadElementContentAsInt("SendPeriod");
                }
                reader.ReadEndElement(name);
            }
            return list.ToArray();
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            DataLinkLayerReference = reader.ReadElementContentAsString("DataLinkLayerReference");
            AddressConfigMode = (AddressConfigMode)reader.ReadElementContentAsInt("AddressConfigMode");
            UnicastIPAddress = LoadIPAddress(reader, "UnicastIPAddress");
            MulticastIPAddress = LoadIPAddress(reader, "MulticastIPAddress");
            GatewayIPAddress = LoadIPAddress(reader, "GatewayIPAddress");
            string str = reader.ReadElementContentAsString("PrimaryDNSAddress");
            if (!string.IsNullOrEmpty(str))
            {
                PrimaryDNSAddress = IPAddress.Parse(str);
            }
            else
            {
                PrimaryDNSAddress = null;
            }
            str = reader.ReadElementContentAsString("SecondaryDNSAddress");
            if (!string.IsNullOrEmpty(str))
            {
                SecondaryDNSAddress = IPAddress.Parse(str);
            }
            else
            {
                SecondaryDNSAddress = null;
            }
            TrafficClass = (byte)reader.ReadElementContentAsInt("TrafficClass");
            NeighborDiscoverySetup = LoadNeighborDiscoverySetup(reader, "NeighborDiscoverySetup");
        }

        /// <summary>
        /// Writes IPv6 address entries to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        /// <param name="name">The enclosing XML element name.</param>
        private void SaveIPAddress(GXXmlWriter writer, IPAddress[] list, string name)
        {
            if (list != null)
            {
                writer.WriteStartElement(name);
                foreach (IPAddress it in list)
                {
                    writer.WriteElementString("Value", it.ToString());
                }
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// Writes IPv6 neighbour-discovery settings to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        /// <param name="name">The enclosing XML element name.</param>
        private void SaveNeighborDiscoverySetup(GXXmlWriter writer, GXNeighborDiscoverySetup[] list, string name)
        {
            if (list != null)
            {
                writer.WriteStartElement(name);
                foreach (GXNeighborDiscoverySetup it in list)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("MaxRetry", it.MaxRetry);
                    writer.WriteElementString("RetryWaitTime", it.RetryWaitTime);
                    writer.WriteElementString("SendPeriod", it.SendPeriod);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("DataLinkLayerReference", DataLinkLayerReference);
            writer.WriteElementString("AddressConfigMode", (int)AddressConfigMode);
            SaveIPAddress(writer, UnicastIPAddress, "UnicastIPAddress");
            SaveIPAddress(writer, MulticastIPAddress, "MulticastIPAddress");
            SaveIPAddress(writer, GatewayIPAddress, "GatewayIPAddress");
            if (PrimaryDNSAddress != null)
            {
                writer.WriteElementString("PrimaryDNSAddress", PrimaryDNSAddress.ToString());
            }
            if (SecondaryDNSAddress != null)
            {
                writer.WriteElementString("SecondaryDNSAddress", SecondaryDNSAddress.ToString());
            }
            writer.WriteElementString("TrafficClass", TrafficClass);
            SaveNeighborDiscoverySetup(writer, NeighborDiscoverySetup, "NeighborDiscoverySetup");
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
