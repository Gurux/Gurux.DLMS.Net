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

namespace Gurux.DLMS.ASN.Enums
{

    /// <summary>X9 object identifiers. </summary>
    public enum X9ObjectIdentifier
    {
        /// <summary>
        /// No value is specified.
        /// </summary>
        None,

        /// <summary>
        /// Identifies Id Field Type (OID 1.2.840.10045.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.1</c>.</remarks>
        IdFieldType,

        /// <summary>
        /// Identifies Prime Field (OID 1.2.840.10045.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.1</c>.</remarks>
        PrimeField,

        /// <summary>
        /// Identifies Characteristic Two Field (OID 1.2.840.10045.1.2).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.1.2</c>.</remarks>
        CharacteristicTwoField,

        /// <summary>
        /// Identifies GNBasis (OID 1.2.840.10045.1.2.3.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.1.2.3.1</c>.</remarks>
        GNBasis,

        /// <summary>
        /// Identifies TPBasis (OID 1.2.840.10045.1.2.3.2).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.1.2.3.2</c>.</remarks>
        TPBasis,

        /// <summary>
        /// Identifies PPBasis (OID 1.2.840.10045.1.2.3.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.1.2.3.3</c>.</remarks>
        PPBasis,

        /// <summary>
        /// Identifies ECDSA With SHA-1 (OID 1.2.840.10045.4.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.4.1</c>.</remarks>
        ECDsaWithSha1,

        /// <summary>
        /// Identifies Id ECPublic Key (OID 1.2.840.10045.2.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.2.1</c>.</remarks>
        IdECPublicKey,

        /// <summary>
        /// Identifies ECDSA With SHA-2 (OID 1.2.840.10045.4.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.4.3</c>.</remarks>
        ECDsaWithSha2,

        /// <summary>
        /// Identifies ECDSA With SHA-224 (OID 1.2.840.10045.4.31).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.4.31</c>.</remarks>
        ECDsaWithSha224,

        /// <summary>
        /// Identifies ECDSA With SHA-256 (OID 1.2.840.10045.4.32).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.4.32</c>.</remarks>
        ECDsaWithSha256,

        /// <summary>
        /// Identifies ECDSA With SHA-384 (OID 1.2.840.10045.4.33).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.4.33</c>.</remarks>
        ECDsaWithSha384,

        /// <summary>
        /// Identifies ECDSA With SHA-512 (OID 1.2.840.10045.4.34).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.4.34</c>.</remarks>
        ECDsaWithSha512,

        /// <summary>
        /// Identifies Elliptic Curve (OID 1.2.840.10045.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3</c>.</remarks>
        EllipticCurve,

        /// <summary>
        /// Identifies CTwo Curve (OID 1.2.840.10045.3.0).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0</c>.</remarks>
        CTwoCurve,

        /// <summary>
        /// Identifies C2 Pnb163v1 (OID 1.2.840.10045.3.0.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.1</c>.</remarks>
        C2Pnb163v1,

        /// <summary>
        /// Identifies C2 Pnb163v2 (OID 1.2.840.10045.3.0.2).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.2</c>.</remarks>
        C2Pnb163v2,

        /// <summary>
        /// Identifies C2 Pnb163v3 (OID 1.2.840.10045.3.0.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.3</c>.</remarks>
        C2Pnb163v3,

        /// <summary>
        /// Identifies C2 Pnb176w1 (OID 1.2.840.10045.3.0.4).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.4</c>.</remarks>
        C2Pnb176w1,

        /// <summary>
        /// Identifies C2 Tnb191v1 (OID 1.2.840.10045.3.0.5).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.5</c>.</remarks>
        C2Tnb191v1,

        /// <summary>
        /// Identifies C2 Tnb191v2 (OID 1.2.840.10045.3.0.6).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.6</c>.</remarks>
        C2Tnb191v2,

        /// <summary>
        /// Identifies C2 Tnb191v3 (OID 1.2.840.10045.3.0.7).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.7</c>.</remarks>
        C2Tnb191v3,

        /// <summary>
        /// Identifies C2 Onb191v4 (OID 1.2.840.10045.3.0.8).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.8</c>.</remarks>
        C2Onb191v4,

        /// <summary>
        /// Identifies C2 Onb191v5 (OID 1.2.840.10045.3.0.9).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.9</c>.</remarks>
        C2Onb191v5,

        /// <summary>
        /// Identifies C2 Pnb208w1 (OID 1.2.840.10045.3.0.10).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.10</c>.</remarks>
        C2Pnb208w1,

        /// <summary>
        /// Identifies C2 Tnb239v1 (OID 1.2.840.10045.3.0.11).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.11</c>.</remarks>
        C2Tnb239v1,

        /// <summary>
        /// Identifies C2 Tnb239v2 (OID 1.2.840.10045.3.0.12).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.12</c>.</remarks>
        C2Tnb239v2,

        /// <summary>
        /// Identifies C2 Tnb239v3 (OID 1.2.840.10045.3.0.13).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.13</c>.</remarks>
        C2Tnb239v3,

        /// <summary>
        /// Identifies C2 Onb239v4 (OID 1.2.840.10045.3.0.14).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.14</c>.</remarks>
        C2Onb239v4,

        /// <summary>
        /// Identifies C2 Onb239v5 (OID 1.2.840.10045.3.0.15).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.15</c>.</remarks>
        C2Onb239v5,

        /// <summary>
        /// Identifies C2 Pnb272w1 (OID 1.2.840.10045.3.0.16).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.16</c>.</remarks>
        C2Pnb272w1,

        /// <summary>
        /// Identifies C2 Pnb304w1 (OID 1.2.840.10045.3.0.17).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.17</c>.</remarks>
        C2Pnb304w1,

        /// <summary>
        /// Identifies C2 Tnb359v1 (OID 1.2.840.10045.3.0.18).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.18</c>.</remarks>
        C2Tnb359v1,

        /// <summary>
        /// Identifies C2 Pnb368w1 (OID 1.2.840.10045.3.0.19).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.19</c>.</remarks>
        C2Pnb368w1,

        /// <summary>
        /// Identifies C2 Tnb431r1 (OID 1.2.840.10045.3.0.20).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.0.20</c>.</remarks>
        C2Tnb431r1,

        /// <summary>
        /// Identifies Prime Curve (OID 1.2.840.10045.3.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.1</c>.</remarks>
        PrimeCurve,

        /// <summary>
        /// Identifies Prime192v1 (OID 1.2.840.10045.3.1.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.1.1</c>.</remarks>
        Prime192v1,

        /// <summary>
        /// Identifies Prime192v2 (OID 1.2.840.10045.3.1.2).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.1.2</c>.</remarks>
        Prime192v2,

        /// <summary>
        /// Identifies Prime192v3 (OID 1.2.840.10045.3.1.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.1.3</c>.</remarks>
        Prime192v3,

        /// <summary>
        /// Identifies Prime239v1 (OID 1.2.840.10045.3.1.4).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.1.4</c>.</remarks>
        Prime239v1,

        /// <summary>
        /// Identifies Prime239v2 (OID 1.2.840.10045.3.1.5).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.1.5</c>.</remarks>
        Prime239v2,

        /// <summary>
        /// Identifies Prime239v3 (OID 1.2.840.10045.3.1.6).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.1.6</c>.</remarks>
        Prime239v3,

        /// <summary>
        /// Identifies Prime256v1 (OID 1.2.840.10045.3.1.7).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.3.1.7</c>.</remarks>
        Prime256v1,

        /// <summary>
        /// Identifies Id DSA (OID 1.2.840.10040.4.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10040.4.1</c>.</remarks>
        IdDsa,

        /// <summary>
        /// Identifies Id DSA With SHA-1 (OID 1.2.840.10040.4.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10040.4.3</c>.</remarks>
        IdDsaWithSha1,

        /// <summary>
        /// Identifies X9x63 Scheme (OID 1.3.133.16.840.63.0).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.133.16.840.63.0</c>.</remarks>
        X9x63Scheme,

        /// <summary>
        /// Identifies DHSingle Pass Std DHSHA-1 Kdf Scheme (OID 1.3.133.16.840.63.0.2).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.133.16.840.63.0.2</c>.</remarks>
        DHSinglePassStdDHSha1KdfScheme,

        /// <summary>
        /// Identifies DHSingle Pass Cofactor DHSHA-1 Kdf Scheme (OID 1.3.133.16.840.63.0.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.133.16.840.63.0.3</c>.</remarks>
        DHSinglePassCofactorDHSha1KdfScheme,

        /// <summary>
        /// Identifies Mqv Single Pass SHA-1 Kdf Scheme (OID 1.3.133.16.840.63.0.16).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.133.16.840.63.0.16</c>.</remarks>
        MqvSinglePassSha1KdfScheme,

        /// <summary>
        /// Identifies ansi_x9_42 (OID 1.2.840.10046).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10046</c>.</remarks>
        ansi_x9_42,

        /// <summary>
        /// Identifies DHPublic Number (OID 1.2.840.10046.2.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10046.2.1</c>.</remarks>
        DHPublicNumber,

        /// <summary>
        /// Identifies X9x42 Schemes (OID 1.2.840.10046.2.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10046.2.3</c>.</remarks>
        X9x42Schemes,

        /// <summary>
        /// Identifies DHStatic (OID 1.2.840.10046.2.3.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10046.2.3.1</c>.</remarks>
        DHStatic,

        /// <summary>
        /// Identifies DHEphem (OID 1.2.840.10046.2.3.2).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10046.2.3.2</c>.</remarks>
        DHEphem,

        /// <summary>
        /// Identifies DHOne Flow (OID 1.2.840.10046.2.3.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10046.2.3.3</c>.</remarks>
        DHOneFlow,

        /// <summary>
        /// Identifies DHHybrid1 (OID 1.2.840.10046.2.3.4).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10046.2.3.4</c>.</remarks>
        DHHybrid1,

        /// <summary>
        /// Identifies DHHybrid2 (OID 1.2.840.10046.2.3.5).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10046.2.3.5</c>.</remarks>
        DHHybrid2,

        /// <summary>
        /// Identifies DHHybrid One Flow (OID 1.2.840.10046.2.3.6).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10046.2.3.6</c>.</remarks>
        DHHybridOneFlow,

        /// <summary>
        /// Identifies Mqv2 (OID 1.2.840.10046.2.3.7).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10046.2.3.7</c>.</remarks>
        Mqv2,

        /// <summary>
        /// Identifies Mqv1 (OID 1.2.840.10046.2.3.8).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10046.2.3.8</c>.</remarks>
        Mqv1,

        /// <summary>
        /// Identifies Secp384r1 (OID 1.3.132.0.34).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.132.0.34</c>.</remarks>
        Secp384r1
    }
}