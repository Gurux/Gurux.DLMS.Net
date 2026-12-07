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
    /// Selects automatic connection timing or a message-delivery mode. Object version 0 supports modes 0-3; version 1 adds SMS/email modes 4-6; version 2 adds packet modes 101-104.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum AutoConnectMode
    {
        /// <summary>
        /// Disables automatic dialling.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        NoAutoConnect = 0,
        /// <summary>
        /// Allows automatic dialling at any time.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        AutoDiallingAllowedAnytime = 1,
        /// <summary>
        /// Allows automatic dialling only inside a configured calling window.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        AutoDiallingAllowedCallingWindow = 2,
        /// <summary>
        /// Restricts regular automatic calls to calling windows while allowing alarm-triggered calls at any time.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        RegularAutoDiallingAllowedCallingWindow = 3,
        /// <summary>
        /// Sends SMS messages through a public land mobile network. Requires Auto connect version 1 or later.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 4 (0x04).
        /// </remarks>
        SmsSendingPlmn = 4,
        /// <summary>
        /// Sends SMS messages through the public switched telephone network. Requires Auto connect version 1 or later.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 5 (0x05).
        /// </remarks>
        SmsSendingPstn = 5,
        /// <summary>
        /// Uses email for automatic message delivery. Requires Auto connect version 1 or later.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 6 (0x06).
        /// </remarks>
        EmailSending = 6,
        /// <summary>
        /// Maintains a permanent connection to the communication network. Requires Auto connect version 2.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 101 (0x65).
        /// </remarks>
        PermanentlyConnect = 101,
        /// <summary>
        /// Maintains the connection during calling windows; connections are not permitted outside those windows. Requires Auto connect version 2.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 102 (0x66).
        /// </remarks>
        ConnectWithCallingWindow = 102,
        /// <summary>
        /// Uses the permanently connected network and permits a connection when the connect method is invoked. Requires Auto connect version 2.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 103 (0x67).
        /// </remarks>
        ConnectInvoked = 103,

        /// <summary>
        /// Normally remains disconnected and connects when the connect method is invoked. Requires Auto connect version 2.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 104 (0x68).
        /// </remarks>
        DisconnectConnectInvoked = 104
        //(200..255) manufacturer specific modes
    }
}