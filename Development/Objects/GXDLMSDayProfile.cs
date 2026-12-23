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
    /// Activity Calendar's Day profile is defined on the standard.
    /// </summary>
    public class GXDLMSDayProfile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDayProfile" /> class.
        /// </summary>
        public GXDLMSDayProfile()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDayProfile" /> class.
        /// </summary>
        /// <param name="dayId">The identifier referenced by week profiles and special-day entries.</param>
        /// <param name="schedules">The script actions and their execution times for this day profile.</param>
        public GXDLMSDayProfile(int dayId, GXDLMSDayProfileAction[] schedules)
        {
            DayId = dayId;
            DaySchedules = schedules;
        }

        /// <summary>
        /// User defined identifier, identifying the currentday_profile.
        /// </summary>
        public int DayId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the actions executed during this day profile.
        /// </summary>
        public GXDLMSDayProfileAction[] DaySchedules
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            string str = DayId.ToString();
            foreach (GXDLMSDayProfileAction it in DaySchedules)
            {
                str += " " + it.ToString();
            }
            return str;
        }
    }
}