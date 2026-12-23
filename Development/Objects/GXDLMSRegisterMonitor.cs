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
    /// <para>A register monitor compares a selected measurement with one or more thresholds. It associates upward and downward crossings with script actions.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to trigger an alarm when a voltage crosses an upper or lower boundary.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSRegisterMonitor" />.</para>
    /// <para>COSEM interface class 21.</para>
    /// </remarks>
    public class GXDLMSRegisterMonitor : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSRegisterMonitor" /> class.
        /// </summary>
        public GXDLMSRegisterMonitor()
        : base(ObjectType.RegisterMonitor)
        {
            this.Thresholds = new object[0];
            MonitoredValue = new GXDLMSMonitoredValue();
            Actions = new GXDLMSActionSet[0];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSRegisterMonitor" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSRegisterMonitor(string ln)
        : base(ObjectType.RegisterMonitor, ln, 0)
        {
            this.Thresholds = new object[0];
            MonitoredValue = new GXDLMSMonitoredValue();
            Actions = new GXDLMSActionSet[0];
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSRegisterMonitor" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSRegisterMonitor(string ln, ushort sn)
        : base(ObjectType.RegisterMonitor, ln, sn)
        {
            this.Thresholds = new object[0];
            MonitoredValue = new GXDLMSMonitoredValue();
            Actions = new GXDLMSActionSet[0];
        }

        /// <summary>
        /// <para>Lists the threshold values against which the measurement is compared.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Thresholds).</para>
        /// </remarks>
        [XmlIgnore()]
        public object[] Thresholds
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the object and attribute whose value is monitored.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Monitored value).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSMonitoredValue MonitoredValue
        {
            get;
            set;
        }


        /// <summary>
        /// <para>Defines the upward-crossing and downward-crossing script actions for each threshold.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Actions).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSActionSet[] Actions
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Thresholds, MonitoredValue, Actions };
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
            //Thresholds
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            //MonitoredValue
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //Actions
            if (all || !base.IsRead(4))
            {
                attributes.Add(4);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Thresholds", "Monitored Value", "Actions" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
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
            return 0;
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
                return this.Thresholds;
            }
            if (e.Index == 3)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((int)DataType.Structure);
                data.SetUInt8(3);
                GXCommon.SetData(settings, data, DataType.UInt16, MonitoredValue.ObjectType); //ClassID
                GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(MonitoredValue.LogicalName)); //Logical name.
                GXCommon.SetData(settings, data, DataType.Int8, MonitoredValue.AttributeIndex); //Attribute Index
                return data.Array();
            }
            if (e.Index == 4)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((int)DataType.Array);
                if (Actions == null)
                {
                    data.SetUInt8(0);
                }
                else
                {
                    data.SetUInt8((byte)Actions.Length);
                    foreach (GXDLMSActionSet it in Actions)
                    {
                        data.SetUInt8((int)DataType.Structure);
                        data.SetUInt8(2);
                        data.SetUInt8((int)DataType.Structure);
                        data.SetUInt8(2);
                        GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(it.ActionUp.LogicalName)); //Logical name.
                        GXCommon.SetData(settings, data, DataType.UInt16, it.ActionUp.ScriptSelector); //ScriptSelector
                        data.SetUInt8((int)DataType.Structure);
                        data.SetUInt8(2);
                        GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(it.ActionDown.LogicalName)); //Logical name.
                        GXCommon.SetData(settings, data, DataType.UInt16, it.ActionDown.ScriptSelector); //ScriptSelector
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
                if (e.Value != null)
                {
                    List<object> arr;
                    if (e.Value is List<object>)
                    {
                        arr = (List<object>)e.Value;
                    }
                    else
                    {
                        arr = new List<object>((object[])e.Value);
                    }
                    Thresholds = arr.ToArray();
                }
                else
                {
                    Thresholds = new object[0];
                }
            }
            else if (e.Index == 3)
            {
                if (MonitoredValue == null)
                {
                    MonitoredValue = new GXDLMSMonitoredValue();
                }
                if (e.Value != null)
                {
                    List<object> arr;
                    if (e.Value is List<object>)
                    {
                        arr = (List<object>)e.Value;
                    }
                    else
                    {
                        arr = new List<object>((object[])e.Value);
                    }
                    MonitoredValue.ObjectType = (ObjectType)Convert.ToInt32(arr[0]);
                    MonitoredValue.LogicalName = GXCommon.ToLogicalName(arr[1]);
                    MonitoredValue.AttributeIndex = Convert.ToInt32(arr[2]);
                }
                else
                {
                    MonitoredValue.ObjectType = ObjectType.None;
                    MonitoredValue.LogicalName = "";
                    MonitoredValue.AttributeIndex = 0;
                }
            }
            else if (e.Index == 4)
            {
                Actions = null;
                if (e.Value != null)
                {
                    List<GXDLMSActionSet> items = new List<GXDLMSActionSet>();
                    List<object> arr, action_set, it;
                    if (e.Value is List<object>)
                    {
                        arr = (List<object>)e.Value;
                    }
                    else
                    {
                        arr = new List<object>((object[])e.Value);
                    }
                    foreach (object tmp in arr)
                    {
                        if (tmp is List<object>)
                        {
                            action_set = (List<object>)tmp;
                        }
                        else
                        {
                            action_set = new List<object>((object[])tmp);
                        }
                        if (action_set[0] is List<object>)
                        {
                            it = (List<object>)action_set[0];
                        }
                        else
                        {
                            it = new List<object>((object[])action_set[0]);
                        }
                        GXDLMSActionSet set = new GXDLMSActionSet();
                        set.ActionUp.LogicalName = GXCommon.ToLogicalName(it[0]);
                        set.ActionUp.ScriptSelector = Convert.ToUInt16(it[1]);
                        if (action_set[1] is List<object>)
                        {
                            it = (List<object>)action_set[1];
                        }
                        else
                        {
                            it = new List<object>((object[])action_set[1]);
                        }
                        set.ActionDown.LogicalName = GXCommon.ToLogicalName(it[0]);
                        set.ActionDown.ScriptSelector = Convert.ToUInt16(it[1]);
                        items.Add(set);
                    }
                    Actions = items.ToArray();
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
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            List<object> thresholds = new List<object>();
            if (reader.IsStartElement("Thresholds", true))
            {
                while (reader.IsStartElement("Value", false))
                {
                    object it = reader.ReadElementContentAsObject("Value", null, null, 0);
                    thresholds.Add(it);
                }
                reader.ReadEndElement("Thresholds");
            }
            Thresholds = thresholds.ToArray();
            if (reader.IsStartElement("MonitoredValue", true))
            {
                MonitoredValue.ObjectType = (ObjectType)reader.ReadElementContentAsInt("ObjectType");
                MonitoredValue.LogicalName = reader.ReadElementContentAsString("LN");
                MonitoredValue.AttributeIndex = reader.ReadElementContentAsInt("Index");
                reader.ReadEndElement("MonitoredValue");
            }

            List<GXDLMSActionSet> list = new List<GXDLMSActionSet>();
            if (reader.IsStartElement("Actions", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSActionSet it = new GXDLMSActionSet();
                    list.Add(it);
                    if (reader.IsStartElement("Up", true))
                    {
                        it.ActionUp.LogicalName = reader.ReadElementContentAsString("LN", null);
                        if (it.ActionUp.LogicalName == "")
                        {
                            it.ActionUp.LogicalName = "0.0.0.0.0.0";
                        }
                        it.ActionUp.ScriptSelector = (UInt16)reader.ReadElementContentAsInt("Selector");
                        reader.ReadEndElement("Up");
                    }
                    if (reader.IsStartElement("Down", true))
                    {
                        it.ActionDown.LogicalName = reader.ReadElementContentAsString("LN", null);
                        if (it.ActionDown.LogicalName == "")
                        {
                            it.ActionDown.LogicalName = "0.0.0.0.0.0";
                        }
                        it.ActionDown.ScriptSelector = (UInt16)reader.ReadElementContentAsInt("Selector");
                        reader.ReadEndElement("Down");
                    }
                }
                reader.ReadEndElement("Actions");
            }
            Actions = list.ToArray();
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            if (Thresholds != null)
            {
                writer.WriteStartElement("Thresholds");
                foreach (Object it in Thresholds)
                {
                    writer.WriteElementObject("Value", it);
                }
                writer.WriteEndElement();
            }
            if (MonitoredValue != null)
            {
                writer.WriteStartElement("MonitoredValue");
                writer.WriteElementString("ObjectType", (int)MonitoredValue.ObjectType);
                writer.WriteElementString("LN", MonitoredValue.LogicalName);
                writer.WriteElementString("Index", MonitoredValue.AttributeIndex);
                writer.WriteEndElement();
            }

            if (Actions != null)
            {
                writer.WriteStartElement("Actions");
                foreach (GXDLMSActionSet it in Actions)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteStartElement("Up");
                    writer.WriteElementString("LN", it.ActionUp.LogicalName);
                    writer.WriteElementString("Selector", it.ActionUp.ScriptSelector);
                    writer.WriteEndElement();
                    writer.WriteStartElement("Down");
                    writer.WriteElementString("LN", it.ActionDown.LogicalName);
                    writer.WriteElementString("Selector", it.ActionDown.ScriptSelector);
                    writer.WriteEndElement();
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
