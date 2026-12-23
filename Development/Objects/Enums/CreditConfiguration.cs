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

namespace Gurux.DLMS.Objects.Enums
{
    /// <summary>
    /// Describes the selection, repayment, reset and token capabilities of a Credit object. Multiple capabilities can be set.
    /// </summary>
    /// <remarks>
    /// Combine independent flags using bitwise OR. Zero means no flags are set; named composite or sentinel values must be interpreted according to their descriptions.
    /// </remarks>
    [Flags]
    public enum CreditConfiguration : byte
    {
        /// <summary>
        /// No optional credit capability is indicated.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 0 (0x00).
        /// </remarks>
        None,
        /// <summary>
        /// Use of the credit requires a visual indication to the user.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 1 (0x01).
        /// </remarks>
        Visual = 0x1,
        /// <summary>
        /// The user must confirm before this credit can be selected or invoked.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 2 (0x02).
        /// </remarks>
        Confirmation = 0x2,
        /// <summary>
        /// The credit amount must be repaid.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 4 (0x04).
        /// </remarks>
        PaidBack = 0x4,
        /// <summary>
        /// The credit supports resetting its amount according to its credit rules.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 8 (0x08).
        /// </remarks>
        Resettable = 0x8,
        /// <summary>
        /// The credit can receive amounts supplied by tokens.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 16 (0x10).
        /// </remarks>
        Tokens = 0x10
    }
}
