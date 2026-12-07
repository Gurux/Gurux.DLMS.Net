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

    /// <summary>Defines fragmentation header widths, checksum, reliability and timeouts for one SCHC rule.</summary>
    public class GXSchcFragmentationRule
    {

        /// <summary>Gets or sets the rule identifier selecting this compression or fragmentation context.</summary>
        public byte RuleId { get; set; }

        /// <summary>Gets or sets the number of bits in the fragmentation RuleID header field.</summary>
        public byte RuleIdLength { get; set; }

        /// <summary>Gets or sets the number of bits in the fragmentation DTag header field.</summary>
        public byte DatagramTagLength { get; set; }

        /// <summary>Gets or sets the number of bits in the fragmentation W header field.</summary>
        public byte WindowLength { get; set; }

        /// <summary>Gets or sets the number of bits in the fragmentation FCN header field.</summary>
        public byte FragmentCompressedNumberLength { get; set; }

        /// <summary>Gets or sets the reassembly check-sequence algorithm, including the specified CRC32 polynomial.</summary>
        public SchcRcsAlgorithm RcsAlgorithm { get; set; }

        /// <summary>Gets or sets whether acknowledgements are absent, sent on error or always required.</summary>
        public SchcReliabilityMode ReliabilityMode { get; set; }

        /// <summary>Gets or sets the retransmission timeout in milliseconds.</summary>
        public ushort RetransmissionTimer { get; set; }

        /// <summary>Gets or sets the reassembly inactivity timeout in milliseconds.</summary>
        public ushort InactivityTimer { get; set; }

        /// <summary>Gets or sets the maximum permitted number of acknowledgement requests.</summary>
        public byte MaximumAckRequests { get; set; }

        /// <summary>Builds the typed AXDR structure in normative field order.</summary>
        /// <returns>The structure fields and their DLMS data types.</returns>
        internal GXStructure ToStructure()
        {
            return [RuleId, RuleIdLength, DatagramTagLength, WindowLength, FragmentCompressedNumberLength, new GXEnum((byte)RcsAlgorithm), new GXEnum((byte)ReliabilityMode), RetransmissionTimer, InactivityTimer, MaximumAckRequests];
        }

        /// <summary>Decodes the normative structure into typed fields.</summary>
        /// <param name="value">The decoded AXDR structure.</param>
        /// <returns>The populated structure model.</returns>
        internal static GXSchcFragmentationRule FromStructure(object value)
        {
            IList<object> fields = GXLpwanCodec.Fields(value, 10);
            return new GXSchcFragmentationRule
            {
                RuleId = Convert.ToByte(fields[0]),
                RuleIdLength = Convert.ToByte(fields[1]),
                DatagramTagLength = Convert.ToByte(fields[2]),
                WindowLength = Convert.ToByte(fields[3]),
                FragmentCompressedNumberLength = Convert.ToByte(fields[4]),
                RcsAlgorithm = (SchcRcsAlgorithm)Convert.ToByte(fields[5]),
                ReliabilityMode = (SchcReliabilityMode)Convert.ToByte(fields[6]),
                RetransmissionTimer = Convert.ToUInt16(fields[7]),
                InactivityTimer = Convert.ToUInt16(fields[8]),
                MaximumAckRequests = Convert.ToByte(fields[9])
            };
        }
    }
}
