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


using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>Extends a G3 route with the selected transmission medium and intermediate-router status.</summary>
    public class GXDLMSHybridRoutingTable : GXDLMSRoutingTable
    {
        /// <summary>Communication medium used when transmitting to the next hop or blacklisted neighbour.</summary>
        public HybridPlcMediaType MediaType { get; set; }

        /// <summary>Whether this node acts as an intermediate router towards the destination.</summary>
        public bool IsRouter { get; set; }
    }
}
