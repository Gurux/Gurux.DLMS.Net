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
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS
{
    /// <summary>
    /// Defines element names and error-value conversions for the Standard XML dialect.
    /// </summary>
    class TranslatorStandardTags
    {
        /// <summary>
        /// Adds association and initiate-service element names to the tag table.
        /// </summary>
        /// <param name="type">The XML dialect used to format element names.</param>
        /// <param name="list">The tag-name lookup table to populate or use for XML conversion.</param>
        internal static void GetGeneralTags(TranslatorOutputType type, SortedList<int, string> list)
        {
            GXDLMSTranslator.AddTag(list, Command.Snrm, "Snrm");
            GXDLMSTranslator.AddTag(list, Command.UnacceptableFrame, "UnacceptableFrame");
            GXDLMSTranslator.AddTag(list, Command.DisconnectMode, "DisconnectMode");
            GXDLMSTranslator.AddTag(list, Command.Ua, "Ua");
            GXDLMSTranslator.AddTag(list, Command.Aarq, "aarq");
            GXDLMSTranslator.AddTag(list, Command.Aare, "aare");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.ApplicationContextName,
                                    "application-context-name");
            GXDLMSTranslator.AddTag(list, Command.InitiateResponse,
                                    "InitiateResponse");
            GXDLMSTranslator.AddTag(list, Command.InitiateRequest,
                                    "initiateRequest");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.NegotiatedQualityOfService,
                                    "negotiated-quality-of-service");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.ProposedQualityOfService,
                                    "proposed-quality-of-service");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.ProposedDlmsVersionNumber,
                                    "proposed-dlms-version-number");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.ProposedMaxPduSize,
                                    "client-max-receive-pdu-size");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.ProposedConformance,
                                    "proposed-conformance");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.VaaName,
                                    "VaaName");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.NegotiatedConformance,
                                    "NegotiatedConformance");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.NegotiatedDlmsVersionNumber,
                                    "NegotiatedDlmsVersionNumber");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.NegotiatedMaxPduSize,
                                    "NegotiatedMaxPduSize");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.ConformanceBit,
                                    "ConformanceBit");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.SenderACSERequirements,
                                    "sender-acse-requirements");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.ResponderACSERequirement,
                                    "responder-acse-requirements");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.RespondingMechanismName,
                                    "mechanism-name");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.CallingMechanismName,
                                    "mechanism-name");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.CallingAuthentication,
                                    "calling-authentication-value");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.RespondingAuthentication,
                                    "responding-authentication-value");
            GXDLMSTranslator.AddTag(list, Command.ReleaseRequest, "rlrq");
            GXDLMSTranslator.AddTag(list, Command.ReleaseResponse, "rlre");
            GXDLMSTranslator.AddTag(list, Command.DisconnectRequest, "Disc");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.AssociationResult, "result");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorGeneralTags.ResultSourceDiagnostic,
                                    "result-source-diagnostic");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.ACSEServiceUser,
                                    "acse-service-user");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.ACSEServiceProvider,
                                    "acse-service-provider");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.CallingAPTitle,
                                    "CallingAPTitle");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.RespondingAPTitle,
                                    "RespondingAPTitle");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.CharString, "charstring");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.DedicatedKey, "dedicated-key");
            GXDLMSTranslator.AddTag(list, TranslatorTags.ResponseAllowed, "response-allowed");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.UserInformation, "user-information");

            GXDLMSTranslator.AddTag(list, Command.ConfirmedServiceError, "confirmedServiceError");
            GXDLMSTranslator.AddTag(list, Command.InformationReport, "InformationReport");
            GXDLMSTranslator.AddTag(list, Command.EventNotification, "event-notification-request");

            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.CallingAeInvocationId,
                                    "calling-AE-invocation-id");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.CalledAeInvocationId,
                                    "called-AE-invocation-id");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.RespondingAeInvocationId, "responding-AE-invocation-id");
            GXDLMSTranslator.AddTag(list, TranslatorGeneralTags.CallingAeQualifier, "calling-Ae-qualifier");
            GXDLMSTranslator.AddTag(list, Command.ExceptionResponse, "exception-response");
            GXDLMSTranslator.AddTag(list, TranslatorTags.StateError, "state-error");
        }

        /// <summary>
        /// Adds short-name read and write service element names to the tag table.
        /// </summary>
        /// <param name="type">The XML dialect used to format element names.</param>
        /// <param name="list">The tag-name lookup table to populate or use for XML conversion.</param>
        internal static void GetSnTags(TranslatorOutputType type, SortedList<int, string> list)
        {
            list.Add((int)Command.ReadRequest, "readRequest");
            list.Add((int)Command.WriteRequest, "writeRequest");
            list.Add((int)Command.WriteResponse, "writeResponse");
            list.Add((int)Command.WriteRequest << 8 | (int)SingleReadResponse.Data,
                     "Data");
            list.Add(
                (int)Command.ReadRequest << 8
                | (int)VariableAccessSpecification.VariableName,
                "variable-name");
            list.Add(
                (int)Command.ReadRequest << 8
                | (int)VariableAccessSpecification.ParameterisedAccess,
                "parameterized-access");
            list.Add(
                (int)Command.ReadRequest << 8
                | (int)VariableAccessSpecification.BlockNumberAccess,
                "BlockNumberAccess");
            list.Add(
                (int)Command.WriteRequest << 8
                | (int)VariableAccessSpecification.VariableName,
                "variable-name");

            list.Add((int)Command.ReadResponse, "readResponse");
            list.Add(
                (int)Command.ReadResponse << 8
                | (int)SingleReadResponse.DataBlockResult,
                "DataBlockResult");
            list.Add((int)Command.ReadResponse << 8 | (int)SingleReadResponse.Data,
                     "data");
            list.Add((int)Command.WriteResponse << 8 | (int)SingleReadResponse.Data,
                     "data");
            list.Add(
                (int)Command.ReadResponse << 8
                | (int)SingleReadResponse.DataAccessError,
                "data-access-error");
        }

        /// <summary>
        /// Adds logical-name get, set, action and access service element names to the tag table.
        /// </summary>
        /// <param name="type">The XML dialect used to format element names.</param>
        /// <param name="list">The tag-name lookup table to populate or use for XML conversion.</param>
        internal static void GetLnTags(TranslatorOutputType type, SortedList<int, string> list)
        {
            GXDLMSTranslator.AddTag(list, Command.GetRequest, "get-request");
            list.Add((int)Command.GetRequest << 8 | (int)GetCommandType.Normal,
                     "get-request-normal");
            list.Add((int)Command.GetRequest << 8 | (int)GetCommandType.NextDataBlock,
                     "get-request-next");
            list.Add((int)Command.GetRequest << 8 | (int)GetCommandType.WithList,
                     "get-request-with-list");
            GXDLMSTranslator.AddTag(list, Command.SetRequest, "set-request");
            list.Add((int)Command.SetRequest << 8 | (int)SetRequestType.Normal,
                     "set-request-normal");
            list.Add((int)Command.SetRequest << 8 | (int)SetRequestType.FirstDataBlock,
                     "set-request-first-data-block");
            list.Add((int)Command.SetRequest << 8 | (int)SetRequestType.WithDataBlock,
                     "set-request-with-data-block");
            list.Add((int)Command.SetRequest << 8 | (int)SetRequestType.WithList,
                     "set-request-with-list");
            GXDLMSTranslator.AddTag(list, Command.MethodRequest,
                                    "action-request");
            list.Add((int)Command.MethodRequest << 8 | (int)ActionRequestType.Normal,
                     "action-request-normal");
            list.Add((int)Command.MethodRequest << 8 | (int)ActionRequestType.NextBlock,
                     "action-request-next-pblock");
            list.Add((int)Command.MethodRequest << 8 | (int)ActionRequestType.WithList,
                     "action-request-with-list");
            list.Add((int)Command.MethodRequest << 8 | (int)ActionRequestType.WithFirstBlock,
                     "action-request-with-first-block");
            list.Add((int)Command.MethodRequest << 8 | (int)ActionRequestType.WithListAndFirstBlock,
                     "action-request-with-list-and-first-block");
            list.Add((int)Command.MethodRequest << 8 | (int)ActionRequestType.WithBlock,
                     "action-request-with-list-and-block");
            GXDLMSTranslator.AddTag(list, Command.MethodResponse,
                                    "action-response");
            list.Add((int)Command.MethodResponse << 8 | (int)ActionResponseType.Normal,
                     "action-response-normal");
            list.Add((int)Command.MethodResponse << 8 | (int)ActionResponseType.WithBlock,
                     "action-response-with-pblock");
            list.Add((int)Command.MethodResponse << 8 | (int)ActionResponseType.WithList,
                     "action-response-with-list");
            list.Add((int)Command.MethodResponse << 8 | (int)ActionResponseType.NextBlock,
                     "action-response-next-pblock");
            list.Add((int)TranslatorTags.SingleResponse, "single-response");
            list.Add((int)Command.DataNotificationConfirm, "data-notification-confirm");
            list.Add((int)Command.DataNotification, "data-notification");
            list.Add((int)Command.GetResponse, "get-response");
            list.Add((int)Command.GetResponse << 8 | (int)GetCommandType.Normal, "get-response-normal");
            list.Add((int)Command.GetResponse << 8 | (int)GetCommandType.NextDataBlock, "get-response-with-data-block");
            list.Add((int)Command.GetResponse << 8 | (int)GetCommandType.WithList, "get-response-with-list");
            GXDLMSTranslator.AddTag(list, Command.SetResponse, "set-response");
            list.Add((int)Command.SetResponse << 8 | (int)SetResponseType.Normal, "set-response-normal");
            list.Add((int)Command.SetResponse << 8 | (int)SetResponseType.DataBlock,
                     "set-response-datablock");
            list.Add((int)Command.SetResponse << 8 | (int)SetResponseType.LastDataBlock,
                     "set-response-with-last-data-block");
            list.Add((int)Command.SetResponse << 8 | (int)SetResponseType.WithList,
                     "set-response-with-list");

            GXDLMSTranslator.AddTag(list, Command.AccessRequest,
                                    "access-request");
            list.Add((int)Command.AccessRequest << 8 | (int)AccessServiceCommandType.Get,
                     "access-request-get");
            list.Add((int)Command.AccessRequest << 8 | (int)AccessServiceCommandType.Set,
                     "access-request-set");
            list.Add((int)
                     Command.AccessRequest << 8 | (int)AccessServiceCommandType.Action,
                     "access-request-action");
            GXDLMSTranslator.AddTag(list, Command.AccessResponse,
                                    "access-response");
            list.Add((int)Command.AccessResponse << 8 | (int)AccessServiceCommandType.Get,
                     "access-response-get");
            list.Add((int)Command.AccessResponse << 8 | (int)AccessServiceCommandType.Set,
                     "access-response-set");
            list.Add((int)Command.AccessResponse << 8 | (int)AccessServiceCommandType.Action,
                     "access-response-action");

            list.Add((int)TranslatorTags.AccessRequestBody, "access-request-body");
            list.Add((int)TranslatorTags.ListOfAccessRequestSpecification,
                     "access-request-specification");
            list.Add((int)TranslatorTags.AccessRequestSpecification,
                     "Access-Request-Specification");
            list.Add((int)TranslatorTags.AccessRequestListOfData,
                     "access-request-list-of-data");

            list.Add((int)TranslatorTags.AccessResponseBody, "access-response-body");
            list.Add((int)TranslatorTags.ListOfAccessResponseSpecification,
                     "access-response-specification");
            list.Add((int)TranslatorTags.AccessResponseSpecification,
                     "Access-Response-Specification");
            list.Add((int)TranslatorTags.AccessResponseListOfData,
                     "access-response-list-of-data");

            list.Add((int)TranslatorTags.Service, "service");
            list.Add((int)TranslatorTags.ServiceError, "service-error");
            GXDLMSTranslator.AddTag(list, Command.GeneralBlockTransfer, "general-block-transfer");
            GXDLMSTranslator.AddTag(list, Command.GatewayRequest, "gateway-request");
            GXDLMSTranslator.AddTag(list, Command.GatewayResponse, "gateway-response");
        }

        /// <summary>
        /// Adds PLC management service element names to the tag table.
        /// </summary>
        ///
        /// <param name="list">The tag-name lookup table to populate or use for XML conversion.</param>
        internal static void GetPlcTags(SortedList<int, string> list)
        {
            GXDLMSTranslator.AddTag(list, Command.DiscoverRequest, "discover-request");
            GXDLMSTranslator.AddTag(list, Command.DiscoverReport, "discover-report");
            GXDLMSTranslator.AddTag(list, Command.RegisterRequest, "register-request");
            GXDLMSTranslator.AddTag(list, Command.PingRequest, "ping-request");
            GXDLMSTranslator.AddTag(list, Command.PingResponse, "ping-response");
        }

        /// <summary>
        /// Adds globally ciphered service element names to the tag table.
        /// </summary>
        /// <param name="type">The XML dialect used to format element names.</param>
        /// <param name="list">The tag-name lookup table to populate or use for XML conversion.</param>
        internal static void GetGloTags(TranslatorOutputType type, SortedList<int, string> list)
        {
            GXDLMSTranslator.AddTag(list, Command.GloInitiateRequest, "glo-initiate-request");
            GXDLMSTranslator.AddTag(list, Command.GloInitiateResponse, "glo-initiate-response");
            GXDLMSTranslator.AddTag(list, Command.GloGetRequest, "glo-get-request");
            GXDLMSTranslator.AddTag(list, Command.GloGetResponse, "glo-get-response");
            GXDLMSTranslator.AddTag(list, Command.GloSetRequest, "glo-set-request");
            GXDLMSTranslator.AddTag(list, Command.GloSetResponse, "glo-set-response");
            GXDLMSTranslator.AddTag(list, Command.GloMethodRequest, "glo-action-request");
            GXDLMSTranslator.AddTag(list, Command.GloMethodResponse, "glo-action-response");
            GXDLMSTranslator.AddTag(list, Command.GloReadRequest, "glo-read-request");
            GXDLMSTranslator.AddTag(list, Command.GloReadResponse, "glo-read-response");
            GXDLMSTranslator.AddTag(list, Command.GloWriteRequest, "glo-write-request");
            GXDLMSTranslator.AddTag(list, Command.GloWriteResponse, "glo-write-response");
            GXDLMSTranslator.AddTag(list, Command.GeneralGloCiphering, "general-glo-ciphering");
            GXDLMSTranslator.AddTag(list, Command.GloConfirmedServiceError, "glo-confirmed-service-error");
        }

        /// <summary>
        /// Adds dedicated-key ciphered service element names to the tag table.
        /// </summary>
        /// <param name="type">The XML dialect used to format element names.</param>
        /// <param name="list">The tag-name lookup table to populate or use for XML conversion.</param>
        internal static void GetDedTags(TranslatorOutputType type, SortedList<int, string> list)
        {
            GXDLMSTranslator.AddTag(list, Command.DedInitiateRequest, "ded-initiate-request");
            GXDLMSTranslator.AddTag(list, Command.DedInitiateResponse, "ded-initiate-response");
            GXDLMSTranslator.AddTag(list, Command.DedGetRequest, "ded-get-request");
            GXDLMSTranslator.AddTag(list, Command.DedGetResponse, "ded-get-response");
            GXDLMSTranslator.AddTag(list, Command.DedSetRequest, "ded-set-request");
            GXDLMSTranslator.AddTag(list, Command.DedSetResponse, "ded-set-response");
            GXDLMSTranslator.AddTag(list, Command.DedMethodRequest, "ded-action-request");
            GXDLMSTranslator.AddTag(list, Command.DedMethodResponse, "ded-action-response");
            GXDLMSTranslator.AddTag(list, Command.GeneralDedCiphering, "general-ded-ciphering");
            GXDLMSTranslator.AddTag(list, Command.DedConfirmedServiceError, "ded-confirmed-service-error");
            GXDLMSTranslator.AddTag(list, Command.GeneralCiphering, "general-ciphering");
            GXDLMSTranslator.AddTag(list, Command.GeneralSigning, "general-signing");
        }

        /// <summary>
        /// Adds framing, descriptor and data-container element names to the tag table.
        /// </summary>
        /// <param name="type">The XML dialect used to format element names.</param>
        /// <param name="list">The tag-name lookup table to populate or use for XML conversion.</param>
        internal static void GetTranslatorTags(TranslatorOutputType type, SortedList<int, string> list)
        {
            GXDLMSTranslator.AddTag(list, TranslatorTags.Wrapper, "Wrapper");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Hdlc, "Hdlc");
            GXDLMSTranslator.AddTag(list, TranslatorTags.PduDlms, "xDLMS-APDU");
            GXDLMSTranslator.AddTag(list, TranslatorTags.PduCse, "aCSE-APDU");
            GXDLMSTranslator.AddTag(list, TranslatorTags.TargetAddress,
                                    "TargetAddress");
            GXDLMSTranslator.AddTag(list, TranslatorTags.SourceAddress,
                                    "SourceAddress");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorTags.ListOfVariableAccessSpecification,
                                    "variable-access-specification");
            GXDLMSTranslator.AddTag(list, TranslatorTags.ListOfData,
                                    "list-of-data");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Success, "Success");
            GXDLMSTranslator.AddTag(list, TranslatorTags.DataAccessError,
                                    "data-access-result");
            GXDLMSTranslator.AddTag(list, TranslatorTags.AttributeDescriptor,
                                    "cosem-attribute-descriptor");
            GXDLMSTranslator.AddTag(list, TranslatorTags.ClassId, "class-id");
            GXDLMSTranslator.AddTag(list, TranslatorTags.InstanceId,
                                    "instance-id");
            GXDLMSTranslator.AddTag(list, TranslatorTags.AttributeId,
                                    "attribute-id");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorTags.MethodInvocationParameters,
                                    "method-invocation-parameters");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Selector, "selector");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Parameter, "parameter");
            GXDLMSTranslator.AddTag(list, TranslatorTags.LastBlock, "last-block");
            GXDLMSTranslator.AddTag(list, TranslatorTags.BlockNumber,
                                    "block-number");
            GXDLMSTranslator.AddTag(list, TranslatorTags.RawData, "raw-data");
            GXDLMSTranslator.AddTag(list, TranslatorTags.MethodDescriptor,
                                    "cosem-method-descriptor");
            GXDLMSTranslator.AddTag(list, TranslatorTags.MethodId, "method-id");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Result, "result");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Pblock, "pblock");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Content, "content");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Signature, "signature");
            GXDLMSTranslator.AddTag(list, TranslatorTags.ReturnParameters,
                                    "return-parameters");
            GXDLMSTranslator.AddTag(list, TranslatorTags.AccessSelection,
                                    "access-selection");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Value, "value");
            GXDLMSTranslator.AddTag(list, TranslatorTags.AccessSelector,
                                    "access-selector");
            GXDLMSTranslator.AddTag(list, TranslatorTags.AccessParameters,
                                    "access-parameters");
            GXDLMSTranslator.AddTag(list, TranslatorTags.AttributeDescriptorList,
                                    "attribute-descriptor-list");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorTags.AttributeDescriptorWithSelection,
                                    "Cosem-Attribute-Descriptor-With-Selection");
            GXDLMSTranslator.AddTag(list, TranslatorTags.ReadDataBlockAccess,
                                    "ReadDataBlockAccess");
            GXDLMSTranslator.AddTag(list, TranslatorTags.WriteDataBlockAccess,
                                    "WriteDataBlockAccess");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Data, "data");
            GXDLMSTranslator.AddTag(list, TranslatorTags.InvokeId,
                                    "invoke-id-and-priority");
            GXDLMSTranslator.AddTag(list, TranslatorTags.LongInvokeId,
                                    "long-invoke-id-and-priority");
            GXDLMSTranslator.AddTag(list, TranslatorTags.DateTime, "date-time");
            GXDLMSTranslator.AddTag(list, TranslatorTags.CurrentTime, "current-time");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Time, "time");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Reason, "Reason");
            GXDLMSTranslator.AddTag(list,
                                    TranslatorTags.VariableAccessSpecification,
                                    "Variable-Access-Specification");
            GXDLMSTranslator.AddTag(list, TranslatorTags.Choice, "CHOICE");
            GXDLMSTranslator.AddTag(list, TranslatorTags.NotificationBody, "notification-body");
            GXDLMSTranslator.AddTag(list, TranslatorTags.DataValue, "data-value");
            GXDLMSTranslator.AddTag(list, TranslatorTags.InitiateError, "initiateError");
            GXDLMSTranslator.AddTag(list, TranslatorTags.CipheredService, "ciphered-content");
            GXDLMSTranslator.AddTag(list, TranslatorTags.SystemTitle, "system-title");
            GXDLMSTranslator.AddTag(list, TranslatorTags.DataBlock, "DataBlock");
            GXDLMSTranslator.AddTag(list, TranslatorTags.TransactionId, "TransactionId");
            GXDLMSTranslator.AddTag(list, TranslatorTags.OriginatorSystemTitle, "OriginatorSystemTitle");
            GXDLMSTranslator.AddTag(list, TranslatorTags.RecipientSystemTitle, "RecipientSystemTitle");
            GXDLMSTranslator.AddTag(list, TranslatorTags.OtherInformation, "OtherInformation");
            GXDLMSTranslator.AddTag(list, TranslatorTags.KeyInfo, "KeyInfo");
            GXDLMSTranslator.AddTag(list, TranslatorTags.CipheredContent, "CipheredContent");
            GXDLMSTranslator.AddTag(list, TranslatorTags.AgreedKey, "AgreedKey");
            GXDLMSTranslator.AddTag(list, TranslatorTags.KeyParameters, "KeyParameters");
            GXDLMSTranslator.AddTag(list, TranslatorTags.KeyCipheredData, "KeyCipheredData");
            GXDLMSTranslator.AddTag(list, TranslatorTags.AttributeValue, "attribute-value");
            GXDLMSTranslator.AddTag(list, TranslatorTags.MaxInfoRX, "MaxInfoRX");
            GXDLMSTranslator.AddTag(list, TranslatorTags.MaxInfoTX, "MaxInfoTX");
            GXDLMSTranslator.AddTag(list, TranslatorTags.WindowSizeRX, "WindowSizeRX");
            GXDLMSTranslator.AddTag(list, TranslatorTags.WindowSizeTX, "WindowSizeTX");
            GXDLMSTranslator.AddTag(list, TranslatorTags.ValueList, "value-list");
            GXDLMSTranslator.AddTag(list, TranslatorTags.DataAccessResult, "data-access-result");
            GXDLMSTranslator.AddTag(list, TranslatorTags.BlockControl, "block-control");
            GXDLMSTranslator.AddTag(list, TranslatorTags.BlockNumberAck, "block-number-ack");
            GXDLMSTranslator.AddTag(list, TranslatorTags.BlockData, "block-data");
            GXDLMSTranslator.AddTag(list, TranslatorTags.ContentsDescription, "contents-description");
            GXDLMSTranslator.AddTag(list, TranslatorTags.ArrayContents, "array-contents");
            GXDLMSTranslator.AddTag(list, TranslatorTags.NetworkId, "network-id");
            GXDLMSTranslator.AddTag(list, TranslatorTags.PhysicalDeviceAddress, "physical-device-address");
            GXDLMSTranslator.AddTag(list, TranslatorTags.ProtocolVersion, "protocol-version");
            GXDLMSTranslator.AddTag(list, TranslatorTags.CalledAPTitle, "called-ap-title");
            GXDLMSTranslator.AddTag(list, TranslatorTags.CalledAPInvocationId, "called-ap-invocation-id");
            GXDLMSTranslator.AddTag(list, TranslatorTags.CalledAEInvocationId, "called-ae-invocation-id");
            GXDLMSTranslator.AddTag(list, TranslatorTags.CallingApInvocationId, "calling-ap-invocation-id");
            GXDLMSTranslator.AddTag(list, TranslatorTags.CalledAEQualifier, "called-ae-qualifier");
        }

        /// <summary>
        /// Adds the XML element names for DLMS data types to the translator tag table.
        /// </summary>
        /// <param name="list">The destination collection to populate.</param>
        public static void GetDataTypeTags(SortedList<int, string> list)
        {
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.None,
                     "null-data");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Array,
                     "array");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Bcd, "bcd");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.BitString,
                     "bit-string");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Boolean,
                     "boolean");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.CompactArray,
                     "compact-array");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Date, "date");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.DateTime,
                     "date-time");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Enum, "enum");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Float32,
                     "float32");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Float64,
                     "float64,");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Int16, "long");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Int32,
                     "double-long");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Int64,
                     "long64");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Int8,
                     "integer");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.OctetString,
                     "octet-string");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.String,
                     "visible-string");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.StringUTF8,
                     "utf8-string");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Structure,
                     "structure");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.Time, "time");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.UInt16,
                     "long-unsigned");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.UInt32,
                     "double-long-unsigned");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.UInt64,
                     "long64-unsigned");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.UInt8,
                     "unsigned");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.DeltaInt8, "integer-delta");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.DeltaInt16, "long-integer-delta");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.DeltaInt32, "double-long-integer-delta");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.DeltaUInt8, "unsigned-delta");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.DeltaUInt16, "long-unsigned-delta");
            list.Add(GXDLMS.DataTypeOffset + (int)DataType.DeltaUInt32, "double-long-unsigned-delta");
        }

        /// <summary>
        /// Formats a DLMS data-access error code using the selected XML dialect.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The XML name corresponding to the protocol value.</returns>
        public static String ErrorCodeToString(ErrorCode value)
        {
            String str;
            switch (value)
            {
                case ErrorCode.AccessViolated:
                    str = "scope-of-access-violated";
                    break;
                case ErrorCode.DataBlockNumberInvalid:
                    str = "data-block-number-invalid";
                    break;
                case ErrorCode.DataBlockUnavailable:
                    str = "data-block-unavailable";
                    break;
                case ErrorCode.HardwareFault:
                    str = "hardware-fault";
                    break;
                case ErrorCode.InconsistentClass:
                    str = "object-class-inconsistent";
                    break;
                case ErrorCode.LongGetOrReadAborted:
                    str = "long-Get-aborted";
                    break;
                case ErrorCode.LongSetOrWriteAborted:
                    str = "long-set-aborted";
                    break;
                case ErrorCode.NoLongGetOrReadInProgress:
                    str = "no-long-Get-in-progress";
                    break;
                case ErrorCode.NoLongSetOrWriteInProgress:
                    str = "no-long-set-in-progress";
                    break;
                case ErrorCode.Ok:
                    str = "success";
                    break;
                case ErrorCode.OtherReason:
                    str = "other-reason";
                    break;
                case ErrorCode.ReadWriteDenied:
                    str = "read-write-denied";
                    break;
                case ErrorCode.TemporaryFailure:
                    str = "temporary-failure";
                    break;
                case ErrorCode.UnavailableObject:
                    str = "object-unavailable";
                    break;
                case ErrorCode.UndefinedObject:
                    str = "object-undefined";
                    break;
                case ErrorCode.UnmatchedType:
                    str = "type-unmatched";
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Error code: " + value);
            }
            return str;
        }

        /// <summary>
        /// Parses an XML data-access error name into its DLMS error code.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The protocol value corresponding to the XML name.</returns>
        public static ErrorCode ValueOfErrorCode(String value)
        {
            ErrorCode v;
            if (string.Compare("scope-of-access-violated", value, true) == 0)
            {
                v = ErrorCode.AccessViolated;
            }
            else if (string.Compare("data-block-number-invalid", value, true) == 0)
            {
                v = ErrorCode.DataBlockNumberInvalid;
            }
            else if (string.Compare("data-block-unavailable", value, true) == 0)
            {
                v = ErrorCode.DataBlockUnavailable;
            }
            else if (string.Compare("hardware-fault", value, true) == 0)
            {
                v = ErrorCode.HardwareFault;
            }
            else if (string.Compare("object-class-inconsistent", value, true) == 0)
            {
                v = ErrorCode.InconsistentClass;
            }
            else if (string.Compare("long-Get-aborted", value, true) == 0)
            {
                v = ErrorCode.LongGetOrReadAborted;
            }
            else if (string.Compare("long-set-aborted", value, true) == 0)
            {
                v = ErrorCode.LongSetOrWriteAborted;
            }
            else if (string.Compare("no-long-Get-in-progress", value, true) == 0)
            {
                v = ErrorCode.NoLongGetOrReadInProgress;
            }
            else if (string.Compare("no-long-set-in-progress", value, true) == 0)
            {
                v = ErrorCode.NoLongSetOrWriteInProgress;
            }
            else if (string.Compare("success", value, true) == 0)
            {
                v = ErrorCode.Ok;
            }
            else if (string.Compare("other-reason", value, true) == 0)
            {
                v = ErrorCode.OtherReason;
            }
            else if (string.Compare("read-write-denied", value, true) == 0)
            {
                v = ErrorCode.ReadWriteDenied;
            }
            else if (string.Compare("temporary-failure", value, true) == 0)
            {
                v = ErrorCode.TemporaryFailure;
            }
            else if (string.Compare("object-unavailable", value, true) == 0)
            {
                v = ErrorCode.UnavailableObject;
            }
            else if (string.Compare("object-undefined", value, true) == 0)
            {
                v = ErrorCode.UndefinedObject;
            }
            else if (string.Compare("type-unmatched", value, true) == 0)
            {
                v = ErrorCode.UnmatchedType;
            }
            else
            {
                throw new ArgumentOutOfRangeException("Error code: " + value);
            }
            return v;
        }

        /// <summary>
        /// Builds the XML name table for service errors values.
        /// </summary>
        /// <returns>The mapping from protocol enumeration values to XML names.</returns>
        private static Dictionary<ServiceError, String> GetServiceErrors()
        {
            Dictionary<ServiceError, String> list = new Dictionary<ServiceError, String>();
            list.Add(ServiceError.ApplicationReference, "application-reference");
            list.Add(ServiceError.HardwareResource, "hardware-resource");
            list.Add(ServiceError.VdeStateError, "vde-state-error");
            list.Add(ServiceError.Service, "service");
            list.Add(ServiceError.Definition, "definition");
            list.Add(ServiceError.Access, "access");
            list.Add(ServiceError.Initiate, "initiate");
            list.Add(ServiceError.LoadDataSet, "load-data-set");
            list.Add(ServiceError.Task, "task");
            return list;
        }

        /// <summary>
        /// Builds the XML name table for application reference values.
        /// </summary>
        /// <returns>The mapping from protocol enumeration values to XML names.</returns>
        static Dictionary<ApplicationReference, String> GetApplicationReference()
        {
            Dictionary<ApplicationReference, String> list =
                new Dictionary<ApplicationReference, String>();
            list.Add(ApplicationReference.ApplicationContextUnsupported,
                     "application-context-unsupported");
            list.Add(ApplicationReference.ApplicationReferenceInvalid,
                     "application-reference-invalid");
            list.Add(ApplicationReference.ApplicationUnreachable,
                     "application-unreachable");
            list.Add(ApplicationReference.DecipheringError, "deciphering-error");
            list.Add(ApplicationReference.Other, "other");
            list.Add(ApplicationReference.ProviderCommunicationError,
                     "provider-communication-error");
            list.Add(ApplicationReference.TimeElapsed, "time-elapsed");
            return list;
        }

        /// <summary>
        /// Builds the XML name table for hardware resource values.
        /// </summary>
        /// <returns>The mapping from protocol enumeration values to XML names.</returns>
        static Dictionary<HardwareResource, String> GetHardwareResource()
        {
            Dictionary<HardwareResource, String> list =
                new Dictionary<HardwareResource, String>();
            list.Add(HardwareResource.MassStorageUnavailable,
                     "mass-storage-unavailable");
            list.Add(HardwareResource.MemoryUnavailable, "memory-unavailable");
            list.Add(HardwareResource.Other, "other");
            list.Add(HardwareResource.OtherResourceUnavailable,
                     "other-resource-unavailable");
            list.Add(HardwareResource.ProcessorResourceUnavailable,
                     "processor-resource-unavailable");
            return list;
        }

        /// <summary>
        /// Builds the XML name table for vde state error values.
        /// </summary>
        /// <returns>The mapping from protocol enumeration values to XML names.</returns>
        static Dictionary<VdeStateError, String> GetVdeStateError()
        {
            Dictionary<VdeStateError, String> list = new Dictionary<VdeStateError, String>();
            list.Add(VdeStateError.LoadingDataSet, "loading-data-set");
            list.Add(VdeStateError.NoDlmsContext, "no-dlms-context");
            list.Add(VdeStateError.Other, "other");
            list.Add(VdeStateError.StatusInoperable, "status-inoperable");
            list.Add(VdeStateError.StatusNochange, "status-nochange");
            return list;
        }

        /// <summary>
        /// Builds the XML name table for service values.
        /// </summary>
        /// <returns>The mapping from protocol enumeration values to XML names.</returns>
        static Dictionary<Service, String> GetService()
        {
            Dictionary<Service, String> list = new Dictionary<Service, String>();
            list.Add(Service.Other, "other");
            list.Add(Service.PduSize, "pdu-size");
            list.Add(Service.Unsupported, "service-unsupported");
            return list;
        }

        /// <summary>
        /// Builds the XML name table for definition values.
        /// </summary>
        /// <returns>The mapping from protocol enumeration values to XML names.</returns>
        static Dictionary<Definition, String> GetDefinition()
        {
            Dictionary<Definition, String> list = new Dictionary<Definition, String>();
            list.Add(Definition.ObjectAttributeInconsistent,
                     "object-attribute-inconsistent");
            list.Add(Definition.ObjectClassInconsistent,
                     "object-class-inconsistent");
            list.Add(Definition.ObjectUndefined, "object-undefined");
            list.Add(Definition.Other, "other");
            return list;
        }

        /// <summary>
        /// Builds the XML name table for access values.
        /// </summary>
        /// <returns>The mapping from protocol enumeration values to XML names.</returns>
        static Dictionary<Access, String> GetAccess()
        {
            Dictionary<Access, String> list = new Dictionary<Access, String>();
            list.Add(Access.HardwareFault, "hardware-fault");
            list.Add(Access.ObjectAccessInvalid, "object-access-violated");
            list.Add(Access.ObjectUnavailable, "object-unavailable");
            list.Add(Access.Other, "other");
            list.Add(Access.ScopeOfAccessViolated, "scope-of-access-violated");
            return list;
        }

        /// <summary>
        /// Builds the XML name table for initiate values.
        /// </summary>
        /// <returns>The mapping from protocol enumeration values to XML names.</returns>
        static Dictionary<Initiate, String> GetInitiate()
        {
            Dictionary<Initiate, String> list = new Dictionary<Initiate, String>();
            list.Add(Initiate.DlmsVersionTooLow, "dlms-version-too-low");
            list.Add(Initiate.IncompatibleConformance, "incompatible-conformance");
            list.Add(Initiate.Other, "other");
            list.Add(Initiate.PduSizeTooShort, "pdu-size-too-short");
            list.Add(Initiate.RefusedByTheVDEHandler,
                     "refused-by-the-VDE-Handler");
            return list;
        }

        /// <summary>
        /// Builds the XML name table for load data set values.
        /// </summary>
        /// <returns>The mapping from protocol enumeration values to XML names.</returns>
        static Dictionary<LoadDataSet, String> GetLoadDataSet()
        {
            Dictionary<LoadDataSet, String> list = new Dictionary<LoadDataSet, String>();
            list.Add(LoadDataSet.DatasetNotReady, "data-set-not-ready");
            list.Add(LoadDataSet.DatasetSizeTooLarge, "dataset-size-too-large");
            list.Add(LoadDataSet.InterpretationFailure, "interpretation-failure");
            list.Add(LoadDataSet.NotAwaitedSegment, "not-awaited-segment");
            list.Add(LoadDataSet.NotLoadable, "not-loadable");
            list.Add(LoadDataSet.Other, "other");
            list.Add(LoadDataSet.PrimitiveOutOfSequence,
                     "primitive-out-of-sequence");
            list.Add(LoadDataSet.StorageFailure, "storage-failure");
            return list;
        }

        /// <summary>
        /// Builds the XML name table for task values.
        /// </summary>
        /// <returns>The mapping from protocol enumeration values to XML names.</returns>
        static Dictionary<Task, String> GetTask()
        {
            Dictionary<Task, String> list = new Dictionary<Task, String>();
            list.Add(Task.NoRemoteControl, "no-remote-control");
            list.Add(Task.Other, "other");
            list.Add(Task.TiRunning, "ti-running");
            list.Add(Task.TiStopped, "ti-stopped");
            list.Add(Task.TiUnusable, "ti-unusable");
            return list;
        }

        /// <summary>
        /// Formats an error detail using the naming table for its service-error category.
        /// </summary>
        /// <param name="error">The service-error category selecting the detail naming table.</param>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The XML name corresponding to the protocol value.</returns>
        internal static String GetServiceErrorValue(ServiceError error,
                byte value)
        {
            switch (error)
            {
                case ServiceError.ApplicationReference:
                    return GetApplicationReference()
                           [(ApplicationReference)value];
                case ServiceError.HardwareResource:
                    return GetHardwareResource()[(HardwareResource)value];
                case ServiceError.VdeStateError:
                    return GetVdeStateError()[(VdeStateError)value];
                case ServiceError.Service:
                    return GetService()[(Service)value];
                case ServiceError.Definition:
                    return GetDefinition()[(Definition)value];
                case ServiceError.Access:
                    return GetAccess()[(Access)value];
                case ServiceError.Initiate:
                    return GetInitiate()[(Initiate)value];
                case ServiceError.LoadDataSet:
                    return GetLoadDataSet()[(LoadDataSet)value];
                case ServiceError.Task:
                    return GetTask()[(Task)value];
                case ServiceError.OtherError:
                    return value.ToString();
                default:
                    break;
            }
            return "";
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="error">Service error enumeration value.</param>
        /// <returns>Service error standard XML tag.</returns>
        internal static String ServiceErrorToString(ServiceError error)
        {
            return GetServiceErrors()[error];
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="value">Service error standard XML tag.</param>
        /// <returns>Service error enumeration value.</returns>
        internal static ServiceError GetServiceError(String value)
        {
            foreach (var it in GetServiceErrors())
            {
                if (string.Compare(value, it.Value, true) == 0)
                {
                    return it.Key;
                }
            }
            throw new ArgumentException();
        }

        /// <summary>
        /// Parses an XML name in the application reference category.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The numeric protocol value associated with the XML name.</returns>
        private static int GetApplicationReference(String value)
        {
            int ret = -1;
            foreach (var it in GetApplicationReference())
            {
                if (string.Compare(value, it.Value, true) == 0)
                {
                    ret = (int)it.Key;
                    break;
                }
            }
            if (ret == -1)
            {
                throw new ArgumentException();
            }
            return ret;
        }

        /// <summary>
        /// Parses an XML name in the hardware resource category.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The numeric protocol value associated with the XML name.</returns>
        private static int GetHardwareResource(String value)
        {
            int ret = -1;
            foreach (var it in GetHardwareResource())
            {
                if (string.Compare(value, it.Value, true) == 0)
                {
                    ret = (int)it.Key;
                    break;
                }
            }
            if (ret == -1)
            {
                throw new ArgumentException();
            }
            return ret;
        }

        /// <summary>
        /// Parses an XML name in the vde state error category.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The numeric protocol value associated with the XML name.</returns>
        private static int GetVdeStateError(String value)
        {
            int ret = -1;
            foreach (var it in GetVdeStateError())
            {
                if (string.Compare(value, it.Value, true) == 0)
                {
                    ret = (int)it.Key;
                    break;
                }
            }
            if (ret == -1)
            {
                throw new ArgumentException();
            }
            return ret;
        }

        /// <summary>
        /// Parses an XML name in the service category.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The numeric protocol value associated with the XML name.</returns>
        private static int GetService(String value)
        {
            int ret = -1;
            foreach (var it in GetService())
            {
                if (string.Compare(value, it.Value, true) == 0)
                {
                    ret = (int)it.Key;
                    break;
                }
            }
            if (ret == -1)
            {
                throw new ArgumentException();
            }
            return ret;
        }

        /// <summary>
        /// Parses an XML name in the definition category.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The numeric protocol value associated with the XML name.</returns>
        private static int GetDefinition(String value)
        {
            int ret = -1;
            foreach (var it in GetDefinition())
            {
                if (string.Compare(value, it.Value, true) == 0)
                {
                    ret = (int)it.Key;
                    break;
                }
            }
            if (ret == -1)
            {
                throw new ArgumentException();
            }
            return ret;
        }

        /// <summary>
        /// Parses an XML name in the access category.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The numeric protocol value associated with the XML name.</returns>
        private static int GetAccess(String value)
        {
            int ret = -1;
            foreach (var it in GetAccess())
            {
                if (string.Compare(value, it.Value, true) == 0)
                {
                    ret = (int)it.Key;
                    break;
                }
            }
            if (ret == -1)
            {
                throw new ArgumentException();
            }
            return ret;
        }

        /// <summary>
        /// Parses an XML name in the initiate category.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The numeric protocol value associated with the XML name.</returns>
        private static int GetInitiate(String value)
        {
            int ret = -1;
            foreach (var it in GetInitiate())
            {
                if (string.Compare(value, it.Value, true) == 0)
                {
                    ret = (int)it.Key;
                    break;
                }
            }
            if (ret == -1)
            {
                throw new ArgumentException();
            }
            return ret;
        }

        /// <summary>
        /// Parses an XML name in the load data set category.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The numeric protocol value associated with the XML name.</returns>
        private static int GetLoadDataSet(String value)
        {
            int ret = -1;
            foreach (var it in GetLoadDataSet())
            {
                if (string.Compare(value, it.Value, true) == 0)
                {
                    ret = (int)it.Key;
                    break;
                }
            }
            if (ret == -1)
            {
                throw new ArgumentException();
            }
            return ret;
        }

        /// <summary>
        /// Parses an XML name in the task category.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The numeric protocol value associated with the XML name.</returns>
        private static int GetTask(String value)
        {
            int ret = -1;
            foreach (var it in GetTask())
            {
                if (string.Compare(value, it.Value, true) == 0)
                {
                    ret = (int)it.Key;
                    break;
                }
            }
            if (ret == -1)
            {
                throw new ArgumentException();
            }
            return ret;
        }

        /// <summary>
        /// Parses an XML error-detail name within the specified service-error category.
        /// </summary>
        /// <param name="serviceError">The service-error category selecting the detail naming table.</param>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The protocol value corresponding to the XML name.</returns>
        internal static byte GetError(ServiceError serviceError, String value)
        {
            int ret = 0;
            switch (serviceError)
            {
                case ServiceError.ApplicationReference:
                    ret = GetApplicationReference(value);
                    break;
                case ServiceError.HardwareResource:
                    ret = GetHardwareResource(value);
                    break;
                case ServiceError.VdeStateError:
                    ret = GetVdeStateError(value);
                    break;
                case ServiceError.Service:
                    ret = GetService(value);
                    break;
                case ServiceError.Definition:
                    ret = GetDefinition(value);
                    break;
                case ServiceError.Access:
                    ret = GetAccess(value);
                    break;
                case ServiceError.Initiate:
                    ret = GetInitiate(value);
                    break;
                case ServiceError.LoadDataSet:
                    ret = GetLoadDataSet(value);
                    break;
                case ServiceError.Task:
                    ret = GetTask(value);
                    break;
                case ServiceError.OtherError:
                    ret = int.Parse(value);
                    break;
                default:
                    break;
            }
            return (byte)ret;
        }

        /// <summary>
        /// Parses an XML conformance-bit name into its DLMS flag.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The protocol value corresponding to the XML name.</returns>
        internal static Conformance ValueOfConformance(string value)
        {
            Conformance ret;
            if (string.Compare("access", value, true) == 0)
            {
                ret = Conformance.Access;
            }
            else if (string.Compare("action", value, true) == 0)
            {
                ret = Conformance.Action;
            }
            else if (string.Compare("attribute0-supported-with-get", value, true) == 0)
            {
                ret = Conformance.Attribute0SupportedWithGet;
            }
            else if (string.Compare("attribute0-supported-with-set", value, true) == 0)
            {
                ret = Conformance.Attribute0SupportedWithSet;
            }
            else if (string.Compare("block-transfer-with-action", value, true) == 0)
            {
                ret = Conformance.BlockTransferWithAction;
            }
            else if (string.Compare("block-transfer-with-get-or-read", value, true) == 0)
            {
                ret = Conformance.BlockTransferWithGetOrRead;
            }
            else if (string.Compare("block-transfer-with-set-or-write", value, true) == 0)
            {
                ret = Conformance.BlockTransferWithSetOrWrite;
            }
            else if (string.Compare("data-notification", value, true) == 0)
            {
                ret = Conformance.DataNotification;
            }
            else if (string.Compare("event-notification", value, true) == 0)
            {
                ret = Conformance.EventNotification;
            }
            else if (string.Compare("general-block-transfer", value, true) == 0)
            {
                ret = Conformance.GeneralBlockTransfer;
            }
            else if (string.Compare("general-protection", value, true) == 0)
            {
                ret = Conformance.GeneralProtection;
            }
            else if (string.Compare("delta-value-encoding", value, true) == 0)
            {
                ret = Conformance.DeltaValueEncoding;
            }
            else if (string.Compare("get", value, true) == 0)
            {
                ret = Conformance.Get;
            }
            else if (string.Compare("information-report", value, true) == 0)
            {
                ret = Conformance.InformationReport;
            }
            else if (string.Compare("multiple-references", value, true) == 0)
            {
                ret = Conformance.MultipleReferences;
            }
            else if (string.Compare("parameterized-access", value, true) == 0)
            {
                ret = Conformance.ParameterizedAccess;
            }
            else if (string.Compare("priority-mgmt-supported", value, true) == 0)
            {
                ret = Conformance.PriorityMgmtSupported;
            }
            else if (string.Compare("read", value, true) == 0)
            {
                ret = Conformance.Read;
            }
            else if (string.Compare("reserved-seven", value, true) == 0)
            {
                ret = Conformance.ReservedSeven;
            }
            else if (string.Compare("reserved-zero", value, true) == 0)
            {
                ret = Conformance.ReservedZero;
            }
            else if (string.Compare("selective-access", value, true) == 0)
            {
                ret = Conformance.SelectiveAccess;
            }
            else if (string.Compare("set", value, true) == 0)
            {
                ret = Conformance.Set;
            }
            else if (string.Compare("unconfirmed-write", value, true) == 0)
            {
                ret = Conformance.UnconfirmedWrite;
            }
            else if (string.Compare("write", value, true) == 0)
            {
                ret = Conformance.Write;
            }
            else
            {
                throw new ArgumentOutOfRangeException(value);
            }
            return ret;
        }

        /// <summary>
        /// Formats an association release-response reason as its XML name.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The XML name corresponding to the protocol value.</returns>
        public static string ReleaseResponseReasonToString(ReleaseResponseReason value)
        {
            String str;
            switch (value)
            {
                case ReleaseResponseReason.Normal:
                    str = "Normal";
                    break;
                case ReleaseResponseReason.NotFinished:
                    str = "not-finished";
                    break;
                case ReleaseResponseReason.UserDefined:
                    str = "user-defined";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(value.ToString());
            }
            return str;
        }

        /// <summary>
        /// Parses an XML association release-response reason.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The protocol value corresponding to the XML name.</returns>
        public static ReleaseResponseReason ValueOfReleaseResponseReason(string value)
        {
            ReleaseResponseReason ret;
            if (string.Compare(value, "normal", true) == 0)
            {
                ret = ReleaseResponseReason.Normal;
            }
            else if (string.Compare(value, "not-finished", true) == 0)
            {
                ret = ReleaseResponseReason.NotFinished;
            }
            else if (string.Compare(value, "user-defined", true) == 0)
            {
                ret = ReleaseResponseReason.UserDefined;
            }
            else
            {
                throw new ArgumentOutOfRangeException(value);
            }
            return ret;
        }

        /// <summary>
        /// Formats an association release-request reason as its XML name.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The XML name corresponding to the protocol value.</returns>
        public static String ReleaseRequestReasonToString(ReleaseRequestReason value)
        {
            String str;
            switch (value)
            {
                case ReleaseRequestReason.Normal:
                    str = "normal";
                    break;
                case ReleaseRequestReason.Urgent:
                    str = "urgent";
                    break;
                case ReleaseRequestReason.UserDefined:
                    str = "user-defined";
                    break;
                default:
                    throw new ArgumentOutOfRangeException(value.ToString());
            }
            return str;
        }

        /// <summary>
        /// Parses an XML association release-request reason.
        /// </summary>
        /// <param name="value">The protocol value or XML name to convert using this dialect.</param>
        /// <returns>The protocol value corresponding to the XML name.</returns>
        public static ReleaseRequestReason ValueOfReleaseRequestReason(string value)
        {
            ReleaseRequestReason ret;
            if (string.Compare(value, "normal", true) == 0)
            {
                ret = ReleaseRequestReason.Normal;
            }
            else if (string.Compare(value, "urgent", true) == 0)
            {
                ret = ReleaseRequestReason.Urgent;
            }
            else if (string.Compare(value, "user-defined", true) == 0)
            {
                ret = ReleaseRequestReason.UserDefined;
            }
            else
            {
                throw new ArgumentOutOfRangeException(value);
            }
            return ret;
        }

        /// <summary>
        /// Gets state error description.
        /// </summary>
        /// <param name="error">State error enumerator value.</param>
        /// <returns>State error as an string.</returns>
        public static string StateErrorToString(ExceptionStateError error)
        {
            switch (error)
            {
                case ExceptionStateError.ServiceNotAllowed:
                    return "service-not-allowed";
                case ExceptionStateError.ServiceUnknown:
                    return "service-unknown";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        ///  Gets service error description.
        /// </summary>
        /// <param name="error">Service error enumerator value.</param>
        /// <returns>Service error as an string.</returns>
        public static string ExceptionServiceErrorToString(ExceptionServiceError error)
        {
            switch (error)
            {
                case ExceptionServiceError.OperationNotPossible:
                    return "operation-not-possible";
                case ExceptionServiceError.ServiceNotSupported:
                    return "service-not-supported";
                case ExceptionServiceError.OtherReason:
                    return "other-reason";
                case ExceptionServiceError.PduTooLong:
                    return "pdu-too-long";
                case ExceptionServiceError.DecipheringError:
                    return "deciphering-error";
                case ExceptionServiceError.InvocationCounterError:
                    return "invocation-counter-error";
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="value"> State error string value.</param>
        /// <returns>State error enum value.</returns>
        public static ExceptionStateError ValueofStateError(string value)
        {
            if ("service-not-allowed" == value)
            {
                return ExceptionStateError.ServiceNotAllowed;
            }
            if ("service-unknown" == value)
            {
                return ExceptionStateError.ServiceUnknown;
            }
            throw new ArgumentOutOfRangeException(value);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="value">Service error string value.</param>
        /// <returns>Service error enum value.</returns>
        public static ExceptionServiceError ValueOfExceptionServiceError(string value)
        {
            if ("operation-not-possible" == value)
            {
                return ExceptionServiceError.OperationNotPossible;
            }
            if ("service-not-supported" == value)
            {
                return ExceptionServiceError.ServiceNotSupported;
            }
            if ("other-reason" == value)
            {
                return ExceptionServiceError.OtherReason;
            }
            if ("pdu-too-long" == value)
            {
                return ExceptionServiceError.PduTooLong;
            }
            if ("deciphering-error" == value)
            {
                return ExceptionServiceError.DecipheringError;
            }
            if ("invocation-counter-error" == value)
            {
                return ExceptionServiceError.InvocationCounterError;
            }
            throw new ArgumentOutOfRangeException(value);
        }
    }
}