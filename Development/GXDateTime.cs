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
using Gurux.DLMS.Enums;
using System.ComponentModel;
using System.Globalization;
using System.Text;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS
{

    /// <summary>
    /// Represents a COSEM date and time with skipped fields, clock status and a time zone offset.
    /// </summary>
#if !WINDOWS_UWP
    [TypeConverter(typeof(GXDateTimeConverter))]
#endif//!WINDOWS_UWP
    public class GXDateTime : IConvertible
    {

        /// <summary>Initializes an unset COSEM date and time using DateTimeOffset.MinValue.</summary>
        public GXDateTime() : this(DateTime.MinValue, null)
        {

        }

        /// <summary>Copies the source value through its local DateTime representation and preserves its skipped fields and extra information.</summary>
        /// <param name="value">The source value, or null for an unset value; its original offset and status are not copied directly.</param>
        public GXDateTime(GXDateTime value) : this(value, null)
        {
            if (value != null)
            {
                Skip = value.Skip;
                Extra = value.Extra;
                ScheduledDayOfWeek = value.ScheduledDayOfWeek;
            }
        }

        /// <summary>Copies the COSEM date or time with its original offset, status, and skipped fields.</summary>
        /// <returns>An independent copy preserving the meter time fields.</returns>
        internal GXDateTime CopyExact()
        {
            return (GXDateTime)MemberwiseClone();
        }

        /// <summary>Initializes a COSEM date and time using the source DateTime interpretation and marks milliseconds as skipped.</summary>
        /// <param name="value">The date and time to wrap, using its local or UTC interpretation.</param>
        public GXDateTime(DateTime value) : this(value, null)
        {
        }

        /// <summary>Initializes a COSEM date and time using the supplied time zone or the DateTime local or UTC interpretation.</summary>
        /// <param name="value">The date and time to wrap, using its local or UTC interpretation.</param>
        /// <param name="timeZone">The time zone whose offset to use, or null to use UTC for UTC input and the local zone otherwise.</param>
        public GXDateTime(DateTime value, TimeZoneInfo timeZone)
        {
            DayOfWeek = 0xFF;
            if (value == DateTime.MinValue)
            {
                Value = DateTimeOffset.MinValue;
            }
            else if (value == DateTime.MaxValue)
            {
                Value = DateTimeOffset.MaxValue;
            }
            else
            {
                if (timeZone != null)
                {
                    Value = new DateTimeOffset(value, timeZone.GetUtcOffset(value));
                }
                else if (value.Kind == DateTimeKind.Utc)
                {
                    Value = new DateTimeOffset(value, TimeZoneInfo.Utc.GetUtcOffset(value));
                }
                else
                {
                    Value = new DateTimeOffset(value, TimeZoneInfo.Local.GetUtcOffset(value));
                }
                if ((timeZone == null && value.IsDaylightSavingTime())
                    || (timeZone != null && timeZone.IsDaylightSavingTime(value)))
                {
                    Status |= ClockStatus.DaylightSavingActive;
                }
                Skip |= DateTimeSkips.Ms;
            }
        }

        /// <summary>Parses a COSEM date and time using the current culture, including wildcards, localized weekday schedules and special month or day markers.</summary>
        /// <param name="value">The text to parse as a COSEM date or time.</param>
        public GXDateTime(string value)
            : this(value, CultureInfo.CurrentCulture)
        {
        }

        /// <summary>
        /// Determines whether a character is an ASCII decimal digit.
        /// </summary>
        /// <param name="value">The character to test.</param>
        /// <returns>True if the character is in the range '0' through '9'; otherwise, false.</returns>
        private static bool IsNumeric(char value)
        {
            return value >= '0' && value <= '9';
        }

        /// <summary>
        /// Selects a culture-specific date and time pattern without a day-of-week component.
        /// </summary>
        /// <param name="culture">The culture whose date and time patterns are inspected.</param>
        /// <returns>The selected pattern, or the combined short date and long time patterns as a fallback.</returns>
        private static string GetDateTimeFormat(CultureInfo culture)
        {
            string str = culture.DateTimeFormat.ShortDatePattern + " " + culture.DateTimeFormat.LongTimePattern;
#if !WINDOWS_UWP
            foreach (string it in culture.DateTimeFormat.GetAllDateTimePatterns())
            {
                if (!it.Contains("dddd") && it.Contains(culture.DateTimeFormat.ShortDatePattern) && it.Contains(culture.DateTimeFormat.LongTimePattern))
                {
                    return it;
                }
            }
#endif //!WINDOWS_UWP
            return str;
        }

        /// <summary>
        /// Finds the sign of a trailing time zone offset in a date and time string.
        /// </summary>
        /// <param name="value">The date and time text to inspect for a trailing offset.</param>
        /// <returns>The index of the offset sign, or -1 if a trailing offset is not detected.</returns>
        private static int TimeZonePosition(string value)
        {
            if (value.Length > 5)
            {
                int pos = value.Length - 6;
                char sep = value[pos];
                if (sep == '-' || sep == '+')
                {
                    return pos;
                }
            }
            return -1;
        }

        /// <summary>Stores the weekday parsed from a localized schedule separately from the COSEM weekday.</summary>
        private int? ScheduledDayOfWeek { get; set; }

        /// <summary>Extracts the localized weekday from a wildcard date.</summary>
        /// <param name="value">Schedule text to parse.</param>
        /// <param name="culture">Culture providing weekday names and date separators.</param>
        /// <returns>The normalized schedule, or the original text if no weekday was found.</returns>
        /// <exception cref="FormatException">The weekday name is invalid.</exception>
        private string ParseLocalizedWeekdaySchedule(string value, CultureInfo culture)
        {
            int space = value.IndexOf(' ');
            if (space == -1)
            {
                return value;
            }
            string date = value.Substring(0, space);
            string separator = date.IndexOf('/') >= 0 ? "/" : culture.DateTimeFormat.DateSeparator;
            int last = date.LastIndexOf(separator, StringComparison.Ordinal);
            if (last <= 0)
            {
                return value;
            }
            int middle = date.LastIndexOf(separator, last - 1, StringComparison.Ordinal);
            if (middle < 0)
            {
                return value;
            }
            string[] fields = { date.Substring(0, middle), date.Substring(middle + separator.Length, last - middle - separator.Length), date.Substring(last + separator.Length) };
            if (fields.Length != 3 || fields[0].Length == 0 || IsNumeric(fields[0][0]) || fields[0][0] == '*')
            {
                return value;
            }
            if (fields[0].Equals("BEGIN", StringComparison.OrdinalIgnoreCase) ||
                fields[0].Equals("END", StringComparison.OrdinalIgnoreCase) ||
                fields[0].Equals("LASTDAY", StringComparison.OrdinalIgnoreCase) ||
                fields[0].Equals("LASTDAY2", StringComparison.OrdinalIgnoreCase))
            {
                return value;
            }
            int dayOfWeek = -1;
            for (int pos = 0; pos != culture.DateTimeFormat.DayNames.Length; ++pos)
            {
                if (string.Equals(fields[0], culture.DateTimeFormat.DayNames[pos], StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(fields[0], culture.DateTimeFormat.AbbreviatedDayNames[pos], StringComparison.OrdinalIgnoreCase))
                {
                    dayOfWeek = pos;
                    break;
                }
            }
            if (dayOfWeek == -1)
            {
                throw new FormatException(Properties.Resources.InvalidLocalizedDayOfWeek);
            }
            if (fields[1].Trim('*').Length == 0)
            {
                fields[1] = "*";
            }
            if (fields[2].Trim('*').Length == 0)
            {
                fields[2] = "*";
            }
            string[] dateFields = culture.DateTimeFormat.ShortDatePattern
                .Split(new[] { culture.DateTimeFormat.DateSeparator }, StringSplitOptions.None);
            for (int pos = 0; pos != dateFields.Length; ++pos)
            {
                if (dateFields[pos].Contains("y"))
                {
                    dateFields[pos] = fields[2] == "*" ? "*" : fields[2].PadLeft(dateFields[pos].Length, '0');
                }
                else if (dateFields[pos].Contains("M"))
                {
                    dateFields[pos] = fields[1] == "*" ? "*" : fields[1].PadLeft(dateFields[pos].Length, '0');
                }
                else
                {
                    dateFields[pos] = "*";
                }
            }
            ScheduledDayOfWeek = dayOfWeek;
            return string.Join(culture.DateTimeFormat.DateSeparator, dateFields) + value.Substring(space);
        }

        /// <summary>Parses a culture-specific date and time with optional skipped fields, COSEM special values, and a UTC offset.</summary>
        /// <param name="value">The text to parse as a COSEM date or time.</param>
        /// <param name="culture">The culture whose date and time patterns are used for parsing.</param>
        public GXDateTime(string value, CultureInfo culture)
            : base()
        {
            bool addTimeZone = true;
            DayOfWeek = 0xFF;
            if (!string.IsNullOrEmpty(value))
            {
                if (CultureInfo.InvariantCulture.Equals(culture))
                {
                    // Accept invariant XML from bindings using a 12-hour clock and RFC 822 offset.
                    value = value.Trim();
                    value = System.Text.RegularExpressions.Regex.Replace(value,
                        @"(?<!\d)(0?[1-9]|1[0-2])(:[0-5]\d:[0-5]\d) (AM|PM)(?= |$)", m =>
                        {
                            int hour = int.Parse(m.Groups[1].Value, CultureInfo.InvariantCulture) % 12;
                            if (m.Groups[3].Value == "PM")
                            {
                                hour += 12;
                            }
                            return hour.ToString("00", CultureInfo.InvariantCulture) + m.Groups[2].Value;
                        });
                    value = System.Text.RegularExpressions.Regex.Replace(value, @" ([+-]\d{2})(\d{2})$", "$1:$2");
                    if (this is GXDate && value.EndsWith("  AM", StringComparison.Ordinal))
                    {
                        value = value.Substring(0, value.Length - 4);
                    }
                }
                value = ParseLocalizedWeekdaySchedule(value, culture);
                StringBuilder format = new StringBuilder();
                format.Append(GetDateTimeFormat(culture));
                Remove(format, culture);
                if (value.IndexOf("BEGIN") != -1)
                {
                    Extra |= DateTimeExtraInfo.DstBegin;
                    value = value.Replace("BEGIN", "01");
                }
                if (value.IndexOf("END") != -1)
                {
                    Extra |= DateTimeExtraInfo.DstEnd;
                    value = value.Replace("END", "01");
                }
                if (value.IndexOf("LASTDAY2") != -1)
                {
                    Extra |= DateTimeExtraInfo.LastDay2;
                    value = value.Replace("LASTDAY2", "01");
                }
                if (value.IndexOf("LASTDAY") != -1)
                {
                    Extra |= DateTimeExtraInfo.LastDay;
                    value = value.Replace("LASTDAY", "01");
                }
                String v = value;

                if (value.IndexOf('*') != -1)
                {
                    //Day of week is not supported when date time is give as a string.
                    Skip |= DateTimeSkips.DayOfWeek;
                    int lastFormatIndex = -1;
                    int offset = 0;
                    for (int pos = 0; pos < value.Length; ++pos)
                    {
                        char c = value[pos];
                        if (!IsNumeric(c))
                        {
                            if (c == '*')
                            {
                                int cnt = 1;
                                c = format[lastFormatIndex + 1];
                                string val = "1";
                                while (lastFormatIndex + cnt + 1 < format.Length && format[lastFormatIndex + cnt + 1] == c)
                                {
                                    val += "0";
                                    ++cnt;
                                }
                                v = v.Substring(0, pos + offset) + val
                                        + value.Substring(pos + 1);
                                offset += cnt - 1;
                                string tmp = format.ToString();
                                tmp = tmp.Substring(lastFormatIndex + 1, cnt).Trim();
                                if (tmp.StartsWith("y"))
                                {
                                    addTimeZone = false;
                                    Skip |= DateTimeSkips.Year;
                                }
                                else if (tmp == "M" || tmp == "MM" || tmp == "MMM")
                                {
                                    addTimeZone = false;
                                    Skip |= DateTimeSkips.Month;
                                }
                                else if (tmp.Equals("dd") || tmp.Equals("d"))
                                {
                                    addTimeZone = false;
                                    Skip |= DateTimeSkips.Day;
                                }
                                else if (tmp.Equals("h") || tmp.Equals("hh")
                                      || tmp.Equals("HH") || tmp.Equals("H"))
                                {
                                    addTimeZone = false;
                                    Skip |= DateTimeSkips.Hour;
                                    if (format.ToString().IndexOf("tt") != -1)
                                    {
                                        value += " " + culture.DateTimeFormat.AMDesignator;
                                        v += " " + culture.DateTimeFormat.AMDesignator;
                                    }
                                }
                                else if (tmp.Equals("mm") || tmp.Equals("m"))
                                {
                                    addTimeZone = false;
                                    Skip |= DateTimeSkips.Minute;
                                }
                                else if (tmp.Equals("tt"))
                                {
                                    addTimeZone = false;
                                    Skip |= DateTimeSkips.Hour;
                                    format.Replace("tt", "");
                                }
                                else if (tmp.Equals("ss"))
                                {
                                    Skip |= DateTimeSkips.Second;
                                }
                                else if (tmp.Length != 0 && !tmp.Equals("G"))
                                {
                                    throw new Exception(Properties.Resources.InvalidDateTimeFormat);
                                }
                            }
                            else
                            {
                                lastFormatIndex = format.ToString().IndexOf(c, lastFormatIndex + 1);
                                //Dot is used time separator in some countries.
                                if (lastFormatIndex == -1 && c == ':')
                                {
                                    lastFormatIndex = format.ToString().IndexOf('.', lastFormatIndex + 1);
                                }
                            }
                        }
                    }
                }
                try
                {
                    // If time zone is used.
                    int pos;
                    if (addTimeZone && (pos = TimeZonePosition(value)) != -1)
                    {
                        format.Append("zzz");
                        culture = null;
                    }
                    else if (addTimeZone && value.IndexOf('Z') != -1)
                    {
                        format.Append("zzz");
                        v = v.Replace("Z", "+00:00");
                        culture = null;
                    }
                    else if (culture == CultureInfo.InvariantCulture)
                    {
                        Skip |= DateTimeSkips.Deviation;
                    }
                    if (culture == null)
                    {
                        Value = DateTimeOffset.ParseExact(v, format.ToString(), culture);
                    }
                    else
                    {
                        if (addTimeZone)
                        {
                            v = v.Replace("Z", "+00:00");
                        }
                        else
                        {
                            v = v.Replace("Z", "");
                        }
                        Value = DateTime.ParseExact(v, format.ToString(), culture);
                    }
                    Skip |= DateTimeSkips.DayOfWeek;
                    Skip |= DateTimeSkips.Ms;
                    if ((Skip & (DateTimeSkips.Year | DateTimeSkips.Month | DateTimeSkips.Day | DateTimeSkips.Hour | DateTimeSkips.Minute)) == 0)
                    {
                        if (Value.DateTime.IsDaylightSavingTime())
                        {
                            Status |= ClockStatus.DaylightSavingActive;
                        }
                    }
                }
                catch (Exception)
                {
                    try
                    {
                        //Append seconds if not in the format.
                        if ((Skip & DateTimeSkips.Second) == 0 && format.ToString().IndexOf("ss") == -1)
                        {
                            format.Replace("mm", "mm.ss");
                        }
                        Value = DateTime.ParseExact(v, format.ToString().Trim(), culture);
                        Skip |= DateTimeSkips.Ms;
                    }
                    catch (Exception)
                    {
                        try
                        {
                            //Append ms if not in the format.
                            if ((Skip & DateTimeSkips.Ms) == 0 && format.ToString().IndexOf("fff") == -1)
                            {
                                format.Replace("ss", "ss.fff");
                            }
                            Value = DateTime.ParseExact(v, format.ToString().Trim(), culture);
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                }
            }
        }

        /// <summary>Initializes a COSEM date and time while preserving the supplied UTC offset.</summary>
        /// <param name="value">The date and time, including the UTC offset to preserve.</param>
        public GXDateTime(DateTimeOffset value)
        {
            DayOfWeek = 0xFF;
            Value = value;
            if (value.DateTime.IsDaylightSavingTime())
            {
                Status |= ClockStatus.DaylightSavingActive;
            }
        }

        /// <summary>Wraps a DateTime as a COSEM date and time with milliseconds marked as skipped.</summary>
        /// <param name="value">The date and time to wrap, using its local or UTC interpretation.</param>
        /// <returns>A COSEM date and time with the corresponding offset and daylight-saving status.</returns>
        public static implicit operator GXDateTime(DateTime value)
        {
            GXDateTime dt = new GXDateTime(value);
            dt.Skip |= DateTimeSkips.Ms;
            if (value.IsDaylightSavingTime())
            {
                dt.Status |= ClockStatus.DaylightSavingActive;
            }
            return dt;
        }

        /// <summary>Converts a COSEM date and time to a DateTime in the local time zone.</summary>
        /// <param name="value">The COSEM date and time to convert, or null.</param>
        /// <returns>The local date and time, or <see cref="DateTime.MinValue"/> when the input is null.</returns>
        /// <remarks>Skipped-field flags and COSEM special values are not represented in the result.</remarks>
        public static implicit operator DateTime(GXDateTime value)
        {
            if (value != null)
            {
                return value.Value.LocalDateTime;
            }
            return DateTime.MinValue;
        }

        /// <summary>Initializes a COSEM date and time from components, recording unspecified fields and special month or day markers.</summary>
        /// <param name="year">The year; a value below 1 or 65535 marks the year and weekday as skipped.</param>
        /// <param name="month">The month (1 to 12), 254 for daylight-saving start, or 253 for daylight-saving end; other out-of-range values are skipped.</param>
        /// <param name="day">The day (1 to 31), 254 for the last day, or 253 for the second-last day; other out-of-range values are skipped.</param>
        /// <param name="hour">The hour component; -1 marks the hour as skipped.</param>
        /// <param name="minute">The minute component; -1 marks the minute as skipped.</param>
        /// <param name="second">The second component; -1 marks the second as skipped.</param>
        /// <param name="millisecond">The fractional-second component in milliseconds; -1 marks it as skipped.</param>
        public GXDateTime(int year, int month, int day, int hour, int minute, int second, int millisecond)
        {
            DayOfWeek = 0xFF;
            if (year < 1 || year == 0xFFFF)
            {
                Skip |= DateTimeSkips.Year | DateTimeSkips.DayOfWeek;
                //Set year to 4 because there might be leap year.
                //29/02/*" (29th February)
                year = 4;
            }
            if (month == 0xFE)
            {
                Extra |= DateTimeExtraInfo.DstBegin;
            }
            else if (month == 0xFD)
            {
                Extra |= DateTimeExtraInfo.DstEnd;
            }
            if (month < 1 || month > 12)
            {
                Skip |= DateTimeSkips.Month;
                month = 1;
            }

            if (day == 0xFE)
            {
                Extra |= DateTimeExtraInfo.LastDay;
                day = 1;
            }
            else if (day == 0xFD)
            {
                Extra |= DateTimeExtraInfo.LastDay2;
                day = 1;
            }
            else if (day < 1 || day > 31)
            {
                Skip |= DateTimeSkips.Day;
                day = 1;
            }
            if (hour < 0 || hour > 24)
            {
                Skip |= DateTimeSkips.Hour;
                hour = 0;
            }
            if (minute < 0 || minute > 60)
            {
                Skip |= DateTimeSkips.Minute;
                minute = 0;
            }
            if (second < 0 || second > 60)
            {
                Skip |= DateTimeSkips.Second;
                second = 0;
            }
            if (millisecond < 0 || millisecond > 1000)
            {
                Skip |= DateTimeSkips.Ms;
                millisecond = 0;
            }
            try
            {
                if (year == 1 && month == 1 && day == 1 && hour == 0 && minute == 0 && second == 0)
                {
                    Value = new DateTime(year, month, day, hour, minute, second, millisecond, DateTimeKind.Utc);
                }
                else
                {
                    Value = new DateTime(year, month, day, hour, minute, second, millisecond, DateTimeKind.Local);
                    if (Value.DateTime.IsDaylightSavingTime())
                    {
                        Status |= ClockStatus.DaylightSavingActive;
                    }
                }
            }
            catch
            {
                Value = DateTime.MaxValue;
            }
        }

        /// <summary>Gets or sets the concrete date and time, including its UTC offset, underlying the COSEM value.</summary>
        public DateTimeOffset Value
        {
            get;
            set;
        }

        /// <summary>Gets or sets the fields treated as unspecified when encoding, formatting, or comparing this value.</summary>
        [DefaultValue(DateTimeSkips.None)]
        public DateTimeSkips Skip
        {
            get;
            set;
        }

        /// <summary>Gets or sets COSEM special values for daylight-saving transitions and the last days of a month.</summary>
        [DefaultValue(DateTimeExtraInfo.None)]
        public DateTimeExtraInfo Extra
        {
            get;
            set;
        }

        /// <summary>Gets or sets the COSEM weekday: 1 for Monday through 7 for Sunday, 0 to derive it from Value, or 255 for unspecified.</summary>
        [DefaultValue(-1)]
        public int DayOfWeek
        {
            get;
            set;
        }


        /// <summary>Gets or sets the meter clock status flags, including daylight-saving and validity indicators.</summary>
        [DefaultValue(ClockStatus.Ok)]
        public ClockStatus Status
        {
            get;
            set;
        }

        /// <summary>
        /// Formats the local date and time, preserving skipped fields as wildcards.
        /// </summary>
        /// <returns>Formatted date and time, or an empty string for an unset value.</returns>
        public string ToFormatString()
        {
            return ToFormatString(CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Formats the local date and time, preserving skipped fields as wildcards.
        /// </summary>
        /// <param name="culture">Culture used to parse or format the value.</param>
        /// <returns>Formatted date and time, or an empty string for an unset value.</returns>
        public string ToFormatString(CultureInfo culture)
        {
            return ToFormatString(culture, true);
        }

        /// <summary>
        /// Formats the meter date and time, preserving skipped fields as wildcards.
        /// </summary>
        /// <returns>Formatted date and time, or an empty string for an unset value.</returns>
        public string ToFormatMeterString()
        {
            return ToFormatMeterString(CultureInfo.CurrentCulture);
        }

        /// <summary>
        /// Formats the meter date and time, preserving skipped fields as wildcards.
        /// </summary>
        /// <param name="culture">Culture used to parse or format the value.</param>
        /// <returns>Formatted date and time, or an empty string for an unset value.</returns>
        public string ToFormatMeterString(CultureInfo culture)
        {
            return ToFormatString(culture, false);
        }

        /// <summary>
        /// Formats the local or meter date and time, preserving skipped fields as wildcards.
        /// </summary>
        /// <param name="culture">Culture used to parse or format the value.</param>
        /// <param name="useLocalTime">Whether to format the value in the local time zone.</param>
        /// <returns>Formatted date and time, or an empty string for an unset value.</returns>
        public string ToFormatString(CultureInfo culture, bool useLocalTime)
        {
            if (Value.DateTime == DateTime.MinValue ||
                Value.DateTime == DateTime.MaxValue)
            {
                return "";
            }
            if (ScheduledDayOfWeek.HasValue)
            {
                var plain = new GXDateTime(this) { ScheduledDayOfWeek = null };
                string formatted = plain.ToFormatString(culture, useLocalTime);
                int space = formatted.IndexOf(' ');
                if (space != -1)
                {
                    string month = (Skip & DateTimeSkips.Month) != 0 ? "*" : Value.Month.ToString(culture);
                    string year = (Skip & DateTimeSkips.Year) != 0 ? "*" : Value.Year.ToString(culture);
                    string separator = culture.DateTimeFormat.DateSeparator;
                    return culture.DateTimeFormat.DayNames[ScheduledDayOfWeek.Value] + separator + month + separator + year + formatted.Substring(space);
                }
            }
            StringBuilder format = new StringBuilder();
            format.Append(GetDateTimeFormat(culture));
            Remove(format, culture);
            if (!useLocalTime && (Skip & DateTimeSkips.Deviation) == 0)
            {
                format.Append("zzz");
            }
            if ((Extra & DateTimeExtraInfo.DstBegin) != 0)
            {
                format.Replace("MMM", "BEGIN");
                format.Replace("MM", "BEGIN");
                format.Replace("M", "BEGIN");
            }
            else if ((Extra & DateTimeExtraInfo.DstEnd) != 0)
            {
                format.Replace("MMM", "END");
                format.Replace("MM", "END");
                format.Replace("M", "END");
            }
            else if ((Extra & DateTimeExtraInfo.LastDay) != 0)
            {
                format.Replace("dd", "LASTDAY");
                format.Replace("d", "LASTDAY");
            }
            else if ((Extra & DateTimeExtraInfo.LastDay2) != 0)
            {
                format.Replace("dd", "LASTDAY2");
                format.Replace("d", "LASTDAY2");
            }
            if ((Skip & DateTimeSkips.Year) != 0)
            {
                Replace(format, "yyyy");
                Replace(format, "yy");
                Remove(format, "zzz", null);
            }
            if ((Skip & DateTimeSkips.Month) != 0)
            {
                Replace(format, "MMM");
                Replace(format, "MM");
                Replace(format, "M");
                Remove(format, "zzz", null);
            }
            if ((Skip & DateTimeSkips.Day) != 0)
            {
                Replace(format, "dd");
                Replace(format, "d");
                Remove(format, "zzz", null);
            }
            if ((Skip & DateTimeSkips.Hour) != 0)
            {
                Replace(format, "HH");
                Replace(format, "H");
                Replace(format, "hh");
                Replace(format, "h");
                Remove(format, "tt", null);
                Remove(format, "zzz", null);
            }
            if ((Skip & DateTimeSkips.Ms) != 0 || Value.LocalDateTime.Millisecond == 0)
            {
                Replace(format, ".fff");
            }
            else if (format.ToString().IndexOf(".fff") == -1)
            {
                format.Replace("ss", "ss.fff");
            }
            if ((Skip & DateTimeSkips.Second) != 0)
            {
                Replace(format, "ss");
            }
            else if (format.ToString().IndexOf("ss") == -1)
            {
#if !WINDOWS_UWP
                format.Replace("mm", "mm.ss");
#else
                    format.Replace("mm", "mm.ss");
#endif //!WINDOWS_UWP
            }
            if ((Skip & DateTimeSkips.Minute) != 0)
            {
                Replace(format, "mm");
                Replace(format, "m");
                Remove(format, "zzz", null);
            }
            if (useLocalTime)
            {
                return Value.LocalDateTime.ToString(format.ToString().Trim(), culture);
            }
            string ret = Value.ToString(format.ToString().Trim(), culture);
            if (Value.DateTime == Value.UtcDateTime && format.ToString().IndexOf("zzz", StringComparison.Ordinal) == -1)
            {
                ret = ret + "Z";
            }
            return ret;
        }

        /// <summary>
        /// Removes skipped date or time fields and their separators from a formatting pattern.
        /// </summary>
        /// <param name="value">The formatting pattern to modify.</param>
        /// <param name="tag">The field token to remove.</param>
        /// <param name="sep">An adjacent separator to remove with the token, or null.</param>
        private void Remove(StringBuilder value, String tag, string sep)
        {
            if (sep != null)
            {
                if (value.ToString().IndexOf(tag + sep) != -1)
                {
                    value.Replace(tag + sep, "");
                    return;
                }
                else if (value.ToString().IndexOf(sep + tag) != -1)
                {
                    value.Replace(sep + tag, "");
                    return;
                }
            }
            value.Replace(tag, "");
        }

        /// <summary>
        /// Replaces a date or time field in a formatting pattern with a skipped-field marker.
        /// </summary>
        /// <param name="value">The formatting pattern to modify.</param>
        /// <param name="tag">The field token to replace with an asterisk.</param>
        private void Replace(StringBuilder value, string tag)
        {
            value.Replace(tag, "*");
        }

        /// <summary>Removes time tokens for GXDate or date tokens for GXTime and updates the corresponding skipped-field flags.</summary>
        /// <param name="format">The formatting pattern to modify and trim.</param>
        /// <param name="culture">The culture supplying date and time separators on supported targets.</param>
        private void Remove(StringBuilder format, CultureInfo culture)
        {
#if !(NET5_0_OR_GREATER || NET48) || WINDOWS_UWP
            string timeSeparator = ":";
            string dateSeparator = "/";
#else
            string timeSeparator = culture.DateTimeFormat.TimeSeparator;
            string dateSeparator = culture.DateTimeFormat.DateSeparator;
#endif //!(NET5_0_OR_GREATER || NET48) || WINDOWS_UWP
            if (this is GXDate)
            {
                Remove(format, "HH", timeSeparator);
                Remove(format, "hh", timeSeparator);
                Remove(format, "H", timeSeparator);
                Remove(format, "h", timeSeparator);
                Remove(format, "mm", timeSeparator);
                Remove(format, "m", timeSeparator);
                Remove(format, "ss", timeSeparator);
                Remove(format, "tt", timeSeparator);
                Skip |= DateTimeSkips.Hour | DateTimeSkips.Minute | DateTimeSkips.Second | DateTimeSkips.Ms;
            }
            else if (this is GXTime)
            {
                Remove(format, "yyyy", dateSeparator);
                Remove(format, "yy", dateSeparator);
                Remove(format, "MM", dateSeparator);
                Remove(format, "M", dateSeparator);
                Remove(format, "dd", dateSeparator);
                Remove(format, "d", dateSeparator);
                Skip |= DateTimeSkips.Year | DateTimeSkips.Month | DateTimeSkips.Day | DateTimeSkips.DayOfWeek;
            }
            // Trim
            String tmp = format.ToString();
            format.Length = 0;
            format.Append(tmp.Trim());
        }

        /// <summary>Formats the local date and time using the current culture, omitting skipped fields.</summary>
        /// <returns>Date time as a string.</returns>
        public override string ToString()
        {
            return ToString(CultureInfo.CurrentCulture, true);
        }

        /// <summary>Formats the local date and time using the supplied culture, omitting skipped fields.</summary>
        /// <returns>Date time as a string.</returns>
        /// <param name="culture">Culture used to parse or format the value.</param>
        public string ToString(CultureInfo culture)
        {
            return ToString(culture, true);
        }

        /// <summary>Formats the stored meter date and time using the current culture, omitting skipped fields.</summary>
        /// <returns>Date time as a string.</returns>
        public string ToMeterString()
        {
            return ToString(CultureInfo.CurrentCulture, false);
        }

        /// <summary>Formats the stored meter date and time using the supplied culture, omitting skipped fields.</summary>
        /// <returns>Date time as a string.</returns>
        /// <param name="culture">Culture used to parse or format the value.</param>
        public string ToMeterString(CultureInfo culture)
        {
            return ToString(culture, false);
        }

        /// <summary>Formats the selected local or meter time while removing skipped fields and their separators.</summary>
        /// <param name="culture">The culture supplying the formatting patterns.</param>
        /// <param name="useLocalTime">True to use the local time zone; false to use the stored meter offset.</param>
        /// <returns>The formatted fields, or an empty string when no displayable fields remain.</returns>
        private string ToString(CultureInfo culture, bool useLocalTime)
        {
            StringBuilder format = new StringBuilder();
            if (Skip != DateTimeSkips.None)
            {
#if !(NET5_0_OR_GREATER || NET48) || WINDOWS_UWP
                string timeSeparator = ":";
                string dateSeparator = "/";
#else
                string timeSeparator = culture.DateTimeFormat.TimeSeparator;
                string dateSeparator = culture.DateTimeFormat.DateSeparator;
#endif //!(NET5_0_OR_GREATER || NET48) || WINDOWS_UWP

                format.Append(GetDateTimeFormat(culture));
                Remove(format, culture);
                if (!useLocalTime)
                {
                    format.Append("zzz");
                }
                if ((Skip & DateTimeSkips.Year) != 0)
                {
                    Remove(format, "yyyy", dateSeparator);
                    Remove(format, "yy", dateSeparator);
                    Remove(format, "zzz", null);
                }
                if ((Skip & DateTimeSkips.Month) != 0)
                {
                    Remove(format, "MM", dateSeparator);
                    Remove(format, "M", dateSeparator);
                    Remove(format, "zzz", null);
                }
                if ((Skip & DateTimeSkips.Day) != 0)
                {
                    Remove(format, "dd", dateSeparator);
                    Remove(format, "d", dateSeparator);
                    Remove(format, "zzz", null);
                }
                if ((Skip & DateTimeSkips.Hour) != 0)
                {
                    Remove(format, "HH", timeSeparator);
                    Remove(format, "H", timeSeparator);
                    Remove(format, "hh", timeSeparator);
                    Remove(format, "h", timeSeparator);
                    Remove(format, "tt", timeSeparator);
                    Remove(format, "zzz", null);
                }
                if ((Skip & DateTimeSkips.Ms) != 0)
                {
                    Remove(format, ".fff", timeSeparator);
                }
                else if (format.ToString().IndexOf(".fff") == -1)
                {
                    format.Replace("ss", "ss.fff");
                }
                if ((Skip & DateTimeSkips.Second) != 0)
                {
                    Remove(format, "ss", timeSeparator);
                }
                else if (format.ToString().IndexOf("ss") == -1)
                {
                    format.Replace("mm", "mm" + timeSeparator + "ss");
                }
                if ((Skip & DateTimeSkips.Minute) != 0)
                {
                    Remove(format, "mm", timeSeparator);
                    Remove(format, "m", timeSeparator);
                    Remove(format, "zzz", null);
                }
                string tmp = format.ToString().Trim();
                if (tmp == "")
                {
                    return "";
                }
                //FormatException is thrown if length of format is 1.
                if (tmp.IndexOf(dateSeparator) == -1 && tmp.IndexOf(timeSeparator) == -1)
                {
                    if ((Skip & DateTimeSkips.Year) == 0)
                    {
                        return Value.Year.ToString();
                    }
                    if ((Skip & DateTimeSkips.Month) == 0)
                    {
                        return Value.Month.ToString();
                    }
                    if ((Skip & DateTimeSkips.Day) == 0)
                    {
                        return Value.Day.ToString();
                    }
                    if ((Skip & DateTimeSkips.Hour) == 0)
                    {
                        return Value.Hour.ToString();
                    }
                    if ((Skip & DateTimeSkips.Minute) == 0)
                    {
                        return Value.Minute.ToString();
                    }
                    if ((Skip & DateTimeSkips.Second) == 0)
                    {
                        return Value.Second.ToString();
                    }
                    if ((Skip & DateTimeSkips.Ms) == 0)
                    {
                        return Value.Millisecond.ToString();
                    }
                }
                if (useLocalTime)
                {
                    return Value.LocalDateTime.ToString(tmp, culture);
                }
                string ret = Value.ToString(tmp, culture);
                if (Value.DateTime == Value.UtcDateTime && format.ToString().IndexOf("zzz", StringComparison.Ordinal) == -1)
                {
                    ret = ret.Substring(0, ret.Length - 6) + "Z";
                }
                return ret;
            }
            if (useLocalTime)
            {
                return Value.LocalDateTime.ToString(culture);
            }
            return Value.ToString(culture);
        }

        /// <summary>Computes the second adjustment used to align a schedule with its next specified time components.</summary>
        /// <param name="start">The current schedule reference date and time.</param>
        /// <param name="value">The schedule template whose skipped fields determine the repeating interval.</param>
        /// <returns>The second adjustment for the applicable skipped-field interval.</returns>
        private static int GetSeconds(DateTime start, GXDateTime value)
        {
            int ret = 0;
            if ((value.Skip & DateTimeSkips.Second) != 0)
            {
                return value.Value.Second;
            }
            else if ((value.Skip & DateTimeSkips.Minute) != 0)
            {
                ret = value.Value.Second;
                ret -= start.Second;
            }
            else if ((value.Skip & DateTimeSkips.Hour) != 0)
            {
                ret = (60 * value.Value.Minute) + value.Value.Second;
                ret -= (60 * start.Minute) + start.Second;
            }
            else if ((value.Skip & DateTimeSkips.Day) != 0)
            {
                ret = (60 * 60 * value.Value.Hour) + (60 * value.Value.Minute) + value.Value.Second;
                ret -= (60 * 60 * start.Hour) + (60 * start.Minute) + start.Second;
            }
            else if ((value.Skip & DateTimeSkips.Month) != 0)
            {
                ret = 1 * ((60 * 60 * value.Value.Hour) + (60 * value.Value.Minute) + value.Value.Second);
                ret -= 1 * ((60 * 60 * start.Hour) + (60 * start.Minute) + start.Second);
            }
            else if ((value.Skip & DateTimeSkips.Year) != 0)
            {
                DateTime tmp = value.Value.DateTime;
                tmp = tmp.AddYears(start.Year - tmp.Year);
                ret = (int)(tmp - start).TotalSeconds;
            }
            return ret;
        }


        /// <summary>Finds the next time matching the specified COSEM fields.</summary>
        /// <param name="currentTime">Lower bound of the search.</param>
        /// <param name="value">Schedule with skipped fields treated as wildcards.</param>
        /// <param name="includeCurrent">Whether the lower bound may match.</param>
        /// <returns>The first matching time.</returns>
        /// <exception cref="ArgumentOutOfRangeException">No future date matches the schedule.</exception>
        internal static DateTime GetNextScheduledDate(DateTime currentTime, GXDateTime value, bool includeCurrent)
        {
            DateTime date = currentTime.Date;
            if ((value.Skip & DateTimeSkips.Year) == 0 && date.Year < value.Value.Year)
            {
                date = new DateTime(value.Value.Year, 1, 1, 0, 0, 0, currentTime.Kind);
            }
            while (date <= DateTime.MaxValue.Date &&
                ((value.Skip & DateTimeSkips.Year) != 0 || date.Year <= value.Value.Year))
            {
                if (IsScheduledDate(date, value))
                {
                    for (int hour = 0; hour != 24; ++hour)
                    {
                        if ((value.Skip & DateTimeSkips.Hour) == 0 && hour != value.Value.Hour)
                        {
                            continue;
                        }
                        for (int minute = 0; minute != 60; ++minute)
                        {
                            if ((value.Skip & DateTimeSkips.Minute) == 0 && minute != value.Value.Minute)
                            {
                                continue;
                            }
                            for (int second = 0; second != 60; ++second)
                            {
                                if ((value.Skip & DateTimeSkips.Second) == 0 && second != value.Value.Second)
                                {
                                    continue;
                                }
                                DateTime candidate = new DateTime(date.Year, date.Month, date.Day, hour, minute, second,
                                    (value.Skip & DateTimeSkips.Ms) == 0 ? value.Value.Millisecond : 0, currentTime.Kind);
                                if (candidate > currentTime || (includeCurrent && candidate == currentTime))
                                {
                                    return candidate;
                                }
                            }
                        }
                    }
                }
                if (date == DateTime.MaxValue.Date)
                {
                    break;
                }
                date = date.AddDays(1);
            }
            throw new ArgumentOutOfRangeException(nameof(value), Properties.Resources.NoFutureScheduledDate);
        }

        /// <summary>Checks the calendar portion of a schedule.</summary>
        /// <param name="date">Candidate date.</param>
        /// <param name="value">Schedule to match.</param>
        /// <returns>True if the date satisfies the specified calendar fields.</returns>
        private static bool IsScheduledDate(DateTime date, GXDateTime value)
        {
            if ((value.Skip & DateTimeSkips.Year) == 0 && date.Year != value.Value.Year ||
                (value.Skip & DateTimeSkips.Month) == 0 && date.Month != value.Value.Month)
            {
                return false;
            }
            if ((value.Extra & DateTimeExtraInfo.LastDay) != 0 && date.Day != DateTime.DaysInMonth(date.Year, date.Month) ||
                (value.Extra & DateTimeExtraInfo.LastDay2) != 0 && date.Day != DateTime.DaysInMonth(date.Year, date.Month) - 1 ||
                (value.Extra & (DateTimeExtraInfo.LastDay | DateTimeExtraInfo.LastDay2)) == 0 &&
                (value.Skip & DateTimeSkips.Day) == 0 && date.Day != value.Value.Day)
            {
                return false;
            }
            if (value.ScheduledDayOfWeek.HasValue)
            {
                return (int)date.DayOfWeek == value.ScheduledDayOfWeek.Value;
            }
            return true;
        }

        /// <summary>Calculates scheduled dates from a COSEM template with skipped fields or a last-day-of-month marker.</summary>
        /// <param name="count">Maximum number of scheduled dates to return.</param>
        /// <returns>The requested sequence of calculated occurrences; an occurrence may equal the starting date.</returns>
        /// <param name="start">Starting date from which occurrences are calculated.</param>
        /// <param name="value">The schedule template specifying fixed and repeating date or time components.</param>
        public static DateTime[] GetNextScheduledDates(DateTime start, GXDateTime value, int count)
        {
            if (value.ScheduledDayOfWeek.HasValue)
            {
                var dates = new List<DateTime>();
                for (int i = 0; i < count; ++i)
                {
                    start = GetNextScheduledDate(start, value, i == 0);
                    dates.Add(start);
                }
                return dates.ToArray();
            }
            DateTime tmp;
            List<DateTime> list = new List<DateTime>();
            for (int pos = 0; pos != count; ++pos)
            {
                int seconds = GetSeconds(start, value);
                if ((value.Extra & DateTimeExtraInfo.LastDay) != 0)
                {
                    int y = 0;
                    int m = start.Month + pos;
                    if (m > 12)
                    {
                        y = m / 12;
                        m %= 12;
                    }
                    tmp = new DateTime(start.Year + y, m, DateTime.DaysInMonth(start.Year, m), value.Value.Hour, value.Value.Minute, value.Value.Second);
                    if ((value.Skip & DateTimeSkips.DayOfWeek) == 0)
                    {
                        int d = value.DayOfWeek;
                        if (value.DayOfWeek == 7)
                        {
                            d = 0;
                        }
                        tmp = tmp.AddDays(-((int)tmp.DayOfWeek - d));
                    }
                    list.Add(tmp);
                }
                else if ((value.Skip & DateTimeSkips.Second) != 0)
                {
                    start = start.AddSeconds(1);
                    list.Add(start);
                }
                else if ((value.Skip & DateTimeSkips.Minute) != 0)
                {
                    if (pos != 0 && seconds == 0)
                    {
                        start = start.AddMinutes(1);
                    }
                    else
                    {
                        if (seconds < 0)
                        {
                            start = start.AddMinutes(1);
                        }
                        start = start.AddSeconds(seconds);
                    }
                    list.Add(start);
                }
                else if ((value.Skip & DateTimeSkips.Hour) != 0)
                {
                    if (pos != 0 && seconds == 0)
                    {
                        start = start.AddHours(1);
                    }
                    else
                    {
                        if (seconds < 0)
                        {
                            start = start.AddHours(1);
                        }
                        start = start.AddSeconds(seconds);
                    }
                    list.Add(start);
                }
                else if ((value.Skip & DateTimeSkips.Day) != 0)
                {
                    if (pos != 0 && seconds == 0)
                    {
                        start = start.AddDays(1);
                    }
                    else
                    {
                        if (seconds < 0)
                        {
                            start = start.AddDays(1);
                        }
                        start = start.AddSeconds(seconds);
                    }
                    list.Add(start);
                }
                else if ((value.Skip & DateTimeSkips.Month) != 0)
                {
                    if (pos != 0 && seconds == 0)
                    {
                        start = start.AddMonths(1);
                    }
                    else
                    {
                        if (seconds < 0)
                        {
                            start = start.AddMonths(1);
                        }
                        start = start.AddSeconds(seconds);
                    }
                    list.Add(start);
                }
                else if ((value.Skip & DateTimeSkips.Year) != 0)
                {
                    if (pos != 0 && seconds == 0)
                    {
                        start = start.AddYears(1);
                    }
                    else
                    {
                        if (seconds < 0)
                        {
                            start = start.AddYears(1);
                        }
                        start = start.AddSeconds(seconds);
                    }
                    list.Add(start);
                }
                else
                {
                    start = start.Add(value - start);
                    list.Add(start);
                }
            }
            return list.ToArray();
        }

        /// <summary>Calculates a millisecond adjustment from a reference time to a COSEM date and time, accounting for skipped fields.</summary>
        /// <param name="start">Start date time.</param>
        /// <param name="to">The target template; skipped fields and last-day markers influence the adjustment.</param>
        /// <returns>The calculated signed adjustment in milliseconds.</returns>
        public static long GetDifference(DateTime start, GXDateTime to)
        {
            if (to.ScheduledDayOfWeek.HasValue)
            {
                return (long)(GetNextScheduledDate(start, to, true) - start).TotalMilliseconds;
            }
            long diff = 0;
            //Compare ms.
            if ((to.Skip & DateTimeSkips.Ms) == 0)
            {
                if (start.Millisecond < to.Value.Millisecond)
                {
                    diff = to.Value.Millisecond;
                }
                else
                {
                    diff = -to.Value.Millisecond;
                }
            }
            //Compare seconds.
            if ((to.Skip & DateTimeSkips.Second) == 0)
            {
                if (start.Second < to.Value.Second)
                {
                    diff += (to.Value.Second - start.Second) * 1000L;
                }
                else
                {
                    diff -= (start.Second - to.Value.Second) * 1000L;
                }
            }
            else if (diff < 0)
            {
                diff = 60000 + diff;
            }
            //Compare minutes.
            if ((to.Skip & DateTimeSkips.Minute) == 0)
            {
                if (start.Minute < to.Value.Minute)
                {
                    diff += (to.Value.Minute - start.Minute) * 60000L;
                }
                else
                {
                    diff -= (start.Minute - to.Value.Minute) * 60000L;
                }
            }
            else if (diff < 0)
            {
                diff += 60 * 60000;
            }
            //Compare hours.
            if ((to.Skip & DateTimeSkips.Hour) == 0)
            {
                if (start.Hour < to.Value.Hour)
                {
                    diff += (to.Value.Hour - start.Hour) * 60 * 60000L;
                }
                else
                {
                    diff -= (start.Hour - to.Value.Hour) * 60 * 60000L;
                }
            }
            else if (diff < 0)
            {
                diff += 60 * 60000;
            }
            //Compare days.          
            if ((to.Skip & DateTimeSkips.Day) == 0)
            {
                if (start.Day < to.Value.Day)
                {
                    diff += (to.Value.Day - start.Day) * 24 * 60 * 60000;
                }
                else if (start.Day != to.Value.Day)
                {
                    if ((to.Skip & DateTimeSkips.Month) == 0)
                    {
                        if ((to.Extra & DateTimeExtraInfo.LastDay) != 0)
                        {
                            diff += (DateTime.DaysInMonth(to.Value.Year, to.Value.Month) - start.Day) * 24 * 60 * 60000L;
                        }
                        else if ((to.Extra & DateTimeExtraInfo.LastDay2) != 0)
                        {
                            diff += (DateTime.DaysInMonth(to.Value.Year, to.Value.Month) - 1 - start.Day) * 24 * 60 * 60000L;
                        }
                        else
                        {
                            diff += (to.Value.Day - start.Day) * 24 * 60 * 60000L;
                        }
                    }
                    else
                    {
                        diff += ((DateTime.DaysInMonth(start.Year, start.Month) - start.Day + to.Value.Day) * 24 * 60 * 60000L);
                    }
                }
            }
            else if (diff < 0)
            {
                diff += 24 * 60 * 60000;
            }
            //Compare months.
            if ((to.Skip & DateTimeSkips.Month) == 0)
            {
                if (start.Month < to.Value.Month)
                {
                    for (int m = start.Month; m != to.Value.Month; ++m)
                    {
                        diff += DateTime.DaysInMonth(start.Year, m) * 24 * 60 * 60000L;
                    }
                }
                else
                {
                    for (int m = to.Value.Month; m != start.Month; ++m)
                    {
                        diff += -DateTime.DaysInMonth(start.Year, m) * 24 * 60 * 60000L;
                    }
                }
            }
            else if (diff < 0)
            {
                diff += DateTime.DaysInMonth(start.Year, start.Month) * 24 * 60 * 60000L;
            }
            //Compare years.
            if ((to.Skip & DateTimeSkips.Year) == 0)
            {
                int s = to.Value.Year;
                int e = start.Year;
                if (s > e)
                {
                    for (int y = e; y != s; ++y)
                    {
                        for (int m = 1; m <= 12; ++m)
                        {
                            diff += DateTime.DaysInMonth(y, m) * 24 * 60 * 60000L;
                        }
                    }
                }
                else
                {
                    for (int y = s; y != e; ++y)
                    {
                        for (int m = 1; m <= 12; ++m)
                        {
                            diff -= DateTime.DaysInMonth(y, m) * 24 * 60 * 60000L;
                        }
                    }
                }
            }
            else if (diff < 0)
            {
                int y = start.Year;
                if (y != to.Value.Year)
                {
                    for (int m = 1; m <= 12; ++m)
                    {
                        diff += DateTime.DaysInMonth(y, m) * 24 * 60 * 60000L;
                    }
                }
            }
            return diff;
        }

        /// <summary>Converts seconds since the Unix epoch to a COSEM date and time in the local time zone.</summary>
        /// <param name="unixTime">The number of seconds since 1970-01-01 00:00:00 UTC.</param>
        /// <returns>The corresponding local date and time, with milliseconds marked as skipped.</returns>
        public static GXDateTime FromUnixTime(long unixTime)
        {
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return new GXDateTime(epoch.AddSeconds(unixTime).ToLocalTime());
        }

        /// <summary>Converts milliseconds since the Unix epoch to a COSEM date and time in the local time zone.</summary>
        /// <param name="highResolution">The number of milliseconds since 1970-01-01 00:00:00 UTC.</param>
        /// <returns>The corresponding local value, with its millisecond component stored but marked as skipped.</returns>
        public static GXDateTime FromHighResolutionTime(UInt64 highResolution)
        {
            DateTime high = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return new GXDateTime(high.AddMilliseconds(highResolution).ToLocalTime());
        }

        /// <summary>Converts a DateTime to whole seconds since the Unix epoch.</summary>
        /// <param name="date">The date and time to convert to UTC; an unspecified kind is interpreted as local time.</param>
        /// <returns>Seconds since 1970-01-01 00:00:00 UTC, or 0 for DateTime.MinValue and 4294967295 for DateTime.MaxValue.</returns>
        public static long ToUnixTime(DateTime date)
        {
            if (date == DateTime.MinValue)
            {
                return 0;
            }
            if (date == DateTime.MaxValue)
            {
                return 0xFFFFFFFF;
            }
            DateTime epoch = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return (long)(date.ToUniversalTime() - epoch).TotalSeconds;
        }

        /// <summary>Converts the stored wall-clock components to Unix seconds using the local time zone.</summary>
        /// <param name="date">The COSEM date and time whose Value.DateTime is converted.</param>
        /// <returns>Whole seconds since the Unix epoch, using the same minimum and maximum sentinels as the DateTime overload.</returns>
        /// <remarks>The stored UTC offset and skipped-field flags are not used by this overload.</remarks>
        public static long ToUnixTime(GXDateTime date)
        {
            return ToUnixTime(date.Value.DateTime);
        }

        /// <summary>Converts a DateTime to milliseconds since the Unix epoch.</summary>
        /// <param name="date">The date and time to convert to UTC; an unspecified kind is interpreted as local time.</param>
        /// <returns>Milliseconds since 1970-01-01 00:00:00 UTC, or 0 for DateTime.MinValue and UInt64.MaxValue for DateTime.MaxValue.</returns>
        public static UInt64 ToHighResolutionTime(DateTime date)
        {
            if (date == DateTime.MinValue)
            {
                return 0;
            }
            if (date == DateTime.MaxValue)
            {
                return UInt64.MaxValue;
            }
            DateTime high = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);
            return (UInt64)(date.ToUniversalTime() - high).TotalMilliseconds;
        }

        /// <summary>Converts the stored wall-clock components to epoch milliseconds using the local time zone.</summary>
        /// <param name="date">The COSEM date and time whose Value.DateTime is converted.</param>
        /// <returns>Milliseconds since the Unix epoch, using the same minimum and maximum sentinels as the DateTime overload.</returns>
        /// <remarks>The stored UTC offset and skipped-field flags are not used by this overload.</remarks>
        public static UInt64 ToHighResolutionTime(GXDateTime date)
        {
            return ToHighResolutionTime(date.Value.DateTime);
        }


        /// <summary>Encodes the COSEM date or time payload as hexadecimal, excluding the DLMS type and length prefix.</summary>
        /// <param name="addSpace">Whether to separate the encoded bytes with spaces.</param>
        /// <param name="useMeterTimeZone">Whether to use the UTC-to-normal-time deviation convention when encoding the stored offset.</param>
        /// <returns>Hexadecimal encoding of the DLMS date and time.</returns>
        public string ToHex(bool addSpace, bool useMeterTimeZone)
        {
            GXByteBuffer buff = new GXByteBuffer();
            GXDLMSSettings settings = new GXDLMSSettings() { UseUtc2NormalTime = useMeterTimeZone };
            GXCommon.SetData(settings, buff, DataType.OctetString, this);
            //Dont add data type or length.
            return buff.ToHex(addSpace, 2);
        }

        #region IConvertible Members

        /// <summary>Reports this DLMS date and time as a string-convertible value.</summary>
        /// <returns><see cref="TypeCode.String"/>.</returns>
        TypeCode IConvertible.GetTypeCode()
        {
            return TypeCode.String;
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        bool IConvertible.ToBoolean(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        byte IConvertible.ToByte(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        char IConvertible.ToChar(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>Converts the stored instant to a DateTime in the local time zone.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The local date and time represented by <see cref="Value"/>.</returns>
        DateTime IConvertible.ToDateTime(IFormatProvider provider)
        {
            return Value.LocalDateTime;
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        decimal IConvertible.ToDecimal(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        double IConvertible.ToDouble(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        short IConvertible.ToInt16(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>Converts the stored wall-clock components to Unix seconds and casts to the requested integer type.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The Unix-time conversion of <c>Value.DateTime</c>, interpreted using the local time zone.</returns>
        /// <remarks>The stored UTC offset and skipped-field flags are not used by this conversion.</remarks>
        int IConvertible.ToInt32(IFormatProvider provider)
        {
            return (int)GXDateTime.ToUnixTime(this.Value.DateTime);
        }

        /// <summary>Converts the stored wall-clock components to Unix seconds and casts to the requested integer type.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The Unix-time conversion of <c>Value.DateTime</c>, interpreted using the local time zone.</returns>
        /// <remarks>The stored UTC offset and skipped-field flags are not used by this conversion.</remarks>
        long IConvertible.ToInt64(IFormatProvider provider)
        {
            return (long)GXDateTime.ToUnixTime(this.Value.DateTime);
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        sbyte IConvertible.ToSByte(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        float IConvertible.ToSingle(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>Formats the local date and time using the current culture and omitting skipped fields.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The same text returned by <see cref="ToString()"/>.</returns>
        string IConvertible.ToString(IFormatProvider provider)
        {
            return ToString();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="conversionType">The requested target type; this argument is not used.</param>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        object IConvertible.ToType(Type conversionType, IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>This conversion is not implemented for this DLMS value.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>No value is returned because this method always throws.</returns>
        /// <exception cref="NotImplementedException">This conversion is not implemented.</exception>
        ushort IConvertible.ToUInt16(IFormatProvider provider)
        {
            throw new NotImplementedException();
        }

        /// <summary>Converts the stored wall-clock components to Unix seconds and casts to the requested integer type.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The Unix-time conversion of <c>Value.DateTime</c>, interpreted using the local time zone.</returns>
        /// <remarks>The stored UTC offset and skipped-field flags are not used by this conversion.</remarks>
        uint IConvertible.ToUInt32(IFormatProvider provider)
        {
            return (uint)GXDateTime.ToUnixTime(this.Value.DateTime);
        }

        /// <summary>Converts the stored wall-clock components to Unix seconds and casts to the requested integer type.</summary>
        /// <param name="provider">The format provider; this argument is not used.</param>
        /// <returns>The Unix-time conversion of <c>Value.DateTime</c>, interpreted using the local time zone.</returns>
        /// <remarks>The stored UTC offset and skipped-field flags are not used by this conversion.</remarks>
        ulong IConvertible.ToUInt64(IFormatProvider provider)
        {
            return (ulong)GXDateTime.ToUnixTime(this.Value.DateTime);
        }

        #endregion

        /// <summary>Compares the non-skipped local date and time components, from year through second.</summary>
        /// <param name="value">The date and time whose components to compare.</param>
        /// <returns>Zero if the compared fields match, -1 if this value is earlier, or 1 if it is later.</returns>
        public int Compare(DateTime value)
        {
            int ret = 0;
            DateTime localValue = Value.LocalDateTime;
            if ((Skip & Gurux.DLMS.Enums.DateTimeSkips.Year) == 0 &&
                localValue.Year != value.Year)
            {
                ret = localValue.Year < value.Year ? -1 : 1;
            }
            else if ((Skip & Gurux.DLMS.Enums.DateTimeSkips.Month) == 0 &&
                localValue.Month != value.Month)
            {
                ret = localValue.Month < value.Month ? -1 : 1;
            }
            else if ((Skip & Gurux.DLMS.Enums.DateTimeSkips.Day) == 0 &&
                localValue.Day != value.Day)
            {
                ret = localValue.Day < value.Day ? -1 : 1;
            }
            else if ((Skip & Gurux.DLMS.Enums.DateTimeSkips.Hour) == 0 &&
                localValue.Hour != value.Hour)
            {
                ret = localValue.Hour < value.Hour ? -1 : 1;
            }
            else if ((Skip & Gurux.DLMS.Enums.DateTimeSkips.Minute) == 0 &&
                localValue.Minute != value.Minute)
            {
                ret = localValue.Minute < value.Minute ? -1 : 1;
            }
            else if ((Skip & Gurux.DLMS.Enums.DateTimeSkips.Second) == 0 &&
                localValue.Second != value.Second)
            {
                ret = localValue.Second < value.Second ? -1 : 1;
            }
            return ret;
        }
    }
}

