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
    /// Reports the packet-switched radio technology currently indicated by the modem.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum GsmPacketSwitchStatus
    {
        /// <summary>
        /// No packet-switched service is active.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        Inactive,
        /// <summary>
        /// The modem reports General Packet Radio Service.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        GPRS,
        /// <summary>
        /// The modem reports Enhanced Data rates for GSM Evolution.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        EDGE,
        /// <summary>
        /// The modem reports Universal Mobile Telecommunications System service.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        UMTS,
        /// <summary>
        /// The modem reports High Speed Downlink Packet Access service.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 4 (0x04).
        /// </remarks>
        HSDPA,
        /// <summary>
        /// The modem reports Long Term Evolution service.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 5 (0x05).
        /// </remarks>
        LTE,
        /// <summary>
        /// The modem reports Code Division Multiple Access service.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 6 (0x06).
        /// </remarks>
        CDMA,
        /// <summary>
        /// The modem reports LTE category M1 service.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 7 (0x07).
        /// </remarks>
        LteCatM1,
        /// <summary>
        /// The modem reports NB-IoT category NB1 service.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 8 (0x08).
        /// </remarks>
        LteCatNb1,
        /// <summary>
        /// The modem reports NB-IoT category NB2 service.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 9 (0x09).
        /// </remarks>
        LteCatNb2,
    }
}
