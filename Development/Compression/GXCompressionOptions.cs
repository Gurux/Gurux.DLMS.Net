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
using System.ComponentModel;

namespace Gurux.DLMS.Compression
{
    /// <summary>
    /// Settings for data compression.
    /// </summary>
    public class GXCompressionOptions
    {
        /// <summary>Stores the selected compression algorithm; the default value disables compression.</summary>
        private DLMS.Enums.Compression _algorithm;

        /// <summary>
        /// Gets or sets the compression algorithm. None disables compression.
        /// </summary>
        /// <exception cref="ArgumentOutOfRangeException">The selected algorithm is not supported.</exception>
        [DefaultValue(DLMS.Enums.Compression.None)]
        public DLMS.Enums.Compression Algorithm
        {
            get { return _algorithm; }
            set
            {
                if (value != DLMS.Enums.Compression.None && value != DLMS.Enums.Compression.v44)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), value, Properties.Resources.UnsupportedCompressionAlgorithm);
                }
                _algorithm = value;
            }
        }

        /// <summary>
        /// Gets the settings for V.44 compression.
        /// </summary>
        public GXV44CompressionOptions V44 { get; } = new GXV44CompressionOptions();
    }
}
