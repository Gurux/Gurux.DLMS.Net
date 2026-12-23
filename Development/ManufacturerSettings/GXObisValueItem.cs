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
using System.ComponentModel;
using System.Text;

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>
    /// Associates an attribute value with its display text.
    /// </summary>
#if !WINDOWS_UWP
    [Serializable]
#endif
    public class GXObisValueItem
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXObisValueItem" /> class.
        /// </summary>
        public GXObisValueItem()
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXObisValueItem" /> class.
        /// </summary>
        /// <param name="deviceValue">The numeric attribute value exchanged with the device.</param>
        /// <param name="uiValue">The display text associated with the numeric value.</param>
        public GXObisValueItem(int deviceValue, string uiValue)
        {
            Value = deviceValue;
            UIValue = uiValue;
        }

        /// <summary>
        /// Value that is read from or written to the Device.
        /// </summary>
        public int Value
        {
            get;
            set;
        }

        /// <summary>
        /// Value that is shown to the user.
        /// </summary>
        public string UIValue
        {
            get;
            set;
        }

        /// <summary>
        /// Mask size in bits. Zero if not used.
        /// </summary>
        [DefaultValue(0)]
        public int MaskSize
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the number of bits by which to shift the mask.
        /// </summary>
        [DefaultValue(0)]
        public int Shift
        {
            get;
            set;
        }

        /// <summary>
        /// Returns the display text followed by the numeric device value.
        /// </summary>
        /// <returns>The display text with the device value in parentheses.</returns>
        public override string ToString()
        {
            return UIValue + " (" + Value + ")";
        }
    }
}
