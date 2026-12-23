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

    /// <summary>Defines how SCHC matches, compresses and reconstructs one IPv6, UDP or DLMS wrapper header field.</summary>
    public class GXSchcFieldDescriptor
    {

        /// <summary>Gets or sets the IPv6, UDP or DLMS wrapper header field described by this rule entry.</summary>
        public SchcFieldId FieldId { get; set; }

        /// <summary>Gets or sets the header field length in bits.</summary>
        public byte FieldLength { get; set; }

        /// <summary>Gets or sets the occurrence position of the header field in the packet.</summary>
        public byte FieldPosition { get; set; }

        /// <summary>Gets or sets whether the descriptor applies to uplink, downlink or both directions.</summary>
        public SchcDirection DirectionIndicator { get; set; }

        /// <summary>Gets or sets the comparison target, preserving its DLMS simple or complex CHOICE type.</summary>
        public object TargetValue { get; set; }

        /// <summary>Gets or sets how the packet field is compared with the configured target.</summary>
        public SchcMatchingOperator MatchingOperator { get; set; }

        /// <summary>Gets or sets how the field is elided, transmitted or reconstructed by SCHC.</summary>
        public SchcCompressionAction CompressionDecompressionAction { get; set; }

        /// <summary>Builds the typed AXDR structure in normative field order.</summary>
        /// <returns>The structure fields and their DLMS data types.</returns>
        internal GXStructure ToStructure()
        {
            return [new GXEnum((byte)FieldId), FieldLength, FieldPosition, new GXEnum((byte)DirectionIndicator), TargetValue, new GXEnum((byte)MatchingOperator), new GXEnum((byte)CompressionDecompressionAction)];
        }

        /// <summary>Decodes the normative structure into typed fields.</summary>
        /// <param name="value">The decoded AXDR structure.</param>
        /// <returns>The populated structure model.</returns>
        internal static GXSchcFieldDescriptor FromStructure(object value)
        {
            IList<object> fields = GXLpwanCodec.Fields(value, 7);
            return new GXSchcFieldDescriptor
            {
                FieldId = (SchcFieldId)Convert.ToByte(fields[0]),
                FieldLength = Convert.ToByte(fields[1]),
                FieldPosition = Convert.ToByte(fields[2]),
                DirectionIndicator = (SchcDirection)Convert.ToByte(fields[3]),
                TargetValue = fields[4],
                MatchingOperator = (SchcMatchingOperator)Convert.ToByte(fields[5]),
                CompressionDecompressionAction = (SchcCompressionAction)Convert.ToByte(fields[6])
            };
        }
    }
}
