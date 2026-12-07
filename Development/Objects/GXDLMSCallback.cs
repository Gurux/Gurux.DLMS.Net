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
namespace Gurux.DLMS.Objects
{    
    /// <summary>
    /// Describes a callback operation and its message.
    /// </summary>
    public class GXDLMSCallback
    {
        /// <summary>
        /// Gets or sets whether the callback is active.
        /// </summary>
        public bool Active
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the encoded data length.
        /// </summary>
        public byte Length
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the callback operation identifier.
        /// </summary>
        public byte Operation
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the callback message.
        /// </summary>
        public String Message
        {
            get;
            set;
        }
    }
}
