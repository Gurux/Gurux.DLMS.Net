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

    /// <summary>Preserves the independently selected octet-string or visible-string representation of each modem version.</summary>
    public class GXLoRaWanModemVersions
    {

        /// <summary>Gets or sets the modem hardware identifier as an octet string or visible string.</summary>
        public object HardwareVersion { get; set; } = Array.Empty<byte>();

        /// <summary>Gets or sets the modem software identifier as an octet string or visible string.</summary>
        public object SoftwareVersion { get; set; } = Array.Empty<byte>();

        /// <summary>Gets or sets the regional-parameter specification version as an octet string or visible string.</summary>
        public object RegionalParametersVersion { get; set; } = Array.Empty<byte>();

        /// <summary>Gets or sets the modem protocol specification version as an octet string or visible string.</summary>
        public object ProtocolVersion { get; set; } = Array.Empty<byte>();

        /// <summary>Builds the typed AXDR structure in normative field order.</summary>
        /// <returns>The structure fields and their DLMS data types.</returns>
        internal GXStructure ToStructure()
        {
            return [GXLpwanCodec.VersionValue(HardwareVersion), GXLpwanCodec.VersionValue(SoftwareVersion), GXLpwanCodec.VersionValue(RegionalParametersVersion), GXLpwanCodec.VersionValue(ProtocolVersion)];
        }

        /// <summary>Decodes the normative structure into typed fields.</summary>
        /// <param name="value">The decoded AXDR structure.</param>
        /// <returns>The populated structure model.</returns>
        internal static GXLoRaWanModemVersions FromStructure(object value)
        {
            IList<object> fields = GXLpwanCodec.Fields(value, 4);
            return new GXLoRaWanModemVersions
            {
                HardwareVersion = GXLpwanCodec.VersionValue(fields[0]),
                SoftwareVersion = GXLpwanCodec.VersionValue(fields[1]),
                RegionalParametersVersion = GXLpwanCodec.VersionValue(fields[2]),
                ProtocolVersion = GXLpwanCodec.VersionValue(fields[3])
            };
        }
    }
}
