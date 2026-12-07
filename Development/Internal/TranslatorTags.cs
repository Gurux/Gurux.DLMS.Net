//
// --------------------------------------------------------------------------
//  Gurux Ltd
//
//
//
// Filename:        $HeadURL$
//
// Version:         $Revision$,
//                  $Date$
//                  $Author$
//
// Copyright (c) Gurux Ltd
//
//---------------------------------------------------------------------------
//
//  DESCRIPTION
//
// This file is a part of Gurux Device Framework.
//
// Gurux Device Framework is Open Source software; you can redistribute it
// and/or modify it under the terms of the GNU General Public License
// as published by the Free Software Foundation; version 2 of the License.
// Gurux Device Framework is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
// See the GNU General Public License for more details.
//
// More information of Gurux products: https://www.gurux.org
//
// This code is licensed under the GNU General Public License v2.
// Full text may be retrieved at http://www.gnu.org/licenses/gpl-2.0.txt
//---------------------------------------------------------------------------

namespace Gurux.DLMS
{
    /// <summary>
    /// Identifies frame, service and data elements in the translator XML tag tables.
    /// </summary>
    internal enum TranslatorTags
    {
        /// <summary>
        /// Identifies the XML element for the TCP/UDP wrapper frame container.
        /// </summary>
        Wrapper = 0xFF01,
        /// <summary>
        /// Identifies the XML element for the HDLC frame container.
        /// </summary>
        Hdlc,
        /// <summary>
        /// Identifies the XML element for the DLMS application PDU container.
        /// </summary>
        PduDlms,
        /// <summary>
        /// Identifies the XML element for the ACSE association-control PDU container.
        /// </summary>
        PduCse,
        /// <summary>
        /// Identifies the XML element for the destination address of the translated frame.
        /// </summary>
        TargetAddress,
        /// <summary>
        /// Identifies the XML element for the source address of the translated frame.
        /// </summary>
        SourceAddress,
        /// <summary>
        /// Identifies the XML element for the list of short-name variable access specifications.
        /// </summary>
        ListOfVariableAccessSpecification,
        /// <summary>
        /// Identifies the XML element for the list of typed DLMS data values.
        /// </summary>
        ListOfData,
        /// <summary>
        /// Identifies the XML element for a successful data-access result.
        /// </summary>
        Success,
        /// <summary>
        /// Identifies the XML element for a data-access error result.
        /// </summary>
        DataAccessError,
        /// <summary>
        /// Identifies the XML element for the class, instance and attribute identifiers of a COSEM attribute.
        /// </summary>
        AttributeDescriptor,
        /// <summary>
        /// Identifies the XML element for the COSEM interface-class identifier.
        /// </summary>
        ClassId,
        /// <summary>
        /// Identifies the XML element for the six-byte logical name of the COSEM object instance.
        /// </summary>
        InstanceId,
        /// <summary>
        /// Identifies the XML element for the one-based COSEM attribute index.
        /// </summary>
        AttributeId,
        /// <summary>
        /// Identifies the XML element for the input parameters of a COSEM action.
        /// </summary>
        MethodInvocationParameters,
        /// <summary>
        /// Identifies the XML element for the selective-access selector.
        /// </summary>
        Selector,
        /// <summary>
        /// Identifies the XML element for the selective-access parameter value.
        /// </summary>
        Parameter,
        /// <summary>
        /// Identifies the XML element for the flag indicating the final block in a transfer.
        /// </summary>
        LastBlock,
        /// <summary>
        /// Identifies the XML element for the sequence number of a transferred data block.
        /// </summary>
        BlockNumber,
        /// <summary>
        /// Identifies the XML element for the uninterpreted protocol bytes.
        /// </summary>
        RawData,
        /// <summary>
        /// Identifies the XML element for the class, instance and method identifiers of a COSEM action.
        /// </summary>
        MethodDescriptor,
        /// <summary>
        /// Identifies the XML element for the one-based COSEM method index.
        /// </summary>
        MethodId,
        /// <summary>
        /// Identifies the XML element for the service result value.
        /// </summary>
        Result,
        /// <summary>
        /// Identifies the XML element for the return value and access result of a COSEM action.
        /// </summary>
        ReturnParameters,
        /// <summary>
        /// Identifies the XML element for the optional selective-access description.
        /// </summary>
        AccessSelection,
        /// <summary>
        /// Identifies the XML element carrying value.
        /// </summary>
        Value,
        /// <summary>
        /// Identifies the XML element for the selector identifying a selective-access method.
        /// </summary>
        AccessSelector,
        /// <summary>
        /// Identifies the XML element for the parameters of the selected access method.
        /// </summary>
        AccessParameters,
        /// <summary>
        /// Identifies the XML element for the list of COSEM attribute descriptors.
        /// </summary>
        AttributeDescriptorList,
        /// <summary>
        /// Identifies the XML element for an attribute descriptor together with its optional selective-access description.
        /// </summary>
        AttributeDescriptorWithSelection,
        /// <summary>
        /// Identifies the XML element for the block-access form of a short-name read request.
        /// </summary>
        ReadDataBlockAccess,
        /// <summary>
        /// Identifies the XML element for the block-access form of a short-name write request.
        /// </summary>
        WriteDataBlockAccess,
        /// <summary>
        /// Identifies the XML element carrying data.
        /// </summary>
        Data,
        /// <summary>
        /// Identifies the XML element for the short invoke identifier and priority flags.
        /// </summary>
        InvokeId,
        /// <summary>
        /// Identifies the XML element for the long invoke identifier and priority flags.
        /// </summary>
        LongInvokeId,
        /// <summary>
        /// Identifies the XML element for the optional protocol date and time.
        /// </summary>
        DateTime,
        /// <summary>
        /// Identifies the XML element carrying reason.
        /// </summary>
        Reason,
        /// <summary>
        /// Identifies the XML element for the short-name variable access choice.
        /// </summary>
        VariableAccessSpecification,
        /// <summary>
        /// Identifies the XML element for the selected protocol choice alternative.
        /// </summary>
        Choice,
        /// <summary>
        /// Identifies the XML element for the body of a data notification.
        /// </summary>
        NotificationBody,
        /// <summary>
        /// Identifies the XML element for the typed value carried by a notification or service.
        /// </summary>
        DataValue,
        /// <summary>
        /// Identifies the XML element for the body of a logical-name access request.
        /// </summary>
        AccessRequestBody,
        /// <summary>
        /// Identifies the XML element for the list of operations in an access request.
        /// </summary>
        ListOfAccessRequestSpecification,
        /// <summary>
        /// Identifies the XML element for a single operation in an access request.
        /// </summary>
        AccessRequestSpecification,
        /// <summary>
        /// Identifies the XML element for the input data associated with access-request operations.
        /// </summary>
        AccessRequestListOfData,
        /// <summary>
        /// Identifies the XML element for the body of a logical-name access response.
        /// </summary>
        AccessResponseBody,
        /// <summary>
        /// Identifies the XML element for the list of results in an access response.
        /// </summary>
        ListOfAccessResponseSpecification,
        /// <summary>
        /// Identifies the XML element for a single result in an access response.
        /// </summary>
        AccessResponseSpecification,
        /// <summary>
        /// Identifies the XML element containing the values returned by access-response operations.
        /// </summary>
        AccessResponseListOfData,
        /// <summary>
        /// Identifies the XML element for one result in a multiple-operation response.
        /// </summary>
        SingleResponse,
        /// <summary>
        /// Identifies the XML element carrying service.
        /// </summary>
        Service,
        /// <summary>
        /// Identifies the XML element for the service-error category and detail.
        /// </summary>
        ServiceError,
        /// <summary>
        /// Identifies the XML element for an association initiation error.
        /// </summary>
        InitiateError,
        /// <summary>
        /// Identifies the XML element for the encrypted service bytes.
        /// </summary>
        CipheredService,
        /// <summary>
        /// Identifies the XML element for the system title identifying a ciphering endpoint.
        /// </summary>
        SystemTitle,
        /// <summary>
        /// Identifies the XML element for the service data-block structure.
        /// </summary>
        DataBlock,
        /// <summary>
        /// Identifies the XML element for the general-ciphering transaction identifier.
        /// </summary>
        TransactionId,
        /// <summary>
        /// Identifies the XML element for the system title of the protected-message originator.
        /// </summary>
        OriginatorSystemTitle,
        /// <summary>
        /// Identifies the XML element for the system title of the protected-message recipient.
        /// </summary>
        RecipientSystemTitle,
        /// <summary>
        /// Identifies the XML element for additional information in a general-ciphering message.
        /// </summary>
        OtherInformation,
        /// <summary>
        /// Identifies the XML element for the key-establishment information.
        /// </summary>
        KeyInfo,
        /// <summary>
        /// Identifies the XML element for the agreed-key alternative of key information.
        /// </summary>
        AgreedKey,
        /// <summary>
        /// Identifies the XML element for the key-establishment parameter identifier.
        /// </summary>
        KeyParameters,
        /// <summary>
        /// Identifies the XML element for the protected key-establishment data.
        /// </summary>
        KeyCipheredData,
        /// <summary>
        /// Identifies the XML element for the encrypted content of a protected message.
        /// </summary>
        CipheredContent,
        /// <summary>
        /// Identifies the XML element for the typed value assigned to an attribute.
        /// </summary>
        AttributeValue,
        /// <summary>
        /// Identifies the XML element containing the current time of a notification sender.
        /// </summary>
        CurrentTime,
        /// <summary>
        /// Identifies the XML element carrying time.
        /// </summary>
        Time,
        /// <summary>
        /// Identifies the XML element for the maximum received HDLC information-field length.
        /// </summary>
        MaxInfoRX,
        /// <summary>
        /// Identifies the XML element for the maximum transmitted HDLC information-field length.
        /// </summary>
        MaxInfoTX,
        /// <summary>
        /// Identifies the XML element for the HDLC receive window size.
        /// </summary>
        WindowSizeRX,
        /// <summary>
        /// Identifies the XML element for the HDLC transmit window size.
        /// </summary>
        WindowSizeTX,
        /// <summary>
        /// Identifies the XML element for the list of values in a service request or response.
        /// </summary>
        ValueList,
        /// <summary>
        /// Identifies the XML element for the result code of an attribute access.
        /// </summary>
        DataAccessResult,
        /// <summary>
        /// Identifies the XML element for the frame-control or frame-type value.
        /// </summary>
        FrameType,
        /// <summary>
        /// Identifies the XML element for the general block-transfer control flags.
        /// </summary>
        BlockControl,
        /// <summary>
        /// Identifies the XML element for the acknowledged general block-transfer sequence number.
        /// </summary>
        BlockNumberAck,
        /// <summary>
        /// Identifies the XML element for the payload bytes of a transferred block.
        /// </summary>
        BlockData,
        /// <summary>
        /// Identifies the XML element for the compact-array type description.
        /// </summary>
        ContentsDescription,
        /// <summary>
        /// Identifies the XML element for the compact-array contents without per-value type tags.
        /// </summary>
        ArrayContents,
        /// <summary>
        /// Identifies the XML element for the gateway network identifier.
        /// </summary>
        NetworkId,
        /// <summary>
        /// Identifies the XML element for the downstream physical-device address used by a gateway.
        /// </summary>
        PhysicalDeviceAddress,
        /// <summary>
        /// Identifies the XML element for the ACSE protocol-version bit string.
        /// </summary>
        ProtocolVersion,
        /// <summary>
        /// Identifies the XML element for the called application-process title.
        /// </summary>
        CalledAPTitle,
        /// <summary>
        /// Identifies the XML element for the called application-process invocation identifier.
        /// </summary>
        CalledAPInvocationId,
        /// <summary>
        /// Identifies the XML element for the called application-entity invocation identifier.
        /// </summary>
        CalledAEInvocationId,
        /// <summary>
        /// Identifies the XML element for the calling application-process invocation identifier.
        /// </summary>
        CallingApInvocationId,
        /// <summary>
        /// Identifies the XML element for the called application-entity qualifier.
        /// </summary>
        CalledAEQualifier,
        /// <summary>
        /// Identifies the XML element for the flag indicating whether a response is allowed.
        /// </summary>
        ResponseAllowed,
        /// <summary>
        /// Identifies the XML element for the state and service errors in an exception response.
        /// </summary>
        ExceptionResponse,
        /// <summary>
        /// Identifies the XML element for the state-error component of an exception response.
        /// </summary>
        StateError,
        /// <summary>
        /// Identifies the XML element for the action-service block-transfer structure.
        /// </summary>
        Pblock,
        /// <summary>
        /// Identifies the XML element containing the message content protected by general signing.
        /// </summary>
        Content,
        /// <summary>
        /// Identifies the XML element for the digital signature protecting a message.
        /// </summary>
        Signature
    }
}
