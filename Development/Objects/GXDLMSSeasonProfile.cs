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

using Gurux.DLMS.Internal;
using System.Text;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Associates a season start time with a calendar week profile.
    /// </summary>
    public class GXDLMSSeasonProfile
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSeasonProfile" /> class.
        /// </summary>
        public GXDLMSSeasonProfile()
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSeasonProfile" /> class.
        /// </summary>
        /// <param name="name">The season-profile name; string values are encoded as ASCII.</param>
        /// <param name="start">The date and time at which the season starts.</param>
        /// <param name="weekName">The name of the week profile used for the season.</param>
        public GXDLMSSeasonProfile(string name, GXDateTime start, string weekName)
        {
            if (name != null)
            {
                Name = ASCIIEncoding.ASCII.GetBytes(name);
            }
            Start = start;
            if (weekName != null)
            {
                WeekName = ASCIIEncoding.ASCII.GetBytes(weekName);
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSeasonProfile" /> class.
        /// </summary>
        /// <param name="name">The season-profile name; string values are encoded as ASCII.</param>
        /// <param name="start">The date and time at which the season starts.</param>
        /// <param name="weekProfile">The week profile whose name is assigned to the season.</param>
        public GXDLMSSeasonProfile(string name, GXDateTime start, GXDLMSWeekProfile weekProfile)
        {
            if (name != null)
            {
                Name = ASCIIEncoding.ASCII.GetBytes(name);
            }
            Start = start;
            if (weekProfile != null)
            {
                WeekName = weekProfile.Name;
            }
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSeasonProfile" /> class.
        /// </summary>
        /// <param name="name">The season-profile name; string values are encoded as ASCII.</param>
        /// <param name="start">The date and time at which the season starts.</param>
        /// <param name="weekName">The name of the week profile used for the season.</param>
        public GXDLMSSeasonProfile(byte[] name, GXDateTime start, byte[] weekName)
        {
            Name = name;
            Start = start;
            WeekName = weekName;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSeasonProfile" /> class.
        /// </summary>
        /// <param name="name">The season-profile name; string values are encoded as ASCII.</param>
        /// <param name="start">The date and time at which the season starts.</param>
        /// <param name="weekProfile">The week profile whose name is assigned to the season.</param>
        public GXDLMSSeasonProfile(byte[] name, GXDateTime start, GXDLMSWeekProfile weekProfile)
        {
            Name = name;
            Start = start;
            WeekName = weekProfile.Name;
        }


        /// <summary>
        /// Name of season profile.
        /// </summary>
        /// <remarks>
        /// Some manufacturers are using non ASCII names.
        /// </remarks>
        public byte[] Name
        {
            get;
            set;
        }

        /// <summary>
        /// Season Profile start time.
        /// </summary>
        public GXDateTime Start
        {
            get;
            set;
        }

        /// <summary>
        /// Week name of season profile.
        /// </summary>
        /// <remarks>
        /// Some manufacturers are using non ASCII names.
        /// </remarks>
        public byte[] WeekName
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            if (GXByteBuffer.IsAsciiString(Name))
            {
                sb.Append(ASCIIEncoding.ASCII.GetString(Name));
            }
            else
            {
                sb.Append(GXDLMSTranslator.ToHex(Name));
            }
            sb.Append(' ');
            sb.Append(Start.ToFormatString());
            sb.Append(' ');
            if (GXByteBuffer.IsAsciiString(WeekName))
            {
                sb.Append(ASCIIEncoding.ASCII.GetString(WeekName));
            }
            else
            {
                sb.Append(GXDLMSTranslator.ToHex(WeekName));
            }
            return sb.ToString();
        }

    }
}
