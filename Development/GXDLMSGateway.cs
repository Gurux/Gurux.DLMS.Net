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

namespace Gurux.DLMS
{
    /// <summary>
    /// Stores the network identifier and physical device address used in DLMS gateway headers.
    /// </summary>
    public class GXDLMSGateway
    {
        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSGateway"/> with default values.
        /// </summary>
        public GXDLMSGateway()
        {
        }

        /// <summary>
        /// Gets or sets the network identifier included in the DLMS gateway header.
        /// </summary>
        public byte NetworkId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the downstream device address included in the DLMS gateway header.
        /// </summary>
        public byte[] PhysicalDeviceAddress
        {
            get;
            set;
        }
    }
}