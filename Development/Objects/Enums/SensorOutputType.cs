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

    /// <summary>Identifies the electrical output or sensing technology of a sensor.</summary>
    public enum SensorOutputType : byte
    {

        /// <summary>The physical sensor output has not been specified.</summary>
        NotSpecified = 0,

        /// <summary>The sensor supplies an analogue current from 4 to 20 mA.</summary>
        Current4To20Milliampere = 1,

        /// <summary>The sensor supplies an analogue current from 0 to 20 mA.</summary>
        Current0To20Milliampere = 2,

        /// <summary>The sensor supplies an analogue voltage from 0 to 5 V.</summary>
        Voltage0To5Volt = 3,

        /// <summary>The sensor supplies an analogue voltage from 0 to 10 V.</summary>
        Voltage0To10Volt = 4,

        /// <summary>The sensor is a platinum resistance thermometer with nominal resistance 100 ohms.</summary>
        Pt100 = 5,

        /// <summary>The sensor is a platinum resistance thermometer with nominal resistance 500 ohms.</summary>
        Pt500 = 6,

        /// <summary>The sensor is a platinum resistance thermometer with nominal resistance 1000 ohms.</summary>
        Pt1000 = 7,

        /// <summary>The sensor uses the HART communication protocol.</summary>
        Hart = 8,

        /// <summary>The physical sensor output is defined by the manufacturer.</summary>
        ManufacturerSpecific = 128,
    }
}
