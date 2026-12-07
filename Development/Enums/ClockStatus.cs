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

namespace Gurux.DLMS.Enums
{
    /// <summary>
    /// Reports the validity and source of a device date-time, together with the daylight-saving state. Quality flags can be combined; Skip is a sentinel rather than a quality flag.
    /// </summary>
    /// <remarks>
    /// Combine quality flags using bitwise OR. For example, 0x82 combines DoubtfulValue (0x02) and DaylightSavingActive (0x80). Skip (0xFF) is an unspecified-status sentinel, not a combination of active conditions.
    /// </remarks>
    [Flags]
    public enum ClockStatus
    {
        /// <summary>
        /// The clock reports no quality warning and daylight saving is not active. The zero value contains no set flags.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 0 (0x00).
        /// </remarks>
        Ok = 0,
        /// <summary>
        /// The date-time value is invalid and must not be treated as a valid timestamp.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 1 (0x01).
        /// </remarks>
        InvalidValue = 0x1,
        /// <summary>
        /// The clock reports that the accuracy or reliability of the date-time is doubtful.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 2 (0x02).
        /// </remarks>
        DoubtfulValue = 0x2,
        /// <summary>
        /// The clock is using a time base different from the configured clock base.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 4 (0x04).
        /// </remarks>
        DifferentClockBase = 0x4,
        /// <summary>
        /// The clock status itself is invalid; its remaining quality indications cannot be relied on.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 8 (0x08).
        /// </remarks>
        InvalidClockStatus = 0x8,
        /// <summary>
        /// Daylight saving is currently active. This flag can accompany clock-quality warnings.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 128 (0x80).
        /// </remarks>
        DaylightSavingActive = 0x80,
        /// <summary>
        /// Marks the date-time status octet as unspecified (0xFF). Do not interpret it as all clock-quality conditions being active.
        /// </summary>
        /// <remarks>
        /// Unspecified-status sentinel: 255 (0xFF). Do not combine with individual quality flags.
        /// </remarks>
        Skip = 0xFF
    }
}
