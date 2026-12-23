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
    /// Identifies the kind of PPP IP Control Protocol option; its data field supplies the selected option parameters.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum PppSetupIPCPOptionType
    {
        /// <summary>
        /// The option data selects the IP compression protocol and its parameters.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        IPCompressionProtocol = 2,

        /// <summary>
        /// The option data specifies the preferred local IPv4 address.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        PrefLocalIP = 3,

        /// <summary>
        /// The option data specifies the preferred peer IPv4 address.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 20 (0x14).
        /// </remarks>
        PrefPeerIP = 20,

        /// <summary>
        /// Identifies the GAO IPCP option; interpret its data using the applicable PPP profile.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 21 (0x15).
        /// </remarks>
        GAO = 21,

        /// <summary>
        /// Identifies the USIP IPCP option; interpret its data using the applicable PPP profile.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 22 (0x16).
        /// </remarks>
        USIP = 22
    }
}
