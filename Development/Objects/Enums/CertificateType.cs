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
    /// Identifies the cryptographic purpose of a certificate in Security setup.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum CertificateType
    {
        /// <summary>
        /// The certificate is used to verify digital signatures, including ECDSA-based high-level authentication.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        DigitalSignature = 0,
        /// <summary>
        /// The certificate is used for key agreement.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        KeyAgreement = 1,
        /// <summary>
        /// The certificate is used for Transport Layer Security.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        TLS = 2,
        /// <summary>
        /// The certificate has a purpose outside the listed categories.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        Other = 3
    }
}
