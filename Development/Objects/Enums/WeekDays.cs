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
    /// Selects the weekdays on which a schedule entry executes. Combine days using bitwise OR.
    /// </summary>
    /// <remarks>
    /// Combine independent flags using bitwise OR. Zero means no flags are set; named composite or sentinel values must be interpreted according to their descriptions.
    /// </remarks>
    [Flags]
    public enum Weekdays
    {
        /// <summary>
        /// Selects no weekday for execution.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 0 (0x00).
        /// </remarks>
        None = 0,
        /// <summary>
        /// Includes Monday in the schedule entry execution days.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 1 (0x01).
        /// </remarks>
        Monday = 0x1,
        /// <summary>
        /// Includes Tuesday in the schedule entry execution days.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 2 (0x02).
        /// </remarks>
        Tuesday = 0x2,
        /// <summary>
        /// Includes Wednesday in the schedule entry execution days.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 4 (0x04).
        /// </remarks>
        Wednesday = 0x4,
        /// <summary>
        /// Includes Thursday in the schedule entry execution days.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 8 (0x08).
        /// </remarks>
        Thursday = 0x8,
        /// <summary>
        /// Includes Friday in the schedule entry execution days.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 16 (0x10).
        /// </remarks>
        Friday = 0x10,
        /// <summary>
        /// Includes Saturday in the schedule entry execution days.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 32 (0x20).
        /// </remarks>
        Saturday = 0x20,
        /// <summary>
        /// Includes Sunday in the schedule entry execution days.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 64 (0x40).
        /// </remarks>
        Sunday = 0x40
    }
}
