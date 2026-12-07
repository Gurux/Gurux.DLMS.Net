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

using System.Text;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Maps the days of a calendar week to day-profile identifiers.
    /// </summary>
    public class GXDLMSWeekProfile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSWeekProfile" /> class.
        /// </summary>
        public GXDLMSWeekProfile()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSWeekProfile" /> class.
        /// </summary>
        /// <param name="name">The week-profile name; string values are encoded as ASCII.</param>
        /// <param name="monday">The day-profile identifier used on Monday.</param>
        /// <param name="tuesday">The day-profile identifier used on Tuesday.</param>
        /// <param name="wednesday">The day-profile identifier used on Wednesday.</param>
        /// <param name="thursday">The day-profile identifier used on Thursday.</param>
        /// <param name="friday">The day-profile identifier used on Friday.</param>
        /// <param name="saturday">The day-profile identifier used on Saturday.</param>
        /// <param name="sunday">The day-profile identifier used on Sunday.</param>
        public GXDLMSWeekProfile(string name, int monday, int tuesday,
            int wednesday, int thursday, int friday, int saturday, int sunday)
        {
            if (name != null)
            {
                Name = ASCIIEncoding.ASCII.GetBytes(name);
            }
            Monday = monday;
            Tuesday = tuesday;
            Wednesday = wednesday;
            Thursday = thursday;
            Friday = friday;
            Saturday = saturday;
            Sunday = sunday;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSWeekProfile" /> class.
        /// </summary>
        /// <param name="name">The week-profile name; string values are encoded as ASCII.</param>
        /// <param name="monday">The day-profile identifier used on Monday.</param>
        /// <param name="tuesday">The day-profile identifier used on Tuesday.</param>
        /// <param name="wednesday">The day-profile identifier used on Wednesday.</param>
        /// <param name="thursday">The day-profile identifier used on Thursday.</param>
        /// <param name="friday">The day-profile identifier used on Friday.</param>
        /// <param name="saturday">The day-profile identifier used on Saturday.</param>
        /// <param name="sunday">The day-profile identifier used on Sunday.</param>
        public GXDLMSWeekProfile(byte[] name, int monday, int tuesday,
            int wednesday, int thursday, int friday, int saturday, int sunday)
        {
            Name = name;
            Monday = monday;
            Tuesday = tuesday;
            Wednesday = wednesday;
            Thursday = thursday;
            Friday = friday;
            Saturday = saturday;
            Sunday = sunday;
        }

        /// <summary>
        /// Gets or sets the encoded week-profile name.
        /// </summary>
        public byte[] Name
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the day-profile identifier used on Monday.
        /// </summary>
        public int Monday
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the day-profile identifier used on Tuesday.
        /// </summary>
        public int Tuesday
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the day-profile identifier used on Wednesday.
        /// </summary>
        public int Wednesday
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the day-profile identifier used on Thursday.
        /// </summary>
        public int Thursday
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the day-profile identifier used on Friday.
        /// </summary>
        public int Friday
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the day-profile identifier used on Saturday.
        /// </summary>
        public int Saturday
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the day-profile identifier used on Sunday.
        /// </summary>
        public int Sunday
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return GXDLMSTranslator.ToHex(Name);
        }

    }
}
