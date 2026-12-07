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

    /// <summary>Configures a multicast group key, frame limits and scheduled class B or C receive session.</summary>
    public class GXLoRaWanMulticastParameters
    {

        /// <summary>Gets or sets the multicast device address; zero denotes an unused group.</summary>
        public uint Address { get; set; }

        /// <summary>Gets or sets the 128-bit multicast payload encryption key.</summary>
        public byte[] Key { get; set; } = [];

        /// <summary>Gets or sets the lowest accepted multicast frame counter.</summary>
        public uint MinimumFrameCounter { get; set; }

        /// <summary>Gets or sets the highest accepted multicast frame counter.</summary>
        public uint MaximumFrameCounter { get; set; }

        /// <summary>Gets or sets the scheduled multicast session start date and time.</summary>
        public GXDateTime StartTime { get; set; } = new GXDateTime();

        /// <summary>Gets or sets the maximum multicast session duration.</summary>
        public ushort Duration { get; set; }

        /// <summary>Gets or sets class B or class C reception during the multicast window.</summary>
        public LoRaWanMulticastClass Class { get; set; }

        /// <summary>Gets or sets the regional data-rate code used during the multicast receive session.</summary>
        public byte DownlinkDataRate { get; set; }

        /// <summary>Gets or sets the multicast downlink frequency in hertz.</summary>
        public uint DownlinkFrequency { get; set; }

        /// <summary>Builds the typed AXDR structure in normative field order.</summary>
        /// <returns>The structure fields and their DLMS data types.</returns>
        internal GXStructure ToStructure()
        {
            return [Address, Key, MinimumFrameCounter, MaximumFrameCounter, StartTime, Duration, new GXEnum((byte)Class), DownlinkDataRate, DownlinkFrequency];
        }

        /// <summary>Decodes the normative structure into typed fields.</summary>
        /// <param name="value">The decoded AXDR structure.</param>
        /// <returns>The populated structure model.</returns>
        internal static GXLoRaWanMulticastParameters FromStructure(object value)
        {
            IList<object> fields = GXLpwanCodec.Fields(value, 9);
            return new GXLoRaWanMulticastParameters
            {
                Address = Convert.ToUInt32(fields[0]),
                Key = (byte[])fields[1],
                MinimumFrameCounter = Convert.ToUInt32(fields[2]),
                MaximumFrameCounter = Convert.ToUInt32(fields[3]),
                StartTime = GXLpwanCodec.DateTime(fields[4]),
                Duration = Convert.ToUInt16(fields[5]),
                Class = (LoRaWanMulticastClass)Convert.ToByte(fields[6]),
                DownlinkDataRate = Convert.ToByte(fields[7]),
                DownlinkFrequency = Convert.ToUInt32(fields[8])
            };
        }
    }
}
