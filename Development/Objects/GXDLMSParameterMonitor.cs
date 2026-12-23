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
using System.Globalization;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>A parameter monitor records a change to one of a configured set of attributes. It provides the changed parameter and the time of that change.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to identify the latest change to an important meter configuration setting.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSParameterMonitor" />.</para>
    /// <para>COSEM interface class 65.</para>
    /// </remarks>
    public class GXDLMSParameterMonitor : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>COSEM attribute 5, version 1 and later.</summary>
        public byte[] ParameterListName { get; set; } = new byte[0];

        /// <summary>COSEM attribute 6, version 1 and later.</summary>
        public byte HashAlgorithmId { get; set; } = 0;

        /// <summary>COSEM attribute 7, version 1 and later.</summary>
        public byte[] ParameterValueDigest { get; set; } = new byte[0];

        /// <summary>COSEM attribute 8, version 1 and later.</summary>
        public GXStructure ParameterValues { get; set; } = new GXStructure();

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSParameterMonitor" /> class.
        /// </summary>
        public GXDLMSParameterMonitor()
        : this("0.0.16.2.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSParameterMonitor" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSParameterMonitor(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSParameterMonitor" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSParameterMonitor(string ln, ushort sn)
        : base(ObjectType.ParameterMonitor, ln, sn)
        {
            Parameters = new List<GXDLMSTarget>();
            ChangedParameter = new GXDLMSTarget();
        }

        /// <summary>
        /// <para>Identifies the most recently changed object and attribute, together with its recorded value.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Changed parameter).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSTarget ChangedParameter
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Records when the monitored parameter change occurred.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Capture time).</para>
        /// </remarks>
        [XmlIgnore()]
        public DateTime CaptureTime
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the objects and attributes whose changes are monitored.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Parameters).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXDLMSTarget> Parameters
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            object[] result = new object[] { LogicalName, ChangedParameter, CaptureTime, Parameters };
            if (Version >= 1) {
                System.Array.Resize(ref result, 8);
                result[4] = ParameterListName;
                result[5] = HashAlgorithmId;
                result[6] = ParameterValueDigest;
                result[7] = ParameterValues;
            }
            return result;
        }

        /// <summary>
        /// Inserts a new entry in the table.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="entry">The object and attribute index to add to the monitored parameter list.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Insert(GXDLMSClient client, GXDLMSTarget entry)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(3);
            GXCommon.SetData(null, bb, DataType.UInt16, entry.Target.ObjectType);
            GXCommon.SetData(null, bb, DataType.OctetString, GXCommon.LogicalNameToBytes(entry.Target.LogicalName));
            GXCommon.SetData(null, bb, DataType.Int8, entry.AttributeIndex);
            return client.Method(this, 1, bb.Array(), DataType.Array);
        }

        /// <summary>
        /// Deletes an entry from the table.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="entry">The object and attribute index to remove from the monitored parameter list.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Delete(GXDLMSClient client, GXDLMSTarget entry)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(3);
            GXCommon.SetData(null, bb, DataType.UInt16, entry.Target.ObjectType);
            GXCommon.SetData(null, bb, DataType.OctetString, GXCommon.LogicalNameToBytes(entry.Target.LogicalName));
            GXCommon.SetData(null, bb, DataType.Int8, entry.AttributeIndex);
            return client.Method(this, 2, bb.Array(), DataType.Array);
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index != 1 && e.Index != 2)
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            else
            {
                if (e.Index == 1)
                {
                    List<object> tmp = (List<object>)e.Parameters;
                    ObjectType type = (ObjectType)Convert.ToUInt16(tmp[0]);
                    string ln = GXCommon.ToLogicalName((byte[])tmp[1]);
                    byte index = Convert.ToByte(tmp[2]);
                    foreach (GXDLMSTarget item in Parameters)
                    {
                        if (item.Target.ObjectType == type && item.Target.LogicalName == ln && item.AttributeIndex == index)
                        {
                            Parameters.Remove(item);
                            break;
                        }
                    }
                    GXDLMSTarget it = new GXDLMSTarget();
                    it.Target = settings.Objects.FindByLN(type, (byte[])tmp[1]);
                    if (it.Target == null)
                    {
                        it.Target = GXDLMSClient.CreateObject(type);
                        it.Target.LogicalName = ln;
                    }
                    it.AttributeIndex = index;
                    Parameters.Add(it);
                }
                else if (e.Index == 2)
                {
                    List<object> tmp = (List<object>)e.Parameters;
                    ObjectType ot = (ObjectType)Convert.ToUInt16(tmp[0]);
                    string ln = GXCommon.ToLogicalName((byte[])tmp[1]);
                    byte index = Convert.ToByte(tmp[2]);
                    foreach (GXDLMSTarget item in Parameters)
                    {
                        if (item.Target.ObjectType == ot && item.Target.LogicalName == ln && item.AttributeIndex == index)
                        {
                            Parameters.Remove(item);
                            break;
                        }
                    }
                }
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
            //ChangedParameter
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //CaptureTime
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //Parameters
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            if (Version >= 1) {
                for (int i = 5; i <= 8; ++i) {
                    if (all || CanRead(i)) { attributes.Add(i); }
                }
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            string[] result = new string[] { Internal.GXCommon.GetLogicalNameString(), "ChangedParameter", "CaptureTime", "Parameters" };
            if (Version >= 1) {
                System.Array.Resize(ref result, 8);
                result[4] = "Parameter list name";
                result[5] = "Hash algorithm id";
                result[6] = "Parameter value digest";
                result[7] = "Parameter values";
            }
            return result;
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Add parameter", "Delete parameter" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 1;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            if (Version >= 1) { return 8; }
            return 4;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 2;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            if (Version >= 1) {
                switch (index) {
                case 5: return DataType.OctetString;
                case 6: return DataType.Enum;
                case 7: return DataType.OctetString;
                case 8: return DataType.Structure;
                default: break;
                }
            }
            switch (index)
            {
                case 1:
                    return DataType.OctetString;
                case 2:
                    return DataType.Structure;
                case 3:
                    return DataType.OctetString;
                case 4:
                    return DataType.Array;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (Version >= 1) {
                switch (e.Index) {
                case 5: return ParameterListName;
                case 6: return HashAlgorithmId;
                case 7: return ParameterValueDigest;
                case 8: return ParameterValues;
                default: break;
                }
            }
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Structure);
                        data.SetUInt8(4);
                        if (ChangedParameter == null || ChangedParameter.Target == null)
                        {
                            GXCommon.SetData(settings, data, DataType.UInt16, 0);
                            GXCommon.SetData(settings, data, DataType.OctetString, new byte[] { 0, 0, 0, 0, 0, 0 });
                            GXCommon.SetData(settings, data, DataType.Int8, 1);
                            GXCommon.SetData(settings, data, DataType.None, null);
                        }
                        else
                        {
                            GXCommon.SetData(settings, data, DataType.UInt16, ChangedParameter.Target.ObjectType);
                            GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(ChangedParameter.Target.LogicalName));
                            GXCommon.SetData(settings, data, DataType.Int8, ChangedParameter.AttributeIndex);
                            GXCommon.SetData(settings, data, GXDLMSConverter.GetDLMSDataType(ChangedParameter.Value), ChangedParameter.Value);
                        }
                        return data.Array();
                    }
                case 3:
                    return CaptureTime;
                case 4:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Array);
                        if (Parameters == null)
                        {
                            data.SetUInt8(0);
                        }
                        else
                        {
                            data.SetUInt8((byte)Parameters.Count);
                            foreach (GXDLMSTarget it in Parameters)
                            {
                                data.SetUInt8((byte)DataType.Structure);
                                data.SetUInt8((byte)3);
                                GXCommon.SetData(settings, data, DataType.UInt16, it.Target.ObjectType);
                                GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(it.Target.LogicalName));
                                GXCommon.SetData(settings, data, DataType.Int8, it.AttributeIndex);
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
            if (Version >= 1) {
                switch (e.Index) {
                case 5: ParameterListName = (byte[])e.Value; return;
                case 6: HashAlgorithmId = Convert.ToByte(e.Value); return;
                case 7: ParameterValueDigest = (byte[])e.Value; return;
                case 8: ParameterValues = (GXStructure)e.Value; return;
                default: break;
                }
            }
            switch (e.Index)
            {
                case 1:
                    LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2:
                    {
                        ChangedParameter = new GXDLMSTarget();
                        List<object> tmp = null;
                        if (e.Value is List<object>)
                        {
                            tmp = (List<object>)e.Value;
                        }
                        else if (e.Value is object[])
                        {
                            tmp = new List<object>((object[])e.Value);
                        }
                        if (tmp != null)
                        {
                            if (tmp.Count != 4)
                            {
                                throw new GXDLMSException("Invalid structure format.");
                            }
                            ObjectType type = (ObjectType)Convert.ToInt16(tmp[0]);
                            ChangedParameter.Target = settings.Objects.FindByLN(type, (byte[])tmp[1]);
                            if (ChangedParameter.Target == null)
                            {
                                ChangedParameter.Target = GXDLMSClient.CreateObject(type);
                                ChangedParameter.Target.LogicalName = GXCommon.ToLogicalName((byte[])tmp[1]);
                            }
                            ChangedParameter.AttributeIndex = Convert.ToByte(tmp[2]);
                            ChangedParameter.Value = tmp[3];
                        }

                        break;
                    }

                case 3:
                    {
                        if (e.Value == null)
                        {
                            CaptureTime = new GXDateTime(DateTime.MinValue);
                        }
                        else
                        {
                            if (e.Value is byte[])
                            {
                                e.Value = GXDLMSClient.ChangeType((byte[])e.Value, DataType.DateTime, settings.UseUtc2NormalTime);
                            }
                            else if (e.Value is string)
                            {
                                e.Value = new GXDateTime((string)e.Value);
                            }
                            if (e.Value is GXDateTime)
                            {
                                CaptureTime = (GXDateTime)e.Value;
                            }
                            else if (e.Value is string)
                            {
                                DateTime tm;
                                if (!DateTime.TryParse((String)e.Value, out tm))
                                {
                                    CaptureTime = DateTime.ParseExact((String)e.Value, CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern + " " + CultureInfo.CurrentCulture.DateTimeFormat.LongTimePattern, CultureInfo.CurrentUICulture);
                                }
                                else
                                {
                                    CaptureTime = tm;
                                }
                            }
                            else
                            {
                                CaptureTime = Convert.ToDateTime(e.Value);
                            }
                        }

                        break;
                    }

                case 4:
                    {
                        Parameters.Clear();
                        if (e.Value != null)
                        {
                            foreach (object it in e.Value as IEnumerable<object>)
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
                                if (tmp.Count != 3)
                                {
                                    throw new GXDLMSException("Invalid structure format.");
                                }
                                GXDLMSTarget obj = new GXDLMSTarget();
                                ObjectType type = (ObjectType)Convert.ToInt16(tmp[0]);
                                obj.Target = settings.Objects.FindByLN(type, (byte[])tmp[1]);
                                if (obj.Target == null)
                                {
                                    obj.Target = GXDLMSClient.CreateObject(type);
                                    obj.Target.LogicalName = GXCommon.ToLogicalName((byte[])tmp[1]);
                                }
                                obj.AttributeIndex = Convert.ToByte(tmp[2]);
                                Parameters.Add(obj);
                            }
                        }

                        break;
                    }

                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            ChangedParameter = new GXDLMSTarget();
            if (reader.IsStartElement("ChangedParameter", true))
            {
                ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("Type");
                string ln = reader.ReadElementContentAsString("LN");
                ChangedParameter.Target = reader.Objects.FindByLN(ot, ln);
                if (ChangedParameter.Target == null)
                {
                    ChangedParameter.Target = GXDLMSClient.CreateObject(ot);
                    ChangedParameter.Target.LogicalName = ln;
                }
                ChangedParameter.AttributeIndex = (byte)reader.ReadElementContentAsInt("Index");
                ChangedParameter.Value = reader.ReadElementContentAsObject("Value", null, null, 0);
                reader.ReadEndElement("ChangedParameter");
            }
            if (string.Compare("Time", reader.Name, true) == 0)
            {
                CaptureTime = new GXDateTime(reader.ReadElementContentAsString("Time"), CultureInfo.InvariantCulture);
            }
            else
            {
                CaptureTime = DateTime.MinValue;
            }
            Parameters.Clear();
            if (reader.IsStartElement("Parameters", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSTarget obj = new GXDLMSTarget();
                    ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("Type");
                    string ln = reader.ReadElementContentAsString("LN");
                    obj.Target = reader.Objects.FindByLN(ot, ln);
                    if (obj.Target == null)
                    {
                        obj.Target = GXDLMSClient.CreateObject(ot);
                        obj.Target.LogicalName = ln;
                    }
                    obj.AttributeIndex = (byte)reader.ReadElementContentAsInt("Index");
                    Parameters.Add(obj);
                }
                reader.ReadEndElement("Parameters");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteStartElement("ChangedParameter");
            if (ChangedParameter != null && ChangedParameter.Target != null)
            {
                writer.WriteElementString("Type", (int)ChangedParameter.Target.ObjectType);
                writer.WriteElementString("LN", ChangedParameter.Target.LogicalName);
                writer.WriteElementString("Index", ChangedParameter.AttributeIndex);
                writer.WriteElementObject("Value", ChangedParameter.Value);
            }
            writer.WriteEndElement();
            writer.WriteElementString("Time", CaptureTime);
            writer.WriteStartElement("Parameters");
            if (Parameters != null && Parameters.Count != 0)
            {
                foreach (GXDLMSTarget it in Parameters)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Type", (int)it.Target.ObjectType);
                    writer.WriteElementString("LN", it.Target.LogicalName);
                    writer.WriteElementString("Index", it.AttributeIndex);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
