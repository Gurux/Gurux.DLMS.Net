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

namespace Gurux.DLMS.Objects.Enums
{

    /// <summary>Selects how a SCHC descriptor compares an incoming header field with its target.</summary>
    public enum SchcMatchingOperator
    {

        /// <summary>Requires equality with the target value.</summary>
        Equal = 0,

        /// <summary>Ignores the field value when matching the rule.</summary>
        Ignore = 1,

        /// <summary>Compares the configured most-significant bits.</summary>
        MostSignificantBits = 2,

        /// <summary>Matches a value from the target mapping.</summary>
        MatchMapping = 3
    }
}
