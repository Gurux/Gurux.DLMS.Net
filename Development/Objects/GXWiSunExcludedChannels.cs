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

    /// <summary>Represents the mutually exclusive null, channel-range, and bit-mask exclusion choices.</summary>
    public class GXWiSunExcludedChannels
    {

        /// <summary>Gets or sets the individual excluded-channel mask; null selects the ranges or null-data alternative.</summary>
        public GXBitString Mask { get; set; }

        /// <summary>Gets or sets the excluded channel ranges; null selects null-data when no mask is supplied.</summary>
        public List<GXWiSunChannelRange> Ranges { get; set; }

        /// <summary>Converts this choice to its normative AXDR value.</summary>
        /// <returns>Null-data, bit-string, or the range-count and range-list structure.</returns>
        internal object ToValue()
        {
            if (Mask != null && Ranges != null)
            {
                throw new ArgumentException(Properties.Resources.CosemLpwanExclusiveChannels);
            }
            if (Mask != null)
            {
                return Mask;
            }
            if (Ranges == null)
            {
                return null;
            }
            if (Ranges.Count > 127)
            {
                throw new ArgumentException(Properties.Resources.CosemLpwanTooManyRanges);
            }
            return new GXStructure { (sbyte)Ranges.Count, GXLpwanCodec.Array(Ranges, item => item.ToStructure()) };
        }

        /// <summary>Decodes a null, bit-mask, or channel-range exclusion alternative.</summary>
        /// <param name="value">The decoded AXDR choice.</param>
        /// <returns>The exclusion choice with its wire alternative preserved.</returns>
        internal static GXWiSunExcludedChannels FromValue(object value)
        {
            GXWiSunExcludedChannels result = new();
            if (value is GXBitString || value is string)
            {
                result.Mask = GXLpwanCodec.BitString(value);
            }
            else if (value != null)
            {
                IList<object> fields = GXLpwanCodec.Fields(value, 2);
                result.Ranges = GXLpwanCodec.List(fields[1], item => GXWiSunChannelRange.FromStructure(item));
                if (Convert.ToSByte(fields[0]) != result.Ranges.Count)
                {
                    throw new ArgumentException(Properties.Resources.CosemLpwanInvalidStructure);
                }
            }
            return result;
        }
    }
}
