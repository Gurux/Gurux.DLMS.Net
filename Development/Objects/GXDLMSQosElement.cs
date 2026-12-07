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

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Specifies the quality-of-service parameters of a GPRS connection.
    /// </summary>
    public class GXDLMSQosElement
    {
        /// <summary>
        /// Gets or sets the GPRS quality-of-service precedence class.
        /// </summary>
        public byte Precedence
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the GPRS quality-of-service delay class.
        /// </summary>
        public byte Delay
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the GPRS reliability class.
        /// </summary>
        public byte Reliability
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the peak-throughput class.
        /// </summary>
        public byte PeakThroughput
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the mean-throughput class.
        /// </summary>
        public byte MeanThroughput
        {
            get;
            set;
        }
    }
}
