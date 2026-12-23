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
using Gurux.DLMS.Objects.Enums;
using System.Linq;

namespace Gurux.DLMS.Objects
{

    /// <summary>
    /// <para>A profile stores rows of captured object values. Its capture list defines the columns, while capture and sorting settings control how rows are collected and retained.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to read a load profile containing timestamps, energy readings and status values.</para>
    /// <para><b>Versions</b></para>
    /// <para>Versions 0 and 1 use the same attribute indexes and names. Use the object version and the device-supported access selections when retrieving profile rows.</para>
    /// <para><b>**Reading data**</b></para>
    /// <para>Data can be read in three different ways from profile generic objects.</para>
    /// <para>- Read all data - Read by range (between start and end time) - Read by entry (using index and count)</para>
    /// <para>Note!   You need to read or update Capture objects before reading the buffer.</para>
    /// <para>Read by range might cause problems with some meters. Some meters expect that start and end time are rounded to the nearest hour and they can't handle the seconds or minutes if they are not equal to zero.   Some meters are sending rows where the timestamp is higher than start time and some meters are sending rows where the timestamp is equal to start time.</para>
    /// <para>Read by range is problematic, because data must loop throught to find where data starts and where it ends. Also amount of rows is not known before data is filtered.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSProfileGeneric" />.</para>
    /// <para>COSEM interface class 7.</para>
    /// </remarks>
    public class GXDLMSProfileGeneric : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSProfileGeneric" /> class.
        /// </summary>
        public GXDLMSProfileGeneric()
        : this(null, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSProfileGeneric" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSProfileGeneric(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSProfileGeneric" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSProfileGeneric(string ln, ushort sn)
        : base(ObjectType.ProfileGeneric, ln, sn)
        {
            SortMethod = SortMethod.FiFo;
            Version = 1;
            From = DateTime.Now.Date;
            To = DateTime.Now.AddDays(1);
            AccessSelector = AccessRange.Last;
            Buffer = new List<object[]>();
            CaptureObjects = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
        }

        /// <summary>
        /// Gets or sets the client's saved selection mode for retrieving profile rows.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [System.Xml.Serialization.XmlIgnore()]
        public AccessRange AccessSelector
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the client's saved lower bound for retrieving profile rows, interpreted according to AccessSelector.
        /// </summary>
        [XmlIgnore()]
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        public object From
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the client's saved upper bound for retrieving profile rows, interpreted according to AccessSelector.
        /// </summary>
        [XmlIgnore()]
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        public object To
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the stored rows of captured values.</para>
        /// <para>Read Capture objects before decoding the buffer so the column definitions are available.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Buffer).</para>
        /// </remarks>
        [XmlIgnore()]
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        public List<object[]> Buffer
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the columns by listing each source object class, logical name, attribute index and data index. The data index can select an element of a structured attribute; zero selects the complete attribute.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Capture objects).</para>
        /// </remarks>
        [XmlArray("CaptureObjects")]
        public List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> CaptureObjects
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the automatic capture interval in seconds. A value of zero disables periodic capture.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Capture period).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 CapturePeriod
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects the ordering and retention rule, such as first-in first-out or sorting by a captured value.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Sort method).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(SortMethod.FiFo)]
        public SortMethod SortMethod
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the sorting key by object class, logical name, attribute index and data index.</para>
        /// <para>A captured Clock value can provide the time-based sorting key when the profile is configured that way.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Sort object).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(null)]
        public GXDLMSObject SortObject
        {
            get;
            set;
        }

        /// <summary>
        /// Selects the one-based attribute index of <see cref="SortObject" /> used to sort the profile buffer.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Sort object).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(0)]
        public int SortAttributeIndex
        {
            get;
            set;
        }

        /// <summary>
        /// Selects a component of the sort attribute when it is structured; zero selects the complete attribute value.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Sort object).</para>
        /// </remarks>
        [XmlIgnore()]
        [DefaultValue(0)]
        public int SortDataIndex
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the number of rows currently stored.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Entries in use).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 EntriesInUse
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the maximum number of rows the profile can hold.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Profile entries).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 ProfileEntries
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Buffer.ToArray(), CaptureObjects,
                              CapturePeriod, SortMethod,
                              SortObject, EntriesInUse, ProfileEntries
                            };
        }

        /// <summary>
        /// Returns the objects referenced by the capture definitions, in capture order.
        /// </summary>
        /// <returns>The objects referenced by the capture definitions, in capture order.</returns>
        public GXDLMSObject[] GetCaptureObject()
        {
            List<GXDLMSObject> list = new List<GXDLMSObject>();
            foreach (var it in CaptureObjects)
            {
                list.Add(it.Key);
            }
            return list.ToArray();
        }

        /// <summary>
        /// Builds the request to invoke the reset action.
        /// <para>Clears the buffer.</para>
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

        /// <summary>
        /// Builds the request to invoke the capture action.
        /// <para>Captures values from the capture object list to the buffer.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Capture(GXDLMSClient client)
        {
            return client.Method(this, 2, (sbyte)0);
        }

        /// <summary>
        /// Clears the buffer.
        /// </summary>
        public void Reset()
        {
            lock (this)
            {
                Buffer.Clear();
                EntriesInUse = 0;
            }
        }

        /// <summary>
        /// Copies the values of the objects to capture
        /// into the buffer by reading capture objects.
        /// </summary>
        /// <param name="server">The server providing object values and capture callbacks.</param>
        public void Capture(GXDLMSServer server)
        {
            Capture(server, false);
        }

        /// <summary>
        /// Copies the values of the objects to capture
        /// into the buffer by reading capture objects.
        /// </summary>
        /// <param name="server">The server providing object values and capture callbacks.</param>
        /// <param name="isInvoke">Whether capture was initiated by a COSEM action invocation.</param>
        private void Capture(GXDLMSServer server, bool isInvoke)
        {
            lock (this)
            {
                object[] values = new object[CaptureObjects.Count];
                int pos = 0;
                ValueEventArgs[] args = new ValueEventArgs[] { new ValueEventArgs(server, this, 2, 0, null) };
                server.NotifyRead(args);
                if (!isInvoke)
                {
                    server.NotifyPreAction(args);
                }
                if (!args[0].Handled)
                {
                    foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in CaptureObjects)
                    {
                        ValueEventArgs[] args2 = new ValueEventArgs[] { new ValueEventArgs(server, it.Key, it.Value.AttributeIndex, 0, null) };
                        server.InvokePreRead(args2);
                        if (it.Value.AttributeIndex == 0)
                        {
                            values[pos] = it.Key.GetValues();
                        }
                        else
                        {
                            values[pos] = it.Key.GetValues()[it.Value.AttributeIndex - 1];
                        }
                        server.InvokePostRead(args2);
                        ++pos;
                    }
                    lock (Buffer)
                    {
                        //Remove first items if buffer is full.
                        if (ProfileEntries != 0 && ProfileEntries == Buffer.Count)
                        {
                            --EntriesInUse;
                            Buffer.RemoveAt(0);
                        }
                        Buffer.Add(values);
                        ++EntriesInUse;
                    }
                }
                if (!isInvoke)
                {
                    server.NotifyPostAction(args);
                }
                server.NotifyPostRead(args);
            }
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                //Reset.
                Reset();
            }
            else if (e.Index == 2)
            {
                //Capture.
                Capture(e.Server, true);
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
            //CaptureObjects
            if (all || (CaptureObjects.Count == 0 && !base.IsRead(3)))
            {
                attributes.Add(3);
            }
            //CapturePeriod
            if (all || !base.IsRead(4))
            {
                attributes.Add(4);
            }
            //SortMethod
            if (all || !base.IsRead(5))
            {
                attributes.Add(5);
            }
            //SortObject
            if (all || !base.IsRead(6))
            {
                attributes.Add(6);
            }
            //Buffer
            attributes.Add(2);
            //EntriesInUse
            attributes.Add(7);
            //ProfileEntries
            if (all || !base.IsRead(8))
            {
                attributes.Add(8);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {Internal.GXCommon.GetLogicalNameString(), Properties.Resources.CosemBuffer, Properties.Resources.CosemCaptureObjects,
                             Properties.Resources.CosemCapturePeriod, Properties.Resources.CosemSortMethod, Properties.Resources.CosemSortObject, Properties.Resources.CosemEntriesInUse, Properties.Resources.CosemProfileEntries};
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { Properties.Resources.ResetLabel, Properties.Resources.CaptureLabel };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 1;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 8;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 2;
        }

        /// <summary>
        /// Returns buffer data.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <param name="e">The attribute read arguments, including selective access and block-transfer state.</param>
        /// <param name="table">The captured profile rows to encode.</param>
        /// <param name="columns">Columns to get. NULL if not used.</param>
        /// <returns>The encoded profile buffer or the next block when the response is split into blocks.</returns>
        byte[] GetData(GXDLMSSettings settings, ValueEventArgs e, List<object[]> table,
            List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> columns)
        {
            int pos = 0;
            List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> cols = columns;
            if (columns == null)
            {
                cols = CaptureObjects;
            }
            DataType[] types = new DataType[CaptureObjects.Count];
            foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in CaptureObjects)
            {
                if (it.Value.AttributeIndex == 0)
                {
                    types[pos] = DataType.Structure;
                }
                else
                {
                    types[pos] = it.Key.GetDataType(it.Value.AttributeIndex);
                }
                ++pos;
            }
            GXByteBuffer data = new GXByteBuffer();
            if (settings.Index == 0)
            {
                data.SetUInt8((byte)DataType.Array);
                if (e.RowEndIndex != 0)
                {
                    GXCommon.SetObjectCount((int)(e.RowEndIndex - e.RowBeginIndex), data);
                }
                else
                {
                    GXCommon.SetObjectCount(table.Count, data);
                }
            }

            foreach (object[] items in table)
            {
                data.SetUInt8((byte)DataType.Structure);
                GXCommon.SetObjectCount(cols.Count, data);
                pos = 0;
                DataType tp;
                foreach (object value in items)
                {
                    if (cols == null || cols.Contains(CaptureObjects[pos]))
                    {
                        tp = types[pos];
                        // Historical samples can have a different integer width from
                        // the current register. Keep the decoded cell type on clients.
                        if (settings != null && !settings.IsServer &&
                            (tp == DataType.Int64 || tp == DataType.UInt64 || tp == DataType.Int32 || tp == DataType.UInt32) &&
                            (value is int || value is uint || value is long || value is ulong))
                        {
                            tp = GXDLMSConverter.GetDLMSDataType(value);
                        }
                        if (tp == DataType.None)
                        {
                            tp = GXDLMSConverter.GetDLMSDataType(value);
                            types[pos] = tp;
                        }
                        if (value == null)
                        {
                            tp = DataType.None;
                        }
                        if (value is GXDLMSObject)
                        {
                            GXCommon.SetData(settings, data, tp, (value as GXDLMSObject).GetValues());
                        }
                        else
                        {
                            GXCommon.SetData(settings, data, tp, value);
                        }
                    }
                    ++pos;
                }
                ++settings.Index;
            }
            if (e.RowEndIndex != 0)
            {
                e.RowBeginIndex += (UInt32)table.Count;
            }
            else
            {
                settings.Index = 0;
            }
            return data.Array();
        }

        /// <summary>
        /// Get selected columns from parameters.
        /// </summary>
        /// <param name="selector">Is read by entry or range.</param>
        /// <param name="parameters">Received parameters where columns information is found.</param>
        /// <returns>Selected columns.</returns>
        public List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> GetSelectedColumns(int selector, Object parameters)
        {
            List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> columns = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
            if (selector == 0)
            {
                // Return all rows.
                columns.AddRange(CaptureObjects);
                return columns;
            }
            else if (selector == 1)
            {
                List<object> arr = null;
                if (parameters is List<object>)
                {
                    arr = (List<object>)parameters;
                }
                else if (parameters != null)
                {
                    arr = new List<object>((object[])parameters);
                }
                if (arr[3] is List<object>)
                {
                    arr = (List<object>)arr[3];
                }
                else if (arr[3] != null)
                {
                    arr = new List<object>((object[])arr[3]);
                }
                return GetColumns(arr);
            }
            else if (selector == 2)
            {
                List<object> arr = null;
                if (parameters is List<object>)
                {
                    arr = (List<object>)parameters;
                }
                else if (parameters != null)
                {
                    arr = new List<object>((object[])parameters);
                }
                int colStart = 1;
                int colCount = 0;
                if (arr.Count > 2)
                {
                    colStart = Convert.ToInt32(arr[2]);
                }
                if (arr.Count > 3)
                {
                    colCount = Convert.ToInt32(arr[3]);
                }
                else if (colStart != 1)
                {
                    colCount = CaptureObjects.Count;
                }
                if (colStart != 1 || colCount != 0)
                {
                    for (int pos = 0; pos != colCount; ++pos)
                    {
                        columns.Add(CaptureObjects[colStart + pos - 1]);
                    }
                }
                else
                {
                    // Return all rows.
                    columns.AddRange(CaptureObjects);
                }
                return columns;
            }
            else
            {
                throw new ArgumentOutOfRangeException(Properties.Resources.InvalidSelector);
            }
        }

        /// <summary>
        /// Get selected (filtered) columns.
        /// </summary>
        /// <param name="cols">Selected columns.</param>
        /// <returns>Selected columns.</returns>
        private List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> GetColumns(List<object> cols)
        {
            List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> columns = null;
            if (cols != null && cols.Count != 0)
            {
                columns = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
                foreach (object tmp in cols)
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
                    ObjectType ot = (ObjectType)Convert.ToInt32(it[0]);
                    String ln = GXCommon.ToLogicalName((byte[])it[1]);
                    short attributeIndex = Convert.ToInt16(it[2]);
                    short dataIndex = Convert.ToInt16(it[3]);
                    // Find columns and update only them.
                    foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> c in CaptureObjects)
                    {
                        if (c.Key.ObjectType == ot
                                && c.Value.AttributeIndex == attributeIndex
                                && c.Value.DataIndex == dataIndex
                                && c.Key.LogicalName.CompareTo(ln) == 0)
                        {
                            columns.Add(c);
                            break;
                        }
                    }
                }
            }
            return columns;
        }

        /// <summary>
        /// Encodes the selected profile rows, applying selective access and block-transfer limits.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        /// <returns>The encoded rows that fit in the current response.</returns>
        byte[] GetProfileGenericData(GXDLMSSettings settings, ValueEventArgs e)
        {
            List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> columns = null;
            //If all data is read.
            if (e.Selector == 0 || e.Parameters == null || e.RowEndIndex != 0)
            {
                return GetData(settings, e, Buffer, columns);
            }
            List<object> arr;
            if (e.Parameters is List<object>)
            {
                arr = (List<object>)e.Parameters;
            }
            else
            {
                arr = new List<object>((object[])e.Parameters);
            }
            List<object[]> table = new List<object[]>();
            lock (Buffer)
            {
                if (e.Selector == 1) //Read by range
                {
                    var arrOriginal = arr;
                    GXDataInfo info = new GXDataInfo();
                    info.Type = DataType.DateTime;
                    DateTime start = ((GXDateTime)GXCommon.GetData(settings, new GXByteBuffer((byte[])arr[1]), info)).Value.LocalDateTime;
                    info.Clear();
                    info.Type = DataType.DateTime;
                    DateTime end = ((GXDateTime)GXCommon.GetData(settings, new GXByteBuffer((byte[])arr[2]), info)).Value.LocalDateTime;
                    if (arr.Count > 3)
                    {
                        if (arr[3] is List<object>)
                        {
                            arr = (List<object>)arr[3];
                        }
                        else
                        {
                            arr = new List<object>((object[])arr[3]);
                        }
                        columns = GetColumns(arr);
                    }
                    var restricting = (List<object>)arrOriginal[0];
                    int restrictingColumn = CaptureObjects.FindIndex(c => (int)c.Key.ObjectType == Convert.ToInt32(restricting[0]) &&
                        c.Key.LogicalName == GXCommon.ToLogicalName(restricting[1]) && c.Value.AttributeIndex == Convert.ToInt32(restricting[2]) &&
                        c.Value.DataIndex == Convert.ToInt32(restricting[3]));
                    if (restrictingColumn < 0)
                    {
                        throw new ArgumentException(Properties.Resources.UnknownRestrictingObject);
                    }
                    foreach (object[] row in Buffer)
                    {
                        DateTime tm = row[restrictingColumn] is GXDateTime captured ? captured.Value.LocalDateTime : Convert.ToDateTime(row[restrictingColumn]);
                        if (tm >= start && tm <= end)
                        {
                            table.Add(row);
                        }
                    }
                }
                else if (e.Selector == 2)//Read by entry.
                {
                    int start = Convert.ToInt32(arr[0]);
                    if (start == 0)
                    {
                        start = 1;
                    }
                    int end = Convert.ToInt32(arr[1]);
                    if (end == 0)
                    {
                        end = Buffer.Count;
                    }
                    end = Math.Min(end, Buffer.Count);
                    int count = Math.Max(0, end - start + 1);
                    int firstColumn = arr.Count > 2 ? Convert.ToUInt16(arr[2]) : 1;
                    int lastColumn = arr.Count > 3 ? Convert.ToUInt16(arr[3]) : 0;
                    if (firstColumn == 0)
                    {
                        firstColumn = 1;
                    }
                    if (lastColumn == 0)
                    {
                        lastColumn = CaptureObjects.Count;
                    }
                    if (firstColumn > lastColumn || lastColumn > CaptureObjects.Count)
                    {
                        throw new ArgumentOutOfRangeException("columns");
                    }
                    columns = CaptureObjects.GetRange(firstColumn - 1, lastColumn - firstColumn + 1);

                    //Get rows.
                    // Starting index is 1.
                    for (int pos = 0; pos < count; ++pos)
                    {
                        if (pos + start - 1 == Buffer.Count)
                        {
                            break;
                        }
                        table.Add(Buffer[start + pos - 1]);
                    }
                }
                else
                {
                    throw new Exception(Properties.Resources.InvalidSelector);
                }
            }
            return GetData(settings, e, table, columns);
        }

        /// <summary>
        /// Returns captured objects.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <returns>The DLMS-encoded array describing the capture objects.</returns>
        byte[] GetColumns(GXDLMSSettings settings)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Array);
            //Add count
            GXCommon.SetObjectCount(CaptureObjects.Count, data);
            foreach (var it in CaptureObjects)
            {
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8(4);//Count
                GXCommon.SetData(settings, data, DataType.UInt16, it.Key.ObjectType);//ClassID
                GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(it.Key.LogicalName));//LN
                GXCommon.SetData(settings, data, DataType.Int8, it.Value.AttributeIndex); //Selected Attribute Index
                GXCommon.SetData(settings, data, DataType.UInt16, it.Value.DataIndex); //Selected Data Index
            }
            return data.Array();
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            DataType ret;
            switch (index)
            {
                case 1:
                    ret = DataType.OctetString;
                    break;
                case 2:
                    ret = DataType.Array;
                    break;
                case 3:
                    ret = DataType.Array;
                    break;
                case 4:
                    ret = DataType.UInt32;
                    break;
                case 5:
                    ret = DataType.Enum;
                    break;
                case 6:
                    ret = DataType.Structure;
                    break;
                case 7:
                    ret = DataType.UInt32;
                    break;
                case 8:
                    ret = DataType.UInt32;
                    break;
                default:
                    throw new ArgumentException(Properties.Resources.GetDataTypeFailedInvalidAttributeIndex);
            }
            return ret;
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
                return GetProfileGenericData(settings, e);
            }
            if (e.Index == 3)
            {
                return GetColumns(settings);
            }
            if (e.Index == 4)
            {
                return CapturePeriod;
            }
            if (e.Index == 5)
            {
                return SortMethod;
            }
            if (e.Index == 6)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8((byte)4); //Count
                if (SortObject == null)
                {
                    GXCommon.SetData(settings, data, DataType.UInt16, 0); //ClassID
                    GXCommon.SetData(settings, data, DataType.OctetString, new byte[6]); //LN
                    GXCommon.SetData(settings, data, DataType.Int8, 0); //Selected Attribute Index
                    GXCommon.SetData(settings, data, DataType.UInt16, 0); //Selected Data Index
                }
                else
                {
                    GXCommon.SetData(settings, data, DataType.UInt16, SortObject.ObjectType); //ClassID
                    GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(SortObject.LogicalName)); //LN
                    GXCommon.SetData(settings, data, DataType.Int8, SortAttributeIndex); //Selected Attribute Index
                    GXCommon.SetData(settings, data, DataType.UInt16, SortDataIndex); //Selected Data Index
                }
                return data.Array();
            }
            if (e.Index == 7)
            {
                return EntriesInUse;
            }
            if (e.Index == 8)
            {
                return ProfileEntries;
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <summary>
        /// Adds decoded profile rows while converting columns to their configured local representations.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void SetBuffer(GXDLMSSettings settings, ValueEventArgs e)
        {
            List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> cols = null;
            if (e.Parameters is List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>)
            {
                cols = (List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>)e.Parameters;
            }
            if (cols == null)
            {
                cols = CaptureObjects;
            }
            if (e.Value != null)
            {
                int index2;
                Nullable<DateTimeOffset> lastDate = null;
                List<object> lastRow = null;
                foreach (object tmp in (IEnumerable<object>)e.Value)
                {
                    List<object> row = new List<object>();
                    row.AddRange((IEnumerable<object>)tmp);
                    if (cols.Count != 0)
                    {
                        if (row.Count != cols.Count)
                        {
                            throw new Exception(Properties.Resources.TheNumberOfColumnsDoesNotMatch);
                        }
                        for (int pos = 0; pos != row.Count; ++pos)
                        {
                            if (cols == null)
                            {
                                index2 = 0;
                            }
                            else
                            {
                                index2 = cols[pos].Value.AttributeIndex;
                            }
                            DataType type;
                            //Actaris SL 7000 and ACE 6000 returns 0.
                            if (index2 > 0)
                            {
                                type = cols[pos].Key.GetUIDataType(index2);
                            }
                            else
                            {
                                type = DataType.None;
                            }
                            if (row[pos] is byte[] value)
                            {
                                if (type != DataType.None)
                                {
                                    row[pos] = GXDLMSClient.ChangeType(value, type, settings.UseUtc2NormalTime);
                                    if (row[pos] is GXDateTime)
                                    {
                                        GXDateTime dt = (GXDateTime)row[pos];
                                        lastDate = dt.Value;
                                    }
                                }
                            }
                            else if (type == DataType.DateTime && row[pos] == null && CapturePeriod != 0)
                            {
                                if (!lastDate.HasValue && Buffer.Count != 0)
                                {
                                    lastDate = ((GXDateTime)Buffer[Buffer.Count - 1].GetValue(pos)).Value;
                                }
                                if (lastDate.HasValue)
                                {
                                    if (SortMethod == SortMethod.FiFo || SortMethod == SortMethod.Smallest)
                                    {
                                        lastDate = lastDate.Value.AddSeconds(CapturePeriod);
                                    }
                                    else
                                    {
                                        lastDate = lastDate.Value.AddSeconds(-CapturePeriod);
                                    }
                                    row[pos] = new GXDateTime(lastDate.Value);
                                }
                            }
                            else if (type == DataType.DateTime)
                            {
                                if (row[pos] is UInt32)
                                {
                                    row[pos] = GXDateTime.FromUnixTime(((UInt32)row[pos]));
                                }
                                else if (row[pos] is UInt64)
                                {
                                    row[pos] = GXDateTime.FromHighResolutionTime(((UInt64)row[pos]));
                                }
                            }

                            if (cols[pos].Key is GXDLMSRegister && index2 == 2)
                            {
                                if (row[pos] != null)
                                {
                                    double scaler = (cols[pos].Key as GXDLMSRegister).Scaler;
                                    if (scaler != 1)
                                    {
                                        try
                                        {
                                            row[pos] = Convert.ToDouble(row[pos]) * scaler;
                                        }
                                        catch
                                        {
                                            //Skip error
                                        }
                                    }
                                }
                                else if (lastRow != null)
                                {
                                    row[pos] = lastRow[pos];
                                }
                            }
                            else if (cols[pos].Key is GXDLMSDemandRegister &&
                                (index2 == 2 || index2 == 3))
                            {
                                if (row[pos] != null)
                                {
                                    double scaler = (cols[pos].Key as GXDLMSDemandRegister).Scaler;
                                    if (scaler != 1)
                                    {
                                        try
                                        {
                                            row[pos] = Convert.ToDouble(row[pos]) * scaler;
                                        }
                                        catch
                                        {
                                            //Skip error
                                        }
                                    }
                                }
                                else if (lastRow != null)
                                {
                                    row[pos] = lastRow[pos];
                                }
                            }
                            else if (cols[pos].Key is GXDLMSRegister && index2 == 3)
                            {
                                if (row[pos] != null)
                                {
                                    try
                                    {
                                        GXDLMSRegister r = new GXDLMSRegister();
                                        ValueEventArgs v = new ValueEventArgs(r, 3, 0, null);
                                        v.Value = row[pos];
                                        (r as IGXDLMSBase).SetValue(null, v);
                                        row[pos] = new object[] { r.Scaler, r.Unit };
                                    }
                                    catch
                                    {
                                        //Skip error
                                    }
                                }
                                else if (lastRow != null)
                                {
                                    row[pos] = lastRow[pos];
                                }
                            }
                        }
                    }
                    Buffer.Add(row.ToArray());
                    lastRow = row;
                }
                if (settings.IsServer)
                {
                    EntriesInUse = (UInt32)Buffer.Count;
                }
            }
        }

        /// <summary>
        /// Decodes capture definitions into their target objects and attribute selectors.
        /// </summary>
        /// <param name="array">Received data.</param>
        /// <returns>The target objects paired with their attribute and data indexes.</returns>
        public static List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> GetCaptureObjects(object[] array)
        {
            List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> list = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
            List<object> tmp = new List<object>();
            tmp.AddRange(array);
            SetCaptureObjects(null, null, list, tmp);
            return list;
        }

        /// <summary>
        /// Decodes capture definitions into their target objects and attribute selectors.
        /// </summary>
        /// <param name="array">Received data.</param>
        /// <returns>The target objects paired with their attribute and data indexes.</returns>
        public static List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> GetCaptureObjects(List<object> array)
        {
            List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> list = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
            SetCaptureObjects(null, null, list, array);
            return list;
        }

        /// <summary>
        /// Resolves decoded capture-object descriptors and updates the destination capture list.
        /// </summary>
        /// <param name="parent">The profile owning the capture-object list.</param>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        /// <param name="array">The decoded capture-object descriptors.</param>
        private static void SetCaptureObjects(GXDLMSProfileGeneric parent,
            GXDLMSSettings settings,
            List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> list,
            IEnumerable<object> array)
        {
            GXDLMSConverter c = null;
            try
            {
                foreach (object it in array)
                {
                    List<object> tmp;
                    if (it is List<object>)
                    {
                        tmp = (List<object>)it;
                    }
                    else
                    {
                        tmp = new List<object>((object[])it);
                    }
                    if (tmp.Count != 4)
                    {
                        throw new GXDLMSException(Properties.Resources.InvalidStructureFormat);
                    }
                    int v = Convert.ToInt16(tmp[0]);
                    if (Enum.GetName(typeof(ObjectType), v) == null)
                    {
                        list.Clear();
                        return;
                    }
                    ObjectType type = (ObjectType)v;
                    string ln = GXCommon.ToLogicalName((byte[])tmp[1]);
                    int attributeIndex = Convert.ToInt16(tmp[2]);
                    int dataIndex = Convert.ToInt16(tmp[3]);
                    GXDLMSObject obj = null;
                    if (settings != null && settings.Objects != null)
                    {
                        obj = settings.Objects.FindByLN(type, ln);
                    }
                    //Create a new instance to avoid circular references.
                    if (obj == null || obj == parent)
                    {
                        obj = GXDLMSClient.CreateDLMSObject(settings, (int)type, null, 0, ln, 0, 2);
                        if (c == null)
                        {
                            c = settings?.Converter ?? new GXDLMSConverter(settings == null ? Standard.DLMS : settings.Standard);
                        }
                        c.UpdateOBISCodeInformation(obj);
                    }
                    list.Add(new GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>(obj, new GXDLMSCaptureObject(attributeIndex, dataIndex)));
                }
            }
            catch (Exception)
            {
                list.Clear();
            }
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
                SetBuffer(settings, e);
            }
            else if (e.Index == 3)
            {
                if (settings != null && settings.IsServer)
                {
                    Reset();
                }
                //Clear file
                if (e.Server != null)
                {
                    ValueEventArgs[] list = new ValueEventArgs[] { new ValueEventArgs(this, 1, 0, null) };
                    e.Server.NotifyPreAction(list);
                    e.Server.NotifyPostAction(list);
                }
                CaptureObjects.Clear();
                if (e.Value != null)
                {
                    SetCaptureObjects(this, settings, CaptureObjects, (IEnumerable<object>)e.Value);
                }
            }
            else if (e.Index == 4)
            {
                //Any write access to one of the attributes will automatically call a reset
                //and this call will propagate to all other profiles capturing this profile.
                if (settings != null && settings.IsServer)
                {
                    Reset();
                }
                CapturePeriod = Convert.ToUInt32(e.Value);
            }
            else if (e.Index == 5)
            {
                //Any write access to one of the attributes will automatically call a reset
                //and this call will propagate to all other profiles capturing this profile.
                if (settings != null && settings.IsServer)
                {
                    Reset();
                }
                SortMethod = (SortMethod)Convert.ToInt32(e.Value);
            }
            else if (e.Index == 6)
            {
                //Any write access to one of the attributes will automatically call a reset
                //and this call will propagate to all other profiles capturing this profile.
                if (settings != null && settings.IsServer)
                {
                    Reset();
                }

                List<object> tmp = null;
                if (e.Value is List<object>)
                {
                    tmp = (List<object>)e.Value;
                }
                else if (e.Value != null)
                {
                    tmp = new List<object>((object[])e.Value);
                }
                if (tmp != null)
                {
                    if (tmp.Count != 4)
                    {
                        throw new GXDLMSException(Properties.Resources.InvalidStructureFormat);
                    }
                    ObjectType type = (ObjectType)Convert.ToInt16(tmp[0]);
                    if (type != ObjectType.None)
                    {
                        string ln = GXCommon.ToLogicalName((byte[])tmp[1]);
                        SortAttributeIndex = Convert.ToInt16(tmp[2]);
                        SortDataIndex = Convert.ToInt16(tmp[3]);
                        SortObject = null;
                        foreach (var it in CaptureObjects)
                        {
                            if (it.Key.ObjectType == type && it.Key.LogicalName == ln)
                            {
                                SortObject = it.Key;
                                break;
                            }
                        }
                        if (SortObject == null)
                        {
                            SortObject = GXDLMSClient.CreateObject(type);
                            SortObject.LogicalName = ln;
                        }
                    }
                    else
                    {
                        SortObject = null;
                        SortAttributeIndex = 0;
                        SortDataIndex = 0;
                    }
                }
                else
                {
                    SortObject = null;
                }
            }
            else if (e.Index == 7)
            {
                EntriesInUse = Convert.ToUInt32(e.Value);
            }
            else if (e.Index == 8)
            {
                ProfileEntries = Convert.ToUInt32(e.Value);
                lock (Buffer) {
                    while (ProfileEntries != 0 && Buffer.Count > ProfileEntries)
                    {
                        Buffer.RemoveAt(0);
                    }
                    // A client may have read only a range of the remote buffer.
                    if (settings != null && settings.IsServer)
                    {
                        EntriesInUse = (uint)Buffer.Count;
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
            Buffer.Clear();
            if (reader.IsStartElement("Buffer", true))
            {
                while (reader.IsStartElement("Row", true))
                {
                    List<object> row = new List<object>();
                    while (reader.IsStartElement("Cell", false))
                    {
                        row.Add(reader.ReadElementContentAsObject("Cell", null, null, 0));
                    }
                    Buffer.Add(row.ToArray());
                }
                reader.ReadEndElement("Buffer");
            }
            CaptureObjects.Clear();
            if (reader.IsStartElement("CaptureObjects", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("ObjectType");
                    string ln = reader.ReadElementContentAsString("LN");
                    int ai = reader.ReadElementContentAsInt("Attribute");
                    int di = reader.ReadElementContentAsInt("Data");
                    GXDLMSCaptureObject co = new GXDLMSCaptureObject(ai, di);
                    GXDLMSObject obj = reader.Objects.FindByLN(ot, ln);
                    if (obj == null)
                    {
                        obj = GXDLMSClient.CreateObject(ot);
                        obj.LogicalName = ln;
                    }
                    CaptureObjects.Add(new GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>(obj, co));
                }
                reader.ReadEndElement("CaptureObjects");
            }
            CapturePeriod = Convert.ToUInt32(reader.ReadElementContentAsLong("CapturePeriod"));
            SortMethod = (SortMethod)reader.ReadElementContentAsInt("SortMethod");
            if (reader.IsStartElement("SortObject", true))
            {
                ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("ObjectType");
                string ln = reader.ReadElementContentAsString("LN");
                SortObject = reader.Objects.FindByLN(ot, ln);
                reader.ReadEndElement("SortObject");
            }
            EntriesInUse = (UInt32)reader.ReadElementContentAsInt("EntriesInUse");
            ProfileEntries = (UInt32)reader.ReadElementContentAsLong("ProfileEntries");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteStartElement("Buffer");
            if (Buffer != null)
            {
                GXDateTime lastdt = null;
                UInt32 add = CapturePeriod;
                //Some meters are returning 0 if capture period is one hour.
                if (add == 0)
                {
                    add = 60;
                }
                //Get data types.
                List<DataType> list = new List<DataType>();
                if (CaptureObjects != null && CaptureObjects.Count != 0)
                {
                    foreach (var it in CaptureObjects)
                    {
                        if (it.Value.AttributeIndex == 0)
                        {
                            list.Add(it.Key.GetDataType(it.Value.AttributeIndex));
                        }
                        else
                        {
                            list.Add(DataType.None);
                        }
                    }
                }
                foreach (object[] row in Buffer)
                {
                    writer.WriteStartElement("Row");
                    int pos = 0;
                    foreach (object it in row)
                    {
                        //If capture objects is not read.
                        if (CaptureObjects.Count > pos)
                        {
                            GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> c = CaptureObjects[pos];
                            ++pos;
                            if (CaptureObjects != null && c.Key is GXDLMSClock && c.Value.AttributeIndex == 2)
                            {
                                if (it != null)
                                {
                                    lastdt = (c.Key as GXDLMSClock).Time;
                                }
                                else if (lastdt != null)
                                {
                                    lastdt = new GXDateTime(lastdt.Value.AddMinutes(add));
                                    writer.WriteElementObject("Cell", lastdt);
                                    continue;
                                }
                                else
                                {
                                    writer.WriteElementObject("Cell", DateTime.MinValue);
                                }
                            }
                        }
                        writer.WriteElementObject("Cell", it);
                    }
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteStartElement("CaptureObjects");
            if (CaptureObjects != null)
            {
                foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in CaptureObjects)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("ObjectType", (int)it.Key.ObjectType);
                    writer.WriteElementString("LN", it.Key.LogicalName);
                    writer.WriteElementString("Attribute", it.Value.AttributeIndex);
                    writer.WriteElementString("Data", it.Value.DataIndex);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteElementString("CapturePeriod", CapturePeriod);
            writer.WriteElementString("SortMethod", (int)SortMethod);
            writer.WriteStartElement("SortObject");
            if (SortObject != null)
            {
                writer.WriteElementString("ObjectType", (int)SortObject.ObjectType);
                writer.WriteElementString("LN", SortObject.LogicalName);
            }
            writer.WriteEndElement();//SortObject
            writer.WriteElementString("EntriesInUse", EntriesInUse);
            writer.WriteElementString("ProfileEntries", ProfileEntries);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
            //Upload capture objects after load.
            if (CaptureObjects != null && CaptureObjects.Any())
            {
                List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> columns = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
                foreach (var it in CaptureObjects)
                {
                    var obj = it.Key;
                    GXDLMSObject target = reader.Objects.FindByLN(obj.ObjectType, obj.LogicalName);
                    if (target != null && target != obj)
                    {
                        obj = target;
                    }
                    columns.Add(new GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>(obj, it.Value));
                }
                CaptureObjects.Clear();
                CaptureObjects.AddRange(columns);
            }
        }
        #endregion
    }
}

