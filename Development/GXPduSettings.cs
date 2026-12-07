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
using Gurux.DLMS.Internal;

namespace Gurux.DLMS
{
    /// <summary>
    /// Configures the service information used when DLMS PDUs are transmitted without transport framing.
    /// </summary>
    public class GXPduSettings
    {
        /// <summary>
        /// Initializes a new instance of <see cref="GXPduSettings"/> with default values.
        /// </summary>
        public GXPduSettings()
        {
            WaitTime = 100;
        }

        /// <summary>
        /// Gets or sets the wait interval in milliseconds used to detect completion of an unframed PDU.
        /// </summary>
        /// <remarks>
        /// Without a transport length field or packet terminator, the application uses this interval to decide when the PDU has been fully received. The default is 100 milliseconds.
        /// </remarks>
        public UInt16 WaitTime
        {
            get;
            set;
        }
    }
}