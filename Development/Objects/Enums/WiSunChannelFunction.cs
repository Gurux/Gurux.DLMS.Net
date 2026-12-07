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

    /// <summary>Selects fixed-channel transmission or the algorithm used for Wi-SUN channel hopping.</summary>
    public enum WiSunChannelFunction
    {

        /// <summary>Uses a single fixed channel.</summary>
        Fixed = 0,

        /// <summary>Uses the ANSI/TIA-4957.200 TR51 channel function.</summary>
        Tr51Cf = 1,

        /// <summary>Uses the Wi-SUN direct hash channel function.</summary>
        Dh1Cf = 2,

        /// <summary>Uses the vendor-specified hop count and hop list.</summary>
        VendorDefined = 3
    }
}
