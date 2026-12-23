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
    /// <summary>
    /// Defines the scripts executed when a monitored value crosses a threshold in either direction.
    /// </summary>
    public class GXDLMSActionSet
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSActionSet" /> class.
        /// </summary>
        public GXDLMSActionSet()
        {
            ActionUp = new GXDLMSActionItem();
            ActionDown = new GXDLMSActionItem();
        }

        /// <summary>
        /// Gets or sets the script executed when the monitored value rises above a threshold.
        /// </summary>
        public GXDLMSActionItem ActionUp
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the script executed when the monitored value falls below a threshold.
        /// </summary>
        public GXDLMSActionItem ActionDown
        {
            get;
            set;
        }
    }
}
