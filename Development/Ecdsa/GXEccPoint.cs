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
namespace Gurux.DLMS.Ecdsa
{
    /// <summary>
    /// Stores the affine X and Y coordinates of an elliptic-curve point.
    /// </summary>
    class GXEccPoint
    {
        public GXBigInteger x;
        public GXBigInteger y;

        /// <summary>
        /// Initializes an affine point using the supplied arbitrary-precision coordinates.
        /// </summary>
        /// <param name="xValue">The x value.</param>
        /// <param name="yValue">The y value.</param>
        public GXEccPoint(GXBigInteger xValue, GXBigInteger yValue)
        {
            x = xValue;
            y = yValue;
        }

        /// <summary>
        /// Initializes an affine point from integer coordinates.
        /// </summary>
        /// <param name="xValue">The x value.</param>
        /// <param name="yValue">The y value.</param>
        public GXEccPoint(int xValue, int yValue)
        {
            x = new GXBigInteger(xValue);
            y = new GXBigInteger(yValue);
        }
    };
}
