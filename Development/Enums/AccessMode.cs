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

namespace Gurux.DLMS.Enums
{
    /// <summary>
    /// Describes attribute access rights in association access descriptors before Logical Name Association version 3. Values are alternatives, not bit flags.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum AccessMode
    {
        /// <summary>
        /// The association grants no access to the attribute.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        [XmlEnum("0")]
        NoAccess = 0,
        /// <summary>
        /// The association permits reading the attribute.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        [XmlEnum("1")]
        Read = 1,
        /// <summary>
        /// The association permits writing the attribute.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        [XmlEnum("2")]
        Write = 2,
        /// <summary>
        /// The association permits both reading and writing the attribute.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        [XmlEnum("3")]
        ReadWrite = 3,
        /// <summary>
        /// Permits reading subject to authentication, as represented in version 2 access descriptors.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 4 (0x04).
        /// </remarks>
        [XmlEnum("4")]
        AuthenticatedRead = 4,
        /// <summary>
        /// Permits writing subject to authentication, as represented in version 2 access descriptors.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 5 (0x05).
        /// </remarks>
        [XmlEnum("5")]
        AuthenticatedWrite = 5,
        /// <summary>
        /// Permits reading and writing subject to authentication, as represented in version 2 access descriptors.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 6 (0x06).
        /// </remarks>
        [XmlEnum("6")]
        AuthenticatedReadWrite = 6
    }
}