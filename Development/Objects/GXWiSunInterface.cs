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

    /// <summary>Describes an RFC 1213 network interface and its inbound and outbound traffic counters.</summary>
    public class GXWiSunInterface
    {

        /// <summary>Gets or sets the ASCII manufacturer, product and hardware-version description of the interface.</summary>
        public byte[] Description { get; set; } = [];

        /// <summary>Gets or sets the interface EUI-64 address, or an empty octet string when no physical address exists.</summary>
        public byte[] PhysicalAddress { get; set; } = [];

        /// <summary>Gets or sets the received octet count, including framing characters.</summary>
        public uint InOctets { get; set; }

        /// <summary>Gets or sets the subnetwork-unicast packets delivered to the DLMS/COSEM application.</summary>
        public uint InUnicastPackets { get; set; }

        /// <summary>Gets or sets the broadcast and multicast packets delivered to a higher-layer protocol.</summary>
        public uint InNonUnicastPackets { get; set; }

        /// <summary>Gets or sets the inbound packet count rejected because of errors.</summary>
        public uint InErrors { get; set; }

        /// <summary>Gets or sets the packet count discarded because the network-layer protocol was unsupported.</summary>
        public uint InUnknownProtocols { get; set; }

        /// <summary>Gets or sets transmitted network-layer octets, including framing characters.</summary>
        public uint OutOctets { get; set; }

        /// <summary>Gets or sets higher-layer unicast transmission requests, including discarded or unsent packets.</summary>
        public uint OutUnicastPackets { get; set; }

        /// <summary>Gets or sets higher-layer broadcast and multicast transmission requests, including unsent packets.</summary>
        public uint OutNonUnicastPackets { get; set; }

        /// <summary>Gets or sets outbound packets that could not be transmitted because of errors.</summary>
        public uint OutErrors { get; set; }

        /// <summary>Gets or sets the number of packets waiting in the network-layer output queue.</summary>
        public uint OutQueueLength { get; set; }

        /// <summary>Builds the typed AXDR structure in normative field order.</summary>
        /// <returns>The structure fields and their DLMS data types.</returns>
        internal GXStructure ToStructure()
        {
            return [Description, PhysicalAddress, InOctets, InUnicastPackets, InNonUnicastPackets, InErrors, InUnknownProtocols, OutOctets, OutUnicastPackets, OutNonUnicastPackets, OutErrors, OutQueueLength];
        }

        /// <summary>Decodes the normative structure into typed fields.</summary>
        /// <param name="value">The decoded AXDR structure.</param>
        /// <returns>The populated structure model.</returns>
        internal static GXWiSunInterface FromStructure(object value)
        {
            IList<object> fields = GXLpwanCodec.Fields(value, 12);
            return new GXWiSunInterface
            {
                Description = (byte[])fields[0],
                PhysicalAddress = (byte[])fields[1],
                InOctets = Convert.ToUInt32(fields[2]),
                InUnicastPackets = Convert.ToUInt32(fields[3]),
                InNonUnicastPackets = Convert.ToUInt32(fields[4]),
                InErrors = Convert.ToUInt32(fields[5]),
                InUnknownProtocols = Convert.ToUInt32(fields[6]),
                OutOctets = Convert.ToUInt32(fields[7]),
                OutUnicastPackets = Convert.ToUInt32(fields[8]),
                OutNonUnicastPackets = Convert.ToUInt32(fields[9]),
                OutErrors = Convert.ToUInt32(fields[10]),
                OutQueueLength = Convert.ToUInt32(fields[11])
            };
        }
    }
}
