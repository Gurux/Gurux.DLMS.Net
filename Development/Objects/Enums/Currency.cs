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
    /// Identifies the kind of unit used for account amounts; the currency structure separately supplies the name and scale.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum Currency : byte
    {
        /// <summary>
        /// Account amounts are expressed as units of time.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        Time,
        /// <summary>
        /// Account amounts are expressed as units of consumption.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        Consumption,
        /// <summary>
        /// Account amounts are expressed as monetary currency.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        Monetary
    }
}
