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
using System.Text;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Defines when emergency limits become active and how long they apply.
    /// </summary>
    public class GXDLMSEmergencyProfile
    {
        /// <summary>
        /// Gets or sets the emergency-profile identifier.
        /// </summary>
        public UInt16 ID
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets when the emergency profile becomes active.
        /// </summary>
        public GXDateTime ActivationTime
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the emergency-profile duration in seconds.
        /// </summary>
        public UInt32 Duration
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(ID);
            sb.Append(" ");
            if (ActivationTime != null)
            {
                sb.Append(ActivationTime.ToFormatString());
            }
            sb.Append(" ");
            sb.Append(Duration);
            return sb.ToString();
        }
    }
}
