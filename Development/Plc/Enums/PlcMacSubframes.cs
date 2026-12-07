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

namespace Gurux.DLMS.Plc.Enums
{
    /// <summary>
    /// Identifies the encoded MAC marker for a PLC subframe count.
    /// </summary>
    enum PlcMacSubframes
    {
        /// <summary>
        /// Identifies the one-subframe MAC encoding.
        /// </summary>
        One = 0x6C6C,
        /// <summary>
        /// Identifies the two-subframe MAC encoding.
        /// </summary>
        Two = 0x3A3A,
        /// <summary>
        /// Identifies the three-subframe MAC encoding.
        /// </summary>
        Three = 0x5656,
        /// <summary>
        /// Identifies the four-subframe MAC encoding.
        /// </summary>
        Four = 0x7171,
        /// <summary>
        /// Identifies the five-subframe MAC encoding.
        /// </summary>
        Five = 0x1D1D,
        /// <summary>
        /// Identifies the six-subframe MAC encoding.
        /// </summary>
        Six = 0x4B4B,
        /// <summary>
        /// Identifies the seven-subframe MAC encoding.
        /// </summary>
        Seven = 0x2727,
    }
}