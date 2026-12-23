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
    /// Combines method invocation permission and request/response protection requirements for Logical Name Association version 3.
    /// </summary>
    /// <remarks>
    /// Combine independent flags using bitwise OR. Zero means no flags are set; named composite or sentinel values must be interpreted according to their descriptions.
    /// </remarks>
    [Flags]
    public enum MethodAccessMode3
    {
        /// <summary>
        /// The association does not permit invoking the method.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 0 (0x00).
        /// </remarks>
        [XmlEnum("0")]
        NoAccess = 0x0,
        /// <summary>
        /// Permits invoking the method, subject to any protection requirements in the other set bits.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 1 (0x01).
        /// </remarks>
        [XmlEnum("1")]
        Access = 0x1,
        /// <summary>
        /// Requires request messages to be authenticated.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 4 (0x04).
        /// </remarks>
        [XmlEnum("4")]
        AuthenticatedRequest = 0x4,
        /// <summary>
        /// Requires request messages to be encrypted.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 8 (0x08).
        /// </remarks>
        [XmlEnum("8")]
        EncryptedRequest = 0x8,
        /// <summary>
        /// Requires request messages to carry a digital signature.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 16 (0x10).
        /// </remarks>
        [XmlEnum("16")]
        DigitallySignedRequest = 0x10,
        /// <summary>
        /// Requires response messages to be authenticated.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 32 (0x20).
        /// </remarks>
        [XmlEnum("32")]
        AuthenticatedResponse = 0x20,
        /// <summary>
        /// Requires response messages to be encrypted.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 64 (0x40).
        /// </remarks>
        [XmlEnum("64")]
        EncryptedResponse = 0x40,
        /// <summary>
        /// Requires response messages to carry a digital signature.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 128 (0x80).
        /// </remarks>
        [XmlEnum("128")]
        DigitallySignedResponse = 0x80
    }
}
