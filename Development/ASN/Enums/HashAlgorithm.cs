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

namespace Gurux.DLMS.ASN.Enums
{

    /// <summary>
    /// Hash algorithms.
    /// </summary>
    public enum HashAlgorithm
    {
        /// <summary>
        /// No value is specified.
        /// </summary>
        None,

        /// <summary>
        /// Identifies SHA-1 RSA (OID 1.2.840.113549.1.1.5).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.5</c>.</remarks>
        Sha1Rsa,

        /// <summary>
        /// Identifies MD5 RSA (OID 1.2.840.113549.1.1.4).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.4</c>.</remarks>
        Md5Rsa,

        /// <summary>
        /// Identifies SHA-1 DSA (OID 1.2.840.10040.4.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10040.4.3</c>.</remarks>
        Sha1Dsa,

        /// <summary>
        /// Identifies SHA-1 RSA1 (OID 1.3.14.3.2.29).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.14.3.2.29</c>.</remarks>
        Sha1Rsa1,

        /// <summary>
        /// Identifies Sha RSA (OID 1.3.14.3.2.15).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.14.3.2.15</c>.</remarks>
        ShaRsa,

        /// <summary>
        /// Identifies MD5 RSA1 (OID 1.3.14.3.2.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.14.3.2.3</c>.</remarks>
        Md5Rsa1,

        /// <summary>
        /// Identifies MD2 RSA1 (OID 1.2.840.113549.1.1.2).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.2</c>.</remarks>
        Md2Rsa1,

        /// <summary>
        /// Identifies MD4 RSA (OID 1.2.840.113549.1.1.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.3</c>.</remarks>
        Md4Rsa,

        /// <summary>
        /// Identifies MD4 RSA1 (OID 1.3.14.3.2.2).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.14.3.2.2</c>.</remarks>
        Md4Rsa1,

        /// <summary>
        /// Identifies MD4 RSA2 (OID 1.3.14.3.2.4).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.14.3.2.4</c>.</remarks>
        Md4Rsa2,

        /// <summary>
        /// Identifies MD2 RSA (OID 1.3.14.7.2.3.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.14.7.2.3.1</c>.</remarks>
        Md2Rsa,

        /// <summary>
        /// Identifies SHA-1 DSA1 (OID 1.3.14.3.2.13).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.14.3.2.13</c>.</remarks>
        Sha1Dsa1,

        /// <summary>
        /// Identifies DSA SHA-1 (OID 1.3.14.3.2.27).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.14.3.2.27</c>.</remarks>
        DsaSha1,

        /// <summary>
        /// Identifies Mosaic Updated Sig (OID 2.16.840.1.101.2.1.1.19).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.16.840.1.101.2.1.1.19</c>.</remarks>
        MosaicUpdatedSig,

        /// <summary>
        /// Identifies SHA-1 No Sign (OID 1.3.14.3.2.26).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.14.3.2.26</c>.</remarks>
        Sha1NoSign,

        /// <summary>
        /// Identifies MD5 No Sign (OID 1.2.840.113549.2.5).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.2.5</c>.</remarks>
        Md5NoSign,

        /// <summary>
        /// Identifies SHA-256 No Sign (OID 2.16.840.1.101.3.4.2.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.16.840.1.101.3.4.2.1</c>.</remarks>
        Sha256NoSign,

        /// <summary>
        /// Identifies SHA-384 No Sign (OID 2.16.840.1.101.3.4.2.2).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.16.840.1.101.3.4.2.2</c>.</remarks>
        Sha384NoSign,

        /// <summary>
        /// Identifies SHA-512 No Sign (OID 2.16.840.1.101.3.4.2.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.16.840.1.101.3.4.2.3</c>.</remarks>
        Sha512NoSign,

        /// <summary>
        /// Identifies SHA-256 RSA (OID 1.2.840.113549.1.1.11).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.11</c>.</remarks>
        Sha256Rsa,

        /// <summary>
        /// Identifies SHA-384 RSA (OID 1.2.840.113549.1.1.12).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.12</c>.</remarks>
        Sha384Rsa,

        /// <summary>
        /// Identifies SHA-512 RSA (OID 1.2.840.113549.1.1.13).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.13</c>.</remarks>
        Sha512Rsa,

        /// <summary>
        /// Identifies RSA Ssa Pss (OID 1.2.840.113549.1.1.10).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.10</c>.</remarks>
        RsaSsaPss,

        /// <summary>
        /// Identifies SHA-1withecdsa (OID 1.2.840.10045.4.1).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.4.1</c>.</remarks>
        Sha1withecdsa,

        /// <summary>
        /// Identifies SHA-256 With ECDSA (OID 1.2.840.10045.4.3.2).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.4.3.2</c>.</remarks>
        Sha256WithEcdsa,

        /// <summary>
        /// Identifies SHA-384 With ECDSA (OID 1.2.840.10045.4.3.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.4.3.3</c>.</remarks>
        Sha384WithEcdsa,

        /// <summary>
        /// Identifies SHA-512 With ECDSA (OID 1.2.840.10045.4.3.4).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.4.3.4</c>.</remarks>
        Sha512WithEcdsa,

        /// <summary>
        /// Identifies Specified ECDSA (OID 1.2.840.10045.4.3).
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.10045.4.3</c>.</remarks>
        SpecifiedEcdsa
    }
}