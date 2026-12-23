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

using Gurux.DLMS.Enums;

using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>Specifies a SCHC target CHOICE whose wire type cannot be inferred from its CLR value.</summary>
    /// <remarks>Use this wrapper for UTF-8 strings, BCD values and compact arrays. Other target values can use their native CLR or Gurux types directly.</remarks>
    public class GXSchcTargetValue
    {

        /// <summary>Gets or sets the explicit DLMS CHOICE alternative used to encode the target.</summary>
        public DataType Type { get; set; }

        /// <summary>Gets or sets the target content; compact arrays contain their complete encoded AXDR bytes including the type tag.</summary>
        public object Value { get; set; }
    }
}
