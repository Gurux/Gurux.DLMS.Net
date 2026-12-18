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
using Gurux.DLMS.ASN;
using Gurux.DLMS.ASN.Enums;
using Gurux.DLMS.Ecdsa.Enums;
using Gurux.DLMS.Internal;
using System;
using System.Collections.Generic;
using System.IO;

namespace Gurux.DLMS.Ecdsa
{
    /// <summary>
    /// Represents an elliptic-curve private scalar and its associated public key.
    /// </summary>
    public class GXPrivateKey
    {
        /// <summary>
        /// Gets the elliptic curve used by this private key.
        /// </summary>
        public Ecc Scheme
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the big-endian private scalar bytes.
        /// </summary>
        public byte[] RawValue
        {
            get;
            private set;
        }

        internal GXPublicKey publicKey;

        /// <summary>
        /// SystemTitle is an extra information that can be used in debugging.
        /// </summary>
        /// <remarks>
        /// SystemTitle is not serialized.
        /// </remarks>
        public byte[] SystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Create the private key from raw bytes.
        /// </summary>
        /// <param name="key">Raw data</param>
        /// <returns>Private key.</returns>
        public static GXPrivateKey FromRawBytes(byte[] key)
        {
            GXPrivateKey value = new GXPrivateKey();
            //If private key is given
            if (key.Length == 32)
            {
                value.Scheme = Ecc.P256;
                value.RawValue = key;
            }
            else if (key.Length == 48)
            {
                value.Scheme = Ecc.P384;
                value.RawValue = key;
            }
            else
            {
                throw new ArgumentOutOfRangeException("Invalid private key.");
            }
            value.GetScalar(new GXCurve(value.Scheme));
            return value;
        }

        /// <summary>
        /// Create the private key from DER.
        /// </summary>
        /// <returns>Private key.</returns>
        /// <param name="der">The Base64-encoded DER key.</param>
        public static GXPrivateKey FromDer(string der)
        {
            der = der.Replace("\r\n", "");
            der = der.Replace("\n", "");
            byte[] key = GXCommon.FromBase64(der);
            GXAsn1Sequence seq = (GXAsn1Sequence)GXAsn1Converter.FromByteArray(key);
            if ((sbyte)seq[0] > 3)
            {
                throw new ArgumentOutOfRangeException("Invalid private key version.");
            }
            List<object> tmp = (List<object>)seq[2];
            GXPrivateKey value = new GXPrivateKey();
            X9ObjectIdentifier id = X9ObjectIdentifierConverter.FromString(tmp[0].ToString());
            switch (id)
            {
                case X9ObjectIdentifier.Prime256v1:
                    value.Scheme = Ecc.P256;
                    break;
                case X9ObjectIdentifier.Secp384r1:
                    value.Scheme = Ecc.P384;
                    break;
                default:
                    if (id == X9ObjectIdentifier.None)
                    {
                        throw new ArgumentOutOfRangeException("Invalid private key " + tmp[0].ToString() + ".");
                    }
                    else
                    {
                        throw new ArgumentOutOfRangeException("Invalid private key " + id + " " + tmp[0].ToString() + ".");
                    }
            }
            value.RawValue = (byte[])seq[1];
            if (seq[3] is byte[])
            {
                value.publicKey = GXPublicKey.FromRawBytes((byte[])seq[3]);
            }
            else if (seq[3] is GXBitString)
            {
                value.publicKey = GXPublicKey.FromRawBytes(((GXBitString)seq[3]).Value);
            }
            else
            {
                //Open SSL PEM.
                value.publicKey = GXPublicKey.FromRawBytes(((GXBitString)((List<object>)seq[3])[0]).Value);
            }
            return value;
        }

        /// <summary>
        /// Create the private key from PEM.
        /// </summary>
        /// <param name="pem">PEM in Base64 coded string.</param>
        /// <returns>Private key.</returns>
        public static GXPrivateKey FromPem(string pem)
        {
            pem = pem.Replace("\r\n", "\n");
            const string START = "PRIVATE KEY-----\n";
            const string END = "-----END";
            int index = pem.IndexOf(START);
            if (index == -1)
            {
                throw new ArgumentException("Invalid PEM file.");
            }
            pem = pem.Substring(index + START.Length);
            index = pem.IndexOf(END);
            if (index == -1)
            {
                throw new ArgumentException("Invalid PEM file.");
            }
            return FromDer(pem.Substring(0, index));
        }

        /// <summary>
        /// Create the private key from PEM file.
        /// </summary>
        /// <param name="path">Path to the PEM file.</param>
        /// <returns>Private key.</returns>
        public static GXPrivateKey Load(string path)
        {
            return FromPem(File.ReadAllText(path));
        }

        /// <summary>
        /// Save private key to PEM file.
        /// </summary>
        /// <param name="path">File path. </param>
        public virtual void Save(string path)
        {
            File.WriteAllText(path, ToPem());
        }

        /// <summary>
        /// ToDer returns the get private key as DER format.
        /// </summary>
        /// <returns>The Base64-encoded DER key.</returns>
        public string ToDer()
        {
            GXAsn1Sequence d = new GXAsn1Sequence();
            d.Add((sbyte)CertificateVersion.Version2);
            d.Add(RawValue);
            GXAsn1Sequence d1 = new GXAsn1Sequence();
            if (Scheme == Ecc.P256)
            {
                d1.Add(new GXAsn1ObjectIdentifier("1.2.840.10045.3.1.7"));
            }
            else if (Scheme == Ecc.P384)
            {
                d1.Add(new GXAsn1ObjectIdentifier("1.3.132.0.34"));
            }
            else
            {
                throw new Exception("Invalid ECC scheme.");
            }
            d.Add(d1);
            GXAsn1Context d2 = new GXAsn1Context() { Index = 1 };
            d2.Add(new GXBitString(GetPublicKey().RawValue, 0));
            d.Add(d2);
            return GXCommon.ToBase64(GXAsn1Converter.ToByteArray(d));
        }

        /// <summary>
        /// Encodes the private key as a PEM EC PRIVATE KEY block.
        /// </summary>
        /// <returns>The key encoded as PEM text.</returns>
        public string ToPem()
        {
            return "-----BEGIN EC PRIVATE KEY-----\n" + ToDer() + "\n-----END EC PRIVATE KEY-----";
        }

        /// <summary>
        /// Derives the public point by multiplying the curve base point by the private scalar.
        /// </summary>
        /// <returns>Public key.</returns>
        public GXPublicKey GetPublicKey()
        {
            if (publicKey == null)
            {
#if NET8_0_OR_GREATER && !WINDOWS_UWP
                if (!OperatingSystem.IsBrowser())
                {
                    var parameters = new System.Security.Cryptography.ECParameters
                    {
                        Curve = GXEcdsa.NamedCurve(Scheme),
                        D = RawValue
                    };
                    using (var keyPair = System.Security.Cryptography.ECDsa.Create(parameters))
                    {
                        var point = keyPair.ExportParameters(false).Q;
                        var raw = new GXByteBuffer();
                        raw.SetUInt8(4);
                        raw.Set(point.X);
                        raw.Set(point.Y);
                        return publicKey = GXPublicKey.FromRawBytes(raw.Array());
                    }
                }
#endif
                //Public key = private key multiple by curve.G.
                GXCurve curve = new GXCurve(Scheme);
                GXBigInteger pk = GetScalar(curve);
                GXEccPoint ret = new GXEccPoint(null, null);
                GXShamirs.PointMulti(curve, ret, curve.G, pk);
                int size = Scheme == Ecc.P256 ? 32 : 48;
                GXByteBuffer key = new GXByteBuffer(65);
                //Public key is un-compressed format.
                key.SetUInt8(4);
                key.Set(GXEcdsa.FixedWidth(ret.x, size));
                key.Set(GXEcdsa.FixedWidth(ret.y, size));
                publicKey = GXPublicKey.FromRawBytes(key.Array());
            }
            return publicKey;
        }

        /// <summary>Reads the private scalar and validates that it lies in the range from one to the subgroup order minus one.</summary>
        internal GXBigInteger GetScalar(GXCurve curve)
        {
            bool nonZero = false;
            foreach (byte value in RawValue) nonZero |= value != 0;
            var scalar = new GXBigInteger(RawValue);
            if (!nonZero || scalar.Compare(curve.N) >= 0)
                throw new ArgumentOutOfRangeException("Invalid private key scalar.");
            return scalar;
        }

        /// <summary>
        /// Returns the private key as a hex string.
        /// </summary>
        /// <returns>Private key as hex string.</returns>
        public string ToHex()
        {
            return ToHex(true);
        }

        /// <summary>
        /// Returns the private key as a hex string.
        /// </summary>
        /// <param name="addSpace">Is space added between the bytes.</param>
        /// <returns>Private key as hex string.</returns>
        public string ToHex(bool addSpace)
        {
            return GXDLMSTranslator.ToHex(RawValue, addSpace);
        }

        /// <summary>
        /// Determines whether the supplied object represents the same value.
        /// </summary>
        /// <param name="obj">The object to compare.</param>
        /// <returns>True if the values are equal; otherwise, false.</returns>
        public override bool Equals(object obj)
        {
            if (obj is GXPrivateKey pk)
            {
                return GXCommon.Compare(RawValue, pk.RawValue);
            }
            return false;
        }

        /// <summary>
        /// Returns a hash code for this value.
        /// </summary>
        /// <returns>The hash code.</returns>
        public override int GetHashCode()
        {
            if (RawValue == null)
            {
                return 0;
            }
            return RawValue.GetHashCode();
        }

        /// <summary>
        /// Returns a textual representation of this value.
        /// </summary>
        /// <returns>The formatted value.</returns>
        public override string ToString()
        {
            return ToHex(true);
        }
    }
}
