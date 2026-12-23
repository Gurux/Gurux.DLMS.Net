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

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>An arbitrator resolves competing requests for a set of actions. Permissions and priorities determine which requested action is selected.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when several internal controls can request changes to the same supply switch.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSArbitrator" />.</para>
    /// <para>COSEM interface class 68.</para>
    /// </remarks>
    public class GXDLMSArbitrator : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSArbitrator" /> class.
        /// </summary>
        public GXDLMSArbitrator()
        : this("0.0.96.3.20.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSArbitrator" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSArbitrator(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSArbitrator" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSArbitrator(string ln, ushort sn)
        : base(ObjectType.Arbitrator, ln, sn)
        {
        }

        /// <summary>
        /// <para>Lists the script actions that can be selected.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Actions).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSActionItem[] Actions
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines which actions each requesting actor is permitted to request.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Permissions table).</para>
        /// </remarks>
        [XmlIgnore()]
        public string[] PermissionsTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Assigns weights to actors and actions so competing requests can be compared.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Weightings table).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16[][] WeightingsTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the latest action requests received from the actors.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Most recent requests table).</para>
        /// </remarks>
        [XmlIgnore()]
        public string[] MostRecentRequestsTable
        {
            get;
            set;
        }


        /// <summary>
        /// <para>Identifies the action selected by the latest arbitration result.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Last outcome).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte LastOutcome
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] {
                LogicalName, 
                Actions, 
                PermissionsTable, 
                WeightingsTable, 
                MostRecentRequestsTable, 
                LastOutcome
            };
        }

        #region IGXDLMSBase Members

        /// <summary>
        /// Creates a string of null characters with the same length as the supplied string.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>A string containing one null character for each input character.</returns>
        private string FillWithZero(string value)
        {
            char[] tmp = new char[value.Length];
            return new string(tmp);
        }

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                //RequestAction
                IList<object> args = (IList<object>)e.Parameters;
                LastOutcome = (byte)args[0];
            }
            else if (e.Index == 2)
            {
                //Reset
                if (PermissionsTable != null)
                {
                    for (int pos = 0; pos != PermissionsTable.Length; ++pos)
                    {
                        PermissionsTable[pos] = "";
                    }
                }
                if (WeightingsTable != null)
                {
                    for (int pos = 0; pos != WeightingsTable.Length; ++pos)
                    {
                        Array.Clear(WeightingsTable[pos], 0, WeightingsTable[pos].Length);
                    }
                }
                if (MostRecentRequestsTable != null)
                {
                    for (int pos = 0; pos != MostRecentRequestsTable.Length; ++pos)
                    {
                        MostRecentRequestsTable[pos] = "";
                    }
                }
                LastOutcome = 0;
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
            //Actions
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //Permissions table
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //Weightings table
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //Most recent requests table
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //Last outcome
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Actions", "Permissions table", "Weightings table", "Most recent requests table", "Last outcome" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Request Action", "Reset" };
        }

        /// <summary>
        /// Builds a request for an actor to request the specified arbitrator actions.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="actor">The identifier of the actor requesting the actions.</param>
        /// <param name="actions">The bit string identifying the requested actions.</param>
        public byte[][] RequestAction(GXDLMSClient client, byte actor, string actions)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            bb.SetUInt8(DataType.UInt8);
            bb.SetUInt8(actor);
            GXCommon.SetData(null, bb, DataType.BitString, actions);
            return client.Method(this, 1, bb.Array(), DataType.Structure);
        }

        /// <summary>
        /// Reset value.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 2, (sbyte)0);
        }


        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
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

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            switch (index)
            {
                case 1:
                    return DataType.OctetString;
                case 2:
                case 3:
                case 4:
                case 5:
                    return DataType.Array;
                case 6:
                    return DataType.UInt8;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            object ret;
            switch (e.Index)
            {
                case 1:
                    ret = GXCommon.LogicalNameToBytes(LogicalName);
                    break;
                case 2:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Array);
                        if (Actions == null)
                        {
                            GXCommon.SetObjectCount(0, data);
                        }
                        else
                        {
                            GXCommon.SetObjectCount(Actions.Length, data);
                            foreach (GXDLMSActionItem it in Actions)
                            {
                                data.SetUInt8((byte)DataType.Structure);
                                //Count
                                data.SetUInt8((byte)2);
                                GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(it.LogicalName));
                                GXCommon.SetData(settings, data, DataType.UInt16, it.ScriptSelector);
                            }
                        }
                        ret = data.Array();
                    }
                    break;
                case 3:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Array);
                        if (PermissionsTable == null)
                        {
                            GXCommon.SetObjectCount(0, data);
                        }
                        else
                        {
                            GXCommon.SetObjectCount(PermissionsTable.Length, data);
                            foreach (string it in PermissionsTable)
                            {
                                GXCommon.SetData(settings, data, DataType.BitString, it);
                            }
                        }
                        ret = data.Array();
                    }
                    break;
                case 4:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Array);
                        if (WeightingsTable == null)
                        {
                            GXCommon.SetObjectCount(0, data);
                        }
                        else
                        {
                            GXCommon.SetObjectCount(WeightingsTable.Length, data);
                            foreach (UInt16[] it in WeightingsTable)
                            {
                                data.SetUInt8((byte)DataType.Array);
                                GXCommon.SetObjectCount(it.Length, data);
                                foreach (UInt16 it2 in it)
                                {
                                    GXCommon.SetData(settings, data, DataType.UInt16, it2);
                                }
                            }
                        }
                        ret = data.Array();
                    }
                    break;
                case 5:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Array);
                        if (MostRecentRequestsTable == null)
                        {
                            GXCommon.SetObjectCount(0, data);
                        }
                        else
                        {
                            GXCommon.SetObjectCount(MostRecentRequestsTable.Length, data);
                            foreach (string it in MostRecentRequestsTable)
                            {
                                GXCommon.SetData(settings, data, DataType.BitString, it);
                            }
                        }
                        ret = data.Array();
                    }
                    break;
                case 6:
                    ret = LastOutcome;
                    break;
                default:
                    ret = null;
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return ret;
        }

        /// <summary>
        /// Create a new action.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <param name="it">The decoded script-table logical name and script selector.</param>
        private GXDLMSActionItem CreateAction(GXDLMSSettings settings, List<object> it)
        {
            GXDLMSActionItem item = new GXDLMSActionItem();
            item.LogicalName = GXCommon.ToLogicalName(it[0]);
            item.ScriptSelector = (UInt16)(it[1]);
            return item;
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
                    {
                        List<GXDLMSActionItem> list = new List<GXDLMSActionItem>();
                        if (e.Value != null)
                        {
                            IEnumerable<object> arr = (IEnumerable<object>)e.Value;
                            foreach (List<object> it in arr)
                            {
                                list.Add(CreateAction(settings, it));
                            }
                        }
                        Actions = list.ToArray();
                    }
                    break;
                case 3:
                    {
                        List<string> list = new List<string>();
                        if (e.Value != null)
                        {
                            IEnumerable<object> arr = (IEnumerable<object>)e.Value;
                            foreach (object it in arr)
                            {
                                list.Add(it.ToString());
                            }
                        }
                        PermissionsTable = list.ToArray();
                    }
                    break;
                case 4:
                    {
                        List<UInt16[]> list = new List<UInt16[]>();
                        if (e.Value != null)
                        {
                            IEnumerable<object> arr = (IEnumerable<object>)e.Value;
                            foreach (List<object> it in arr)
                            {
                                List<UInt16> list2 = new List<UInt16>();
                                foreach (UInt16 it2 in it)
                                {
                                    list2.Add(it2);
                                }
                                list.Add(list2.ToArray());
                            }
                        }
                        WeightingsTable = list.ToArray();
                    }
                    break;
                case 5:
                    {
                        List<string> list = new List<string>();
                        if (e.Value != null)
                        {
                            IEnumerable<object> arr = (IEnumerable<object>)e.Value;
                            foreach (object it in arr)
                            {
                                list.Add(it.ToString());
                            }
                        }
                        MostRecentRequestsTable = list.ToArray();
                    }
                    break;
                case 6:
                    LastOutcome = (byte)(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            List<GXDLMSActionItem> actions = new List<GXDLMSActionItem>();
            if (reader.IsStartElement("Actions", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSActionItem it = new GXDLMSActionItem();
                    it.LogicalName = reader.ReadElementContentAsString("LN");
                    it.ScriptSelector = (byte)reader.ReadElementContentAsInt("ScriptSelector");
                    actions.Add(it);
                }
                reader.ReadEndElement("Actions");
            }
            Actions = actions.ToArray();

            List<string> permissions = new List<string>();
            if (reader.IsStartElement("PermissionTable", true))
            {
                while (reader.IsStartElement("Item", false))
                {
                    permissions.Add(reader.ReadElementContentAsString("Item"));
                }
                reader.ReadEndElement("PermissionTable");
            }
            PermissionsTable = permissions.ToArray();

            List<UInt16[]> weightings = new List<UInt16[]>();
            if (reader.IsStartElement("WeightingTable", true))
            {
                while (reader.IsStartElement("Weightings", true))
                {
                    List<UInt16> list = new List<UInt16>();
                    while (reader.IsStartElement("Item", false))
                    {
                        list.Add((UInt16)reader.ReadElementContentAsInt("Item"));
                    }
                    weightings.Add(list.ToArray());
                }
                reader.ReadEndElement("WeightingTable");
            }
            WeightingsTable = weightings.ToArray();

            List<string> mostRecentRequests = new List<string>();
            if (reader.IsStartElement("MostRecentRequestsTable", true))
            {
                while (reader.IsStartElement("Item", false))
                {
                    permissions.Add(reader.ReadElementContentAsString("Item"));
                }
                reader.ReadEndElement("MostRecentRequestsTable");
            }
            MostRecentRequestsTable = mostRecentRequests.ToArray();
            LastOutcome = (byte)reader.ReadElementContentAsInt("LastOutcome");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            if (Actions != null)
            {
                writer.WriteStartElement("Actions");
                foreach (GXDLMSActionItem it in Actions)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("LN", it.LogicalName);
                    writer.WriteElementString("ScriptSelector", it.ScriptSelector);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();//Actions
            }

            if (PermissionsTable != null)
            {
                writer.WriteStartElement("PermissionTable");
                foreach (string it in PermissionsTable)
                {
                    writer.WriteElementString("Item", it);
                }
                writer.WriteEndElement();//PermissionTable
            }

            if (WeightingsTable != null)
            {
                writer.WriteStartElement("WeightingTable");
                foreach (UInt16[] it in WeightingsTable)
                {
                    writer.WriteStartElement("Weightings");
                    foreach (UInt16 it2 in it)
                    {
                        writer.WriteElementString("Item", it2);
                    }
                    writer.WriteEndElement();//Weightings
                }
                writer.WriteEndElement();//WeightingTable
            }

            if (MostRecentRequestsTable != null)
            {
                writer.WriteStartElement("MostRecentRequestsTable");
                foreach (string it in MostRecentRequestsTable)
                {
                    writer.WriteElementString("Item", it);
                }
                writer.WriteEndElement();//MostRecentRequestsTable
            }
            writer.WriteElementString("LastOutcome", LastOutcome);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
