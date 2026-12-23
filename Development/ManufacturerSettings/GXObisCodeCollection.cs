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
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>
    /// Contains manufacturer-specific OBIS code definitions.
    /// </summary>
#if !WINDOWS_UWP
    [Serializable]
#endif
    public class GXObisCodeCollection : List<GXObisCode>
    {
        /// <summary>
        /// Finds an OBIS definition matching the object type and logical name, excluding the supplied definition.
        /// </summary>
        /// <param name="type">The required COSEM object type, or <see cref="ObjectType.None" /> to accept any type.</param>
        /// <param name="ln">The OBIS logical name to match after trimming surrounding whitespace.</param>
        /// <param name="skipItem">The definition to exclude from the search, or null to exclude none.</param>
        /// <returns>The first matching definition, or null when the name is empty or no match exists.</returns>
        public GXObisCode FindByLN(ObjectType type, string ln, GXObisCode skipItem)
        {
            if (!string.IsNullOrEmpty(ln))
            {
                ln = ln.Trim();
                foreach (GXObisCode it in this)
                {
                    if ((it.ObjectType == type || type == ObjectType.None) && it.LogicalName == ln && it != skipItem)
                    {
                        return it;
                    }
                }
            }
            return null;
        }
    }
}
