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
using System.Xml.Serialization;

namespace Gurux.DLMS.Enums
{
    /// <summary>
    /// Combines attribute read/write permissions and request/response protection requirements for Logical Name Association version 3.
    /// </summary>
    /// <remarks>
    /// Combine independent flags using bitwise OR. Zero means no flags are set; named composite or sentinel values must be interpreted according to their descriptions.
    /// </remarks>
    [Flags]
    public enum AccessMode3
    {
        /// <summary>
        /// The association grants no access to the attribute.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 0 (0x00).
        /// </remarks>
        [XmlEnum("0")]
        NoAccess = 0,
        /// <summary>
        /// Permits reading the attribute; combine with Write to permit both operations.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 1 (0x01).
        /// </remarks>
        [XmlEnum("1")]
        Read = 1,
        /// <summary>
        /// Permits writing the attribute; combine with Read to permit both operations.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 2 (0x02).
        /// </remarks>
        [XmlEnum("2")]
        Write = 2,
        /// <summary>
        /// Requires request messages to be authenticated.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 4 (0x04).
        /// </remarks>
        [XmlEnum("4")]
        AuthenticatedRequest = 4,
        /// <summary>
        /// Requires request messages to be encrypted.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 8 (0x08).
        /// </remarks>
        [XmlEnum("8")]
        EncryptedRequest = 8,
        /// <summary>
        /// Requires request messages to carry a digital signature.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 16 (0x10).
        /// </remarks>
        [XmlEnum("16")]
        DigitallySignedRequest = 16,
        /// <summary>
        /// Requires response messages to be authenticated.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 32 (0x20).
        /// </remarks>
        [XmlEnum("32")]
        AuthenticatedResponse = 32,
        /// <summary>
        /// Requires response messages to be encrypted.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 64 (0x40).
        /// </remarks>
        [XmlEnum("64")]
        EncryptedResponse = 64,
        /// <summary>
        /// Requires response messages to carry a digital signature.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 128 (0x80).
        /// </remarks>
        [XmlEnum("128")]
        DigitallySignedResponse = 128
    }
}