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

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>Register activation selects which registers in an assigned group are active. Named masks allow different subsets to be selected without rebuilding the group.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to select the set of tariff registers that should accumulate consumption.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSRegisterActivation" />.</para>
    /// <para>COSEM interface class 6.</para>
    /// </remarks>
    public class GXDLMSRegisterActivation : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSRegisterActivation" /> class.
        /// </summary>
        public GXDLMSRegisterActivation()
        : this(null, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSRegisterActivation" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSRegisterActivation(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSRegisterActivation" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSRegisterActivation(string ln, ushort sn)
        : base(ObjectType.RegisterActivation, ln, sn)
        {
            MaskList = new List<KeyValuePair<byte[], byte[]>>();
        }

        /// <summary>
        /// <para>Lists the register objects managed by this activation object.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Register assignment).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSObjectDefinition[] RegisterAssignment
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines named masks, each containing the indexes of registers that belong to that selection.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Mask list).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<KeyValuePair<byte[], byte[]>> MaskList
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the mask currently used to select active registers.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Active mask).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] ActiveMask
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, RegisterAssignment, MaskList, ActiveMask };
        }

        /// <summary>
        /// Builds the request to invoke the add register action.
        /// <para>Adds new register to assignment list.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="target">The COSEM object to add to the register assignment list.</param>
        public byte[][] AddRegister(GXDLMSClient client, GXDLMSObject target)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            GXCommon.SetData(null, bb, DataType.UInt16, target.ObjectType);
            GXCommon.SetData(null, bb, DataType.OctetString, GXCommon.LogicalNameToBytes(target.LogicalName));
            return client.Method(this, 1, bb.Array(), DataType.Array);
        }

        /// <summary>
        /// Builds the request to invoke the add mask action.
        /// <para>Adds new register to the mask list.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="name">The octet-string name identifying the activation mask.</param>
        /// <param name="indexes">The one-based indices of the assigned registers included in the mask.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] AddMask(GXDLMSClient client, byte[] name, byte[] indexes)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            GXCommon.SetData(null, bb, DataType.OctetString, name);
            bb.SetUInt8(DataType.Array);
            bb.SetUInt8((byte)indexes.Length);
            foreach (byte it in indexes)
            {
                GXCommon.SetData(null, bb, DataType.UInt8, it);
            }
            return client.Method(this, 2, bb.Array(), DataType.Array);
        }

        /// <summary>
        /// Builds the request to invoke the remove mask action.
        /// <para>Deletes register from the mask list.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="name">The octet-string name identifying the activation mask.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] RemoveMask(GXDLMSClient client, byte[] name)
        {
            return client.Method(this, 3, name);
        }

        /// <summary>
        /// Finds the position of a mask whose name is the same byte-array instance as the supplied name.
        /// </summary>
        /// <param name="maskName">The mask-name byte-array instance to locate.</param>
        /// <returns>The zero-based position of the matching mask, or -1 if no matching byte-array instance is found.</returns>
        private int GetMaskIndex(byte[] maskName)
        {
            int index = 0;
            foreach (KeyValuePair<byte[], byte[]> it in MaskList)
            {
                if (it.Key == maskName)
                {
                    return index;
                }
                ++index;
            }
            return -1;
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                List<GXDLMSObjectDefinition> items = new List<GXDLMSObjectDefinition>();
                if (RegisterAssignment != null)
                {
                    items.AddRange(RegisterAssignment);
                }
                GXDLMSObjectDefinition item = new GXDLMSObjectDefinition();
                item.ObjectType = (ObjectType)Convert.ToInt32(((GXStructure)e.Parameters)[0]);
                item.LogicalName = GXCommon.ToLogicalName((byte[])((GXStructure)e.Parameters)[1]);
                items.Add(item);
                RegisterAssignment = items.ToArray();
            }
            else if (e.Index == 2)
            {
                int index = GetMaskIndex((byte[])((GXStructure)e.Parameters)[0]);
                List<byte> index_list = new List<byte>();
                foreach (byte b in (IEnumerable<object>)((GXStructure)e.Parameters)[1])
                {
                    index_list.Add(b);
                }
                if (index == -1)
                {
                    MaskList.Add(new KeyValuePair<byte[], byte[]>((byte[])((GXStructure)e.Parameters)[0], index_list.ToArray()));
                }
                else
                {
                    MaskList.RemoveAt(index);
                    MaskList.Insert(index, new KeyValuePair<byte[], byte[]>((byte[])((GXStructure)e.Parameters)[0], index_list.ToArray()));
                }
            }
            else if (e.Index == 3)
            {
                int index = GetMaskIndex((byte[])e.Parameters);
                if (index != -1)
                {
                    MaskList.RemoveAt(index);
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
            //RegisterAssignment
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            //MaskList
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //ActiveMask
            if (all || !base.IsRead(4))
            {
                attributes.Add(4);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Register Assignment", "Mask List", "Active Mask" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Add register", "Add mask", "Delete mask" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 4;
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
            if (index == 3)
            {
                return DataType.Array;
            }
            if (index == 4)
            {
                return DataType.OctetString;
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
                if (RegisterAssignment == null)
                {
                    data.SetUInt8(0);
                }
                else
                {
                    data.SetUInt8((byte)RegisterAssignment.Length);
                    foreach (GXDLMSObjectDefinition it in RegisterAssignment)
                    {
                        data.SetUInt8((byte)DataType.Structure);
                        data.SetUInt8(2);
                        GXCommon.SetData(settings, data, DataType.UInt16, it.ObjectType);
                        GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(it.LogicalName));
                    }
                }
                return data.Array();
            }
            if (e.Index == 3)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                if (MaskList == null)
                {
                    data.SetUInt8(0);
                }
                else
                {
                    data.SetUInt8((byte)MaskList.Count);
                    foreach (KeyValuePair<byte[], byte[]> it in MaskList)
                    {
                        data.SetUInt8((byte)DataType.Structure);
                        data.SetUInt8(2);
                        GXCommon.SetData(settings, data, DataType.OctetString, it.Key);
                        data.SetUInt8((byte)DataType.Array);
                        data.SetUInt8((byte)it.Value.Length);
                        foreach (byte b in it.Value)
                        {
                            GXCommon.SetData(settings, data, DataType.UInt8, b);
                        }
                    }
                }
                return data.Array();
            }
            if (e.Index == 4)
            {
                return ActiveMask;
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
                List<GXDLMSObjectDefinition> items = new List<GXDLMSObjectDefinition>();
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
                        GXDLMSObjectDefinition item = new GXDLMSObjectDefinition();
                        item.ObjectType = (ObjectType)Convert.ToInt32(it[0]);
                        item.LogicalName = GXCommon.ToLogicalName((byte[])it[1]);
                        items.Add(item);
                    }
                }
                RegisterAssignment = items.ToArray();
            }
            else if (e.Index == 3)
            {
                MaskList.Clear();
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
                        List<byte> index_list = new List<byte>();
                        foreach (byte b in (IEnumerable<object>)it[1])
                        {
                            index_list.Add(b);
                        }
                        MaskList.Add(new KeyValuePair<byte[], byte[]>((byte[])it[0], index_list.ToArray()));
                    }
                }
            }
            else if (e.Index == 4)
            {
                if (e.Value == null)
                {
                    ActiveMask = null;
                }
                else
                {
                    ActiveMask = (byte[])e.Value;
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
            List<GXDLMSObjectDefinition> list = new List<GXDLMSObjectDefinition>();
            if (reader.IsStartElement("RegisterAssignment", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSObjectDefinition it = new GXDLMSObjectDefinition();
                    it.ObjectType = (ObjectType)reader.ReadElementContentAsInt("ObjectType");
                    it.LogicalName = reader.ReadElementContentAsString("LN");
                    list.Add(it);
                }
                reader.ReadEndElement("RegisterAssignment");
            }
            RegisterAssignment = list.ToArray();
            MaskList.Clear();
            if (reader.IsStartElement("MaskList", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    byte[] mask = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("Mask"));
                    byte[] i = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("Index"));
                    MaskList.Add(new KeyValuePair<byte[], byte[]>(mask, i));
                }
                reader.ReadEndElement("MaskList");
            }
            ActiveMask = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("ActiveMask"));
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteStartElement("RegisterAssignment");
            if (RegisterAssignment != null)
            {
                foreach (GXDLMSObjectDefinition it in RegisterAssignment)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("ObjectType", (int)it.ObjectType);
                    writer.WriteElementString("LN", it.LogicalName);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteStartElement("MaskList");
            if (MaskList != null)
            {
                foreach (KeyValuePair<byte[], byte[]> it in MaskList)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Mask", GXDLMSTranslator.ToHex(it.Key));
                    writer.WriteElementString("Index", GXDLMSTranslator.ToHex(it.Value).Replace(" ", ";"));
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            if (ActiveMask != null)
            {
                writer.WriteElementString("ActiveMask", GXDLMSTranslator.ToHex(ActiveMask));
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
