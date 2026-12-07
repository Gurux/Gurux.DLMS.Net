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
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Gurux.DLMS.Objects.Enums
{
    /// <summary>
    /// Reports concurrent credit conditions for an account. Each set bit describes a condition rather than a mutually exclusive account state.
    /// </summary>
    /// <remarks>
    /// Combine independent flags using bitwise OR. Zero means no flags are set; named composite or sentinel values must be interpreted according to their descriptions.
    /// </remarks>
    [Flags]
    public enum AccountCreditStatus
    {
        /// <summary>
        /// No credit-condition flag is set.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 0 (0x00).
        /// </remarks>
        None = 0,
        /// <summary>
        /// The account reports that credit is available.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 1 (0x01).
        /// </remarks>
        InCredit = 0x1,
        /// <summary>
        /// The current credit has reached its low-credit warning condition.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 2 (0x02).
        /// </remarks>
        LowCredit = 0x2,
        /// <summary>
        /// The next credit is enabled for use according to the account's credit rules.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 4 (0x04).
        /// </remarks>
        NextCreditEnabled = 0x4,
        /// <summary>
        /// The next credit can be selected for use.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 8 (0x08).
        /// </remarks>
        NextCreditSelectable = 0x8,
        /// <summary>
        /// The next credit has been selected or invoked. The legacy member name refers to the credit list, but this bit reports next-credit selection.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 16 (0x10).
        /// </remarks>
        CreditReferenceList = 0x10,
        /// <summary>
        /// The credit currently in use is a selectable credit.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 32 (0x20).
        /// </remarks>
        SelectableCreditInUse = 0x20,
        /// <summary>
        /// The account reports that usable credit is exhausted.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 64 (0x40).
        /// </remarks>
        OutOfCredit = 0x40,
        /// <summary>
        /// Reserved bit; do not assign an application-specific meaning to it.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 128 (0x80).
        /// </remarks>
        Reserved = 0x80
    }
}
