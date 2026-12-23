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
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Secure;
using Gurux.DLMS.ASN;
using Gurux.DLMS.ASN.Enums;
using Gurux.DLMS.Ecdsa;
using Gurux.DLMS.Ecdsa.Enums;
using System.Numerics;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object manages application communication protection for one or more associations. It identifies the required security policy, cryptographic suite and communicating systems.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when provisioning protected meter communication or inspecting the security settings referenced by an association.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability depends on the object version reported by the meter (version 0: attributes 1-5; version 1: attributes 1-6). Use the version-specific descriptions above when an attribute's meaning or representation differs.</para>
    /// <para>The invocation counter, also called a frame counter, increases when messages are ciphered. It is usually exposed through a separate Data object. A meter can maintain separate counters for secured associations or communication ports; an incorrect counter can cause it to reject protected messages.</para>
    /// <para>When the meter requires counter synchronization, first read its counter through an unprotected association and close that association before establishing protected communication. See <see href="https://www.gurux.fi/InvocationCounter">invocation counter synchronization</see>.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSSecuritySetup" />.</para>
    /// <para>COSEM interface class 64.</para>
    /// </remarks>
    public class GXDLMSSecuritySetup : GXDLMSObject, IGXDLMSBase
    {
        private byte[] guek, gbek, gak;
        SecurityPolicy _securityPolicy = SecurityPolicy.None;

        /// <summary>
        /// Signing key of the server.
        /// </summary>
        internal KeyValuePair<GXPublicKey, GXPrivateKey>? SigningKey
        {
            get;
            set;
        }

        /// <summary>
        /// Key agreement key of the server.
        /// </summary>
        internal KeyValuePair<GXPublicKey, GXPrivateKey>? KeyAgreementKey
        {
            get;
            set;
        }

        /// <summary>
        /// TLS pair of the server.
        /// </summary>
        internal KeyValuePair<GXPublicKey, GXPrivateKey>? TlsKey
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the server certificates used by the local security setup implementation.
        /// </summary>
        internal GXx509CertificateCollection ServerCertificates
        {
            get;
            set;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSecuritySetup" /> class.
        /// </summary>
        public GXDLMSSecuritySetup()
            : this("0.0.43.0.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSecuritySetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSSecuritySetup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSecuritySetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSSecuritySetup(string ln, ushort sn)
        : base(ObjectType.SecuritySetup, ln, sn)
        {
            Version = 1;
            Certificates = new GXDLMSCertificateCollection();
            ServerCertificates = new GXx509CertificateCollection();
            if (Version < 2)
            {
                Guek = new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F };
                Gbek = new byte[] { 0x00, 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0A, 0x0B, 0x0C, 0x0D, 0x0E, 0x0F };
                Gak = new byte[] { 0xD0, 0xD1, 0xD2, 0xD3, 0xD4, 0xD5, 0xD6, 0xD7, 0xD8, 0xD9, 0xDA, 0xDB, 0xDC, 0xDD, 0xDE, 0xDF };
            }
        }

        /// <summary>
        /// Block cipher key.
        /// </summary>
        public byte[] Guek
        {
            get
            {
                return guek;
            }
            set
            {
                if ((SecuritySuite != SecuritySuite.Suite2 && value != null && value.Length != 16 && value.Length != 0) ||
                    SecuritySuite == SecuritySuite.Suite2 && value != null && value.Length != 32 && value.Length != 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Guek));
                }
                guek = value;
            }
        }

        /// <summary>
        /// Broadcast block cipher key.
        /// </summary>
        public byte[] Gbek
        {
            get
            {
                return gbek;
            }
            set
            {
                if ((SecuritySuite != SecuritySuite.Suite2 && value != null && value.Length != 16 && value.Length != 0) ||
                    SecuritySuite == SecuritySuite.Suite2 && value != null && value.Length != 32 && value.Length != 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Gbek));
                }
                gbek = value;
            }
        }

        /// <summary>
        /// Authentication key.
        /// </summary>
        public byte[] Gak
        {
            get
            {
                return gak;
            }
            set
            {
                if ((SecuritySuite != SecuritySuite.Suite2 && value != null && value.Length != 16 && value.Length != 0) ||
                    SecuritySuite == SecuritySuite.Suite2 && value != null && value.Length != 32 && value.Length != 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(Gak));
                }
                gak = value;
            }
        }

        /// <summary>
        /// Master key.
        /// </summary>
        public byte[] Kek
        {
            get;
            set;
        }

        /// <summary>
        /// <para><b>Security policy (version 0)</b></para>
        /// <para>Selects no protection, authentication of all messages, encryption of all messages, or both authentication and encryption.</para>
        /// <para><b>Security policy (version 1)</b></para>
        /// <para>Defines separate authentication, encryption and digital signature requirements for requests and responses using a set of policy flags.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Security policy).</para>
        /// </remarks>
        [XmlIgnore()]
        public SecurityPolicy SecurityPolicy
        {
            get
            {
                return _securityPolicy;
            }
            set
            {
                if (Version == 0)
                {
                    switch (value)
                    {
                        case SecurityPolicy.None:
                        case SecurityPolicy.Authenticated:
                        case SecurityPolicy.Encrypted:
                        case SecurityPolicy.AuthenticatedEncrypted:
                            break;
                        default:
                            throw new Exception(string.Format("Invalid security policy value {0} for Version 0.", value));
                    }
                }
                else if (Version == 1)
                {
                    if (((Convert.ToByte(value)) & 0x3) != 0)
                    {
                        throw new Exception(string.Format("Invalid security policy value {0} for version 1.", value));
                    }
                }
                _securityPolicy = value;
            }
        }

        /// <summary>
        /// <para><b>Security suite (version 0)</b></para>
        /// <para>Specifies suite 0: AES-GCM-128 authenticated encryption and AES-128 key wrapping.</para>
        /// <para><b>Security suite (version 1)</b></para>
        /// <para>Selects suite 0, 1 or 2. Suites 1 and 2 support digital signatures and key agreement in addition to authenticated encryption, with the algorithms and key sizes defined by the selected suite.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Security suite).</para>
        /// </remarks>
        [XmlIgnore()]
        public SecuritySuite SecuritySuite
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the client system in protected communication. This identifier is distinct from its network address.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Client system title).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] ClientSystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the meter's server system in protected communication.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Server system title).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] ServerSystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists certificate information associated with public key security, including certificate role and identity details.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Certificates).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSCertificateCollection Certificates
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, SecurityPolicy, SecuritySuite,
                              ClientSystemTitle, ServerSystemTitle, Certificates};
        }

        /// <summary>
        /// Get security enum as integer value.
        /// </summary>
        /// <param name="security">Security level.</param>
        /// <returns>Integer value of security level.</returns>
        private static int GetSecurityValue(Security security)
        {
            int value;
            switch (security)
            {
                case Security.None:
                    value = 0;
                    break;
                case Security.Authentication:
                    value = 1;
                    break;
                case Security.Encryption:
                    value = 2;
                    break;
                case Security.AuthenticationEncryption:
                    value = 3;
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Invalid Security enum.");
            }
            return value;
        }

        /// <summary>
        /// Builds the request to invoke the activate action.
        /// <para>Activates and strengthens the security policy.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="security">New security level.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Activate(GXDLMSClient client, Security security)
        {
            return client.Method(this, 1, GetSecurityValue(security), DataType.Enum);
        }

        /// <summary>
        /// Builds the request to invoke the activate action.
        /// <para>Activates and strengthens the security policy.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="policy">The security policy to activate.</param>
        public byte[][] Activate(GXDLMSClient client, SecurityPolicy policy)
        {
            return client.Method(this, 1, (byte)policy, DataType.Enum);
        }

        /// <summary>
        /// Builds the request to invoke the global key transfer action.
        /// <para>Transfer symmetric keys.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="kek">The key-encrypting key used to wrap the transferred keys.</param>
        /// <param name="list">The global key types and their unwrapped key bytes; each key is wrapped with the key-encrypting key before transfer.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] GlobalKeyTransfer(
            GXDLMSClient client,
            byte[] kek,
            List<KeyValuePair<GlobalKeyType, byte[]>> list)
        {
            if (list == null || list.Count == 0)
            {
                throw new ArgumentException("Invalid list. It is empty.");
            }
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Array);
            bb.SetUInt8((byte)list.Count);
            byte[] tmp;
            foreach (KeyValuePair<GlobalKeyType, byte[]> it in list)
            {
                bb.SetUInt8(DataType.Structure);
                bb.SetUInt8(2);
                GXCommon.SetData(client.Settings, bb, DataType.Enum, it.Key);
                tmp = GXDLMSSecureClient.Encrypt(kek, it.Value);
                GXCommon.SetData(client.Settings, bb, DataType.OctetString, tmp);
            }
            return client.Method(this, 2, bb.Array(), DataType.Array);
        }

        /// <summary>
        /// Builds the request to invoke the key agreement action.
        /// <para>Agrees public/private keys.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="list">The global key types and their key-agreement data to send to the device.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] KeyAgreement(GXDLMSClient client, List<KeyValuePair<GlobalKeyType, byte[]>> list)
        {
            if (list == null || list.Count == 0)
            {
                throw new ArgumentException("Invalid list. It is empty.");
            }
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Array);
            bb.SetUInt8((byte)list.Count);
            foreach (KeyValuePair<GlobalKeyType, byte[]> it in list)
            {
                bb.SetUInt8(DataType.Structure);
                bb.SetUInt8(2);
                GXCommon.SetData(client.Settings, bb, DataType.Enum, it.Key);
                GXCommon.SetData(client.Settings, bb, DataType.OctetString, it.Value);
            }
            return client.Method(this, 3, bb.Array(), DataType.Array);
        }
#if !WINDOWS_UWP
        /// <summary>
        /// Builds the request to invoke the key agreement action.
        /// <para>Agrees public/private keys.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] KeyAgreement(GXDLMSSecureClient client)
        {
            if (Version == 0)
            {
                throw new ArgumentException("Public and private key isn't implemented for version 0.");
            }
            if (client.Ciphering.EphemeralKeyPair.Value == null)
            {
                throw new ArgumentException("Invalid Ephemeral key.");
            }
            if (client.Ciphering.SigningKeyPair.Value == null)
            {
                throw new ArgumentException("Invalid Signiture key.");
            }
            GXByteBuffer bb = new GXByteBuffer();
            //Add Ephemeral public key.
            bb.Set(client.Ciphering.EphemeralKeyPair.Value.RawValue, 1, client.Ciphering.EphemeralKeyPair.Value.RawValue.Length - 1);
            //Add signature.
            byte[] sign = GXSecure.GetEphemeralPublicKeySignature(0, client.Ciphering.EphemeralKeyPair.Key,
                client.Ciphering.SigningKeyPair.Value);
            bb.Set(sign);
            List<KeyValuePair<GlobalKeyType, byte[]>> list = new List<KeyValuePair<GlobalKeyType, byte[]>>();
            list.Add(new KeyValuePair<GlobalKeyType, byte[]>(GlobalKeyType.UnicastEncryption, bb.Array()));
            return KeyAgreement(client, list);
        }
#endif //!WINDOWS_UWP

        /// <summary>
        /// Builds the request to invoke the generate key pair action.
        /// <para>Generate public/private key pair.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 4. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="type">The certificate usage identifying the key pair to generate.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] GenerateKeyPair(GXDLMSClient client, CertificateType type)
        {
            return client.Method(this, 4, type, DataType.Enum);
        }

        /// <summary>
        /// Builds the request to invoke the generate certificate action.
        /// <para>Generates certificate request</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 5. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="type">The certificate usage identifying the key pair for the certificate signing request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] GenerateCertificate(GXDLMSClient client, CertificateType type)
        {
            return client.Method(this, 5, type, DataType.Enum);
        }

        /// <summary>
        /// Builds the request to invoke the import action.
        /// <para>Imports certificate.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 6. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="certificate">The X.509 certificate to import into the device's certificate store.</param>
        [Obsolete("Use ImportCertificate instead.")]
        public byte[][] Import(GXDLMSClient client, GXx509Certificate certificate)
        {
            return ImportCertificate(client, certificate.Encoded);
        }

        /// <summary>
        /// Builds the request to invoke the import certificate action.
        /// <para>Imports certificate.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 6. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <param name="certificate">The X.509 certificate to import into the device's certificate store.</param>
        public byte[][] ImportCertificate(GXDLMSClient client, GXx509Certificate certificate)
        {
            return ImportCertificate(client, certificate.Encoded);
        }

        /// <summary>
        /// Builds the request to invoke the import certificate action.
        /// <para>Imports certificate.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 6. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="key">The complete X.509 certificate encoded in DER format.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] ImportCertificate(GXDLMSClient client, byte[] key)
        {
            return client.Method(this, 6, key, DataType.OctetString);
        }

        /// <summary>
        /// Builds the request to invoke the export certificate by entity action.
        /// <para>Exports certificate.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 7. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="entity">Whether the certificate belongs to a client, server or certification authority.</param>
        /// <param name="type">The certificate usage, such as digital signature or key agreement.</param>
        /// <param name="systemTitle">The system title identifying the certificate owner.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] ExportCertificateByEntity(GXDLMSClient client, CertificateEntity entity, CertificateType type, byte[] systemTitle)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            //Add enum
            bb.SetUInt8(DataType.Enum);
            bb.SetUInt8(0);
            //Add certificate_identification_by_entity
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(3);
            //Add certificate_entity
            bb.SetUInt8(DataType.Enum);
            bb.SetUInt8(entity);
            //Add certificate_type
            bb.SetUInt8(DataType.Enum);
            bb.SetUInt8(type);
            //system_title
            GXCommon.SetData(client.Settings, bb, DataType.OctetString, systemTitle);
            return client.Method(this, 7, bb.Array(), DataType.Structure);
        }

        /// <summary>
        /// Verify that issuer is in ASN1 format.
        /// </summary>
        /// <param name="issuer">The DER-encoded certificate issuer distinguished name.</param>
        private static void VerifyIssuer(byte[] issuer)
        {
            //Verify that issuer is in ASN1 format.
            try
            {
                if (issuer == null || issuer.Length == 0)
                {
                    throw new ArgumentException();
                }
                GXAsn1Converter.FromByteArray(issuer);
            }
            catch (Exception)
            {
                throw new ArgumentException("Invalid issuer. Issuer must be in ASN1 format.");
            }
        }

        /// <summary>
        /// Builds the request to invoke the export certificate by serial action.
        /// <para>Exports certificate.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 7. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="serialNumber">The certificate serial number, used together with the issuer to identify the certificate.</param>
        /// <param name="issuer">The DER-encoded certificate issuer distinguished name.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] ExportCertificateBySerial(GXDLMSClient client, BigInteger serialNumber, byte[] issuer)
        {
            VerifyIssuer(issuer);
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            //Add enum
            bb.SetUInt8(DataType.Enum);
            bb.SetUInt8(1);
            //Add certificate_identification_by_entity
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            //serialNumber
            byte[] sn = GXAsn1Converter.ToByteArray(new GXAsn1Integer(serialNumber));
            GXCommon.SetData(client.Settings, bb, DataType.OctetString, sn);
            //issuer
            GXCommon.SetData(client.Settings, bb, DataType.OctetString, issuer);
            return client.Method(this, 7, bb.Array(), DataType.Structure);
        }

        /// <summary>
        /// Builds the request to invoke the remove certificate by entity action.
        /// <para>Removes certificate.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 8. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="entity">Whether the certificate belongs to a client, server or certification authority.</param>
        /// <param name="type">The certificate usage, such as digital signature or key agreement.</param>
        /// <param name="systemTitle">The system title identifying the certificate owner.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] RemoveCertificateByEntity(GXDLMSClient client, CertificateEntity entity, CertificateType type, byte[] systemTitle)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            //Add enum
            bb.SetUInt8(DataType.Enum);
            bb.SetUInt8(0);
            //Add certificate_identification_by_entity
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(3);
            //Add certificate_entity
            bb.SetUInt8(DataType.Enum);
            bb.SetUInt8(entity);
            //Add certificate_type
            bb.SetUInt8(DataType.Enum);
            bb.SetUInt8(type);
            //system_title
            GXCommon.SetData(client.Settings, bb, DataType.OctetString, systemTitle);
            return client.Method(this, 8, bb.Array(), DataType.Structure);
        }

        /// <summary>
        /// Builds the request to invoke the remove certificate by serial action.
        /// <para>Removes certificate.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 8. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="serialNumber">The certificate serial number, used together with the issuer to identify the certificate.</param>
        /// <param name="issuer">The DER-encoded certificate issuer distinguished name.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] RemoveCertificateBySerial(GXDLMSClient client, BigInteger serialNumber, byte[] issuer)
        {
            VerifyIssuer(issuer);
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            //Add enum
            bb.SetUInt8(DataType.Enum);
            bb.SetUInt8(1);
            //Add certificate_identification_by_entity
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            //serialNumber
            byte[] sn = GXAsn1Converter.ToByteArray(new GXAsn1Integer(serialNumber));
            GXCommon.SetData(client.Settings, bb, DataType.OctetString, sn);
            //issuer
            GXCommon.SetData(client.Settings, bb, DataType.OctetString, issuer);
            return client.Method(this, 8, bb.Array(), DataType.Structure);
        }

#if !WINDOWS_UWP
        /// <summary>
        /// Update ephemeral keys.
        /// </summary>
        /// <param name="value">The value to encode or assign.</param>
        /// <returns>List of Parsed key id and GUAK. This is for debugging purpose.</returns>
        /// <param name="client">The DLMS client providing the session settings and object context.</param>
        public List<KeyValuePair<GlobalKeyType, byte[]>> UpdateEphemeralKeys(GXDLMSSecureClient client, byte[] value)
        {
            return UpdateEphemeralKeys(client, new GXByteBuffer(value));
        }
#endif //!WINDOWS_UWP

#if !WINDOWS_UWP
        /// <summary>
        /// Update ephemeral keys.
        /// </summary>
        /// <param name="client">The DLMS client providing the session settings and object context.</param>
        /// <param name="value">Received reply from the server.</param>
        /// <returns>List of Parsed key id and GUAK. This is for debugging purpose.</returns>
        public List<KeyValuePair<GlobalKeyType, byte[]>> UpdateEphemeralKeys(GXDLMSSecureClient client, GXByteBuffer value)
        {
            if (client == null)
            {
                throw new ArgumentNullException(nameof(client));
            }
            if (value.GetUInt8() != (byte)DataType.Array)
            {
                throw new ArgumentOutOfRangeException("Invalid tag.");
            }
            GXEcdsa c = new GXEcdsa(client.Ciphering.EphemeralKeyPair.Key);
            int count = GXCommon.GetObjectCount(value);
            List<KeyValuePair<GlobalKeyType, byte[]>> list = new List<KeyValuePair<GlobalKeyType, byte[]>>();
            for (int pos = 0; pos != count; ++pos)
            {
                if (value.GetUInt8() != (byte)DataType.Structure)
                {
                    throw new ArgumentOutOfRangeException("Invalid tag.");
                }
                if (value.GetUInt8() != 2)
                {
                    throw new ArgumentOutOfRangeException("Invalid length.");
                }
                if (value.GetUInt8() != (byte)DataType.Enum)
                {
                    throw new ArgumentOutOfRangeException("Invalid key id data type.");
                }
                int keyId = value.GetUInt8();
                if (keyId > 4)
                {
                    throw new ArgumentOutOfRangeException("Invalid key type.");
                }
                if (value.GetUInt8() != (byte)DataType.OctetString)
                {
                    throw new ArgumentOutOfRangeException("Invalid tag.");
                }
                if (GXCommon.GetObjectCount(value) != 128)
                {
                    throw new ArgumentOutOfRangeException("Invalid length.");
                }
                //Get ephemeral public key server.
                GXByteBuffer key = new GXByteBuffer();
                key.SetUInt8(4);
                key.Set(value, 64);
                GXPublicKey targetEphemeralKey = GXPublicKey.FromRawBytes(key.Array());
                //Get ephemeral public key signature server.
                byte[] signature = new byte[64];
                value.Get(signature);
                key.SetUInt8(0, (byte)keyId);
                //Verify signature.
                if (!GXSecure.ValidateEphemeralPublicKeySignature(key.Array(), signature, client.Ciphering.SigningKeyPair.Key))
                {
                    throw new GXDLMSCipherException("Invalid signature.");
                }
                byte[] z = c.GenerateSecret(targetEphemeralKey);
                System.Diagnostics.Debug.WriteLine("Shared secret:" + GXCommon.ToHex(z, true));
                GXByteBuffer kdf = new GXByteBuffer();
                kdf.Set(GXSecure.GenerateKDF(client.SecuritySuite, z,
                    AlgorithmId.AesGcm128,
                    client.Ciphering.SystemTitle,
                    client.Settings.SourceSystemTitle, null, null));
                System.Diagnostics.Debug.WriteLine("KDF:" + kdf.ToString());
                list.Add(new KeyValuePair<GlobalKeyType, byte[]>((GlobalKeyType)keyId, kdf.SubArray(0, 16)));
            }
            //Update ephemeral keys.
            foreach (KeyValuePair<GlobalKeyType, byte[]> it in list)
            {
                switch (it.Key)
                {
                    case GlobalKeyType.UnicastEncryption:
                        client.Settings.EphemeralBlockCipherKey = it.Value;
                        break;
                    case GlobalKeyType.BroadcastEncryption:
                        client.Settings.EphemeralBroadcastBlockCipherKey = it.Value;
                        break;
                    case GlobalKeyType.Authentication:
                        client.Settings.EphemeralAuthenticationKey = it.Value;
                        break;
                    case GlobalKeyType.Kek:
                        client.Settings.EphemeralKek = it.Value;
                        break;
                }
            }
            return list;
        }
#endif //!WINDOWS_UWP

        #region IGXDLMSBase Members

        /// <summary>
        /// Maps a COSEM certificate type to the corresponding X.509 key-usage flags.
        /// </summary>
        /// <param name="type">The requested DLMS data type or certificate usage.</param>
        /// <returns>The key-usage flags associated with the certificate type.</returns>
        private static KeyUsage CertificateTypeToKeyUsage(CertificateType type)
        {
            KeyUsage k;
            switch (type)
            {
                case CertificateType.DigitalSignature:
                    k = KeyUsage.DigitalSignature;
                    break;
                case CertificateType.KeyAgreement:
                    k = KeyUsage.KeyAgreement;
                    break;
                case CertificateType.TLS:
                    k = KeyUsage.DigitalSignature | KeyUsage.KeyAgreement;
                    break;
                case CertificateType.Other:
                    k = KeyUsage.CrlSign;
                    break;
                default:
                    // At least one bit must be used.
                    k = KeyUsage.None;
                    break;
            }
            return k;
        }

        /// <summary>
        /// Find certificate using entity information.
        /// </summary>
        /// <param name="certificates">Certificate collection.</param>
        /// <param name="entity">Whether the certificate belongs to a client, server or certification authority.</param>
        /// <param name="type">The certificate usage, such as digital signature or key agreement.</param>
        /// <param name="systemtitle">System title.</param>
        /// <returns>The first certificate matching the requested usage and system-title subject, or null if none is found.</returns>
        private static GXx509Certificate FindCertificateByEntity(GXx509CertificateCollection certificates, CertificateEntity entity, CertificateType type, byte[] systemtitle)
        {
            String subject = GXAsn1Converter.SystemTitleToSubject(systemtitle);
            KeyUsage k = CertificateTypeToKeyUsage(type);
            foreach (GXx509Certificate it in certificates)
            {
                if ((it.KeyUsage & k) != 0 && it.Subject.Contains(subject))
                {
                    return it;
                }
            }
            return null;
        }

        /// <summary>
        /// Find certificate using serial information.
        /// </summary>
        /// <param name="certificates">Certificate collection.</param>
        /// <param name="serialNumber">The certificate serial number, used together with the issuer to identify the certificate.</param>
        /// <param name="issuer">The DER-encoded certificate issuer distinguished name.</param>
        /// <returns>The first certificate matching both serial number and issuer, or null if none is found.</returns>
        private static GXx509Certificate FindCertificateBySerial(GXx509CertificateCollection certificates, byte[] serialNumber, string issuer)
        {
            foreach (GXx509Certificate it in certificates)
            {
                if (GXCommon.ToHex(it.SerialNumber.ToByteArray(), false) == GXCommon.ToHex(serialNumber, false) && it.Issuer == issuer)
                {
                    return it;
                }
            }
            return null;
        }

        /// <summary>
        /// Selects the elliptic curve used by the specified security suite.
        /// </summary>
        /// <param name="suite">The security suite selecting the elliptic curve.</param>
        /// <returns>The curve selected for the security suite.</returns>
        private static Ecc GetEcc(SecuritySuite suite)
        {
            if (suite == Enums.SecuritySuite.Suite1)
            {
                return Ecc.P256;
            }
            return Ecc.P384;
        }

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            try
            {
                if (SecuritySuite == SecuritySuite.Suite0 && e.Index > 3)
                {
#if !WINDOWS_UWP
                    throw new ArgumentOutOfRangeException(Properties.Resources.InvalidSecuritySuiteVersion);
#endif //!WINDOWS_UWP
                }
                switch (e.Index)
                {
                    case 1:
                        SecurityPolicy = (SecurityPolicy)Convert.ToByte(e.Parameters);
                        break;
                    case 2:
                        KeyTransfer(settings, e);
                        break;
                    case 3:
                        return InvokeKeyAgreement(settings, e);
                    case 4:
                        GenerateKeyPair(e);
                        break;
#if !WINDOWS_UWP
                    case 5:
                        return GenerateCertificateRequest(settings, e);
#endif //!WINDOWS_UWP
                    case 6:
                        ImportCertificate(settings, e);
                        break;
                    case 7:
                        return ExportCertificate(e);
                    case 8:
                        RemoveCertificate(e);
                        break;
                    default:
                        e.Error = ErrorCode.InconsistentClass;
                        break;
                }
            }
            catch (Exception)
            {
                e.Error = ErrorCode.InconsistentClass;
            }
            //Return standard reply.
            return null;
        }

        /// <summary>
        /// Removes the server certificate identified by the action parameters.
        /// </summary>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void RemoveCertificate(ValueEventArgs e)
        {
            List<Object> tmp = (List<object>)e.Parameters;
            byte type = Convert.ToByte(tmp[0]);
            tmp = (List<Object>)tmp[1];
            GXx509Certificate cert = null;
            if (type == 0)
            {
                cert = FindCertificateByEntity(ServerCertificates, (CertificateEntity)tmp[1], (CertificateType)tmp[2], (byte[])tmp[3]);
            }
            else if (type == 1)
            {
                Array.Reverse((byte[])tmp[0]);
                cert = ServerCertificates.FindBySerial(new BigInteger((byte[])tmp[0]), ASCIIEncoding.ASCII.GetString((byte[])tmp[1]));
            }
            if (cert == null)
            {
                e.Error = ErrorCode.InconsistentClass;
            }
            else
            {
                ServerCertificates.Remove(cert);
            }
        }

        /// <summary>
        /// Imports and validates the certificate supplied in the action parameters.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void ImportCertificate(GXDLMSSettings settings, ValueEventArgs e)
        {
            GXx509Certificate cert = new GXx509Certificate((byte[])e.Parameters);
            byte[] st = ServerSystemTitle;
            if (st == null)
            {
                st = settings.Cipher.SystemTitle;
            }
            String serverSubject = GXAsn1Converter.SystemTitleToSubject(st);
            // If server certification is added.
            bool isServerCert = cert.Subject.Contains(serverSubject);
            if (cert.KeyUsage != KeyUsage.KeyAgreement && cert.KeyUsage != KeyUsage.DigitalSignature
                    && cert.KeyUsage != (KeyUsage.KeyAgreement | KeyUsage.DigitalSignature))
            {
                // At least one bit must be used.
                e.Error = ErrorCode.InconsistentClass;
            }
            else
            {
                // Remove old certificate if it exists.
                List<GXx509Certificate> list = ServerCertificates.GetCertificates(cert.KeyUsage);
                foreach (GXx509Certificate it in list)
                {
                    bool isServer = it.Subject.Contains(serverSubject);
                    if (isServer == isServerCert)
                    {
                        ServerCertificates.Remove(it);
                    }
                }
            }
            ServerCertificates.Add(cert);
            System.Diagnostics.Debug.WriteLine("New certificate imported: " + cert.SerialNumber);
        }

        /// <summary>
        /// Finds the certificate identified by the action parameters and returns its encoded bytes.
        /// </summary>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        /// <returns>The encoded certificate, or null if the requested certificate cannot be exported.</returns>
        private byte[] ExportCertificate(ValueEventArgs e)
        {
            List<Object> tmp = (List<Object>)e.Parameters;
            byte type = Convert.ToByte(tmp[0]);
            GXx509Certificate cert = null;
            tmp = (List<Object>)tmp[1];
            lock (ServerCertificates)
            {
                if (type == 0)
                {
                    cert = FindCertificateByEntity(ServerCertificates, (CertificateEntity)Convert.ToByte(tmp[0]), (CertificateType)Convert.ToByte(tmp[1]), (byte[])tmp[2]);
                }
                else if (type == 1)
                {
                    string issuer;
                    try
                    {
                        issuer = GetStringFromAsn1((byte[])tmp[1]);
                    }
                    catch (Exception)
                    {
                        issuer = ASCIIEncoding.ASCII.GetString((byte[])tmp[1]);
                    }
                    GXAsn1Integer sn = (GXAsn1Integer)GXAsn1Converter.FromByteArray((byte[])tmp[0]);
                    cert = ServerCertificates.FindBySerial(sn.ToBigInteger(), issuer);
                }
                if (cert == null)
                {
                    e.Error = ErrorCode.InconsistentClass;
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Export certificate: " + cert.SerialNumber);
                    return cert.Encoded;
                }
            }
            return null;
        }

        /// <summary>
        /// Generates the key pair selected by the action parameters for the configured security suite.
        /// </summary>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void GenerateKeyPair(ValueEventArgs e)
        {
            if (SecuritySuite == SecuritySuite.Suite0)
            {
#if !WINDOWS_UWP
                throw new ArgumentOutOfRangeException(Properties.Resources.InvalidSecuritySuiteVersion);
#endif //!WINDOWS_UWP
            }
            CertificateType key = (CertificateType)Convert.ToInt32(e.Parameters);
            KeyValuePair<GXPublicKey, GXPrivateKey> value = GXEcdsa.GenerateKeyPair(GetEcc(SecuritySuite));
            switch (key)
            {
                case CertificateType.DigitalSignature:
                    SigningKey = value;
                    break;
                case CertificateType.KeyAgreement:
                    KeyAgreementKey = value;
                    break;
                default:
                    TlsKey = value;
                    break;
            }
        }

#if !WINDOWS_UWP
        /// <summary>
        /// Creates a signed certificate request for the key pair selected by the action parameters.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        /// <returns>The encoded certificate signing request, or null if the selected key pair is unavailable.</returns>
        private byte[] GenerateCertificateRequest(GXDLMSSettings settings, ValueEventArgs e)
        {
            CertificateType key = (CertificateType)Convert.ToInt32(e.Parameters);
            KeyValuePair<GXPublicKey, GXPrivateKey> kp = default(KeyValuePair<GXPublicKey, GXPrivateKey>);
            byte[] st = ServerSystemTitle;
            if (st == null)
            {
                st = settings.Cipher.SystemTitle;
            }

            switch (key)
            {
                case CertificateType.DigitalSignature:
                    kp = SigningKey.Value;
                    break;
                case CertificateType.KeyAgreement:
                    kp = KeyAgreementKey.Value;
                    break;
                case CertificateType.TLS:
                    kp = TlsKey.Value;
                    break;
                default:
                    break;
            }
            if (kp.Key != null)
            {
                GXPkcs10 pkc10 = GXPkcs10.CreateCertificateSigningRequest(kp, GXAsn1Converter.SystemTitleToSubject(st));
                return pkc10.Encoded;
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            return null;
        }

#endif //!WINDOWS_UWP

        /// <summary>
        /// Unwraps transferred keys and stores them for activation after the action response is generated.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void KeyTransfer(GXDLMSSettings settings, ValueEventArgs e)
        {
            // Validate and unwrap the whole batch with the original KEK before
            // publishing any key. A rejected transfer must leave every key intact.
            var staged = new Dictionary<GlobalKeyType, byte[]>();
            if (!(e.Parameters is List<object> values) || values.Count == 0)
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return;
            }
            try
            {
                foreach (object value in values)
                {
                    if (!(value is List<object> item) || item.Count != 2 || !(item[1] is byte[] data))
                        throw new ArgumentException("Invalid key transfer structure.");
                    GlobalKeyType type = (GlobalKeyType)Convert.ToInt32(item[0]);
                    if (type != GlobalKeyType.UnicastEncryption && type != GlobalKeyType.BroadcastEncryption &&
                        type != GlobalKeyType.Authentication && type != GlobalKeyType.Kek || staged.ContainsKey(type))
                        throw new ArgumentException("Invalid or repeated key identifier.");
                    byte[] key = GXDLMSSecureClient.Decrypt(settings.Kek, data);
                    if (key.Length != (SecuritySuite == SecuritySuite.Suite2 ? 32 : 16))
                        throw new ArgumentException("Invalid key length.");
                    staged.Add(type, key);
                }
            }
            catch (Exception)
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return;
            }
            foreach (var pair in staged)
            {
                switch (pair.Key)
                {
                    case GlobalKeyType.UnicastEncryption: Guek = pair.Value; break;
                    case GlobalKeyType.BroadcastEncryption: Gbek = pair.Value; break;
                    case GlobalKeyType.Authentication: Gak = pair.Value; break;
                    case GlobalKeyType.Kek: Kek = pair.Value; break;
                }
            }
        }

        /// <summary>
        /// Processes the peer key-agreement data and generates the server key-agreement response.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        /// <returns>The encoded key-agreement response, or null when no response data is generated.</returns>
        private byte[] InvokeKeyAgreement(GXDLMSSettings settings, ValueEventArgs e)
        {
            List<Object> tmp = (List<Object>)(e.Parameters as List<Object>)[0];
            byte keyId = (byte)tmp[0];
            if (keyId != 0)
            {
                e.Error = ErrorCode.InconsistentClass;
            }
            else
            {
                byte[] data = (byte[])tmp[0];
                // ephemeral public key
                GXByteBuffer data2 = new GXByteBuffer(65);
                data2.SetUInt8(keyId);
                data2.Set(data, 0, 64);
                GXByteBuffer sign = new GXByteBuffer();
                sign.Set(data, 64, 64);
                GXPublicKey pk = null;
                string subject = GXAsn1Converter.SystemTitleToSubject(settings.SourceSystemTitle);
                foreach (GXx509Certificate it in settings.Cipher.Certificates)
                {
                    if ((it.KeyUsage & KeyUsage.DigitalSignature) != 0 && it.Subject == subject)
                    {
                        pk = it.PublicKey;
                        break;
                    }
                }
                if (pk == null) //TODO:|| !GXSecure.ValidateEphemeralPublicKeySignature(data2.Array(), sign.Array(), pk))
                {
                    e.Error = ErrorCode.InconsistentClass;
                    settings.TargetEphemeralKey = null;
                }
                else
                {
                    settings.TargetEphemeralKey = GXPublicKey.FromRawBytes(data2.SubArray(1, 64));
                    // Generate ephemeral keys.
                    KeyValuePair<GXPublicKey, GXPrivateKey> eKpS = settings.Cipher.EphemeralKeyPair;
                    if (eKpS.Key == null)
                    {
                        eKpS = GXEcdsa.GenerateKeyPair(GetEcc(SecuritySuite));
                        settings.Cipher.EphemeralKeyPair = eKpS;
                    }
                }
            }
            return null;
        }

        /// <summary>
        /// Start to use new keys after reply is generated.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <param name="e">The action arguments containing the transferred global key types and wrapped key bytes.</param>
        internal void ApplyKeys(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Error != ErrorCode.Ok) return;
            // KeyTransfer has already validated and atomically unwrapped this batch.
            // Do not unwrap again: the batch may replace KEK before another key.
            foreach (List<object> item in (List<object>)e.Parameters)
            {
                switch ((GlobalKeyType)Convert.ToInt32(item[0]))
                {
                    case GlobalKeyType.UnicastEncryption:
                        settings.Cipher.BlockCipherKey = Guek;
                        settings.EphemeralBlockCipherKey = Guek;
                        break;
                    case GlobalKeyType.BroadcastEncryption:
                        settings.Cipher.BroadcastBlockCipherKey = Gbek;
                        settings.EphemeralBroadcastBlockCipherKey = Gbek;
                        break;
                    case GlobalKeyType.Authentication:
                        settings.Cipher.AuthenticationKey = Gak;
                        settings.EphemeralAuthenticationKey = Gak;
                        break;
                    case GlobalKeyType.Kek: settings.Kek = Kek; break;
                }
            }
        }

        /// <inheritdoc />
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = new List<int>();
            //LN is static and read only once.
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                attributes.Add(1);
            }
            //SecurityPolicy
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //SecuritySuite
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //ClientSystemTitle
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //ServerSystemTitle
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            if (Version > 0)
            {
                //Certificates
                if (all || CanRead(6))
                {
                    attributes.Add(6);
                }
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            List<string> list = new List<string>
            {
                Internal.GXCommon.GetLogicalNameString(),
                "Security Policy",
                "Security Suite",
                "Client System Title",
                "Server System Title"
            };
            if (Version > 0)
            {
                list.Add("Certificates");
            }
            return list.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            List<string> list = new List<string>
            {
                "Security activate",
                "Key transfer"
            };
            if (Version > 0)
            {
                list.Add("Key agreement");
                list.Add("Generate key pair");
                list.Add("Generate certificate request");
                list.Add("Import certificate");
                list.Add("Export certificate");
                list.Add("Remove certificate");
            }
            return list.ToArray();
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 1;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            if (Version == 0)
            {
                return 5;
            }
            return 6;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            if (Version == 0)
            {
                return 2;
            }
            return 8;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            if (index == 1)
            {
                return DataType.OctetString;
            }
            if (index == 2)
            {
                return DataType.Enum;
            }
            if (index == 3)
            {
                return DataType.Enum;
            }
            if (index == 4)
            {
                return DataType.OctetString;
            }
            if (index == 5)
            {
                return DataType.OctetString;
            }
            if (Version > 0 && index == 6)
            {
                return DataType.Array;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <summary>
        /// Encodes the server certificate collection as COSEM certificate information structures.
        /// </summary>
        /// <returns>The DLMS-encoded certificate information array exposed by the security setup object.</returns>
        private byte[] GetSertificates()
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8((byte)DataType.Array);
            GXCommon.SetObjectCount(ServerCertificates.Count, bb);
            foreach (GXx509Certificate it in ServerCertificates)
            {
                GXAsn1Sequence seq = (GXAsn1Sequence)GXAsn1Converter.FromByteArray(it.RawData);
                bb.SetUInt8(DataType.Structure);
                GXCommon.SetObjectCount(6, bb);
                bb.SetUInt8(DataType.Enum);
                if (it.BasicConstraints)
                {
                    bb.SetUInt8(CertificateEntity.CertificationAuthority);
                }
                else if (it.Subject.Contains(GXAsn1Converter.SystemTitleToSubject(ServerSystemTitle)))
                {
                    bb.SetUInt8(CertificateEntity.Server);
                }
                else
                {
                    bb.SetUInt8(CertificateEntity.Client);
                }
                bb.SetUInt8(DataType.Enum);
                if (it.KeyUsage == (KeyUsage.DigitalSignature | KeyUsage.KeyAgreement))
                {
                    bb.SetUInt8(CertificateType.TLS);
                }
                else if (it.KeyUsage == KeyUsage.DigitalSignature)
                {
                    bb.SetUInt8(CertificateType.DigitalSignature);
                }
                else if (it.KeyUsage == KeyUsage.KeyAgreement)
                {
                    bb.SetUInt8(CertificateType.KeyAgreement);
                }
                else
                {
                    bb.SetUInt8(CertificateType.Other);
                }
                //Get serial number.
                GXAsn1Sequence reqInfo = (GXAsn1Sequence)seq[0];
                byte[] tmp = GXAsn1Converter.ToByteArray(reqInfo[1]);
                bb.SetUInt8(DataType.OctetString);
                bb.SetUInt8((byte)tmp.Length);
                bb.Set(tmp);
                //Get issuer.
                tmp = GXAsn1Converter.ToByteArray(reqInfo[3]);
                bb.SetUInt8(DataType.OctetString);
                bb.SetUInt8((byte)tmp.Length);
                bb.Set(tmp);
                //Get subject.
                tmp = GXAsn1Converter.ToByteArray(reqInfo[5]);
                bb.SetUInt8(DataType.OctetString);
                bb.SetUInt8((byte)tmp.Length);
                bb.Set(tmp);
                //Add subject alternative name.
                tmp = new byte[0];
                if (reqInfo.Count > 7)
                {
                    foreach (GXAsn1Sequence s in (GXAsn1Sequence)((GXAsn1Context)reqInfo[7])[0])
                    {
                        GXAsn1ObjectIdentifier id = (GXAsn1ObjectIdentifier)s[0];
                        X509CertificateType t = X509CertificateTypeConverter.FromString(id.ToString());
                        if (t == X509CertificateType.SubjectAlternativeName)
                        {
                            tmp = GXAsn1Converter.ToByteArray(s);
                            break;
                        }
                    }
                }
                bb.SetUInt8(DataType.OctetString);
                bb.SetUInt8((byte)tmp.Length);
                bb.Set(tmp);
            }
            return bb.Array();
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                return GXCommon.LogicalNameToBytes(LogicalName);
            }
            if (e.Index == 2)
            {
                return SecurityPolicy;
            }
            if (e.Index == 3)
            {
                return SecuritySuite;
            }
            if (e.Index == 4)
            {
                return ClientSystemTitle;
            }
            if (e.Index == 5)
            {
                return ServerSystemTitle;
            }
            if (e.Index == 6)
            {
                return GetSertificates();
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <summary>
        /// Decodes ASN.1 certificate information as a distinguished name or a textual ASN.1 value.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The distinguished name for an ASN.1 sequence, or the textual representation of another decoded value.</returns>
        private static string GetStringFromAsn1(byte[] value)
        {
            object issuer = GXAsn1Converter.FromByteArray(value);
            if (issuer is GXAsn1Sequence)
            {
                return GXAsn1Converter.GetSubject((GXAsn1Sequence)issuer);
            }
            return Convert.ToString(issuer);
        }

        /// <summary>
        /// Updates certificate metadata from decoded COSEM certificate-information structures.
        /// </summary>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        private void UpdateSertificates(IEnumerable<object> list)
        {
            Certificates.Clear();
            if (list != null)
            {
                foreach (object tmp in list)
                {
                    List<object> it;
                    if (tmp is List<object>)
                    {
                        it = (List<object>)tmp;
                    }
                    else
                    {
                        it = new List<object>((object[])tmp);
                    }
                    GXDLMSCertificateInfo info = new GXDLMSCertificateInfo();
                    info.Entity = (CertificateEntity)Convert.ToInt32(it[0]);
                    info.Type = (CertificateType)Convert.ToInt32(it[1]);
                    try
                    {
                        GXAsn1Integer value = (GXAsn1Integer)GXAsn1Converter.FromByteArray((byte[])it[2]);
                        Array.Reverse(value.Value);
                        info.SerialNumber = new BigInteger(value.Value);
                    }
                    catch
                    {
                        //Show serial number as a octet-string.
                        byte[] tmp2 = (byte[])it[2];
                        Array.Reverse(tmp2);
                        info.SerialNumber = new BigInteger(tmp2);
                    }
                    try
                    {
                        info.IssuerRaw = (byte[])it[3];
                        info.Issuer = GetStringFromAsn1(info.IssuerRaw);
                    }
                    catch
                    {
                        //Show issuer as a octet-string.
                        info.Issuer = ASCIIEncoding.ASCII.GetString((byte[])it[3]);
                    }
                    try
                    {
                        info.SubjectRaw = (byte[])it[4];
                        info.Subject = GetStringFromAsn1(info.SubjectRaw);
                    }
                    catch
                    {
                        //Show subject as a octet-string.
                        info.Subject = ASCIIEncoding.ASCII.GetString((byte[])it[4]);
                    }
                    try
                    {
                        info.SubjectAltNameRaw = (byte[])it[5];
                        info.SubjectAltName = GetStringFromAsn1(info.SubjectAltNameRaw);
                    }
                    catch
                    {
                        //Show subject alt name as a octet-string.
                        info.SubjectAltName = ASCIIEncoding.ASCII.GetString((byte[])it[5]);
                    }
                    Certificates.Add(info);
                }
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2:
                    SecurityPolicy = (SecurityPolicy)Convert.ToByte(e.Value);
                    break;
                case 3:
                    SecuritySuite = (SecuritySuite)Convert.ToInt32(e.Value);
                    break;
                case 4:
                    ClientSystemTitle = (byte[])e.Value;
                    break;
                case 5:
                    ServerSystemTitle = (byte[])e.Value;
                    break;
                case 6:
                    UpdateSertificates((IEnumerable<object>)e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            SecurityPolicy = (SecurityPolicy)reader.ReadElementContentAsInt("SecurityPolicy");
            //Old functionality. This will be removed. 
            reader.ReadElementContentAsInt("SecurityPolicy0");
            SecuritySuite = (SecuritySuite)reader.ReadElementContentAsInt("SecuritySuite");
            if (SecuritySuite != SecuritySuite.Suite0 && Version == 0)
            {
                throw new Exception(string.Format("Security suite {0} is not available for Suite 0", SecuritySuite));
            }
            string str = reader.ReadElementContentAsString("ClientSystemTitle");
            if (str == null)
            {
                ClientSystemTitle = null;
            }
            else
            {
                ClientSystemTitle = GXDLMSTranslator.HexToBytes(str);
            }
            str = reader.ReadElementContentAsString("ServerSystemTitle");
            if (str == null)
            {
                ServerSystemTitle = null;
            }
            else
            {
                ServerSystemTitle = GXDLMSTranslator.HexToBytes(str);
            }
            Certificates.Clear();
            if (reader.IsStartElement("Certificates", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSCertificateInfo it = new GXDLMSCertificateInfo();
                    Certificates.Add(it);
                    it.Entity = (CertificateEntity)reader.ReadElementContentAsInt("Entity");
                    it.Type = (CertificateType)reader.ReadElementContentAsInt("Type");
                    it.SerialNumber = BigInteger.Parse(reader.ReadElementContentAsString("SerialNumber"));
                    it.Issuer = reader.ReadElementContentAsString("Issuer");
                    it.Subject = reader.ReadElementContentAsString("Subject");
                    it.SubjectAltName = reader.ReadElementContentAsString("SubjectAltName");
                }
                reader.ReadEndElement("Certificates");
            }
            str = reader.ReadElementContentAsString("SigningKey");
            if (str == null)
            {
                SigningKey = null;
            }
            else
            {
                GXPkcs8 pk = GXPkcs8.FromDer(str);
                SigningKey = new KeyValuePair<GXPublicKey, GXPrivateKey>(pk.PublicKey, pk.PrivateKey);
                System.Diagnostics.Debug.WriteLine("Signing Private Key: " + pk.PrivateKey.ToHex());
                System.Diagnostics.Debug.WriteLine("Signing Public Key: " + pk.PublicKey.ToHex());
            }
            str = reader.ReadElementContentAsString("KeyAgreement");
            if (str == null)
            {
                KeyAgreementKey = null;
            }
            else
            {
                GXPkcs8 pk = GXPkcs8.FromDer(str);
                KeyAgreementKey = new KeyValuePair<GXPublicKey, GXPrivateKey>(pk.PublicKey, pk.PrivateKey);
            }
            str = reader.ReadElementContentAsString("TLS");
            if (str == null)
            {
                TlsKey = null;
            }
            else
            {
                GXPkcs8 pk = GXPkcs8.FromDer(str);
                TlsKey = new KeyValuePair<GXPublicKey, GXPrivateKey>(pk.PublicKey, pk.PrivateKey);
            }
            ServerCertificates.Clear();
            if (reader.IsStartElement("ServerCertificates", true))
            {
                while (reader.IsStartElement("Cert", false))
                {
                    GXx509Certificate cert = GXx509Certificate.FromDer(reader.ReadElementContentAsString("Cert"));
                    ServerCertificates.Add(cert);
                }
                reader.ReadEndElement("ServerCertificates");
            }
            str = reader.ReadElementContentAsString("Guek");
            if (str != null)
            {
                Guek = GXCommon.HexToBytes(str);
            }
            str = reader.ReadElementContentAsString("Gbek");
            if (str != null)
            {
                Gbek = GXCommon.HexToBytes(str);
            }
            str = reader.ReadElementContentAsString("Gak");
            if (str != null)
            {
                Gak = GXCommon.HexToBytes(str);
            }
            str = reader.ReadElementContentAsString("Kek");
            if (str != null)
            {
                Kek = GXCommon.HexToBytes(str);
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("SecurityPolicy", (byte)SecurityPolicy);
            writer.WriteElementString("SecuritySuite", (int)SecuritySuite);
            writer.WriteElementString("ClientSystemTitle", GXDLMSTranslator.ToHex(ClientSystemTitle));
            writer.WriteElementString("ServerSystemTitle", GXDLMSTranslator.ToHex(ServerSystemTitle));
            if (Certificates != null)
            {
                writer.WriteStartElement("Certificates");
                foreach (GXDLMSCertificateInfo it in Certificates)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Entity", (int)it.Entity);
                    writer.WriteElementString("Type", (int)it.Type);
                    writer.WriteElementString("SerialNumber", it.SerialNumber.ToString());
                    writer.WriteElementString("Issuer", it.Issuer);
                    writer.WriteElementString("Subject", it.Subject);
                    writer.WriteElementString("SubjectAltName", it.SubjectAltName);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
            if (SigningKey != null)
            {
                GXPkcs8 kp = new GXPkcs8(SigningKey.Value);
                writer.WriteElementString("SigningKey", kp.ToDer());
            }
            if (KeyAgreementKey != null)
            {
                GXPkcs8 kp = new GXPkcs8(KeyAgreementKey.Value);
                writer.WriteElementString("KeyAgreement", kp.ToDer());
            }
            if (TlsKey != null)
            {
                GXPkcs8 kp = new GXPkcs8(TlsKey.Value);
                writer.WriteElementString("TLS", kp.ToDer());
            }
            if (ServerCertificates.Count != 0)
            {
                writer.WriteStartElement("ServerCertificates");
                foreach (GXx509Certificate it in ServerCertificates)
                {
                    writer.WriteElementString("Cert", it.ToDer());
                }
                writer.WriteEndElement();
            }
            if (Guek != null)
            {
                writer.WriteElementString("Guek", GXCommon.ToHex(Guek, false));
            }
            if (Gbek != null)
            {
                writer.WriteElementString("Gbek", GXCommon.ToHex(Gbek, false));
            }
            if (Gak != null)
            {
                writer.WriteElementString("Gak", GXCommon.ToHex(Gak, false));
            }
            if (Kek != null)
            {
                writer.WriteElementString("Kek", GXCommon.ToHex(Kek, false));
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
