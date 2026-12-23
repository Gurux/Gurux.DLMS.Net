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
using System.Collections.Generic;

using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>Counts receptions and successful or failed transmissions for an identified FAN interface.</summary>
    public class GXWiSunTransmission
    {

        /// <summary>Gets or sets the modified EUI-64 identifier of the adjacent FAN device or interface.</summary>
        public byte[] NeighbourId { get; set; } = [];

        /// <summary>Gets or sets the total number of receptions from the identified interface.</summary>
        public uint NumberOfReceptions { get; set; }

        /// <summary>Gets or sets transmissions successfully acknowledged by the identified interface.</summary>
        public uint NumberOfSuccessfulTransmissions { get; set; }

        /// <summary>Gets or sets failed transmissions associated with the identified interface.</summary>
        public uint NumberOfFailedTransmissions { get; set; }

        /// <summary>Builds the typed AXDR structure in normative field order.</summary>
        /// <returns>The structure fields and their DLMS data types.</returns>
        internal GXStructure ToStructure()
        {
            return [NeighbourId, NumberOfReceptions, NumberOfSuccessfulTransmissions, NumberOfFailedTransmissions];
        }

        /// <summary>Decodes the normative structure into typed fields.</summary>
        /// <param name="value">The decoded AXDR structure.</param>
        /// <returns>The populated structure model.</returns>
        internal static GXWiSunTransmission FromStructure(object value)
        {
            IList<object> fields = GXLpwanCodec.Fields(value, 4);
            return new GXWiSunTransmission
            {
                NeighbourId = (byte[])fields[0],
                NumberOfReceptions = Convert.ToUInt32(fields[1]),
                NumberOfSuccessfulTransmissions = Convert.ToUInt32(fields[2]),
                NumberOfFailedTransmissions = Convert.ToUInt32(fields[3])
            };
        }
    }
}
