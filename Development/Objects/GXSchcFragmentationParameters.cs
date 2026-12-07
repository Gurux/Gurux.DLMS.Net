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

    /// <summary>Configures SCHC fragmentation packet sizing, padding, interleaving and per-rule reliability.</summary>
    public class GXSchcFragmentationParameters
    {

        /// <summary>Gets or sets whether RuleIDs use a fixed-size or variable-size numbering scheme.</summary>
        public SchcRuleIdScheme RuleIdScheme { get; set; }

        /// <summary>Gets or sets the maximum reconstructed SCHC packet size in octets.</summary>
        public ushort MaximumPacketSize { get; set; }

        /// <summary>Gets or sets the layer 2 word size in bits used for padding.</summary>
        public byte PaddingLayer2WordSize { get; set; }

        /// <summary>Gets or sets the padding bit value, either zero or one.</summary>
        public byte PaddingBitsValue { get; set; }

        /// <summary>Gets or sets the additional delay after each transmission in milliseconds.</summary>
        public ushort DelayAfterTransmission { get; set; }

        /// <summary>Gets or sets whether interleaved transmission of fragmented packets is supported.</summary>
        public bool InterleavedPacketTransmission { get; set; }

        /// <summary>Gets or sets the fragmentation window size for reliability modes using windows.</summary>
        public byte WindowSize { get; set; }

        /// <summary>Gets or sets the per-rule fragmentation header lengths, reliability modes and timers.</summary>
        public List<GXSchcFragmentationRule> RuleParameters { get; set; } = [];

        /// <summary>Builds the typed AXDR structure in normative field order.</summary>
        /// <returns>The structure fields and their DLMS data types.</returns>
        internal GXStructure ToStructure()
        {
            return [new GXEnum((byte)RuleIdScheme), MaximumPacketSize, PaddingLayer2WordSize, PaddingBitsValue, DelayAfterTransmission, InterleavedPacketTransmission, WindowSize, GXLpwanCodec.Array(RuleParameters, item => item.ToStructure())];
        }

        /// <summary>Decodes the normative structure into typed fields.</summary>
        /// <param name="value">The decoded AXDR structure.</param>
        /// <returns>The populated structure model.</returns>
        internal static GXSchcFragmentationParameters FromStructure(object value)
        {
            IList<object> fields = GXLpwanCodec.Fields(value, 8);
            return new GXSchcFragmentationParameters
            {
                RuleIdScheme = (SchcRuleIdScheme)Convert.ToByte(fields[0]),
                MaximumPacketSize = Convert.ToUInt16(fields[1]),
                PaddingLayer2WordSize = Convert.ToByte(fields[2]),
                PaddingBitsValue = Convert.ToByte(fields[3]),
                DelayAfterTransmission = Convert.ToUInt16(fields[4]),
                InterleavedPacketTransmission = Convert.ToBoolean(fields[5]),
                WindowSize = Convert.ToByte(fields[6]),
                RuleParameters = GXLpwanCodec.List(fields[7], item => GXSchcFragmentationRule.FromStructure(item))
            };
        }
    }
}
