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

    /// <summary>Describes one RF neighbour, including link quality, power adaptation, and hopping timing.</summary>
    public class GXDLMSHybridRfPosEntry
    {

        /// <summary>MAC short address identifying the neighbouring node.</summary>
        public ushort ShortAddress { get; set; }

        /// <summary>Smoothed link quality measured from packets received from this neighbour.</summary>
        public byte ForwardLqi { get; set; }

        /// <summary>Smoothed reverse link quality reported by the neighbour; 255 means not measured.</summary>
        public byte ReverseLqi { get; set; }

        /// <summary>Last duty-cycle usage percentage reported by the neighbour.</summary>
        public byte DutyCycle { get; set; }

        /// <summary>Transmit-power reduction in decibels for transmissions to this neighbour.</summary>
        public byte ForwardTxPowerOffset { get; set; }

        /// <summary>Transmit-power reduction in decibels reported for transmissions from this neighbour.</summary>
        public byte ReverseTxPowerOffset { get; set; }

        /// <summary>Remaining validity of this RF neighbour entry, in minutes.</summary>
        public byte PosValidTime { get; set; }

        /// <summary>Current hopping slot number computed for this neighbour.</summary>
        public ushort SlotNumber { get; set; }

        /// <summary>Offset in milliseconds from the start of the neighbour hopping slot.</summary>
        public byte Offset { get; set; }

        /// <summary>Maximum absolute neighbour clock drift in parts per million; 255 means unspecified.</summary>
        public byte ClockDrift { get; set; }

        /// <summary>Neighbour timing accuracy in units of ten microseconds.</summary>
        public byte TimingAccuracy { get; set; }

        /// <summary>Remaining validity of the reverse link quality, in minutes.</summary>
        public byte ReverseLqiValidTime { get; set; }
    }
}
