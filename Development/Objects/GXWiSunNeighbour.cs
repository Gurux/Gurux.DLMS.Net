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

    /// <summary>Describes a one-hop FAN neighbour and the quality of the route through that neighbour.</summary>
    public class GXWiSunNeighbour
    {

        /// <summary>Gets or sets the modified EUI-64 identifier of the adjacent FAN device or interface.</summary>
        public byte[] NeighbourId { get; set; } = [];

        /// <summary>Gets or sets whether the adjacent device is a parent, child, sibling or undetermined neighbour.</summary>
        public WiSunNeighbourType NeighbourType { get; set; }

        /// <summary>Gets or sets the distance-related rank; smaller values indicate proximity to the DODAG root.</summary>
        public byte DeviceRank { get; set; }

        /// <summary>Gets or sets the unsigned signal-strength measure reported for this neighbour.</summary>
        public ushort Rssi { get; set; }

        /// <summary>Gets or sets expected transmissions via the parent; one is perfect and 0xFFFFFFFF represents infinity.</summary>
        public uint EtxToParent { get; set; }

        /// <summary>Builds the typed AXDR structure in normative field order.</summary>
        /// <returns>The structure fields and their DLMS data types.</returns>
        internal GXStructure ToStructure()
        {
            return [NeighbourId, new GXEnum((byte)NeighbourType), DeviceRank, Rssi, EtxToParent];
        }

        /// <summary>Decodes the normative structure into typed fields.</summary>
        /// <param name="value">The decoded AXDR structure.</param>
        /// <returns>The populated structure model.</returns>
        internal static GXWiSunNeighbour FromStructure(object value)
        {
            IList<object> fields = GXLpwanCodec.Fields(value, 5);
            return new GXWiSunNeighbour
            {
                NeighbourId = (byte[])fields[0],
                NeighbourType = (WiSunNeighbourType)Convert.ToByte(fields[1]),
                DeviceRank = Convert.ToByte(fields[2]),
                Rssi = Convert.ToUInt16(fields[3]),
                EtxToParent = Convert.ToUInt32(fields[4])
            };
        }
    }
}
