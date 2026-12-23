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

namespace Gurux.DLMS.Objects.Enums
{
    /// <summary>
    /// Specifies required message protection. Security setup version 0 uses values 0-3; version 1 uses separate request and response flags from 0x04 through 0x80.
    /// </summary>
    /// <remarks>
    /// Use the policy representation defined by the Security setup object version. Do not mix version 0 policy values with version 1 request and response flags.
    /// </remarks>
    [Flags]
    public enum SecurityPolicy : byte
    {
        /// <summary>
        /// No message protection is required by this policy.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 0 (0x00).
        /// </remarks>
        [XmlEnum("0")]
        None = 0,
        /// <summary>
        /// Requires authenticated messages under Security setup version 0.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 1 (0x01).
        /// </remarks>
        [XmlEnum("1")]
        Authenticated = 0x1,
        /// <summary>
        /// Requires encrypted messages under Security setup version 0.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 2 (0x02).
        /// </remarks>
        [XmlEnum("2")]
        Encrypted = 0x2,
        /// <summary>
        /// Requires authenticated and encrypted messages under Security setup version 0; combines values 1 and 2.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 3 (0x03).
        /// </remarks>
        [XmlEnum("3")]
        AuthenticatedEncrypted = 0x3,
        /// <summary>
        /// Requires request messages to be authenticated under Security setup version 1.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 4 (0x04).
        /// </remarks>
        [XmlEnum("4")]
        AuthenticatedRequest = 0x4,
        /// <summary>
        /// Requires request messages to be encrypted under Security setup version 1.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 8 (0x08).
        /// </remarks>
        [XmlEnum("8")]
        EncryptedRequest = 0x8,
        /// <summary>
        /// Requires request messages to carry a digital signature under Security setup version 1.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 16 (0x10).
        /// </remarks>
        [XmlEnum("16")]
        DigitallySignedRequest = 0x10,

        /// <summary>
        /// Requires response messages to be authenticated under Security setup version 1.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 32 (0x20).
        /// </remarks>
        [XmlEnum("32")]
        AuthenticatedResponse = 0x20,

        /// <summary>
        /// Requires response messages to be encrypted under Security setup version 1.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 64 (0x40).
        /// </remarks>
        [XmlEnum("64")]
        EncryptedResponse = 0x40,

        /// <summary>
        /// Requires response messages to carry a digital signature under Security setup version 1.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 128 (0x80).
        /// </remarks>
        [XmlEnum("128")]
        DigitallySignedResponse = 0x80
    }
}
