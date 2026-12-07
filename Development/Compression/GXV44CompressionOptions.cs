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

using Gurux.DLMS.Compression.Enums;
using System;
using System.ComponentModel;

namespace Gurux.DLMS.Compression
{
    /// <summary>
    /// Settings specific to V.44 compression.
    /// </summary>
    public class GXV44CompressionOptions
    {
        /// <summary>
        /// Stores the configured initial V.44 codeword size.
        /// </summary>
        private int _defaultCodewordSize = 6;

        /// <summary>
        /// Stores the configured initial V.44 ordinal size.
        /// </summary>
        private int _defaultOrdinalSize = 7;

        /// <summary>
        /// Gets or sets the initial codeword size supplied to the V.44 compression handler.
        /// </summary>
        /// <remarks>
        /// Corresponds to parameter C2 in the V.44 standard.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The size is outside the range 6 to 120.</exception>
        [DefaultValue(6)]
        public int DefaultCodewordSize
        {
            get
            {
                return _defaultCodewordSize;
            }
            set
            {
                if (value < 6 || value > 120)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), Properties.Resources.V44CodewordSizeOutOfRange);
                }
                _defaultCodewordSize = value;
            }
        }

        /// <summary>
        /// Gets or sets the initial ordinal size supplied to the V.44 compression handler.
        /// </summary>
        /// <remarks>
        /// Corresponds to parameter C5 in the V.44 standard.
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The size is neither 7 nor 8.</exception>
        [DefaultValue(8)]
        public int DefaultOrdinalSize
        {
            get
            {
                return _defaultOrdinalSize;
            }
            set
            {
                if (value < 7 || value > 8)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), Properties.Resources.V44OrdinalSizeOutOfRange);
                }
                _defaultOrdinalSize = value;
            }
        }

        /// <summary>
        /// Gets or sets the maximum number of dictionary codewords (V.44 parameter N2).
        /// </summary>
        public UInt16 MaxCodewords { get; set; } = 1024;   // N2
        /// <summary>
        /// Gets or sets the maximum string length used by V.44 compression.
        /// </summary>
        /// <remarks>
        /// The V.44 N7T parameter is derived from this limit.
        ///  </remarks>
        public MaximumStringLength MaximumStringLength { get; set; } = MaximumStringLength.Value255;

        /// <summary>Gets or sets the maximum history bytes between reinitializations (V.44 parameter N8).</summary>
        public int HistoryLimit { get; set; } = 3072; // N8

    }
}
