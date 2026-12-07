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
using Gurux.DLMS.Objects.Enums;
using System.Globalization;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>An action schedule runs a selected script at configured dates and times. It is useful for timed operations that do not need a full tariff calendar.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to run a billing reset script at midnight on a chosen date.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSActionSchedule" />.</para>
    /// <para>COSEM interface class 22.</para>
    /// </remarks>
    public class GXDLMSActionSchedule : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSActionSchedule" /> class.
        /// </summary>
        public GXDLMSActionSchedule()
        : this("0.0.15.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSActionSchedule" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSActionSchedule(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSActionSchedule" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSActionSchedule(string ln, ushort sn)
        : base(ObjectType.ActionSchedule, ln, sn)
        {
        }

        /// <summary>
        /// References the Script table containing the script selected by <see cref="ExecutedScriptSelector" />.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Executed script logical name).</para>
        /// </remarks>
        public GXDLMSScriptTable Target
        {
            get;
            set;
        }


        /// <summary>
        /// <para>Identifies the Script table object and the script selector to execute.</para>
        /// <para>See <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSScriptTable">Script table</see> for the script definition.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Executed script logical name).</para>
        /// </remarks>
        [XmlIgnore()]
        [ObsoleteAttribute("Use Target.")]
        public string ExecutedScriptLogicalName
        {
            get;
            set;
        }

        /// <summary>
        /// Identifies the script to execute in the referenced Script table; this is a script identifier, rather than a position in the script list.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Executed script logical name).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 ExecutedScriptSelector
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the scheduling pattern and which date or time fields can vary.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Type).</para>
        /// </remarks>
        [XmlIgnore()]
        public SingleActionScheduleType Type
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the dates and times at which the selected script should run.</para>
        /// <para>The execution time does not carry time-zone or daylight-saving fields. Follow the meter's documented interpretation of the schedule time; do not assume every meter uses the same time convention.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Execution time).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime[] ExecutionTime
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            if (Target != null)
            {
                return new object[] { LogicalName, Target.LogicalName + " " + ExecutedScriptSelector,
                                  Type, ExecutionTime
                                };
            }
#pragma warning disable CS0618
            return new object[] { LogicalName, ExecutedScriptLogicalName + " " + ExecutedScriptSelector,
                              Type, ExecutionTime
                            };
#pragma warning restore CS0618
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
            //ExecutedScriptLogicalName is static and read only once.
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            //Type is static and read only once.
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //ExecutionTime is static and read only once.
            if (all || !base.IsRead(4))
            {
                attributes.Add(4);
            }
            return attributes.ToArray();
        }


        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { 
                Internal.GXCommon.GetLogicalNameString(), 
                "Executed script logical name",
                "Type", 
                "Execution time"};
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
                return DataType.Enum;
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
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8(2);
                //LN
                if (Target != null)
                {
                    GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(Target.LogicalName));
                }
                else
                {
#pragma warning disable CS0618
                    GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(ExecutedScriptLogicalName));
#pragma warning restore CS0618
                }
                GXCommon.SetData(settings, data, DataType.UInt16, ExecutedScriptSelector);
                return data.Array();
            }
            if (e.Index == 3)
            {
                return this.Type;
            }
            if (e.Index == 4)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                if (ExecutionTime == null)
                {
                    GXCommon.SetObjectCount(0, data);
                }
                else
                {
                    GXCommon.SetObjectCount(ExecutionTime.Length, data);
                    foreach (GXDateTime it in ExecutionTime)
                    {
                        data.SetUInt8((byte)DataType.Structure);
                        //Count
                        data.SetUInt8((byte)2);
                        if (settings != null && settings.Standard == Standard.SaudiArabia)
                        {
                            //Time
                            GXCommon.SetData(settings, data, DataType.Time, new GXTime(it));
                            //Date
                            GXCommon.SetData(settings, data, DataType.Date, new GXDate(it));
                        }
                        else
                        {
                            //Time
                            GXCommon.SetData(settings, data, DataType.OctetString, new GXTime(it));
                            //Date
                            GXCommon.SetData(settings, data, DataType.OctetString, new GXDate(it));
                        }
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
                    if (arr.Count != 0)
                    {
                        String ln = GXCommon.ToLogicalName(arr[0]);
                        Target = (GXDLMSScriptTable)settings.Objects.FindByLN(ObjectType.ScriptTable, ln);
                        if (Target == null)
                        {
                            Target = new GXDLMSScriptTable(ln);
                        }
                        ExecutedScriptSelector = Convert.ToUInt16(arr[1]);
                    }
                    else
                    {
                        Target = null;
                        ExecutedScriptSelector = 0;
                    }
                }
                else
                {
                    Target = null;
                    ExecutedScriptSelector = 0;
                }
            }
            else if (e.Index == 3)
            {
                Type = (SingleActionScheduleType)Convert.ToInt32(e.Value);
            }
            else if (e.Index == 4)
            {
                ExecutionTime = null;
                if (e.Value != null)
                {
                    List<GXDateTime> items = new List<GXDateTime>();
                    List<object> it;
                    foreach (object tmp2 in (IEnumerable<object>)e.Value)
                    {
                        if (tmp2 is List<object>)
                        {
                            it = (List<object>)tmp2;
                        }
                        else
                        {
                            it = new List<object>((object[])tmp2);
                        }
                        GXDateTime time;
                        if (it[0] is byte[])
                        {
                            time = (GXDateTime)GXDLMSClient.ChangeType((byte[])it[0], DataType.Time, settings.UseUtc2NormalTime);
                        }
                        else if (it[0] is GXDateTime)
                        {
                            time = (GXDateTime)it[0];
                        }
                        else
                        {
                            throw new Exception("Invalid time.");
                        }
                        time.Skip &= ~(DateTimeSkips.Year | DateTimeSkips.Month | DateTimeSkips.Day | DateTimeSkips.DayOfWeek);
                        GXDateTime date;
                        if (it[1] is byte[])
                        {
                            date = (GXDateTime)GXDLMSClient.ChangeType((byte[])it[1], DataType.Date, settings.UseUtc2NormalTime);
                        }
                        else if (it[1] is GXDateTime)
                        {
                            date = (GXDateTime)it[1];
                        }
                        else
                        {
                            throw new Exception("Invalid date.");
                        }
                        date.Skip &= ~(DateTimeSkips.Hour | DateTimeSkips.Minute | DateTimeSkips.Second | DateTimeSkips.Ms);
                        GXDateTime tmp = new DLMS.GXDateTime(date);
                        tmp.Value = tmp.Value.AddHours(time.Value.Hour);
                        tmp.Value = tmp.Value.AddMinutes(time.Value.Minute);
                        tmp.Value = tmp.Value.AddSeconds(time.Value.Second);
                        tmp.Skip = date.Skip | time.Skip;
                        items.Add(tmp);
                    }
                    ExecutionTime = items.ToArray();
                }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        #endregion

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("ObjectType");
            string ln = reader.ReadElementContentAsString("TargetLN");
            if (string.IsNullOrEmpty(ln))
            {
                //Old way.
                ln = reader.ReadElementContentAsString("LN");
            }
            if (ot != ObjectType.None && !string.IsNullOrEmpty(ln))
            {
                Target = (GXDLMSScriptTable)reader.Objects.FindByLN(ot, ln);
                //if object is not load yet.
                if (Target == null)
                {
                    Target = new GXDLMSScriptTable(ln);
                }
            }
            ExecutedScriptSelector = (UInt16)reader.ReadElementContentAsInt("ExecutedScriptSelector");
            Type = (SingleActionScheduleType)reader.ReadElementContentAsInt("Type");
            List<GXDateTime> list = new List<GXDateTime>();
            if (reader.IsStartElement("ExecutionTime", true))
            {
                while (reader.IsStartElement("Time", false))
                {
                    GXDateTime it = new GXDateTime(reader.ReadElementContentAsString("Time"), CultureInfo.InvariantCulture);
                    list.Add(it);
                }
                reader.ReadEndElement("ExecutionTime");
            }
            ExecutionTime = list.ToArray();
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            if (Target != null)
            {
                writer.WriteElementString("ObjectType", (int)Target.ObjectType);
                writer.WriteElementString("TargetLN", Target.LogicalName);
            }
            writer.WriteElementString("ExecutedScriptSelector", ExecutedScriptSelector);
            writer.WriteElementString("Type", (int)Type);
            if (ExecutionTime != null)
            {
                writer.WriteStartElement("ExecutionTime");
                foreach (GXDateTime it in ExecutionTime)
                {
                    writer.WriteElementString("Time", it);
                }
                writer.WriteEndElement();
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
            //Upload target after load.
            if (Target != null)
            {
                GXDLMSScriptTable target = (GXDLMSScriptTable)reader.Objects.FindByLN(ObjectType.ScriptTable, Target.LogicalName);
                if (target != null && target != Target)
                {
                    Target = target;
                }
            }
        }
    }
}
