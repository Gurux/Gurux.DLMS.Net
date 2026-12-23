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

namespace Gurux.DLMS.Enums
{
    /// <summary>
    /// Identifies the association authentication mechanism. High-level mechanisms prove possession of a secret or private key by a challenge-response exchange.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum Authentication
    {
        /// <summary>
        /// Establishes an association without authentication; some profiles call this the public client.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        None,
        /// <summary>
        /// Uses low-level password authentication during association establishment.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        Low,
        /// <summary>
        /// Uses the high-level shared-secret challenge-response mechanism implemented by the library.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        High,
        /// <summary>
        /// Uses an MD5-based high-level authentication challenge response.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        HighMD5,
        /// <summary>
        /// Uses a SHA-1-based high-level authentication challenge response.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 4 (0x04).
        /// </remarks>
        HighSHA1,
        /// <summary>
        /// Uses a GMAC authentication tag for the high-level authentication challenge response.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 5 (0x05).
        /// </remarks>
        HighGMAC,
        /// <summary>
        /// Uses a SHA-256-based high-level authentication challenge response.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 6 (0x06).
        /// </remarks>
        HighSHA256,
        /// <summary>
        /// Uses an ECDSA digital signature for high-level authentication; it does not hash a password with ECDSA.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 7 (0x07).
        /// </remarks>
        HighECDSA
    }
}
