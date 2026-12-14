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
using System.Globalization;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>An activity calendar chooses daily actions through season, week and day profiles. Separate active and passive calendars allow a new timetable to be prepared before it takes effect.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to switch between daytime and night-time tariffs, with different schedules for summer, winter and weekends.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSActivityCalendar" />.</para>
    /// <para>COSEM interface class 20.</para>
    /// </remarks>
    public class GXDLMSActivityCalendar : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSActivityCalendar" /> class.
        /// </summary>
        public GXDLMSActivityCalendar()
        : this("0.0.13.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSActivityCalendar" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSActivityCalendar(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSActivityCalendar" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSActivityCalendar(string ln, ushort sn)
        : base(ObjectType.ActivityCalendar, ln, sn)
        {
        }

        /// <summary>
        /// <para>Names the calendar currently in operation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Active calendar name).</para>
        /// </remarks>
        [XmlIgnore()]
        public string CalendarNameActive
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines when each active season starts and which week profile it uses.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Active season profile).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSSeasonProfile[] SeasonProfileActive
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Maps weekdays to day profiles for the active calendar.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Active week profile table).</para>
        /// </remarks>
        [System.Xml.Serialization.XmlIgnore()]
        public GXDLMSWeekProfile[] WeekProfileTableActive
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the timed script actions in each active day profile.</para>
        /// <para>Prepare changes in the passive day profile table, then use the Activate passive calendar action to make the new calendar active.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Active day profile table).</para>
        /// </remarks>
        [System.Xml.Serialization.XmlIgnore()]
        public GXDLMSDayProfile[] DayProfileTableActive
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Names the calendar being prepared for later use.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Passive calendar name).</para>
        /// </remarks>
        [XmlIgnore()]
        public string CalendarNamePassive
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the seasons and their week profiles in the passive calendar.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Passive season profile).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSSeasonProfile[] SeasonProfilePassive
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Maps weekdays to day profiles in the passive calendar.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Passive week profile table).</para>
        /// </remarks>
        [System.Xml.Serialization.XmlIgnore()]
        public GXDLMSWeekProfile[] WeekProfileTablePassive
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the timed script actions in the passive day profiles.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Passive day profile table).</para>
        /// </remarks>
        [System.Xml.Serialization.XmlIgnore()]
        public GXDLMSDayProfile[] DayProfileTablePassive
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the date and time for activating the passive calendar.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (Time).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime Time
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, CalendarNameActive, SeasonProfileActive,
                              WeekProfileTableActive, DayProfileTableActive, CalendarNamePassive,
                              SeasonProfilePassive, WeekProfileTablePassive, DayProfileTablePassive, Time
                            };
        }

        /// <summary>
        /// Builds the request to invoke the activate passive calendar action.
        /// <para>Copy all passive calendar targets to active.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] ActivatePassiveCalendar(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0);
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
            //CalendarNameActive
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //SeasonProfileActive
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }

            //WeekProfileTableActive
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //DayProfileTableActive
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //CalendarNamePassive
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //SeasonProfilePassive
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //WeekProfileTablePassive
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            //DayProfileTablePassive
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //Time.
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                "Active calendar name",
                "Active season profile",
                "Active week profile table",
                "Active day profile table",
                "Passive calendar name",
                "Passive season profile",
                "Passive week profile table",
                "Passive day profile table",
                "Time"};

        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Activate passive calendar" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 10;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
        }

        /// <summary>
        /// Determines whether the owning client uses the Saudi Arabia standard.
        /// </summary>
        /// <returns>True if the owning client selects the Saudi Arabia standard; otherwise false.</returns>
        private bool IsSec()
        {
            if (Parent != null && Parent.Parent is GXDLMSClient)
            {
                return (Parent.Parent as GXDLMSClient).Standard == Standard.SaudiArabia;
            }
            return false;
        }

        /// <inheritdoc />
        public override DataType GetUIDataType(int index)
        {
            if (index == 2 || index == 6)
            {
                return DataType.String;
            }
            if (index == 10)
            {
                return DataType.DateTime;
            }
            return base.GetUIDataType(index);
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
                return DataType.OctetString;
            }
            if (index == 3)
            {
                return DataType.Array;
            }
            if (index == 4)
            {
                return DataType.Array;
            }
            if (index == 5)
            {
                return DataType.Array;
            }
            if (index == 6)
            {
                return DataType.OctetString;
            }
            //
            if (index == 7)
            {
                return DataType.Array;
            }
            if (index == 8)
            {
                return DataType.Array;
            }
            if (index == 9)
            {
                return DataType.Array;
            }
            if (index == 10)
            {
                if (IsSec())
                {
                    return DataType.DateTime;
                }
                return DataType.OctetString;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <summary>
        /// Get season profile bytes.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <param name="target">Season profile array.</param>
        /// <param name="useOctetString">Is date time send as octet string.</param>
        /// <returns>The DLMS-encoded array of season-profile structures.</returns>
        static Object GetSeasonProfile(GXDLMSSettings settings, GXDLMSSeasonProfile[] target, bool useOctetString)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Array);
            if (target == null)
            {
                //Add count
                GXCommon.SetObjectCount(0, data);
            }
            else
            {
                int cnt = target.Length;
                //Add count
                GXCommon.SetObjectCount(cnt, data);
                foreach (GXDLMSSeasonProfile it in target)
                {
                    data.SetUInt8((byte)DataType.Structure);
                    data.SetUInt8(3);
                    GXCommon.SetData(settings, data, DataType.OctetString, it.Name);
                    if (useOctetString)
                    {
                        GXCommon.SetData(settings, data, DataType.OctetString, it.Start);
                    }
                    else
                    {
                        GXCommon.SetData(settings, data, DataType.DateTime, it.Start);
                    }
                    GXCommon.SetData(settings, data, DataType.OctetString, it.WeekName);
                }
            }
            return data.Array();
        }

        /// <summary>
        /// Encodes calendar week profiles and their day identifiers as a DLMS array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="target">The source object or profile entries to encode.</param>
        /// <returns>The DLMS-encoded array of entries.</returns>
        static byte[] GetWeekProfileTable(GXDLMSSettings settings, GXDLMSWeekProfile[] target)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Array);
            if (target == null)
            {
                //Add count
                GXCommon.SetObjectCount(0, data);
            }
            else
            {
                int cnt = target.Length;
                //Add count
                GXCommon.SetObjectCount(cnt, data);
                foreach (GXDLMSWeekProfile it in target)
                {
                    data.SetUInt8((byte)DataType.Structure);
                    data.SetUInt8(8);
                    GXCommon.SetData(settings, data, DataType.OctetString, it.Name);
                    GXCommon.SetData(settings, data, DataType.UInt8, it.Monday);
                    GXCommon.SetData(settings, data, DataType.UInt8, it.Tuesday);
                    GXCommon.SetData(settings, data, DataType.UInt8, it.Wednesday);
                    GXCommon.SetData(settings, data, DataType.UInt8, it.Thursday);
                    GXCommon.SetData(settings, data, DataType.UInt8, it.Friday);
                    GXCommon.SetData(settings, data, DataType.UInt8, it.Saturday);
                    GXCommon.SetData(settings, data, DataType.UInt8, it.Sunday);
                }
            }
            return data.Array();
        }

        /// <summary>
        /// Encodes calendar day profiles and their timed script actions as a DLMS array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="target">The source object or profile entries to encode.</param>
        /// <returns>The DLMS-encoded array of entries.</returns>
        static Object GetDayProfileTable(GXDLMSSettings settings, GXDLMSDayProfile[] target)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Array);
            if (target == null)
            {
                //Add count
                GXCommon.SetObjectCount(0, data);
            }
            else
            {
                int cnt = target.Length;
                //Add count
                GXCommon.SetObjectCount(cnt, data);
                foreach (GXDLMSDayProfile it in target)
                {
                    data.SetUInt8((byte)DataType.Structure);
                    data.SetUInt8(2);
                    GXCommon.SetData(settings, data, DataType.UInt8, it.DayId);
                    data.SetUInt8((byte)DataType.Array);
                    //Add count
                    if (it.DaySchedules == null)
                    {
                        data.SetUInt8(0);
                    }
                    else
                    {
                        GXCommon.SetObjectCount(it.DaySchedules.Length, data);
                        foreach (GXDLMSDayProfileAction action in it.DaySchedules)
                        {
                            data.SetUInt8((byte)DataType.Structure);
                            data.SetUInt8(3);
                            GXCommon.SetData(settings, data, DataType.OctetString, action.StartTime);
                            GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(action.ScriptLogicalName));
                            GXCommon.SetData(settings, data, DataType.UInt16, action.ScriptSelector);
                        }
                    }
                }
            }
            return data.Array();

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
                if (CalendarNameActive == null)
                {
                    return null;
                }
                if (IsSec())
                {
                    return GXCommon.HexToBytes(CalendarNameActive);
                }
                return ASCIIEncoding.ASCII.GetBytes(CalendarNameActive);
            }
            if (e.Index == 3)
            {
                e.ByteArray = true;
                bool useOctetString = settings.Standard != Standard.SaudiArabia;
                return GetSeasonProfile(settings, SeasonProfileActive, useOctetString);
            }
            if (e.Index == 4)
            {
                e.ByteArray = true;
                return GetWeekProfileTable(settings, WeekProfileTableActive);
            }
            if (e.Index == 5)
            {
                e.ByteArray = true;
                return GetDayProfileTable(settings, DayProfileTableActive);
            }
            if (e.Index == 6)
            {
                if (CalendarNamePassive == null)
                {
                    return null;
                }
                if (IsSec())
                {
                    return GXCommon.HexToBytes(CalendarNamePassive);
                }
                return ASCIIEncoding.ASCII.GetBytes(CalendarNamePassive);
            }
            if (e.Index == 7)
            {
                e.ByteArray = true;
                bool useOctetString = settings.Standard != Standard.SaudiArabia;
                return GetSeasonProfile(settings, SeasonProfilePassive, useOctetString);
            }
            if (e.Index == 8)
            {
                e.ByteArray = true;
                return GetWeekProfileTable(settings, WeekProfileTablePassive);
            }
            if (e.Index == 9)
            {
                e.ByteArray = true;
                return GetDayProfileTable(settings, DayProfileTablePassive);
            }
            if (e.Index == 10)
            {
                return Time ?? new GXDateTime(DateTime.MinValue);
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <summary>
        /// Converts decoded DLMS structures into calendar seasons and their week-profile references.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The entries converted from the decoded protocol value.</returns>
        static GXDLMSSeasonProfile[] SetSeasonProfile(GXDLMSSettings settings, Object value)
        {
            if (value != null)
            {
                List<GXDLMSSeasonProfile> items = new List<GXDLMSSeasonProfile>();
                List<object> item;
                foreach (object tmp in (IEnumerable<object>)value)
                {
                    if (tmp is List<object>)
                    {
                        item = (List<object>)tmp;
                    }
                    else
                    {
                        item = new List<object>((object[])tmp);
                    }
                    GXDLMSSeasonProfile it = new GXDLMSSeasonProfile();
                    it.Name = (byte[])item[0];
                    if (item[1] is byte[])
                    {
                        it.Start = (GXDateTime)GXDLMSClient.ChangeType((byte[])item[1], DataType.DateTime, settings == null ? false : settings.UseUtc2NormalTime);
                    }
                    else if (item[1] is GXDateTime)
                    {
                        it.Start = (GXDateTime)item[1];
                    }
                    else
                    {
                        throw new Exception("Invalid date time.");
                    }
                    it.WeekName = (byte[])item[2];
                    items.Add(it);
                }
                return items.ToArray();
            }
            return null;
        }

        /// <summary>
        /// Converts decoded DLMS structures into calendar week profiles and their day identifiers.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The entries converted from the decoded protocol value.</returns>
        static GXDLMSWeekProfile[] SetWeekProfileTable(GXDLMSSettings settings, Object value)
        {
            if (value != null)
            {
                List<GXDLMSWeekProfile> items = new List<GXDLMSWeekProfile>();
                List<object> arr, item;
                if (value is List<object>)
                {
                    arr = (List<object>)value;
                }
                else
                {
                    arr = new List<object>((object[])value);
                }
                foreach (object tmp in arr)
                {
                    if (tmp is List<object>)
                    {
                        item = (List<object>)tmp;
                    }
                    else
                    {
                        item = new List<object>((object[])tmp);
                    }
                    GXDLMSWeekProfile it = new GXDLMSWeekProfile();
                    it.Name = (byte[])item[0];
                    it.Monday = Convert.ToInt32(item[1]);
                    it.Tuesday = Convert.ToInt32(item[2]);
                    it.Wednesday = Convert.ToInt32(item[3]);
                    it.Thursday = Convert.ToInt32(item[4]);
                    it.Friday = Convert.ToInt32(item[5]);
                    it.Saturday = Convert.ToInt32(item[6]);
                    it.Sunday = Convert.ToInt32(item[7]);
                    items.Add(it);
                }
                return items.ToArray();
            }
            return null;
        }

        /// <summary>
        /// Converts decoded DLMS structures into calendar day profiles and their timed script actions.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The entries converted from the decoded protocol value.</returns>
        static GXDLMSDayProfile[] SetDayProfileTable(GXDLMSSettings settings, Object value)
        {
            if (value != null)
            {
                List<object> arr, item, it2;
                if (value is List<object>)
                {
                    arr = (List<object>)value;
                }
                else
                {
                    arr = new List<object>((object[])value);
                }
                List<GXDLMSDayProfile> items = new List<GXDLMSDayProfile>();
                foreach (object tmp in arr)
                {
                    if (tmp is List<object>)
                    {
                        item = (List<object>)tmp;
                    }
                    else
                    {
                        item = new List<object>((object[])tmp);
                    }
                    GXDLMSDayProfile it = new GXDLMSDayProfile();
                    it.DayId = Convert.ToInt32(item[0]);
                    List<GXDLMSDayProfileAction> actions = new List<GXDLMSDayProfileAction>();
                    if (item[1] is List<object>)
                    {
                        item = (List<object>)item[1];
                    }
                    else
                    {
                        item = new List<object>((object[])item[1]);
                    }
                    foreach (object tmp2 in item)
                    {
                        if (tmp2 is List<object>)
                        {
                            it2 = (List<object>)tmp2;
                        }
                        else
                        {
                            it2 = new List<object>((object[])tmp2);
                        }
                        GXDLMSDayProfileAction ac = new GXDLMSDayProfileAction();
                        if (it2[0] is GXTime)
                        {
                            ac.StartTime = (GXTime)it2[0];
                        }
                        else if (it2[0] is GXDateTime)
                        {
                            ac.StartTime = new GXTime((GXDateTime)it2[0]);
                        }
                        else
                        {
                            ac.StartTime = (GXTime)GXDLMSClient.ChangeType((byte[])it2[0], DataType.Time, settings.UseUtc2NormalTime);
                        }
                        ac.ScriptLogicalName = GXCommon.ToLogicalName(it2[1]);
                        ac.ScriptSelector = Convert.ToUInt16(it2[2]);
                        actions.Add(ac);
                    }
                    it.DaySchedules = actions.ToArray();
                    items.Add(it);
                }
                return items.ToArray();
            }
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
                if (e.Value is byte[] v)
                {
                    if (IsSec() || !GXByteBuffer.IsAsciiString(v))
                    {
                        CalendarNameActive = GXCommon.ToHex(v, false);
                    }
                    else
                    {
                        CalendarNameActive = ASCIIEncoding.ASCII.GetString(v);
                    }
                }
                else
                {
                    CalendarNameActive = Convert.ToString(e.Value);
                }
            }
            else if (e.Index == 3)
            {
                SeasonProfileActive = SetSeasonProfile(settings, e.Value);
            }
            else if (e.Index == 4)
            {
                WeekProfileTableActive = SetWeekProfileTable(settings, e.Value);
            }
            else if (e.Index == 5)
            {
                DayProfileTableActive = SetDayProfileTable(settings, e.Value);
            }
            else if (e.Index == 6)
            {
                if (e.Value is byte[] v)
                {
                    if (IsSec() || !GXByteBuffer.IsAsciiString(v))
                    {
                        CalendarNamePassive = GXCommon.ToHex(v, false);
                    }
                    else
                    {
                        CalendarNamePassive = ASCIIEncoding.ASCII.GetString(v);
                    }
                }
                else
                {
                    CalendarNamePassive = Convert.ToString(e.Value);
                }
            }
            else if (e.Index == 7)
            {
                SeasonProfilePassive = SetSeasonProfile(settings, e.Value);
            }
            else if (e.Index == 8)
            {
                WeekProfileTablePassive = SetWeekProfileTable(settings, e.Value);
            }
            else if (e.Index == 9)
            {
                DayProfileTablePassive = SetDayProfileTable(settings, e.Value);
            }
            else if (e.Index == 10)
            {
                if (e.Value is byte[])
                {
                    Time = (GXDateTime)GXDLMSClient.ChangeType((byte[])e.Value, DataType.DateTime, settings.UseUtc2NormalTime);
                }
                else if (e.Value is GXDateTime)
                {
                    Time = (GXDateTime)e.Value;
                }
                else
                {
                    Time = new GXDateTime(Convert.ToDateTime(e.Value));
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
            if (e.Index != 1)
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
            if (e.Parameters is not ((sbyte)0 or (byte)0 or (short)0 or (ushort)0 or 0 or 0U or 0L or 0UL))
            {
                e.Error = ErrorCode.UnmatchedType;
                return null;
            }

            var seasons = SeasonProfilePassive;
            var weeks = WeekProfileTablePassive;
            var days = DayProfileTablePassive;
            if ((seasons != null && Array.Exists(seasons, season => season == null)) ||
                (weeks != null && Array.Exists(weeks, week => week == null)) ||
                (days != null && Array.Exists(days, day => day == null ||
                    (day.DaySchedules != null && Array.Exists(day.DaySchedules, action => action == null)))))
            {
                e.Error = ErrorCode.InconsistentClass;
                return null;
            }

            var activeSeasons = seasons == null ? null : Array.ConvertAll(seasons, season =>
                new GXDLMSSeasonProfile((byte[])season.Name?.Clone(), season.Start?.CopyExact(),
                    (byte[])season.WeekName?.Clone()));
            var activeWeeks = weeks == null ? null : Array.ConvertAll(weeks, week =>
                new GXDLMSWeekProfile((byte[])week.Name?.Clone(), week.Monday, week.Tuesday,
                    week.Wednesday, week.Thursday, week.Friday, week.Saturday, week.Sunday));
            var activeDays = days == null ? null : Array.ConvertAll(days, day =>
                new GXDLMSDayProfile(day.DayId, day.DaySchedules == null ? null :
                    Array.ConvertAll(day.DaySchedules, action =>
                        new GXDLMSDayProfileAction((GXTime)action.StartTime?.CopyExact(),
                            action.ScriptLogicalName, action.ScriptSelector))));

            CalendarNameActive = CalendarNamePassive;
            SeasonProfileActive = activeSeasons;
            WeekProfileTableActive = activeWeeks;
            DayProfileTableActive = activeDays;
            return null;
        }

        /// <summary>
        /// Reads calendar seasons and their week-profile references from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <param name="name">The enclosing XML element name.</param>
        /// <returns>The entries decoded from the XML content.</returns>
        private static GXDLMSSeasonProfile[] LoadSeasonProfile(GXXmlReader reader, string name)
        {
            List<GXDLMSSeasonProfile> list = new List<GXDLMSSeasonProfile>();
            if (reader.IsStartElement(name, true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSSeasonProfile it = new GXDLMSSeasonProfile();
                    it.Name = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("Name"));
                    it.Start = new GXDateTime(reader.ReadElementContentAsString("Start"), CultureInfo.InvariantCulture);
                    it.WeekName = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("WeekName"));
                    list.Add(it);
                }
                reader.ReadEndElement(name);
            }
            return list.ToArray();
        }

        /// <summary>
        /// Reads calendar week profiles and their day identifiers from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <param name="name">The enclosing XML element name.</param>
        /// <returns>The entries decoded from the XML content.</returns>
        private static GXDLMSWeekProfile[] LoadWeekProfileTable(GXXmlReader reader, string name)
        {
            List<GXDLMSWeekProfile> list = new List<GXDLMSWeekProfile>();
            if (reader.IsStartElement(name, true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSWeekProfile it = new GXDLMSWeekProfile();
                    it.Name = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("Name"));
                    it.Monday = reader.ReadElementContentAsInt("Monday");
                    it.Tuesday = reader.ReadElementContentAsInt("Tuesday");
                    it.Wednesday = reader.ReadElementContentAsInt("Wednesday");
                    it.Thursday = reader.ReadElementContentAsInt("Thursday");
                    it.Friday = reader.ReadElementContentAsInt("Friday");
                    it.Saturday = reader.ReadElementContentAsInt("Saturday");
                    it.Sunday = reader.ReadElementContentAsInt("Sunday");
                    list.Add(it);
                }
                reader.ReadEndElement(name);
            }
            return list.ToArray();
        }

        /// <summary>
        /// Reads calendar day profiles and their timed script actions from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <param name="name">The enclosing XML element name.</param>
        /// <returns>The entries decoded from the XML content.</returns>
        private static GXDLMSDayProfile[] LoadDayProfileTable(GXXmlReader reader, string name)
        {
            List<GXDLMSDayProfile> list = new List<GXDLMSDayProfile>();
            if (reader.IsStartElement(name, true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSDayProfile it = new GXDLMSDayProfile();
                    it.DayId = reader.ReadElementContentAsInt("DayId");
                    list.Add(it);
                    List<GXDLMSDayProfileAction> actions = new List<GXDLMSDayProfileAction>();
                    if (reader.IsStartElement("Actions", true))
                    {
                        while (reader.IsStartElement("Action", true))
                        {
                            GXDLMSDayProfileAction d = new GXDLMSDayProfileAction();
                            actions.Add(d);
                            d.StartTime = new GXTime(reader.ReadElementContentAsString("Start"), CultureInfo.InvariantCulture);
                            d.ScriptLogicalName = reader.ReadElementContentAsString("LN");
                            d.ScriptSelector = (UInt16)reader.ReadElementContentAsInt("Selector");
                        }
                        reader.ReadEndElement("Actions");
                    }
                    it.DaySchedules = actions.ToArray();
                }
                reader.ReadEndElement(name);
            }
            return list.ToArray();
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            CalendarNameActive = reader.ReadElementContentAsString("CalendarNameActive");
            SeasonProfileActive = LoadSeasonProfile(reader, "SeasonProfileActive");
            WeekProfileTableActive = LoadWeekProfileTable(reader, "WeekProfileTableActive");
            DayProfileTableActive = LoadDayProfileTable(reader, "DayProfileTableActive");
            CalendarNamePassive = reader.ReadElementContentAsString("CalendarNamePassive");
            SeasonProfilePassive = LoadSeasonProfile(reader, "SeasonProfilePassive");
            WeekProfileTablePassive = LoadWeekProfileTable(reader, "WeekProfileTablePassive");
            DayProfileTablePassive = LoadDayProfileTable(reader, "DayProfileTablePassive");
            string str = reader.ReadElementContentAsString("Time");
            if (!string.IsNullOrEmpty(str))
            {
                Time = new GXDateTime(str, CultureInfo.InvariantCulture);
            }
        }

        /// <summary>
        /// Writes calendar seasons and their week-profile references to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        /// <param name="name">The enclosing XML element name.</param>
        private void SaveSeasonProfile(GXXmlWriter writer, GXDLMSSeasonProfile[] list, string name)
        {
            if (list != null)
            {
                writer.WriteStartElement(name);
                foreach (GXDLMSSeasonProfile it in list)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Name", GXDLMSTranslator.ToHex(it.Name));
                    //Some meters are returning time here, not date-time.
                    writer.WriteElementString("Start", new GXDateTime(it.Start));
                    writer.WriteElementString("WeekName", GXDLMSTranslator.ToHex(it.WeekName));
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// Writes calendar week profiles and their day identifiers to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        /// <param name="name">The enclosing XML element name.</param>
        private void SaveWeekProfileTable(GXXmlWriter writer, GXDLMSWeekProfile[] list, string name)
        {
            if (list != null)
            {
                writer.WriteStartElement(name);
                foreach (GXDLMSWeekProfile it in list)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Name", GXDLMSTranslator.ToHex(it.Name));
                    writer.WriteElementString("Monday", it.Monday);
                    writer.WriteElementString("Tuesday", it.Tuesday);
                    writer.WriteElementString("Wednesday", it.Wednesday);
                    writer.WriteElementString("Thursday", it.Thursday);
                    writer.WriteElementString("Friday", it.Friday);
                    writer.WriteElementString("Saturday", it.Saturday);
                    writer.WriteElementString("Sunday", it.Sunday);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// Writes calendar day profiles and their timed script actions to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        /// <param name="name">The enclosing XML element name.</param>
        private void SaveDayProfileTable(GXXmlWriter writer, GXDLMSDayProfile[] list, string name)
        {
            if (list != null)
            {
                writer.WriteStartElement(name);
                foreach (GXDLMSDayProfile it in list)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("DayId", it.DayId);
                    writer.WriteStartElement("Actions");
                    foreach (GXDLMSDayProfileAction d in it.DaySchedules)
                    {
                        writer.WriteStartElement("Action");
                        writer.WriteElementString("Start", d.StartTime);
                        writer.WriteElementString("LN", d.ScriptLogicalName);
                        writer.WriteElementString("Selector", d.ScriptSelector);
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("CalendarNameActive", CalendarNameActive);
            SaveSeasonProfile(writer, SeasonProfileActive, "SeasonProfileActive");
            SaveWeekProfileTable(writer, WeekProfileTableActive, "WeekProfileTableActive");
            SaveDayProfileTable(writer, DayProfileTableActive, "DayProfileTableActive");
            writer.WriteElementString("CalendarNamePassive", CalendarNamePassive);
            SaveSeasonProfile(writer, SeasonProfilePassive, "SeasonProfilePassive");
            SaveWeekProfileTable(writer, WeekProfileTablePassive, "WeekProfileTablePassive");
            SaveDayProfileTable(writer, DayProfileTablePassive, "DayProfileTablePassive");
            writer.WriteElementString("Time", Time);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
