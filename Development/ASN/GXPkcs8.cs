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
using Gurux.DLMS.Ecdsa;
using Gurux.DLMS.Ecdsa.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Gurux.DLMS.ASN
{
    /// <summary>
    /// Represents a PKCS #8 private-key container with its elliptic-curve key information.
    /// </summary>
    /// <remarks>
    /// https://tools.ietf.org/html/rfc5208
    /// </remarks>
    public class GXPkcs8
    {
        /// <summary>
        /// Stores the original DER bytes of the loaded private-key container.
        /// </summary>
        private byte[] _rawData;

        /// <summary>
        /// Description is extra metadata that is saved to PEM file.
        /// </summary>
        public string Description
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the version of the PKCS #8 private-key information.
        /// </summary>
        public CertificateVersion Version
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the object identifier for the private-key algorithm.
        /// </summary>
        private X9ObjectIdentifier Algorithm
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the elliptic-curve private key stored in the container.
        /// </summary>
        public GXPrivateKey PrivateKey
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets or sets the public key associated with the private key.
        /// </summary>
        public GXPublicKey PublicKey
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets the DER-encoded value as a byte array.
        /// </summary>
        public byte[] Encoded
        {
            get
            {
                if (_rawData != null)
                {
                    return _rawData;
                }
                GXAsn1Sequence d = new GXAsn1Sequence();
                d.Add((sbyte)Version);
                GXAsn1Sequence d1 = new GXAsn1Sequence();
                d1.Add(new GXAsn1ObjectIdentifier(X9ObjectIdentifierConverter.GetString(Algorithm)));
                GXAsn1ObjectIdentifier alg;
                if (PublicKey.Scheme == Ecdsa.Enums.Ecc.P256)
                {
                    alg = new GXAsn1ObjectIdentifier("1.2.840.10045.3.1.7");
                }
                else
                {
                    alg = new GXAsn1ObjectIdentifier("1.3.132.0.34");
                }
                d1.Add(alg);
                d.Add(d1);
                GXAsn1Sequence d2 = new GXAsn1Sequence();
                d2.Add((sbyte)1);
                d2.Add(PrivateKey.RawValue);
                GXAsn1Context d3 = new GXAsn1Context();
                d3.Index = 1;
                d3.Add(new GXBitString(PublicKey.RawValue, 0));
                d2.Add(d3);
                d.Add(GXAsn1Converter.ToByteArray(d2));
                _rawData = GXAsn1Converter.ToByteArray(d);
                return _rawData;
            }
        }

        /// <summary>
        /// Returns default file path.
        /// </summary>
        /// <param name="scheme">Used scheme.</param>
        /// <param name="certificateType">Certificate type.</param>
        /// <param name="systemTitle"> System title.</param>
        /// <returns>File path.</returns>
        public static string GetFilePath(Ecc scheme,
            CertificateType certificateType,
            byte[] systemTitle)
        {
            string path;
            switch (certificateType)
            {
                case CertificateType.DigitalSignature:
                    path = "D";
                    break;
                case CertificateType.KeyAgreement:
                    path = "A";
                    break;
                case CertificateType.TLS:
                    path = "T";
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Unknown certificate type.");
            }
            path += GXDLMSTranslator.ToHex(systemTitle, false) + ".pem";
            if (scheme == Ecc.P256)
            {
                path = Path.Combine("Keys", path);
            }
            else
            {
                path = Path.Combine("Keys384", path);
            }
            return path;
        }

        /// <summary>
        /// Returns default file path.
        /// </summary>
        /// <param name="scheme">Used scheme.</param>
        /// <param name="certificateType">Certificate type.</param>
        /// <returns>The relative path for the key or certificate.</returns>
        public string GetFilePath(Ecc scheme, CertificateType certificateType)
        {
            string path;
            switch (certificateType)
            {
                case CertificateType.DigitalSignature:
                    path = "D";
                    break;
                case CertificateType.KeyAgreement:
                    path = "A";
                    break;
                case CertificateType.TLS:
                    path = "T";
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Unknown certificate type.");
            }
            path += PrivateKey.ToString().Substring(1) + ".pem";
            if (scheme == Ecc.P256)
            {
                path = Path.Combine("Certificates", path);
            }
            else
            {
                path = Path.Combine("Certificates384", path);
            }
            return path;
        }

        /// <summary>
        /// Initializes a version 1 PKCS #8 container for an elliptic-curve private key.
        /// </summary>
        public GXPkcs8()
        {
            Version = CertificateVersion.Version1;
            Algorithm = X9ObjectIdentifier.IdECPublicKey;
        }

        /// <summary>
        /// Initializes a PKCS #8 container using a private key and its derived public key.
        /// </summary>
        /// <param name="key">Private key.</param>
        public GXPkcs8(GXPrivateKey key) : this()
        {
            PrivateKey = key;
            PublicKey = key.GetPublicKey();
        }

        /// <summary>
        /// Initializes a PKCS #8 container from a public and private key pair.
        /// </summary>
        /// <param name="pair">Private public key pair.</param>
        public GXPkcs8(KeyValuePair<GXPublicKey, GXPrivateKey> pair) : this()
        {
            PrivateKey = pair.Value;
            PublicKey = pair.Key;
        }

        /// <summary>
        /// Loads a PKCS #8 private-key container from PEM text.
        /// </summary>
        /// <param name="data">PEM string.</param>
        [Obsolete("Use FromPem instead.")]
        public GXPkcs8(string data)
        {
            const string START = "PRIVATE KEY-----\n";
            const string END = "-----END";
            data = data.Replace("\r\n", "\n");
            int start = data.IndexOf(START);
            if (start == -1)
            {
                throw new ArgumentException("Invalid PEM file.");
            }
            data = data.Substring(start + START.Length);
            int end = data.IndexOf(END);
            if (end == -1)
            {
                throw new ArgumentException("Invalid PEM file.");
            }
            Init(GXCommon.FromBase64(data.Substring(0, end)));
        }

        /// <summary>
        /// Create PKCS #8 from PEM string.
        /// </summary>
        /// <param name="data">PEM string.</param>
        /// <returns>The decoded PEM value.</returns>
        public static GXPkcs8 FromPem(string data)
        {
            const string START = "PRIVATE KEY-----\n";
            const string END = "-----END";
            data = data.Replace("\r\n", "\n");
            int start = data.IndexOf(START);
            if (start == -1)
            {
                throw new ArgumentException("Invalid PEM file.");
            }
            string desc = null;
            if (start != START.Length)
            {
                desc = data.Substring(0, start);
                const string DESCRIPTION = "#Description";
                //Check if there is a description metadata.
                int descStart = desc.LastIndexOf(DESCRIPTION);
                if (descStart != -1)
                {
                    int descEnd = desc.IndexOf("\n", descStart, start);
                    desc = desc.Substring(descStart + DESCRIPTION.Length, descEnd - DESCRIPTION.Length);
                    desc = desc.Trim();
                }
                else
                {
                    desc = null;
                }
            }

            data = data.Substring(start + START.Length);
            int end = data.IndexOf(END);
            if (end == -1)
            {
                throw new ArgumentException("Invalid PEM file.");
            }
            GXPkcs8 cert = FromDer(data.Substring(0, end));
            cert.Description = desc;
            return cert;
        }

        /// <summary>
        /// Create PKCS 8 from hex string.
        /// </summary>
        /// <param name="data">Hex string.</param>
        /// <returns>PKCS 8</returns>
        public static GXPkcs8 FromHexString(string data)
        {
            GXPkcs8 cert = new GXPkcs8();
            cert.Init(GXCommon.HexToBytes(data));
            return cert;
        }

        /// <summary>
        /// Create PKCS #8 from DER Base64 encoded string.
        /// </summary>
        /// <param name="der">Base64 DER string.</param>
        /// <returns>The decoded DER value.</returns>
        public static GXPkcs8 FromDer(string der)
        {
            der = der.Replace("\r\n", "");
            der = der.Replace("\n", "");
            GXPkcs8 cert = new GXPkcs8();
            cert.Init(GXCommon.FromBase64(der));
            return cert;
        }

        /// <summary>
        /// Loads a PKCS #8 private-key container from DER-encoded bytes.
        /// </summary>
        /// <param name="data">Encoded bytes. </param>
        public GXPkcs8(byte[] data)
        {
            Init(data);
        }

        /// <summary>Parses the ASN.1 private-key information and extracts the elliptic-curve key pair.</summary>
        private void Init(byte[] data)
        {
            _rawData = data;
            GXAsn1Sequence seq = (GXAsn1Sequence)GXAsn1Converter.FromByteArray(data);
            if (seq.Count < 3)
            {
                throw new System.ArgumentException("Wrong number of elements in sequence.");
            }
            if (!(seq[0] is sbyte))
            {
                PkcsType type = GXAsn1Converter.GetCertificateType(data, seq);
                switch (type)
                {
                    case PkcsType.Pkcs10:
                        throw new GXDLMSCertificateException("Invalid Certificate. This is PKCS 10 certification requests, not PKCS 8.");
                    case PkcsType.x509Certificate:
                        throw new GXDLMSCertificateException("Invalid Certificate. This is PKCS x509 certificate, not PKCS 8.");
                }
                throw new GXDLMSCertificateException("Invalid Certificate Version.");
            }
            Version = (CertificateVersion)seq[0];
            if (seq[1] is byte[])
            {
                throw new GXDLMSCertificateException("Invalid Certificate. This looks more like private key, not PKCS 8.");
            }
            GXAsn1Sequence tmp = (GXAsn1Sequence)seq[1];
            Algorithm = X9ObjectIdentifierConverter.FromString(tmp[0].ToString());
            PrivateKey = GXPrivateKey.FromRawBytes((byte[])((GXAsn1Sequence)seq[2])[1]);
            if (PrivateKey == null)
            {
                throw new Exception("Invalid private key.");
            }
            //If public key is not included.
            List<object> tmp2 = (List<object>) ((GXAsn1Sequence)seq[2]);
            if (tmp2.Count > 2)
            {
                PublicKey = GXPublicKey.FromRawBytes(((GXBitString)((List<object>)(tmp2)[2])[0]).Value);
                GXEcdsa.Validate(PublicKey);
            }
            else
            {
                PublicKey = PrivateKey.GetPublicKey();
            }
        }

        /// <summary>
        /// Returns a textual representation of this value.
        /// </summary>
        /// <returns>The formatted value.</returns>
        public override sealed string ToString()
        {
            StringBuilder bb = new StringBuilder();
            bb.AppendLine("PKCS #8:");
            bb.Append("Version: ");
            bb.AppendLine(Version.ToString());
            bb.Append("Algorithm: ");
            bb.AppendLine(Algorithm.ToString());
            bb.Append("PrivateKey: ");
            bb.AppendLine(PrivateKey.ToHex());
            bb.Append("PublicKey: ");
            bb.AppendLine(PublicKey.ToString());
            return bb.ToString();
        }

        /// <summary>Load private key from the PEM file.
        /// </summary>
        /// <param name="path">File path. </param>
        /// <returns> Created GXPkcs8 object.</returns>
        public static GXPkcs8 Load(string path)
        {
            return FromPem(File.ReadAllText(path));
        }

        /// <summary>
        /// Save private key to PEM file.
        /// </summary>
        /// <param name="path">File path.</param>
        public virtual void Save(string path)
        {
            File.WriteAllText(path, ToPem());
        }

        /// <summary>
        /// Private key in PEM format.
        /// </summary>
        /// <returns>Private key as in PEM string.</returns>
        public string ToPem()
        {
            StringBuilder sb = new StringBuilder();
            if (PrivateKey == null)
            {
                throw new System.ArgumentException("Public or private key is not set.");
            }
            if (!string.IsNullOrEmpty(Description))
            {
                sb.Append("#Description");
                sb.AppendLine(Description);
            }
            sb.Append("-----BEGIN PRIVATE KEY-----" + Environment.NewLine);
            sb.Append(ToDer());
            sb.Append(Environment.NewLine + "-----END PRIVATE KEY-----");
            return sb.ToString();
        }

        /// <summary>
        /// Private key in DER format.
        /// </summary>
        /// <returns>Private key as in DER string.</returns>
        public string ToDer()
        {
            return GXCommon.ToBase64(Encoded);
        }

        /// <summary>
        /// Parses a PKCS #8 private-key container from PEM text.
        /// </summary>
        /// <param name="value">The input value.</param>
        /// <returns>The imported private key container.</returns>
        public static GXPkcs8 Import(string value)
        {
            GXPrivateKey pk;
            GXPkcs8 ret;
            try
            {
                ret = GXPkcs8.FromPem(value);
            }
            catch (Exception)
            {
                try
                {
                    ret = GXPkcs8.FromDer(value);
                }
                catch (Exception)
                {
                    try
                    {
                        //If PEM.
                        pk = GXPrivateKey.FromPem(value);
                        ret = new GXPkcs8(pk);
                    }
                    catch (Exception)
                    {
                        try
                        {
                            //If DER.
                            pk = GXPrivateKey.FromDer(value);
                            ret = new GXPkcs8(pk);
                        }
                        catch (Exception)
                        {
                            try
                            {
                                //If Raw.
                                pk = GXPrivateKey.FromRawBytes(GXDLMSTranslator.HexToBytes(value));
                                ret = new GXPkcs8(pk);
                            }
                            catch (Exception)
                            {
                                throw new Exception("Invalid private key format.");
                            }
                        }
                    }
                }
            }
            return ret;
        }

        /// <summary>
        /// Determines whether the supplied object represents the same value.
        /// </summary>
        /// <param name="obj">The object to compare.</param>
        /// <returns>True if the values are equal; otherwise, false.</returns>
        public override bool Equals(object obj)
        {
            if (obj is GXPkcs8 pk)
            {
                if (pk.PrivateKey.Equals(PrivateKey))
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>
        /// Returns a hash code for this value.
        /// </summary>
        /// <returns>The hash code.</returns>
        public override int GetHashCode()
        {
            if (PrivateKey == null)
            {
                return 0;
            }
            return PrivateKey.GetHashCode();
        }
    }
}