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

using System.Xml.Serialization;

namespace Gurux.DLMS.Objects.Italy
{
    /// <summary>
    /// Defines a seasonal tariff activation date and interval schedules for working days, Saturdays, and holidays.
    /// </summary>
    public class GXBandDescriptor
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXBandDescriptor" /> class.
        /// </summary>
        public GXBandDescriptor()
        {
            WorkingDayIntervals = new GXDLMSInterval[5];
            SaturdayIntervals = new GXDLMSInterval[5];
            HolidayIntervals = new GXDLMSInterval[5];
            for (int pos = 0; pos != 5; ++pos)
            {
                WorkingDayIntervals[pos] = new GXDLMSInterval();
                SaturdayIntervals[pos] = new GXDLMSInterval();
                HolidayIntervals[pos] = new GXDLMSInterval();
            }
        }

        /// <summary>
        /// Day of month when the season will become active.
        /// </summary>
        [XmlIgnore()]
        public byte DayOfMonth
        {
            get;
            set;
        }

        /// <summary>
        /// Month of the year when the season will become active.
        /// </summary>
        [XmlIgnore()]
        public byte Month
        {
            get;
            set;
        }

        /// <summary>
        /// Working day intervals.
        /// </summary>
        [XmlIgnore()]
        public GXDLMSInterval[] WorkingDayIntervals
        {
            get;
            set;
        }

        /// <summary>
        /// Saturday intervals.
        /// </summary>
        [XmlIgnore()]
        public GXDLMSInterval[] SaturdayIntervals
        {
            get;
            set;
        }

        /// <summary>
        /// Saturday intervals.
        /// </summary>
        [XmlIgnore()]
        public GXDLMSInterval[] HolidayIntervals
        {
            get;
            set;
        }
    }
}
