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
    /// Configures percentage-based and continuous charge collection. The flags can be combined.
    /// </summary>
    /// <remarks>
    /// Combine independent flags using bitwise OR. Zero means no flags are set; named composite or sentinel values must be interpreted according to their descriptions.
    /// </remarks>
    [Flags]
    public enum ChargeConfiguration : int
    {
        /// <summary>
        /// Neither percentage-based nor continuous collection is selected by these flags.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 0 (0x00).
        /// </remarks>
        None = 0,
        /// <summary>
        /// Calculates the collected amount as a percentage according to the charge configuration.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 1 (0x01).
        /// </remarks>
        PercentageBasedCollection = 0x1,
        /// <summary>
        /// Collects the charge continuously rather than stopping at a fixed total amount.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 2 (0x02).
        /// </remarks>
        ContinuousCollection = 0x2
    }
}
