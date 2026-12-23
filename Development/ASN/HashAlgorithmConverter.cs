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

using Gurux.DLMS.ASN.Enums;
using System;

namespace Gurux.DLMS.ASN
{
    /// <summary>
    /// Converts between HashAlgorithm values and ASN.1 object identifier strings.
    /// </summary>
    public static class HashAlgorithmConverter
    {
        /// <summary>
        /// Returns the dotted ASN.1 object identifier for the specified value.
        /// </summary>
        /// <param name="value">The input value.</param>
        /// <returns>The dotted object identifier.</returns>
        public static string GetString(HashAlgorithm value)
        {
            switch (value)
            {
                case HashAlgorithm.Sha1Rsa:
                    return "1.2.840.113549.1.1.5";
                case HashAlgorithm.Md5Rsa:
                    return "1.2.840.113549.1.1.4";
                case HashAlgorithm.Sha1Dsa:
                    return "1.2.840.10040.4.3";
                case HashAlgorithm.Sha1Rsa1:
                    return "1.3.14.3.2.29";
                case HashAlgorithm.ShaRsa:
                    return "1.3.14.3.2.15";
                case HashAlgorithm.Md5Rsa1:
                    return "1.3.14.3.2.3";
                case HashAlgorithm.Md2Rsa1:
                    return "1.2.840.113549.1.1.2";
                case HashAlgorithm.Md4Rsa:
                    return "1.2.840.113549.1.1.3";
                case HashAlgorithm.Md4Rsa1:
                    return "1.3.14.3.2.2";
                case HashAlgorithm.Md4Rsa2:
                    return "1.3.14.3.2.4";
                case HashAlgorithm.Md2Rsa:
                    return "1.3.14.7.2.3.1";
                case HashAlgorithm.Sha1Dsa1:
                    return "1.3.14.3.2.13";
                case HashAlgorithm.DsaSha1:
                    return "1.3.14.3.2.27";
                case HashAlgorithm.MosaicUpdatedSig:
                    return "2.16.840.1.101.2.1.1.19";
                case HashAlgorithm.Sha1NoSign:
                    return "1.3.14.3.2.26";
                case HashAlgorithm.Md5NoSign:
                    return "1.2.840.113549.2.5";
                case HashAlgorithm.Sha256NoSign:
                    return "2.16.840.1.101.3.4.2.1";
                case HashAlgorithm.Sha384NoSign:
                    return "2.16.840.1.101.3.4.2.2";
                case HashAlgorithm.Sha512NoSign:
                    return "2.16.840.1.101.3.4.2.3";
                case HashAlgorithm.Sha256Rsa:
                    return "1.2.840.113549.1.1.11";
                case HashAlgorithm.Sha384Rsa:
                    return "1.2.840.113549.1.1.12";
                case HashAlgorithm.Sha512Rsa:
                    return "1.2.840.113549.1.1.13";
                case HashAlgorithm.RsaSsaPss:
                    return "1.2.840.113549.1.1.10";
                case HashAlgorithm.Sha1withecdsa:
                    return "1.2.840.10045.4.1";
                case HashAlgorithm.Sha256WithEcdsa:
                    return "1.2.840.10045.4.3.2";
                case HashAlgorithm.Sha384WithEcdsa:
                    return "1.2.840.10045.4.3.3";
                case HashAlgorithm.Sha512WithEcdsa:
                    return "1.2.840.10045.4.3.4";
                case HashAlgorithm.SpecifiedEcdsa:
                    return "1.2.840.10045.4.3";
                default:
                    throw new ArgumentOutOfRangeException("Invalid HashAlgorithm. " + value);
            }
        }

        /// <summary>
        /// Converts a dotted ASN.1 object identifier to its corresponding enumeration value.
        /// </summary>
        /// <param name="value">The input value.</param>
        /// <returns>The corresponding enumeration value.</returns>
        public static HashAlgorithm FromString(string value)
        {
            switch (value)
            {
                case "1.2.840.113549.1.1.5":
                    return HashAlgorithm.Sha1Rsa;
                case "1.2.840.113549.1.1.4":
                    return HashAlgorithm.Md5Rsa;
                case "1.2.840.10040.4.3":
                    return HashAlgorithm.Sha1Dsa;
                case "1.3.14.3.2.29":
                    return HashAlgorithm.Sha1Rsa1;
                case "1.3.14.3.2.15":
                    return HashAlgorithm.ShaRsa;
                case "1.3.14.3.2.3":
                    return HashAlgorithm.Md5Rsa1;
                case "1.2.840.113549.1.1.2":
                    return HashAlgorithm.Md2Rsa1;
                case "1.2.840.113549.1.1.3":
                    return HashAlgorithm.Md4Rsa;
                case "1.3.14.3.2.2":
                    return HashAlgorithm.Md4Rsa1;
                case "1.3.14.3.2.4":
                    return HashAlgorithm.Md4Rsa2;
                case "1.3.14.7.2.3.1":
                    return HashAlgorithm.Md2Rsa;
                case "1.3.14.3.2.13":
                    return HashAlgorithm.Sha1Dsa1;
                case "1.3.14.3.2.27":
                    return HashAlgorithm.DsaSha1;
                case "2.16.840.1.101.2.1.1.19":
                    return HashAlgorithm.MosaicUpdatedSig;
                case "1.3.14.3.2.26":
                    return HashAlgorithm.Sha1NoSign;
                case "1.2.840.113549.2.5":
                    return HashAlgorithm.Md5NoSign;
                case "2.16.840.1.101.3.4.2.1":
                    return HashAlgorithm.Sha256NoSign;
                case "2.16.840.1.101.3.4.2.2":
                    return HashAlgorithm.Sha384NoSign;
                case "2.16.840.1.101.3.4.2.3":
                    return HashAlgorithm.Sha512NoSign;
                case "1.2.840.113549.1.1.11":
                    return HashAlgorithm.Sha256Rsa;
                case "1.2.840.113549.1.1.12":
                    return HashAlgorithm.Sha384Rsa;
                case "1.2.840.113549.1.1.13":
                    return HashAlgorithm.Sha512Rsa;
                case "1.2.840.113549.1.1.10":
                    return HashAlgorithm.RsaSsaPss;
                case "1.2.840.10045.4.1":
                    return HashAlgorithm.Sha1withecdsa;
                case "1.2.840.10045.4.3.2":
                    return HashAlgorithm.Sha256WithEcdsa;
                case "1.2.840.10045.4.3.3":
                    return HashAlgorithm.Sha384WithEcdsa;
                case "1.2.840.10045.4.3.4":
                    return HashAlgorithm.Sha512WithEcdsa;
                case "1.2.840.10045.4.3":
                    return HashAlgorithm.SpecifiedEcdsa;
                default:
                    return HashAlgorithm.None;
            }
        }
    }
}