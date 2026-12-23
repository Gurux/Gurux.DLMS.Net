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
using Gurux.DLMS.ASN;
using Gurux.DLMS.Ecdsa;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects;
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Secure;

namespace Gurux.DLMS.Internal
{

    ///<summary>
    ///The services to access the attributes and methods of COSEM objects are
    ///determined on DLMS/COSEM Application layer. The services are carried by
    ///Application Protocol Data Units (APDUs).
    ///<p />In DLMS/COSEM the meter is primarily a server, and the controlling system
    ///is a client. Also unsolicited (received without a request) messages are available.
    ///</summary>
    class GXAPDU
    {

        ///<summary>
        ///Retrieves the string that indicates the level of authentication, if any.
        ///</summary>
        /// <param name="settings">The DLMS communication settings.</param>
        /// <param name="data">The encoded data buffer.</param>
        /// <param name="ignoreAcse">The ignore acse.</param>
        private static void GetAuthenticationString(GXDLMSSettings settings, GXByteBuffer data, bool ignoreAcse)
        {
            //If authentication is used.
            if (settings.Authentication != Authentication.None ||
                (!ignoreAcse && settings.Cipher != null && settings.Cipher.Security != Security.None))
            {
                //Add sender ACSE-requirements field component.
                data.SetUInt8((byte)BerType.Context | (byte)PduType.SenderAcseRequirements);
                data.SetUInt8(2);
                data.SetUInt8(BerType.BitString | BerType.OctetString);
                data.SetUInt8(0x80);
                data.SetUInt8((byte)BerType.Context | (byte)PduType.MechanismName);
                //Len
                data.SetUInt8(7);
                // OBJECT IDENTIFIER
                byte[] p = { (byte)0x60, (byte)0x85, (byte)0x74, (byte)0x05, (byte)0x08, (byte)0x02, (byte)settings.Authentication };
                data.Set(p);
            }
            if (settings.Authentication != Authentication.None)
            {
                //Add Calling authentication information.
                int len = 0;
                byte[] callingAuthenticationValue = null;
                if (settings.Authentication == Authentication.Low)
                {
                    if (settings.Password != null)
                    {
                        callingAuthenticationValue = settings.Password;
                        len = callingAuthenticationValue.Length;
                    }
                }
                else
                {
                    callingAuthenticationValue = settings.CtoSChallenge;
                    len = callingAuthenticationValue.Length;
                }
                //0xAC
                data.SetUInt8((byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CallingAuthenticationValue);
                //Len
                GXCommon.SetObjectCount(1 + GXCommon.GetObjectCountSizeInBytes(len) + len, data);
                //Add authentication information.
                data.SetUInt8((byte)BerType.Context);
                //Len.
                GXCommon.SetObjectCount(len, data);
                if (len != 0)
                {
                    data.Set(callingAuthenticationValue);
                }
            }
        }

        /// <summary>
        /// Code application context name.
        /// </summary>
        /// <param name="settings">DLMS settings.</param>
        /// <param name="data">Byte buffer where data is saved.</param>
        /// <param name="cipher">Is ciphering settings.</param>
        private static void GenerateApplicationContextName(GXDLMSSettings settings, GXByteBuffer data, GXICipher cipher)
        {
            //ProtocolVersion
            if (settings.protocolVersion != null)
            {
                data.SetUInt8(((byte)BerType.Context | (byte)PduType.ProtocolVersion));
                int bits = settings.protocolVersion.Length;
                if (bits == 0)
                {
                    throw new ArgumentException("Empty protocol version.");
                }
                GXCommon.SetObjectCount(2 + (bits - 1) / 8, data);
                data.SetUInt8((byte)((8 - bits % 8) % 8));
                GXCommon.SetBitString(data, settings.protocolVersion, false);
            }
            //Application context name tag
            data.SetUInt8(((byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.ApplicationContextName));
            //Len
            data.SetUInt8(0x09);
            data.SetUInt8(BerType.ObjectIdentifier);
            //Len
            data.SetUInt8(0x07);
            bool ciphered = settings.IsCiphered(false);
            data.SetUInt8(0x60);
            data.SetUInt8(0x85);
            data.SetUInt8(0x74);
            data.SetUInt8(0x5);
            data.SetUInt8(0x8);
            data.SetUInt8(0x1);
            if (settings.UseLogicalNameReferencing)
            {
                data.SetUInt8((byte)(ciphered ? 3 : 1));
            }
            else
            {
                data.SetUInt8((byte)(ciphered ? 4 : 2));
            }
            //Add system title if cipher or GMAC authentication is used..
            if (!settings.IsServer && (ciphered || settings.Authentication == Authentication.HighGMAC ||
                settings.Authentication == Authentication.HighSHA256 ||
                settings.Authentication == Authentication.HighECDSA))
            {
                if (cipher.SystemTitle == null || cipher.SystemTitle.Length == 0)
                {
                    throw new ArgumentNullException("SystemTitle");
                }
                //Add calling-AP-title
                data.SetUInt8(((byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CallingApTitle));
                //LEN
                data.SetUInt8((byte)(2 + cipher.SystemTitle.Length));
                data.SetUInt8((byte)BerType.OctetString);
                //LEN
                data.SetUInt8((byte)cipher.SystemTitle.Length);
                data.Set(cipher.SystemTitle);
                if (settings.ClientPublicKeyCertificate != null)
                {
                    //Add calling-AE-qualifier.
                    int len = settings.ClientPublicKeyCertificate.Encoded.Length;
                    data.SetUInt8(((byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CallingAeQualifier));
                    //LEN
                    GXCommon.SetObjectCount(1 + GXCommon.GetObjectCountSizeInBytes(len) + len, data);
                    data.SetUInt8((byte)BerType.OctetString);
                    //LEN
                    GXCommon.SetObjectCount(len, data);
                    data.Set(settings.ClientPublicKeyCertificate.Encoded);
                }
            }
            //Add CallingAEInvocationId.
            if (!settings.IsServer && settings.UserId != -1)
            {
                data.SetUInt8(((byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CallingAeInvocationId));
                //LEN
                data.SetUInt8(3);
                data.SetUInt8((byte)BerType.Integer);
                //LEN
                data.SetUInt8(1);
                data.SetUInt8((byte)settings.UserId);
            }
        }

        /// <summary>
        /// Generate User information initiate request.
        /// </summary>
        /// <param name="settings">DLMS settings.</param>
        /// <param name="data">The encoded data buffer.</param>
        private static void GetInitiateRequest(GXDLMSSettings settings, GXByteBuffer data)
        {
            // Tag for xDLMS-Initiate request
            data.SetUInt8((byte)Command.InitiateRequest);
            bool testMode = settings.Cipher != null && ((GXCiphering)settings.Cipher).TestMode;
            // Usage field for dedicated-key component.
            if ((!testMode && (settings.Cipher == null || settings.Cipher.DedicatedKey == null ||
                settings.Cipher.Security == Security.None)) ||
                (testMode && settings.Cipher.DedicatedKey == null))
            {
                data.SetUInt8(0x00);
            }
            else
            {
                if (!testMode)
                {
                    ValidateDedicatedKey(settings.Cipher.Security, settings.Cipher.SecuritySuite, settings.Cipher.DedicatedKey.Length);
                }
                data.SetUInt8(0x1);
                GXCommon.SetObjectCount(settings.Cipher.DedicatedKey.Length, data);
                data.Set(settings.Cipher.DedicatedKey);
            }
            //encoding of the response-allowed component (BOOLEAN DEFAULT TRUE)
            // usage flag (FALSE, default value TRUE conveyed)
            data.SetUInt8(0);

            // Usage field of the proposed-quality-of-service component. Not used
            if (settings.QualityOfService == 0)
            {
                data.SetUInt8(0x00);
            }
            else
            {
                data.SetUInt8(0x01);
                data.SetUInt8(settings.QualityOfService);
            }
            data.SetUInt8(settings.DLMSVersion);
            // Tag for conformance block
            data.SetUInt8(0x5F);
            data.SetUInt8(0x1F);
            // length of the conformance block
            data.SetUInt8(0x04);
            // encoding the number of unused bits in the bit string
            data.SetUInt8(0x00);
            data.Set(new GXBitString((UInt32)settings.ProposedConformance, 24).Value);
            data.SetUInt16(settings.MaxPduSize);
        }

        /// <summary>
        /// Generate user information.
        /// </summary>
        /// <param name="settings">DLMS settings.</param>
        /// <param name="cipher">The ciphering provider used for association security.</param>
        /// <param name="data">Generated user information.</param>
        /// <param name="encryptedData">The optional pre-encrypted user information.</param>
        static internal void GenerateUserInformation(
            GXDLMSSettings settings,
            GXICipher cipher,
            GXByteBuffer encryptedData,
            GXByteBuffer data)
        {
            GXByteBuffer value = new GXByteBuffer();
            if (!settings.IsCiphered(false))
            {
                GetInitiateRequest(settings, value);
            }
            else if (encryptedData != null && encryptedData.Available != 0)
            {
                value.SetUInt8((byte)Command.GloInitiateRequest);
                GXCommon.SetObjectCount(encryptedData.Available, value);
                value.Set(encryptedData);
            }
            else
            {
                GetInitiateRequest(settings, value);
                AesGcmParameter p = new AesGcmParameter((byte)Command.GloInitiateRequest,
                    settings, cipher.Security, cipher.SecuritySuite, cipher.InvocationCounter,
                    cipher.SystemTitle, cipher.BlockCipherKey, cipher.AuthenticationKey);
                value = new GXByteBuffer(GXCiphering.Encrypt(p, value.Array()));
                ++cipher.InvocationCounter;
            }
            WriteUserInformation(data, value.Array());
        }

        private static void WriteUserInformation(GXByteBuffer data, byte[] initiate)
        {
            data.SetUInt8((byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.UserInformation);
            GXCommon.SetObjectCount(1 + GXCommon.GetObjectCountSizeInBytes(initiate.Length) + initiate.Length, data);
            data.SetUInt8(BerType.OctetString);
            GXCommon.SetObjectCount(initiate.Length, data);
            data.Set(initiate);
        }

        /// <summary>
        /// Extracts encoded AARQ fields into a dictionary keyed by their BER tags.
        /// </summary>
        /// <param name="encoded">The encoded association-request fields.</param>
        /// <param name="fields">Receives the encoded field values indexed by BER tag.</param>
        private static void ReadAarqFields(GXByteBuffer encoded, SortedDictionary<byte, byte[]> fields)
        {
            var input = new GXByteBuffer(encoded.Array());
            while (input.Available != 0)
            {
                byte tag = input.GetUInt8();
                int length = GXCommon.GetObjectCount(input);
                if (length < 0 || length > input.Available)
                    throw new ArgumentException("Invalid optional AARQ field length.");
                byte[] value = new byte[length];
                input.Get(value);
                if (fields.ContainsKey(tag)) throw new ArgumentException("Duplicate optional AARQ field.");
                fields.Add(tag, value);
            }
        }

        ///<summary>Generates Aarq, including optional translator ACSE fields.</summary>
        /// <param name="settings">The DLMS communication settings.</param>
        /// <param name="cipher">The ciphering provider used for association security.</param>
        /// <param name="encryptedData">The optional pre-encrypted user information.</param>
        /// <param name="data">The encoded data buffer.</param>
        /// <param name="additionalFields">The additional fields.</param>
        static internal void GenerateAarq(GXDLMSSettings settings, GXICipher cipher, GXByteBuffer encryptedData, GXByteBuffer data, GXByteBuffer additionalFields = null)
        {
            GXByteBuffer tmp = new GXByteBuffer();

            ///////////////////////////////////////////
            // Add Application context name.
            GenerateApplicationContextName(settings, tmp, cipher);
            if (additionalFields != null && additionalFields.Size != 0)
            {
                // Translator-only optional ACSE fields must accompany the generated
                // context/title/user fields in ASN.1 SEQUENCE order.
                var fields = new SortedDictionary<byte, byte[]>();
                ReadAarqFields(tmp, fields);
                ReadAarqFields(additionalFields, fields);
                tmp.Clear();
                foreach (var field in fields)
                {
                    tmp.SetUInt8(field.Key);
                    GXCommon.SetObjectCount(field.Value.Length, tmp);
                    tmp.Set(field.Value);
                }
            }
            GetAuthenticationString(settings, tmp, encryptedData != null && encryptedData.Available != 0);
            GenerateUserInformation(settings, cipher, encryptedData, tmp);
            //AARQ APDU Tag
            data.SetUInt8(BerType.Application | BerType.Constructed);
            GXCommon.SetObjectCount(tmp.Size, data);
            data.Set(tmp);
        }

        /// <summary>
        /// Appends the enabled DLMS conformance bits to the XML output.
        /// </summary>
        /// <param name="value">The value to convert or append.</param>
        /// <param name="xml">The destination for translated XML and diagnostic comments.</param>
        private static void GetConformance(int value, GXDLMSTranslatorStructure xml)
        {
            if (xml.OutputType == TranslatorOutputType.SimpleXml)
            {
                foreach (var it in Enum.GetValues(typeof(Conformance)))
                {
                    if (((UInt32)it & value) != 0)
                    {
                        xml.AppendLine(TranslatorGeneralTags.ConformanceBit, "Name", it.ToString());
                    }
                }
            }
            else
            {
                foreach (var it in Enum.GetValues(typeof(Conformance)))
                {
                    if (((UInt32)it & value) != 0)
                    {
                        xml.Append(it.ToString() + " ");
                    }
                }
            }
        }

        /// <summary>
        /// Parses an initiate service and updates the negotiated session parameters.
        /// </summary>
        /// <param name="initiateRequest">Whether the initiate service is a request rather than a response.</param>
        /// <param name="settings">The session settings used for protocol addressing, negotiation and data conversion.</param>
        /// <param name="cipher">The ciphering provider used to protect or decode association data.</param>
        /// <param name="data">The protocol data buffer to decode.</param>
        /// <param name="xml">The destination for translated XML and diagnostic comments.</param>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        /// <param name="security">Protection applied to the received initiate service.</param>
        private static void Parse(bool initiateRequest, GXDLMSSettings settings, GXICipher cipher, GXByteBuffer data, GXDLMSTranslatorStructure xml, int tag, Security security)
        {
            int len;
            Command command = (Command)tag;
            byte[] dedicatedKey = null;
            bool response = tag == (byte)Command.InitiateResponse;
            if (response)
            {
                if (xml != null)
                {
                    //<InitiateResponse>
                    xml.AppendStartTag(Command.InitiateResponse);
                }
                //Optional usage field of the negotiated quality of service component
                tag = data.GetUInt8();
                if (tag != 0)
                {
                    settings.QualityOfService = data.GetUInt8();
                    if (xml != null)
                    {
                        //NegotiatedQualityOfService
                        xml.AppendLine(TranslatorGeneralTags.NegotiatedQualityOfService, "Value", xml.IntegerToHex(settings.QualityOfService, 2));
                    }
                }
            }
            else if (tag == (byte)Command.InitiateRequest)
            {
                if (xml != null)
                {
                    //<InitiateRequest>
                    xml.AppendStartTag(Command.InitiateRequest);
                }
                //Optional usage field of dedicated key.
                tag = data.GetUInt8();
                if (tag != 0)
                {
                    len = GXCommon.GetObjectCount(data);
                    if (xml == null)
                    {
                        if (settings.IsServer && security != Security.AuthenticationEncryption)
                            throw new GXDLMSConfirmedServiceError(ConfirmedServiceError.InitiateError, ServiceError.Initiate, (byte)Initiate.Other);
                        ValidateDedicatedKey(security, cipher == null ? SecuritySuite.Suite0 : cipher.SecuritySuite, len);
                    }
                    if (len < 0 || len > data.Available)
                    {
                        throw new ArgumentException("Invalid dedicated key length.");
                    }
                    dedicatedKey = new byte[len];
                    data.Get(dedicatedKey);
                    if (xml != null)
                    {
                        xml.AppendLine(TranslatorGeneralTags.DedicatedKey,
                                null, GXCommon.ToHex(dedicatedKey, false));
                    }
                }
                // response-allowed defaults to true when omitted.
                bool responseAllowed = data.GetUInt8() == 0 || data.GetUInt8() != 0;
                if (xml != null && xml.OutputType == TranslatorOutputType.StandardXml)
                {
                    xml.AppendLine(TranslatorTags.ResponseAllowed, null, responseAllowed ? "true" : "false");
                }
                //Optional usage field of the proposed quality of service component
                tag = data.GetUInt8();
                if (tag != 0)
                {
                    settings.QualityOfService = data.GetUInt8();
                    if (xml != null && xml.OutputType == TranslatorOutputType.SimpleXml)
                    {
                        xml.AppendLine(TranslatorGeneralTags.ProposedQualityOfService, null, xml.IntegerToHex(settings.QualityOfService, 2));
                    }
                }
            }
            else if (tag == (byte)Command.ConfirmedServiceError)
            {
                if (xml != null)
                {
                    xml.AppendStartTag(Command.ConfirmedServiceError);
                    if (xml.OutputType == TranslatorOutputType.StandardXml)
                    {
                        data.GetUInt8();
                        xml.AppendStartTag(TranslatorTags.InitiateError);
                        ServiceError type = (ServiceError)data.GetUInt8();
                        string str = TranslatorStandardTags.ServiceErrorToString(type);
                        string value = TranslatorStandardTags.GetServiceErrorValue(type, data.GetUInt8());
                        xml.AppendLine("x:" + str, null, value);
                        xml.AppendEndTag(TranslatorTags.InitiateError);
                    }
                    else
                    {
                        xml.AppendLine(TranslatorTags.Service, "Value",
                                xml.IntegerToHex(data.GetUInt8(), 2));
                        ServiceError type = (ServiceError)data.GetUInt8();
                        xml.AppendStartTag(TranslatorTags.ServiceError);
                        xml.AppendLine(
                                TranslatorSimpleTags.ServiceErrorToString(type),
                                "Value", TranslatorSimpleTags.GetServiceErrorValue(
                                        type, (byte)data.GetUInt8()));
                        xml.AppendEndTag(TranslatorTags.ServiceError);
                    }
                    xml.AppendEndTag(Command.ConfirmedServiceError);
                    return;
                }
                throw new GXDLMSConfirmedServiceError(
                        (ConfirmedServiceError)data.GetUInt8(),
                        (ServiceError)data.GetUInt8(), data.GetUInt8());
            }
            else
            {
                if (xml != null)
                {
                    xml.AppendComment("Error: Failed to decrypt data.");
                    data.Position = data.Size;
                    return;
                }
                throw new Exception("Invalid tag.");
            }
            //Get DLMS version number.
            if (!response)
            {
                settings.DLMSVersion = data.GetUInt8();
                //ProposedDlmsVersionNumber
                if (xml != null && (initiateRequest || xml.OutputType == TranslatorOutputType.SimpleXml))
                {
                    xml.AppendLine(TranslatorGeneralTags.ProposedDlmsVersionNumber, "Value", xml.IntegerToHex(settings.DLMSVersion, 2));
                }
            }
            else
            {
                if (data.GetUInt8() != 6)
                {
                    throw new Exception("Invalid DLMS version number.");
                }
                if (xml != null && (initiateRequest || xml.OutputType == TranslatorOutputType.SimpleXml))
                {
                    xml.AppendLine(TranslatorGeneralTags.NegotiatedDlmsVersionNumber, "Value", xml.IntegerToHex(settings.DLMSVersion, 2));
                }
            }

            //Tag for conformance block
            tag = data.GetUInt8();
            if (tag != 0x5F)
            {
                throw new Exception("Invalid tag.");
            }
            //Old Way...
            if (data.GetUInt8(data.Position) == 0x1F)
            {
                data.GetUInt8();
            }
            len = GetAssociationLength(data);
            if (len != 4)
            {
                throw new ArgumentException("Invalid conformance length.");
            }
            byte[] conformance = new byte[4];
            data.Get(conformance);
            if (conformance[0] != 0)
            {
                throw new ArgumentException("Invalid conformance unused bits.");
            }
            int v = new GXBitString(conformance).ToInteger();
            if (settings.IsServer)
            {
                settings.NegotiatedConformance = (Conformance)v & settings.ProposedConformance;
                if (security == Security.None)
                {
                    settings.NegotiatedConformance &= ~Conformance.GeneralProtection;
                }
                if (xml != null)
                {
                    xml.AppendStartTag((int)TranslatorGeneralTags.ProposedConformance, null, null, xml.OutputType == TranslatorOutputType.StandardXml);
                    GetConformance(v, xml);
                }
            }
            else
            {
                if (xml != null)
                {
                    xml.AppendStartTag(TranslatorGeneralTags.NegotiatedConformance);
                    GetConformance(v, xml);
                }
                settings.NegotiatedConformance = (Conformance)v;
            }

            if (!response)
            {
                //Proposed max PDU size.
                UInt16 maxPdu = 0;
                try
                {
                    maxPdu = data.GetUInt16();
                    settings.ClientProposedConformance = (Conformance)v;
                    settings.ClientPduSize = maxPdu;
                    if (settings.IsServer && maxPdu < 64)
                        throw new GXDLMSConfirmedServiceError(ConfirmedServiceError.InitiateError, ServiceError.Initiate, (byte)Initiate.PduSizeTooShort);
                    settings.MaxPduSize = maxPdu;
                }
                catch (Exception)
                {
                    if (xml == null)
                    {
                        throw;
                    }
                    xml.AppendComment("ERROR! Invalid max PDU Size: " + maxPdu);
                }
                if (xml != null)
                {
                    // ProposedConformance closing
                    if (xml.OutputType == TranslatorOutputType.SimpleXml)
                    {
                        xml.AppendEndTag(TranslatorGeneralTags.ProposedConformance);
                    }
                    else if (initiateRequest)
                    {
                        xml.AppendEndTag(TranslatorGeneralTags.ProposedConformance, true);
                    }
                    // ProposedMaxPduSize
                    xml.AppendLine(TranslatorGeneralTags.ProposedMaxPduSize,
                            "Value", xml.IntegerToHex(settings.MaxPduSize, 4));
                }
                //If client asks too high PDU.
                if (settings.MaxPduSize > settings.MaxServerPDUSize)
                {
                    settings.MaxPduSize = settings.MaxServerPDUSize;
                }
            }
            else
            {
                //Max PDU size.
                settings.MaxPduSize = data.GetUInt16();
                if (xml != null)
                {
                    // NegotiatedConformance closing
                    if (xml.OutputType == TranslatorOutputType.SimpleXml)
                    {
                        xml.AppendEndTag(TranslatorGeneralTags.NegotiatedConformance);
                    }
                    else if (initiateRequest)
                    {
                        xml.Append((int)TranslatorGeneralTags.NegotiatedConformance, false);
                    }
                    // NegotiatedMaxPduSize
                    xml.AppendLine(TranslatorGeneralTags.NegotiatedMaxPduSize, "Value", xml.IntegerToHex(settings.MaxPduSize, 4));
                }
            }
            if (response)
            {
                //VAA Name
                tag = data.GetUInt16();
                if (xml != null)
                {
                    if (initiateRequest || xml.OutputType == TranslatorOutputType.SimpleXml)
                    {
                        xml.AppendLine(TranslatorGeneralTags.VaaName, "Value", xml.IntegerToHex(tag, 4));
                    }
                }
                if (tag == 0x0007)
                {
                    if (initiateRequest)
                    {
                        settings.UseLogicalNameReferencing = true;
                    }
                    else
                    {
                        // If LN
                        if (!settings.UseLogicalNameReferencing && xml == null)
                        {
                            throw new ArgumentException("Invalid VAA.");
                        }
                    }
                }
                else if (tag == 0xFA00)
                {
                    // If SN
                    if (initiateRequest)
                    {
                        settings.UseLogicalNameReferencing = false;
                    }
                    else
                    {
                        if (settings.UseLogicalNameReferencing)
                        {
                            throw new ArgumentException("Invalid VAA.");
                        }
                    }
                }
                else
                {
                    // Unknown VAA.
                    throw new ArgumentException("Invalid VAA.");
                }
                if (xml != null)
                {
                    //<InitiateResponse>
                    xml.AppendEndTag(Command.InitiateResponse);
                }
            }
            else if (xml != null)
            {
                //</InitiateRequest>
                xml.AppendEndTag(Command.InitiateRequest);
            }
            if (xml == null && data.Available != 0)
            {
                throw new ArgumentException("Unexpected trailing initiate data.");
            }
            settings.LastInitiateCommand = command;
            if (!response && cipher != null)
            {
                cipher.DedicatedKey = dedicatedKey;
            }
        }

        private static void ValidateDedicatedKey(Security security, SecuritySuite suite, int length)
        {
            if (security != Security.AuthenticationEncryption)
            {
                throw new ArgumentException("A dedicated key requires authenticated encryption.");
            }
            if (length != (suite == SecuritySuite.Suite2 ? 32 : 16))
            {
                throw new ArgumentException("Invalid dedicated key length for the security suite.");
            }
        }

        /// <summary>
        /// Parses a plain or ciphered initiate service and updates the association settings.
        /// </summary>
        /// <param name="initiateRequest">Whether the initiate service is a request rather than a response.</param>
        /// <param name="settings">The session settings used for protocol addressing, negotiation and data conversion.</param>
        /// <param name="cipher">The ciphering provider used to protect or decode association data.</param>
        /// <param name="data">The protocol data buffer to decode.</param>
        /// <param name="xml">The destination for translated XML and diagnostic comments.</param>
        /// <param name="cipheredContext">The application's expected initiate protection, if a context was supplied.</param>
        /// <returns>The initiate service error, or None when no service error is reported.</returns>
        internal static ExceptionServiceError ParseInitiate(bool initiateRequest,
            GXDLMSSettings settings, GXICipher cipher,
            GXByteBuffer data, GXDLMSTranslatorStructure xml, bool? cipheredContext = null)
        {
            int originalPos;
            //Tag for xDLMS-Initate.response
            int tag = data.GetUInt8();
            Security security = Security.None;
            byte[] tmp;
            byte[] encrypted;
            AesGcmParameter p;
            if (tag == (byte)Command.GloInitiateResponse ||
                tag == (byte)Command.GloInitiateRequest ||
                tag == (byte)Command.DedInitiateResponse ||
                tag == (byte)Command.DedInitiateRequest ||
                tag == (byte)Command.GeneralGloCiphering ||
                tag == (byte)Command.GeneralDedCiphering)
            {
                if (xml != null)
                {
                    originalPos = data.Position;
                    byte[] st;
                    int cnt;
                    if (tag == (byte)Command.GeneralGloCiphering ||
                        tag == (byte)Command.GeneralDedCiphering)
                    {
                        cnt = GXCommon.GetObjectCount(data);
                        st = new byte[cnt];
                        data.Get(st);
                    }
                    else
                    {
                        if (tag == (byte)Command.GloInitiateRequest ||
                        tag == (byte)Command.DedInitiateRequest)
                        {
                            st = settings.Cipher.SystemTitle;
                        }
                        else
                        {
                            st = settings.SourceSystemTitle;
                        }
                    }
                    cnt = GXCommon.GetObjectCount(data);
                    encrypted = new byte[cnt];
                    data.Get(encrypted);
                    if (st != null && cipher != null && cipher.BlockCipherKey != null && cipher.AuthenticationKey != null && xml.Comments)
                    {
                        int pos = xml.GetXmlLength();
                        int pos2 = data.Position;
                        try
                        {
                            data.Position = originalPos - 1;
                            p = new AesGcmParameter(settings,
                                st, settings.Cipher.BlockCipherKey, settings.Cipher.AuthenticationKey);
                            p.Xml = xml;
                            tmp = GXSecure.DecryptAesGcm(p, data);
                            data.Clear();
                            data.Set(tmp);
                            cipher.Security = p.Security;
                            byte tag1 = data.GetUInt8();
                            xml.StartComment("Decrypted data:");
                            xml.AppendLine("Security: " + p.Security);
                            xml.AppendLine("Invocation Counter: " + p.InvocationCounter);
                            Parse(initiateRequest, settings, cipher, data, xml, tag1, p.Security);
                            xml.EndComment();
                        }
                        catch (Exception)
                        {
                            // It's OK if this fails.
                            xml.SetXmlLength(pos);
                            data.Position = pos2;
                        }
                    }
                    xml.AppendLine((Command)tag, "Value", GXCommon.ToHex(encrypted, false));
                    return ExceptionServiceError.None;
                }
                --data.Position;
                p = new AesGcmParameter(settings, settings.SourceSystemTitle, settings.Cipher.BlockCipherKey, settings.Cipher.AuthenticationKey)
                {
                    DeferInvocationCounterUpdate = true
                };
                tmp = GXSecure.DecryptAesGcm(p, data);
                security = p.Security;
                if (data.Available != 0)
                {
                    throw new ArgumentException("Unexpected trailing ciphered initiate data.");
                }
                if (settings.IsServer && settings.SourceSystemTitle != null &&
                    !GXCommon.Compare(settings.SourceSystemTitle, p.SystemTitle))
                {
                    throw new GXDLMSExceptionResponse(ExceptionStateError.ServiceNotAllowed, ExceptionServiceError.DecipheringError, 0);
                }
                if (!IsInitiateProtectionAllowed(settings, security, cipheredContext))
                {
                    return ExceptionServiceError.DecipheringError;
                }
                if (settings.InvocationCounter != null || settings.ExpectedInvocationCounter != 0)
                {
                    if (p.InvocationCounter < settings.ExpectedInvocationCounter)
                    {
                        return ExceptionServiceError.InvocationCounterError;
                    }
                    settings.ExpectedInvocationCounter = 1UL + p.InvocationCounter;
                }
                data.Clear();
                data.Set(tmp);
                if (settings.CryptoNotifier != null && settings.CryptoNotifier.pdu != null)
                {
                    // Match the notification used for decrypted application PDUs.
                    // Consumers can account for the authenticated nonce even when
                    // subsequent InitiateResponse validation rejects the payload.
                    settings.CryptoNotifier.pdu(settings.CryptoNotifier, tmp);
                }
                tag = data.GetUInt8();
            }
            else if (xml == null && !IsInitiateProtectionAllowed(settings, security, cipheredContext))
            {
                return ExceptionServiceError.DecipheringError;
            }
            if (xml == null && cipheredContext.HasValue &&
                tag == (byte)(settings.IsServer ? Command.InitiateResponse : Command.InitiateRequest))
            {
                throw new ArgumentException("Unexpected initiate command for association.");
            }
            Parse(initiateRequest, settings, cipher, data, xml, tag, security);
            if (xml == null && settings.IsServer && cipher != null)
            {
                cipher.Security = security;
            }
            return ExceptionServiceError.None;
        }

        private static bool IsInitiateProtectionAllowed(GXDLMSSettings settings, Security security, bool? cipheredContext)
        {
            if (cipheredContext.HasValue && cipheredContext.Value != (security != Security.None))
            {
                return false;
            }
            if (settings.IsServer && settings.Cipher != null)
            {
                SecurityPolicy policy = settings.Cipher.SecurityPolicy;
                if (((policy & (SecurityPolicy.Authenticated | SecurityPolicy.AuthenticatedRequest)) != 0 &&
                    (security & Security.Authentication) == 0) ||
                    ((policy & (SecurityPolicy.Encrypted | SecurityPolicy.EncryptedRequest)) != 0 &&
                    (security & Security.Encryption) == 0))
                {
                    return false;
                }
            }
            return true;
        }

        /// <summary>
        /// Parse User Information from PDU.
        /// </summary>
        /// <param name="settings">The DLMS communication settings.</param>
        /// <param name="cipher">The ciphering provider used for association security.</param>
        /// <param name="data">The encoded data buffer.</param>
        /// <param name="xml">The optional XML translation output.</param>
        /// <param name="cipheredContext">The application's expected initiate protection, if a context was supplied.</param>
        /// <returns>The initiate service error, or None when no error is reported.</returns>
        public static ExceptionServiceError ParseUserInformation(GXDLMSSettings settings, GXICipher cipher, GXByteBuffer data, GXDLMSTranslatorStructure xml, bool? cipheredContext = null)
        {
            int len = GetAssociationLength(data);
            if (xml == null && len < data.Available)
            {
                throw new ArgumentException("Invalid user-information length.");
            }
            if (data.Available < len)
            {
                if (xml == null)
                {
                    throw new GXDLMSInsufficientDataException(len, data.Available);
                }
                xml.AppendComment("Error: Invalid data size.");
            }
            //Excoding the choice for user information
            int tag = data.GetUInt8();
            if (tag != 0x4)
            {
                throw new Exception("Invalid tag.");
            }
            len = GetAssociationLength(data);
            if (xml == null && len < data.Available)
            {
                throw new ArgumentException("Invalid user-information octet string length.");
            }
            if (data.Available < len)
            {
                if (xml == null)
                {
                    throw new GXDLMSInsufficientDataException(len, data.Available);
                }
                xml.AppendComment("Error: Invalid data size.");
            }
            if (xml != null && xml.OutputType == TranslatorOutputType.StandardXml)
            {
                xml.AppendLine(TranslatorGeneralTags.UserInformation, null, GXCommon
                               .ToHex(data.Data, false, data.Position, len));
                data.Position = data.Position + len;
                return ExceptionServiceError.None;
            }
            return ParseInitiate(false, settings, cipher, data, xml, cipheredContext);
        }

        /// <summary>
        /// Parse application context name.
        /// </summary>
        /// <param name="settings">DLMS settings.</param>
        /// <param name="buff">Received data.</param>
        /// <param name="xml">The optional XML translation output.</param>
        /// <returns>The application context identified by the field, or Unknown when it cannot be recognized.</returns>
        private static ApplicationContextName ParseApplicationContextName(GXDLMSSettings settings, GXByteBuffer buff, GXDLMSTranslatorStructure xml)
        {
            byte tag = GetAssociationField(buff, out int len);
            if (tag != (byte)BerType.ObjectIdentifier || len != 7)
            {
                throw new ArgumentException("Invalid application context name.");
            }
            if (settings.IsServer && settings.Cipher != null)
            {
                settings.Cipher.Security = (byte)Security.None;
            }
            byte[] tmp = new byte[len];
            buff.Get(tmp);
            if (tmp[0] != 0x60 ||
                tmp[1] != 0x85 ||
                tmp[2] != 0x74 ||
                tmp[3] != 0x5 ||
                tmp[4] != 0x8 ||
                tmp[5] != 0x1)
            {
                if (xml != null)
                {
                    xml.AppendLine(TranslatorGeneralTags.ApplicationContextName, "Value", "UNKNOWN");
                    return ApplicationContextName.Unknown;
                }
                throw new GXDLMSException(AssociationResult.PermanentRejected, SourceDiagnostic.ApplicationContextNameNotSupported);
            }
            byte name = tmp[6];
            if (xml != null)
            {
                if (name == 1)
                {
                    if (xml.OutputType == TranslatorOutputType.SimpleXml)
                    {
                        xml.AppendLine(TranslatorGeneralTags.ApplicationContextName,
                                       "Value", "LN");
                    }
                    else
                    {
                        xml.AppendLine(
                            TranslatorGeneralTags.ApplicationContextName,
                            null, "1");
                    }
                    settings.UseLogicalNameReferencing = true;
                }
                else if (name == 3)
                {
                    if (xml.OutputType == TranslatorOutputType.SimpleXml)
                    {
                        xml.AppendLine(TranslatorGeneralTags.ApplicationContextName,
                                       "Value", "LN_WITH_CIPHERING");
                    }
                    else
                    {
                        xml.AppendLine(
                            TranslatorGeneralTags.ApplicationContextName,
                            null, "3");
                    }
                    settings.UseLogicalNameReferencing = true;
                }
                else if (name == 2)
                {
                    if (xml.OutputType == TranslatorOutputType.SimpleXml)
                    {
                        xml.AppendLine(TranslatorGeneralTags.ApplicationContextName,
                                       "Value", "SN");
                    }
                    else
                    {
                        xml.AppendLine(
                            TranslatorGeneralTags.ApplicationContextName,
                            null, "2");
                    }
                    settings.UseLogicalNameReferencing = false;
                }
                else if (name == 4)
                {
                    if (xml.OutputType == TranslatorOutputType.SimpleXml)
                    {
                        xml.AppendLine(TranslatorGeneralTags.ApplicationContextName,
                                       "Value", "SN_WITH_CIPHERING");
                    }
                    else
                    {
                        xml.AppendLine(
                            TranslatorGeneralTags.ApplicationContextName,
                            null, "4");
                    }
                    settings.UseLogicalNameReferencing = false;
                }
                else
                {
                    if (xml.OutputType == TranslatorOutputType.SimpleXml)
                    {
                        xml.AppendLine(TranslatorGeneralTags.ApplicationContextName,
                                        "Value", "UNKNOWN");
                    }
                    else
                    {
                        xml.AppendLine(
                            TranslatorGeneralTags.ApplicationContextName,
                            null, "5");
                    }
                }
                return ApplicationContextName.Unknown;
            }
            if (name < 1 || name > 4)
            {
                throw new GXDLMSException(AssociationResult.PermanentRejected, SourceDiagnostic.ApplicationContextNameNotSupported);
            }
            if (settings.IsServer)
            {
                if (settings.UseLogicalNameReferencing ? name == 1 || name == 3 : name == 2 || name == 4)
                {
                    return ApplicationContextName.Unknown;
                }
                return (ApplicationContextName)name;
            }

            if (settings.UseLogicalNameReferencing)
            {
                if (name == (byte)ApplicationContextName.LogicalName && (settings.Cipher == null || settings.Cipher.Security == Security.None))
                {
                    return ApplicationContextName.Unknown;
                }
                // If ciphering is used.
                if (name == (byte)ApplicationContextName.LogicalNameWithCiphering && (settings.Cipher != null && (settings.IsServer || settings.Cipher.Security != Security.None)))
                {
                    return ApplicationContextName.Unknown;
                }
            }
            else
            {
                if (name == (byte)ApplicationContextName.ShortName && (settings.Cipher == null || settings.Cipher.Security == Security.None))
                {
                    return ApplicationContextName.Unknown;
                }
                // If ciphering is used.
                if (name == (byte)ApplicationContextName.ShortNameWithCiphering && (settings.Cipher != null && (settings.IsServer || settings.Cipher.Security != Security.None)))
                {
                    return ApplicationContextName.Unknown;
                }
            }
            return (ApplicationContextName)name;
        }

        /// <summary>
        /// Reads the association authentication mechanism into the session settings.
        /// </summary>
        /// <param name="settings">The session settings used for protocol addressing, negotiation and data conversion.</param>
        /// <param name="buff">The protocol data buffer read or written by this operation.</param>
        private static void UpdateAuthentication(GXDLMSSettings settings,
                GXByteBuffer buff)
        {
            //Length of the authentication block.
            if (GetAssociationLength(buff) != 7)
            {
                throw new ArgumentException("Invalid authentication mechanism length.");
            }
            if (buff.GetUInt8() != 0x60)
            {
                throw new Exception("Invalid tag.");
            }
            if (buff.GetUInt8() != 0x85)
            {
                throw new Exception("Invalid tag.");
            }
            if (buff.GetUInt8() != 0x74)
            {
                throw new Exception("Invalid tag.");
            }
            if (buff.GetUInt8() != 0x05)
            {
                throw new Exception("Invalid tag.");
            }
            if (buff.GetUInt8() != 0x08)
            {
                throw new Exception("Invalid tag.");
            }
            if (buff.GetUInt8() != 0x02)
            {
                throw new Exception("Invalid tag.");
            }
            int tmp = buff.GetUInt8();
            if (tmp > 7)
            {
                throw new Exception("Invalid tag.");
            }
            settings.Authentication = (Authentication)tmp;
        }

        /// <summary>
        /// Appends the server system title under the selected XML tag.
        /// </summary>
        /// <param name="settings">The session settings used for protocol addressing, negotiation and data conversion.</param>
        /// <param name="xml">The destination for translated XML and diagnostic comments.</param>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        private static void AppendServerSystemTitleToXml(
            GXDLMSSettings settings, GXDLMSTranslatorStructure xml,
            int tag)
        {
            if (xml != null)
            {
                // RespondingAuthentication
                if (xml.OutputType == TranslatorOutputType.SimpleXml)
                {
                    xml.AppendLine(tag, "Value", GXCommon.ToHex(settings.StoCChallenge, false));
                }
                else
                {
                    xml.Append(tag, true);
                    xml.Append((int)TranslatorGeneralTags.CharString, true);
                    xml.Append(GXCommon.ToHex(settings.StoCChallenge, false));
                    xml.Append((int)TranslatorGeneralTags.CharString, false);
                    xml.Append(tag, false);
                    xml.Append(Environment.NewLine);
                }
            }
        }

        ///<summary>
        /// Decodes an association request or response and updates the negotiated settings.
        ///</summary>
        /// <param name="settings">The DLMS communication settings.</param>
        /// <param name="cipher">The ciphering provider used for association security.</param>
        /// <param name="buff">The buffer containing the encoded association fields.</param>
        /// <param name="xml">The optional XML translation output.</param>
        /// <param name="manufacturerId">The meter identifier used to handle manufacturer-specific encoding errors.</param>
        /// <remarks>
        /// For LGZ responses that understate the association length by one byte,
        /// the parser also corrects the two nested lengths of a 14-byte plain
        /// initiate response in a copy of the input.
        /// </remarks>
        /// <exception cref="GXDLMSInsufficientDataException">The declared association length does not match the available data for a non-LGZ meter outside XML translation.</exception>
        /// <exception cref="ArgumentException">An association field has an invalid BER length.</exception>
        /// <exception cref="Exception">The association tag does not match the expected request or response.</exception>
        /// <returns>The association result or diagnostic obtained from the decoded fields.</returns>
        static internal object ParsePDU(GXDLMSSettings settings, GXICipher cipher,
                GXByteBuffer buff, GXDLMSTranslatorStructure xml, string manufacturerId)
        {
            settings.UserId = -1;
            // Get AARE tag and length
            byte tag = buff.GetUInt8();
            if (settings.IsServer)
            {
                if (tag != ((byte)BerType.Application | (byte)BerType.Constructed))
                {
                    throw new Exception(Properties.Resources.InvalidAssociationTag);
                }
            }
            else
            {
                if (tag != ((byte)BerType.Application | (byte)BerType.Constructed | (byte)PduType.ApplicationContextName))
                {
                    throw new Exception(Properties.Resources.InvalidAssociationTag);
                }
            }
            int len = GetAssociationLength(buff);
            bool shortLgzAare = false;
            if (len != buff.Available)
            {
                if (xml == null)
                {
                    if (manufacturerId != "LGZ")
                    {
                        //Some Landis+Gyr meters send wrong length. So we will ignore this error for LGZ meters.
                        throw new GXDLMSInsufficientDataException(len, buff.Available);
                    }
                    else if (1 + len == buff.Available)
                    {
                        shortLgzAare = !settings.IsServer;
                        ++len;
                    }
                }
                else
                {
                    xml.AppendComment(Properties.Resources.InvalidAssociationLength);
                }
            }
            //Opening tags
            if (xml != null)
            {
                if (settings.IsServer)
                {
                    xml.AppendStartTag(Command.Aarq);
                }
                else
                {
                    xml.AppendStartTag(Command.Aare);
                }
            }
            // Deciphering user-information can replace its input buffer.
            int count = xml == null ? len : buff.Available;
            GXByteBuffer fields = new GXByteBuffer(buff.SubArray(buff.Position, count));
            // Some LGZ meters omit one byte from all three lengths of a
            // plain AARE. Correct the copied user-information before validation.
            int offset = count - 18;
            if (shortLgzAare && offset >= 0 &&
                fields.GetUInt8(offset) == 0xBE && fields.GetUInt8(offset + 1) == 15 &&
                fields.GetUInt8(offset + 2) == 0x04 && fields.GetUInt8(offset + 3) == 13 &&
                fields.GetUInt8(offset + 4) == (byte)Command.InitiateResponse)
            {
                fields.SetUInt8(offset + 1, 16);
                fields.SetUInt8(offset + 3, 14);
            }
            buff.Position += count;
            object ret = ParsePDU2(settings, cipher, fields, xml);
            //Closing tags
            if (xml != null)
            {
                if (settings.IsServer)
                {
                    xml.AppendEndTag(Command.Aarq);
                }
                else
                {
                    xml.AppendEndTag(Command.Aare);
                }
            }
            return ret;
        }

        /// <summary>
        /// Reads and validates the ACSE protocol-version field.
        /// </summary>
        /// <param name="settings">The session settings used for protocol addressing, negotiation and data conversion.</param>
        /// <param name="buff">The protocol data buffer read or written by this operation.</param>
        /// <param name="xml">The destination for translated XML and diagnostic comments.</param>
        /// <returns>The ACSE protocol-version diagnostic, or None when the version is accepted.</returns>
        static AcseServiceProvider ParseProtocolVersion(GXDLMSSettings settings, GXByteBuffer buff, GXDLMSTranslatorStructure xml)
        {
            int cnt = GetAssociationLength(buff);
            if (cnt < 2 || cnt != buff.Available)
            {
                throw new ArgumentException("Invalid protocol version length.");
            }
            byte unusedBits = buff.GetUInt8();
            if (unusedBits > 7)
            {
                throw new ArgumentOutOfRangeException("unusedBits");
            }
            byte first = buff.GetUInt8(buff.Position);
            byte last = buff.GetUInt8(buff.Size - 1);
            if ((last & ((1 << unusedBits) - 1)) != 0)
            {
                throw new ArgumentException("Invalid protocol version padding.");
            }
            if (xml == null && settings.IsServer && (first & 0x80) == 0)
            {
                return AcseServiceProvider.NoCommonAcseVersion;
            }
            if (xml == null && settings.IsServer)
            {
                settings.protocolVersion = "1";
                buff.Position = buff.Size;
            }
            else
            {
                StringBuilder sb = new StringBuilder();
                while (buff.Available != 0)
                {
                    byte value = buff.GetUInt8();
                    GXCommon.ToBitString(sb, value, buff.Available == 0 ? 8 - unusedBits : 8);
                }
                settings.protocolVersion = sb.ToString();
                if (xml != null)
                {
                    xml.AppendLine(TranslatorTags.ProtocolVersion, "Value", settings.protocolVersion);
                }
            }
            return AcseServiceProvider.None;
        }

        /// <summary>
        /// Parses association fields and updates the session settings and diagnostic result.
        /// </summary>
        /// <param name="settings">The session settings used for protocol addressing, negotiation and data conversion.</param>
        /// <param name="cipher">The ciphering provider used to protect or decode association data.</param>
        /// <param name="data">The protocol data buffer read or written by this operation.</param>
        /// <param name="xml">The destination for translated XML and diagnostic comments.</param>
        /// <returns>The association diagnostic or result identified while parsing the fields.</returns>
        static internal object ParsePDU2(GXDLMSSettings settings, GXICipher cipher,
                GXByteBuffer data, GXDLMSTranslatorStructure xml)
        {
            int len;
            byte tag;
            AssociationResult resultComponent = AssociationResult.Accepted;
            object ret = AssociationResult.Accepted;
            string msg;
            ApplicationContextName name;
            bool ciphered = false;
            bool callingTitleSeen = false;
            bool requirements = false, mechanism = false, authenticationValue = false;
            bool respondingAuthentication = false;
            if (xml == null && data.Available != 0)
            {
                // Check the complete BER structure before updating association settings.
                ValidateAssociationField(new GXByteBuffer(data.SubArray(data.Position, data.Available)));
            }
            settings.LastInitiateCommand = Command.None;
            settings.AssociationFields = 0;
            while (data.Position < data.Size)
            {
                tag = data.GetUInt8();
                // Rejected AAREs from some meters carry malformed user-information.
                // Preserve the negotiated rejection diagnostic before decoding it.
                if (!settings.IsServer && xml == null && tag == 0xBE && resultComponent != AssociationResult.Accepted)
                {
                    throw RejectedAssociation(resultComponent, ret);
                }
                int start = data.Position;
                int fieldSize = GetAssociationLength(data);
                if (fieldSize > data.Available)
                {
                    throw new GXDLMSInsufficientDataException(fieldSize, data.Available);
                }
                int fieldEnd = data.Position + fieldSize;
                GXByteBuffer buff = new GXByteBuffer(data.SubArray(start, fieldEnd - start));
                data.Position = fieldEnd;
                switch (tag)
                {
                    case (byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.ApplicationContextName://0xA1
                        try
                        {
                            name = ParseApplicationContextName(settings, buff, xml);
                        }
                        catch (Exception ex) when (xml == null &&
                            (ex is ArgumentException || ex is GXDLMSInsufficientDataException))
                        {
                            throw new GXDLMSException(AssociationResult.PermanentRejected, SourceDiagnostic.ApplicationContextNameNotSupported);
                        }
                        // The final arc of the application-context OID selects
                        // plain (1/2) or ciphered (3/4) association services.
                        byte context = buff.GetUInt8(buff.Position - 1);
                        ciphered = context == 3 || context == 4;
                        if (name == ApplicationContextName.Unknown && context >= 1 && context <= 4 &&
                            settings.LastInitiateCommand == Command.None)
                        {
                            settings.AssociationFields |= 1;
                        }
                        if (name != ApplicationContextName.Unknown)
                        {
                            if (settings.IsServer)
                            {
                                continue;
                            }
                            switch (name)
                            {
                                case ApplicationContextName.LogicalName:
                                    msg = Environment.NewLine + "Meter expects Logical Name referencing.";
                                    break;
                                case ApplicationContextName.ShortName:
                                    msg = Environment.NewLine + "Meter expects Short Name referencing.";
                                    break;
                                case ApplicationContextName.LogicalNameWithCiphering:
                                    msg = Environment.NewLine + "Meter expects Logical Name referencing with secured connection.";
                                    break;
                                case ApplicationContextName.ShortNameWithCiphering:
                                    msg = Environment.NewLine + "Meter expects Short Name referencing with secured connection.";
                                    break;
                                default:
                                    msg = null;
                                    break;
                            }
                        }
                        break;
                    case (byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CalledApTitle://0xA2
                        int calledTitleLength = GetAssociationLength(buff);
                        if (calledTitleLength > buff.Available || (!settings.IsServer && calledTitleLength != buff.Available))
                            throw new ArgumentException("Invalid called AP title/result length.");
                        if (settings.IsServer)
                        {
                            int end = buff.Position + calledTitleLength;
                            if (buff.GetUInt8() != (byte)BerType.OctetString)
                                throw new ArgumentException("Invalid called AP title tag.");
                            len = GetAssociationLength(buff);
                            if (len != end - buff.Position)
                                throw new ArgumentException("Invalid called AP title length.");
                            byte[] calledTitle = new byte[len];
                            buff.Get(calledTitle);
                            if (xml != null)
                                xml.AppendLine(TranslatorTags.CalledAPTitle, "Value", GXCommon.ToHex(calledTitle, false));
                        }
                        else
                        {
                            //Choice for result (INTEGER, universal)
                            if (buff.GetUInt8() != (byte)BerType.Integer)
                            {
                                throw new Exception("Invalid tag.");
                            }
                            //Get len.
                            if (GetAssociationLength(buff) != 1)
                            {
                                throw new Exception("Invalid tag.");
                            }
                            resultComponent = (AssociationResult)buff.GetUInt8();
                            settings.AssociationFields |= 2;
                            if (xml != null)
                            {
                                if (resultComponent != AssociationResult.Accepted)
                                {
                                    xml.AppendComment(resultComponent.ToString());
                                }
                                xml.AppendLine(TranslatorGeneralTags.AssociationResult, "Value", xml.IntegerToHex((int)resultComponent, 2));
                                xml.AppendStartTag(TranslatorGeneralTags.ResultSourceDiagnostic);
                            }
                        }
                        break;
                    case (byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CalledAeQualifier://0xA3
                        {
                            tag = GetAssociationField(buff, out len);
                            if (settings.IsServer)
                            {
                                // The unused called AE qualifier is a form-1 ANY value.
                                byte[] value = new byte[len];
                                buff.Get(value);
                                if (xml != null)
                                {
                                    xml.AppendLine(TranslatorTags.CalledAEQualifier, "Value", GXCommon.ToHex(value, false));
                                }
                                break;
                            }
                            // Result source diagnostic: ACSE service user or provider.
                            if (tag != 0xA1 && tag != 0xA2)
                            {
                                throw new ArgumentException("Invalid result source diagnostic choice.");
                            }
                            if (buff.GetUInt8() != (byte)BerType.Integer ||
                                GetAssociationLength(buff) != 1 || buff.Available != 1)
                            {
                                throw new ArgumentException("Invalid result source diagnostic.");
                            }
                            byte diagnostic = buff.GetUInt8();
                            if (tag == 0xA1)
                            {
                                ret = (SourceDiagnostic)diagnostic;
                                if (xml != null)
                                {
                                    if ((SourceDiagnostic)ret != SourceDiagnostic.None)
                                    {
                                        xml.AppendComment(ret.ToString());
                                    }
                                    xml.AppendLine(TranslatorGeneralTags.ACSEServiceUser, "Value", xml.IntegerToHex((int)ret, 2));
                                }
                            }
                            else
                            {
                                ret = (AcseServiceProvider)diagnostic;
                                if (xml != null)
                                {
                                    if ((AcseServiceProvider)ret != AcseServiceProvider.None)
                                    {
                                        xml.AppendComment(ret.ToString());
                                    }
                                    xml.AppendLine(TranslatorGeneralTags.ACSEServiceProvider, "Value", xml.IntegerToHex((int)ret, 2));
                                }
                            }
                            settings.AssociationFields |= 4;
                            if (xml != null)
                            {
                                xml.AppendEndTag(TranslatorGeneralTags.ResultSourceDiagnostic);
                            }
                        }
                        break;
                    case (byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CalledApInvocationId:
                        //Result 0xA4
                        if (settings.IsServer)
                        {
                            //Get len.
                            if (GetAssociationLength(buff) != buff.Available)
                            {
                                throw new Exception("Invalid tag.");
                            }
                            //Choice for result (Universal, Octetstring type)
                            if (buff.GetUInt8() != (byte)BerType.Integer)
                            {
                                throw new Exception("Invalid tag.");
                            }
                            if (GetAssociationLength(buff) != 1)
                            {
                                throw new Exception("Invalid tag length.");
                            }
                            //Get value.
                            len = buff.GetUInt8();
                            if (xml != null)
                            {
                                //RespondingAPTitle
                                xml.AppendLine(TranslatorTags.CalledAPInvocationId, "Value", xml.IntegerToHex(len, 2));
                            }
                        }
                        else
                        {
                            //Get len.
                            if (GetAssociationLength(buff) != buff.Available)
                            {
                                throw new Exception("Invalid tag.");
                            }
                            //Choice for result (Universal, Octetstring type)
                            if (buff.GetUInt8() != (byte)BerType.OctetString)
                            {
                                throw new Exception("Invalid tag.");
                            }
                            //responding-AP-title-field
                            //Get len.
                            len = GetAssociationLength(buff);
                            if (xml == null && len != 8)
                            {
                                throw new ArgumentException("Invalid responding AP title length.");
                            }
                            settings.SourceSystemTitle = new byte[len];
                            buff.Get(settings.SourceSystemTitle);
                            if (xml != null)
                            {
                                //RespondingAPTitle
                                if (xml.Comments)
                                {
                                    xml.AppendComment(GXCommon.SystemTitleToString(settings.Standard, settings.SourceSystemTitle, true));
                                }
                                xml.AppendLine(TranslatorGeneralTags.RespondingAPTitle, "Value", GXCommon.ToHex(settings.SourceSystemTitle, false));
                            }
                        }
                        break;
                    //Client Challenge.
                    case (byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CallingApTitle://0xA6
                        GetAssociationLength(buff);
                        if (buff.GetUInt8() != (byte)BerType.OctetString)
                        {
                            throw new ArgumentException("Invalid calling AP title tag.");
                        }
                        len = GetAssociationLength(buff);
                        if (len != buff.Available)
                        {
                            throw new ArgumentException("Invalid calling AP title length.");
                        }
                        byte[] callingTitle = new byte[len];
                        buff.Get(callingTitle);
                        if (xml == null && len != 8)
                        {
                            throw new GXDLMSException(AssociationResult.PermanentRejected,
                                len > 8 ? SourceDiagnostic.NoReasonGiven : SourceDiagnostic.CallingApTitleNotRecognized);
                        }
                        // Translation must retain malformed titles without passing
                        // them through the cipher's eight-byte title validation.
                        if (len == 8)
                        {
                            if (settings.IsServer && xml == null &&
                                ((settings.ExpectedClientSystemTitle != null &&
                                !GXCommon.Compare(settings.ExpectedClientSystemTitle, callingTitle)) ||
                                (cipher is GXCiphering configured && configured.ConfiguredRecipientSystemTitle != null &&
                                !GXCommon.Compare(configured.ConfiguredRecipientSystemTitle, callingTitle))))
                            {
                                throw new GXDLMSException(AssociationResult.PermanentRejected, SourceDiagnostic.CallingApTitleNotRecognized);
                            }
                            settings.SourceSystemTitle = callingTitle;
                            callingTitleSeen = true;
                        }
                        if (xml != null)
                        {
                            //CallingAPTitle
                            if (len != 8)
                            {
                                xml.AppendComment("Invalid system title.");
                                xml.AppendLine(TranslatorGeneralTags.CallingAPTitle, "Value", GXCommon.ToHex(callingTitle, false));
                                if (len > 8)
                                {
                                    settings.SourceSystemTitle = new GXByteBuffer(callingTitle).SubArray(0, 8);
                                }
                            }
                            else
                            {
                                xml.AppendLine(TranslatorGeneralTags.CallingAPTitle, "Value", GXCommon.ToHex(settings.SourceSystemTitle, false));
                            }
                        }
                        break;
                    //Server Challenge.
                    case (byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.SenderAcseRequirements://0xAA
                        tag = GetAssociationField(buff, out len);
                        if (tag != (byte)BerType.Context)
                        {
                            throw new ArgumentException("Invalid responding authentication tag.");
                        }
                        settings.StoCChallenge = new byte[len];
                        buff.Get(settings.StoCChallenge);
                        respondingAuthentication = true;
                        AppendServerSystemTitleToXml(settings, xml, tag);
                        break;
                    //Client AEInvocationId.
                    case (byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CallingAeInvocationId://0xA9
                        if (GetAssociationLength(buff) != buff.Available ||
                            buff.GetUInt8() != (byte)BerType.Integer ||
                            GetAssociationLength(buff) != 1)
                        {
                            throw new ArgumentException("Invalid calling AE invocation ID.");
                        }
                        settings.UserId = buff.GetUInt8();
                        if (xml != null)
                        {
                            xml.AppendLine(TranslatorGeneralTags.CallingAeInvocationId, "Value", xml.IntegerToHex(settings.UserId, 2));
                        }
                        break;
                    //Client CalledAeInvocationId.
                    case (byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CalledAeInvocationId://0xA5
                        {
                            if (settings.IsServer)
                            {
                                // A called invocation ID does not identify the calling user.
                                len = GetAssociationInteger(buff);
                                if (xml != null)
                                {
                                    xml.AppendLine(TranslatorGeneralTags.CalledAeInvocationId, "Value", xml.IntegerToHex(len, 2));
                                }
                                break;
                            }
                            len = GetAssociationLength(buff);
                            tag = buff.GetUInt8();
                            len = GetAssociationLength(buff);
                            if (tag == (byte)BerType.OctetString)
                            {
                                byte[] tmp2 = new byte[len];
                                buff.Get(tmp2);
                                if (xml != null)
                                {
                                    xml.AppendLine(TranslatorGeneralTags.CallingAeQualifier, "Value",
                                        GXCommon.ToHex(tmp2, false));
                                }
                                try
                                {
                                    //If public key certificate is coming part of AARE.
                                    GXx509Certificate cert = new GXx509Certificate(tmp2);
                                    settings.ServerPublicKeyCertificate = cert;
                                    if ((cert.KeyUsage & ASN.Enums.KeyUsage.KeyCertSign) != 0)
                                    {
                                        settings.Cipher.KeyAgreementKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(cert.PublicKey,
                                            settings.Cipher.KeyAgreementKeyPair.Value);
                                    }
                                    if ((cert.KeyUsage & ASN.Enums.KeyUsage.DigitalSignature) != 0)
                                    {
                                        settings.Cipher.SigningKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(cert.PublicKey,
                                            settings.Cipher.SigningKeyPair.Value);
                                    }
                                    if (xml != null && xml.Comments)
                                    {
                                        xml.AppendComment(cert.ToString());
                                    }
                                }
                                catch (Exception)
                                {
                                    if (xml == null)
                                    {
                                        throw;
                                    }
                                    xml.AppendLine("Invalid certificate.");
                                }
                            }
                            else
                            {
                                if (tag != (byte)BerType.Integer || len != 1)
                                {
                                    throw new ArgumentException("Invalid called AE invocation ID.");
                                }
                                settings.UserId = buff.GetUInt8();
                                if (xml != null)
                                {
                                    xml.AppendLine(TranslatorGeneralTags.CalledAeInvocationId, "Value", xml.IntegerToHex(settings.UserId, 2));
                                }
                            }
                        }
                        break;
                    //Server CallingAeQualifier.
                    case (byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CallingAeQualifier://0xA7
                        len = GetAssociationLength(buff);
                        tag = buff.GetUInt8();
                        len = GetAssociationLength(buff);
                        if (tag == (byte)BerType.OctetString)
                        {
                            byte[] tmp2 = new byte[len];
                            buff.Get(tmp2);
                            if (xml != null)
                            {
                                xml.AppendLine(TranslatorGeneralTags.CallingAeQualifier, "Value",
                                    GXCommon.ToHex(tmp2, false));
                            }
                            try
                            {
                                //If public key certificate is coming part of AARQ.
                                GXx509Certificate cert = new GXx509Certificate(tmp2);
                                settings.ClientPublicKeyCertificate = cert;
                                if ((cert.KeyUsage & ASN.Enums.KeyUsage.KeyCertSign) != 0)
                                {
                                    settings.Cipher.KeyAgreementKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(cert.PublicKey,
                                        settings.Cipher.KeyAgreementKeyPair.Value);
                                }
                                if ((cert.KeyUsage & ASN.Enums.KeyUsage.DigitalSignature) != 0)
                                {
                                    settings.Cipher.SigningKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(cert.PublicKey,
                                        settings.Cipher.SigningKeyPair.Value);
                                }
                                if (xml != null && xml.Comments)
                                {
                                    xml.AppendComment(cert.ToString());
                                }
                            }
                            catch (Exception)
                            {
                                if (xml == null)
                                {
                                    throw;
                                }
                                xml.AppendLine("Invalid certificate.");
                            }
                        }
                        else
                        {
                            if (tag != (byte)BerType.Integer || len != 1)
                            {
                                throw new ArgumentException("Invalid calling AE qualifier.");
                            }
                            settings.UserId = buff.GetUInt8();
                            if (xml != null)
                            {
                                if (settings.IsServer)
                                {
                                    xml.AppendLine(TranslatorGeneralTags.CallingAeQualifier, "Value", xml.IntegerToHex(settings.UserId, 2));
                                }
                                else
                                {
                                    xml.AppendLine(TranslatorGeneralTags.RespondingAeInvocationId, "Value", xml.IntegerToHex(settings.UserId, 2));
                                }

                            }
                        }
                        break;
                    case (byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CallingApInvocationId://0xA8
                        if (GetAssociationLength(buff) != buff.Available)
                        {
                            throw new Exception("Invalid tag.");
                        }
                        if (buff.GetUInt8() != 2)
                        {
                            throw new Exception("Invalid length.");
                        }
                        if (GetAssociationLength(buff) != 1)
                        {
                            throw new Exception("Invalid tag length.");
                        }
                        //Get value.
                        len = buff.GetUInt8();
                        if (xml != null)
                        {
                            //CallingApInvocationId
                            xml.AppendLine(TranslatorTags.CallingApInvocationId, "Value", xml.IntegerToHex(len, 2));
                        }
                        break;
                    case (byte)BerType.Context | (byte)PduType.SenderAcseRequirements:
                    //0x8A
                    case (byte)BerType.Context | (byte)PduType.CallingApInvocationId:
                        //0x88
                        //Get sender ACSE-requirements field component.
                        if (GetAssociationLength(buff) != 2)
                        {
                            throw new Exception("Invalid tag.");
                        }
                        if (buff.GetUInt8() != (byte)BerType.ObjectDescriptor)
                        {
                            throw new Exception("Invalid tag.");
                        }
                        byte acseRequirements = buff.GetUInt8();
                        requirements |= tag == 0x8A && acseRequirements == 0x80;
                        //SenderACSERequirements
                        if (xml != null)
                        {
                            xml.AppendLine(tag, "Value", "1");
                        }
                        break;
                    case (byte)BerType.Context | (byte)PduType.MechanismName://0x8B
                    case (byte)BerType.Context | (byte)PduType.CallingAeInvocationId://0x89
                        UpdateAuthentication(settings, buff);
                        mechanism |= tag == 0x8B;
                        if (xml != null)
                        {
                            if (xml.OutputType == TranslatorOutputType.SimpleXml)
                            {
                                xml.AppendLine(tag, "Value", settings.Authentication.ToString());
                            }
                            else
                            {
                                xml.AppendLine(tag, "Value", ((int)settings.Authentication).ToString());
                            }
                        }
                        break;
                    case (byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CallingAuthenticationValue://0xAC
                        UpdatePassword(settings, buff, xml);
                        authenticationValue = true;
                        break;
                    case (byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.UserInformation:
                        //0xBE
                        if (xml == null && settings.IsServer && ciphered && !callingTitleSeen)
                        {
                            throw new GXDLMSException(AssociationResult.PermanentRejected, SourceDiagnostic.CallingApTitleNotRecognized);
                        }
                        try
                        {
                            ExceptionServiceError error = ParseUserInformation(settings, cipher, buff, xml, ciphered);
                            if (error != ExceptionServiceError.None)
                            {
                                return error;
                            }
                        }
                        catch (GXDLMSConfirmedServiceError)
                        {
                            throw;
                        }
                        catch (GXDLMSExceptionResponse ex)
                        {
                            if (ex.ExceptionServiceError == ExceptionServiceError.InvocationCounterError)
                            {
                                return ExceptionServiceError.InvocationCounterError;
                            }
                            return ExceptionServiceError.DecipheringError;
                        }
                        catch (Exception)
                        {
                            if (xml == null)
                            {
                                //Check result component. Some meters are returning invalid user-information if connection failed.
                                if (resultComponent != AssociationResult.Accepted && ret is SourceDiagnostic && (SourceDiagnostic)ret != SourceDiagnostic.None)
                                {
                                    throw new GXDLMSException(resultComponent, (SourceDiagnostic)ret);
                                }
                                if (resultComponent != AssociationResult.Accepted && ret is AcseServiceProvider && (AcseServiceProvider)ret != AcseServiceProvider.None)
                                {
                                    throw new GXDLMSException(resultComponent, (AcseServiceProvider)ret);
                                }
                                throw new GXDLMSException(
                                        AssociationResult.PermanentRejected,
                                        SourceDiagnostic.NoReasonGiven);
                            }
                        }
                        break;
                    case (byte)BerType.Context: //0x80
                        AcseServiceProvider tmp = ParseProtocolVersion(settings, buff, xml);
                        if (tmp != AcseServiceProvider.None)
                        {
                            if (settings.IsServer)
                            {
                                return tmp;
                            }
                            throw new GXDLMSException(AssociationResult.PermanentRejected, tmp);
                        }
                        break;
                    default:
                        //Unknown tags.
                        if (xml != null)
                        {
                            xml.AppendComment("Unknown tag: " + tag + ".");
                        }
                        System.Diagnostics.Debug.WriteLine("Unknown tag: " + tag + ".");
                        // The bounded field was already consumed from data.
                        buff.Position = buff.Size;
                        break;
                }
                if (xml == null && buff.Available != 0)
                {
                    throw new ArgumentException("Invalid association field length.");
                }
            }
            if (settings.IsServer && xml == null)
            {
                if (settings.AssignedAssociation is GXDLMSAssociationLogicalName userAssociation && userAssociation.UserList.Count == 0) settings.UserId = -1;
                if (settings.LastInitiateCommand == Command.None && !IsInitiateProtectionAllowed(settings, Security.None, null))
                {
                    return ExceptionServiceError.DecipheringError;
                }
                if (mechanism && settings.Authentication == Authentication.HighGMAC &&
                    (!callingTitleSeen || settings.SourceSystemTitle == null || settings.SourceSystemTitle.Length != 8 ||
                    Array.TrueForAll(settings.SourceSystemTitle, value => value == 0)))
                {
                    throw new GXDLMSException(AssociationResult.PermanentRejected, SourceDiagnostic.CallingApTitleNotRecognized);
                }
                bool authenticationRequired = ciphered || requirements || mechanism || authenticationValue ||
                    settings.Authentication != Authentication.None;
                if (authenticationRequired && (!requirements || !mechanism ||
                    (settings.Authentication != Authentication.None && !authenticationValue)))
                {
                    throw new GXDLMSException(AssociationResult.PermanentRejected, SourceDiagnostic.AuthenticationFailure);
                }
            }
            if (xml == null && ((authenticationValue && settings.Authentication != Authentication.Low) ||
                (respondingAuthentication && settings.Authentication > Authentication.Low)))
            {
                byte[] challenge = authenticationValue ? settings.CtoSChallenge : settings.StoCChallenge;
                int minimum = settings.Authentication == Authentication.HighECDSA ? 32 : 8;
                if (challenge == null || challenge.Length < minimum || challenge.Length > 64)
                {
                    throw new GXDLMSException(AssociationResult.PermanentRejected, SourceDiagnostic.AuthenticationFailure);
                }
            }
            //All meters don't send user-information if connection is failed.
            //For this reason result component is check again.
            if (!settings.IsServer && xml == null && resultComponent != AssociationResult.Accepted)
            {
                throw RejectedAssociation(resultComponent, ret);
            }
            if (!string.IsNullOrEmpty(msg))
            {
                throw new GXDLMSException(AssociationResult.PermanentRejected, SourceDiagnostic.ApplicationContextNameNotSupported, msg);
            }
            return ret;
        }

        private static GXDLMSException RejectedAssociation(AssociationResult result, object diagnostic)
        {
            if (diagnostic is AcseServiceProvider provider)
            {
                return new GXDLMSException(result, provider);
            }
            return new GXDLMSException(result, diagnostic is SourceDiagnostic user ? user : SourceDiagnostic.None);
        }

        /// <summary>
        /// Reads a definite BER length used by ACSE association fields.
        /// </summary>
        /// <param name="data">The encoded length.</param>
        /// <returns>The number of content octets.</returns>
        internal static int GetAssociationLength(GXByteBuffer data)
        {
            byte length = data.GetUInt8();
            if (length < 0x80)
            {
                return length;
            }
            int count = length & 0x7F;
            if (count == 0 || count > 4)
            {
                throw new ArgumentException("Invalid association length.");
            }
            if (count > data.Available)
            {
                throw new GXDLMSInsufficientDataException(count, data.Available);
            }
            int value = 0;
            while (count-- != 0)
            {
                value = (value << 8) | data.GetUInt8();
                if (value > UInt16.MaxValue)
                {
                    throw new ArgumentException("Invalid association length.");
                }
            }
            return value;
        }

        /// <summary>
        /// Reads the single tagged value contained in a constructed association field.
        /// </summary>
        /// <param name="data">The buffer positioned at the outer length.</param>
        /// <param name="length">The number of content octets in the tagged value.</param>
        /// <returns>The inner BER tag.</returns>
        private static byte GetAssociationField(GXByteBuffer data, out int length)
        {
            int count = GetAssociationLength(data);
            if (count > data.Available)
            {
                throw new GXDLMSInsufficientDataException(count, data.Available);
            }
            int end = data.Position + count;
            byte tag = data.GetUInt8();
            length = GetAssociationLength(data);
            if (length != end - data.Position)
            {
                throw new ArgumentException("Invalid association field length.");
            }
            return tag;
        }

        /// <summary>
        /// Reads a one-octet INTEGER wrapped in a constructed association field.
        /// </summary>
        /// <param name="data">The buffer positioned at the outer length.</param>
        /// <returns>The integer value.</returns>
        private static byte GetAssociationInteger(GXByteBuffer data)
        {
            byte tag = GetAssociationField(data, out int length);
            if (tag != (byte)BerType.Integer || length != 1)
            {
                throw new ArgumentException("Invalid association integer.");
            }
            return data.GetUInt8();
        }

        /// <summary>
        /// Validates nested BER lengths before association settings are changed.
        /// </summary>
        /// <param name="data">The constructed field contents.</param>
        /// <param name="depth">The current nesting depth.</param>
        private static void ValidateAssociationField(GXByteBuffer data, int depth = 0)
        {
            if (depth > 8)
            {
                throw new ArgumentException("Association field nesting is too deep.");
            }
            while (data.Available != 0)
            {
                byte tag = data.GetUInt8();
                int count = GetAssociationLength(data);
                if (count > data.Available)
                {
                    throw new GXDLMSInsufficientDataException(count, data.Available);
                }
                if ((tag & (byte)BerType.Constructed) != 0 && tag != 0xBE)
                {
                    ValidateAssociationField(new GXByteBuffer(data.SubArray(data.Position, count)), depth + 1);
                }
                data.Position += count;
            }
        }

        /// <summary>
        /// Reads association authentication data into the password or challenge settings.
        /// </summary>
        /// <param name="settings">The session settings used for protocol addressing, negotiation and data conversion.</param>
        /// <param name="buff">The protocol data buffer read or written by this operation.</param>
        /// <param name="xml">The destination for translated XML and diagnostic comments.</param>
        private static void UpdatePassword(GXDLMSSettings settings, GXByteBuffer buff, GXDLMSTranslatorStructure xml)
        {
            // Get authentication information.
            if (GetAssociationField(buff, out int len) != 0x80)
            {
                throw new Exception("Invalid tag.");
            }
            if (settings.Authentication == Authentication.Low)
            {
                settings.Password = new byte[len];
                buff.Get(settings.Password);
            }
            else
            {
                settings.CtoSChallenge = new byte[len];
                buff.Get(settings.CtoSChallenge);
            }

            if (xml != null)
            {
                if (xml.OutputType == TranslatorOutputType.SimpleXml)
                {
                    if (settings.Authentication == Authentication.Low)
                    {
                        xml.AppendLine(TranslatorGeneralTags.CallingAuthentication,
                                       "Value",
                                       GXCommon.ToHex(settings.Password, false));
                    }
                    else
                    {
                        xml.AppendLine(TranslatorGeneralTags.CallingAuthentication,
                                       "Value",
                                       GXCommon.ToHex(settings.CtoSChallenge, false));
                    }
                }
                else
                {
                    xml.AppendStartTag(TranslatorGeneralTags.CallingAuthentication);
                    xml.AppendStartTag(TranslatorGeneralTags.CharString);
                    if (settings.Authentication == Authentication.Low)
                    {
                        xml.Append(GXCommon.ToHex(settings.Password, false));
                    }
                    else
                    {
                        xml.Append(GXCommon.ToHex(settings.CtoSChallenge, false));
                    }
                    xml.AppendEndTag(TranslatorGeneralTags.CharString);
                    xml.AppendEndTag(TranslatorGeneralTags.CallingAuthentication);
                }
            }
        }

        /// <summary>
        /// Builds the association user-information field, applying ciphering when configured.
        /// </summary>
        /// <param name="settings">The session settings used for protocol addressing, negotiation and data conversion.</param>
        /// <param name="cipher">The ciphering provider used to protect or decode association data.</param>
        /// <returns>The encoded association user-information bytes.</returns>
        internal static byte[] GetUserInformation(GXDLMSSettings settings, GXICipher cipher)
        {
            GXByteBuffer data = new GXByteBuffer();
            // Tag for xDLMS-Initiate response
            data.SetUInt8(Command.InitiateResponse);
            if (settings.QualityOfService == 0)
            {
                // NegotiatedQualityOfService (not used)
                data.SetUInt8(0x00);
            }
            else
            {
                data.SetUInt8(1);
                data.SetUInt8(settings.QualityOfService);
            }
            // DLMS Version Number
            data.SetUInt8(06);
            data.SetUInt8(0x5F);
            data.SetUInt8(0x1F);
            data.SetUInt8(0x04);// length of the conformance block
            data.SetUInt8(0x00);// encoding the number of unused bits in the bit string
            GXBitString bs = new GXBitString((UInt32)settings.NegotiatedConformance, 24);
            data.Set(bs.Value);
            data.SetUInt16(settings.MaxPduSize);
            //VAA Name VAA name (0x0007 for LN referencing and 0xFA00 for SN)
            if (settings.UseLogicalNameReferencing)
            {
                data.SetUInt16(0x0007);
            }
            else
            {
                data.SetUInt16(0xFA00);
            }
            if (settings.IsCiphered(false))
            {
                byte cmd;
                if ((settings.NegotiatedConformance & Conformance.GeneralProtection) != 0)
                {
                    if (settings.Cipher.DedicatedKey != null && settings.Cipher.DedicatedKey.Length != 0)
                    {
                        cmd = (byte)Command.GeneralDedCiphering;
                    }
                    else
                    {
                        cmd = (byte)Command.GeneralGloCiphering;
                    }
                }
                else
                {
                    cmd = (byte)Command.GloInitiateResponse;
                }
                AesGcmParameter p = new AesGcmParameter(cmd, settings,
                    cipher.Security,
                    cipher.SecuritySuite,
                     cipher.InvocationCounter,
                     cipher.SystemTitle,
                     cipher.BlockCipherKey,
                     cipher.AuthenticationKey);
                byte[] tmp = GXCiphering.Encrypt(p, data.Array());
                if (settings.IncreaseInvocationCounterForGMacAuthentication)
                {
                    ++cipher.InvocationCounter;
                }
                return tmp;
            }
            return data.Array();
        }

        ///<summary>
        ///Server generates AARE message.
        ///</summary>
        /// <param name="settings">The DLMS communication settings.</param>
        /// <param name="data">The encoded data buffer.</param>
        /// <param name="result">The result.</param>
        /// <param name="diagnostic">The diagnostic.</param>
        /// <param name="cipher">The ciphering provider used for association security.</param>
        /// <param name="errorData">The error data.</param>
        /// <param name="encryptedData">The optional pre-encrypted user information.</param>
        internal static void GenerateAARE(GXDLMSSettings settings, GXByteBuffer data,
                                          AssociationResult result, object diagnostic, GXICipher cipher,
                                          GXByteBuffer errorData, GXByteBuffer encryptedData)
        {
            int offset = data.Size;
            // Set AARE tag.
            data.SetUInt8(((byte)BerType.Application | (byte)BerType.Constructed | (byte)PduType.ApplicationContextName)); //0x61
            GenerateApplicationContextName(settings, data, cipher);
            //Result
            data.SetUInt8((byte)BerType.Context | (byte)BerType.Constructed | (byte)BerType.Integer);//0xA2
            data.SetUInt8(3); //len
            data.SetUInt8(BerType.Integer); //Tag
                                            //Choice for result (INTEGER, universal)
            data.SetUInt8(1); //Len
            data.SetUInt8((byte)result); //ResultValue
                                         //SourceDiagnostic
            data.SetUInt8(0xA3);
            //len
            data.SetUInt8(5);
            //Tag
            if (diagnostic is SourceDiagnostic)
            {
                data.SetUInt8(0xA1);
            }
            else
            {
                data.SetUInt8(0xA2);
            }
            data.SetUInt8(3); //len
            data.SetUInt8(2); //Tag
                              //Choice for result (INTEGER, universal)
                              //Len
            data.SetUInt8(1);
            //diagnostic
            data.SetUInt8(Convert.ToByte(diagnostic));

            //SystemTitle
            if (settings.IsCiphered(false) || settings.Authentication == Authentication.HighGMAC ||
                settings.Authentication == Authentication.HighSHA256 ||
                settings.Authentication == Authentication.HighECDSA)
            {
                data.SetUInt8((byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CalledApInvocationId);
                data.SetUInt8((byte)(2 + cipher.SystemTitle.Length));
                data.SetUInt8((byte)BerType.OctetString);
                data.SetUInt8((byte)cipher.SystemTitle.Length);
                data.Set(cipher.SystemTitle);
            }
            // A configured server certificate is carried by responding-AE-qualifier.
            if (settings.ServerPublicKeyCertificate != null)
            {
                var raw = settings.ServerPublicKeyCertificate.RawData;
                data.SetUInt8(0xA5);
                GXCommon.SetObjectCount(1 + GXCommon.GetObjectCountSizeInBytes(raw.Length) + raw.Length, data);
                data.SetUInt8((byte)BerType.OctetString);
                GXCommon.SetObjectCount(raw.Length, data);
                data.Set(raw);
            }
            else if (settings.UserId != -1)
            {
                data.SetUInt8((byte)BerType.Context | (byte)BerType.Constructed | (byte)PduType.CallingAeQualifier);
                //LEN
                data.SetUInt8(3);
                data.SetUInt8((byte)BerType.Integer);
                //LEN
                data.SetUInt8(1);
                data.SetUInt8((byte)settings.UserId);
            }

            if (result == AssociationResult.Accepted && settings.Authentication > Authentication.Low)
            {
                //Add server ACSE-requirenents field component.
                data.SetUInt8(0x88);
                data.SetUInt8(0x02);  //Len.
                data.SetUInt16(0x0780);
                //Add tag.
                data.SetUInt8(0x89);
                data.SetUInt8(0x07);//Len
                data.SetUInt8(0x60);
                data.SetUInt8(0x85);
                data.SetUInt8(0x74);
                data.SetUInt8(0x05);
                data.SetUInt8(0x08);
                data.SetUInt8(0x02);
                data.SetUInt8((byte)settings.Authentication);
                //Add tag.
                data.SetUInt8(0xAA);
                data.SetUInt8((byte)(2 + settings.StoCChallenge.Length));//Len
                data.SetUInt8((byte)BerType.Context);
                data.SetUInt8((byte)settings.StoCChallenge.Length);
                data.Set(settings.StoCChallenge);
            }
            if (result == AssociationResult.Accepted || cipher == null || cipher.Security == Security.None)
            {
                byte[] tmp;
                if (encryptedData != null && encryptedData.Available != 0)
                {
                    GXByteBuffer tmp2 = new GXByteBuffer();
                    tmp2.SetUInt8((byte)Command.GloInitiateResponse);
                    GXCommon.SetObjectCount(encryptedData.Available, tmp2);
                    tmp2.Set(encryptedData);
                    tmp = tmp2.Array();
                }
                else
                {
                    if (errorData != null && errorData.Size != 0)
                    {
                        tmp = errorData.Array();
                    }
                    else
                    {
                        tmp = GetUserInformation(settings, cipher);
                    }
                }
                WriteUserInformation(data, tmp);
            }
            // Set AARE length
            GXCommon.InsertObjectCount(data.Size - offset - 1, data, offset + 1);
            if (settings.Gateway != null && settings.Gateway.PhysicalDeviceAddress != null)
            {
                GXByteBuffer tmp = new GXByteBuffer();
                tmp.SetUInt8(Command.GatewayResponse);
                tmp.SetUInt8(settings.Gateway.NetworkId);
                tmp.SetUInt8((byte)settings.Gateway.PhysicalDeviceAddress.Length);
                tmp.Set(settings.Gateway.PhysicalDeviceAddress);
                data.Set(0, tmp.Array());
            }
        }
    }
}
