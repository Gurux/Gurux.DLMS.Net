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
    /// Identifies a target COSEM object and one of its attributes.
    /// </summary>
    public class GXDLMSTarget
    {
        /// <summary>
        /// Target COSEM object.
        /// </summary>
        public GXDLMSObject Target
        {
            get;
            set;
        }

        /// <summary>
        /// Attribute Index of COSEM object.
        /// </summary>
        public byte AttributeIndex
        {
            get;
            set;
        }

        /// <summary>
        /// Data index of COSEM object.
        /// </summary>
        /// <remarks>
        /// All targets don't use this.
        /// </remarks>
        public int DataIndex
        {
            get;
            set;
        }

        /// <summary>
        /// Data value of COSEM object.
        /// </summary>
        /// <remarks>
        /// All targets don't use this.
        /// </remarks>
        public object Value
        {
            get;
            set;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSTarget" /> class.
        /// </summary>
        public GXDLMSTarget()
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSTarget" /> class.
        /// </summary>
        /// <param name="target">Target object.</param>
        /// <param name="attributeIndex">Attribute index.</param>
        public GXDLMSTarget(GXDLMSObject target, byte attributeIndex)
        {
            Target = target;
            AttributeIndex = attributeIndex;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSTarget" /> class.
        /// </summary>
        /// <param name="target">Target object.</param>
        /// <param name="attributeIndex">Attribute index.</param>
        /// <param name="dataIndex">Data Index.</param>
        public GXDLMSTarget(GXDLMSObject target, byte attributeIndex, int dataIndex)
        {
            Target = target;
            AttributeIndex = attributeIndex;
            DataIndex = dataIndex;
        }
    }

}
