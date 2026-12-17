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
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using System.Text;
using Gurux.DLMS.Objects.Italy.Enums;
using System.Globalization;

namespace Gurux.DLMS.Objects.Italy
{

    /// <summary>
    /// <para>A tariff plan holds a tariff-switching program with its activation settings. The plan describes the periods and day rules used by the supported device tariff scheme.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to inspect or prepare a tariff program on a device that provides this tariff-plan object.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSTariffPlan" />.</para>
    /// <para>COSEM interface class 8192.</para>
    /// </remarks>
    public class GXDLMSTariffPlan : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSTariffPlan" /> class.
        /// </summary>
        public GXDLMSTariffPlan()
        : this("0.0.94.39.21.101")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSTariffPlan" /> class.
        /// </summary>
        /// <param name="ln">Logical Name of the object.</param>
        public GXDLMSTariffPlan(string ln)
        : base(ObjectType.TariffPlan, ln, 0)
        {
            Plan = new GXTariffPlan();
        }

        /// <summary>
        /// <para>Names the tariff calendar or program.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Calendar name).</para>
        /// </remarks>
        [XmlIgnore()]
        public string CalendarName
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows whether the tariff plan is enabled.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Enabled).</para>
        /// </remarks>
        [XmlIgnore()]
        public bool Enabled
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the default tariff band, winter and summer season settings, weekly activation rules and special days. Each season provides separate intervals for working days, Saturdays and holidays.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Plan).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXTariffPlan Plan
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the date and time at which the tariff plan is activated.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Activation time).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime ActivationTime
        {
            get;
            set;
        }


        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, CalendarName, Enabled, Plan, ActivationTime };
        }

        #region IGXDLMSBase Members

        /// <summary>
        /// Rejects method invocation because the tariff plan exposes no callable methods.
        /// </summary>
        /// <param name="settings">The DLMS connection settings used to interpret attribute values.</param>
        /// <param name="e">Identifies the requested attribute or method and carries its value and access error.</param>
        /// <returns>Null; the event error is set to ReadWriteDenied.</returns>
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <summary>
        /// Selects the tariff-plan attributes to read based on the requested scope and current read access.
        /// </summary>
        /// <param name="all">True to request all attributes; false to include only attributes that currently need reading.</param>
        /// <returns>The one-based indexes of the attributes to read.</returns>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = new List<int>();
            //LN is static and read only once.
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                attributes.Add(1);
            }
            //CalendarName
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //Enabled
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //Plan
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //ActivationTime
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), Properties.Resources.CosemCalendarName, Properties.Resources.CosemEnabled, Properties.Resources.CosemPlan, Properties.Resources.CosemActivationTime };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
        }

        /// <summary>
        /// Gets the highest implemented tariff-plan interface version.
        /// </summary>
        /// <returns>Zero, identifying the supported interface version.</returns>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <summary>
        /// Gets the number of tariff-plan attributes.
        /// </summary>
        /// <returns>Five.</returns>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 5;
        }

        /// <summary>
        /// Gets the number of callable tariff-plan methods.
        /// </summary>
        /// <returns>Zero.</returns>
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
                return DataType.OctetString;
            }
            if (index == 3)
            {
                return DataType.Boolean;
            }
            if (index == 4)
            {
                return DataType.Structure;
            }
            if (index == 5)
            {
                return DataType.Structure;
            }
            throw new ArgumentException(Properties.Resources.GetDataTypeFailedInvalidAttributeIndex);
        }

        /// <summary>
        /// Encodes five tariff intervals as packed start-hour, tariff-band, and enabled-state bytes.
        /// </summary>
        /// <param name="intervals">The five interval objects to encode or update.</param>
        /// <param name="data">The destination buffer for the encoded tariff data.</param>
        private static void GetIntervals(GXDLMSInterval[] intervals, GXByteBuffer data)
        {
            data.SetUInt8((byte)DataType.Array);
            data.SetUInt8(5);
            foreach (GXDLMSInterval interval in intervals)
            {
                byte b = (byte)(interval.StartHour & 0x1F);
                b |= (byte)((byte)interval.IntervalTariff << 5);
                b |= (byte)(interval.UseInterval ? 0x80 : 0);
                data.SetUInt8((byte)DataType.UInt8);
                data.SetUInt8(b);
            }
        }

        /// <summary>
        /// Encodes a season activation date and its working-day, Saturday, and holiday interval arrays.
        /// </summary>
        /// <param name="season">The seasonal tariff descriptor to encode or update.</param>
        /// <param name="data">The destination buffer for the encoded tariff data.</param>
        private static void GetSeason(GXBandDescriptor season, GXByteBuffer data)
        {
            data.SetUInt8((byte)DataType.Structure);
            data.SetUInt8(5);
            GXCommon.SetData(null, data, DataType.UInt8, season.DayOfMonth);
            GXCommon.SetData(null, data, DataType.UInt8, season.Month);
            GetIntervals(season.WorkingDayIntervals, data);
            GetIntervals(season.SaturdayIntervals, data);
            GetIntervals(season.HolidayIntervals, data);
        }

        /// <summary>
        /// Gets the requested tariff-plan attribute in its DLMS representation.
        /// </summary>
        /// <param name="settings">The DLMS connection settings used to interpret attribute values.</param>
        /// <param name="e">Identifies the requested attribute or method and carries its value and access error.</param>
        /// <returns>The requested attribute value, or null when the attribute index is invalid.</returns>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    if (CalendarName == null)
                    {
                        return null;
                    }
                    return ASCIIEncoding.ASCII.GetBytes(CalendarName);
                case 3:
                    return Enabled;
                case 4:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Structure);
                        data.SetUInt8(4);
                        data.SetUInt8((byte)DataType.UInt8);
                        data.SetUInt8(Plan.DefaultTariffBand);

                        data.SetUInt8((byte)DataType.Array);
                        data.SetUInt8(2);
                        GetSeason(Plan.WinterSeason, data);
                        GetSeason(Plan.SummerSeason, data);

                        GXCommon.SetData(null, data, DataType.BitString,
                            Plan.EmptyWeeklyActivation && (int)Plan.WeeklyActivation == 0
                                ? new GXBitString(string.Empty)
                                : new GXBitString((uint)Plan.WeeklyActivation, 16));
                        data.SetUInt8((byte)DataType.Array);
                        if (Plan.SpecialDays == null)
                        {
                            data.SetUInt8(0);
                        }
                        else
                        {
                            data.SetUInt8((byte)Plan.SpecialDays.Length);
                            foreach (UInt16 it in Plan.SpecialDays)
                            {
                                data.SetUInt8((byte)DataType.UInt16);
                                data.SetUInt16(it);
                            }
                        }
                        return data.Array();
                    }

                case 5:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Structure);
                        //Count
                        data.SetUInt8(2);
                        if (ActivationTime == null)
                        {
                            //Time
                            GXCommon.SetData(settings, data, DataType.OctetString, new GXTime());
                            //Date
                            GXCommon.SetData(settings, data, DataType.OctetString, new GXDate(DateTime.MinValue));
                        }
                        else
                        {
                            //Time
                            GXCommon.SetData(settings, data, DataType.OctetString, new GXTime(ActivationTime));
                            //Date
                            GXCommon.SetData(settings, data, DataType.OctetString, new GXDate(ActivationTime));
                        }
                        return data.Array();
                    }
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <summary>
        /// Decodes packed interval bytes into the existing tariff interval objects.
        /// </summary>
        /// <param name="intervals">The five interval objects to encode or update.</param>
        /// <param name="value">The decoded list of packed interval bytes.</param>
        private static void UpdateIntervals(GXDLMSInterval[] intervals, List<object> value)
        {
            int pos = 0;
            foreach (byte it in value)
            {
                GXDLMSInterval interval = intervals[pos];
                ++pos;
                interval.StartHour = (byte)(it & 0x1F);
                interval.IntervalTariff = (DefaultTariffBand)((it >> 5) & 0x3);
                interval.UseInterval = (it & 0x80) != 0;
            }
        }

        /// <summary>
        /// Updates a season activation date and interval arrays from a decoded DLMS structure.
        /// </summary>
        /// <param name="season">The seasonal tariff descriptor to encode or update.</param>
        /// <param name="value">The decoded seasonal structure, or null to leave the season unchanged.</param>
        private static void UpdateSeason(GXBandDescriptor season, List<object> value)
        {
            if (value != null)
            {
                season.DayOfMonth = Convert.ToByte(value[0]);
                season.Month = Convert.ToByte(value[1]);
                UpdateIntervals(season.WorkingDayIntervals, (List<object>)value[2]);
                UpdateIntervals(season.SaturdayIntervals, (List<object>)value[3]);
                UpdateIntervals(season.HolidayIntervals, (List<object>)value[4]);
            }
        }

        /// <summary>
        /// Updates the requested tariff-plan attribute from a decoded DLMS value.
        /// </summary>
        /// <param name="settings">The DLMS connection settings used to interpret attribute values.</param>
        /// <param name="e">Identifies the requested attribute or method and carries its value and access error.</param>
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
                        if (GXByteBuffer.IsAsciiString((byte[])e.Value))
                        {
                            CalendarName = ASCIIEncoding.ASCII.GetString((byte[])e.Value);
                        }
                        else
                        {
                            CalendarName = GXCommon.ToHex((byte[])e.Value, true);
                        }
                    }
                    else
                    {
                        CalendarName = Convert.ToString(e.Value);
                    }
                    break;
                case 3:
                    Enabled = Convert.ToBoolean(e.Value);
                    break;
                case 4:
                    {
                        if (e.Value is List<object>)
                        {
                            List<object> it = e.Value as List<object>;
                            Plan.DefaultTariffBand = Convert.ToByte(it[0]);
                            UpdateSeason(Plan.WinterSeason, (it[1] as List<object>)[0] as List<object>);
                            UpdateSeason(Plan.SummerSeason, (it[1] as List<object>)[1] as List<object>);
                            GXBitString activation = it[2] as GXBitString ?? new GXBitString(Convert.ToString(it[2]));
                            Plan.EmptyWeeklyActivation = activation.Length == 0;
                            Plan.WeeklyActivation = (WeeklyActivation)activation.ToInteger();
                            List<UInt16> days = new List<ushort>();
                            foreach (UInt16 v in (List<object>)it[3])
                            {
                                days.Add(v);
                            }
                            Plan.SpecialDays = days.ToArray();
                        }

                        break;
                    }

                case 5:
                    {
                        if (e.Value is List<object>)
                        {
                            List<object> it = e.Value as List<object>;
                            GXDateTime time = (GXDateTime)GXDLMSClient.ChangeType((byte[])it[0], DataType.DateTime, settings.UseUtc2NormalTime);
                            time.Skip &= ~(DateTimeSkips.Year | DateTimeSkips.Month | DateTimeSkips.Day | DateTimeSkips.DayOfWeek);
                            GXDateTime date = (GXDateTime)GXDLMSClient.ChangeType((byte[])it[1], DataType.DateTime, settings.UseUtc2NormalTime);
                            date.Skip &= ~(DateTimeSkips.Hour | DateTimeSkips.Minute | DateTimeSkips.Second | DateTimeSkips.Ms);
                            ActivationTime = new DLMS.GXDateTime(date);
                            ActivationTime.Value = ActivationTime.Value.AddHours(time.Value.Hour);
                            ActivationTime.Value = ActivationTime.Value.AddMinutes(time.Value.Minute);
                            ActivationTime.Value = ActivationTime.Value.AddSeconds(time.Value.Second);
                            ActivationTime.Skip = date.Skip | time.Skip;
                        }
                        else if (e.Value is string)
                        {
                            ActivationTime = new GXDateTime((string)e.Value);
                        }
                        else
                        {
                            ActivationTime = new GXDateTime(DateTime.MinValue);
                        }

                        break;
                    }

                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>
        /// Loads the calendar name, enabled state, and activation time from XML.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the object content.</param>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            CalendarName = reader.ReadElementContentAsString("Name");
            Enabled = reader.ReadElementContentAsInt("Enabled") != 0;
            object[] plan = reader.ReadElementContentAsObject("Plan", null, null, 0) as object[];
            if (plan != null)
            {
                ValueEventArgs e = new ValueEventArgs(this, 4, 0, null);
                e.Value = PlanFields(plan);
                ((IGXDLMSBase)this).SetValue(null, e);
            }
            ActivationTime = reader.ReadElementContentAsDateTime("ActivationTime");
        }

        /// <summary>Recursively converts XML arrays to the lists expected by the tariff decoder.</summary>
        /// <param name="fields">Decoded XML plan structure.</param>
        /// <returns>Plan fields in their original order with nested lists.</returns>
        private static List<object> PlanFields(object[] fields)
        {
            List<object> values = new List<object>();
            foreach (object field in fields)
            {
                object[] nested = field as object[];
                values.Add(nested == null ? field : PlanFields(nested));
            }
            return values;
        }

        /// <summary>
        /// Writes the calendar name, enabled state, and activation time to XML.
        /// </summary>
        /// <param name="writer">The XML writer receiving the object content.</param>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Name", CalendarName);
            writer.WriteElementString("Enabled", Enabled);
            ValueEventArgs e = new ValueEventArgs(this, 4, 0, null);
            byte[] data = (byte[])((IGXDLMSBase)this).GetValue(null, e);
            writer.WriteElementObject("Plan", GXDLMSClient.GetValue(new GXByteBuffer(data)));
            writer.WriteElementString("ActivationTime", ActivationTime);
        }

        /// <summary>
        /// Completes XML loading; this object requires no additional reference resolution.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the object content.</param>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
