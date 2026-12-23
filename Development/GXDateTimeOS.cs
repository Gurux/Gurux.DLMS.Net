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
using System.Globalization;

namespace Gurux.DLMS
{
    /// <summary>
    /// Represents a COSEM date and time that is encoded as an octet string.
    /// </summary>
    /// <remarks>
    /// Use this type to request octet-string encoding of a COSEM date and time.
    /// </remarks>
    public class GXDateTimeOS : GXDateTime
    {
        /// <summary>Initializes an unset COSEM date and time for octet-string encoding.</summary>
        public GXDateTimeOS() : base(DateTime.MinValue, null)
        {

        }

        /// <summary>Initializes an octet-string date and time from the source value converted to the local time zone.</summary>
        /// <param name="value">The source value, or null for an unset value; its skipped fields, extra information, original offset, and status are not copied directly.</param>
        public GXDateTimeOS(GXDateTime value) : base(value, null)
        {
        }

        /// <summary>Initializes an octet-string date and time from a DateTime, marking milliseconds as skipped.</summary>
        /// <param name="value">The date and time to wrap, using its local or UTC interpretation.</param>
        public GXDateTimeOS(DateTime value) : base(value, null)
        {
        }

        /// <summary>Initializes an octet-string date and time using the supplied time zone or the DateTime local or UTC interpretation.</summary>
        /// <param name="value">The date and time to wrap, using its local or UTC interpretation.</param>
        /// <param name="timeZone">Time zone associated with the date and time.</param>
        public GXDateTimeOS(DateTime value, TimeZoneInfo timeZone) : base(value, timeZone)
        {
        }

        /// <summary>Parses an octet-string date and time using the current culture, allowing skipped fields and COSEM special markers.</summary>
        /// <param name="value">The text to parse as a COSEM date or time.</param>
        public GXDateTimeOS(string value)
            : base(value, CultureInfo.CurrentCulture)
        {
        }
    }
}
