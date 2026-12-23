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
    /// Identifies the compression protocol carried by the PPP IPCP compression option.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum PppSetupIPCompressionProtocol
    {
        /// <summary>
        /// Does not use IP compression.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        None = 0,

        /// <summary>
        /// Uses Van Jacobson TCP/IP header compression.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 45 (0x2D).
        /// </remarks>
        VanJacobson = 0x002d,

        /// <summary>
        /// Uses IP header compression as specified by RFC 2507 and RFC 3544.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 97 (0x61).
        /// </remarks>
        IPHeaderCompression = 0x0061,

        /// <summary>
        /// Uses robust header compression as specified by RFC 3241.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        RobustHeaderCompression = 0x0003
    }
}
