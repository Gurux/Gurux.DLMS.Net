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

using Gurux.DLMS.Objects.Enums;
using System;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Contains the type, length and data of an IPv4 option.
    /// </summary>
    public class GXDLMSIp4SetupIpOption
    {
        Ip4SetupIpOptionType type = Ip4SetupIpOptionType.Security;

        /// <summary>
        /// Gets or sets the option type.
        /// </summary>
        public Ip4SetupIpOptionType Type
        {
            get
            {
                return type;
            }
            set
            {
                switch (value)
                {
                    case Ip4SetupIpOptionType.Security:
                    case Ip4SetupIpOptionType.LooseSourceAndRecordRoute:
                    case Ip4SetupIpOptionType.StrictSourceAndRecordRoute:
                    case Ip4SetupIpOptionType.RecordRoute:
                    case Ip4SetupIpOptionType.InternetTimestamp:
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("Invalid Ip4 setup IP option type.");
                }
                type = value;
            }
        }

        /// <summary>
        /// Gets or sets the option length in bytes.
        /// </summary>
        public byte Length
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the option data.
        /// </summary>
        public byte[] Data
        {
            get;
            set;
        }
    }
}
