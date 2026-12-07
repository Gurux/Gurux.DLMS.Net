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

    /// <summary>Groups ordered SCHC field descriptors under a compression/decompression rule identifier.</summary>
    public class GXSchcCompressionRule
    {

        /// <summary>Gets or sets the rule identifier selecting this compression or fragmentation context.</summary>
        public byte RuleId { get; set; }

        /// <summary>Gets or sets the ordered header field matching and reconstruction descriptors.</summary>
        public List<GXSchcFieldDescriptor> FieldDescriptors { get; set; } = [];

        /// <summary>Builds the typed AXDR structure in normative field order.</summary>
        /// <returns>The structure fields and their DLMS data types.</returns>
        internal GXStructure ToStructure()
        {
            return [RuleId, GXLpwanCodec.Array(FieldDescriptors, item => item.ToStructure())];
        }

        /// <summary>Decodes the normative structure into typed fields.</summary>
        /// <param name="value">The decoded AXDR structure.</param>
        /// <returns>The populated structure model.</returns>
        internal static GXSchcCompressionRule FromStructure(object value)
        {
            IList<object> fields = GXLpwanCodec.Fields(value, 2);
            return new GXSchcCompressionRule
            {
                RuleId = Convert.ToByte(fields[0]),
                FieldDescriptors = GXLpwanCodec.List(fields[1], item => GXSchcFieldDescriptor.FromStructure(item))
            };
        }
    }
}
