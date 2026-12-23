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

    /// <summary>Identifies the IPv6, UDP or DLMS wrapper header field used in a SCHC descriptor.</summary>
    public enum SchcFieldId
    {

        /// <summary>Matches the IPv6 version field.</summary>
        Ipv6Version = 0,

        /// <summary>Matches the IPv6 differentiated-services field.</summary>
        Ipv6DiffServ = 1,

        /// <summary>Matches the IPv6 flow label.</summary>
        Ipv6FlowLabel = 2,

        /// <summary>Matches the IPv6 payload length.</summary>
        Ipv6Length = 3,

        /// <summary>Matches the IPv6 next-header identifier.</summary>
        Ipv6NextHeader = 4,

        /// <summary>Matches the IPv6 hop limit.</summary>
        Ipv6HopLimit = 5,

        /// <summary>Matches the device IPv6 address prefix.</summary>
        Ipv6DevicePrefix = 6,

        /// <summary>Matches the device IPv6 interface identifier.</summary>
        Ipv6DeviceIid = 7,

        /// <summary>Matches the application IPv6 address prefix.</summary>
        Ipv6ApplicationPrefix = 8,

        /// <summary>Matches the application IPv6 interface identifier.</summary>
        Ipv6ApplicationIid = 9,

        /// <summary>Matches the device UDP port.</summary>
        UdpDevicePort = 10,

        /// <summary>Matches the application UDP port.</summary>
        UdpApplicationPort = 11,

        /// <summary>Matches the UDP datagram length.</summary>
        UdpLength = 12,

        /// <summary>Matches the UDP checksum.</summary>
        UdpChecksum = 13,

        /// <summary>Matches the DLMS wrapper version.</summary>
        WrapperVersion = 14,

        /// <summary>Matches the wrapper source service access point.</summary>
        WrapperSsap = 15,

        /// <summary>Matches the wrapper client service access point.</summary>
        WrapperCsap = 16,

        /// <summary>Matches the DLMS wrapper payload length.</summary>
        WrapperLength = 17
    }
}
