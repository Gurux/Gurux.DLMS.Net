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

using Gurux.DLMS.Objects;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS
{
    /// <summary>
    /// Describes an attribute or method operation included in a DLMS Access service request.
    /// </summary>
    public class GXDLMSAccessItem
    {
        /// <summary>
        /// Gets or sets the COSEM object addressed by the Access service operation.
        /// </summary>
        public GXDLMSObject Target
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets whether the Access service operation reads, writes or invokes a method.
        /// </summary>
        public AccessServiceCommandType Command
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the one-based attribute or method index on the target object.
        /// </summary>
        public byte Index
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the result code returned for this Access service operation.
        /// </summary>
        public ErrorCode Error
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the value supplied to or returned by this Access service operation.
        /// </summary>
        public object Value
        {
            get;
            set;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSAccessItem"/> with default values.
        /// </summary>
        public GXDLMSAccessItem()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAccessItem" /> class with the specified configuration.
        /// </summary>
        /// <param name="command">Command to execute.</param>
        /// <param name="target">COSEM target object.</param>
        /// <param name="index"> Attribute index.</param>
        public GXDLMSAccessItem(AccessServiceCommandType command, GXDLMSObject target, byte index)
        {
            Command = command;
            Target = target;
            Index = index;
        }
    }
}
