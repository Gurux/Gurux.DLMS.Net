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
using Gurux.DLMS.Enums;

namespace Gurux.DLMS
{
    /// <summary>
    /// Indicates that the available data is shorter than required for parsing.
    /// </summary>
    public class GXDLMSInsufficientDataException : Exception
    {
        /// <summary>
        /// Gets the number of bytes required.
        /// </summary>
        public int ExpectedLength { get; }

        /// <summary>
        /// Gets the number of bytes available.
        /// </summary>
        public int ActualLength { get; }

        /// <summary>
        /// Initializes a new instance with the specified error information.
        /// </summary>
        /// <param name="expectedLength">Number of bytes required.</param>
        /// <param name="actualLength">Number of bytes available.</param>
        public GXDLMSInsufficientDataException(int expectedLength, int actualLength)
            : base($"Insufficient data. Expected {expectedLength} bytes, but only {actualLength} bytes are available.")
        {
            ExpectedLength = expectedLength;
            ActualLength = actualLength;
        }
    }
}
