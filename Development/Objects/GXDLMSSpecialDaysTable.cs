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
using Gurux.DLMS.Internal;
using Gurux.DLMS.Enums;
using System.Globalization;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>A special days table assigns day identifiers to calendar dates. Calendar and schedule objects can use these identifiers to apply exceptions to the normal weekday program.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to apply a holiday tariff on a public holiday that falls on a working day.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSSpecialDaysTable" />.</para>
    /// <para>COSEM interface class 11.</para>
    /// </remarks>
    public class GXDLMSSpecialDaysTable : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSpecialDaysTable" /> class.
        /// </summary>
        public GXDLMSSpecialDaysTable()
        : this("0.0.11.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSpecialDaysTable" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSSpecialDaysTable(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSpecialDaysTable" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSSpecialDaysTable(string ln, ushort sn)
        : base(ObjectType.SpecialDaysTable, ln, sn)
        {
        }

        /// <summary>
        /// <para>Lists the indexed special dates and their day identifiers. The day identifier selects the applicable special-day behavior in the associated scheduling objects.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Entries).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSSpecialDay[] Entries
        {
            get;
            set;
        }

        /// <summary>
        /// Builds the request to invoke the insert action.
        /// <para>Insert new special day to the table.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="entry">The special day index, date, and day identifier to insert.</param>
        public byte[][] Insert(GXDLMSClient client, GXDLMSSpecialDay entry)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(3);
            GXCommon.SetData(null, bb, DataType.UInt16, entry.Index);
            GXCommon.SetData(null, bb, DataType.OctetString, entry.Date);
            GXCommon.SetData(null, bb, DataType.UInt8, entry.DayId);
            return client.Method(this, 1, bb.Array(), DataType.Array);
        }

        /// <summary>
        /// Builds the request to invoke the delete action.
        /// <para>Removed special day from the table.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="entry">The special day entry whose index identifies the entry to remove.</param>
        public byte[][] Delete(GXDLMSClient client, GXDLMSSpecialDay entry)
        {
            return client.Method(this, 2, (UInt16)entry.Index);
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Entries };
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
            //Entries
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Entries" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Insert", "Delete" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 2;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 2;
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
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                if (Entries == null)
                {
                    data.SetUInt8(0);
                }
                else
                {
                    int cnt = Entries.Length;
                    //Add count
                    GXCommon.SetObjectCount(cnt, data);
                    if (cnt != 0)
                    {
                        foreach (GXDLMSSpecialDay it in Entries)
                        {
                            data.SetUInt8((byte)DataType.Structure);
                            data.SetUInt8((byte)3); //Count
                            GXCommon.SetData(settings, data, DataType.UInt16, it.Index);
                            if (settings.Standard == Standard.SaudiArabia)
                            {
                                GXCommon.SetData(settings, data, DataType.Date, it.Date);
                            }
                            else
                            {
                                GXCommon.SetData(settings, data, DataType.OctetString, it.Date);
                            }
                            GXCommon.SetData(settings, data, DataType.UInt8, it.DayId);
                        }
                    }
                }
                return data.Array();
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
                Entries = null;
                if (e.Value != null)
                {
                    List<GXDLMSSpecialDay> items = new List<GXDLMSSpecialDay>();
                    foreach (object tmp in (IEnumerable<object>)e.Value)
                    {
                        List<object> item;
                        if (tmp is List<object>)
                        {
                            item = (List<object>)tmp;
                        }
                        else
                        {
                            item = new List<object>((object[])tmp);
                        }
                        GXDLMSSpecialDay it = new GXDLMSSpecialDay();
                        it.Index = Convert.ToUInt16(item[0]);
                        if (item[1] is GXDate)
                        {
                            it.Date = (GXDate)item[1];
                        }
                        else if (item[1] is byte[])
                        {
                            it.Date = (GXDate)GXDLMSClient.ChangeType((byte[])item[1], DataType.Date, settings.UseUtc2NormalTime);
                        }
                        else
                        {
                            throw new Exception("Invalid date.");
                        }
                        it.DayId = Convert.ToByte(item[2]);
                        items.Add(it);
                    }
                    Entries = items.ToArray();
                }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index != 1 && e.Index != 2)
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            else
            {

                List<GXDLMSSpecialDay> items = new List<GXDLMSSpecialDay>();
                if (Entries != null)
                {
                    items.AddRange(Entries);
                }
                if (e.Index == 1)
                {
                    List<object> item = (List<object>)e.Parameters;
                    GXDLMSSpecialDay it = new GXDLMSSpecialDay();
                    it.Index = Convert.ToUInt16(item[0]);
                    it.Date = (GXDate)GXDLMSClient.ChangeType((byte[])item[1], DataType.Date, settings.UseUtc2NormalTime);
                    it.DayId = Convert.ToByte(item[2]);
                    foreach (GXDLMSSpecialDay item2 in items)
                    {
                        if (item2.Index == it.Index)
                        {
                            items.Remove(item2);
                            break;
                        }
                    }
                    items.Add(it);
                }
                else if (e.Index == 2)
                {
                    UInt16 index = Convert.ToUInt16(e.Parameters);
                    foreach (GXDLMSSpecialDay item in items)
                    {
                        if (item.Index == index)
                        {
                            items.Remove(item);
                            break;
                        }
                    }
                }
                Entries = items.ToArray();
            }
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            List<GXDLMSSpecialDay> list = new List<GXDLMSSpecialDay>();
            if (reader.IsStartElement("Entries", true))
            {
                while (reader.IsStartElement("Entry", true))
                {
                    GXDLMSSpecialDay it = new GXDLMSSpecialDay();
                    it.Index = (UInt16)reader.ReadElementContentAsInt("Index");
                    it.Date = new GXDate(reader.ReadElementContentAsString("Date"), CultureInfo.InvariantCulture);
                    it.DayId = (byte)reader.ReadElementContentAsInt("DayId");
                    list.Add(it);
                }
                reader.ReadEndElement("Entries");
            }
            Entries = list.ToArray();
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            if (Entries != null)
            {
                writer.WriteStartElement("Entries");
                foreach (GXDLMSSpecialDay it in Entries)
                {
                    writer.WriteStartElement("Entry");
                    writer.WriteElementString("Index", it.Index);
                    writer.WriteElementString("Date", it.Date);
                    writer.WriteElementString("DayId", it.DayId);
                    writer.WriteEndElement();//Entry
                }
                writer.WriteEndElement();//Entries
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
