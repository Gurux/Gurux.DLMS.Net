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
    /// <summary>
    /// Reports the signed electrical phase difference between S-FSK server and client systems.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum DeltaElectricalPhase
    {
        /// <summary>
        /// The electrical phase difference is not defined.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        NotDefined = 0,

        /// <summary>
        /// The server and client systems are connected to the same phase.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        Same,

        /// <summary>
        /// The electrical phase difference is +60 degrees.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        Degrees60,

        /// <summary>
        /// The electrical phase difference is +120 degrees.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        Degrees120,

        /// <summary>
        /// The electrical phase difference is 180 degrees.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 4 (0x04).
        /// </remarks>
        Degrees180,

        /// <summary>
        /// The electrical phase difference is -120 degrees.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 5 (0x05).
        /// </remarks>
        DegreesMinus120,

        /// <summary>
        /// The electrical phase difference is -60 degrees.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 6 (0x06).
        /// </remarks>
        DegreesMinus60
    }
}
