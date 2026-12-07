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
using System.Text;
using Gurux.DLMS.Enums;
using System;
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Internal;
using System.Security.Cryptography;
using Gurux.DLMS.ASN;

namespace Gurux.DLMS.Secure
{
    /// <summary>
    /// Provides a DLMS client with ciphering and key management support.
    /// </summary>
    public class GXDLMSSecureClient : GXDLMSClient
    {
        ///<summary>
        /// Initializes a secure client using short-name referencing and the default connection settings.
        ///</summary>
        public GXDLMSSecureClient() : this(false)
        {
            Ciphering = new GXCiphering(ASCIIEncoding.ASCII.GetBytes("ABCDEFGH"));
            Settings.Cipher = Ciphering;
        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="useLogicalNameReferencing">Is Logical or short name referencing used.</param>
        public GXDLMSSecureClient(bool useLogicalNameReferencing) : this(useLogicalNameReferencing, 16, 1, Authentication.None, null, InterfaceType.HDLC)
        {

        }

        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="useLogicalNameReferencing">Is Logical or short name referencing used.</param>
        /// <param name="clientAddress">Client address. Default is 16 (0x10)</param>
        /// <param name="serverAddress">Server ID. Default is 1.</param>
        /// <param name="authentication">Authentication type. Default is None</param>
        /// <param name="password">Password if authentication is used.</param>
        /// <param name="interfaceType">Interface type. Default is general.</param>
        public GXDLMSSecureClient(bool useLogicalNameReferencing,
                                  int clientAddress, int serverAddress, Authentication authentication,
                                  string password, InterfaceType interfaceType) : base(useLogicalNameReferencing,
                                          clientAddress, serverAddress, authentication,
                                          password, interfaceType)
        {
            Ciphering = new GXCiphering(ASCIIEncoding.ASCII.GetBytes("ABCDEFGH"));
            Settings.Cipher = Ciphering;
        }

        /// <summary>
        /// Get ciphering keys as needed.
        /// </summary>
        /// <remarks>
        /// Keys are not saved and they are asked when needed to improve the security.
        /// </remarks>
        public event Action<object, GXCryptoKeyParameter> OnKeys
        {
            add
            {
                Settings.CryptoNotifier.keys += value;
            }
            remove
            {
                Settings.CryptoNotifier.keys -= value;
            }
        }

        /// <summary>
        /// Encrypt or decrypt data when needed.
        /// </summary>
        /// <remarks>
        /// Hardware Security Module can be used to improve the security.
        /// </remarks>
        public event Action<object, GXCryptoKeyParameter> OnCrypto
        {
            add
            {
                Settings.CryptoNotifier.crypto += value;
            }
            remove
            {
                Settings.CryptoNotifier.crypto -= value;
            }
        }

        /// <summary>
        /// Ciphering settings.
        /// </summary>
        public GXCiphering Ciphering
        {
            get;
            private set;
        }

        /// <summary>
        /// Used security suite.
        /// </summary>
        internal SecuritySuite SecuritySuite
        {
            get
            {
                return Settings.Cipher.SecuritySuite;
            }
            set
            {
                Settings.Cipher.SecuritySuite = value;
            }
        }

        /// <summary>
        /// Server system title.
        /// </summary>
        /// <remarks>
        /// Server system title is optional and it's used when Pre-established Application Associations is used.
        /// </remarks>
        public byte[] ServerSystemTitle
        {
            get
            {
                return Settings.PreEstablishedSystemTitle;
            }
            set
            {
                if (value != null && value.Length == 0)
                {
                    value = null;
                }
                if (value != null && value.Length != 8)
                {
                    throw new ArgumentOutOfRangeException("Invalid System Title.");
                }
                Settings.PreEstablishedSystemTitle = value;
            }
        }

        private static readonly byte[] IV = new byte[] { 0xA6, 0xA6, 0xA6, 0xA6, 0xA6, 0xA6, 0xA6, 0xA6 };

        /// <summary>
        /// Encrypt data using AES RFC3394 key-wrapping.
        /// </summary>
        /// <param name="kek">Key Encrypting Key, also known as Master key.</param>
        /// <param name="data">Data to encrypt.</param>
        /// <returns>Encrypt data.</returns>
        public static byte[] Encrypt(byte[] kek, byte[] data)
        {
            if (kek == null || (kek.Length != 16 && kek.Length != 32))
            {
                throw new ArgumentNullException("Invalid Key Encrypting Key");
            }
            if (data == null || (data.Length != 16 && data.Length != 32))
            {
                throw new ArgumentNullException("Invalid data.");
            }

            int n = data.Length / 8;
            byte[] block = new byte[data.Length + IV.Length];
            Array.Copy(IV, 0, block, 0, IV.Length);
            Array.Copy(data, 0, block, IV.Length, data.Length);
            byte[] buf = new byte[8 + IV.Length];
            using (Aes aes1 = Aes.Create())
            {
                aes1.Mode = CipherMode.ECB;
                aes1.Padding = PaddingMode.None;
                aes1.Key = kek;
                ICryptoTransform encryptor = aes1.CreateEncryptor();
                for (int j = 0; j != 6; j++)
                {
                    for (int i = 1; i <= n; i++)
                    {
                        Array.Copy(block, 0, buf, 0, IV.Length);
                        Array.Copy(block, 8 * i, buf, IV.Length, 8);
                        encryptor.TransformBlock(buf, 0, buf.Length, buf, 0);
                        int t = n * j + i;
                        for (int k = 1; t != 0; k++)
                        {
                            byte v = (byte)t;
                            buf[IV.Length - k] ^= v;
                            t = t >> 8;
                        }
                        Array.Copy(buf, 0, block, 0, 8);
                        Array.Copy(buf, 8, block, 8 * i, 8);
                    }
                }
                return block;
            }
        }

        /// <summary>
        /// Decrypt data using AES RFC3394 key-wrapping.
        /// </summary>
        /// <param name="kek">Key Encrypting Key, also known as Master key.</param>
        /// <returns>Decrypted data.</returns>
        /// <param name="input">The encrypted input bytes.</param>
        public static byte[] Decrypt(byte[] kek, byte[] input)
        {
            if (kek == null || (kek.Length != 16 && kek.Length != 32))
            {
                throw new ArgumentNullException("Invalid Key Encrypting Key");
            }
            byte[] block;
            if (input.Length > IV.Length)
            {
                block = new byte[input.Length - IV.Length];
            }
            else
            {
                block = new byte[IV.Length];
            }
            byte[] a = new byte[IV.Length];
            byte[] buf = new byte[8 + IV.Length];
            Array.Copy(input, 0, a, 0, IV.Length);
            Array.Copy(input, 0 + IV.Length, block, 0, input.Length - IV.Length);
            int n = input.Length / 8;
            n = n - 1;
            if (n == 0)
            {
                n = 1;
            }
            using (Aes aes1 = Aes.Create())
            {
                aes1.Mode = CipherMode.ECB;
                aes1.Padding = PaddingMode.None;
                aes1.Key = kek;
                ICryptoTransform decryptor = aes1.CreateDecryptor();
                for (int j = 5; j >= 0; j--)
                {
                    for (int i = n; i >= 1; i--)
                    {
                        Array.Copy(a, 0, buf, 0, IV.Length);
                        Array.Copy(block, 8 * (i - 1), buf, IV.Length, 8);
                        int t = n * j + i;
                        for (int k = 1; t != 0; k++)
                        {
                            byte v = (byte)t;
                            buf[IV.Length - k] ^= v;
                            t = t >> 8;
                        }
                        decryptor.TransformBlock(buf, 0, buf.Length, buf, 0);
                        Array.Copy(buf, 0, a, 0, 8);
                        Array.Copy(buf, 8, block, 8 * (i - 1), 8);
                    }
                }
            }
            if (!GXCommon.Compare(a, IV))
            {
                throw new ArithmeticException("AES key wrapping failed.");
            }
            return block;
        }

        /// <summary>
        /// Optional ECDSA public key certificate that is send in part of AARE.
        /// </summary>
        public GXx509Certificate ClientPublicKeyCertificate
        {
            get
            {
                return Settings.ClientPublicKeyCertificate;
            }
            set
            {
                Settings.ClientPublicKeyCertificate = value;
            }
        }

        /// <summary>
        /// Optional ECDSA public key certificate that is send in part of AARE.
        /// </summary>
        public GXx509Certificate ServerPublicKeyCertificate
        {
            get
            {
                return Settings.ServerPublicKeyCertificate;
            }
            set
            {
                Settings.ServerPublicKeyCertificate = value;
            }
        }
    }
}
