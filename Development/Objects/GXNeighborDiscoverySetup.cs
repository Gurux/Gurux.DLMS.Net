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
using System.ComponentModel;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Contains the configuration to be used for both routers and hosts to support the Neighbor Discovery protocol for IPv6.
    /// </summary>
    public class GXNeighborDiscoverySetup
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXNeighborDiscoverySetup" /> class.
        /// </summary>
        public GXNeighborDiscoverySetup()
        {
            MaxRetry = 3;
            RetryWaitTime = 10000;
        }

        /// <summary>
        /// Gives the maximum number of router solicitation retries to be performed by a node if the expected router advertisement has not been received.
        /// </summary>
        [DefaultValue(3)]
        public byte MaxRetry
        {
            get;
            set;
        }

        /// <summary>
        /// Gives the waiting time in milliseconds between two successive router solicitation retries.
        /// </summary>
        [DefaultValue(10000)]
        public UInt16 RetryWaitTime
        {
            get;
            set;
        }

        /// <summary>
        /// Gives the router advertisement transmission period in seconds.
        /// </summary>
        public UInt32 SendPeriod
        {
            get;
            set;
        }
    }
}
