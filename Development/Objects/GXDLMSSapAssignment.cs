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
using Gurux.DLMS.Internal;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>SAP assignment maps server service access points to logical device names. This helps a client identify the logical devices available through a physical device.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to discover which server address belongs to a particular logical device.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSSAPAssignment" />.</para>
    /// <para>COSEM interface class 17.</para>
    /// </remarks>
    public class GXDLMSSapAssignment : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSapAssignment" /> class.
        /// </summary>
        public GXDLMSSapAssignment()
        : base(ObjectType.SapAssignment, "0.0.41.0.0.255", 0)
        {
            SapAssignmentList = new List<KeyValuePair<UInt16, string>>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSapAssignment" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSSapAssignment(string ln)
        : base(ObjectType.SapAssignment, ln, 0)
        {
            SapAssignmentList = new List<KeyValuePair<UInt16, string>>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSapAssignment" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSSapAssignment(string ln, ushort sn)
        : base(ObjectType.SapAssignment, ln, sn)
        {
            SapAssignmentList = new List<KeyValuePair<UInt16, string>>();
        }

        /// <summary>
        /// <para>Lists each assigned service access point identifier and its logical device name.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Sap assignment list).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<KeyValuePair<UInt16, string>> SapAssignmentList
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, SapAssignmentList };
        }

        /// <summary>
        /// Builds the request to invoke the add sap action.
        /// <para>Connects a logical device to a SAP.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="id">SAP ID.</param>
        /// <param name="name">Logical device name.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] AddSap(GXDLMSClient client, UInt16 id, string name)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Structure);
            //Add structure size.
            data.SetUInt8(2);
            GXCommon.SetData(null, data, DataType.UInt16, id);
            GXCommon.SetData(null, data, DataType.OctetString, ASCIIEncoding.ASCII.GetBytes(name));
            return client.Method(this, 1, data.Array(), DataType.Structure);
        }

        /// <summary>
        /// Builds the request to invoke the remove sap action.
        /// <para>Connects a logical device to a SAP.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="name">Logical device name.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] RemoveSap(GXDLMSClient client, string name)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Structure);
            //Add structure size.
            data.SetUInt8(2);
            GXCommon.SetData(null, data, DataType.UInt16, 0);
            GXCommon.SetData(null, data, DataType.OctetString, ASCIIEncoding.ASCII.GetBytes(name));
            return client.Method(this, 1, data.Array(), DataType.Structure);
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
            //SapAssignmentList
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Sap Assignment List" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Connect logical device" };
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
            return 1;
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
                int cnt = 0;
                if (SapAssignmentList != null)
                {
                    cnt = SapAssignmentList.Count;
                }
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                //Add count
                GXCommon.SetObjectCount(cnt, data);
                if (cnt != 0)
                {
                    foreach (var it in SapAssignmentList)
                    {
                        data.SetUInt8((byte)DataType.Structure);
                        data.SetUInt8((byte)2); //Count
                        GXCommon.SetData(settings, data, DataType.UInt16, it.Key);
                        GXCommon.SetData(settings, data, DataType.OctetString, ASCIIEncoding.ASCII.GetBytes(it.Value));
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
                SapAssignmentList.Clear();
                if (e.Value != null)
                {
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
                        string str;
                        if (item[1] is byte[])
                        {
                            str = GXDLMSClient.ChangeType((byte[])item[1], DataType.String, settings.UseUtc2NormalTime).ToString();
                        }
                        else
                        {
                            str = Convert.ToString(item[1]);
                        }
                        SapAssignmentList.Add(new KeyValuePair<UInt16, string>(Convert.ToUInt16(item[0]), str));
                    }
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
            if (e.Index == 1)
            {
                List<object> tmp = (List<object>)e.Parameters;
                UInt16 id = (UInt16)tmp[0];
                string str;
                if (tmp[1] is byte[])
                {
                    str = ASCIIEncoding.ASCII.GetString((byte[])tmp[1]);
                }
                else
                {
                    str = tmp[1].ToString();
                }
                if (id == 0)
                {
                    foreach (var it in SapAssignmentList)
                    {
                        if (it.Value == str)
                        {
                            SapAssignmentList.Remove(it);
                            break;
                        }
                    }
                }
                else
                {
                    SapAssignmentList.Add(new KeyValuePair<UInt16, string>(id, str));
                }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            SapAssignmentList.Clear();
            if (reader.IsStartElement("SapAssignmentList", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    UInt16 sap = (UInt16)reader.ReadElementContentAsInt("SAP");
                    string ldn = reader.ReadElementContentAsString("LDN");
                    SapAssignmentList.Add(new KeyValuePair<UInt16, string>(sap, ldn));
                }
                reader.ReadEndElement("SapAssignmentList");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            if (SapAssignmentList != null)
            {
                writer.WriteStartElement("SapAssignmentList");
                foreach (KeyValuePair<UInt16, string> it in SapAssignmentList)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("SAP", it.Key);
                    writer.WriteElementString("LDN", it.Value);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }

        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
