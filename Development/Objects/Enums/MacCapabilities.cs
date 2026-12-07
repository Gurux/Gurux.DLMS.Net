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
    /// Reports the PRIME node capabilities as independent flags. A capability indicates support, rather than the node current operating state.
    /// </summary>
    /// <remarks>
    /// Combine independent flags using bitwise OR. Zero means no flags are set; named composite or sentinel values must be interpreted according to their descriptions.
    /// </remarks>
    [Flags]
    public enum MacCapabilities : UInt16
    {
        /// <summary>
        /// The node can operate as a PRIME switch.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 1 (0x01).
        /// </remarks>
        SwitchCapable = 1,
        /// <summary>
        /// The node supports packet aggregation.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 2 (0x02).
        /// </remarks>
        PacketAggregation = 2,
        /// <summary>
        /// The node supports contention-free periods.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 4 (0x04).
        /// </remarks>
        ContentionFreePeriod = 4,
        /// <summary>
        /// The node supports direct connections.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 8 (0x08).
        /// </remarks>
        DirectConnection = 8,
        /// <summary>
        /// The node supports multicast communication.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 16 (0x10).
        /// </remarks>
        Multicast = 0x10,
        /// <summary>
        /// The node supports physical-layer robustness management.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 32 (0x20).
        /// </remarks>
        PhyRobustnessManagement = 0x20,
        /// <summary>
        /// The node supports automatic repeat request for retransmission of unacknowledged data.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 64 (0x40).
        /// </remarks>
        Arq = 0x40,
        /// <summary>
        /// Reserved capability bit; no behavior is currently assigned.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 128 (0x80).
        /// </remarks>
        ReservedForFutureUse = 0x80,
        /// <summary>
        /// The node supports switching direct connections.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 256 (0x100).
        /// </remarks>
        DirectConnectionSwitching = 0x100,
        /// <summary>
        /// The node supports switching multicast traffic.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 512 (0x200).
        /// </remarks>
        MulticastSwitchingCapability = 0x200,
        /// <summary>
        /// The node supports physical-layer robustness management while switching traffic.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 1024 (0x400).
        /// </remarks>
        PhyRobustnessManagementSwitchingCapability = 0x400,
        /// <summary>
        /// The node supports automatic-repeat-request buffering while switching traffic.
        /// </summary>
        /// <remarks>
        /// COSEM flag mask: 2048 (0x800).
        /// </remarks>
        ArqBufferingSwitchingCapability = 0x800
    }
}
