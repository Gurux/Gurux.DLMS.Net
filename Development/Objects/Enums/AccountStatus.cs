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
    /// <summary>
    /// Reports the account lifecycle independently of its payment mode and available credit.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum AccountStatus : byte
    {
        /// <summary>
        /// The account has been created but has not been activated.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        NewInactiveAccount = 1,

        /// <summary>
        /// The account has been activated and is in its active lifecycle state.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        AccountActive = 2,

        /// <summary>
        /// The account has been closed.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        AccountClosed = 3
    }
}
