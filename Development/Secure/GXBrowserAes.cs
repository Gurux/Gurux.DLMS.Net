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

#if NET5_0_OR_GREATER && !WINDOWS_UWP
using System;

namespace Gurux.DLMS.Secure
{

    /// <summary>Provides synchronous AES blocks where browser runtimes lack an ECB provider.</summary>
    internal sealed class GXBrowserAes : IDisposable
    {

        /// <summary>Maps each byte to its AES substitution value.</summary>
        private static readonly int[] _sBox = new int[256];

        /// <summary>Reverses the AES byte substitution.</summary>
        private static readonly int[] _inverse = new int[256];

        /// <summary>Stores the expanded round keys.</summary>
        private readonly int[] _keys;

        /// <summary>Number of rounds determined by the key length.</summary>
        private readonly int _rounds;

        /// <summary>Builds the forward and inverse AES substitution tables.</summary>
        static GXBrowserAes()
        {
            // Rijndael _sBox-box: multiplicative inverse followed by the affine map.
            for (int i = 0; i < 256; ++i)
            {
                int v = 1;
                for (int j = 0; j < 254; ++j)
                {
                    v = Multiply(v, i);
                }
                int b = v ^ 99;
                for (int j = 1; j <= 4; ++j)
                {
                    b ^= ((v << j) | (v >> (8 - j))) & 255;
                }
                _sBox[i] = b;
                _inverse[b] = i;
            }
        }

        /// <summary>Multiplies a byte by two in the AES finite field.</summary>
        /// <param name="x">The input byte.</param>
        /// <returns>The reduced product.</returns>
        private static int Twice(int x)
        {
            return ((x << 1) & 255) ^ (27 & -(x >> 7));
        }

        /// <summary>Multiplies two bytes in the AES finite field.</summary>
        /// <param name="x">The first factor.</param>
        /// <param name="y">The second factor.</param>
        /// <returns>The reduced product.</returns>
        private static int Multiply(int x, int y)
        {
            int result = 0;
            for (int i = 0; i < 8; ++i)
            {
                result ^= x & -(y & 1);
                x = Twice(x);
                y >>= 1;
            }
            return result;
        }

        /// <summary>Expands a key validated by <see cref="GXAes"/> for browser use.</summary>
        /// <param name="key">The AES key.</param>
        public GXBrowserAes(byte[] key)
        {
            int n = key.Length;
            _rounds = n / 4 + 6;
            _keys = new int[(_rounds + 1) * 16];
            for (int i = 0; i < n; ++i)
            {
                _keys[i] = key[i] & 255;
            }
            int rc = 1;
            for (int i = n; i < _keys.Length; i += 4)
            {
                for (int j = 0; j < 4; ++j)
                {
                    int t = _keys[i - 4 + j];
                    if (i % n == 0)
                    {
                        t = _sBox[_keys[i - 4 + ((j + 1) & 3)]] ^ (j == 0 ? rc : 0);
                    }
                    else if (n == 32 && i % n == 16)
                    {
                        t = _sBox[t];
                    }
                    _keys[i + j] = _keys[i + j - n] ^ t;
                }
                if (i % n == 0)
                {
                    rc = Twice(rc);
                }
            }
        }

        /// <summary>Transforms the columns of the AES state in place.</summary>
        /// <param name="a">The current block state.</param>
        /// <param name="inverse">True to apply the inverse transformation.</param>
        private static void Mix(int[] a, bool inverse)
        {
            for (int i = 0; i < 16; i += 4)
            {
                int b = a[i], c = a[i + 1], d = a[i + 2], e = a[i + 3];
                if (inverse)
                {
                    int x = Twice(Twice(b ^ d)), y = Twice(Twice(c ^ e));
                    b ^= x; d ^= x; c ^= y; e ^= y;
                }
                int sum = b ^ c ^ d ^ e;
                a[i] = b ^ sum ^ Twice(b ^ c);
                a[i + 1] = c ^ sum ^ Twice(c ^ d);
                a[i + 2] = d ^ sum ^ Twice(d ^ e);
                a[i + 3] = e ^ sum ^ Twice(e ^ b);
            }
        }

        /// <summary>Encrypts or decrypts exactly one AES block.</summary>
        /// <param name="src">The buffer containing the input block.</param>
        /// <param name="fromIndex">The first byte of the input block.</param>
        /// <param name="dest">The buffer receiving the output block.</param>
        /// <param name="offset">The first output byte to write.</param>
        /// <param name="decrypt">True to decrypt, false to encrypt.</param>
        public void Block(byte[] src, int fromIndex, byte[] dest, int offset, bool decrypt)
        {
            int[] state = new int[16], tmp = new int[16];
            int start = decrypt ? _rounds * 16 : 0;
            for (int i = 0; i < 16; ++i)
            {
                state[i] = (src[fromIndex + i] & 255) ^ _keys[start + i];
            }
            for (int round = 1; round <= _rounds; ++round)
            {
                int k = 16 * (decrypt ? _rounds - round : round);
                for (int i = 0; i < 16; ++i)
                {
                    int delta = 4 * (i & 3);
                    tmp[i] = decrypt ? _inverse[state[(i - delta) & 15]] : _sBox[state[(i + delta) & 15]];
                }
                if (!decrypt && round != _rounds)
                {
                    Mix(tmp, false);
                }
                for (int i = 0; i < 16; ++i)
                {
                    state[i] = tmp[i] ^ _keys[k + i];
                }
                if (decrypt && round != _rounds)
                {
                    Mix(state, true);
                }
            }
            for (int i = 0; i < 16; ++i)
            {
                dest[offset + i] = (byte)state[i];
            }
        }

        /// <summary>Clears the expanded key material.</summary>
        public void Dispose() => Array.Clear(_keys, 0, _keys.Length);
    }
}
#endif
