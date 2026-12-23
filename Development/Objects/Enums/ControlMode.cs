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
    /// Selects the allowed remote, manual and local transitions of the disconnect controller. Modes 0-6 apply to version 0; version 1 also supports mode 7.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum ControlMode
    {
        /// <summary>
        /// Keeps the disconnect controller in the connected state; disconnection transitions are disabled.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        None,
        /// <summary>
        /// Allows remote, manual and local disconnection. Remote reconnection prepares the controller for reconnection; manual reconnection closes the output.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        Mode1,
        /// <summary>
        /// Allows remote, manual and local disconnection. Remote reconnection can close the output directly; manual reconnection is also allowed.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        Mode2,
        /// <summary>
        /// Allows remote and local disconnection, with manual disconnection disabled. Remote reconnection prepares for reconnection; manual reconnection closes the output.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        Mode3,
        /// <summary>
        /// Allows remote and local disconnection, with manual disconnection disabled. Remote reconnection can close the output directly; manual reconnection is also allowed.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 4 (0x04).
        /// </remarks>
        Mode4,
        /// <summary>
        /// Allows remote, manual and local disconnection. Remote reconnection prepares for reconnection; manual or local reconnection can close the output.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 5 (0x05).
        /// </remarks>
        Mode5,
        /// <summary>
        /// Allows remote and local disconnection, with manual disconnection disabled. Remote reconnection prepares for reconnection; manual or local reconnection can close the output.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 6 (0x06).
        /// </remarks>
        Mode6,
        /// <summary>
        /// Allows remote and local disconnection, with manual disconnection disabled. Remote reconnection can close the output from disconnected or ready-for-reconnection; manual and local reconnection are also allowed. Requires object version 1.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 7 (0x07).
        /// </remarks>
        Mode7,
    }
}
