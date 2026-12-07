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

using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>Identifies an inclusive contiguous range of channels excluded from hopping.</summary>
    public class GXWiSunChannelRange
    {

        /// <summary>Gets or sets the first channel included in an excluded range.</summary>
        public ushort StartChannelNumber { get; set; }

        /// <summary>Gets or sets the last channel included in an excluded range.</summary>
        public ushort EndChannelNumber { get; set; }

        /// <summary>Builds the typed AXDR structure in normative field order.</summary>
        /// <returns>The structure fields and their DLMS data types.</returns>
        internal GXStructure ToStructure()
        {
            return [StartChannelNumber, EndChannelNumber];
        }

        /// <summary>Decodes the normative structure into typed fields.</summary>
        /// <param name="value">The decoded AXDR structure.</param>
        /// <returns>The populated structure model.</returns>
        internal static GXWiSunChannelRange FromStructure(object value)
        {
            IList<object> fields = GXLpwanCodec.Fields(value, 2);
            return new GXWiSunChannelRange
            {
                StartChannelNumber = Convert.ToUInt16(fields[0]),
                EndChannelNumber = Convert.ToUInt16(fields[1])
            };
        }
    }
}
