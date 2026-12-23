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

using Gurux.DLMS.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Identifies the COSEM object attribute observed by a register monitor.
    /// </summary>
    public class GXDLMSMonitoredValue
    {
        /// <summary>
        /// Updates the monitored object reference and attribute index.
        /// </summary>
        ///
        /// <param name="value">The object whose interface class and logical name are copied.</param>
        /// <param name="attributeIndex">The one-based index of the target attribute.</param>
        public void Update(GXDLMSObject value, int attributeIndex)
        {
            ObjectType = value.ObjectType;
            LogicalName = value.LogicalName;
            AttributeIndex = attributeIndex;
        }

        /// <summary>
        /// Gets or sets the interface class of the monitored object.
        /// </summary>
        public ObjectType ObjectType
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the six-part OBIS logical name of the monitored object.
        /// </summary>
        public string LogicalName
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the one-based attribute index of the monitored object.
        /// </summary>
        public int AttributeIndex
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return ObjectType.ToString() + " " + LogicalName + " " + AttributeIndex.ToString();
        }
    }
}
