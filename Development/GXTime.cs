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
using Gurux.DLMS.Enums;
using System.Globalization;

namespace Gurux.DLMS
{
    /// <summary>
    /// Represents a COSEM time, including fields omitted from the encoded value.
    /// </summary>
    public class GXTime : GXDateTime
    {
        /// <summary>Initializes an unset COSEM time with year, month, day, and weekday marked as skipped.</summary>
        public GXTime()
            : base()
        {
            Skip = DateTimeSkips.Year | DateTimeSkips.Month | DateTimeSkips.Day | DateTimeSkips.DayOfWeek;
        }

        /// <summary>Initializes a COSEM time from a DateTime while marking all calendar fields as skipped.</summary>
        /// <param name="value">The date and time to wrap, using its local or UTC interpretation.</param>
        public GXTime(DateTime value)
            : base(value)
        {
            Skip = DateTimeSkips.Year | DateTimeSkips.Month | DateTimeSkips.Day | DateTimeSkips.DayOfWeek;
        }

        /// <summary>Copies a COSEM date and time while marking all calendar fields as skipped.</summary>
        /// <param name="value">The COSEM date and time whose value and skipped fields are copied.</param>
        public GXTime(GXDateTime value)
            : base(value)
        {
            Skip = value.Skip | DateTimeSkips.Year | DateTimeSkips.Month | DateTimeSkips.Day | DateTimeSkips.DayOfWeek;
            Extra = value.Extra;
        }


        /// <summary>Initializes time-of-day components while leaving the calendar date unspecified.</summary>
        /// <param name="hour">The hour component, or -1 to leave it unspecified.</param>
        /// <param name="minute">The minute component, or -1 to leave it unspecified.</param>
        /// <param name="second">The second component, or -1 to leave it unspecified.</param>
        /// <param name="millisecond">The fractional-second component in milliseconds, or -1 to leave it unspecified.</param>
        public GXTime(int hour, int minute, int second, int millisecond)
            : base(-1, -1, -1, hour, minute, second, millisecond)
        {
            Skip |= DateTimeSkips.DayOfWeek;
        }

        /// <summary>Parses a COSEM time using the current culture, allowing asterisks for unspecified fields.</summary>
        /// <param name="time">Time string to parse.</param>
        public GXTime(string time)
            : this(time, CultureInfo.CurrentCulture)
        {
        }

        /// <summary>Parses a COSEM time using the supplied culture, allowing asterisks for unspecified fields.</summary>
        /// <param name="time">Time string to parse.</param>
        /// <param name="culture">Culture used to parse or format the value.</param>
        public GXTime(string time, CultureInfo culture)
            : base(time, culture)
        {
        }
    }
}
