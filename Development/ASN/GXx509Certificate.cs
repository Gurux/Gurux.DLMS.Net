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
using System.Numerics;
#if NET9_0_OR_GREATER
using System.Formats.Asn1;
using Crypto = System.Security.Cryptography;
#endif
#if !WINDOWS_UWP
using System.Security.Cryptography.X509Certificates;
#endif //!WINDOWS_UWP
using System.Text;

namespace Gurux.DLMS.ASN
{
    /// <summary>
    /// Represents an X.509 certificate and the extensions used by DLMS security.
    /// </summary>
    /// <remarks>
    /// https://tools.ietf.org/html/rfc5280
    /// </remarks>
    public class GXx509Certificate
    {
        /// <summary>
        /// Returns default file path.
        /// </summary>
        /// <returns>The relative path for the key or certificate.</returns>
        /// <param name="cert">The cert.</param>
        public static string GetFilePath(GXx509Certificate cert)
        {
            string path;
            switch (cert.KeyUsage)
            {
                case KeyUsage.DigitalSignature:
                    path = "D";
                    break;
                case KeyUsage.KeyAgreement:
                    path = "A";
                    break;
                case KeyUsage.DigitalSignature | KeyUsage.KeyAgreement:
                    path = "T";
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Unknown certificate type.");
            }
            path += GXAsn1Converter.HexSystemTitleFromSubject(cert.Subject).Trim() + ".pem";
            if (cert.PublicKey.Scheme == Ecc.P256)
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
        /// Description is extra metadata that is saved to PEM file.
        /// </summary>
        public string Description
        {
            get;
            set;
        }

        /// <summary>
        /// Gets the original DER bytes supplied when the certificate was loaded.
        /// </summary>
        public byte[] RawData
        {
            get;
            private set;
        }

        /// <summary>
        /// This extension identifies the public key being certified.
        /// </summary>
        public byte[] SubjectKeyIdentifier
        {
            get;
            set;
        }

        /// <summary>
        /// May be used either as a certificate or CRL extension. It identifies the
        /// public key to be used to verify the signature on this certificate or CRL.
        /// It enables distinct keys used by the same CA to be distinguished. </summary>
        public byte[] AuthorityKeyIdentifier
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the serial number of the authority certificate identifying the issuer key.
        /// </summary>
        public BigInteger AuthorityCertificationSerialNumber
        {
            get;
            set;
        }


        /// <summary>
        /// Indicates if the Subject may act as a CA.
        /// </summary>
        public bool BasicConstraints
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the extended key purposes, including TLS server and client authentication.
        /// </summary>
        public ExtendedKeyUsage ExtendedKeyUsage
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the algorithm used to sign the certificate.
        /// </summary>
        public HashAlgorithm SignatureAlgorithm
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ASN.1 parameters of the certificate signature algorithm.
        /// </summary>
        public object SignatureParameters
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the subject public key certified by this certificate.
        /// </summary>
        public GXPublicKey PublicKey
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the algorithm identifier of the subject public key.
        /// </summary>
        public HashAlgorithm PublicKeyAlgorithm
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ASN.1 parameters of the subject public-key algorithm.
        /// </summary>
        public object PublicKeyParameters
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the encoded signature over the certificate body.
        /// </summary>
        public byte[] Signature
        {
            get;
            set;
        }

        /// <summary>
        /// Subject. Example: "CN=Test, O=Gurux, L=Tampere, C=FI".
        /// </summary>
        public string Subject
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the subject alternative name extension value.
        /// </summary>
        public string SubjectAlternativeName
        {
            get;
            set;
        }

        /// <summary>
        /// Issuer. Example: "CN=Test O=Gurux, L=Tampere, C=FI".
        /// </summary>
        public string Issuer
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the issuer distinguished name in its ASN.1 representation.
        /// </summary>
        public byte[] IssuerRaw
        {
            get;
            private set;
        }

        /// <summary>
        /// Authority Cert Issuer. Example: "CN=Test O=Gurux, L=Tampere, C=FI".
        /// </summary>
        public string AuthorityCertIssuer
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the certificate serial number assigned by the issuer.
        /// </summary>
        public BigInteger SerialNumber
        {
            get;
            set;
        }

        /// <summary>
        /// Version.
        /// </summary>
        /// <remarks>
        /// Version is read-only because DLMS supports only v3.
        /// </remarks>
        public CertificateVersion Version
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets or sets the beginning of the certificate validity period.
        /// </summary>
        public DateTime ValidFrom
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the end of the certificate validity period.
        /// </summary>
        public DateTime ValidTo
        {
            get;
            set;
        }

        /// <summary>
        /// Indicates the purpose for which the certified public key is used.
        /// </summary>
        public KeyUsage KeyUsage
        {
            get;
            set;
        }

        /// <summary>
        /// Initializes an unsigned X.509 version 3 certificate.
        /// </summary>
        public GXx509Certificate()
        {
            Version = CertificateVersion.Version3;
            KeyUsage = KeyUsage.None;
            SignatureAlgorithm = HashAlgorithm.Sha256WithEcdsa;
        }

        /// <summary>
        /// Loads an X.509 certificate from PEM text.
        /// </summary>
        /// <param name="data">PEM string.</param>
        [Obsolete("Use FromPem instead.")]
        public GXx509Certificate(string data)
        {
            data = data.Replace("\r\n", "\n");
            const string START = "CERTIFICATE-----\n";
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
        /// Create x509Certificate from hex string.
        /// </summary>
        /// <param name="data">Hex string.</param>
        /// <returns>x509 certificate</returns>
        public static GXx509Certificate FromHexString(string data)
        {
            GXx509Certificate cert = new GXx509Certificate();
            cert.Init(GXCommon.HexToBytes(data));
            return cert;
        }

        /// <summary>
        /// Converts a platform X.509 certificate to a Gurux certificate.
        /// </summary>
        /// <param name="cert">The certificate to convert.</param>
        /// <returns>The resulting value.</returns>
#if !WINDOWS_UWP
        public static GXx509Certificate FromCertificate(X509Certificate2 cert)
        {
            GXx509Certificate tmp = new GXx509Certificate();
            tmp.Init(cert.RawData);
            return tmp;
        }
#endif //!WINDOWS_UWP

        /// <summary>
        /// Create x509Certificate from PEM string.
        /// </summary>
        /// <param name="data">PEM string.</param>
        /// <returns>x509 certificate</returns>
        public static GXx509Certificate FromPem(string data)
        {
            data = data.Replace("\r\n", "\n");
            const string START = "CERTIFICATE-----\n";
            const string END = "-----END";
            data = data.Replace("\r\n", "\n");
            int start = data.IndexOf(START);
            if (start == -1)
            {
                throw new ArgumentException("Invalid PEM file.");
            }
            string desc = null;
            if (start != 11)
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
            GXx509Certificate cert = FromDer(data.Substring(0, end));
            cert.Description = desc;
            return cert;
        }

        /// <summary>
        /// Create x509Certificate from DER Base64 encoded string.
        /// </summary>
        /// <param name="der">Base64 DER string.</param>
        /// <returns>x509 certificate</returns>
        public static GXx509Certificate FromDer(string der)
        {
            der = der.Replace("\r\n", "");
            der = der.Replace("\n", "");
            GXx509Certificate cert = new GXx509Certificate();
            cert.Init(GXCommon.FromBase64(der));
            return cert;
        }

        private void ValidateProfile(bool basicConstraintsExists, GXAsn1Sequence subjectName)
        {
            string CN = X509NameConverter.GetString(X509Name.CN);
            if (!basicConstraintsExists)
            {
                // Verify that subject Common Name includes system title.
                bool commonNameFound = false;
                foreach (KeyValuePair<object, object> it in subjectName)
                {
                    if (CN == it.Key.ToString())
                    {
                        if (Convert.ToString(it.Value).Length != 16)
                        {
                            throw new GXDLMSCertificateException("System title is not included in Common Name.");
                        }
                        commonNameFound = true;
                        break;
                    }
                }
                if (!commonNameFound)
                {
                    throw new GXDLMSCertificateException("Common name doesn't exist.");
                }
            }

            if (KeyUsage == KeyUsage.None)
            {
                throw new Exception("Key usage not present. It's mandatory.");
            }
            if ((KeyUsage & (KeyUsage.KeyCertSign | KeyUsage.CrlSign)) != 0 && !basicConstraintsExists)
            {
                throw new Exception("Basic Constraints value not present. It's mandatory.");
            }
            if (KeyUsage == (KeyUsage.DigitalSignature | KeyUsage.KeyAgreement) && ExtendedKeyUsage == ExtendedKeyUsage.None)
            {
                throw new Exception("Extended key usage not present. It's mandotory for TLS.");
            }
            if (ExtendedKeyUsage != ExtendedKeyUsage.None &&
                KeyUsage != (KeyUsage.DigitalSignature | KeyUsage.KeyAgreement))
            {
                throw new Exception("Extended key usage present. It's used only for TLS.");
            }
        }

#if NET9_0_OR_GREATER
        private static byte[] ReadSignedBody(byte[] data, out byte[] signature, out HashAlgorithm algorithm)
        {
            var reader = new AsnReader(data, AsnEncodingRules.DER);
            var certificate = reader.ReadSequence();
            reader.ThrowIfNotEmpty();
            byte[] body = certificate.ReadEncodedValue().ToArray();
            var identifier = certificate.ReadSequence();
            algorithm = HashAlgorithmConverter.FromString(identifier.ReadObjectIdentifier());
            identifier.ThrowIfNotEmpty();
            if (algorithm != HashAlgorithm.Sha256WithEcdsa && algorithm != HashAlgorithm.Sha384WithEcdsa)
            {
                throw new GXDLMSCertificateException("DLMS requires ECDSA with SHA256 or SHA384.");
            }
            signature = certificate.ReadBitString(out int unused);
            certificate.ThrowIfNotEmpty();
            var fields = new AsnReader(body, AsnEncodingRules.DER).ReadSequence();
            if (fields.PeekTag().TagClass == TagClass.ContextSpecific)
            {
                fields.ReadEncodedValue();
            }
            fields.ReadInteger();
            var inner = fields.ReadSequence();
            if (unused != 0 || inner.ReadObjectIdentifier() != HashAlgorithmConverter.GetString(algorithm))
            {
                throw new GXDLMSCertificateException("Invalid certificate signature algorithm.");
            }
            inner.ThrowIfNotEmpty();
            return body;
        }

        private void LoadCertificate(byte[] data)
        {
            using var cert = X509CertificateLoader.LoadCertificate(data);
            ReadSignedBody(data, out byte[] signature, out HashAlgorithm algorithm);
            RawData = data;
            Signature = signature;
            SignatureAlgorithm = PublicKeyAlgorithm = algorithm;
            Version = (CertificateVersion)(cert.Version - 1);
            SerialNumber = new BigInteger(cert.GetSerialNumber(), isUnsigned: true);
            IssuerRaw = cert.IssuerName.RawData;
            Issuer = GXAsn1Converter.GetSubject((GXAsn1Sequence)GXAsn1Converter.FromByteArray(IssuerRaw));
            var subjectName = (GXAsn1Sequence)GXAsn1Converter.FromByteArray(cert.SubjectName.RawData);
            Subject = GXAsn1Converter.GetSubject(subjectName);
            ValidFrom = cert.NotBefore.ToUniversalTime();
            ValidTo = cert.NotAfter.ToUniversalTime();
            using var key = cert.PublicKey.GetECDsaPublicKey();
            if (key == null || (key.KeySize != 256 && key.KeySize != 384))
            {
                throw new GXDLMSCertificateException("Expected a DLMS EC public key.");
            }
            PublicKey = GXPublicKey.FromRawBytes(cert.PublicKey.EncodedKeyValue.RawData);
            bool constraints = false;
            KeyUsage = KeyUsage.None;
            foreach (var extension in cert.Extensions)
            {
                switch (extension)
                {
                    case X509BasicConstraintsExtension basic:
                        constraints = true;
                        BasicConstraints = basic.CertificateAuthority;
                        break;
                    case X509KeyUsageExtension usage:
                        int flags = (int)usage.KeyUsages;
                        KeyUsage = (KeyUsage)(GXCommon.SwapBits((byte)flags) |
                            (GXCommon.SwapBits((byte)(flags >> 8)) << 8));
                        break;
                    case X509EnhancedKeyUsageExtension enhanced:
                        foreach (var oid in enhanced.EnhancedKeyUsages)
                        {
                            ExtendedKeyUsage |= oid.Value switch
                            {
                                "1.3.6.1.5.5.7.3.1" => ExtendedKeyUsage.ServerAuth,
                                "1.3.6.1.5.5.7.3.2" => ExtendedKeyUsage.ClientAuth,
                                _ => throw new GXDLMSCertificateException("Invalid extended key usage.")
                            };
                        }
                        break;
                    case X509SubjectKeyIdentifierExtension subjectId:
                        SubjectKeyIdentifier = subjectId.SubjectKeyIdentifierBytes.ToArray();
                        break;
                    case X509AuthorityKeyIdentifierExtension authority:
                        AuthorityKeyIdentifier = authority.KeyIdentifier?.ToArray();
                        if (authority.SerialNumber.HasValue)
                        {
                            AuthorityCertificationSerialNumber = new BigInteger(
                                authority.SerialNumber.Value.Span, isUnsigned: true, isBigEndian: true);
                        }
                        if (authority.NamedIssuer != null)
                        {
                            AuthorityCertIssuer = GXAsn1Converter.GetSubject((GXAsn1Sequence)
                                GXAsn1Converter.FromByteArray(authority.NamedIssuer.RawData));
                        }
                        break;
                    case X509SubjectAlternativeNameExtension names:
                        var dns = new List<string>();
                        foreach (string name in names.EnumerateDnsNames())
                        {
                            dns.Add("DNS:" + name);
                        }
                        SubjectAlternativeName = string.Join(", ", dns);
                        break;
                }
            }
            ValidateProfile(constraints, subjectName);
        }
#endif

        //  https://tools.ietf.org/html/rfc5280#section-4.1
        /// <summary>Parses the DER certificate and validates the certificate fields required by DLMS.</summary>
        private void Init(byte[] data)
        {
#if NET9_0_OR_GREATER
            if (!OperatingSystem.IsBrowser())
            {
                LoadCertificate(data);
                return;
            }
#endif
            RawData = data;
            GXAsn1Sequence seq = (GXAsn1Sequence)GXAsn1Converter.FromByteArray(data);
            if (seq.Count != 3)
            {
                throw new GXDLMSCertificateException("Invalid Certificate Version. Wrong number of elements in sequence.");
            }
            if (!(seq[0] is GXAsn1Sequence))
            {
                PkcsType type = GXAsn1Converter.GetCertificateType(data, seq);
                switch (type)
                {
                    case PkcsType.Pkcs8:
                        throw new GXDLMSCertificateException("Invalid Certificate. This is PKCS 8 private key, not x509 certificate.");
                    case PkcsType.Pkcs10:
                        throw new GXDLMSCertificateException("Invalid Certificate. This is PKCS 10 certification requests, not x509 certificate.");
                }
                throw new GXDLMSCertificateException("Invalid Certificate Version.");
            }
            GXAsn1Sequence reqInfo = (GXAsn1Sequence)seq[0];
            if ((reqInfo[0] is GXAsn1Integer))
            {
                throw new GXDLMSCertificateException("Invalid Certificate. DLMS certificate version number must be integer.");
            }
            Version = (CertificateVersion)((GXAsn1Context)reqInfo[0])[0];
            if (reqInfo[1] is sbyte)
            {
                SerialNumber = Convert.ToUInt64(reqInfo[1]);
            }
            else
            {
                SerialNumber = ((GXAsn1Integer)reqInfo[1]).ToBigInteger();
            }
            string tmp = ((GXAsn1Sequence)reqInfo[2])[0].ToString();
            // Signature Algorithm
            SignatureAlgorithm = HashAlgorithmConverter.FromString(tmp);
            if (SignatureAlgorithm != HashAlgorithm.Sha256WithEcdsa &&
                SignatureAlgorithm != HashAlgorithm.Sha384WithEcdsa)
            {
                throw new Exception("DLMS certificate must be signed with ECDSA with SHA256 or SHA384.");
            }
            // Optional.
            if (((GXAsn1Sequence)reqInfo[2]).Count > 1)
            {
                SignatureParameters = ((GXAsn1Sequence)reqInfo[2])[1];
            }
            // Issuer
            IssuerRaw = GXAsn1Converter.ToByteArray(reqInfo[3]);
            Issuer = GXAsn1Converter.GetSubject((GXAsn1Sequence)reqInfo[3]);
            bool basicConstraintsExists = false;
            // Validity
            object tmp2 = ((GXAsn1Sequence)reqInfo[4])[0];
            if (tmp2 is DateTime dtFrom)
            {
                ValidFrom = dtFrom;
            }
            else if (tmp2 is DateTimeOffset dtoFrom)
            {
                ValidFrom = dtoFrom.DateTime;
            }
            else
            {
                throw new ArgumentException(nameof(ValidFrom));
            }
            tmp2 = ((GXAsn1Sequence)reqInfo[4])[1];
            if (tmp2 is DateTime dtTo)
            {
                ValidTo = dtTo;
            }
            else if (tmp2 is DateTimeOffset dtoTo)
            {
                ValidTo = dtoTo.DateTime;
            }
            else
            {
                throw new ArgumentException(nameof(ValidTo));
            }
            Subject = GXAsn1Converter.GetSubject((GXAsn1Sequence)reqInfo[5]);
            // Subject public key Info
            GXAsn1Sequence subjectPKInfo = (GXAsn1Sequence)reqInfo[6];
            PublicKey = GXPublicKey.FromRawBytes(((GXBitString)subjectPKInfo[1]).Value);
            GXEcdsa.Validate(PublicKey);
            // Get Standard Extensions.
            if (reqInfo.Count > 7)
            {
                foreach (GXAsn1Sequence s in (GXAsn1Sequence)((GXAsn1Context)reqInfo[7])[0])
                {
                    GXAsn1ObjectIdentifier id = (GXAsn1ObjectIdentifier)s[0];
                    // Extension value follows the optional critical BOOLEAN.
                    object value = s[s.Count - 1];
                    X509CertificateType t = X509CertificateTypeConverter.FromString(id.ToString());
                    switch (t)
                    {
                        case X509CertificateType.SubjectKeyIdentifier:
                            SubjectKeyIdentifier = (byte[])value;
                            break;
                        case X509CertificateType.SubjectAlternativeName:
                            {
                                StringBuilder sb = new StringBuilder();
                                if (value is GXAsn1Sequence alt)
                                {
                                    foreach (GXAsn1Context it in alt)
                                    {
                                        sb.Append("DNS:");
                                        sb.Append(ASCIIEncoding.ASCII.GetString((byte[])it[0]));
                                        sb.Append(", ");
                                    }
                                }
                                else
                                {
                                    throw new ArgumentException("Invalid subject alternative name.");
                                }
                                if (sb.Length != 0)
                                {
                                    //Remove last comma.
                                    sb.Length -= 2;
                                }
                                SubjectAlternativeName = sb.ToString();
                            }
                            break;
                        case X509CertificateType.AuthorityKeyIdentifier:
                            foreach (GXAsn1Context it in (GXAsn1Sequence)value)
                            {
                                switch (it.Index)
                                {
                                    case 0:
                                        //Authority Key Identifier.
                                        AuthorityKeyIdentifier = (byte[])it[0];
                                        break;
                                    case 1:
                                        {
                                            StringBuilder sb = new StringBuilder();
                                            //authorityCertIssuer
                                            foreach (KeyValuePair<object, object> it2 in ((GXAsn1Sequence)((GXAsn1Context)it[0])[0]))
                                            {
                                                if (sb.Length != 0)
                                                {
                                                    sb.Append(", ");
                                                }
                                                sb.Append(X509NameConverter.FromString(Convert.ToString(it2.Key)));
                                                sb.Append("=");
                                                sb.Append(Convert.ToString(it2.Value));
                                            }
                                            AuthorityCertIssuer = sb.ToString();
                                        }
                                        break;
                                    case 2:
                                        //Authority cert serial number .
                                        AuthorityCertificationSerialNumber = new BigInteger((byte[])it[0]);
                                        break;
                                    default:
                                        throw new ArgumentOutOfRangeException("Invalid context." + it.Index);
                                }
                            }
                            break;
                        case X509CertificateType.KeyUsage:
                            if (value is GXBitString bs)
                            {
                                // critical is optional. BOOLEAN DEFAULT FALSE,
                                KeyUsage = (KeyUsage)bs.ToInteger();
                            }
                            else if (value is bool?)
                            {
                                value = s[2];
                                KeyUsage = (KeyUsage)((GXBitString)value).ToInteger();
                            }
                            else
                            {
                                throw new ArgumentException("Invalid key usage.");
                            }
                            break;
                        case X509CertificateType.ExtendedKeyUsage:
                            if (value is GXAsn1Sequence ext)
                            {
                                foreach (GXAsn1ObjectIdentifier it in ext)
                                {
                                    if (it.ObjectIdentifier == "1.3.6.1.5.5.7.3.1")
                                    {
                                        ExtendedKeyUsage |= ExtendedKeyUsage.ServerAuth;
                                    }
                                    else if (it.ObjectIdentifier == "1.3.6.1.5.5.7.3.2")
                                    {
                                        ExtendedKeyUsage |= ExtendedKeyUsage.ClientAuth;
                                    }
                                    else
                                    {
                                        throw new ArgumentException("Invalid extended key usage.");
                                    }
                                }
                            }
                            else
                            {
                                throw new ArgumentException("Invalid extended key usage.");
                            }
                            break;
                        case X509CertificateType.BasicConstraints:
                            basicConstraintsExists = true;
                            if (value is GXAsn1Sequence)
                            {
                                if (((GXAsn1Sequence)value).Count != 0)
                                {
                                    BasicConstraints = (bool)((GXAsn1Sequence)value)[0];
                                }
                            }
                            else if (value is bool?)
                            {
                                BasicConstraints = (bool)value;
                            }
                            else
                            {
                                throw new ArgumentException("Invalid key usage.");
                            }
                            break;
                        default:
                            System.Diagnostics.Debug.WriteLine("Unknown extensions: " + id.ToString());
                            break;
                    }
                }
            }
            ValidateProfile(basicConstraintsExists, (GXAsn1Sequence)reqInfo[5]);
            PublicKeyAlgorithm = HashAlgorithmConverter.FromString(((GXAsn1Sequence)seq[1])[0].ToString());
            if (PublicKeyAlgorithm != HashAlgorithm.Sha256WithEcdsa &&
               PublicKeyAlgorithm != HashAlgorithm.Sha384WithEcdsa)
            {
                throw new Exception("DLMS certificate must be signed with ECDSA with SHA256 or SHA384.");
            }
            // Optional.
            if (((GXAsn1Sequence)seq[1]).Count > 1)
            {
                PublicKeyParameters = ((GXAsn1Sequence)seq[1])[1];
            }

            /////////////////////////////
            //Get signature.
            Signature = ((GXBitString)seq[2]).Value;
        }

        ///
        /// <summary>
        /// Loads and validates the DLMS fields of a DER-encoded X.509 certificate.
        /// </summary>
        /// <param name="data">
        /// Encoded bytes.
        /// </param>
        public GXx509Certificate(byte[] data)
        {
            Init(data);
        }

        /// <summary>Builds the ASN.1 fields of the certificate body before the signature is appended.</summary>
        private object[] GetDataList()
        {
            if (string.IsNullOrEmpty(Issuer))
            {
                throw new ArgumentNullException("Issuer is empty.");
            }
            if (string.IsNullOrEmpty(Subject))
            {
                throw new ArgumentNullException("Subject is empty.");
            }
            GXAsn1ObjectIdentifier a = new GXAsn1ObjectIdentifier(HashAlgorithmConverter.GetString(SignatureAlgorithm));
            GXAsn1Sequence seq;
            GXAsn1Context p = new GXAsn1Context();
            p.Add((sbyte)Version);
            GXAsn1Sequence s = new GXAsn1Sequence();
            GXAsn1Sequence s1;
            if (SubjectKeyIdentifier != null)
            {
                s1 = new GXAsn1Sequence();
                s1.Add(new GXAsn1ObjectIdentifier(X509CertificateTypeConverter.GetString(Enums.X509CertificateType.SubjectKeyIdentifier)));
                GXByteBuffer bb = new GXByteBuffer();
                bb.SetUInt8(BerType.OctetString);
                GXCommon.SetObjectCount(SubjectKeyIdentifier.Length, bb);
                bb.Set(SubjectKeyIdentifier);
                s1.Add(bb.Array());
                s.Add(s1);
            }
            if (AuthorityKeyIdentifier != null || AuthorityCertIssuer != null || !AuthorityCertificationSerialNumber.IsZero)
            {
                s1 = new GXAsn1Sequence();
                s1.Add(new GXAsn1ObjectIdentifier(X509CertificateTypeConverter.GetString(Enums.X509CertificateType.AuthorityKeyIdentifier)));
                s.Add(s1);
                GXAsn1Context s2 = new GXAsn1Context() { Index = 3 };
                GXAsn1Sequence c1 = new GXAsn1Sequence();
                if (AuthorityKeyIdentifier != null)
                {
                    GXAsn1Context c4 = new GXAsn1Context() { Constructed = false, Index = 0 };
                    c4.Add(AuthorityKeyIdentifier);
                    c1.Add(c4);
                    s1.Add(GXAsn1Converter.ToByteArray(c1));
                }
                if (AuthorityCertIssuer != null)
                {
                    GXAsn1Context c2 = new GXAsn1Context();
                    c2.Index = 1;
                    c1.Add(c2);
                    GXAsn1Context c3 = new GXAsn1Context() { Index = 4 };
                    c2.Add(c3);
                    c3.Add(GXAsn1Converter.EncodeSubject(AuthorityCertIssuer));
                    s2.Add(c1);
                }
                if (!AuthorityCertificationSerialNumber.IsZero)
                {
                    GXAsn1Context c4 = new GXAsn1Context() { Constructed = false, Index = 2 };
                    byte[] tmp5 = AuthorityCertificationSerialNumber.ToByteArray();
                    Array.Reverse(tmp5);
                    c4.Add(tmp5);
                    c1.Add(c4);
                    s1.Add(GXAsn1Converter.ToByteArray(c1));
                }
            }
            // BasicConstraints
            s1 = new GXAsn1Sequence();
            s1.Add(new GXAsn1ObjectIdentifier(X509CertificateTypeConverter.GetString(Enums.X509CertificateType.BasicConstraints)));
            seq = new GXAsn1Sequence();
            if (BasicConstraints)
            {
                // The critical flag belongs to Extension, cA to its encoded sequence.
                s1.Add(true);
                seq.Add(true);
            }
            else if (KeyUsage == KeyUsage.None)
            {
                throw new Exception("Key usage not present.");
            }
            s1.Add(GXAsn1Converter.ToByteArray(seq));
            s.Add(s1);
            //KeyUsage
            s1 = new GXAsn1Sequence();
            s1.Add(new GXAsn1ObjectIdentifier(X509CertificateTypeConverter.GetString(X509CertificateType.KeyUsage)));
            byte value = 0;
            int min = 255;
            byte keyUsage = GXCommon.SwapBits((byte)KeyUsage);
            foreach (KeyUsage it in Enum.GetValues(typeof(KeyUsage)))
            {
                if ((((byte)it) & keyUsage) != 0)
                {
                    byte val = (byte)it;
                    value |= val;
                    if (val < min)
                    {
                        min = val;
                    }
                }
            }
            int ignore = 0;
            while ((min >>= 1) != 0)
            {
                ++ignore;
            }
            byte[] tmp = GXAsn1Converter.ToByteArray(new GXBitString(new byte[] { (byte)(ignore % 8), value }));
            s1.Add(tmp);
            s.Add(s1);
            //extKeyUsage
            if (ExtendedKeyUsage != ExtendedKeyUsage.None)
            {
                s1 = new GXAsn1Sequence();
                s1.Add(new GXAsn1ObjectIdentifier(X509CertificateTypeConverter.GetString(X509CertificateType.ExtendedKeyUsage)));
                GXAsn1Sequence s2 = new GXAsn1Sequence();
                if ((ExtendedKeyUsage & ExtendedKeyUsage.ServerAuth) != 0)
                {
                    s2.Add(new GXAsn1ObjectIdentifier("1.3.6.1.5.5.7.3.1"));
                }
                if ((ExtendedKeyUsage & ExtendedKeyUsage.ClientAuth) != 0)
                {
                    s2.Add(new GXAsn1ObjectIdentifier("1.3.6.1.5.5.7.3.2"));
                }
                tmp = GXAsn1Converter.ToByteArray(s2);
                s1.Add(tmp);
                s.Add(s1);
            }
            GXAsn1Sequence valid = new GXAsn1Sequence();
            valid.Add(ValidFrom);
            valid.Add(ValidTo);
            GXAsn1ObjectIdentifier alg;
            if (PublicKey.Scheme == Ecdsa.Enums.Ecc.P256)
            {
                alg = new GXAsn1ObjectIdentifier("1.2.840.10045.3.1.7");
            }
            else
            {
                alg = new GXAsn1ObjectIdentifier("1.3.132.0.34");
            }
            object[] list;
            object[] tmp3 = new object[]{new GXAsn1ObjectIdentifier("1.2.840.10045.2.1"),
            alg };
            GXAsn1Context tmp4 = new GXAsn1Context();
            tmp4.Index = 3;
            tmp4.Add(s);
            object[] tmp2 = new object[] { tmp3, new GXBitString(PublicKey.RawValue, 0) };
            object[] p2;
            if (SignatureParameters == null)
            {
                p2 = new object[] { a };
            }
            else
            {
                p2 = new object[] { a, SignatureParameters };
            }
            list = new object[] { p, new GXAsn1Integer(SerialNumber), p2, GXAsn1Converter.EncodeSubject(Issuer), valid, GXAsn1Converter.EncodeSubject(Subject), tmp2, tmp4 };
            return list;
        }

        /// <summary>
        /// Gets the DER-encoded value as a byte array.
        /// </summary>
        public byte[] Encoded
        {
            get
            {
                if (RawData != null)
                {
                    return RawData;
                }
                object tmp = new object[] { new GXAsn1ObjectIdentifier(HashAlgorithmConverter.GetString(SignatureAlgorithm)) };
                object[] list = new object[] { GetDataList(), tmp, new GXBitString(Signature, 0) };
                RawData = GXAsn1Converter.ToByteArray(list);
                return RawData;
            }
        }

        /// <summary>
        /// Get data as byte array.
        /// </summary>
        /// <returns>The DER-encoded certificate bytes.</returns>
        public byte[] GetData()
        {
            return GXAsn1Converter.ToByteArray(GetDataList());
        }

        /// <summary>
        /// Returns a textual representation of this value.
        /// </summary>
        /// <returns>The formatted value.</returns>
        public override sealed string ToString()
        {
            StringBuilder bb = new StringBuilder();
            if (ExtendedKeyUsage == ExtendedKeyUsage.ServerAuth)
            {
                bb.AppendLine("Server certificate");
            }
            else if (ExtendedKeyUsage == ExtendedKeyUsage.ClientAuth)
            {
                bb.AppendLine("Client certificate");
            }
            else if (ExtendedKeyUsage == (ExtendedKeyUsage.ServerAuth | ExtendedKeyUsage.ClientAuth))
            {
                bb.AppendLine("TLS certificate");
            }
            bb.AppendLine("");
            bb.Append("Version: ");
            bb.AppendLine(Version.ToString());
            bb.Append("SerialNumber: ");
            bb.AppendLine(SerialNumber.ToString());
            bb.Append("Signature: ");
            bb.Append(SignatureAlgorithm.ToString());
            bb.Append(", OID = ");
            bb.Append(HashAlgorithmConverter.GetString(SignatureAlgorithm));
            bb.Append("\n");
            bb.Append("Issuer: ");
            bb.Append(Issuer);
            bb.Append("\n");
            bb.Append("Validity: [From: ");
            bb.Append(ValidFrom.ToUniversalTime().ToString());
            bb.Append(" GMT To: ");
            bb.Append(ValidTo.ToUniversalTime().ToString());
            bb.Append(" GMT]\n");
            bb.Append("Subject: ");
            bb.Append(Subject);
            bb.Append("\n");
            bb.Append("Public Key Algorithm: ");
            bb.Append(PublicKeyAlgorithm.ToString());
            bb.Append("\n");
            bb.Append("Key: ");
            bb.Append(PublicKey.ToHex());
            bb.Append("\n");
            if (PublicKey.Scheme == Ecdsa.Enums.Ecc.P256)
            {
                bb.Append("ASN1 OID: prime256v1\n");
                bb.Append("NIST CURVE: P-256");
            }
            else if (PublicKey.Scheme == Ecdsa.Enums.Ecc.P384)
            {
                bb.Append("ASN1 OID: prime384v1\n");
                bb.Append("\n");
                bb.Append("NIST CURVE: P-384");
            }
            bb.Append("\n");
            bb.Append("Basic constraints: ");
            bb.Append(BasicConstraints);
            bb.Append("\n");
            bb.Append("SubjectKeyIdentifier: ");
            bb.Append(GXCommon.ToHex(SubjectKeyIdentifier, true));
            bb.Append("\n");
            bb.Append("KeyUsage: ");
            bb.Append(KeyUsage);
            bb.Append("\n");
            bb.Append("Signature Algorithm: ");
            bb.Append(SignatureAlgorithm.ToString());
            bb.Append("\n");
            bb.Append("Signature: ");
            bb.Append(GXCommon.ToHex(Signature, false));
            bb.Append("\n");
            return bb.ToString();
        }

        /// <summary>
        /// Load x509 certificate from the PEM file.
        /// </summary>
        /// <param name="path">File path. </param>
        /// <returns>Created GXx509Certificate object. </returns>
        public static GXx509Certificate Load(string path)
        {
            return FromPem(File.ReadAllText(path));
        }

        /// <summary>
        /// x509 certificate to PEM file.
        /// </summary>
        /// <param name="path">File path.</param>
        public void Save(string path)
        {
            File.WriteAllText(path, ToPem());
        }

        /// <summary>
        /// x509 certificate in PEM format.
        /// </summary>
        /// <returns>Public key as in PEM string.</returns>
        public string ToPem()
        {
            StringBuilder sb = new StringBuilder();
            if (PublicKey == null)
            {
                throw new System.ArgumentException("Public or private key is not set.");
            }
            if (!string.IsNullOrEmpty(Description))
            {
                sb.Append("#Description");
                sb.AppendLine(Description);
            }
            sb.AppendLine("-----BEGIN CERTIFICATE-----");
            sb.AppendLine(ToDer());
            sb.AppendLine("-----END CERTIFICATE-----");
            return sb.ToString();
        }

        /// <summary>
        /// x509 certificate in DER format.
        /// </summary>
        /// <returns>Public key as in PEM string.</returns>
        public string ToDer()
        {
            return GXCommon.ToBase64(Encoded);
        }

        /// <summary>
        /// Determines whether the supplied object represents the same value.
        /// </summary>
        /// <param name="obj">The object to compare.</param>
        /// <returns>True if the values are equal; otherwise, false.</returns>
        public override bool Equals(object obj)
        {
            if (obj is GXx509Certificate o)
            {
                if (SerialNumber == o.SerialNumber)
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
            return SerialNumber.GetHashCode();
        }

#if !WINDOWS_UWP

        /// <summary>
        /// Test is x509 file certified by the certifier.
        /// </summary>
        /// <param name="certifier">Public key of the certifier.</param>
        /// <returns>True, if certifier has certified the certificate.</returns>
        public bool IsCertified(GXPublicKey certifier)
        {
            if (certifier == null)
            {
                throw new ArgumentNullException(nameof(certifier));
            }
            //Get raw data
#if NET9_0_OR_GREATER
            if (!OperatingSystem.IsBrowser())
            {
                byte[] body = ReadSignedBody(Encoded, out byte[] signature, out HashAlgorithm algorithm);
                if (!GXAsn1Converter.IsEcdsaSignature(signature, certifier.Scheme == Ecc.P256 ? 32 : 48))
                {
                    return false;
                }
                using var key = Crypto.ECDsa.Create(new Crypto.ECParameters
                {
                    Curve = certifier.Scheme == Ecc.P256 ? Crypto.ECCurve.NamedCurves.nistP256 :
                        Crypto.ECCurve.NamedCurves.nistP384,
                    Q = new Crypto.ECPoint { X = certifier.X, Y = certifier.Y }
                });
                return key.VerifyData(body, signature, algorithm == HashAlgorithm.Sha256WithEcdsa ?
                    Crypto.HashAlgorithmName.SHA256 : Crypto.HashAlgorithmName.SHA384,
                    Crypto.DSASignatureFormat.Rfc3279DerSequence);
            }
#endif
            GXByteBuffer tmp2 = new GXByteBuffer();
            tmp2.Set(Encoded);
            GXAsn1Converter.GetNext(tmp2);
            tmp2.Size = tmp2.Position;
            tmp2.Position = 1;
            GXCommon.GetObjectCount(tmp2);
            GXEcdsa e = new GXEcdsa(certifier);
            int size = SignatureAlgorithm == HashAlgorithm.Sha256WithEcdsa ? 32 : 48;
            byte[] rawSignature = GXAsn1Converter.DecodeEcdsaSignature(Signature, size);
            return e.Verify(rawSignature, tmp2.SubArray(tmp2.Position, tmp2.Available));
        }
#endif //!WINDOWS_UWP

        /// <summary>Searches PEM and CER files for a certificate matching the system title.
        /// </summary>
        /// <returns>The matching certificate, or null if none is found.</returns>
        /// <param name="path">The directory containing PEM or CER certificate files.</param>
        /// <param name="systemtitle">The system title identifying the certificate subject.</param>
        [Obsolete]
        public static GXx509Certificate Search(string path, byte[] systemtitle)
        {
            string subject = GXAsn1Converter.SystemTitleToSubject(systemtitle);
            foreach (string it in Directory.GetFiles(path))
            {
                string ext = Path.GetExtension(it);
                if (string.Compare(ext, ".pem", true) == 0 || string.Compare(ext, ".cer", true) == 0)
                {
                    try
                    {
                        GXx509Certificate cert = FromPem(File.ReadAllText(it));
                        if (cert.Subject.Contains(subject))
                        {
                            return cert;
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine(ex.Message);
                    }
                }
            }
            return null;
        }

        /// <summary>Search x509 Certificate from the PEM file in given folder.
        /// </summary>
        /// <param name="folder">Folder to search.</param>
        /// <param name="type">Certificate type.</param>
        /// <returns> Created GXPkcs8 object.</returns>
        /// <param name="systemtitle">The system title identifying the certificate subject.</param>
        public static GXx509Certificate[] Search(string folder, CertificateType type, byte[] systemtitle)
        {
            KeyUsage usage;
            if (type == CertificateType.DigitalSignature)
            {
                usage = KeyUsage.DigitalSignature;
            }
            else if (type == CertificateType.KeyAgreement)
            {
                usage = KeyUsage.KeyAgreement;
            }
            else if (type == CertificateType.TLS)
            {
                usage = KeyUsage.DigitalSignature | KeyUsage.KeyAgreement;
            }
            else
            {
                usage = KeyUsage.None;
            }
            string subject = GXAsn1Converter.SystemTitleToSubject(systemtitle);
            List<GXx509Certificate> certificates = new List<GXx509Certificate>();
            foreach (string it in Directory.GetFiles(folder))
            {
                string ext = Path.GetExtension(it);
                if (string.Compare(ext, ".pem", true) == 0 || string.Compare(ext, ".cer", true) == 0)
                {
                    try
                    {
                        GXx509Certificate cert = FromPem(File.ReadAllText(it));
                        if ((usage == KeyUsage.None || cert.KeyUsage == usage) && cert.Subject.Contains(subject))
                        {
                            certificates.Add(cert);
                        }
                    }
                    catch (Exception ex)
                    {
                        System.Diagnostics.Debug.WriteLine(ex.Message);
                    }
                }
            }
            return certificates.ToArray();
        }

        /// <summary>
        /// Returns system title from the certificate.
        /// </summary>
        /// <returns>The eight-byte system title decoded from the certificate subject.</returns>
        public byte[] GetSystemTitle()
        {
            if (Subject == null)
            {
                return null;
            }
            return GXCommon.HexToBytes(GXAsn1Converter.HexSystemTitleFromSubject(Subject));
        }
    }
}
