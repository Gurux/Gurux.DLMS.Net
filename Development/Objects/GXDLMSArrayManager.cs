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
    /// Associates an array identifier with a target object attribute.
    /// </summary>
    public class GXDLMSArrayManagerItem
    {
        /// <summary>
        /// Array object ID.
        /// </summary>
        public byte Id
        {
            get;
            set;
        }

        /// <summary>
        /// Array objects.
        /// </summary>
        public GXDLMSTargetObject Element { get; set; }
    }

    /// <summary>
    /// <para>An array manager provides a common way to access and maintain arrays stored in other objects. Each managed array is assigned a small identifier.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to retrieve or update selected entries in a large configuration table.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSArrayManager" />.</para>
    /// <para>COSEM interface class 123.</para>
    /// </remarks>
    public class GXDLMSArrayManager : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSArrayManager" /> class.
        /// </summary>
        public GXDLMSArrayManager()
        : this("0.0.18.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSArrayManager" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSArrayManager(string ln)
        : this(ln, 0)
        {
            Elements = new List<GXDLMSArrayManagerItem>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSArrayManager" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSArrayManager(string ln, ushort sn)
        : base(ObjectType.ArrayManager, ln, sn)
        {
            Elements = new List<GXDLMSArrayManagerItem>();
        }

        /// <summary>
        /// <para>Maps array identifiers to the objects and attributes containing the managed arrays.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Objects).</para>
        /// </remarks>
        [XmlArray("Objects")]
        public List<GXDLMSArrayManagerItem> Elements
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Elements };
        }

        #region IGXDLMSBase Members

        /// <summary>
        /// Builds the request to invoke the number of entries action.
        /// <para>Requests the number of entries in the managed array identified by the array identifier.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="id">The identifier of the managed array in the elements list.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] NumberOfEntries(GXDLMSClient client, byte id)
        {
            return client.Method(this, 1, id);
        }

        /// <summary>
        /// Parse the number of entries from the meter reply.
        /// </summary>
        /// <param name="reply">The decoded action-response value returned by the device.</param>
        /// <returns>Number of entries.</returns>
        public int ParseNumberOfEntries(byte[] reply)
        {
            return ParseNumberOfEntries(new GXByteBuffer(reply));
        }

        /// <summary>
        /// Parse the number of entries from the meter reply.
        /// </summary>
        /// <param name="reply">The decoded action-response value returned by the device.</param>
        /// <returns>Number of entries.</returns>
        public int ParseNumberOfEntries(GXByteBuffer reply)
        {
            GXDataInfo info = new GXDataInfo();
            return Convert.ToInt32(GXCommon.GetData(null, reply, info));
        }

        /// <summary>
        /// Builds the request to invoke the retrieve entries action.
        /// <para>Requests the entries in the specified inclusive range of the managed array.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="id">The identifier of the managed array in the elements list.</param>
        /// <param name="from">The one-based index of the first entry in the inclusive range.</param>
        /// <param name="to">The one-based index of the last entry in the inclusive range.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] RetrieveEntries(GXDLMSClient client, byte id, UInt16 from, UInt16 to)
        {
            GXByteBuffer reply = new GXByteBuffer();
            reply.SetUInt8(DataType.Structure);
            reply.SetUInt8(2);
            GXCommon.SetData(null, reply, DataType.UInt8, id);
            reply.SetUInt8(DataType.Structure);
            reply.SetUInt8(2);
            GXCommon.SetData(null, reply, DataType.UInt16, from);
            GXCommon.SetData(null, reply, DataType.UInt16, to);
            return client.Method(this, 2, reply.Array(), DataType.Structure);
        }

        /// <summary>
        /// Decodes the array entries returned by a retrieve entries action.
        /// </summary>
        /// <param name="reply">The decoded action-response value returned by the device.</param>
        /// <returns>The retrieved array entries in the order returned by the device.</returns>
        public List<object> ParseEntries(GXByteBuffer reply)
        {
            GXDataInfo info = new GXDataInfo();
            return (List<object>)GXCommon.GetData(null, reply, info);
        }

        /// <summary>
        /// Builds the request to invoke the insert entry action.
        /// <para>Inserts an entry at the specified position in the managed array.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="id">The identifier of the managed array in the elements list.</param>
        /// <param name="index">The one-based position of the entry to insert or replace.</param>
        /// <param name="entry">The new entry, with a value and type matching the managed array.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] InsertEntry(GXDLMSClient client, byte id, UInt16 index, object entry)
        {
            GXByteBuffer reply = new GXByteBuffer();
            reply.SetUInt8(DataType.Structure);
            reply.SetUInt8(2);
            GXCommon.SetData(null, reply, DataType.UInt8, id);
            reply.SetUInt8(DataType.Structure);
            reply.SetUInt8(2);
            GXCommon.SetData(null, reply, DataType.UInt16, index);
            GXCommon.SetData(null, reply, GXCommon.GetDLMSDataType(entry.GetType()), entry);
            return client.Method(this, 3, reply.Array(), DataType.Structure);
        }

        /// <summary>
        /// Builds the request to invoke the update entry action.
        /// <para>Replaces an entry at the specified position in the managed array.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 4. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="id">The identifier of the managed array in the elements list.</param>
        /// <param name="index">The one-based position of the entry to insert or replace.</param>
        /// <param name="entry">The replacement entry, with a value and type matching the managed array.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] UpdateEntry(GXDLMSClient client, byte id, UInt16 index, object entry)
        {
            GXByteBuffer reply = new GXByteBuffer();
            reply.SetUInt8(DataType.Structure);
            reply.SetUInt8(2);
            GXCommon.SetData(null, reply, DataType.UInt8, id);
            reply.SetUInt8(DataType.Structure);
            reply.SetUInt8(2);
            GXCommon.SetData(null, reply, DataType.UInt16, index);
            GXCommon.SetData(null, reply, GXCommon.GetDLMSDataType(entry.GetType()), entry);
            return client.Method(this, 4, reply.Array(), DataType.Structure);
        }

        /// <summary>
        /// Builds the request to invoke the remove entries action.
        /// <para>Removes the entries in the specified inclusive range of the managed array.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 5. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="id">The identifier of the managed array in the elements list.</param>
        /// <param name="from">The one-based index of the first entry in the inclusive range.</param>
        /// <param name="to">The one-based index of the last entry in the inclusive range.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] RemoveEntries(GXDLMSClient client, byte id, UInt16 from, UInt16 to)
        {
            GXByteBuffer reply = new GXByteBuffer();
            reply.SetUInt8(DataType.Structure);
            reply.SetUInt8(2);
            GXCommon.SetData(null, reply, DataType.UInt8, id);
            reply.SetUInt8(DataType.Structure);
            reply.SetUInt8(2);
            GXCommon.SetData(null, reply, DataType.UInt16, from);
            GXCommon.SetData(null, reply, DataType.UInt16, to);
            return client.Method(this, 5, reply.Array(), DataType.Structure);
        }

        /// <summary>
        /// Reads a managed array attribute and returns its encoded buffer positioned after the array type tag.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="target">The source object or profile entries to encode.</param>
        /// <param name="attributeIndex">The one-based index of the source attribute.</param>
        /// <param name="selector">The selective-access selector, or zero to read without selective access.</param>
        /// <param name="parameters">The decoded selective-access parameters, or null when no selection is needed.</param>
        /// <returns>The encoded array buffer positioned at its element count.</returns>
        private GXByteBuffer GetData(GXDLMSSettings settings, GXDLMSObject target, int attributeIndex,
            int selector = 0, object parameters = null)
        {
            //Check that data type is array.
            if (target.GetDataType(attributeIndex) == DataType.Array)
            {
                ValueEventArgs arg = new ValueEventArgs(target, attributeIndex, selector, parameters);
                object tmp = ((IGXDLMSBase)target).GetValue(settings, arg);
                if (tmp is byte[] bytes)
                {
                    GXByteBuffer bb = new GXByteBuffer(bytes);
                    //Get data type.
                    if (bb.GetUInt8() == (byte)DataType.Array)
                    {
                        return bb;
                    }
                }
            }
            throw new ArgumentException();
        }

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.ByteArray = true;
            byte[] ret = null;
            GXByteBuffer reply = new GXByteBuffer();
            switch (e.Index)
            {
                case 1:
                    NumberOfEntries(settings, e, (byte)e.Parameters, reply);
                    break;
                case 2:
                    {
                        GXStructure args = (GXStructure)e.Parameters;
                        RetrieveEntries(settings, e, args, reply);
                    }
                    break;
                case 3:
                    {
                        GXStructure args = (GXStructure)e.Parameters;
                        InsertEntry(settings, e, args);
                    }
                    break;
                case 4:
                    {
                        GXStructure args = (GXStructure)e.Parameters;
                        UpdateEntry(settings, e, args);
                    }
                    break;
                case 5:
                    {
                        GXStructure args = (GXStructure)e.Parameters;
                        RemoveEntries(settings, e, args);
                    }
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            if (reply.Size != 0)
            {
                ret = reply.Array();
            }
            return ret;
        }

        /// <summary>
        /// Handles the Array manager action that returns the number of entries in a managed array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        /// <param name="id">The identifier of the managed array.</param>
        /// <param name="reply">The destination buffer for the encoded action result.</param>
        private void NumberOfEntries(GXDLMSSettings settings, ValueEventArgs e, byte id, GXByteBuffer reply)
        {
            bool found = false;
            foreach (var it in Elements)
            {
                if (it.Id == id)
                {
                    if (it.Element.Target is GXDLMSProfileGeneric pg)
                    {
                        if (it.Element.AttributeIndex == 2)
                        {
                            //Entries in use is returned when buffer size is asked.
                            GXCommon.SetData(settings, reply, DataType.UInt32, pg.EntriesInUse);
                            found = true;
                        }
                    }
                    if (!found)
                    {
                        GXByteBuffer value = GetData(settings, it.Element.Target, it.Element.AttributeIndex);
                        int count = GXCommon.GetObjectCount(value);
                        DataType dt;
                        if (count <= byte.MaxValue)
                        {
                            dt = DataType.UInt8;
                        }
                        else if (count <= UInt16.MaxValue)
                        {
                            dt = DataType.UInt16;
                        }
                        else
                        {
                            dt = DataType.UInt32;
                        }
                        GXCommon.SetData(settings, reply, dt, count);
                        found = true;
                    }
                    break;
                }
            }
            if (!found)
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <summary>
        /// Handles the Array manager action that retrieves a range of entries.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        /// <param name="args">The decoded action parameter structure.</param>
        /// <param name="reply">The destination buffer for the encoded action result.</param>
        private void RetrieveEntries(GXDLMSSettings settings, ValueEventArgs e, GXStructure args, GXByteBuffer reply)
        {
            bool found = false;
            byte id = (byte)args[0];
            UInt16 from = (UInt16)((GXStructure)args[1])[0];
            UInt16 to = (UInt16)((GXStructure)args[1])[1];
            foreach (var it in Elements)
            {
                if (it.Id == id && from <= to && from > 0)
                {
                    object parameters = null;
                    if (it.Element.Target is GXDLMSProfileGeneric)
                    {
                        parameters = new object[] { null, null, from, to };
                    }
                    ValueEventArgs arg = new ValueEventArgs(it.Element.Target, it.Element.AttributeIndex, 2, parameters);
                    GXByteBuffer bb = new GXByteBuffer((byte[])((IGXDLMSBase)it.Element.Target).GetValue(settings, arg));
                    GXDataInfo info = new GXDataInfo();
                    GXArray arr = (GXArray)GXCommon.GetData(settings, bb, info);
                    //Change from to zero-based.
                    --from;
                    if (to < arr.Count)
                    {
                        arr.RemoveRange(to, arr.Count - to);
                    }
                    if (from != 0)
                    {
                        arr.RemoveRange(0, from);
                    }
                    GXCommon.SetData(settings, reply, DataType.Array, arr);
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <summary>
        /// Handles the Array manager action that inserts an entry into a managed array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        /// <param name="args">The decoded action parameter structure.</param>
        private void InsertEntry(GXDLMSSettings settings, ValueEventArgs e, GXStructure args)
        {
            bool found = false;
            byte id = (byte)args[0];
            foreach (var it in Elements)
            {
                if (it.Id == id)
                {
                    UInt16 index = (UInt16)((GXStructure)args[1])[0];
                    object data = ((GXStructure)args[1])[1];
                    ValueEventArgs arg = new ValueEventArgs(it.Element.Target, it.Element.AttributeIndex, 0, null);
                    GXByteBuffer bb = new GXByteBuffer((byte[])((IGXDLMSBase)it.Element.Target).GetValue(settings, arg));
                    GXDataInfo info = new GXDataInfo();
                    GXArray arr = (GXArray)GXCommon.GetData(settings, bb, info);
                    if (index == 0)
                    {
                        arr.Insert(0, data);
                    }
                    else if (index > arr.Count)
                    {
                        arr.Add(data);
                    }
                    else
                    {
                        //Add item after existing entry.
                        arr.Insert(index, data);
                    }
                    arg.Value = arr;
                    ((IGXDLMSBase)it.Element.Target).SetValue(settings, arg);
                    found = true;
                    break;
                }
            }
            if (!found)
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }
        /// <summary>
        /// Handles the Array manager action that replaces an entry in a managed array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        /// <param name="args">The decoded action parameter structure.</param>
        private void UpdateEntry(GXDLMSSettings settings, ValueEventArgs e, GXStructure args)
        {
            bool found = false;
            byte id = (byte)args[0];
            foreach (var it in Elements)
            {
                if (it.Id == id)
                {
                    UInt16 index = (UInt16)((GXStructure)args[1])[0];
                    object data = ((GXStructure)args[1])[1];
                    if (index > 0)
                    {
                        //Change index to zero-based.
                        --index;
                        ValueEventArgs arg = new ValueEventArgs(it.Element.Target, it.Element.AttributeIndex, 0, null);
                        GXByteBuffer bb = new GXByteBuffer((byte[])((IGXDLMSBase)it.Element.Target).GetValue(settings, arg));
                        GXDataInfo info = new GXDataInfo();
                        GXArray arr = (GXArray)GXCommon.GetData(settings, bb, info);
                        if (index < arr.Count)
                        {
                            arr[index] = data;
                            arg.Value = arr;
                            ((IGXDLMSBase)it.Element.Target).SetValue(settings, arg);
                            found = true;
                        }
                    }
                    break;
                }
            }
            if (!found)
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <summary>
        /// Handles the Array manager action that removes a range of entries.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        /// <param name="args">The decoded action parameter structure.</param>
        private void RemoveEntries(GXDLMSSettings settings, ValueEventArgs e, GXStructure args)
        {
            bool found = false;
            byte id = (byte)args[0];
            UInt16 from = (UInt16)((GXStructure)args[1])[0];
            UInt16 to = (UInt16)((GXStructure)args[1])[1];
            if (from != 0 && from <= to)
            {
                foreach (var it in Elements)
                {
                    if (it.Id == id)
                    {
                        UInt16 index = (UInt16)((GXStructure)args[1])[0];
                        object data = ((GXStructure)args[1])[1];
                        ValueEventArgs arg = new ValueEventArgs(it.Element.Target, it.Element.AttributeIndex, 0, null);
                        GXByteBuffer bb = new GXByteBuffer((byte[])((IGXDLMSBase)it.Element.Target).GetValue(settings, arg));
                        GXDataInfo info = new GXDataInfo();
                        GXArray arr = (GXArray)GXCommon.GetData(settings, bb, info);
                        //Change from to zero-based.
                        --from;
                        arr.RemoveRange(from, to - from);
                        arg.Value = arr;
                        ((IGXDLMSBase)it.Element.Target).SetValue(settings, arg);
                        found = true;
                        break;
                    }
                }
            }
            if (!found)
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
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
            //Array object list
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Objects" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Amount", "Retrieve", "Insert", "Update", "Remove" };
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
            return 5;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            switch (index)
            {
                case 1:
                    return DataType.OctetString;
                case 2:
                    return DataType.Array;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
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
                    {
                        int cnt = Elements == null ? 0 : Elements.Count;
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Array);
                        //Add count
                        GXCommon.SetObjectCount(cnt, data);
                        if (cnt != 0)
                        {
                            foreach (var it in Elements)
                            {
                                data.SetUInt8((byte)DataType.Structure);
                                data.SetUInt8(2); //Count
                                GXCommon.SetData(settings, data, DataType.UInt8, it.Id);
                                data.SetUInt8((byte)DataType.Structure);
                                data.SetUInt8(3); //Count
                                GXCommon.SetData(settings, data, DataType.UInt16, it.Element.Target.ObjectType);
                                GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(it.Element.Target.LogicalName));
                                GXCommon.SetData(settings, data, DataType.Int8, it.Element.AttributeIndex);
                            }
                        }
                        return data.Array();
                    }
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
                    Elements.Clear();
                    if (e.Value != null)
                    {
                        List<object> item;
                        foreach (object tmp in (IEnumerable<object>)e.Value)
                        {
                            if (tmp is List<object>)
                            {
                                item = (List<object>)tmp;
                            }
                            else
                            {
                                item = new List<object>((object[])tmp);
                            }
                            var tmp2 = new GXDLMSArrayManagerItem() { Id = (byte)item[0] };
                            GXStructure a = (GXStructure)item[1];
                            ObjectType ot = (ObjectType)Convert.ToInt32(a[0]);
                            var obj = GXDLMSClient.CreateObject(ot);
                            obj.LogicalName = GXCommon.ToLogicalName(a[1]);
                            sbyte attributeIndex = (sbyte)a[2];
                            tmp2.Element = new GXDLMSTargetObject(obj, attributeIndex);
                            Elements.Add(tmp2);
                        }
                    }
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            Elements.Clear();
            if (reader.IsStartElement("Elements", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    var item = new GXDLMSArrayManagerItem()
                    {
                        Id = (byte)reader.ReadElementContentAsInt("Id")
                    };
                    if (reader.IsStartElement("Target", true))
                    {
                        ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("Type");
                        var obj = GXDLMSClient.CreateObject(ot);
                        obj.LogicalName = reader.ReadElementContentAsString("LN");
                        int index = reader.ReadElementContentAsInt("Index");
                        item.Element = new GXDLMSTargetObject(obj, index);
                        reader.ReadEndElement("Target");
                    }
                    reader.ReadEndElement("Item");
                    Elements.Add(item);
                }
                reader.ReadEndElement("Elements");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteStartElement("Elements");
            if (Elements != null)
            {
                foreach (var it in Elements)
                {
                    writer.WriteStartElement("Item");
                    //Some meters are returning time here, not date-time.
                    writer.WriteElementString("Id", it.Id);
                    writer.WriteStartElement("Target");
                    writer.WriteElementString("Type", (UInt16)it.Element.Target.ObjectType);
                    writer.WriteElementString("LN", it.Element.Target.LogicalName);
                    writer.WriteElementString("Index", it.Element.AttributeIndex);
                    writer.WriteEndElement();
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
            //Update element objects after read.
            foreach (var it in Elements)
            {
                if (it.Element != null && it.Element.Target != null)
                {
                    var obj = reader.Objects.FindByLN(it.Element.Target.ObjectType, it.Element.Target.LogicalName);
                    if (obj != null)
                    {
                        it.Element.Target = obj;
                    }
                }
            }
        }
        #endregion
    }
}
