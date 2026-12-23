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

    /// <summary>Selects how SCHC transmits or reconstructs a matched header field.</summary>
    public enum SchcCompressionAction
    {

        /// <summary>Elides the field and reconstructs it from the context.</summary>
        NotSent = 0,

        /// <summary>Transmits the field value.</summary>
        ValueSent = 1,

        /// <summary>Transmits the index in the target-value mapping.</summary>
        MappingSent = 2,

        /// <summary>Transmits the least-significant field bits.</summary>
        LeastSignificantBits = 3,

        /// <summary>Recomputes the length during decompression.</summary>
        ComputeLength = 4,

        /// <summary>Recomputes the checksum during decompression.</summary>
        ComputeChecksum = 5,

        /// <summary>Reconstructs the device interface identifier.</summary>
        DeviceIid = 6,

        /// <summary>Reconstructs the application interface identifier.</summary>
        ApplicationIid = 7
    }
}
