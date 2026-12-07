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

namespace Gurux.DLMS.Objects.Enums
{
    /// <summary>
    /// Selects the DLMS/COSEM cryptographic algorithm suite. SecurityPolicy separately specifies which protection operations are required.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum SecuritySuite
    {
        /// <summary>
        /// Uses the suite 0 algorithms, including AES-GCM-128 protection and AES-128 key wrapping, without the suite 1 or 2 elliptic-curve features.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        [XmlEnum("0")]
        Suite0,
        /// <summary>
        /// Uses the suite 1 algorithms, including AES-GCM-128, ECDSA and ECDH with the P-256 curve, and SHA-256.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        [XmlEnum("1")]
        Suite1,
        /// <summary>
        /// Uses the suite 2 algorithms, including AES-GCM-256, ECDSA and ECDH with the P-384 curve, and SHA-384.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        [XmlEnum("2")]
        Suite2
    }
}
