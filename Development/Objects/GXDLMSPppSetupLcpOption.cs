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
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Contains a Link Control Protocol option negotiated for a PPP connection.
    /// </summary>
    public class GXDLMSPppSetupLcpOption
    {
        /// <summary>
        /// Gets or sets the option type.
        /// </summary>
        public PppSetupLcpOptionType Type
        {
            get;
            set;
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
        public object Data
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return Type.ToString() + " " + Convert.ToString(Data);
        }
    }
}
