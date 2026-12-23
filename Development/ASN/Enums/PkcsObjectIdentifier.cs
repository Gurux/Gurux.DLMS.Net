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

namespace Gurux.DLMS.ASN.Enums
{
    /// <summary>
    /// Identifies PKCS algorithms, attributes, and content types by their ASN.1 object identifiers.
    /// </summary>
    public enum PkcsObjectIdentifier
    {
        /// <summary>
        /// No value is specified.
        /// </summary>
        None,

        /// <summary>
        /// Identifies the Rsa Encryption object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.1</c>.</remarks>
        RsaEncryption,

        /// <summary>
        /// Identifies the MD2 With Rsa Encryption object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.2</c>.</remarks>
        MD2WithRsaEncryption,

        /// <summary>
        /// Identifies the MD4 With Rsa Encryption object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.3</c>.</remarks>
        MD4WithRsaEncryption,

        /// <summary>
        /// Identifies the MD5 With Rsa Encryption object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.4</c>.</remarks>
        MD5WithRsaEncryption,

        /// <summary>
        /// Identifies the Sha1 With Rsa Encryption object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.5</c>.</remarks>
        Sha1WithRsaEncryption,

        /// <summary>
        /// Identifies the Srsa Oaep Encryption Set object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.6</c>.</remarks>
        SrsaOaepEncryptionSet,

        /// <summary>
        /// Identifies the Id Rsaes Oaep object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.7</c>.</remarks>
        IdRsaesOaep,

        /// <summary>
        /// Identifies the Id Mgf1 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.8</c>.</remarks>
        IdMgf1,

        /// <summary>
        /// Identifies the Id PSpecified object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.9</c>.</remarks>
        IdPSpecified,

        /// <summary>
        /// Identifies the Id Rsassa Pss object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.10</c>.</remarks>
        IdRsassaPss,

        /// <summary>
        /// Identifies the Sha256 With Rsa Encryption object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.11</c>.</remarks>
        Sha256WithRsaEncryption,

        /// <summary>
        /// Identifies the Sha384 With Rsa Encryption object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.12</c>.</remarks>
        Sha384WithRsaEncryption,

        /// <summary>
        /// Identifies the Sha512 With Rsa Encryption object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.13</c>.</remarks>
        Sha512WithRsaEncryption,

        /// <summary>
        /// Identifies the Sha224 With Rsa Encryption object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.1.14</c>.</remarks>
        Sha224WithRsaEncryption,

        /// <summary>
        /// Identifies the Dh Key Agree1ment object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.3.1</c>.</remarks>
        DhKeyAgree1ment,

        /// <summary>
        /// Identifies the Pbe With MD2 And Des Cbc object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.5.1</c>.</remarks>
        PbeWithMD2AndDesCbc,

        /// <summary>
        /// Identifies the Pbe With MD2 And RC2 Cbc object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.5.4</c>.</remarks>
        PbeWithMD2AndRC2Cbc,

        /// <summary>
        /// Identifies the Pbe With MD5 And Des Cbc object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.5.3</c>.</remarks>
        PbeWithMD5AndDesCbc,

        /// <summary>
        /// Identifies the Pbe With MD5 And RC2 Cbc object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.5.6</c>.</remarks>
        PbeWithMD5AndRC2Cbc,

        /// <summary>
        /// Identifies the Pbe With Sha1 And Des Cbc object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.5.10</c>.</remarks>
        PbeWithSha1AndDesCbc,

        /// <summary>
        /// Identifies the Pbe With Sha1 And RC2 Cbc object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.5.11</c>.</remarks>
        PbeWithSha1AndRC2Cbc,

        /// <summary>
        /// Identifies the Id Pbe S2 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.5.13</c>.</remarks>
        IdPbeS2,

        /// <summary>
        /// Identifies the Id Pbkdf2 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.5.12</c>.</remarks>
        IdPbkdf2,

        /// <summary>
        /// Identifies the Des Ede3 Cbc object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.3.7</c>.</remarks>
        DesEde3Cbc,

        /// <summary>
        /// Identifies the RC2 Cbc object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.3.2</c>.</remarks>
        RC2Cbc,

        /// <summary>
        /// Identifies the MD2 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.2.2</c>.</remarks>
        MD2,

        /// <summary>
        /// Identifies the MD4 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.2.4</c>.</remarks>
        MD4,

        /// <summary>
        /// Identifies the MD5 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.2.5</c>.</remarks>
        MD5,

        /// <summary>
        /// Identifies the Id Hmac With Sha1 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.2.7</c>.</remarks>
        IdHmacWithSha1,

        /// <summary>
        /// Identifies the Id Hmac With Sha224 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.2.8</c>.</remarks>
        IdHmacWithSha224,

        /// <summary>
        /// Identifies the Id Hmac With Sha256 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.2.9</c>.</remarks>
        IdHmacWithSha256,

        /// <summary>
        /// Identifies the Id Hmac With Sha384 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.2.10</c>.</remarks>
        IdHmacWithSha384,

        /// <summary>
        /// Identifies the Id Hmac With Sha512 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.2.11</c>.</remarks>
        IdHmacWithSha512,

        /// <summary>
        /// Identifies the Data object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.7.1</c>.</remarks>
        Data,

        /// <summary>
        /// Identifies the Signed Data object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.7.2</c>.</remarks>
        SignedData,

        /// <summary>
        /// Identifies the Enveloped Data object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.7.3</c>.</remarks>
        EnvelopedData,

        /// <summary>
        /// Identifies the Signed And Enveloped Data object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.7.4</c>.</remarks>
        SignedAndEnvelopedData,

        /// <summary>
        /// Identifies the Digested Data object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.7.5</c>.</remarks>
        DigestedData,

        /// <summary>
        /// Identifies the Encrypted Data object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.7.6</c>.</remarks>
        EncryptedData,

        /// <summary>
        /// Identifies the Pkcs9 At Email Address object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.1</c>.</remarks>
        Pkcs9AtEmailAddress,

        /// <summary>
        /// Identifies the Pkcs9 At Unstructured Name object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.2</c>.</remarks>
        Pkcs9AtUnstructuredName,

        /// <summary>
        /// Identifies the Pkcs9 At Content Type object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.3</c>.</remarks>
        Pkcs9AtContentType,

        /// <summary>
        /// Identifies the Pkcs9 At Message Digest object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.4</c>.</remarks>
        Pkcs9AtMessageDigest,

        /// <summary>
        /// Identifies the Pkcs9 At Signing Time object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.5</c>.</remarks>
        Pkcs9AtSigningTime,

        /// <summary>
        /// Identifies the Pkcs9 At Counter Signature object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.6</c>.</remarks>
        Pkcs9AtCounterSignature,

        /// <summary>
        /// Identifies the Pkcs9 At Challenge Password object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.7</c>.</remarks>
        Pkcs9AtChallengePassword,

        /// <summary>
        /// Identifies the Pkcs9 At Unstructured Address object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.8</c>.</remarks>
        Pkcs9AtUnstructuredAddress,

        /// <summary>
        /// Identifies the Pkcs9 At Extended Certificate Attributes object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.9</c>.</remarks>
        Pkcs9AtExtendedCertificateAttributes,

        /// <summary>
        /// Identifies the Pkcs9 At Signing Description object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.13</c>.</remarks>
        Pkcs9AtSigningDescription,

        /// <summary>
        /// Identifies the Pkcs9 At Extension Request object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.14</c>.</remarks>
        Pkcs9AtExtensionRequest,

        /// <summary>
        /// Identifies the Pkcs9 At Smime Capabilities object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.15</c>.</remarks>
        Pkcs9AtSmimeCapabilities,

        /// <summary>
        /// Identifies the Id Smime object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16</c>.</remarks>
        IdSmime,

        /// <summary>
        /// Identifies the Pkcs9 At Friendly Name object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.20</c>.</remarks>
        Pkcs9AtFriendlyName,

        /// <summary>
        /// Identifies the Pkcs9 At Local Key ID object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.21</c>.</remarks>
        Pkcs9AtLocalKeyID,

        /// <summary>
        /// Identifies the X509 Certificate object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.22.1</c>.</remarks>
        X509Certificate,

        /// <summary>
        /// Identifies the Sdsi Certificate object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.22.2</c>.</remarks>
        SdsiCertificate,

        /// <summary>
        /// Identifies the X509 Crl object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.23.1</c>.</remarks>
        X509Crl,

        /// <summary>
        /// Identifies the Id Alg object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.3</c>.</remarks>
        IdAlg,

        /// <summary>
        /// Identifies the Id Alg Esdh object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.3.5</c>.</remarks>
        IdAlgEsdh,

        /// <summary>
        /// Identifies the Id Alg Cms3 Des Wrap object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.3.6</c>.</remarks>
        IdAlgCms3DesWrap,

        /// <summary>
        /// Identifies the Id Alg Cms RC2 Wrap object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.3.7</c>.</remarks>
        IdAlgCmsRC2Wrap,

        /// <summary>
        /// Identifies the Id Alg Pwri Kek object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.3.9</c>.</remarks>
        IdAlgPwriKek,

        /// <summary>
        /// Identifies the Id Alg Ssdh object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.3.10</c>.</remarks>
        IdAlgSsdh,

        /// <summary>
        /// Identifies the Id Rsa Kem object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.3.14</c>.</remarks>
        IdRsaKem,

        /// <summary>
        /// Identifies the Prefer Signed Data object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.15.1</c>.</remarks>
        PreferSignedData,

        /// <summary>
        /// Identifies the Cannot Decrypt Any object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.15.2</c>.</remarks>
        CannotDecryptAny,

        /// <summary>
        /// Identifies the Smime Capabilities Versions object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.15.3</c>.</remarks>
        SmimeCapabilitiesVersions,

        /// <summary>
        /// Identifies the Id AAReceipt Request object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.1</c>.</remarks>
        IdAAReceiptRequest,

        /// <summary>
        /// Identifies the Id CTAuth Data object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.1.2</c>.</remarks>
        IdCTAuthData,

        /// <summary>
        /// Identifies the Id CTTst Info object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.1.4</c>.</remarks>
        IdCTTstInfo,

        /// <summary>
        /// Identifies the Id CTCompressed Data object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.1.9</c>.</remarks>
        IdCTCompressedData,

        /// <summary>
        /// Identifies the Id CTAuth Enveloped Data object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.1.23</c>.</remarks>
        IdCTAuthEnvelopedData,

        /// <summary>
        /// Identifies the Id CTTimestamped Data object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.1.31</c>.</remarks>
        IdCTTimestampedData,

        /// <summary>
        /// Identifies the Id Cti Ets Proof Of Origin object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.6.1</c>.</remarks>
        IdCtiEtsProofOfOrigin,

        /// <summary>
        /// Identifies the Id Cti Ets Proof Of Receipt object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.6.2</c>.</remarks>
        IdCtiEtsProofOfReceipt,

        /// <summary>
        /// Identifies the Id Cti Ets Proof Of Delivery object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.6.3</c>.</remarks>
        IdCtiEtsProofOfDelivery,

        /// <summary>
        /// Identifies the Id Cti Ets Proof Of Sender object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.6.4</c>.</remarks>
        IdCtiEtsProofOfSender,

        /// <summary>
        /// Identifies the Id Cti Ets Proof Of Approval object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.6.5</c>.</remarks>
        IdCtiEtsProofOfApproval,

        /// <summary>
        /// Identifies the Id Cti Ets Proof Of Creation object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.6.6</c>.</remarks>
        IdCtiEtsProofOfCreation,

        /// <summary>
        /// Identifies the Id AAContent Hint object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.4</c>.</remarks>
        IdAAContentHint,

        /// <summary>
        /// Identifies the Id AAMsg Sig Digest object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.5</c>.</remarks>
        IdAAMsgSigDigest,

        /// <summary>
        /// Identifies the Id AAContent Reference object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.10</c>.</remarks>
        IdAAContentReference,

        /// <summary>
        /// Identifies the Id AAEncryp Key Pref object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.11</c>.</remarks>
        IdAAEncrypKeyPref,

        /// <summary>
        /// Identifies the Id AASigning Certificate object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.12</c>.</remarks>
        IdAASigningCertificate,

        /// <summary>
        /// Identifies the Id AASigning Certificate V2 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.47</c>.</remarks>
        IdAASigningCertificateV2,

        /// <summary>
        /// Identifies the Id AAContent Identifier object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.7</c>.</remarks>
        IdAAContentIdentifier,

        /// <summary>
        /// Identifies the Id AASignature Time Stamp Token object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.14</c>.</remarks>
        IdAASignatureTimeStampToken,

        /// <summary>
        /// Identifies the Id AAEts Sig Policy ID object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.15</c>.</remarks>
        IdAAEtsSigPolicyID,

        /// <summary>
        /// Identifies the Id AAEts Commitment Type object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.16</c>.</remarks>
        IdAAEtsCommitmentType,

        /// <summary>
        /// Identifies the Id AAEts Signer Location object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.17</c>.</remarks>
        IdAAEtsSignerLocation,

        /// <summary>
        /// Identifies the Id AAEts Signer Attr object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.18</c>.</remarks>
        IdAAEtsSignerAttr,

        /// <summary>
        /// Identifies the Id AAEts Other Sig Cert object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.19</c>.</remarks>
        IdAAEtsOtherSigCert,

        /// <summary>
        /// Identifies the Id AAEts Content Timestamp object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.20</c>.</remarks>
        IdAAEtsContentTimestamp,

        /// <summary>
        /// Identifies the Id AAEts Certificate Refs object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.21</c>.</remarks>
        IdAAEtsCertificateRefs,

        /// <summary>
        /// Identifies the Id AAEts Revocation Refs object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.22</c>.</remarks>
        IdAAEtsRevocationRefs,

        /// <summary>
        /// Identifies the Id AAEts Cert Values object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.23</c>.</remarks>
        IdAAEtsCertValues,

        /// <summary>
        /// Identifies the Id AAEts Revocation Values object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.24</c>.</remarks>
        IdAAEtsRevocationValues,

        /// <summary>
        /// Identifies the Id AAEts Esc Time Stamp object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.25</c>.</remarks>
        IdAAEtsEscTimeStamp,

        /// <summary>
        /// Identifies the Id AAEts Cert Crl Timestamp object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.26</c>.</remarks>
        IdAAEtsCertCrlTimestamp,

        /// <summary>
        /// Identifies the Id AAEts Archive Timestamp object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.2.27</c>.</remarks>
        IdAAEtsArchiveTimestamp,

        /// <summary>
        /// Identifies the Id Spq Ets Uri object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.5.1</c>.</remarks>
        IdSpqEtsUri,

        /// <summary>
        /// Identifies the Id Spq Ets UNotice object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.16.5.2</c>.</remarks>
        IdSpqEtsUNotice,

        /// <summary>
        /// Identifies the Key Bag object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.12.10.1.1</c>.</remarks>
        KeyBag,

        /// <summary>
        /// Identifies the Pkcs8 Shrouded Key Bag object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.12.10.1.2</c>.</remarks>
        Pkcs8ShroudedKeyBag,

        /// <summary>
        /// Identifies the Cert Bag object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.12.10.1.3</c>.</remarks>
        CertBag,

        /// <summary>
        /// Identifies the Crl Bag object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.12.10.1.4</c>.</remarks>
        CrlBag,

        /// <summary>
        /// Identifies the Secret Bag object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.12.10.1.5</c>.</remarks>
        SecretBag,

        /// <summary>
        /// Identifies the Safe Contents Bag object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.12.10.1.6</c>.</remarks>
        SafeContentsBag,

        /// <summary>
        /// Identifies the Pbe With Sha And128 Bit RC4 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.12.1.1</c>.</remarks>
        PbeWithShaAnd128BitRC4,

        /// <summary>
        /// Identifies the Pbe With Sha And40 Bit RC4 object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.12.1.2</c>.</remarks>
        PbeWithShaAnd40BitRC4,

        /// <summary>
        /// Identifies the Pbe With Sha And3 Key Triple Des Cbc object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.12.1.3</c>.</remarks>
        PbeWithShaAnd3KeyTripleDesCbc,

        /// <summary>
        /// Identifies the Pbe With Sha And2 Key Triple Des Cbc object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.12.1.4</c>.</remarks>
        PbeWithShaAnd2KeyTripleDesCbc,

        /// <summary>
        /// Identifies the Pbe With Sha And128 Bit RC2 Cbc object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.12.1.5</c>.</remarks>
        PbeWithShaAnd128BitRC2Cbc,

        /// <summary>
        /// Identifies the Pbewith Sha And40 Bit RC2 Cbc object identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.12.1.6</c>.</remarks>
        PbewithShaAnd40BitRC2Cbc
    }
}