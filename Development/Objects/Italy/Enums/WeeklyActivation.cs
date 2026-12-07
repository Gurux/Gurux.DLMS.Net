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
    /// Identifies recurring holidays used by the Italian tariff plan.
    /// </summary>
    [Flags]
    public enum WeeklyActivation
    {
        /// <summary>
        /// 1st January of every year.
        /// </summary>
        January1,

        /// <summary>
        /// 6th January of every year.
        /// </summary>
        January6,

        /// <summary>
        /// Easter Monday of every year.
        /// </summary>
        EasterMonday,

        /// <summary>
        /// 25th April of every year
        /// </summary>
        April25,

        /// <summary>
        /// 1st May of every year.
        /// </summary>
        May1,

        /// <summary>
        /// 2nd June of every year.
        /// </summary>
        June2,

        /// <summary>
        /// 15th August of every year
        /// </summary>
        August15,

        /// <summary>
        /// 1st November of every year.
        /// </summary>
        November1,

        /// <summary>
        /// 8th December of every year
        /// </summary>
        December8,

        /// <summary>
        /// 25th December of every year.
        /// </summary>
        December25,

        /// <summary>
        ///  26th December of every year.
        /// </summary>
        December26
    }
}
