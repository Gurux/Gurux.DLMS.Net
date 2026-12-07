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

    /// <summary>Selects regional radio regulations and default channel settings for LoRaWAN 1.0.3.</summary>
    public enum LoRaWanRegion
    {

        /// <summary>Selects the EU868 regional radio parameters.</summary>
        Eu868 = 0,

        /// <summary>Selects the US915 regional radio parameters.</summary>
        Us915 = 1,

        /// <summary>Selects the deprecated CN779 regional parameters.</summary>
        Cn779 = 2,

        /// <summary>Selects the EU433 regional radio parameters.</summary>
        Eu433 = 3,

        /// <summary>Selects the AU915 regional radio parameters.</summary>
        Au915 = 4,

        /// <summary>Selects the CN470 regional radio parameters.</summary>
        Cn470 = 5,

        /// <summary>Selects the first AS923 regional channel plan.</summary>
        As923_1 = 6,

        /// <summary>Selects the second AS923 regional channel plan.</summary>
        As923_2 = 7,

        /// <summary>Selects the third AS923 regional channel plan.</summary>
        As923_3 = 8,

        /// <summary>Selects the KR920 regional radio parameters.</summary>
        Kr920 = 9,

        /// <summary>Selects the IN865 regional radio parameters.</summary>
        In865 = 10,

        /// <summary>Selects the RU864 regional radio parameters.</summary>
        Ru864 = 11
    }
}
