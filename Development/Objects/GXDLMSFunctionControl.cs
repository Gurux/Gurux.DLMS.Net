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
using System.Text;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>Function control groups device features into named functional blocks that can be enabled or disabled together. A block can refer to several objects.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to manage whether a named metering or communication function is active.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSFunctionControl" />.</para>
    /// <para>COSEM interface class 122.</para>
    /// </remarks>
    public class GXDLMSFunctionControl : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSFunctionControl" /> class.
        /// </summary>
        public GXDLMSFunctionControl()
        : this("0.0.44.1.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSFunctionControl" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSFunctionControl(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSFunctionControl" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSFunctionControl(string ln, ushort sn)
        : base(ObjectType.FunctionControl, ln, sn)
        {
        }

        /// <summary>
        /// Lists the names of functional blocks and whether each block is enabled.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Activation status).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXKeyValuePair<string, bool>> ActivationStatus
        {
            get;
            set;
        } = new List<GXKeyValuePair<string, bool>>();

        /// <summary>
        /// Defines named functional blocks and the COSEM objects participating in each block.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Function list).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<KeyValuePair<string, List<GXDLMSObject>>> FunctionList
        {
            get;
            set;
        } = new List<KeyValuePair<string, List<GXDLMSObject>>>();


        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, ActivationStatus, FunctionList };
        }

        /// <summary>
        /// Builds the request to invoke the set function status action.
        /// <para>Enables or disables the named functional blocks in the activation status list.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="functions">The functional block names and their requested enabled or disabled states.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>

        public byte[][] SetFunctionStatus(
            GXDLMSClient client,
            List<GXKeyValuePair<string, bool>> functions)
        {
            return client.Method(this, 1,
                FunctionStatusToByteArray(functions), DataType.Array);
        }

        /// <summary>
        /// Builds the request to invoke the add function action.
        /// <para>Adds or replaces a named functional block and its list of participating COSEM objects.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="name">The name identifying the functional block to add or replace.</param>
        /// <param name="functions">The COSEM objects belonging to the named functional block.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>

        public byte[][] AddFunction(
            GXDLMSClient client,
            string name,
            List<GXDLMSObject> functions)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            bb.SetUInt8(DataType.OctetString);
            GXCommon.SetObjectCount(name.Length, bb);
            bb.Set(ASCIIEncoding.ASCII.GetBytes(name));
            bb.SetUInt8(DataType.Array);
            GXCommon.SetObjectCount(functions.Count, bb);
            foreach (GXDLMSObject it in functions)
            {
                bb.SetUInt8(DataType.Structure);
                bb.SetUInt8(2);
                GXCommon.SetData(null, bb, DataType.UInt16, (int)it.ObjectType);
                GXCommon.SetData(null, bb, DataType.OctetString, GXCommon.LogicalNameToBytes(it.LogicalName));
            }
            return client.Method(this, 2, bb.Array(), DataType.Array);
        }

        /// <summary>
        /// Builds the request to invoke the remove function action.
        /// <para>Removes a named functional block from the function list and activation status list.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="name">The name of the functional block to remove.</param>
        public byte[][] RemoveFunction(GXDLMSClient client, string name)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.OctetString);
            GXCommon.SetObjectCount(name.Length, bb);
            bb.Set(ASCIIEncoding.ASCII.GetBytes(name));
            return client.Method(this, 3, bb.Array(), DataType.Array);
        }

        /// <summary>
        /// Convert function states to byte array.
        /// </summary>
        /// <param name="functions">The functional block names and their requested enabled or disabled states.</param>
        /// <returns>The DLMS-encoded array of functional block names and activation states.</returns>
        private static byte[] FunctionStatusToByteArray(
           List<GXKeyValuePair<string, bool>> functions)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Array);
            GXCommon.SetObjectCount(functions.Count, bb);
            foreach (GXKeyValuePair<string, bool> it in functions)
            {
                bb.SetUInt8(DataType.Structure);
                bb.SetUInt8(2);
                bb.SetUInt8(DataType.OctetString);
                GXCommon.SetObjectCount(it.Key.Length, bb);
                bb.Set(ASCIIEncoding.ASCII.GetBytes(it.Key));
                bb.SetUInt8(DataType.Boolean);
                bb.SetUInt8((byte)(it.Value ? 1 : 0));
            }
            return bb.Array();
        }

        /// <summary>
        /// Get function states from byte array.
        /// </summary>
        /// <param name="values">Byte buffer.</param>
        /// <returns>Function statuses.</returns>
        private static List<GXKeyValuePair<string, bool>> FunctionStatusFromByteArray(List<object> values)
        {
            List<GXKeyValuePair<string, bool>> functions = new List<GXKeyValuePair<string, bool>>();
            foreach (GXStructure it in values)
            {
                functions.Add(new GXKeyValuePair<string, bool>(ASCIIEncoding.ASCII.GetString((byte[])it[0]),
                    Convert.ToBoolean(it[1])));
            }
            return functions;
        }


        /// <summary>
        /// Encodes named function blocks and their COSEM object references as a DLMS array.
        /// </summary>
        /// <param name="functions">The COSEM objects belonging to the named functional block.</param>
        /// <returns>The encoded DLMS array.</returns>

        private static byte[] FunctionListToByteArray(
            List<KeyValuePair<string, List<GXDLMSObject>>> functions)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Array);
            GXCommon.SetObjectCount(functions.Count, bb);
            foreach (KeyValuePair<string, List<GXDLMSObject>> it in functions)
            {
                bb.SetUInt8(DataType.Structure);
                bb.SetUInt8(2);
                bb.SetUInt8(DataType.OctetString);
                GXCommon.SetObjectCount(it.Key.Length, bb);
                bb.Set(ASCIIEncoding.ASCII.GetBytes(it.Key));
                bb.SetUInt8(DataType.Array);
                GXCommon.SetObjectCount(it.Value.Count, bb);
                foreach (GXDLMSObject obj in it.Value)
                {
                    bb.SetUInt8(DataType.Structure);
                    bb.SetUInt8(2);
                    //Object type.
                    bb.SetUInt8(DataType.UInt16);
                    bb.SetUInt16((UInt16)obj.ObjectType);
                    //LN
                    GXCommon.SetData(null, bb, DataType.OctetString,
                        GXCommon.LogicalNameToBytes(obj.LogicalName));
                }
            }
            return bb.Array();
        }

        /// <summary>
        /// Decodes function blocks from their DLMS array representation.
        /// </summary>
        /// <param name="values">The decoded DLMS structures containing function names and object references.</param>
        /// <returns>The function names and their associated COSEM objects.</returns>

        private static List<KeyValuePair<string, List<GXDLMSObject>>> FunctionListFromByteArray(List<object> values)
        {
            List<KeyValuePair<string, List<GXDLMSObject>>> functions = new List<KeyValuePair<string, List<GXDLMSObject>>>();
            foreach (GXStructure it in values)
            {
                string fn = ASCIIEncoding.ASCII.GetString((byte[])it[0]);
                List<GXDLMSObject> objects = new List<GXDLMSObject>();
                foreach (GXStructure it2 in (GXArray)it[1])
                {
                    ObjectType ot = (ObjectType)Convert.ToInt32(it2[0]);
                    byte[] ln = (byte[])it2[1];
                    GXDLMSObject obj = GXDLMSClient.CreateObject(ot);
                    obj.LogicalName = GXCommon.ToLogicalName(ln);
                    objects.Add(obj);
                }
                functions.Add(new KeyValuePair<string, List<GXDLMSObject>>(fn, objects));
            }

            return functions;
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                var functions = FunctionStatusFromByteArray((List<object>)e.Parameters);
                foreach (var f in functions)
                {
                    for (int pos = 0; pos != ActivationStatus.Count; ++pos)
                    {
                        GXKeyValuePair<string, bool> it = ActivationStatus[pos];
                        if (f.Key == it.Key)
                        {
                            it.Value = f.Value;
                            ActivationStatus.RemoveAt(pos);
                            ActivationStatus.Insert(pos, it);
                        }
                    }
                }
            }
            else if (e.Index == 2)
            {
                GXStructure it = (GXStructure)e.Parameters;
                string fn = ASCIIEncoding.ASCII.GetString((byte[])it[0]);
                List<GXDLMSObject> objects = new List<GXDLMSObject>();
                foreach (GXStructure it2 in (GXArray)it[1])
                {
                    ObjectType ot = (ObjectType)Convert.ToInt32(it2[0]);
                    byte[] ln = (byte[])it2[1];
                    var obj = GXDLMSClient.CreateObject(ot);
                    obj.LogicalName = GXCommon.ToLogicalName(ln);
                    objects.Add(obj);
                }
                FunctionList.RemoveAll(w => w.Key == fn);
                FunctionList.Add(new KeyValuePair<string, List<GXDLMSObject>>(fn, objects));
                ActivationStatus.Add(new GXKeyValuePair<string, bool>(fn, true));
            }
            else if (e.Index == 3)
            {
                string fn = ASCIIEncoding.ASCII.GetString((byte[])e.Parameters);
                FunctionList.RemoveAll(w => w.Key == fn);
                ActivationStatus.RemoveAll(w => w.Key == fn);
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
            //activation_status
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //function_list
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "ActivationStatus", "FunctionList" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "SetFunctionStatus", "AddFunction", "RemoveFunction" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 3;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 3;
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
                    return FunctionStatusToByteArray(ActivationStatus);
                case 3:
                    return FunctionListToByteArray(FunctionList);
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
                    ActivationStatus = FunctionStatusFromByteArray((List<object>)e.Value);
                    break;
                case 3:
                    FunctionList = FunctionListFromByteArray((List<object>)e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            if (reader.IsStartElement("Activations", true))
            {
                ActivationStatus.Clear();
                while (reader.IsStartElement("Item", true))
                {
                    string name = reader.ReadElementContentAsString("Name");
                    bool status = reader.ReadElementContentAsInt("Status") != 0;
                    ActivationStatus.Add(new GXKeyValuePair<string, bool>(name, status));
                }
                reader.ReadEndElement("Activations");
            }
            if (reader.IsStartElement("Functions", true))
            {
                FunctionList.Clear();
                while (reader.IsStartElement("Item", true))
                {
                    string name = reader.ReadElementContentAsString("Name");
                    List<GXDLMSObject> objects = new List<GXDLMSObject>();
                    FunctionList.Add(new KeyValuePair<string, List<GXDLMSObject>>(name, objects));
                    if (reader.IsStartElement("Objects", true))
                    {
                        while (reader.IsStartElement("Object", true))
                        {
                            ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("ObjectType");
                            string ln = reader.ReadElementContentAsString("LN");
                            var obj = GXDLMSClient.CreateObject(ot);
                            obj.LogicalName = ln;
                            objects.Add(obj);
                        }
                        reader.ReadEndElement("Objects");
                    }
                }
                reader.ReadEndElement("Functions");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteStartElement("Activations");
            foreach (var it in ActivationStatus)
            {
                writer.WriteStartElement("Item");
                writer.WriteElementString("Name", it.Key);
                writer.WriteElementString("Status", it.Value);
                writer.WriteEndElement();
            }
            writer.WriteEndElement();//Activations

            writer.WriteStartElement("Functions");
            foreach (var it in FunctionList)
            {
                writer.WriteStartElement("Item");
                writer.WriteElementString("Name", it.Key);
                writer.WriteStartElement("Objects");
                foreach (var obj in it.Value)
                {
                    writer.WriteStartElement("Object");
                    writer.WriteElementString("ObjectType", (int)obj.ObjectType);
                    writer.WriteElementString("LN", obj.LogicalName);
                    writer.WriteEndElement(); //Object
                }
                writer.WriteEndElement();//Objects
                writer.WriteEndElement();//Item
            }
            writer.WriteEndElement();//Functions
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
