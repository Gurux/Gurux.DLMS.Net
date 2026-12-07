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

using System;

namespace Gurux.DLMS.Enums
{
    /// <summary>
    /// Represents negotiated xDLMS service capabilities as flags. A set capability advertises support; it does not grant access to every object.
    /// </summary>
    /// <remarks>
    /// Values shown are the library bit masks. Conformance is encoded as a 24-bit ASN.1 BIT STRING; use the library encoder rather than copying the mask as raw bytes.
    /// </remarks>
    [Flags]
    public enum Conformance : uint
    {
        /// <summary>
        /// No xDLMS service capability is selected.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 0 (0x00).
        /// </remarks>
        None = 0,
        /// <summary>
        /// Reserved capability bit; do not use it as an application feature.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 1 (0x01).
        /// </remarks>
        ReservedZero = 0x1,
        /// <summary>
        /// Supports general protection of xDLMS messages.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 2 (0x02).
        /// </remarks>
        GeneralProtection = 0x2,
        /// <summary>
        /// Supports general block transfer of xDLMS data.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 4 (0x04).
        /// </remarks>
        GeneralBlockTransfer = 0x4,
        /// <summary>
        /// Supports the short-name READ service.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 8 (0x08).
        /// </remarks>
        Read = 0x8,
        /// <summary>
        /// Supports the short-name WRITE service.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 16 (0x10).
        /// </remarks>
        Write = 0x10,
        /// <summary>
        /// Supports writing without a confirmed service response.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 32 (0x20).
        /// </remarks>
        UnconfirmedWrite = 0x20,
        /// <summary>
        /// Supports delta-value data encoding.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 64 (0x40).
        /// </remarks>
        DeltaValueEncoding = 0x40,
        /// <summary>
        /// Reserved capability bit; do not use it as an application feature.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 128 (0x80).
        /// </remarks>
        ReservedSeven = 0x80,
        /// <summary>
        /// Supports SET requests using attribute index 0 to address all attributes.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 256 (0x100).
        /// </remarks>
        Attribute0SupportedWithSet = 0x100,
        /// <summary>
        /// Supports priority management for service requests.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 512 (0x200).
        /// </remarks>
        PriorityMgmtSupported = 0x200,
        /// <summary>
        /// Supports GET requests using attribute index 0 to address all attributes.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 1024 (0x400).
        /// </remarks>
        Attribute0SupportedWithGet = 0x400,
        /// <summary>
        /// Supports service-specific block transfer for GET or READ results.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 2048 (0x800).
        /// </remarks>
        BlockTransferWithGetOrRead = 0x800,
        /// <summary>
        /// Supports service-specific block transfer for SET or WRITE data.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 4096 (0x1000).
        /// </remarks>
        BlockTransferWithSetOrWrite = 0x1000,
        /// <summary>
        /// Supports service-specific block transfer for ACTION data.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 8192 (0x2000).
        /// </remarks>
        BlockTransferWithAction = 0x2000,
        /// <summary>
        /// Supports multiple object or attribute references in a service request.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 16384 (0x4000).
        /// </remarks>
        MultipleReferences = 0x4000,
        /// <summary>
        /// Supports the information-report service.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 32768 (0x8000).
        /// </remarks>
        InformationReport = 0x8000,
        /// <summary>
        /// Supports the data-notification service.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 65536 (0x10000).
        /// </remarks>
        DataNotification = 0x10000,
        /// <summary>
        /// Supports the ACCESS service for grouped attribute and method operations.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 131072 (0x20000).
        /// </remarks>
        Access = 0x20000,
        /// <summary>
        /// Supports parameterized access with short-name referencing.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 262144 (0x40000).
        /// </remarks>
        ParameterizedAccess = 0x40000,
        /// <summary>
        /// Supports the logical-name GET service.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 524288 (0x80000).
        /// </remarks>
        Get = 0x80000,
        /// <summary>
        /// Supports the logical-name SET service.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 1048576 (0x100000).
        /// </remarks>
        Set = 0x100000,
        /// <summary>
        /// Supports selecting part of an attribute value using an access selector.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 2097152 (0x200000).
        /// </remarks>
        SelectiveAccess = 0x200000,
        /// <summary>
        /// Supports the event-notification service.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 4194304 (0x400000).
        /// </remarks>
        EventNotification = 0x400000,
        /// <summary>
        /// Supports invoking object methods with the logical-name ACTION service.
        /// </summary>
        /// <remarks>
        /// COSEM library flag mask: 8388608 (0x800000).
        /// </remarks>
        Action = 0x800000,
    }
}