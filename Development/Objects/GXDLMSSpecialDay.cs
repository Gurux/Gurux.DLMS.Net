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

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Associates a calendar date with the day profile that overrides the normal schedule.
    /// </summary>
    public class GXDLMSSpecialDay
    {
        /// <summary>
        /// Gets or sets the entry index in the special-days table.
        /// </summary>
        public UInt16 Index
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the date on which the special day applies.
        /// </summary>
        public GXDate Date
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the day-profile identifier used on the special date.
        /// </summary>
        public byte DayId
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return Index.ToString() + " " + Date.ToString() + " " + DayId.ToString();
        }
    }
}
