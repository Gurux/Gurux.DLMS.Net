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

using System.Xml.Serialization;

namespace Gurux.DLMS.Internal
{
    /// <summary>
    /// Identifies association negotiation and general service elements in the translator XML tag tables.
    /// </summary>
    internal enum TranslatorGeneralTags
    {
        /// <summary>
        /// Identifies the XML element for the association application-context identifier.
        /// </summary>
        ApplicationContextName = 0xA1,
        /// <summary>
        /// Identifies the XML element for the quality-of-service value accepted by the association responder.
        /// </summary>
        NegotiatedQualityOfService = 0xBE00,
        /// <summary>
        /// Identifies the XML element for the DLMS version proposed by the association initiator.
        /// </summary>
        ProposedDlmsVersionNumber = 0xBE01,
        /// <summary>
        /// Identifies the XML element for the maximum receive PDU size proposed by the association initiator.
        /// </summary>
        ProposedMaxPduSize = 0xBE02,
        /// <summary>
        /// Identifies the XML element for the service capabilities proposed by the association initiator.
        /// </summary>
        ProposedConformance = 0xBE03,
        /// <summary>
        /// Identifies the XML element for the virtual application association identifier.
        /// </summary>
        VaaName = 0xBE04,
        /// <summary>
        /// Identifies the XML element for the service capabilities accepted for the association.
        /// </summary>
        NegotiatedConformance = 0xBE05,
        /// <summary>
        /// Identifies the XML element for the DLMS version accepted for the association.
        /// </summary>
        NegotiatedDlmsVersionNumber = 0xBE06,
        /// <summary>
        /// Identifies the XML element for the maximum receive PDU size accepted by the responder.
        /// </summary>
        NegotiatedMaxPduSize = 0xBE07,
        /// <summary>
        /// Identifies the XML element for one named bit of the DLMS conformance field.
        /// </summary>
        ConformanceBit = 0xBE08,
        /// <summary>
        /// Identifies the XML element for the quality-of-service value proposed by the association initiator.
        /// </summary>
        ProposedQualityOfService = 0xBE09,
        /// <summary>
        /// Identifies the XML element for the ACSE requirements of the association initiator.
        /// </summary>
        SenderACSERequirements = 0x8A,
        /// <summary>
        /// Identifies the XML element for the ACSE requirements of the association responder.
        /// </summary>
        ResponderACSERequirement = 0x88,
        /// <summary>
        /// Identifies the XML element for the authentication mechanism selected by the responder.
        /// </summary>
        RespondingMechanismName = 0x89,
        /// <summary>
        /// Identifies the XML element for the authentication mechanism selected by the initiator.
        /// </summary>
        CallingMechanismName = 0x8B,
        /// <summary>
        /// Identifies the XML element for the initiator authentication value or challenge.
        /// </summary>
        CallingAuthentication = 0xAC,
        /// <summary>
        /// Identifies the XML element for the responder authentication value or challenge.
        /// </summary>
        RespondingAuthentication = 0x80,
        /// <summary>
        /// Identifies the XML element for the accepted or rejected association result.
        /// </summary>
        AssociationResult = 0xA2,
        /// <summary>
        /// Identifies the XML element for the source and diagnostic reason for the association result.
        /// </summary>
        ResultSourceDiagnostic = 0xA3,
        /// <summary>
        /// Identifies the XML element for the service-user association diagnostic.
        /// </summary>
        ACSEServiceUser = 0xA301,
        /// <summary>
        /// Identifies the XML element for the service-provider association diagnostic.
        /// </summary>
        ACSEServiceProvider = 0xA302,
        /// <summary>
        /// Identifies the XML element for the calling application-process title.
        /// </summary>
        CallingAPTitle = 0xA6,
        /// <summary>
        /// Identifies the XML element for the responding application-process title.
        /// </summary>
        RespondingAPTitle = 0xA4,
        /// <summary>
        /// Identifies the XML element for the dedicated ciphering key proposed for the association.
        /// </summary>
        DedicatedKey = 0xA8,
        /// <summary>
        /// Identifies the XML element for the calling application-entity invocation identifier.
        /// </summary>
        CallingAeInvocationId = 0xA9,
        /// <summary>
        /// Identifies the XML element for the called application-entity invocation identifier.
        /// </summary>
        CalledAeInvocationId = 0xA5,
        /// <summary>
        /// Identifies the XML element for the calling application-entity qualifier.
        /// </summary>
        CallingAeQualifier = 0xA7,
        /// <summary>
        /// Identifies the XML element for the character-string encoding of an authentication value.
        /// </summary>
        CharString = 0xAA,
        /// <summary>
        /// Identifies the XML element for the association user-information field containing the initiate service.
        /// </summary>
        UserInformation = 0xAB,
        /// <summary>
        /// Identifies the XML element for the responding application-entity invocation identifier.
        /// </summary>
        RespondingAeInvocationId = 0xAD,
        /// <summary>
        /// Identifies the XML element for a PRIME concentrator notification for a newly detected device.
        /// </summary>
        PrimeNewDeviceNotification = 0xAE,
        /// <summary>
        /// Identifies the XML element for a PRIME concentrator notification for a removed device.
        /// </summary>
        PrimeRemoveDeviceNotification = 0xAF,
        /// <summary>
        /// Identifies the XML element for the PRIME concentrator command to start reporting meters.
        /// </summary>
        PrimeStartReportingMeters = 0xB0,
        /// <summary>
        /// Identifies the XML element for the PRIME concentrator command to delete meter entries.
        /// </summary>
        PrimeDeleteMeters = 0xB1,
        /// <summary>
        /// Identifies the XML element for the PRIME concentrator command to enable automatic connection closing.
        /// </summary>
        PrimeEnableAutoClose = 0xB2,
        /// <summary>
        /// Identifies the XML element for the PRIME concentrator command to disable automatic connection closing.
        /// </summary>
        PrimeDisableAutoClose = 0xB3
    }
}
