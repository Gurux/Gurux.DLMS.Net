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

    /// <summary>Describes the most recently received PLC signal quality.</summary>
    public enum IsoIec14908SignalQuality : byte
    {

        /// <summary>No PLC traffic was detected.</summary>
        NoTraffic = 0,

        /// <summary>Detected traffic is addressed to other devices.</summary>
        OtherTraffic = 1,

        /// <summary>Received packet has a margin of at most 9 dB.</summary>
        LowMargin = 2,

        /// <summary>Received packet has a margin of 12 or 15 dB.</summary>
        MediumMargin = 3,

        /// <summary>Received packet has a margin of at least 18 dB.</summary>
        HighMargin = 4,

        /// <summary>Inactivity timeout expired after a low margin packet.</summary>
        ExpiredLowMargin = 5,

        /// <summary>Inactivity timeout expired after a medium margin packet.</summary>
        ExpiredMediumMargin = 6,

        /// <summary>Inactivity timeout expired after a high margin packet.</summary>
        ExpiredHighMargin = 7,
    }
}
