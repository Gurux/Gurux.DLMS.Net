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
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Secure
{
    /// <summary>Bounded DLMS authenticated-encryption content without a command envelope.</summary>
    public static class GXDLMSAuthenticatedCipher
    {
        /// <summary>Optional WebAssembly AES encryptor for GCM. Without a factory, the browser uses the managed AES implementation.
        /// The factory takes the key and returns an operation on two 16-byte buffers (input, output).</summary>
        public static Func<byte[], Action<byte[], byte[]>> BrowserAesFactory { get; set; }

        /// <summary>Validates the suite, eight-byte system title, and suite-specific key lengths and returns the security-control byte.</summary>
        private static byte Validate(SecuritySuite suite, byte[] title, byte[] blockKey, byte[] authenticationKey)
        {
            if (suite != SecuritySuite.Suite0 && suite != SecuritySuite.Suite1 && suite != SecuritySuite.Suite2)
                throw new ArgumentOutOfRangeException(nameof(suite));
            int size = suite == SecuritySuite.Suite2 ? 32 : 16;
            if (title == null || title.Length != 8) throw new ArgumentException("System title must contain eight bytes.", nameof(title));
            if (blockKey == null || blockKey.Length != size) throw new ArgumentException("Invalid block cipher key length.", nameof(blockKey));
            if (authenticationKey == null || authenticationKey.Length != size) throw new ArgumentException("Invalid authentication key length.", nameof(authenticationKey));
            return (byte)(0x30 | (byte)suite);
        }

        /// <summary>Return security control, big-endian invocation counter, ciphertext and 12-byte tag.</summary>
        /// <param name="suite">The DLMS security suite.</param>
        /// <param name="title">The eight-byte originator system title.</param>
        /// <param name="blockKey">The AES key: 16 bytes for suites 0 and 1, or 32 bytes for suite 2.</param>
        /// <param name="authenticationKey">The authentication key included in additional authenticated data; its length must match the block cipher key.</param>
        /// <param name="counter">The invocation counter used to construct the nonce.</param>
        /// <param name="plain">The plaintext to encrypt, containing between 1 and 65518 bytes.</param>
        /// <returns>The security control, counter, ciphertext, and 12-byte authentication tag.</returns>
        public static byte[] Encrypt(SecuritySuite suite, byte[] title, byte[] blockKey, byte[] authenticationKey, uint counter, byte[] plain)
        {
            byte sc = Validate(suite, title, blockKey, authenticationKey);
            if (plain == null || plain.Length < 1 || plain.Length > 65518) throw new ArgumentException("Plaintext must contain 1..65518 bytes.", nameof(plain));
            byte[] cipher = new GXGMac(authenticationKey, blockKey, title, counter).Encrypt(plain, sc);
            var result = new byte[5 + cipher.Length];
            result[0] = sc;
            result[1] = (byte)(counter >> 24); result[2] = (byte)(counter >> 16);
            result[3] = (byte)(counter >> 8); result[4] = (byte)counter;
            Array.Copy(cipher, 0, result, 5, cipher.Length);
            return result;
        }

        /// <summary>Authenticate content and return plaintext. Counter policy belongs to the caller.</summary>
        /// <param name="suite">The DLMS security suite.</param>
        /// <param name="title">The eight-byte originator system title.</param>
        /// <param name="blockKey">The AES key: 16 bytes for suites 0 and 1, or 32 bytes for suite 2.</param>
        /// <param name="authenticationKey">The authentication key included in additional authenticated data; its length must match the block cipher key.</param>
        /// <param name="packet">The security control, invocation counter, ciphertext, and authentication tag.</param>
        /// <returns>The authenticated plaintext bytes.</returns>
        public static byte[] Decrypt(SecuritySuite suite, byte[] title, byte[] blockKey, byte[] authenticationKey, byte[] packet)
        {
            byte sc = Validate(suite, title, blockKey, authenticationKey);
            if (packet == null || packet.Length < 18 || packet.Length > 65535 || packet[0] != sc)
                throw new ArgumentException("Expected bounded authenticated-encryption content with the configured suite.", nameof(packet));
            uint counter = ((uint)packet[1] << 24) | ((uint)packet[2] << 16) | ((uint)packet[3] << 8) | packet[4];
            var cipher = new byte[packet.Length - 5];
            Array.Copy(packet, 5, cipher, 0, cipher.Length);
            return new GXGMac(authenticationKey, blockKey, title, counter).Decrypt(cipher, sc, null);
        }
    }
}
