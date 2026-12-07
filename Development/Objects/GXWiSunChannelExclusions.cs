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

    /// <summary>Describes permanent regional channel exclusions with a channel count and bit mask.</summary>
    public class GXWiSunChannelExclusions
    {

        /// <summary>Gets or sets the total number of PHY channels represented by the regulatory exclusion mask.</summary>
        public ushort NumberOfChannels { get; set; }

        /// <summary>Gets or sets the mask of channels that must not be used, where the first bit represents channel zero.</summary>
        public GXBitString ExcludedChannels { get; set; } = new GXBitString("");

        /// <summary>Builds the typed AXDR structure in normative field order.</summary>
        /// <returns>The structure fields and their DLMS data types.</returns>
        internal GXStructure ToStructure()
        {
            return [NumberOfChannels, ExcludedChannels];
        }

        /// <summary>Decodes the normative structure into typed fields.</summary>
        /// <param name="value">The decoded AXDR structure.</param>
        /// <returns>The populated structure model.</returns>
        internal static GXWiSunChannelExclusions FromStructure(object value)
        {
            IList<object> fields = GXLpwanCodec.Fields(value, 2);
            return new GXWiSunChannelExclusions
            {
                NumberOfChannels = Convert.ToUInt16(fields[0]),
                ExcludedChannels = GXLpwanCodec.BitString(fields[1])
            };
        }
    }
}
