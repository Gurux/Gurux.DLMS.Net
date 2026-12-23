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

    /// <summary>Identifies the IP SSAS header compression algorithm.</summary>
    public enum HsplcIpHeaderCompression : byte
    {

        /// <summary>Uncompressed IPv4 packet.</summary>
        Ipv4 = 0,

        /// <summary>Uncompressed IPv6 packet.</summary>
        Ipv6 = 1,

        /// <summary>Van Jacobson compression according to RFC 1144.</summary>
        VanJacobson = 2,

        /// <summary>IP header compression according to RFC 2508.</summary>
        IpHeader = 3,

        /// <summary>Robust header compression according to RFC 3095.</summary>
        Rohc = 4,
    }
}
