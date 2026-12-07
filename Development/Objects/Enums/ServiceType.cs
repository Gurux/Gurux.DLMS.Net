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
    /// Identifies the transport or delivery service selected for a push destination.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum ServiceType
    {
        /// <summary>
        /// Delivers push messages using TCP/IP.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        Tcp = 0,
        /// <summary>
        /// Delivers push messages using UDP/IP.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        Udp = 1,
        /// <summary>
        /// Delivers push messages using FTP file transfer.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        Ftp = 2,
        /// <summary>
        /// Delivers push messages using SMTP email.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        Smtp = 3,
        /// <summary>
        /// Delivers push messages using SMS.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 4 (0x04).
        /// </remarks>
        Sms = 4,
        /// <summary>
        /// Delivers push messages using HDLC.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 5 (0x05).
        /// </remarks>
        Hdlc = 5,
        /// <summary>
        /// Delivers push messages using M-Bus.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 6 (0x06).
        /// </remarks>
        MBus = 6,
        /// <summary>
        /// Delivers push messages using ZigBee.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 7 (0x07).
        /// </remarks>
        ZigBee = 7,
        /// <summary>
        /// Delivers push messages using a DLMS gateway.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 8 (0x08).
        /// </remarks>
        DlmsGateway = 8,
        /// <summary>
        /// Delivers push messages using reliable CoAP.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 9 (0x09).
        /// </remarks>
        ReliableCoAP = 9,
        /// <summary>
        /// Delivers push messages using unreliable CoAP.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 10 (0x0A).
        /// </remarks>
        UnreliableCoAP = 10
    }
}
