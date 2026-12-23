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
using System.Globalization;

namespace Gurux.DLMS
{
    /// <summary>
    /// Represents a COSEM date, including skipped fields and COSEM special values.
    /// </summary>
    public class GXDate : GXDateTime
    {
        /// <summary>Initializes an unset COSEM date with all time-of-day fields marked as skipped.</summary>
        public GXDate()
            : base()
        {
            Skip = DateTimeSkips.Hour | DateTimeSkips.Minute | DateTimeSkips.Second | DateTimeSkips.Ms;
        }

        /// <summary>Initializes a COSEM date from a DateTime and marks all time-of-day fields as skipped.</summary>
        /// <param name="value">The date and time to wrap, using its local or UTC interpretation.</param>
        public GXDate(DateTime value)
            : base(value)
        {
            Skip = DateTimeSkips.Hour | DateTimeSkips.Minute | DateTimeSkips.Second | DateTimeSkips.Ms;
        }

        /// <summary>Copies a COSEM date and time while marking all time-of-day fields as skipped.</summary>
        /// <param name="value">The COSEM date and time whose value and skipped fields are copied.</param>
        public GXDate(GXDateTime value)
            : base(value)
        {
            Skip = value.Skip | DateTimeSkips.Hour | DateTimeSkips.Minute | DateTimeSkips.Second | DateTimeSkips.Ms;
            Extra = value.Extra;
        }

        /// <summary>Parses a COSEM date using the current culture, including wildcards and special month or day markers.</summary>
        /// <param name="date">Date string.</param>
        public GXDate(string date)
            : this(date, CultureInfo.CurrentCulture)
        {
        }

        /// <summary>Parses a COSEM date using the supplied culture, including wildcards and special month or day markers.</summary>
        /// <param name="date">Date string.</param>
        /// <param name="culture">Culture used to parse or format the value.</param>
        public GXDate(string date, CultureInfo culture)
            : base(date, culture)
        {
        }

        /// <summary>Initializes a COSEM date from year, month, and day components, leaving time-of-day fields unspecified.</summary>
        /// <param name="year">The year, or -1 or 65535 to leave it unspecified.</param>
        /// <param name="month">The month (1 to 12), -1 for unspecified, 254 for daylight-saving start, or 253 for daylight-saving end.</param>
        /// <param name="day">The day of the month, -1 for unspecified, 254 for the last day, or 253 for the second-last day.</param>
        public GXDate(int year, int month, int day)
            : base(year, month, day, -1, -1, -1, -1)
        {
        }
    }
}
