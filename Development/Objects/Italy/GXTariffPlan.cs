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

using Gurux.DLMS.Objects.Italy.Enums;
using System;
using System.Xml.Serialization;

namespace Gurux.DLMS.Objects.Italy
{

    /// <summary>
    /// Contains the default tariff band, seasonal schedules, weekly activation, and special days of an Italian tariff plan.
    /// </summary>
    public class GXTariffPlan
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="GXTariffPlan" /> class.
        /// </summary>
        public GXTariffPlan()
        {
            WinterSeason = new GXBandDescriptor();
            SummerSeason = new GXBandDescriptor();
            WeeklyActivation = WeeklyActivation.None;
        }

        /// <summary>Preserves an empty bit string when serializing an inactive weekly schedule.</summary>
        internal bool EmptyWeeklyActivation { get; set; }

        /// <summary>
        /// Default tariff band.
        /// </summary>
        [XmlIgnore()]
        public byte DefaultTariffBand
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the tariff intervals and activation date for the winter season.
        /// </summary>
        [XmlIgnore()]
        public GXBandDescriptor WinterSeason
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the tariff intervals and activation date for the summer season.
        /// </summary>
        [XmlIgnore()]
        public GXBandDescriptor SummerSeason
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the recurring holidays enabled for this tariff plan.
        /// </summary>
        /// <remarks>
        /// Combine flags with the bitwise OR operator (<c>|</c>) to enable multiple holidays.
        /// The default value, <see cref="Enums.WeeklyActivation.None"/>, disables all recurring holidays.
        /// The flags are encoded as a 16-bit mask according to UNI/TS 11291-11-2:2017, Table I.4.
        /// </remarks>
        [XmlIgnore()]
        public WeeklyActivation WeeklyActivation
        {
            get;
            set;
        }

        /// <summary>
        /// Special days.
        /// </summary>
        [XmlIgnore()]
        public UInt16[] SpecialDays
        {
            get;
            set;
        }
    }

}
