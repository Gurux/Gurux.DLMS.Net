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

namespace Gurux.DLMS.Objects.Italy.Enums
{
    /// <summary>
    /// Recurring holiday masks for the Italian tariff plan (UNI/TS 11291-11-2:2017, Table I.4).
    /// </summary>
    [Flags]
    public enum WeeklyActivation
    {
        /// <summary>
        /// No holidays enabled.
        /// </summary>
        None = 0,

        /// <summary>
        /// January 1.
        /// </summary>
        January1 = 1 << 0,

        /// <summary>
        /// January 6.
        /// </summary>
        January6 = 1 << 1,

        /// <summary>
        /// Easter Monday.
        /// </summary>
        EasterMonday = 1 << 2,

        /// <summary>
        /// April 25.
        /// </summary>
        April25 = 1 << 3,

        /// <summary>
        /// May 1.
        /// </summary>
        May1 = 1 << 4,

        /// <summary>
        /// June 2.
        /// </summary>
        June2 = 1 << 5,

        /// <summary>
        /// August 15.
        /// </summary>
        August15 = 1 << 6,

        /// <summary>
        /// November 1.
        /// </summary>
        November1 = 1 << 7,

        /// <summary>
        /// December 8.
        /// </summary>
        December8 = 1 << 8,

        /// <summary>
        /// December 25.
        /// </summary>
        December25 = 1 << 9,

        /// <summary>
        /// December 26.
        /// </summary>
        December26 = 1 << 10
    }
}
