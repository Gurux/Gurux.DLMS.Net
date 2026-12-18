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

#if WINDOWS_UWP
using Windows.Security.Cryptography;
using Windows.Security.Cryptography.Core;
#else
using System.Security.Cryptography;
#endif

namespace Gurux.DLMS
{

    /// <summary>
    /// Computes SHA-2 digests for DLMS authentication and signatures using the platform provider.
    /// </summary>
    public static class GXHash
    {

        /// <summary>
        /// Computes the SHA-256 digest of the supplied bytes.
        /// </summary>
        /// <param name="data">The complete message to hash.</param>
        /// <returns>The SHA-256 digest in binary form.</returns>
        public static byte[] Sha256(byte[] data)
        {
#if WINDOWS_UWP
            var provider = HashAlgorithmProvider.OpenAlgorithm(HashAlgorithmNames.Sha256);
            var hash = provider.HashData(CryptographicBuffer.CreateFromByteArray(data));
            CryptographicBuffer.CopyToByteArray(hash, out byte[] result);
            return result;
#else
            using (var algorithm = SHA256.Create())
            {
                return algorithm.ComputeHash(data);
            }
#endif
        }

        /// <summary>
        /// Computes the SHA-384 digest of the supplied bytes.
        /// </summary>
        /// <param name="data">The complete message to hash.</param>
        /// <returns>The SHA-384 digest in binary form.</returns>
        public static byte[] Sha384(byte[] data)
        {
#if WINDOWS_UWP
            var provider = HashAlgorithmProvider.OpenAlgorithm(HashAlgorithmNames.Sha384);
            var hash = provider.HashData(CryptographicBuffer.CreateFromByteArray(data));
            CryptographicBuffer.CopyToByteArray(hash, out byte[] result);
            return result;
#else
            using (var algorithm = SHA384.Create())
            {
                return algorithm.ComputeHash(data);
            }
#endif
        }
    }
}
