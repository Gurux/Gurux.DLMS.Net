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
#if !WINDOWS_UWP
using System.Security.Cryptography;
#endif
using Gurux.DLMS.Internal;
using Gurux.DLMS.Enums;
using System.Collections.Generic;
using Gurux.DLMS.Ecdsa;
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Ecdsa.Enums;
using Gurux.DLMS.ASN;
using System.Linq;

namespace Gurux.DLMS.Secure
{
    /// <summary>Provides DLMS authentication, AES key wrapping, and key-derivation helpers.</summary>
    internal class GXSecure
    {

        ///<summary>
        /// Prevents instantiation of the DLMS security utility.
        /// </summary>
        private GXSecure()
        {

        }

        /// <summary>Encrypts complete 16-byte blocks with AES in ECB mode without padding.</summary>
        /// <param name="data">The block-aligned plaintext.</param>
        /// <param name="secret">The authentication secret, padded with zeroes to a 16-byte AES key.</param>
        /// <returns>The encrypted blocks.</returns>
        public static byte[] AesEncrypt(byte[] data, byte[] secret)
        {
            using (Aes aes = Aes.Create())
            {
                byte[] key = new byte[16];
                Array.Copy(secret, key, secret.Length);
                aes.Mode = CipherMode.ECB;
                aes.Padding = PaddingMode.None;
                aes.Key = key;
                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                {
                    return encryptor.TransformFinalBlock(data, 0, data.Length);
                }
            }
        }

        /// <summary>Decrypts complete 16-byte blocks with AES in ECB mode without padding.</summary>
        /// <param name="data">The block-aligned ciphertext.</param>
        /// <param name="secret">The authentication secret, padded with zeroes to a 16-byte AES key.</param>
        /// <returns>The decrypted blocks.</returns>
        public static byte[] AesDecrypt(byte[] data, byte[] secret)
        {
            using (Aes aes = Aes.Create())
            {
                byte[] key = new byte[16];
                Array.Copy(secret, key, secret.Length);
                aes.Mode = CipherMode.ECB;
                aes.Padding = PaddingMode.None;
                aes.Key = key;
                using (ICryptoTransform encryptor = aes.CreateDecryptor())
                {
                    return encryptor.TransformFinalBlock(data, 0, data.Length);
                }
            }
        }


        ///<summary>
        /// Computes the high-level authentication response using the configured authentication mechanism.
        ///</summary>
        ///<param name="settings">
        ///DLMS settings.
        ///</param>
        ///<param name="cipher">Cipher.</param>
        ///<param name="ic">Invocation counter.</param>
        ///<param name="data">Text to chipher.</param>
        ///<param name="secret">Secret.</param>
        ///<returns>Chiphered text.</returns>
        internal static byte[] Secure(GXDLMSSettings settings, GXICipher cipher, UInt32 ic, byte[] data, byte[] secret)
        {
            byte[] tmp;
            if (settings.Authentication == Authentication.High)
            {
                return AesEncrypt(data, secret);
            }
            // Get server Challenge.
            GXByteBuffer challenge = new GXByteBuffer();
            // Get shared secret
            if (settings.Authentication == Authentication.HighGMAC)
            {
                challenge.Set(data);
            }
            else if (settings.Authentication == Authentication.HighSHA256 ||
                settings.Authentication == Authentication.HighECDSA)
            {
                challenge.Set(secret);
            }
            else
            {
                challenge.Set(data);
                challenge.Set(secret);
            }
            tmp = challenge.Array();
            if (settings.Authentication == Authentication.HighMD5)
            {
#if !WINDOWS_UWP
                using (MD5 md5Hash = MD5.Create())
                {
                    tmp = md5Hash.ComputeHash(tmp);
                    return tmp;
                }
#endif
            }
            else if (settings.Authentication == Authentication.HighSHA1)
            {
#if !WINDOWS_UWP
                using (SHA1 sha = SHA1.Create())
                {
                    tmp = sha.ComputeHash(tmp);
                    return tmp;
                }
#endif
            }
            else if (settings.Authentication == Authentication.HighSHA256)
            {
                //Windows UWP, IOS ad Android don't support this.
#if !WINDOWS_UWP && !__IOS__ && !__ANDROID__
                using (SHA256 sha = SHA256.Create())
                {
                    tmp = sha.ComputeHash(tmp);
                    return tmp;
                }
#endif
            }
            else if (settings.Authentication == Authentication.HighGMAC)
            {
                //SC is always Security.Authentication.
                AesGcmParameter p = new AesGcmParameter(0,
                    settings,
                    Security.Authentication,
                    cipher.SecuritySuite,
                    ic,
                    secret,
                    cipher.BlockCipherKey,
                    cipher.AuthenticationKey);
                p.Type = CountType.Tag;
                // Array() can alias the buffer when the challenge fills its capacity.
                // Authenticate it before reusing that buffer for the proof header.
                byte[] proofTag = GXSecure.EncryptAesGcm(p, tmp);
                challenge.Clear();
                //Security suite is 0.
                challenge.SetUInt8((byte)((int)Security.Authentication | (int)settings.Cipher.SecuritySuite));
                challenge.SetUInt32((UInt32)p.InvocationCounter);
                challenge.Set(proofTag);
                tmp = challenge.Array();
                return tmp;
            }
#if !WINDOWS_UWP
            else if (settings.Authentication == Authentication.HighECDSA)
            {
                GXPrivateKey key = settings.Cipher.SigningKeyPair.Value;
                GXPublicKey pub = settings.Cipher.SigningKeyPair.Key;
                if (key == null)
                {
                    key = (GXPrivateKey)settings.GetKey(CertificateType.DigitalSignature, settings.Cipher.SystemTitle, true);
                    settings.Cipher.KeyAgreementKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(pub, key);
                }
                if (pub == null)
                {
                    pub = (GXPublicKey)settings.GetKey(CertificateType.DigitalSignature, settings.SourceSystemTitle, false);
                    settings.Cipher.KeyAgreementKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(pub, key);
                }
                if (key == null)
                {
                    throw new ArgumentNullException("Signing key is not set.");
                }
                System.Diagnostics.Debug.WriteLine("Private signed key: " + key.ToHex());
                System.Diagnostics.Debug.WriteLine("Public signed key: " + key.GetPublicKey().ToHex());
                GXEcdsa sig = new GXEcdsa(key);
                data = sig.Sign(secret);
            }
#endif //!WINDOWS_UWP
            return data;
        }

        ///<summary>
        ///Generates challenge.
        ///</summary>
        ///<param name="authentication">Used authentication.</param>
        ///<param name="size">Challenge size. Random if it's zero.</param>
        ///<returns>
        ///Generated challenge.
        ///</returns>
        public static byte[] GenerateChallenge(Authentication authentication, byte size)
        {
            Random r = new Random();
            int len = size;
            if (size == 0 ||
                (size == 16 && authentication == Authentication.HighECDSA))
            {
                if (authentication == Authentication.HighECDSA)
                {
                    len = r.Next(32) + 32;
                }
                else
                {
                    len = r.Next(57) + 8;
                }
            }
            byte[] result = new byte[len];
            for (int pos = 0; pos != len; ++pos)
            {
                result[pos] = (byte)r.Next(0x7A);
            }
            return result;
        }

        /// <summary>
        /// Derives key material from a shared secret and context information using the suite-specific hash.
        /// </summary>
        /// <remarks>
        /// GB: Table 18 � Cryptographic algorithm ID-s
        /// </remarks>
        /// <param name="securitySuite">Used security suite.</param>
        /// <param name="z">Shared Secret.</param>
        /// <param name="algorithmID">Algorithm ID.</param>
        /// <param name="partyUInfo">Sender system title.</param>
        /// <param name="partyVInfo">Receiver system title.</param>
        /// <param name="suppPubInfo">Not used in DLMS.</param>
        /// <param name="suppPrivInfo">Not used in DLMS.</param>
        /// <returns>The derived key material.</returns>
#if !WINDOWS_UWP
        public static byte[] GenerateKDF(
                SecuritySuite securitySuite,
                byte[] z,
                AlgorithmId algorithmID,
                byte[] partyUInfo,
                byte[] partyVInfo,
                byte[] suppPubInfo,
                byte[] suppPrivInfo)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.Set(new byte[] { 0x60, 0x85, 0x74, 0x05, 0x08, 0x03, (byte)algorithmID });
            bb.Set(partyUInfo);
            bb.Set(partyVInfo);
            if (suppPubInfo != null)
            {
                bb.Set(suppPubInfo);
            }
            if (suppPrivInfo != null)
            {
                bb.Set(suppPrivInfo);
            }
            return GenerateKDF(securitySuite, z, bb.Array());
        }

        /// <summary>
        /// Derives key material from a shared secret and context information using the suite-specific hash.
        /// </summary>
        /// <param name="securitySuite">Security suite.</param>
        /// <param name="z">z Shared Secret.</param>
        /// <param name="otherInfo">Other info.</param>
        /// <returns>The derived key material.</returns>
        public static byte[] GenerateKDF(SecuritySuite securitySuite, byte[] z, byte[] otherInfo)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt32(1);
            bb.Set(z);
            bb.Set(otherInfo);
            if (securitySuite == SecuritySuite.Suite1)
            {
                using (SHA256 sha = SHA256.Create())
                {
                    return sha.ComputeHash(bb.Array());
                }
            }
            else if (securitySuite == SecuritySuite.Suite2)
            {
                using (SHA384 sha = SHA384.Create())
                {
                    return sha.ComputeHash(bb.Array());
                }
            }
            else
            {
                throw new ArgumentOutOfRangeException("Invalid security suite.");
            }
        }
#endif //!WINDOWS_UWP

        /// <summary>
        /// Get Ephemeral Public Key Signature.
        /// </summary>
        /// <param name="keyId">Key ID.</param>
        /// <param name="ephemeralKey">Ephemeral key.</param>
        /// <returns>Ephemeral Public Key Signature.</returns>
        public static byte[] GetEphemeralPublicKeyData(int keyId,
                GXPublicKey ephemeralKey)
        {
            GXBitString tmp = (GXBitString)((GXAsn1Sequence)GXAsn1Converter.FromByteArray(ephemeralKey.ToEncoded()))[1];
            // Ephemeral public key client
            GXByteBuffer epk = new GXByteBuffer(tmp.Value);
            // First byte is 4 and that is not used. We can override it.
            epk.Data[0] = (byte)keyId;
            return epk.Array();
        }

        /// <summary>
        /// Get Ephemeral Public Key Signature.
        /// </summary>
        /// <param name="keyId">Key ID.</param>
        /// <param name="ephemeralKey">Ephemeral key.</param>
        /// <param name="signKey">Private Key.</param>
        /// <returns>Ephemeral Public Key Signature.</returns>
#if !WINDOWS_UWP
        public static byte[] GetEphemeralPublicKeySignature(
            int keyId,
                GXPublicKey ephemeralKey,
                GXPrivateKey signKey)
        {
            byte[] epk = GetEphemeralPublicKeyData(keyId, ephemeralKey);
            // Add ephemeral public key signature.
            GXEcdsa c = new GXEcdsa(signKey);
            byte[] sign = c.Sign(epk);
            return sign;
        }

        /// <summary>
        /// Validate ephemeral public key signature.
        /// </summary>
        /// <param name="data">Data to validate.</param>
        /// <param name="sign">Sign</param>
        /// <param name="publicSigningKey">Public Signing key from other party.</param>
        /// <returns>Is verify succeeded.</returns>
        public static bool ValidateEphemeralPublicKeySignature(
            byte[] data,
            byte[] sign,
            GXPublicKey publicSigningKey)
        {
            GXEcdsa c = new GXEcdsa(publicSigningKey);
            bool ret = c.Verify(sign, data);
            if (!ret)
            {
                System.Diagnostics.Debug.WriteLine("Data:" + GXCommon.ToHex(data, true));
                System.Diagnostics.Debug.WriteLine("Sign:" + GXCommon.ToHex(sign, true));
            }
            return ret;
        }
#endif //!WINDOWS_UWP

        /// <summary>Encrypts or authenticates plaintext and constructs the requested DLMS ciphering output.</summary>
        /// <param name="param">The security level, keys, nonce fields, and output selection.</param>
        /// <param name="plainText">The plaintext message bytes.</param>
        /// <returns>The ciphered data, tag, or complete packet selected by the parameters.</returns>
        static public byte[] EncryptAesGcm(AesGcmParameter param, byte[] plainText)
        {
            System.Diagnostics.Debug.WriteLine("Encrypt settings: " + param.ToString());
            param.CountTag = null;
            GXByteBuffer data = new GXByteBuffer();
            byte tag = (byte)((byte)param.Security | (byte)param.SecuritySuite);
            if (param.Broadcast)
            {
                tag |= 0x40;
            }
            if (param.Compression)
            {
                tag |= 0x80;
            }
            if (param.Type == CountType.Packet)
            {
                data.SetUInt8(tag);
            }
            byte[] ciphertext = null;
            byte[] tmp = BitConverter.GetBytes((UInt32)param.InvocationCounter).Reverse().ToArray();
            //If external Hardware Security Module is used.
            if (param.Settings != null)
            {
                CryptoKeyType keyType;
                switch (param.Security)
                {
                    case Security.Authentication:
                        keyType = CryptoKeyType.Authentication;
                        break;
                    case Security.Encryption:
                        keyType = CryptoKeyType.BlockCipher;
                        break;
                    case Security.AuthenticationEncryption:
                        keyType = CryptoKeyType.Authentication | CryptoKeyType.BlockCipher;
                        break;
                    default:
                        throw new ArgumentOutOfRangeException("Security");
                }
                ciphertext = param.Settings.Crypt(CertificateType.DigitalSignature, plainText, true, keyType);
            }
            if (ciphertext != null)
            {
                data.Set(tmp);
                if (param.Security == Security.Authentication)
                {
                    data.Set(plainText);
                }
                data.Set(ciphertext);
                return data.Array();
            }

            GXGMac gmac = new GXGMac(param.AuthenticationKey, param.BlockCipherKey, param.SystemTitle, (UInt32)param.InvocationCounter, param.GeneralHeader);
            ciphertext = gmac.Encrypt(plainText, tag);
            if (param.Security == Security.Authentication)
            {
                if (param.Type == CountType.Packet)
                {
                    data.Set(tmp);
                    param.CountTag = ciphertext;
                }
                if ((param.Type & CountType.Data) != 0)
                {
                    data.Set(plainText);
                }
                if ((param.Type & CountType.Tag) != 0)
                {
                    data.Set(ciphertext);
                }
            }
            else if (param.Security == Security.Encryption)
            {
                if (param.Type == CountType.Packet)
                {
                    data.Set(tmp);
                }
                data.Set(ciphertext);
            }
            else if (param.Security == Security.AuthenticationEncryption)
            {
                if (param.Type == CountType.Packet)
                {
                    data.Set(tmp);
                }
                if ((param.Type & CountType.Data) != 0)
                {
                    data.Set(ciphertext);
                }
                if ((param.Type & CountType.Tag) != 0)
                {
                    data.Set(param.CountTag);
                }
            }
            else
            {
                throw new ArgumentOutOfRangeException("security");
            }
            if (param.Type == CountType.Packet)
            {
                GXByteBuffer tmp2 = new GXByteBuffer((ushort)(10 + data.Size));
                tmp2.SetUInt8(param.Tag);
                if (param.Tag == (int)Command.GeneralGloCiphering ||
                    param.Tag == (int)Command.GeneralDedCiphering ||
                    param.Tag == (int)Command.DataNotification)
                {
                    if (!param.IgnoreSystemTitle)
                    {
                        GXCommon.SetObjectCount(param.SystemTitle.Length, tmp2);
                        tmp2.Set(param.SystemTitle);
                    }
                    else
                    {
                        tmp2.SetUInt8(0);
                    }
                }
                GXCommon.SetObjectCount(data.Size, tmp2);
                tmp2.Set(data.Array());
                return tmp2.Array();
            }
            byte[] crypted = data.Array();
            System.Diagnostics.Debug.WriteLine("Crypted: " + GXCommon.ToHex(crypted, true));
            return crypted;
        }

        /// <summary>
        /// Compares the first 12 bytes of two authentication tags.
        /// </summary>
        /// <param name="tag1">The first authentication tag.</param>
        /// <param name="tag2">The second authentication tag.</param>
        /// <returns>True if all 12 authentication-tag bytes match; otherwise, false.</returns>
        private static bool TagsEquals(byte[] tag1, byte[] tag2)
        {
            for (int pos = 0; pos != 12; ++pos)
            {
                if (tag1[pos] != tag2[pos])
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>Reads a bounded field in a general-signing envelope.</summary>
        private static byte[] ReadSignedField(GXByteBuffer data, int minimum, int maximum)
        {
            int start = data.Position;
            int length = GXCommon.GetObjectCount(data);
            if (length < minimum || length > maximum || length > data.Available ||
                data.Position - start != GXCommon.GetObjectCountSizeInBytes(length) ||
                (length == 0x80 && data.Data[start] == 0x80))
            {
                throw new ArgumentException("Invalid general-signing field length.");
            }
            byte[] result = new byte[length];
            data.Get(result);
            return result;
        }

        private static void CheckGeneralSigningPolicy(GXDLMSSettings settings, Security security)
        {
            SecurityPolicy authentication = SecurityPolicy.Authenticated |
                (settings.IsServer ? SecurityPolicy.AuthenticatedRequest : SecurityPolicy.AuthenticatedResponse);
            SecurityPolicy encryption = SecurityPolicy.Encrypted |
                (settings.IsServer ? SecurityPolicy.EncryptedRequest : SecurityPolicy.EncryptedResponse);
            SecurityPolicy policy = settings.Cipher.SecurityPolicy;
            if (((policy & authentication) != 0 && (security & Security.Authentication) == 0) ||
                ((policy & encryption) != 0 && (security & Security.Encryption) == 0))
            {
                throw new GXDLMSExceptionResponse(ExceptionStateError.ServiceNotAllowed,
                    ExceptionServiceError.DecipheringError, 0);
            }
        }

        /// <summary>Verifies the envelope and returns the bounded ciphered body when present.</summary>
        private static GXByteBuffer VerifyGeneralSigning(AesGcmParameter p, GXByteBuffer data)
        {
            int headerStart = data.Position;
            byte[] transaction = ReadSignedField(data, 0, 8);
            byte[] originator = ReadSignedField(data, 8, 8);
            byte[] recipient = ReadSignedField(data, 8, 8);
            byte[] dateTime = ReadSignedField(data, 0, 12);
            if (dateTime.Length != 0 && dateTime.Length != 12)
            {
                throw new ArgumentException("Invalid general-signing date-time length.");
            }
            byte[] otherInformation = ReadSignedField(data, 0, data.Available);
            int headerLength = data.Position - headerStart;
            byte[] content = ReadSignedField(data, 1, data.Available);
            byte[] signature = ReadSignedField(data, 64, 96);
            if (data.Available != 0 || (signature.Length != 64 && signature.Length != 96))
            {
                throw new ArgumentException("Invalid general-signing signature length.");
            }

            GXICipher cipher = p.Settings.Cipher;
            SecuritySuite suite = signature.Length == 64 ? SecuritySuite.Suite1 : SecuritySuite.Suite2;
            if (p.Xml == null)
            {
                byte[] expectedOriginator = p.SystemTitle ?? p.Settings.SourceSystemTitle ?? cipher.RecipientSystemTitle;
                if (cipher.SecuritySuite != suite ||
                    (expectedOriginator != null && !GXCommon.Compare(expectedOriginator, originator)) ||
                    !GXCommon.Compare(cipher.SystemTitle, recipient))
                {
                    throw new GXDLMSCipherException("General-signing suite or system titles do not match the connection.");
                }
            }

            GXPublicKey peer = cipher.SigningKeyPair.Key;
            if (peer == null && p.Settings.CryptoNotifier != null)
            {
                peer = (GXPublicKey)p.Settings.GetKey(CertificateType.DigitalSignature, originator, false);
            }
            bool verified = false;
#if !WINDOWS_UWP
            if (peer != null && peer.Scheme == (suite == SecuritySuite.Suite1 ? Ecc.P256 : Ecc.P384) &&
                (peer.SystemTitle == null || GXCommon.Compare(peer.SystemTitle, originator)))
            {
                // The encoded header and content are signed without the content length.
                GXByteBuffer preimage = new GXByteBuffer();
                preimage.Set(data.Data, headerStart, headerLength);
                preimage.Set(content);
                verified = new GXEcdsa(peer).Verify(signature, preimage.Array());
            }
#endif
            if (!verified)
            {
                const string error = "Failed to verify general-signing signature with the peer key.";
                if (p.Xml == null)
                {
                    throw new GXDLMSCipherException(error);
                }
                p.Xml.AppendComment(error);
            }

            GXByteBuffer ciphered = null;
            Security security = Security.None;
            if (GXDLMS.IsCiphered(content[0]))
            {
                ciphered = new GXByteBuffer(content) { Position = 1 };
                int length = GXCommon.GetObjectCount(ciphered);
                if (length < 6 || length != ciphered.Available)
                {
                    throw new ArgumentException("Invalid general-signing ciphered content length.");
                }
                byte control = ciphered.GetUInt8(ciphered.Position);
                security = (Security)(control & 0x30);
                if (security == Security.None || (control & 0x03) != (byte)suite ||
                    ((security & Security.Authentication) != 0 && length < 18))
                {
                    throw new ArgumentException("Invalid general-signing security control.");
                }
            }
            if (p.Xml == null)
            {
                CheckGeneralSigningPolicy(p.Settings, security);
            }

            ulong transactionId = 0;
            foreach (byte value in transaction)
            {
                transactionId = (transactionId << 8) | value;
            }
            p.TransactionId = transactionId;
            p.SystemTitle = originator;
            p.RecipientSystemTitle = recipient;
            p.DateTime = dateTime.Length == 0 ? null : dateTime;
            p.OtherInformation = otherInformation.Length == 0 ? null : otherInformation;
            p.CipheredContent = content;
            p.Signature = signature;
            p.SecuritySuite = suite;
            p.Security = security;
            p.GeneralHeader = null;
            p.Broadcast = false;
            p.Compression = false;
            if (ciphered == null)
            {
                p.InvocationCounter = 0;
            }
            if (p.Xml != null)
            {
                p.Xml.AppendLine(TranslatorTags.TransactionId, null, p.Xml.IntegerToHex(transactionId, 16, true));
                p.Xml.AppendLine(TranslatorTags.OriginatorSystemTitle, null, GXCommon.ToHex(originator, false));
                p.Xml.AppendLine(TranslatorTags.RecipientSystemTitle, null, GXCommon.ToHex(recipient, false));
                p.Xml.AppendLine(TranslatorTags.DateTime, null, GXCommon.ToHex(p.DateTime, false));
                p.Xml.AppendLine(TranslatorTags.OtherInformation, null, GXCommon.ToHex(p.OtherInformation, false));
            }
            return ciphered;
        }

        /// <summary>
        /// Decrypt data.
        /// </summary>
        /// <param name="p">Decryption parameters</param>
        /// <returns>Decrypted data.</returns>
        /// <param name="data">The encoded data buffer.</param>
        public static byte[] DecryptAesGcm(AesGcmParameter p, GXByteBuffer data)
        {
            if (data == null || data.Size < 2)
            {
                throw new ArgumentOutOfRangeException("cryptedData");
            }
            byte[] tmp;
            int len;
            byte[] expectedOriginator = p.SystemTitle;
            Signing? receivedSigning = null;
            int start = data.Position;
            Command cmd = (Command)data.GetUInt8();
            if (cmd == Command.GeneralSigning)
            {
                GXByteBuffer ciphered;
                try
                {
                    ciphered = VerifyGeneralSigning(p, data);
                }
                catch
                {
                    data.Position = start;
                    throw;
                }
                if (ciphered == null)
                {
                    return p.CipheredContent;
                }
                data = ciphered;
            }
            p.GeneralHeader = null;
            switch (cmd)
            {
                case Command.GeneralGloCiphering:
                case Command.GeneralDedCiphering:
                    len = GXCommon.GetObjectCount(data);
                    if (len != 0)
                    {
                        p.SystemTitle = new byte[len];
                        data.Get(p.SystemTitle);
                        if (p.Xml != null && p.Xml.Comments)
                        {
                            p.Xml.AppendComment(GXCommon.SystemTitleToString(Standard.DLMS, p.SystemTitle, true));
                        }
                    }
                    if (p.SystemTitle == null || p.SystemTitle.Length != 8)
                    {
                        if (p.Xml == null)
                        {
                            throw new ArgumentNullException("Invalid sender system title.");
                        }
                        else
                        {
                            p.Xml.AppendComment("Invalid sender system title.");
                        }
                    }
                    break;
                case Command.GeneralCiphering:
                case Command.GloInitiateRequest:
                case Command.GloInitiateResponse:
                case Command.GloReadRequest:
                case Command.GloReadResponse:
                case Command.GloWriteRequest:
                case Command.GloWriteResponse:
                case Command.GloGetRequest:
                case Command.GloGetResponse:
                case Command.GloSetRequest:
                case Command.GloSetResponse:
                case Command.GloMethodRequest:
                case Command.GloMethodResponse:
                case Command.GloEventNotification:
                case Command.DedInitiateRequest:
                case Command.DedInitiateResponse:
                case Command.DedGetRequest:
                case Command.DedGetResponse:
                case Command.DedSetRequest:
                case Command.DedSetResponse:
                case Command.DedMethodRequest:
                case Command.DedMethodResponse:
                case Command.DedEventNotification:
                case Command.DedReadRequest:
                case Command.DedReadResponse:
                case Command.DedWriteRequest:
                case Command.DedWriteResponse:
                case Command.GloConfirmedServiceError:
                case Command.DedConfirmedServiceError:
                case Command.GeneralSigning:
                    break;
                default:
                    throw new ArgumentOutOfRangeException("cryptedData");
            }
            int value = 0;
            KeyValuePair<GXPublicKey, GXPrivateKey> kp = new KeyValuePair<GXPublicKey, GXPrivateKey>(null, null);
            GXPrivateKey key = null;
            GXPublicKey pub = null;
            GXByteBuffer transactionId = null;
            if (cmd == Command.GeneralCiphering)
            {
                int generalHeaderStart = data.Position;
                transactionId = new GXByteBuffer();
                len = GXCommon.GetObjectCount(data);
                if (len < 0 || len > 8 || len > data.Available) throw new ArgumentException("Invalid transaction ID length.");
                if (len != 0)
                {
                    GXCommon.SetObjectCount(len, transactionId);
                    transactionId.Set(data, len);
                    p.TransactionId = 0;
                    for (int pos = 1; pos != transactionId.Size; ++pos)
                    {
                        p.TransactionId = (p.TransactionId << 8) | transactionId.Data[pos];
                    }
                }
                else
                {
                    p.TransactionId = 0;
                }
                len = GXCommon.GetObjectCount(data);
                if (len != 8 || len > data.Available)
                {
                    throw new ArgumentException("Invalid originator system title length.");
                }
                if (len != 0)
                {
                    tmp = new byte[len];
                    data.Get(tmp);
                    p.SystemTitle = tmp;
                }
                if (p.SystemTitle == null || p.SystemTitle.Length != 8)
                {
                    if (p.Xml == null)
                    {
                        throw new ArgumentNullException("Invalid sender system title.");
                    }
                    else
                    {
                        p.Xml.AppendComment("Invalid sender system title.");
                    }
                }
                len = GXCommon.GetObjectCount(data);
                if (len != 8 || len > data.Available)
                {
                    throw new ArgumentException("Invalid recipient system title length.");
                }
                tmp = new byte[len];
                data.Get(tmp);
                p.RecipientSystemTitle = tmp;
                // Get date time.
                len = GXCommon.GetObjectCount(data);
                if (len < 0 || len > 12 || len > data.Available)
                {
                    throw new ArgumentException("Invalid date-time length.");
                }
                if (len != 0)
                {
                    tmp = new byte[len];
                    data.Get(tmp);
                    p.DateTime = tmp;
                }
                // other-information is an A-XDR OCTET STRING, including long lengths.
                len = GXCommon.GetObjectCount(data);
                if (len < 0 || len > data.Available)
                {
                    throw new ArgumentException("Invalid other-information length.");
                }
                if (len != 0)
                {
                    tmp = new byte[len];
                    data.Get(tmp);
                    p.OtherInformation = tmp;
                }
                if (cmd == Command.GeneralCiphering)
                {
                    p.GeneralHeader = data.SubArray(generalHeaderStart, data.Position - generalHeaderStart);
                    if (p.Xml == null &&
                        ((expectedOriginator != null && !GXCommon.Compare(expectedOriginator, p.SystemTitle)) ||
                         (expectedOriginator == null && p.Settings.SourceSystemTitle != null && !GXCommon.Compare(p.Settings.SourceSystemTitle, p.SystemTitle)) ||
                         p.Settings.Cipher.SystemTitle == null ||
                         !GXCommon.Compare(p.Settings.Cipher.SystemTitle, p.RecipientSystemTitle)))
                    {
                        throw new System.Security.Cryptography.CryptographicException("General-ciphering system titles do not match the configured peer and recipient.");
                    }
                    int keyInfoPresent = data.GetUInt8();
                    if (keyInfoPresent != 0 && keyInfoPresent != 1)
                    {
                        throw new ArgumentException("Invalid KeyInfo presence flag.");
                    }
                    int keyChoice = keyInfoPresent == 0 ? -1 : data.GetUInt8();
                    if (keyChoice == 0)
                    {
                        int keyId = data.GetUInt8();
                        if (keyId != 0 && keyId != 1)
                        {
                            throw new ArgumentException("Invalid identified-key ID.");
                        }
                        p.BlockCipherKey = keyId == 0 ? p.Settings.Cipher.BlockCipherKey : p.Settings.Cipher.BroadcastBlockCipherKey;
                    }
                    else if (keyChoice == 1)
                    {
                        if (data.GetUInt8() != 0)
                        {
                            throw new ArgumentException("Invalid wrapped-key ID.");
                        }
                        len = GXCommon.GetObjectCount(data);
                        int keySize = p.Settings.Cipher.SecuritySuite == SecuritySuite.Suite2 ? 32 : 16;
                        if (len != keySize + 8 || len > data.Available || p.Settings.Kek == null || p.Settings.Kek.Length != keySize)
                        {
                            throw new ArgumentException("Invalid wrapped-key length or KEK.");
                        }
                        byte[] wrapped = new byte[len];
                        data.Get(wrapped);
                        p.BlockCipherKey = GXDLMSSecureClient.Decrypt(p.Settings.Kek, wrapped);
                    }
                    else if (keyChoice == 2)
                    {
                        if (GXCommon.GetObjectCount(data) != 1)
                        {
                            throw new ArgumentException("Invalid key parameters.");
                        }
                        value = data.GetUInt8();
                        if (value != 1 && value != 2)
                        {
                            throw new ArgumentException("Unsupported key agreement scheme.");
                        }
                    }
                    else if (keyChoice != -1)
                    {
                        throw new ArgumentException("Invalid key information choice.");
                    }
                    p.KeyParameters = value;
                    if (value == (int)KeyAgreementScheme.OnePassDiffieHellman)
                    {
                        //Update security because server needs it and client when push message is received.
                        receivedSigning = Signing.OnePassDiffieHellman;
                        // key-ciphered-data
                        len = GXCommon.GetObjectCount(data);
                        int coordinateSize = p.Settings.Cipher.SecuritySuite == SecuritySuite.Suite2 ? 48 : 32;
                        if (len != 4 * coordinateSize || len > data.Available)
                        {
                            throw new ArgumentException("Invalid ephemeral public key or signature length.");
                        }
                        GXByteBuffer bb = new GXByteBuffer();
                        bb.Set(data, len);
                        if (p.Xml != null)
                        {
                            p.KeyCipheredData = bb.Array();
                        }
                        GXPublicKey signingKey = p.Settings.Cipher.SigningKeyPair.Key;
                        if (signingKey == null)
                        {
                            signingKey = (GXPublicKey)p.Settings.GetKey(CertificateType.DigitalSignature, p.SystemTitle, false);
                        }
                        GXByteBuffer signedEphemeral = new GXByteBuffer();
                        signedEphemeral.SetUInt8((byte)value);
                        signedEphemeral.Set(bb.Data, 0, 2 * coordinateSize);
                        if (signingKey == null ||
                            (signingKey.SystemTitle != null && !GXCommon.Compare(signingKey.SystemTitle, p.SystemTitle)) ||
                            !ValidateEphemeralPublicKeySignature(
                            signedEphemeral.Array(), bb.SubArray(2 * coordinateSize, 2 * coordinateSize), signingKey))
                        {
                            throw new System.Security.Cryptography.CryptographicException("Invalid ephemeral public key signature.");
                        }
                        key = p.Settings.Cipher.KeyAgreementKeyPair.Value;
                        if (key == null)
                        {
                            key = (GXPrivateKey)p.Settings.GetKey(CertificateType.KeyAgreement, p.RecipientSystemTitle, true);
                        }
                        signedEphemeral.Data[0] = 4; // Uncompressed point, retaining both complete coordinates.
                        kp = new KeyValuePair<GXPublicKey, GXPrivateKey>(
                            GXPublicKey.FromRawBytes(signedEphemeral.Array()), key);
                    }
                    else if (value == (int)KeyAgreementScheme.StaticUnifiedModel)
                    {
                        //Update security because server needs it and client when push message is received.
                        receivedSigning = Signing.StaticUnifiedModel;
                        len = GXCommon.GetObjectCount(data);
                        if (len != 0)
                        {
                            throw new ArgumentException("Invalid key parameters");
                        }
                        kp = p.Settings.Cipher.KeyAgreementKeyPair;
                        if (kp.Key == null)
                        {
                            pub = (GXPublicKey)p.Settings.GetKey(CertificateType.KeyAgreement, p.SystemTitle, false);
                        }
                        else
                        {
                            pub = p.Settings.Cipher.KeyAgreementKeyPair.Key;
                        }
                        if (kp.Value == null)
                        {
                            key = (GXPrivateKey)p.Settings.GetKey(CertificateType.KeyAgreement, p.RecipientSystemTitle, true);
                        }
                        else
                        {
                            key = p.Settings.Cipher.KeyAgreementKeyPair.Value;
                        }
                        if (kp.Key == null || kp.Value == null)
                        {
                            kp = p.Settings.Cipher.KeyAgreementKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(pub, key);
                        }
                    }
                }
            }
            if (cmd == Command.GeneralSigning)
            {
                len = data.Available;
            }
            else
            {
                len = GXCommon.GetObjectCount(data);
                if (len > data.Available || (cmd == Command.GeneralCiphering && p.Xml == null && len != data.Available))
                {
                    throw new Exception("Invalid ciphered content length.");
                }
                p.CipheredContent = data.SubArray(data.Position, len);
            }

            byte sc = data.GetUInt8();
            p.SecuritySuite = (SecuritySuite)(sc & 0x3);
            if (p.Xml == null && p.SecuritySuite != p.Settings.Cipher.SecuritySuite)
            {
                //If client try to connect with wrong security suite version.
                throw new GXDLMSExceptionResponse(ExceptionStateError.ServiceNotAllowed,
                        ExceptionServiceError.DecipheringError, 0);
            }
            p.Security = (Security)(sc & 0x30);
            if (cmd == Command.GeneralCiphering && p.Xml == null &&
                (p.Security == Security.None || (sc & 0x40) != 0))
            {
                throw new ArgumentException("Invalid general-ciphering security control.");
            }
            if ((sc & 0x80) != 0)
            {
                System.Diagnostics.Debug.WriteLine("Compression is used.");
                p.Compression = true;
            }
            if ((sc & 0x40) != 0)
            {
                System.Diagnostics.Debug.WriteLine("Broacast is used.");
                if (p.Xml == null && p.Settings.Cipher.BroadcastBlockCipherKey == null)
                {
                    throw new GXDLMSExceptionResponse(ExceptionStateError.ServiceNotAllowed,
                                ExceptionServiceError.DecipheringError, 0);
                }
                p.Broadcast = true;
                p.BlockCipherKey = p.Settings.Cipher.BroadcastBlockCipherKey;
            }
            if ((sc & 0x20) != 0)
            {
                System.Diagnostics.Debug.WriteLine("Encryption is applied.");
            }
            if ((sc & 0x10) != 0)
            {
                System.Diagnostics.Debug.WriteLine("Authentication is applied.");
            }
            if (value != 0 && p.Xml != null && kp.Key == null)
            {
                return p.CipheredContent;
            }
#if !WINDOWS_UWP
            if (value == (int)KeyAgreementScheme.OnePassDiffieHellman)
            {
                GXEcdsa c = new GXEcdsa(kp.Value);
                //Get Ephemeral signing key and verify it.
                byte[] z = c.GenerateSecret(kp.Key);
                System.Diagnostics.Debug.WriteLine("Private agreement key: " + kp.Value.ToHex());
                System.Diagnostics.Debug.WriteLine("Public ephemeral key: " + kp.Key.ToHex());
                System.Diagnostics.Debug.WriteLine("Shared secret:" + GXCommon.ToHex(z, true));
                GXByteBuffer kdf = new GXByteBuffer();
                kdf.Set(GXSecure.GenerateKDF(p.SecuritySuite, z,
                    p.SecuritySuite == SecuritySuite.Suite1 ? AlgorithmId.AesGcm128 : AlgorithmId.AesGcm256,
                    p.SystemTitle,
                    p.RecipientSystemTitle,
                    null, null));
                System.Diagnostics.Debug.WriteLine("KDF:" + kdf.ToString());
                p.BlockCipherKey = kdf.SubArray(0, p.SecuritySuite == SecuritySuite.Suite2 ? 32 : 16);

            }
            else if (value == (int)KeyAgreementScheme.StaticUnifiedModel)
            {
                GXEcdsa c = new GXEcdsa(kp.Value);
                byte[] z = c.GenerateSecret(kp.Key);
                System.Diagnostics.Debug.WriteLine("Private agreement key: " + kp.Value.ToHex());
                System.Diagnostics.Debug.WriteLine("Public agreement key: " + kp.Key.ToHex());
                System.Diagnostics.Debug.WriteLine("Shared secret:" + GXCommon.ToHex(z, true));
                GXByteBuffer kdf = new GXByteBuffer();
                kdf.Set(GXSecure.GenerateKDF(p.SecuritySuite, z,
                    p.SecuritySuite == SecuritySuite.Suite1 ? AlgorithmId.AesGcm128 : AlgorithmId.AesGcm256,
                    p.SystemTitle,
                    transactionId.Array(),
                    p.RecipientSystemTitle,
                    null));
                System.Diagnostics.Debug.WriteLine("KDF: " + kdf.ToString());
                System.Diagnostics.Debug.WriteLine("Authentication key: " + GXCommon.ToHex(p.AuthenticationKey, true));
                p.BlockCipherKey = kdf.SubArray(0, p.SecuritySuite == SecuritySuite.Suite2 ? 32 : 16);
            }
#endif //!WINDOWS_UWP
            if (p.Xml == null && value != 0 && kp.Key == null)
            {
                throw new ArgumentOutOfRangeException("Invalid Key-id value.");
            }
            UInt32 invocationCounter = 0;
            if (p.Security != Security.None)
            {
                invocationCounter = data.GetUInt32();
            }
            if (cmd == Command.GeneralCiphering && invocationCounter == UInt32.MaxValue)
            {
                throw new ArgumentOutOfRangeException("invocationCounter", "General-ciphering invocation counter is exhausted.");
            }
            if (cmd == Command.GeneralSigning && p.Xml == null && p.Settings.InvocationCounter == null &&
                p.Settings.ExpectedInvocationCounter != 0 && invocationCounter < p.Settings.ExpectedInvocationCounter)
            {
                throw new GXDLMSCipherException("The signed invocation counter is lower than the required receive counter.");
            }
            if (p.Settings != null && p.Settings.InvocationCounter != null)
            {
                if (invocationCounter < Convert.ToUInt64(p.Settings.InvocationCounter.Value))
                {
                    throw new GXDLMSExceptionResponse(ExceptionStateError.ServiceNotAllowed,
                            ExceptionServiceError.InvocationCounterError, p.Settings.InvocationCounter.Value);
                }
                // General protection commits receive state after authentication succeeds.
                if (!p.DeferInvocationCounterUpdate && cmd != Command.GeneralCiphering && cmd != Command.GeneralSigning)
                {
                    p.Settings.InvocationCounter.Value = invocationCounter;
                }
            }
            p.InvocationCounter = invocationCounter;

            if (p.AuthenticationKey == null || p.BlockCipherKey == null)
            {
                if (p.Settings.CryptoNotifier == null ||
                    p.Settings.CryptoNotifier.keys == null)
                {
                    throw new Exception("Failed to get the block cipher key.");
                }
                GXCryptoKeyParameter args = new GXCryptoKeyParameter()
                {
                    InvocationCounter = invocationCounter,
                    SystemTitle = p.SystemTitle,
                    SecuritySuite = p.SecuritySuite
                };
                if (p.BlockCipherKey == null)
                {
                    args.KeyType |= CryptoKeyType.BlockCipher;
                }
                if (p.AuthenticationKey == null)
                {
                    args.KeyType |= CryptoKeyType.Authentication;
                }
                p.Settings.CryptoNotifier.keys(p.Settings.CryptoNotifier, args);
                if (p.BlockCipherKey == null)
                {
                    if (args.BlockCipherKey == null || (
                        args.BlockCipherKey.Length != 16 && args.BlockCipherKey.Length != 32))
                    {
                        throw new Exception("Invalid Block cipher key.");
                    }
                    p.BlockCipherKey = args.BlockCipherKey;
                }
                if (p.AuthenticationKey == null)
                {
                    if (args.AuthenticationKey == null || (
                        args.AuthenticationKey.Length != 16 && args.AuthenticationKey.Length != 32))
                    {
                        throw new Exception("Invalid authentication key.");
                    }
                    p.AuthenticationKey = args.AuthenticationKey;
                }
            }
            System.Diagnostics.Debug.WriteLine("Decrypt settings: " + p.ToString());
            System.Diagnostics.Debug.WriteLine("Encrypted: " + GXCommon.ToHex(data.Data,
                    false, data.Position, data.Size - data.Position));
            byte[] tag = new byte[12];
            byte[] encryptedData;
            int length;
            if (p.Security == Security.Authentication)
            {
                length = len - 12 - 5;
                encryptedData = new byte[length];
                data.Get(encryptedData);
                data.Get(tag);
                // Check tag.
                EncryptAesGcm(p, encryptedData);
                if (!TagsEquals(tag, p.CountTag))
                {
                    if (p.Xml == null)
                    {
                        throw new GXDLMSCipherException("Decrypt failed. Invalid authentication tag.");
                    }
                    else
                    {
                        p.Xml.AppendComment("Decrypt failed. Invalid authentication tag.");
                    }
                }
                if (cmd == Command.GeneralCiphering && p.Xml == null)
                {
                    if (p.Settings.InvocationCounter != null) p.Settings.InvocationCounter.Value = invocationCounter + 1;
                    if (receivedSigning.HasValue) p.Settings.Cipher.Signing = receivedSigning.Value;
                }
                else if (cmd == Command.GeneralSigning && p.Xml == null)
                {
                    CommitSigningCounter(p.Settings, invocationCounter);
                }
                return encryptedData;
            }
            byte[] decrypted;
            //Data might be without ciphering in GeneralSigning.
            if (p.Security != Security.None)
            {
                GXGMac gmac = new GXGMac(p.AuthenticationKey,
                    p.Broadcast ? p.BlockCipherKey : p.BlockCipherKey,
                    p.SystemTitle,
                    invocationCounter, p.GeneralHeader);
                byte[] tmp2 = new byte[len - 5];
                data.Get(tmp2);
                byte tag2 = (byte)((byte)p.Security | (byte)p.SecuritySuite);
                if (p.Broadcast)
                {
                    tag2 |= 0x40;
                }
                if (p.Compression)
                {
                    tag2 |= 0x80;
                }
                decrypted = gmac.Decrypt(tmp2, tag2, p.Xml);
                System.Diagnostics.Debug.WriteLine("Decrypted: " + GXCommon.ToHex(decrypted, true));
            }
            else
            {
                length = len;
                decrypted = new byte[length];
                data.Get(decrypted);
            }
            if (cmd == Command.GeneralCiphering && p.Xml == null)
            {
                if (p.Settings.InvocationCounter != null) p.Settings.InvocationCounter.Value = invocationCounter + 1;
                if (receivedSigning.HasValue) p.Settings.Cipher.Signing = receivedSigning.Value;
            }
            else if (cmd == Command.GeneralSigning && p.Xml == null)
            {
                CommitSigningCounter(p.Settings, invocationCounter);
            }
            return decrypted;
        }

        // A receive floor denotes the next admissible counter. Keep a wide
        // exhausted value instead of wrapping the final 32-bit wire counter.
        private static void CommitSigningCounter(GXDLMSSettings settings, uint counter)
        {
            ulong next = (ulong)counter + 1;
            if (settings.InvocationCounter != null)
            {
                settings.InvocationCounter.Value = next <= uint.MaxValue ? (object)(uint)next : next;
            }
            else if (settings.ExpectedInvocationCounter != 0)
            {
                settings.ExpectedInvocationCounter = next;
            }
        }
    }
}
