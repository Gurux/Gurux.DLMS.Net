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
using System.Text;

namespace Gurux.DLMS.Ecdsa
{
    /// <summary>
    /// Represents an elliptic-curve public key and its encoded forms.
    /// </summary>
    public class GXPublicKey
    {
        /// <summary>
        /// Gets the elliptic curve used by this public key.
        /// </summary>
        public Ecc Scheme
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the uncompressed public point as the 0x04 prefix followed by big-endian X and Y coordinates.
        /// </summary>
        public byte[] RawValue
        {
            get;
            private set;
        }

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
        /// Create the public key from raw bytes.
        /// </summary>
        /// <param name="key">Raw data</param>
        /// <returns>Public key.</returns>
        public static GXPublicKey FromRawBytes(byte[] key)
        {
            GXPublicKey value = new GXPublicKey();
            if (key.Length == 65)
            {
                value.Scheme = Ecc.P256;
                value.RawValue = key;
            }
            else if (key.Length == 97)
            {
                value.Scheme = Ecc.P384;
                value.RawValue = key;
            }
            else if (key.Length == 64)
            {
                //Compression tag is not send in DLMS messages.
                value.Scheme = Ecc.P256;
                value.RawValue = new byte[65];
                value.RawValue[0] = 4;
                Array.Copy(key, 0, value.RawValue, 1, 64);
            }
            else if (key.Length == 96)
            {
                //Compression tag is not send in DLMS messages.
                value.Scheme = Ecc.P384;
                value.RawValue = new byte[96];
                value.RawValue[0] = 4;
                Array.Copy(key, 0, value.RawValue, 1, 95);
            }
            else
            {
                throw new ArgumentOutOfRangeException("Invalid public key.");
            }
            return value;
        }

        /// <summary>
        /// Create the public key from DER.
        /// </summary>
        /// <param name="der">DER Base64 coded string.</param>
        /// <returns>Public key.</returns>
        public static GXPublicKey FromDer(string der)
        {
            der = der.Replace("\r\n", "");
            der = der.Replace("\n", "");
            GXPublicKey value = new GXPublicKey();
            byte[] key = GXCommon.FromBase64(der);
            GXAsn1Sequence seq = (GXAsn1Sequence)GXAsn1Converter.FromByteArray(key);
            List<object> tmp = (List<object>)seq[0];
            X9ObjectIdentifier id = X9ObjectIdentifierConverter.FromString(tmp[1].ToString());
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
                        throw new ArgumentOutOfRangeException("Invalid public key " + tmp[0].ToString() + ".");
                    }
                    else
                    {
                        throw new ArgumentOutOfRangeException("Invalid public key " + id + " " + tmp[0].ToString() + ".");
                    }
            }
            if (seq[1] is byte[])
            {
                value.RawValue = (byte[])seq[1];
            }
            else
            {
                //Open SSL PEM.
                value.RawValue = ((GXBitString)seq[1]).Value;
            }
            return value;
        }

        /// <summary>
        /// Create the public key from PEM.
        /// </summary>
        /// <param name="pem">PEM Base64 coded string.</param>
        /// <returns>Public key.</returns>
        public static GXPublicKey FromPem(string pem)
        {
            pem = pem.Replace("\r\n", "\n");
            const string START = "-----BEGIN PUBLIC KEY-----\n";
            const string END = "\n-----END PUBLIC KEY-----";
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
        /// Create the public key from PEM file.
        /// </summary>
        /// <param name="path">Path to the PEM file.</param>
        /// <returns>Public key.</returns>
        public static GXPublicKey Load(string path)
        {
            return FromPem(File.ReadAllText(path));
        }

        /// <summary>
        /// Save public key to PEM file.
        /// </summary>
        /// <param name="path">File path. </param>
        public virtual void Save(string path)
        {
            File.WriteAllText(path, ToPem());
        }

        /// <summary>
        /// Returns the public key as a hex string.
        /// </summary>
        /// <returns>The public key bytes as a hexadecimal string.</returns>
        public string ToHex()
        {
            return GXDLMSTranslator.ToHex(RawValue);
        }

        /// <summary>
        /// Encodes the public key as a Base64 DER SubjectPublicKeyInfo value.
        /// </summary>
        /// <returns>The Base64-encoded DER key.</returns>
        public string ToDer()
        {
            return GXCommon.ToBase64(ToEncoded());
        }

        /// <summary>
        /// Get public key as encoded format.
        /// </summary>
        /// <returns>The encoded public key bytes.</returns>
        public byte[] ToEncoded()
        {
            //Subject Public Key Info.
            GXAsn1Sequence d = new GXAsn1Sequence();
            GXAsn1Sequence d1 = new GXAsn1Sequence();
            d1.Add(new GXAsn1ObjectIdentifier("1.2.840.10045.2.1"));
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
            d.Add(new GXBitString(RawValue, 0));
            return GXAsn1Converter.ToByteArray(d);
        }

        /// <summary>
        /// Encodes the public key as a PEM PUBLIC KEY block.
        /// </summary>
        /// <returns>The key encoded as PEM text.</returns>
        public string ToPem()
        {
            return "-----BEGIN PUBLIC KEY-----\n" + ToDer() + "\n-----END PUBLIC KEY-----\n";
        }

        /// <summary>
        /// Gets the fixed-width big-endian X coordinate of the public point.
        /// </summary>
        public byte[] X
        {
            get 
            {
                GXByteBuffer pk = new GXByteBuffer(RawValue);
                int size = pk.Size / 2;
                return pk.SubArray(1, size);
            }
        }

        /// <summary>
        /// Gets the fixed-width big-endian Y coordinate of the public point.
        /// </summary>
        public byte[] Y
        {
            get
            {
                GXByteBuffer pk = new GXByteBuffer(RawValue);
                int size = pk.Size / 2;
                return pk.SubArray(1 + size, size);
            }
        }

        /// <summary>
        /// Returns a string that represents the current elliptic curve public key, including the scheme and public
        /// coordinates.
        /// </summary>
        /// <returns>A string containing the name of the elliptic curve scheme and the public x and y coordinates.</returns>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if the elliptic curve scheme is not supported.</exception>
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            if (Scheme == Ecc.P256)
            {
                sb.AppendLine("NIST P-256");
            }
            else if (Scheme == Ecc.P384)
            {
                sb.AppendLine("NIST P-384");
            }
            else
            {
                throw new ArgumentOutOfRangeException("Invalid scheme.");
            }
            GXByteBuffer pk = new GXByteBuffer(RawValue);
            int size = pk.Size / 2;
            sb.Append(" public x coord: ");
            sb.AppendLine(new GXBigInteger(pk.SubArray(1, size)).ToString());
            sb.Append(" public y coord: ");
            sb.AppendLine(new GXBigInteger(pk.SubArray(1 + size, size)).ToString());
            return sb.ToString();
        }

        /// <summary>
        /// Determines whether the specified object is equal to the current GXPublicKey instance.
        /// </summary>
        /// <param name="obj">The object to compare with the current GXPublicKey instance.</param>
        /// <returns>true if the specified object is a GXPublicKey and has the same value as the current instance; otherwise,
        /// false.</returns>
        public override bool Equals(object obj)
        {
            if (obj is GXPublicKey o)
            {
                return GXCommon.Compare(RawValue, o.RawValue);
            }
            return false;
        }

        /// <summary>
        /// Serves as the default hash function.
        /// </summary>
        /// <remarks>Use this method when inserting instances of this type into hash-based collections
        /// such as <see cref="System.Collections.Generic.Dictionary{TKey, TValue}"/> or <see
        /// cref="System.Collections.Generic.HashSet{T}"/>. The hash code is based on the value of the underlying
        /// <c>RawValue</c> property.</remarks>
        /// <returns>A 32-bit signed integer hash code for the current object.</returns>
        public override int GetHashCode()
        {
            return RawValue.GetHashCode();
        }
    }
}
