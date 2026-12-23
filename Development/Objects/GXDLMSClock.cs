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
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>A clock exposes the device date and time together with time-zone, daylight-saving and clock-quality settings. Other objects use this time for schedules and recorded timestamps.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to check a meter clock, correct its time or configure seasonal clock changes.</para>
    /// <para><b>Deviation in date time</b></para>
    /// <para>Deviation is saved to date-time value to tell deviation between the UTC and the meter. Deviation is count from time zone and <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSClock#dstDeviation">daylight savings deviation</see>. Daylight savings deviation is added only if daylight savings is enabled.</para>
    /// <para>Deviation is causing problems because DLMS standard says the <b>deviation is from normal time to UTC, not UTC time.</b> Read more from Blue Book 4.1.6.1 Date and time formats.</para>
    /// <para>if your meter is using from UTC to Normal time, set GXDLMSClient.UseUtc2NormalTime to true or define DLMS_USE_UTC_TIME_ZONE in ANSI C. Example IDIS is using DLMS way and India, Saudi Arabia and Italy DLMS sub standards are using UTC to Normal time.</para>
    /// <para>Below is example what this means using Paris Time zone (UTC+60).</para>
    /// <para>- DLMS and IDIS: -60 minutes. - India, Saudi Arabia and Italy: 60 minutes.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSClock" />.</para>
    /// <para>COSEM interface class 8.</para>
    /// </remarks>
    public class GXDLMSClock : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSClock" /> class.
        /// </summary>
        public GXDLMSClock()
        : this("0.0.1.0.0.255", 0)
        {
        }

        /// <inheritdoc />
        public override DataType GetUIDataType(int index)
        {
            if (index == 2 || index == 5 || index == 6)
            {
                return DataType.DateTime;
            }
            return base.GetUIDataType(index);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSClock" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSClock(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSClock" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSClock(string ln, ushort sn)
        : base(ObjectType.Clock, ln, sn)
        {
            Time = new GXDateTime(DateTime.MinValue);
        }       

        /// <summary>
        /// <para>Shows the current device date and time, including the associated deviation and status fields.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Time).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime Time
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the minutes added to local normal time to obtain UTC, excluding daylight saving. For a normal time zone of UTC+2, the value is -120.</para>
        /// <para>See <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSClock#deviation">Deviation in date time</see> below for the relationship between the time zone and daylight-saving adjustment, including the existing device-specific convention notes.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Time zone).</para>
        /// </remarks>
        [XmlIgnore()]
        public int TimeZone
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports clock-quality flags, such as invalid or doubtful time and active daylight saving.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Status).</para>
        /// </remarks>
        [XmlIgnore()]
        public ClockStatus Status
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines when the daylight-saving period begins.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Begin).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime Begin
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines when the daylight-saving period ends.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (End).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime End
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the daylight-saving adjustment in minutes.</para>
        /// <para>This daylight-saving adjustment is distinct from the normal-time-zone deviation in attribute 3.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Deviation).</para>
        /// </remarks>
        [XmlIgnore()]
        public int Deviation
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Enables or disables the daylight-saving calculation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Enabled).</para>
        /// </remarks>
        [XmlIgnore()]
        public bool Enabled
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the source on which the device clock is based.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Clock base).</para>
        /// </remarks>
        [XmlIgnore()]
        public ClockBase ClockBase
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Time, TimeZone, Status, Begin, End,
                              Deviation, Enabled, ClockBase
                            };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            DateTimeOffset tm = this.Time.Value;
            // Resets the value to the default value.
            // The default value is an instance specific constant.
            if (e.Index == 1)
            {
                int minutes = tm.Minute;
                if (minutes < 8)
                {
                    minutes = 0;
                }
                else if (minutes < 23)
                {
                    minutes = 15;
                }
                else if (minutes < 38)
                {
                    minutes = 30;
                }
                else if (minutes < 53)
                {
                    minutes = 45;
                }
                else
                {
                    minutes = 0;
                    tm = tm.AddHours(1);
                }
                tm = tm.AddMinutes(-tm.Minute + minutes);
                tm = tm.AddSeconds(-tm.Second);
                tm = tm.AddMilliseconds(-tm.Millisecond);
                this.Time.Value = tm;
            }
            // Sets the meter's time to the nearest minute.
            else if (e.Index == 3)
            {
                tm = this.Time.Value;
                int s = tm.Second;
                if (s > 30)
                {
                    tm = tm.AddMinutes(1);
                }
                tm = tm.AddSeconds(-tm.Second);
                tm = tm.AddMilliseconds(-tm.Millisecond);
                this.Time.Value = tm;
            }
            // Presets the time to a new value (preset_time) and defines
            // avalidity_interval within which the new time can be activated.
            else if (e.Index == 5)
            {
                GXDateTime presetTime = (GXDateTime)GXDLMSClient.ChangeType((byte[])((List<object>)e.Parameters)[0], DataType.DateTime, settings.UseUtc2NormalTime);
                GXDateTime validityIntervalStart = (GXDateTime)GXDLMSClient.ChangeType((byte[])((List<object>)e.Parameters)[1], DataType.DateTime, settings.UseUtc2NormalTime);
                GXDateTime validityIntervalEnd = (GXDateTime)GXDLMSClient.ChangeType((byte[])((List<object>)e.Parameters)[2], DataType.DateTime, settings.UseUtc2NormalTime);
                this.Time.Value = presetTime.Value;
            }
            // Shifts the time.
            else if (e.Index == 6)
            {
                int shift = Convert.ToInt32(e.Parameters);
                tm = tm.AddSeconds(shift);
                this.Time.Value = tm;
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            return null;
        }

        /// <summary>
        /// Builds the request to invoke the adjust to quarter action.
        /// <para>Sets the meter’s time to the nearest (+/-) quarter of an hour value.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        public byte[][] AdjustToQuarter(GXDLMSClient client)
        {
            return client.Method(this, 1, 0, DataType.Int8);
        }


        /// <summary>
        /// Builds the request to invoke the adjust to measuring period action.
        /// <para>Sets the meter’s time to the nearest (+/-) starting point of a measuring period.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        public byte[][] AdjustToMeasuringPeriod(GXDLMSClient client)
        {
            return client.Method(this, 2, 0, DataType.Int8);
        }

        /// <summary>
        /// Builds the request to invoke the adjust to minute action.
        /// <para>Sets the meter’s time to the nearest minute.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        public byte[][] AdjustToMinute(GXDLMSClient client)
        {
            return client.Method(this, 3, 0, DataType.Int8);
        }

        /// <summary>
        /// Builds the request to invoke the adjust to preset time action.
        /// <para>Applies the preset time during its configured validity interval.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 4. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        public byte[][] AdjustToPresetTime(GXDLMSClient client)
        {
            return client.Method(this, 4, 0, DataType.Int8);
        }

        /// <summary>
        /// Builds the request to invoke the preset adjusting time action.
        /// <para>Stores a preset time and the validity interval during which it may be activated by the adjust to preset time action.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 5. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="presetTime">The time to apply when the preset is activated.</param>
        /// <param name="validityIntervalStart">The start of the interval in which the preset may be activated.</param>
        /// <param name="validityIntervalEnd">The end of the interval in which the preset may be activated.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        public byte[][] PresetAdjustingTime(GXDLMSClient client, DateTime presetTime, DateTime validityIntervalStart, DateTime validityIntervalEnd)
        {
            GXByteBuffer buff = new GXByteBuffer();
            buff.Add((byte)DataType.Structure);
            buff.Add((byte)3);
            GXCommon.SetData(client.Settings, buff, DataType.OctetString, presetTime);
            GXCommon.SetData(client.Settings, buff, DataType.OctetString, validityIntervalStart);
            GXCommon.SetData(client.Settings, buff, DataType.OctetString, validityIntervalEnd);
            return client.Method(this, 5, buff.Array(), DataType.Array);
        }

        /// <summary>
        /// Builds the request to invoke the shift time action.
        /// <para>Shifts the device clock by the specified number of seconds.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 6. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="time">The signed clock adjustment in seconds, from -900 to 900 inclusive.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        public byte[][] ShiftTime(GXDLMSClient client, int time)
        {
            if (time < -900 || time > 900)
            {
                throw new ArgumentOutOfRangeException("Invalid shift time.");
            }
            return client.Method(this, 6, time, DataType.Int16);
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
            //Time
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //TimeZone
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //Status
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //Begin
            if (all || !base.IsRead(5))
            {
                attributes.Add(5);
            }
            //End
            if (all || !base.IsRead(6))
            {
                attributes.Add(6);
            }
            //Deviation
            if (all || !base.IsRead(7))
            {
                attributes.Add(7);
            }
            //Enabled
            if (all || !base.IsRead(8))
            {
                attributes.Add(8);
            }
            //ClockBase
            if (all || !base.IsRead(9))
            {
                attributes.Add(9);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(),
                              "Time",
                              "Time Zone",
                              "Status",
                              "Begin",
                              "End",
                              "Deviation",
                              "Enabled",
                              "Clock Base"
                            };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] {"Adjust to quarter", "Adjust to measuring period",
                "Adjust to minute", "Adjust to preset time", "Preset adjusting time", "Shift time" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 9;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 6;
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
                return DataType.Int16;
            }
            if (index == 4)
            {
                return DataType.UInt8;
            }
            if (index == 5)
            {
                return DataType.OctetString;
            }
            if (index == 6)
            {
                return DataType.OctetString;
            }
            if (index == 7)
            {
                return DataType.Int8;
            }
            if (index == 8)
            {
                return DataType.Boolean;
            }
            if (index == 9)
            {
                return DataType.Enum;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <summary>
        /// Return current time.
        /// </summary>
        /// <returns>Current time</returns>
        public GXDateTime Now()
        {
            return GetTime(DateTime.Now, false);
        }

        /// <summary>
        /// Return current time.
        /// </summary>
        /// <param name="useUtc2NormalTime">Is UTC time used.</param>
        /// <returns>Current time</returns>
        public GXDateTime Now(bool useUtc2NormalTime)
        {
            return GetTime(DateTime.Now, useUtc2NormalTime);
        }

        /// <summary>
        /// Returns time using clock settings.
        /// </summary>
        /// <param name="time">The local time to convert using the clock's time-zone and daylight-saving settings.</param>
        /// <returns>Current time</returns>
        public GXDateTime GetTime(DateTime time)
        {
            return GetTime(time, false);
        }

        /// <summary>
        /// Returns time using clock settings.
        /// </summary>
        /// <param name="time">The local time to convert using the clock's time-zone and daylight-saving settings.</param>
        /// <param name="useUtc2NormalTime">Is UTC time used.</param>
        /// <returns>Current time</returns>
        public GXDateTime GetTime(DateTime time, bool useUtc2NormalTime)
        {
            GXDateTime tm = new GXDateTime(time);
            //-32768 == 0x8000
            if (TimeZone == -1 || TimeZone == -32768)
            {
                tm.Skip |= DateTimeSkips.Deviation;
            }
            else
            {
                //If clock's time zone is different what user want's to use.
                int offset = TimeZone;
                if (useUtc2NormalTime)
                {
                    offset -= (int)TimeZoneInfo.Local.BaseUtcOffset.TotalMinutes;
                }
                else
                {
                    offset += (int)TimeZoneInfo.Local.BaseUtcOffset.TotalMinutes;
                }
                if (offset != 0 ||
                    (!Enabled && time.IsDaylightSavingTime()))
                {
                    TimeSpan zone;
                    if (Enabled)
                    {
                        zone = new TimeSpan(0, -TimeZone + Deviation, 0);
                    }
                    else
                    {
                        time = time.AddMinutes(-60);
                        if (useUtc2NormalTime)
                        {
                            zone = new TimeSpan(0, TimeZone, 0);
                        }
                        else
                        {
                            zone = new TimeSpan(0, -TimeZone, 0);
                        }
                    }
                    time = time.AddMinutes(-offset);
                    time = new DateTime(time.Ticks, DateTimeKind.Unspecified);
                    tm.Value = new DateTimeOffset(time, zone);
                }
            }
            //If clock's daylight saving is active but user do not want to use it.
            if (!Enabled && time.IsDaylightSavingTime())
            {
                tm.Status &= ~ClockStatus.DaylightSavingActive;
                //                tm.Value = tm.Value.AddMinutes(-Deviation);
            }
            return tm;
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
                    ret = Time;
                    break;
                case 3:
                    ret = TimeZone;
                    break;
                case 4:
                    ret = Status;
                    break;
                case 5:
                    ret = Begin;
                    break;
                case 6:
                    ret = End;
                    break;
                case 7:
                    ret = Deviation;
                    break;
                case 8:
                    ret = Enabled;
                    break;
                case 9:
                    ret = ClockBase;
                    break;
                default:
                    ret = null;
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return ret;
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
                        if (e.Value == null)
                        {
                            Time = new GXDateTime(DateTime.MinValue);
                        }
                        else
                        {
                            if (e.Value is byte[])
                            {
                                e.Value = GXDLMSClient.ChangeType((byte[])e.Value, DataType.DateTime, settings != null && settings.UseUtc2NormalTime);
                            }
                            else if (e.Value is string)
                            {
                                e.Value = new GXDateTime((string)e.Value);
                            }
                            if (e.Value is GXDateTime)
                            {
                                Time = (GXDateTime)e.Value;
                            }
                            else if (e.Value is string)
                            {
                                DateTime tm;
                                if (!DateTime.TryParse((string)e.Value, out tm))
                                {
                                    Time = DateTime.ParseExact((string)e.Value, CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern + " " + CultureInfo.CurrentCulture.DateTimeFormat.LongTimePattern, CultureInfo.CurrentUICulture);
                                }
                                else
                                {
                                    Time = tm;
                                }
                            }
                            else
                            {
                                Time = Convert.ToDateTime(e.Value);
                            }
                        }

                        break;
                    }

                case 3:
                    TimeZone = Convert.ToInt32(e.Value);
                    break;
                case 4:
                    Status = (ClockStatus)Convert.ToInt32(e.Value);
                    break;
                case 5:
                    if (e.Value == null)
                    {
                        Begin = new GXDateTime(DateTime.MinValue);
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
                        Begin = (GXDateTime)e.Value;
                    }
                    break;
                case 6:
                    if (e.Value == null)
                    {
                        End = new GXDateTime(DateTime.MinValue);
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
                        End = (GXDateTime)e.Value;
                    }
                    break;
                case 7:
                    Deviation = Convert.ToInt32(e.Value);
                    break;
                case 8:
                    Enabled = Convert.ToBoolean(e.Value);
                    if (settings != null && settings.IsServer)
                    {
                        if (Enabled)
                        {
                            Status |= ClockStatus.DaylightSavingActive;
                        }
                        else
                        {
                            Status &= ~ClockStatus.DaylightSavingActive;
                        }
                    }
                    break;
                case 9:
                    ClockBase = (ClockBase)Convert.ToInt32(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            Time = reader.ReadElementContentAsDateTime("Time");
            TimeZone = reader.ReadElementContentAsInt("TimeZone");
            Status = (ClockStatus)reader.ReadElementContentAsInt("Status");
            Begin = reader.ReadElementContentAsDateTime("Begin");
            End = reader.ReadElementContentAsDateTime("End");
            Deviation = reader.ReadElementContentAsInt("Deviation");
            Enabled = reader.ReadElementContentAsInt("Enabled") != 0;
            ClockBase = (ClockBase)reader.ReadElementContentAsInt("ClockBase");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Time", Time);
            writer.WriteElementString("TimeZone", TimeZone);
            writer.WriteElementString("Status", (int)Status);
            writer.WriteElementString("Begin", Begin);
            writer.WriteElementString("End", End);
            writer.WriteElementString("Deviation", Deviation);
            writer.WriteElementString("Enabled", Enabled);
            writer.WriteElementString("ClockBase", (int)ClockBase);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
