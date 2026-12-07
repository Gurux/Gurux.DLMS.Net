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
    /// <para>Shows the tables used to manage PRIME multicast, forwarding and active communications.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, inspect the switch and communication tables to find the route used by a remote service node.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSPrimeNbOfdmPlcMacNetworkAdministrationData" />.</para>
    /// <para>COSEM interface class 85.</para>
    /// </remarks>
    public class GXDLMSPrimeNbOfdmPlcMacNetworkAdministrationData : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcMacNetworkAdministrationData" /> class.
        /// </summary>
        public GXDLMSPrimeNbOfdmPlcMacNetworkAdministrationData()
        : this("0.0.28.5.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcMacNetworkAdministrationData" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSPrimeNbOfdmPlcMacNetworkAdministrationData(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcMacNetworkAdministrationData" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSPrimeNbOfdmPlcMacNetworkAdministrationData(string ln, ushort sn)
        : base(ObjectType.PrimeNbOfdmPlcMacNetworkAdministrationData, ln, sn)
        {
        }

        /// <summary>
        /// <para>Lists multicast groups and the number of nodes associated with each group.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (MulticastEntries).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXMacMulticastEntry[] MulticastEntries
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists switch identifiers known to the node for forwarding within the subnetwork.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (SwitchTable).</para>
        /// </remarks>
        [XmlIgnore()]
        public Int16[] SwitchTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists direct connections, including source and destination identities and connection identifiers.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (DirectTable).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXMacDirectTable[] DirectTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists candidate switches that the node can hear, with connection and signal information.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (AvailableSwitches).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXMacAvailableSwitch[] AvailableSwitches
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists known communication peers and link performance information, such as received signal levels and transmission settings.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Communications).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXMacPhyCommunication[] Communications
        {
            get;
            set;
        }

        /// <summary>
        /// Reset all counters.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0);
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, MulticastEntries, SwitchTable, DirectTable, AvailableSwitches, Communications };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                MulticastEntries = null;
                SwitchTable = null;
                DirectTable = null;
                AvailableSwitches = null;
                Communications = null;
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
            //MulticastEntries
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //SwitchTable
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //DirectTable
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //AvailableSwitches
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //Communications
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "MulticastEntries", "SwitchTable", "DirectTable", "AvailableSwitches", "Communications" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Reset" };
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
            return 1;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            switch (index)
            {
                case 1:
                    return DataType.OctetString;
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                    return DataType.Array;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <summary>
        /// Encodes PRIME multicast membership entries as a DLMS array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <returns>The DLMS-encoded array of entries.</returns>
        byte[] GetMulticastEntries(GXDLMSSettings settings)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8((byte)DataType.Array);
            if (MulticastEntries == null)
            {
                GXCommon.SetObjectCount(0, bb);
            }
            else
            {
                GXCommon.SetObjectCount(MulticastEntries.Length, bb);
                foreach (GXMacMulticastEntry it in MulticastEntries)
                {
                    bb.SetUInt8((byte)DataType.Structure);
                    bb.SetUInt8(2);
                    GXCommon.SetData(settings, bb, DataType.Int8, it.Id);
                    GXCommon.SetData(settings, bb, DataType.Int16, it.Members);
                }
            }
            return bb.Array();
        }

        /// <summary>
        /// Encodes PRIME switch identifiers as a DLMS array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <returns>The DLMS-encoded array of entries.</returns>
        byte[] GetSwitchTable(GXDLMSSettings settings)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8((byte)DataType.Array);
            if (SwitchTable == null)
            {
                GXCommon.SetObjectCount(0, bb);
            }
            else
            {
                GXCommon.SetObjectCount(SwitchTable.Length, bb);
                foreach (Int16 it in SwitchTable)
                {
                    GXCommon.SetData(settings, bb, DataType.Int16, it);
                }
            }
            return bb.Array();
        }

        /// <summary>
        /// Encodes PRIME direct-connection entries as a DLMS array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <returns>The DLMS-encoded array of entries.</returns>
        byte[] GetDirectTable(GXDLMSSettings settings)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8((byte)DataType.Array);
            if (DirectTable == null)
            {
                GXCommon.SetObjectCount(0, bb);
            }
            else
            {
                GXCommon.SetObjectCount(DirectTable.Length, bb);
                foreach (GXMacDirectTable it in DirectTable)
                {
                    bb.SetUInt8((byte)DataType.Structure);
                    bb.SetUInt8(7);
                    GXCommon.SetData(settings, bb, DataType.Int16, it.SourceSId);
                    GXCommon.SetData(settings, bb, DataType.Int16, it.SourceLnId);
                    GXCommon.SetData(settings, bb, DataType.Int16, it.SourceLcId);
                    GXCommon.SetData(settings, bb, DataType.Int16, it.DestinationSId);
                    GXCommon.SetData(settings, bb, DataType.Int16, it.DestinationLnId);
                    GXCommon.SetData(settings, bb, DataType.Int16, it.DestinationLcId);
                    GXCommon.SetData(settings, bb, DataType.OctetString, it.Did);
                }
            }
            return bb.Array();
        }

        /// <summary>
        /// Encodes available PRIME switch entries as a DLMS array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <returns>The DLMS-encoded array of entries.</returns>
        byte[] GetAvailableSwitches(GXDLMSSettings settings)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8((byte)DataType.Array);
            if (AvailableSwitches == null)
            {
                GXCommon.SetObjectCount(0, bb);
            }
            else
            {
                GXCommon.SetObjectCount(AvailableSwitches.Length, bb);
                foreach (GXMacAvailableSwitch it in AvailableSwitches)
                {
                    bb.SetUInt8((byte)DataType.Structure);
                    bb.SetUInt8(5);
                    GXCommon.SetData(settings, bb, DataType.OctetString, it.Sna);
                    GXCommon.SetData(settings, bb, DataType.Int16, it.LsId);
                    GXCommon.SetData(settings, bb, DataType.Int8, it.Level);
                    GXCommon.SetData(settings, bb, DataType.Int8, it.RxLevel);
                    GXCommon.SetData(settings, bb, DataType.Int8, it.RxSnr);
                }
            }

            return bb.Array();
        }

        /// <summary>
        /// Encodes PRIME physical-layer communication statistics as a DLMS array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <returns>The DLMS-encoded array of entries.</returns>
        byte[] GetCommunications(GXDLMSSettings settings)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8((byte)DataType.Array);
            if (Communications == null)
            {
                GXCommon.SetObjectCount(0, bb);
            }
            else
            {
                GXCommon.SetObjectCount(Communications.Length, bb);
                foreach (GXMacPhyCommunication it in Communications)
                {
                    bb.SetUInt8((byte)DataType.Structure);
                    bb.SetUInt8(9);
                    GXCommon.SetData(settings, bb, DataType.OctetString, it.Eui);
                    GXCommon.SetData(settings, bb, DataType.Int8, it.TxPower);
                    GXCommon.SetData(settings, bb, DataType.Int8, it.TxCoding);
                    GXCommon.SetData(settings, bb, DataType.Int8, it.RxCoding);
                    GXCommon.SetData(settings, bb, DataType.Int8, it.RxLvl);
                    GXCommon.SetData(settings, bb, DataType.Int8, it.Snr);
                    GXCommon.SetData(settings, bb, DataType.Int8, it.TxPowerModified);
                    GXCommon.SetData(settings, bb, DataType.Int8, it.TxCodingModified);
                    GXCommon.SetData(settings, bb, DataType.Int8, it.RxCodingModified);
                }
            }
            return bb.Array();
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    return GetMulticastEntries(settings);
                case 3:
                    return GetSwitchTable(settings);
                case 4:
                    return GetDirectTable(settings);
                case 5:
                    return GetAvailableSwitches(settings);
                case 6:
                    return GetCommunications(settings);
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return null;
        }

        /// <summary>
        /// Converts decoded DLMS structures into PRIME multicast membership entries.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The entries converted from the decoded protocol value.</returns>
        GXMacMulticastEntry[] SetMulticastEntry(IEnumerable<object> value)
        {
            List<GXMacMulticastEntry> data = new List<GXMacMulticastEntry>();
            if (value != null)
            {
                foreach (object tmp in value)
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
                    GXMacMulticastEntry v = new GXMacMulticastEntry();
                    v.Id = Convert.ToSByte(it[0]);
                    v.Members = Convert.ToInt16(it[1]);
                    data.Add(v);
                }
            }
            return data.ToArray();
        }

        /// <summary>
        /// Converts decoded DLMS structures into PRIME switch identifiers.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The entries converted from the decoded protocol value.</returns>
        Int16[] SetSwitchTable(IEnumerable<object> value)
        {
            List<Int16> data = new List<Int16>();
            if (value != null)
            {
                foreach (Int16 it in value)
                {
                    data.Add(it);
                }
            }
            return data.ToArray();
        }

        /// <summary>
        /// Converts decoded DLMS structures into PRIME direct-connection entries.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The entries converted from the decoded protocol value.</returns>
        GXMacDirectTable[] SetDirectTable(IEnumerable<object> value)
        {
            List<GXMacDirectTable> data = new List<GXMacDirectTable>();
            if (value != null)
            {
                foreach (object tmp in value)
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
                    GXMacDirectTable v = new GXMacDirectTable();
                    v.SourceSId = Convert.ToInt16(it[0]);
                    v.SourceLnId = Convert.ToInt16(it[1]);
                    v.SourceLcId = Convert.ToInt16(it[2]);
                    v.DestinationSId = Convert.ToInt16(it[3]);
                    v.DestinationLnId = Convert.ToInt16(it[4]);
                    v.DestinationLcId = Convert.ToInt16(it[5]);
                    v.Did = (byte[])it[6];
                    data.Add(v);
                }
            }
            return data.ToArray();
        }

        /// <summary>
        /// Converts decoded DLMS structures into available PRIME switch entries.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The entries converted from the decoded protocol value.</returns>
        GXMacAvailableSwitch[] SetAvailableSwitches(IEnumerable<object> value)
        {
            List<GXMacAvailableSwitch> data = new List<GXMacAvailableSwitch>();
            if (value != null)
            {
                foreach (object tmp in value)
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
                    GXMacAvailableSwitch v = new GXMacAvailableSwitch();
                    v.Sna = (byte[])it[0];
                    v.LsId = Convert.ToInt16(it[1]);
                    v.Level = Convert.ToSByte(it[2]);
                    v.RxLevel = Convert.ToSByte(it[3]);
                    v.RxSnr = Convert.ToSByte(it[4]);
                    data.Add(v);
                }
            }
            return data.ToArray();
        }

        /// <summary>
        /// Converts decoded DLMS structures into PRIME physical-layer communication statistics.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The entries converted from the decoded protocol value.</returns>
        GXMacPhyCommunication[] SetCommunications(IEnumerable<object> value)
        {
            List<GXMacPhyCommunication> data = new List<GXMacPhyCommunication>();
            if (value != null)
            {
                foreach (object tmp in value)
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
                    GXMacPhyCommunication v = new GXMacPhyCommunication();
                    v.Eui = (byte[])it[0];
                    v.TxPower = Convert.ToSByte(it[1]);
                    v.TxCoding = Convert.ToSByte(it[2]);
                    v.RxCoding = Convert.ToSByte(it[3]);
                    v.RxLvl = Convert.ToSByte(it[4]);
                    v.Snr = Convert.ToSByte(it[5]);
                    v.TxPowerModified = Convert.ToSByte(it[6]);
                    v.TxCodingModified = Convert.ToSByte(it[7]);
                    v.RxCodingModified = Convert.ToSByte(it[8]);
                    data.Add(v);
                }
            }
            return data.ToArray();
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
                    MulticastEntries = SetMulticastEntry((IEnumerable<object>)e.Value);
                    break;
                case 3:
                    SwitchTable = SetSwitchTable((IEnumerable<object>)e.Value);
                    break;
                case 4:
                    DirectTable = SetDirectTable((IEnumerable<object>)e.Value);
                    break;
                case 5:
                    AvailableSwitches = SetAvailableSwitches((IEnumerable<object>)e.Value);
                    break;
                case 6:
                    Communications = SetCommunications((IEnumerable<object>)e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>
        /// Reads PRIME multicast membership entries from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <returns>The entries decoded from the XML content.</returns>
        private GXMacMulticastEntry[] LoadMulticastEntries(GXXmlReader reader)
        {
            List<GXMacMulticastEntry> list = new List<GXMacMulticastEntry>();
            if (reader.IsStartElement("MulticastEntries", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXMacMulticastEntry it = new GXMacMulticastEntry();
                    list.Add(it);
                    it.Id = (sbyte)reader.ReadElementContentAsInt("Id");
                    it.Members = (Int16)reader.ReadElementContentAsInt("Members");
                }
                reader.ReadEndElement("MulticastEntries");
            }
            return list.ToArray();
        }

        /// <summary>
        /// Reads PRIME switch identifiers from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <returns>The entries decoded from the XML content.</returns>
        private Int16[] LoadSwitchTable(GXXmlReader reader)
        {
            List<Int16> list = new List<Int16>();
            if (reader.IsStartElement("SwitchTable", true))
            {
                while (reader.IsStartElement("Item", false))
                {
                    list.Add((Int16)reader.ReadElementContentAsInt("Item"));
                }
                reader.ReadEndElement("SwitchTable");
            }
            return list.ToArray();
        }

        /// <summary>
        /// Reads PRIME direct-connection entries from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <returns>The entries decoded from the XML content.</returns>
        private GXMacDirectTable[] LoadDirectTable(GXXmlReader reader)
        {
            List<GXMacDirectTable> list = new List<GXMacDirectTable>();
            if (reader.IsStartElement("DirectTable", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXMacDirectTable it = new GXMacDirectTable();
                    list.Add(it);
                    it.SourceSId = (Int16)reader.ReadElementContentAsInt("SourceSId");
                    it.SourceLnId = (Int16)reader.ReadElementContentAsInt("SourceLnId");
                    it.SourceLcId = (Int16)reader.ReadElementContentAsInt("SourceLcId");
                    it.DestinationSId = (Int16)reader.ReadElementContentAsInt("DestinationSId");
                    it.DestinationLnId = (Int16)reader.ReadElementContentAsInt("DestinationLnId");
                    it.DestinationLcId = (Int16)reader.ReadElementContentAsInt("DestinationLcId");
                    it.Did = GXCommon.HexToBytes(reader.ReadElementContentAsString("Did"));
                }
                reader.ReadEndElement("DirectTable");
            }
            return list.ToArray();
        }

        /// <summary>
        /// Reads available PRIME switch entries from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <returns>The entries decoded from the XML content.</returns>
        private GXMacAvailableSwitch[] LoadAvailableSwitches(GXXmlReader reader)
        {
            List<GXMacAvailableSwitch> list = new List<GXMacAvailableSwitch>();
            if (reader.IsStartElement("AvailableSwitches", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXMacAvailableSwitch it = new GXMacAvailableSwitch();
                    list.Add(it);
                    it.Sna = GXCommon.HexToBytes(reader.ReadElementContentAsString("Sna"));
                    it.LsId = (Int16)reader.ReadElementContentAsInt("LsId");
                    it.Level = (sbyte)reader.ReadElementContentAsInt("Level");
                    it.RxLevel = (sbyte)reader.ReadElementContentAsInt("RxLevel");
                    it.RxSnr = (sbyte)reader.ReadElementContentAsInt("RxSnr");
                }
                reader.ReadEndElement("AvailableSwitches");
            }
            return list.ToArray();
        }

        /// <summary>
        /// Reads PRIME physical-layer communication statistics from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <returns>The entries decoded from the XML content.</returns>
        private GXMacPhyCommunication[] LoadCommunications(GXXmlReader reader)
        {
            List<GXMacPhyCommunication> list = new List<GXMacPhyCommunication>();
            if (reader.IsStartElement("Communications", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXMacPhyCommunication it = new GXMacPhyCommunication();
                    list.Add(it);
                    it.Eui = GXCommon.HexToBytes(reader.ReadElementContentAsString("Eui"));
                    it.TxPower = (sbyte)reader.ReadElementContentAsInt("TxPower");
                    it.TxCoding = (sbyte)reader.ReadElementContentAsInt("TxCoding");
                    it.RxCoding = (sbyte)reader.ReadElementContentAsInt("RxCoding");
                    it.RxLvl = (sbyte)reader.ReadElementContentAsInt("RxLvl");
                    it.Snr = (sbyte)reader.ReadElementContentAsInt("Snr");
                    it.TxPowerModified = (sbyte)reader.ReadElementContentAsInt("TxPowerModified");
                    it.TxCodingModified = (sbyte)reader.ReadElementContentAsInt("TxCodingModified");
                    it.RxCodingModified = (sbyte)reader.ReadElementContentAsInt("RxCodingModified");
                }
                reader.ReadEndElement("Communications");
            }
            return list.ToArray();
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            MulticastEntries = LoadMulticastEntries(reader);
            SwitchTable = LoadSwitchTable(reader);
            DirectTable = LoadDirectTable(reader);
            AvailableSwitches = LoadAvailableSwitches(reader);
            Communications = LoadCommunications(reader);
        }

        /// <summary>
        /// Writes PRIME multicast membership entries to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SaveMulticastEntries(GXXmlWriter writer)
        {
            writer.WriteStartElement("MulticastEntries");
            if (MulticastEntries != null)
            {
                foreach (GXMacMulticastEntry it in MulticastEntries)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Id", it.Id);
                    writer.WriteElementString("Members", it.Members);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
        }


        /// <summary>
        /// Writes PRIME switch identifiers to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SaveSwitchTable(GXXmlWriter writer)
        {
            writer.WriteStartElement("SwitchTable");
            if (SwitchTable != null)
            {
                foreach (Int16 it in SwitchTable)
                {
                    writer.WriteElementString("Item", it);
                }
            }
            writer.WriteEndElement();
        }

        /// <summary>
        /// Writes PRIME direct-connection entries to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SaveDirectTable(GXXmlWriter writer)
        {
            writer.WriteStartElement("DirectTable");
            if (DirectTable != null)
            {
                foreach (GXMacDirectTable it in DirectTable)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("SourceSId", it.SourceSId);
                    writer.WriteElementString("SourceLnId", it.SourceLnId);
                    writer.WriteElementString("SourceLcId", it.SourceLcId);
                    writer.WriteElementString("DestinationSId", it.DestinationSId);
                    writer.WriteElementString("DestinationLnId", it.DestinationLnId);
                    writer.WriteElementString("DestinationLcId", it.DestinationLcId);
                    writer.WriteElementString("Did", GXCommon.ToHex(it.Did, false));
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
        }

        /// <summary>
        /// Writes available PRIME switch entries to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SaveAvailableSwitches(GXXmlWriter writer)
        {
            writer.WriteStartElement("AvailableSwitches");
            if (AvailableSwitches != null)
            {
                foreach (GXMacAvailableSwitch it in AvailableSwitches)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Sna", GXCommon.ToHex(it.Sna, false));
                    writer.WriteElementString("LsId", it.LsId);
                    writer.WriteElementString("Level", it.Level);
                    writer.WriteElementString("RxLevel", it.RxLevel);
                    writer.WriteElementString("RxSnr", it.RxSnr);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
        }

        /// <summary>
        /// Writes PRIME physical-layer communication statistics to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SaveCommunications(GXXmlWriter writer)
        {
            writer.WriteStartElement("Communications");
            if (Communications != null)
            {
                foreach (GXMacPhyCommunication it in Communications)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Eui", GXCommon.ToHex(it.Eui, false));
                    writer.WriteElementString("TxPower", it.TxPower);
                    writer.WriteElementString("TxCoding", it.TxCoding);
                    writer.WriteElementString("RxCoding", it.RxCoding);
                    writer.WriteElementString("RxLvl", it.RxLvl);
                    writer.WriteElementString("Snr", it.Snr);
                    writer.WriteElementString("TxPowerModified", it.TxPowerModified);
                    writer.WriteElementString("TxCodingModified", it.TxCodingModified);
                    writer.WriteElementString("RxCodingModified", it.RxCodingModified);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            SaveMulticastEntries(writer);
            SaveSwitchTable(writer);
            SaveDirectTable(writer);
            SaveAvailableSwitches(writer);
            SaveCommunications(writer);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
