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
    /// Identifies the IPv4 header option represented by an IP-options entry; the option data depends on this identifier.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum Ip4SetupIpOptionType
    {
        /// <summary>
        /// Carries IPv4 security, compartmentation, handling-restriction and transmission-control-code parameters as defined by RFC 791.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 130 (0x82).
        /// </remarks>
        Security = 0x82,

        /// <summary>
        /// Specifies route waypoints and records the route; intermediate gateways between waypoints are permitted.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 131 (0x83).
        /// </remarks>
        LooseSourceAndRecordRoute = 0x83,

        /// <summary>
        /// Specifies the route and records it; forwarding must follow the listed gateways without unlisted intermediate gateways.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 137 (0x89).
        /// </remarks>
        StrictSourceAndRecordRoute = 0x89,

        /// <summary>
        /// Requests recording of the gateways traversed by an IPv4 datagram.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 7 (0x07).
        /// </remarks>
        RecordRoute = 0x07,

        /// <summary>
        /// Requests timestamp recording as an IPv4 datagram traverses the route.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 68 (0x44).
        /// </remarks>
        InternetTimestamp = 0x44
    }
}