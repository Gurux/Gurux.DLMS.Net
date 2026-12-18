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
#if WINDOWS_UWP
using Windows.Security.Cryptography;
using Windows.Security.Cryptography.Core;
#else
using System.Security.Cryptography;
#endif

namespace Gurux.DLMS.Secure
{

    /// <summary>Supplies raw AES blocks for DLMS authentication, key wrapping and GCM.</summary>
    internal sealed class GXAes : IDisposable
    {
#if WINDOWS_UWP

        /// <summary>Windows key used for unpadded AES block operations.</summary>
        private readonly CryptographicKey _key;
#else

        /// <summary>Platform AES provider for non-browser runtimes.</summary>
        private readonly Aes _aes;

        /// <summary>Reusable transform for encrypting individual blocks.</summary>
        private ICryptoTransform _encryptor;

        /// <summary>Reusable transform for decrypting individual blocks.</summary>
        private ICryptoTransform _decryptor;
#if NET5_0_OR_GREATER

        /// <summary>Browser implementation used when the platform lacks AES-ECB.</summary>
        private readonly GXBrowserAes _browser;
#endif
#endif

        /// <summary>Initializes an unpadded block cipher for the current platform.</summary>
        /// <param name="key">The 128-, 192- or 256-bit AES key.</param>
        /// <exception cref="ArgumentNullException">The key is null.</exception>
        /// <exception cref="ArgumentException">The key length is invalid.</exception>
        public GXAes(byte[] key)
        {
            if (key == null)
            {
                throw new ArgumentNullException(nameof(key));
            }
            if (key.Length != 16 && key.Length != 24 && key.Length != 32)
            {
                throw new ArgumentException(Properties.Resources.InvalidAesKeyLength, nameof(key));
            }
#if WINDOWS_UWP
            var provider = SymmetricKeyAlgorithmProvider.OpenAlgorithm(SymmetricAlgorithmNames.AesEcb);
            _key = provider.CreateSymmetricKey(CryptographicBuffer.CreateFromByteArray(key));
#else
#if NET5_0_OR_GREATER
            if (OperatingSystem.IsBrowser())
            {
                _browser = new GXBrowserAes(key);
                return;
            }
#endif
            _aes = Aes.Create();
            try
            {
                _aes.Mode = CipherMode.ECB;
                _aes.Padding = PaddingMode.None;
                _aes.Key = key;
            }
            catch
            {
                _aes.Dispose();
                throw;
            }
#endif
        }

        /// <summary>Encrypts or decrypts exactly one AES block.</summary>
        /// <param name="src">The buffer containing the input block.</param>
        /// <param name="fromIndex">The first byte of the input block.</param>
        /// <param name="dest">The buffer receiving the output block.</param>
        /// <param name="offset">The first output byte to write.</param>
        /// <param name="decrypt">True to decrypt, false to encrypt.</param>
        /// <exception cref="System.Security.Cryptography.CryptographicException">The .NET provider returned an incomplete block.</exception>
        public void Block(byte[] src, int fromIndex, byte[] dest, int offset, bool decrypt)
        {
#if WINDOWS_UWP
            byte[] block = new byte[16];
            Array.Copy(src, fromIndex, block, 0, block.Length);
            var input = CryptographicBuffer.CreateFromByteArray(block);
            var output = decrypt ? CryptographicEngine.Decrypt(_key, input, null)
                : CryptographicEngine.Encrypt(_key, input, null);
            CryptographicBuffer.CopyToByteArray(output, out byte[] result);
            Array.Copy(result, 0, dest, offset, result.Length);
#else
#if NET5_0_OR_GREATER
            if (_browser != null)
            {
                _browser.Block(src, fromIndex, dest, offset, decrypt);
                return;
            }
#endif
            var transform = decrypt
                ? (_decryptor ?? (_decryptor = _aes.CreateDecryptor()))
                : (_encryptor ?? (_encryptor = _aes.CreateEncryptor()));
            if (transform.TransformBlock(src, fromIndex, 16, dest, offset) != 16)
            {
                throw new CryptographicException(Properties.Resources.IncompleteAesBlock);
            }
#endif
        }

        /// <summary>Transforms a sequence of complete blocks without padding.</summary>
        /// <param name="data">The input blocks.</param>
        /// <param name="decrypt">True to decrypt, false to encrypt.</param>
        /// <returns>The transformed bytes in block order.</returns>
        /// <exception cref="ArgumentException">The input length is not a multiple of 16.</exception>
        internal byte[] Transform(byte[] data, bool decrypt)
        {
            if (data.Length % 16 != 0)
            {
                throw new ArgumentException(Properties.Resources.ExpectedFullAesBlocks);
            }
            var output = new byte[data.Length];
            for (int i = 0; i < data.Length; i += 16)
            {
                Block(data, i, output, i, decrypt);
            }
            return output;
        }

        /// <summary>Releases platform transforms and clears browser round keys.</summary>
        public void Dispose()
        {
#if !WINDOWS_UWP
            _encryptor?.Dispose();
            _decryptor?.Dispose();
            _aes?.Dispose();
#if NET5_0_OR_GREATER
            _browser?.Dispose();
#endif
#endif
        }
    }
}
