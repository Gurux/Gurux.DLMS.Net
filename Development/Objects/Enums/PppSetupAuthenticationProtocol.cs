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

namespace Gurux.DLMS.Objects.Enums
{
    /// <summary>
    /// Identifies the authentication protocol number carried in the PPP LCP authentication-protocol option.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum PppSetupAuthenticationProtocol
    {
        /// <summary>
        /// No PPP authentication protocol is selected.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        None = 0,
        /// <summary>
        /// Uses the Password Authentication Protocol (protocol number 0xC023).
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 49187 (0xC023).
        /// </remarks>
        PAP = 0xc023,
        /// <summary>
        /// Uses the Challenge Handshake Authentication Protocol (protocol number 0xC223).
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 49699 (0xC223).
        /// </remarks>
        CHAP = 0xc223,
        /// <summary>
        /// Uses the Extensible Authentication Protocol (protocol number 0xC227).
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 49703 (0xC227).
        /// </remarks>
        EAP = 0xc227
    }
}
