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

namespace Gurux.DLMS.Secure
{

    /// <summary>
    /// Computes the digests required by legacy HIGH_MD5 and HIGH_SHA1 authentication.
    /// </summary>
    internal static class GXLegacyHash
    {

        /// <summary>Selects the digest negotiated with the meter.</summary>
        /// <param name="input">The authentication challenge and secret.</param>
        /// <param name="sha">True for SHA-1, false for MD5.</param>
        /// <returns>The authentication digest.</returns>
        internal static byte[] Digest(byte[] input, bool sha)
        {
            return sha ? Sha1(input) : Md5(input);
        }

        /// <summary>
        /// Computes the SHA-1 digest of the supplied bytes.
        /// </summary>
        /// <param name="data">The complete message to hash.</param>
        /// <returns>The SHA-1 digest in binary form.</returns>
        private static byte[] Sha1(byte[] data)
        {
#if WINDOWS_UWP
            var provider = HashAlgorithmProvider.OpenAlgorithm(HashAlgorithmNames.Sha1);
            var hash = provider.HashData(CryptographicBuffer.CreateFromByteArray(data));
            CryptographicBuffer.CopyToByteArray(hash, out byte[] result);
            return result;
#else
            using (var algorithm = SHA1.Create())
            {
                return algorithm.ComputeHash(data);
            }
#endif
        }

        /// <summary>
        /// Computes the MD5 digest of the supplied bytes.
        /// </summary>
        /// <param name="data">The complete message to hash.</param>
        /// <returns>The MD5 digest in binary form.</returns>
        private static byte[] Md5(byte[] data)
        {
#if WINDOWS_UWP
            var provider = HashAlgorithmProvider.OpenAlgorithm(HashAlgorithmNames.Md5);
            var hash = provider.HashData(CryptographicBuffer.CreateFromByteArray(data));
            CryptographicBuffer.CopyToByteArray(hash, out byte[] result);
            return result;
#else
#if NET5_0_OR_GREATER
            if (System.OperatingSystem.IsBrowser())
            {
                return BrowserMd5(data);
            }
#endif
            using (var algorithm = MD5.Create())
            {
                return algorithm.ComputeHash(data);
            }
#endif
        }

#if NET5_0_OR_GREATER

        /// <summary>Constants added in each of the 64 MD5 steps.</summary>
        private static readonly uint[] _constants = {
            0xd76aa478, 0xe8c7b756, 0x242070db, 0xc1bdceee, 0xf57c0faf, 0x4787c62a, 0xa8304613, 0xfd469501,
            0x698098d8, 0x8b44f7af, 0xffff5bb1, 0x895cd7be, 0x6b901122, 0xfd987193, 0xa679438e, 0x49b40821,
            0xf61e2562, 0xc040b340, 0x265e5a51, 0xe9b6c7aa, 0xd62f105d, 0x02441453, 0xd8a1e681, 0xe7d3fbc8,
            0x21e1cde6, 0xc33707d6, 0xf4d50d87, 0x455a14ed, 0xa9e3e905, 0xfcefa3f8, 0x676f02d9, 0x8d2a4c8a,
            0xfffa3942, 0x8771f681, 0x6d9d6122, 0xfde5380c, 0xa4beea44, 0x4bdecfa9, 0xf6bb4b60, 0xbebfbc70,
            0x289b7ec6, 0xeaa127fa, 0xd4ef3085, 0x04881d05, 0xd9d4d039, 0xe6db99e5, 0x1fa27cf8, 0xc4ac5665,
            0xf4292244, 0x432aff97, 0xab9423a7, 0xfc93a039, 0x655b59c3, 0x8f0ccc92, 0xffeff47d, 0x85845dd1,
            0x6fa87e4f, 0xfe2ce6e0, 0xa3014314, 0x4e0811a1, 0xf7537e82, 0xbd3af235, 0x2ad7d2bb, 0xeb86d391
        };

        /// <summary>Rotation counts for the four MD5 rounds.</summary>
        private static readonly int[] _shifts = { 7,12,17,22, 5,9,14,20, 4,11,16,23, 6,10,15,21 };

        /// <summary>Rotates a word to the left without losing high bits.</summary>
        /// <param name="x">The word to rotate.</param>
        /// <param name="n">The rotation count in bits.</param>
        /// <returns>The rotated word.</returns>
        private static uint Rotate(uint x, int n)
        {
            return (x << n) | (x >> (32 - n));
        }

        /// <summary>Computes MD5 when the browser runtime has no MD5 provider.</summary>
        /// <param name="input">The complete message to hash.</param>
        /// <returns>The 16-byte MD5 digest.</returns>
        private static byte[] BrowserMd5(byte[] input)
        {
            unchecked
            {
                byte[] data = new byte[((input.Length + 72) / 64) * 64];
                System.Array.Copy(input, data, input.Length);
                data[input.Length] = (byte)0x80;
                for (int i = 0; i < 8; ++i)
                {
                    data[data.Length - 8 + i] = (byte)(((long)input.Length * 8) >> (8 * i));
                }
                uint[] state = { 0x67452301, 0xefcdab89, 0x98badcfe, 0x10325476 };
                uint[] w = new uint[16];
                for (int block = 0; block < data.Length; block += 64)
                {
                    for (int i = 0; i < 16; ++i)
                    {
                        w[i] = 0;
                        for (int j = 0; j < 4; ++j)
                        {
                            w[i] = (w[i] << 8) | (uint)(data[block + i * 4 + 3 - j] & 255);
                        }
                    }
                    uint a = state[0], b = state[1], c = state[2], d = state[3];
                    for (int i = 0; i < 64; ++i)
                    {
                        uint f;
                        int index;
                        if (i < 16) { f = (b & c) | (~b & d); index = i; }
                        else if (i < 32) { f = (b & d) | (c & ~d); index = (5*i + 1) & 15; }
                        else if (i < 48) { f = b ^ c ^ d; index = (3*i + 5) & 15; }
                        else { f = c ^ (b | ~d); index = (7*i) & 15; }
                        uint t = b + Rotate(a + f + _constants[i] + w[index], _shifts[(i / 16) * 4 + i % 4]);
                        a = d; d = c; c = b; b = t;
                    }
                    state[0] += a; state[1] += b; state[2] += c; state[3] += d;
                }
                byte[] result = new byte[16];
                for (int i = 0; i < result.Length; ++i)
                {
                    result[i] = (byte)(state[i / 4] >> (8 * (i % 4)));
                }
                return result;
            }
        }
#endif
    }
}
