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
using System.Linq;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>Compact data stores captured values in a compact binary representation. A template describes the data types so a reader can decode the buffer without repeated type information.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to collect a fixed set of measurements while reducing the size of stored or transmitted data.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability depends on the object version reported by the meter (version 0: attributes 1-6; version 1: attributes 1-6). Use the version-specific descriptions above when an attribute's meaning or representation differs.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCompactData" />.</para>
    /// <para>COSEM interface class 62.</para>
    /// </remarks>
    public class GXDLMSCompactData : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCompactData" /> class.
        /// </summary>
        public GXDLMSCompactData()
        : this("0.0.66.0.1.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCompactData" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSCompactData(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCompactData" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSCompactData(string ln, ushort sn)
        : base(ObjectType.CompactData, ln, sn)
        {
            CaptureObjects = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
            Version = 1;
        }

        /// <summary>
        /// <para>Contains the compact encoded captured values.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Buffer).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] Buffer
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the source objects, attribute indexes and optional element indexes to capture.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Capture objects).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> CaptureObjects
        {
            get;
            internal set;
        }

        /// <summary>
        /// <para>Identifies the template associated with the buffer.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Template id).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte TemplateId
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Describes the structure and data types required to decode the buffer.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Template description).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] TemplateDescription
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects how captures are initiated, such as explicit capture or capture when the buffer is read.</para>
        /// <para>In read-based capture, reading the buffer initiates capture. In action-based capture, the Capture action initiates it.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Capture method).</para>
        /// </remarks>
        [XmlIgnore()]
        public CaptureMethod CaptureMethod
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Buffer, CaptureObjects, TemplateId, TemplateDescription, CaptureMethod };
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
                Capture(e.Server);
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
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //TemplateDescription
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //Buffer
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //TemplateId
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //CaptureMethod
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Buffer", "CaptureObjects", "TemplateId", "TemplateDescription", "CaptureMethod" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Reset", "Capture" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 1;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 6;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 2;
        }

        /// <summary>
        /// Decodes the compact-array template into its data-type description.
        /// </summary>
        /// <param name="value">The value to encode or assign.</param>
        /// <returns>The decoded compact-array data-type description.</returns>
        public static List<object> GetDataTypes(byte[] value)
        {
            if (value == null || value.Length == 0)
            {
                return new List<object>();
            }
            GXDataInfo info = new GXDataInfo();
            object ret = GXCommon.GetCompactArray(new GXByteBuffer(value), info, true);
            return ((List<object>)ret);
        }

        /// <summary>
        /// Decodes compact-array values using the supplied template description.
        /// </summary>
        /// <param name="columns">The compact-array template describing the columns.</param>
        /// <param name="value">The value to encode or assign.</param>
        /// <returns>The decoded compact-array values.</returns>
        public static List<object> GetData(byte[] columns, byte[] value)
        {
            if (columns == null || columns.Length == 0 ||
                value == null || value.Length == 0)
            {
                return new GXArray();
            }
            GXDataInfo info = new GXDataInfo();
            GXByteBuffer bb = new GXByteBuffer();
            bb.Set(columns);
            GXCommon.SetObjectCount(value.Length, bb);
            bb.Set(value);
            List<object> tmp = (List<object>)GXCommon.GetCompactArray(bb, info, false);
            return tmp;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            switch (index)
            {
                case 1:
                    return DataType.OctetString;
                case 2:
                    return DataType.OctetString;
                case 3:
                    return DataType.Array;
                case 4:
                    return DataType.UInt8;
                case 5:
                    return DataType.OctetString;
                case 6:
                    return DataType.Enum;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <summary>
        /// Returns captured objects.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <returns>The DLMS-encoded array describing the capture objects.</returns>
        byte[] GetCaptureObjects(GXDLMSSettings settings)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Array);
            //Add count
            GXCommon.SetObjectCount(CaptureObjects.Count, data);
            foreach (var it in CaptureObjects)
            {
                data.SetUInt8((byte)DataType.Structure);
                //Count
                data.SetUInt8((byte)(Version == 0 ? 4 : 5));
                //ClassID
                GXCommon.SetData(settings, data, DataType.UInt16, it.Key.ObjectType);
                //LN
                GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(it.Key.LogicalName));
                //Selected Attribute Index
                GXCommon.SetData(settings, data, DataType.Int8, it.Value.AttributeIndex);
                //Selected Data Index
                GXCommon.SetData(settings, data, DataType.UInt16, it.Value.DataIndex);
                if (Version >= 1)
                {
                    GXDLMSRestriction r = it.Value.Restriction ?? new GXDLMSRestriction();
                    data.SetUInt8(DataType.Structure);
                    data.SetUInt8(2);
                    GXCommon.SetData(settings, data, DataType.Enum, r.Type);
                    if (r.Type == RestrictionType.None)
                    {
                        data.SetUInt8(DataType.None);
                    }
                    else
                    {
                        DataType bound = r.Type == RestrictionType.Date ? DataType.OctetString : DataType.UInt32;
                        data.SetUInt8(DataType.Structure);
                        data.SetUInt8(2);
                        GXCommon.SetData(settings, data, bound, r.From);
                        GXCommon.SetData(settings, data, bound, r.To);
                    }
                }
            }
            return data.Array();
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    return Buffer;
                case 3:
                    return GetCaptureObjects(settings);
                case 4:
                    return TemplateId;
                case 5:
                    return TemplateDescription;
                case 6:
                    return CaptureMethod;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return null;
        }

        /// <summary>
        /// Resolves decoded capture-object descriptors and updates the destination capture list.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        /// <param name="array">The decoded capture-object descriptors.</param>
        private void SetCaptureObjects(GXDLMSSettings settings, List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> list, IEnumerable<object> array)
        {
            GXDLMSConverter c = null;
            list.Clear();
            try
            {
                if (array != null)
                {
                    foreach (object tmp in array)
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
                        if (Version == 0 && it.Count != 4)
                        {
                            throw new GXDLMSException("Invalid structure format.");
                        }
                        else if (Version == 1 && it.Count != 5)
                        {
                            throw new GXDLMSException("Invalid structure format.");
                        }
                        int v = Convert.ToInt16(it[0]);
                        if (Enum.GetName(typeof(ObjectType), v) == null)
                        {
                            list.Clear();
                            return;
                        }
                        ObjectType type = (ObjectType)v;
                        string ln = GXCommon.ToLogicalName((byte[])it[1]);
                        int attributeIndex = Convert.ToInt16(it[2]);
                        //If profile generic selective access is used.
                        if (attributeIndex < 0)
                        {
                            attributeIndex = 2;
                        }
                        int dataIndex = Convert.ToUInt16(it[3]);
                        GXDLMSRestriction restriction = null;
                        if (Version != 0 && it.Count > 4)
                        {
                            GXStructure s = (GXStructure)it[4];
                            restriction = new GXDLMSRestriction();
                            restriction.Type = (RestrictionType)Convert.ToInt32(s[0]);
                            if (s.Count != 2 || (restriction.Type == RestrictionType.None && s[1] != null))
                            {
                                throw new GXDLMSException("Invalid structure format.");
                            }
                            if (restriction.Type != RestrictionType.None)
                            {
                                var bounds = (IList<object>)s[1];
                                if (bounds.Count != 2 || (restriction.Type != RestrictionType.Date && restriction.Type != RestrictionType.Entry))
                                {
                                    throw new GXDLMSException("Invalid structure format.");
                                }
                                restriction.From = bounds[0];
                                restriction.To = bounds[1];
                            }
                        }
                        GXDLMSObject obj = null;
                        if (settings != null && settings.Objects != null)
                        {
                            obj = settings.Objects.FindByLN(type, ln);
                        }
                        if (obj == null)
                        {
                            obj = GXDLMSClient.CreateDLMSObject(settings, (int)type, null, 0, ln, 0, 2);
                            if (c == null)
                            {
                                c = settings?.Converter ?? new GXDLMSConverter();
                            }
                            c.UpdateOBISCodeInformation(obj);
                        }
                        list.Add(new GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>(obj, new GXDLMSCaptureObject(attributeIndex, dataIndex, restriction)));
                    }
                }
            }
            catch (Exception)
            {
                list.Clear();
                throw;
            }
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
                    if (e.Value is byte[])
                    {
                        Buffer = (byte[])e.Value;
                    }
                    else if (e.Value is string)
                    {
                        Buffer = GXCommon.HexToBytes((string)e.Value);
                    }
                    break;
                case 3:
                    SetCaptureObjects(settings, CaptureObjects, (IEnumerable<object>)e.Value);
                    if (settings != null && settings.IsServer)
                    {
                        UpdateTemplateDescription();
                    }
                    break;
                case 4:
                    TemplateId = (byte)e.Value;
                    break;
                case 5:
                    TemplateDescription = (byte[])e.Value;
                    break;
                case 6:
                    CaptureMethod = (CaptureMethod)Convert.ToByte(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            Buffer = GXCommon.HexToBytes(reader.ReadElementContentAsString("Buffer"));
            CaptureObjects.Clear();
            if (reader.IsStartElement("CaptureObjects", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("ObjectType");
                    string ln = reader.ReadElementContentAsString("LN")?.Trim();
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
            TemplateId = (byte)reader.ReadElementContentAsInt("TemplateId");
            TemplateDescription = GXCommon.HexToBytes(reader.ReadElementContentAsString("TemplateDescription"));
            CaptureMethod = (CaptureMethod)reader.ReadElementContentAsInt("CaptureMethod");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Buffer", GXCommon.ToHex(Buffer, false));
            writer.WriteStartElement("CaptureObjects");
            if (CaptureObjects.Count != 0)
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
            writer.WriteElementString("TemplateId", TemplateId);
            writer.WriteElementString("TemplateDescription", GXCommon.ToHex(TemplateDescription, false));
            writer.WriteElementString("CaptureMethod", (int)CaptureMethod);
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

        /// <summary>
        /// Clears the local compact-data buffer.
        /// </summary>
        public void Reset()
        {
            lock (this)
            {
                Buffer = null;
            }
        }

        /// <summary>
        /// Appends selected array data to the compact-data capture buffer without per-value type tags.
        /// </summary>
        /// <param name="server">The server providing capture values or access-right callbacks.</param>
        /// <param name="tmp">The buffer containing the typed captured value.</param>
        /// <param name="bb">The destination buffer for compact captured data.</param>
        /// <param name="index">The selected entry or element index.</param>
        private static void CaptureArray(GXDLMSServer server, GXByteBuffer tmp, GXByteBuffer bb, int index)
        {
            //Skip type.
            tmp.GetUInt8();
            int cnt = GXCommon.GetObjectCount(tmp);
            for (int pos = 0; pos != cnt; ++pos)
            {
                if (index == -1 || index == pos)
                {
                    DataType dt = (DataType)tmp.GetUInt8(tmp.Position);
                    if (dt == DataType.Structure || dt == DataType.Array)
                    {
                        CaptureArray(server, tmp, bb, -1);
                    }
                    else
                    {
                        CaptureValue(server, tmp, bb);
                    }
                    if (index == pos)
                    {
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Appends a captured value to the compact-data buffer without its outer data-type tag.
        /// </summary>
        /// <param name="server">The server providing capture values or access-right callbacks.</param>
        /// <param name="tmp">The buffer containing the typed captured value.</param>
        /// <param name="bb">The destination buffer for compact captured data.</param>
        private static void CaptureValue(GXDLMSServer server, GXByteBuffer tmp, GXByteBuffer bb)
        {
            GXByteBuffer tmp2 = new GXByteBuffer();
            GXDataInfo info = new GXDataInfo();
            object value = GXCommon.GetData(server.Settings, tmp, info);
            GXCommon.SetData(server.Settings, tmp2, info.Type, value);
            //If data is empty.
            if (tmp2.Size == 1)
            {
                bb.SetUInt8(0);
            }
            else
            {
                tmp2.Position = 1;
                bb.Set(tmp2);
            }
        }

        /// <summary>
        /// Captures the configured object attributes into the local compact-data buffer.
        /// </summary>
        public void Capture()
        {
            Capture(null);
        }

        /// <summary>
        /// Captures the configured object attributes into the local compact-data buffer.
        /// </summary>
        /// <param name="server">The server providing object values and capture callbacks.</param>
        internal void Capture(GXDLMSServer server)
        {
            lock (this)
            {
                GXByteBuffer bb = new GXByteBuffer();
                ValueEventArgs[] args = new ValueEventArgs[] { new ValueEventArgs(server, this, 2, 0, null) };
                Buffer = null;
                if (server != null)
                {
                    server.NotifyPreAction(args);
                    server.NotifyRead(args);
                }
                if (!args[0].Handled)
                {
                    foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in CaptureObjects)
                    {
                        ValueEventArgs e = new ValueEventArgs(server, it.Key, it.Value.AttributeIndex, 0, null);
                        object value = (it.Key as IGXDLMSBase).GetValue(server == null ? null : server.Settings, e);
                        DataType dt = (it.Key as IGXDLMSBase).GetDataType(it.Value.AttributeIndex);
                        if ((value is byte[] || value is GXByteBuffer[]) && (dt == DataType.Structure || dt == DataType.Array))
                        {
                            GXByteBuffer tmp;
                            if (value is byte[])
                            {
                                tmp = new GXByteBuffer((byte[])value);
                            }
                            else
                            {
                                tmp = (GXByteBuffer)value;
                            }
                            CaptureArray(server, tmp, bb, it.Value.DataIndex - 1);
                        }
                        else
                        {
                            GXByteBuffer tmp = new GXByteBuffer();
                            GXCommon.SetData(server == null ? null : server.Settings, tmp, dt, value);
                            //If data is empty.
                            if (tmp.Size == 1)
                            {
                                bb.SetUInt8(0);
                            }
                            else
                            {
                                tmp.Position = 1;
                                bb.Set(tmp);
                            }
                        }
                    }
                    Buffer = bb.Array();
                }
                if (server != null)
                {
                    server.NotifyPostRead(args);
                    server.NotifyPostAction(args);
                }
            }
        }

        /// <summary>
        /// Builds the compact-data template description from an encoded captured value.
        /// </summary>
        /// <param name="columns">The destination buffer for the compact-data type description.</param>
        /// <param name="data">The destination or source buffer containing DLMS-encoded data.</param>
        /// <param name="index">The selected entry or element index.</param>
        private static void UpdateTemplateDescription(GXByteBuffer columns, GXByteBuffer data, int index)
        {
            DataType ch = (DataType)data.GetUInt8();
            int count = GXCommon.GetObjectCount(data);
            if (index == -1)
            {
                columns.SetUInt8(ch);
                if (ch == DataType.Array)
                {
                    columns.SetUInt16((UInt16)count);
                }
                else
                {
                    columns.SetUInt8((byte)count);
                }
            }
            GXDataInfo info = new GXDataInfo();
            for (int pos = 0; pos < count; ++pos)
            {
                //If all data is captured.
                if (index == -1 || pos == index)
                {
                    DataType dt = (DataType)data.GetUInt8(data.Position);
                    if (dt == DataType.Array || dt == DataType.Structure)
                    {
                        UpdateTemplateDescription(columns, data, -1);
                        if (ch == DataType.Array)
                        {
                            break;
                        }
                    }
                    else
                    {
                        info.Clear();
                        columns.SetUInt8((byte)dt);
                        //Get data.
                        GXCommon.GetData(null, data, info);
                    }
                    if (index == pos)
                    {
                        break;
                    }
                }
            }
        }

        /// <summary>
        /// Update template description.
        /// </summary>
        public void UpdateTemplateDescription()
        {
            lock (this)
            {
                GXByteBuffer bb = new GXByteBuffer();
                Buffer = null;
                bb.SetUInt8((byte)DataType.Structure);
                GXCommon.SetObjectCount(CaptureObjects.Count, bb);
                foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in CaptureObjects)
                {
                    DataType dt = (it.Key as IGXDLMSBase).GetDataType(it.Value.AttributeIndex);
                    if (dt == DataType.Array || dt == DataType.Structure)
                    {
                        ValueEventArgs e = new ValueEventArgs(null, it.Value.AttributeIndex, 0, null);
                        GXByteBuffer data = new GXByteBuffer();
                        object v = ((IGXDLMSBase)it.Key).GetValue(null, e);
                        if (v is byte[])
                        {
                            data.Set((byte[])v);
                        }
                        else
                        {
                            data = (GXByteBuffer)v;
                        }
                        UpdateTemplateDescription(bb, data, ((GXDLMSCaptureObject)it.Value).DataIndex - 1);
                    }
                    else
                    {
                        bb.SetUInt8(dt);
                    }
                }
                TemplateDescription = bb.Array();
            }
        }


        /// <summary>
        /// Convert compact data buffer to array of values.
        /// </summary>
        /// <param name="templateDescription">Template description byte array.</param>
        /// <param name="buffer">Buffer byte array.</param>
        /// <returns>Values from byte buffer.</returns>
        public List<object> GetValues(byte[] templateDescription, byte[] buffer)
        {
            //If templateDescription or buffer is not given.
            if (templateDescription == null || buffer == null || templateDescription.Length == 0 || buffer.Length == 0)
            {
                throw new ArgumentException();
            }
            GXDataInfo info = new GXDataInfo();
            object tmp;
            GXByteBuffer data = new GXByteBuffer();
            data.Set(templateDescription);
            GXCommon.SetObjectCount(buffer.Length, data);
            data.Set(buffer);
            info.Type = DataType.CompactArray;
            tmp = GXCommon.GetData(null, data, info);
            return (List<object>)tmp;
        }
    }
}
