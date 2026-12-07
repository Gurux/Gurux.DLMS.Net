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
using System.Text;

namespace Gurux.DLMS
{
    /// <summary>
    /// Represents a DLMS array while preserving its distinction from a DLMS structure.
    /// </summary>
    /// <remarks>
    /// Retains the DLMS array type when a collection is decoded or encoded again.
    /// </remarks>
    public class GXArray : List<object>
    {
        /// <summary>
        /// Returns the array elements as a comma-separated string enclosed in braces.
        /// </summary>
        /// <returns>The formatted elements enclosed in braces.</returns>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            foreach (object it in this)
            {
                if (sb.Length != 1)
                {
                    sb.Append(", ");
                }
                sb.Append(Convert.ToString(it));
            }
            sb.Append("}");
            return sb.ToString();
        }
    }
}
