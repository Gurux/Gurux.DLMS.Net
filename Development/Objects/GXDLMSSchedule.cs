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
    /// <summary>
    /// <para>A schedule contains individual entries that run scripts at specified times under weekday, date-range and special-day conditions. Each entry can be enabled independently.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to run a control script on selected weekdays during a defined part of the year.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSSchedule" />.</para>
    /// <para>COSEM interface class 10.</para>
    /// </remarks>
    public class GXDLMSSchedule : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSchedule" /> class.
        /// </summary>
        public GXDLMSSchedule()
        : this("0.0.12.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSchedule" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSSchedule(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSchedule" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSSchedule(string ln, ushort sn)
        : base(ObjectType.Schedule, ln, sn)
        {
            Entries = new List<GXScheduleEntry>();
        }

        /// <summary>
        /// <para>Contains the schedule entries, including their identifiers, enable flags, script references, switching times, validity windows and day or date conditions.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Entries).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXScheduleEntry> Entries
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Entries };
        }

        /// <summary>
        /// Add entry to entries list.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="entry">The schedule entry to insert, including its index, timing and script reference.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Insert(GXDLMSClient client, GXScheduleEntry entry)
        {
            GXByteBuffer data = new GXByteBuffer();
            AddEntry(client.Settings, entry, data);
            return client.Method(this, 2, data.Array(), DataType.Structure);
        }

        /// <summary>
        /// Remove entry from entries list.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="entry">The schedule entry whose index identifies the entry to delete.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Delete(GXDLMSClient client, GXScheduleEntry entry)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Structure);
            //Add structure size.
            data.SetUInt8(2);
            //firstIndex
            GXCommon.SetData(null, data, DataType.UInt16, entry.Index);
            //lastIndex
            GXCommon.SetData(null, data, DataType.UInt16, entry.Index);
            return client.Method(this, 3, data.Array(), DataType.Structure);
        }

        /// <summary>
        /// Enable entry from entries list.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="entry">The schedule entry whose index identifies the entry to enable.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Enable(GXDLMSClient client, GXScheduleEntry entry)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Structure);
            //Add structure size.
            data.SetUInt8(4);
            //firstIndex
            GXCommon.SetData(null, data, DataType.UInt16, 0);
            GXCommon.SetData(null, data, DataType.UInt16, 0);
            GXCommon.SetData(null, data, DataType.UInt16, entry.Index);
            //lastIndex
            GXCommon.SetData(null, data, DataType.UInt16, entry.Index);
            return client.Method(this, 1, data.Array(), DataType.Structure);
        }

        /// <summary>
        /// Disable entry from entries list.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="entry">The schedule entry whose index identifies the entry to disable.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Disable(GXDLMSClient client, GXScheduleEntry entry)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Structure);
            //Add structure size.
            data.SetUInt8(4);
            //firstIndex
            GXCommon.SetData(null, data, DataType.UInt16, entry.Index);
            //lastIndex
            GXCommon.SetData(null, data, DataType.UInt16, entry.Index);
            GXCommon.SetData(null, data, DataType.UInt16, 0);
            GXCommon.SetData(null, data, DataType.UInt16, 0);
            return client.Method(this, 1, data.Array(), DataType.Structure);
        }

        #region IGXDLMSBase Members

        /// <summary>
        /// Removes the schedule entry with the specified entry identifier.
        /// </summary>
        /// <param name="index">The selected entry or element index.</param>
        private void RemoveEntry(UInt16 index)
        {
            foreach (GXScheduleEntry it in Entries)
            {
                if (it.Index == index)
                {
                    Entries.Remove(it);
                    break;
                }
            }
        }

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                //Enable/disable entry
                case 1:
                    {
                        List<object> tmp = (List<object>)e.Parameters;
                        //Disable
                        for (int index = (UInt16)tmp[0]; index <= (UInt16)tmp[1]; ++index)
                        {
                            if (index != 0)
                            {
                                foreach (GXScheduleEntry it in Entries)
                                {
                                    if (it.Index == index)
                                    {
                                        it.Enable = false;
                                        break;
                                    }
                                }
                            }
                        }
                        //Enable
                        for (int index = (UInt16)tmp[2]; index <= (UInt16)tmp[3]; ++index)
                        {
                            if (index != 0)
                            {
                                foreach (GXScheduleEntry it in Entries)
                                {
                                    if (it.Index == index)
                                    {
                                        it.Enable = true;
                                        break;
                                    }
                                }
                            }
                        }
                    }
                    break;
                //Insert entry
                case 2:
                    GXScheduleEntry entry = CreateEntry(settings, (List<object>)e.Parameters);
                    RemoveEntry(entry.Index);
                    Entries.Add(entry);
                    break;
                //Delete entry
                case 3:
                    {
                        List<object> tmp = (List<object>)e.Parameters;
                        for (UInt16 index = (UInt16)tmp[0]; index <= (UInt16)tmp[1]; ++index)
                        {
                            RemoveEntry(index);
                        }
                    }
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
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
            //Entries
            if (all || CanRead(2))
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
            return new string[] { "Enable/disable", "Insert", "Delete" };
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
                return DataType.Array;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <summary>
        /// Appends the DLMS encoding of a schedule entry to a buffer.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="it">The schedule entry to encode.</param>
        /// <param name="data">The destination or source buffer containing DLMS-encoded data.</param>
        private void AddEntry(GXDLMSSettings settings, GXScheduleEntry it, GXByteBuffer data)
        {
            data.SetUInt8((byte)DataType.Structure);
            data.SetUInt8(10);
            //Add index.
            data.SetUInt8((byte)DataType.UInt16);
            data.SetUInt16(it.Index);
            //Add enable.
            data.SetUInt8((byte)DataType.Boolean);
            data.SetUInt8((byte)(it.Enable ? 1 : 0));
            //Add logical Name.
            data.SetUInt8((byte)DataType.OctetString);
            data.SetUInt8(6);
            if (it.Script == null)
            {
                data.Set(new byte[] { 0, 0, 0, 0, 0, 0 });
            }
            else
            {
                data.Set(GXCommon.LogicalNameToBytes(it.Script.LogicalName));
            }
            //Add script selector.
            data.SetUInt8((byte)DataType.UInt16);
            data.SetUInt16(it.ScriptSelector);
            //Add switch time.
            GXCommon.SetData(settings, data, DataType.OctetString, it.SwitchTime);
            //Add validity window.
            data.SetUInt8((byte)DataType.UInt16);
            data.SetUInt16(it.ValidityWindow);
            //Add exec week days.
            GXCommon.SetData(settings, data, DataType.BitString, new GXBitString((byte)it.ExecWeekdays, 7));
            //Add exec spec days.
            GXCommon.SetData(settings, data, DataType.BitString, it.ExecSpecDays);
            //Add begin date.
            GXCommon.SetData(settings, data, DataType.OctetString, it.BeginDate);
            //Add end date.
            GXCommon.SetData(settings, data, DataType.OctetString, it.EndDate);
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
                GXCommon.SetObjectCount(Entries.Count, data);
                foreach (GXScheduleEntry it in Entries)
                {
                    AddEntry(settings, it, data);
                }
                return data.Array();
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <summary>
        /// Create a new entry.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <param name="it">The decoded fields of the schedule entry.</param>
        private GXScheduleEntry CreateEntry(GXDLMSSettings settings, List<object> it)
        {
            GXScheduleEntry item = new GXScheduleEntry();
            item.Index = Convert.ToUInt16(it[0]);
            item.Enable = (bool)it[1];
            string ln = GXCommon.ToLogicalName(it[2]);
            if (settings != null && ln != "0.0.0.0.0.0")
            {
                item.Script = (GXDLMSScriptTable)settings.Objects.FindByLN(ObjectType.ScriptTable, ln);
            }
            if (item.Script == null)
            {
                item.Script = new GXDLMSScriptTable(ln);
            }
            item.ScriptSelector = Convert.ToUInt16(it[3]);
            item.SwitchTime = (GXTime)GXDLMSClient.ChangeType((byte[])it[4], DataType.Time, settings.UseUtc2NormalTime);
            item.ValidityWindow = Convert.ToUInt16(it[5]);
            item.ExecWeekdays = (Weekdays)Convert.ToByte(it[6]);
            item.ExecSpecDays = Convert.ToString(it[7]);
            item.BeginDate = (GXDate)GXDLMSClient.ChangeType((byte[])it[8], DataType.Date, settings.UseUtc2NormalTime);
            item.EndDate = (GXDate)GXDLMSClient.ChangeType((byte[])it[9], DataType.Date, settings.UseUtc2NormalTime);
            return item;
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
                Entries.Clear();
                IEnumerable<object> arr = (IEnumerable<object>)e.Value;
                if (arr != null)
                {
                    foreach (List<object> it in arr)
                    {
                        Entries.Add(CreateEntry(settings, it));
                    }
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
            Entries.Clear();
            if (reader.IsStartElement("Entries", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXScheduleEntry it = new GXScheduleEntry();
                    it.Index = (byte)reader.ReadElementContentAsInt("Index");
                    it.Enable = reader.ReadElementContentAsInt("Enable") != 0;
                    string ln = reader.ReadElementContentAsString("LogicalName");
                    if (!string.IsNullOrEmpty(ln))
                    {
                        it.Script = new GXDLMSScriptTable(ln);
                    }
                    it.ScriptSelector = (byte)reader.ReadElementContentAsInt("ScriptSelector");
                    it.SwitchTime = reader.ReadElementContentAsTime("SwitchTime");
                    it.ValidityWindow = (byte)reader.ReadElementContentAsInt("ValidityWindow");
                    it.ExecWeekdays = (Weekdays)reader.ReadElementContentAsInt("ExecWeekdays");
                    it.ExecSpecDays = reader.ReadElementContentAsString("ExecSpecDays");
                    it.BeginDate = reader.ReadElementContentAsDate("BeginDate");
                    it.EndDate = reader.ReadElementContentAsDate("EndDate");
                    Entries.Add(it);
                }
                reader.ReadEndElement("Entries");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            if (Entries != null)
            {
                writer.WriteStartElement("Entries");
                foreach (GXScheduleEntry it in Entries)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Index", it.Index);
                    writer.WriteElementString("Enable", it.Enable);
                    if (it.Script != null)
                    {
                        writer.WriteElementString("LogicalName", it.Script.LogicalName);
                    }
                    writer.WriteElementString("ScriptSelector", it.ScriptSelector);
                    writer.WriteElementString("SwitchTime", it.SwitchTime);
                    writer.WriteElementString("ValidityWindow", it.ValidityWindow);
                    writer.WriteElementString("ExecWeekdays", (int)it.ExecWeekdays);
                    writer.WriteElementString("ExecSpecDays", it.ExecSpecDays);
                    writer.WriteElementString("BeginDate", it.BeginDate);
                    writer.WriteElementString("EndDate", it.EndDate);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();//Entries
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
            //Upload entries Value after load.
            if (Entries != null)
            {
                foreach (GXScheduleEntry it in Entries)
                {
                    GXDLMSScriptTable target = (GXDLMSScriptTable)reader.Objects.FindByLN(ObjectType.ScriptTable, it.Script.LogicalName);
                    if (target != null && target != it.Script)
                    {
                        it.Script = target;
                    }
                }
            }
        }

        #endregion
    }
}
