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
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>
    /// Describes a DLMS attribute using manufacturer-specific settings.
    /// </summary>
#if !WINDOWS_UWP
    [Serializable]
#endif
    public class GXDLMSAttribute : GXDLMSAttributeSettings
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAttribute" /> class.
        /// </summary>
        /// <param name="index">The COSEM attribute index.</param>
        public GXDLMSAttribute(int index)
            : this(index, DataType.None, 0)
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAttribute" /> class.
        /// </summary>
        public GXDLMSAttribute() :
                this(0, DataType.None, DataType.None, 0)
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAttribute" /> class.
        /// </summary>
        /// <param name="index">The COSEM attribute index.</param>
        /// <param name="uiType">The data type used to display the attribute value.</param>
        public GXDLMSAttribute(int index, DataType uiType) :
                this(index, DataType.None, uiType, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAttribute" /> class.
        /// </summary>
        /// <param name="index">The COSEM attribute index.</param>
        /// <param name="type">The DLMS data type.</param>
        /// <param name="uiType">The data type used to display the attribute value.</param>
        public GXDLMSAttribute(int index, DataType type, DataType uiType) :
                this(index, type, uiType, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAttribute" /> class.
        /// </summary>
        /// <param name="index">The COSEM attribute index.</param>
        /// <param name="type">The DLMS data type.</param>
        /// <param name="uiType">The data type used to display the attribute value.</param>
        /// <param name="order">The attribute read order.</param>
        public GXDLMSAttribute(int index, DataType type, DataType uiType, int order) :
                base()
        {
            Index = index;
            Type = type;
            UIType = uiType;
            Order = order;
        }
    }
}
