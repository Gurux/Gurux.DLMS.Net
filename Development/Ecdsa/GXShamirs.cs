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

namespace Gurux.DLMS.Ecdsa
{
    /// <summary>
    /// This class implements GXShamir's trick.
    /// </summary>
    internal static class GXShamirs
    {
        /// <summary>
        /// Count Shamir's trick.
        /// </summary>
        /// <param name="curve">Used curve.</param>
        /// <param name="pub">Public key.</param>
        /// <param name="ret">Result.</param>
        /// <param name="u1">The u1.</param>
        /// <param name="u2">The u2.</param>
        public static void Trick(GXCurve curve, 
            GXPublicKey pub, 
            GXEccPoint ret, 
            GXBigInteger u1, 
            GXBigInteger u2)
        {
            GXEccPoint sum = new GXEccPoint(null, null);
            GXEccPoint op2 = new GXEccPoint(new GXBigInteger(pub.X), new GXBigInteger(pub.Y));
            PointAdd(curve, sum, curve.G, op2);
            UInt16 bits1 = u1.UsedBits;
            UInt16 bits2 = u2.UsedBits;
            UInt16 pos = bits1 > bits2 ? bits1 : bits2;
            --pos;
            if (u1.IsBitSet(pos) && u2.IsBitSet(pos))
            {
                ret.x = sum.x;
                ret.y = sum.y;
            }
            else if (u1.IsBitSet(pos))
            {
                ret.x = curve.G.x;
                ret.y = curve.G.y;
            }
            else if (u2.IsBitSet(pos))
            {
                ret.x = new GXBigInteger(pub.X);
                ret.y = new GXBigInteger(pub.Y);
            }
            GXEccPoint tmp = new GXEccPoint(null, null);
            --pos;
            while (true)
            {
                tmp.x = ret.x;
                tmp.y = ret.y;
                PointDouble(curve, ret, tmp);
                tmp.x = ret.x;
                tmp.y = ret.y;
                if (u1.IsBitSet(pos) && u2.IsBitSet(pos))
                {
                    PointAdd(curve, ret, tmp, sum);
                }
                else if (u1.IsBitSet(pos))
                {
                    PointAdd(curve, ret, tmp, curve.G);
                }
                else if (u2.IsBitSet(pos))
                {
                    PointAdd(curve, ret, tmp, op2);
                }
                if (pos == 0)
                {
                    break;
                }
                --pos;
            }
        }

        /// <summary>
        /// Add points.
        /// </summary>
        /// <param name="curve">Used curve.</param>
        /// <param name="ret">Result.</param>
        /// <param name="p1">Point 1.</param>
        /// <param name="p2">Point 2.</param>
        static void PointAdd(GXCurve curve, GXEccPoint ret, GXEccPoint p1, GXEccPoint p2)
        {
            // Calculate lambda.
            GXBigInteger ydiff = new GXBigInteger(p2.y);
            ydiff.Sub(p1.y);
            GXBigInteger xdiff = new GXBigInteger(p2.x);
            xdiff.Sub(p1.x);
            xdiff.Inv(curve.P);
            GXBigInteger lambda = new GXBigInteger(ydiff);
            lambda.Multiply(xdiff);
            lambda.Mod(curve.P);
            // calculate resulting x coord.
            ret.x = new GXBigInteger(lambda);
            ret.x.Multiply(lambda);
            ret.x.Sub(p1.x);
            ret.x.Sub(p2.x);
            ret.x.Mod(curve.P);
            //calculate resulting y coord
            ret.y = new GXBigInteger(p1.x);
            ret.y.Sub(ret.x);
            ret.y.Multiply(lambda);
            ret.y.Sub(p1.y);
            ret.y.Mod(curve.P);
        }

        /// <summary>
        /// Double point.
        /// </summary>
        /// <param name="curve">Used curve.</param>
        /// <param name="ret">Result value.</param>
        /// <param name="p1">Point to double</param>
        static internal void PointDouble(GXCurve curve, 
            GXEccPoint ret, 
            GXEccPoint p1)
        {
            GXBigInteger numer = new GXBigInteger(p1.x);
            numer.Multiply(p1.x);
            numer.Multiply(3);
            numer.Add(curve.A);
            GXBigInteger denom = new GXBigInteger(p1.y);
            denom.Multiply(2);
            denom.Inv(curve.P);
            GXBigInteger lambda = new GXBigInteger(numer);
            lambda.Multiply(denom);
            lambda.Mod(curve.P);
            // calculate resulting x coord
            ret.x = new GXBigInteger(lambda);
            ret.x.Multiply(lambda);
            ret.x.Sub(p1.x);
            ret.x.Sub(p1.x);
            ret.x.Mod(curve.P);
            //calculate resulting y coord
            ret.y = new GXBigInteger(p1.x);
            ret.y.Sub(ret.x);
            ret.y.Multiply(lambda);
            ret.y.Sub(p1.y);
            ret.y.Mod(curve.P);
        }

        /// <summary>
        /// Multiply point with big integer value.
        /// </summary>
        /// <param name="curve">Used curve.</param>
        /// <param name="ret">Return value.</param>
        /// <param name="point">Point.</param>
        /// <param name="scalar">Scaler.</param>
        static internal void PointMulti(GXCurve curve, 
            GXEccPoint ret, 
            GXEccPoint point, 
            GXBigInteger scalar)
        {
            var last = new GXBigInteger(curve.N);
            last.Sub(new GXBigInteger(1));
            if (scalar.Compare(last) == 0)
            {
                ret.x = new GXBigInteger(point.x);
                ret.y = new GXBigInteger(curve.P);
                ret.y.Sub(point.y);
                return;
            }
            if (scalar.Compare(new GXBigInteger(1)) == 0)
            {
                ret.x = new GXBigInteger(point.x);
                ret.y = new GXBigInteger(point.y);
                return;
            }
            GXEccPoint R0 = new GXEccPoint(new GXBigInteger(point.x), 
                new GXBigInteger(point.y));
            GXEccPoint R1 = new GXEccPoint(null, null);
            GXEccPoint tmp = new GXEccPoint(null, null);
            PointDouble(curve, R1, point);
            UInt16 dbits = scalar.UsedBits;
            dbits -= 2;
            while (true)
            {
                if (scalar.IsBitSet(dbits))
                {
                    tmp.x = R0.x;
                    tmp.y = R0.y;
                    PointAdd(curve, R0, R1, tmp);
                    tmp.x = R1.x;
                    tmp.y = R1.y;
                    PointDouble(curve, R1, tmp);
                }
                else
                {
                    tmp.x = R1.x;
                    tmp.y = R1.y;
                    PointAdd(curve, R1, R0, tmp);
                    tmp.x = R0.x;
                    tmp.y = R0.y;
                    PointDouble(curve, R0, tmp);
                }
                if (dbits == 0)
                {
                    break;
                }
                --dbits;
            }
            ret.x = R0.x;
            ret.y = R0.y;
        }
    }
}
