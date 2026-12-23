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

using System;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Describes a G3-PLC MAC position-table entry.
    /// </summary>
    public class GXDLMSMacPosTable
    {
        /// <summary>
        /// The 16-bit address the device is using to communicate through the PAN.
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x53.
        /// </remarks>
        public UInt16 ShortAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Link Quality Indicator.
        /// </summary>
        public byte LQI
        {
            get;
            set;
        }

        /// <summary>
        /// Valid time.
        /// </summary>
        public UInt16 ValidTime
        {
            get;
            set;
        }
    }
}
