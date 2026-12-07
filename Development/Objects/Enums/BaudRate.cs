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
    /// Encodes a serial communication speed as a COSEM enumeration index. The index is not the physical baud rate.
    /// </summary>
    /// <remarks>
    /// For example, Baudrate9600 has enumeration code 5; it selects 9600 baud, not 5 baud.
    /// </remarks>
    public enum BaudRate
    {
        /// <summary>
        /// Selects a serial communication speed of 300 baud.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        Baudrate300 = 0,
        /// <summary>
        /// Selects a serial communication speed of 600 baud.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        Baudrate600,
        /// <summary>
        /// Selects a serial communication speed of 1,200 baud.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        Baudrate1200,
        /// <summary>
        /// Selects a serial communication speed of 2,400 baud.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        Baudrate2400,
        /// <summary>
        /// Selects a serial communication speed of 4,800 baud.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 4 (0x04).
        /// </remarks>
        Baudrate4800,
        /// <summary>
        /// Selects a serial communication speed of 9,600 baud.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 5 (0x05).
        /// </remarks>
        Baudrate9600,
        /// <summary>
        /// Selects a serial communication speed of 19,200 baud.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 6 (0x06).
        /// </remarks>
        Baudrate19200,
        /// <summary>
        /// Selects a serial communication speed of 38,400 baud.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 7 (0x07).
        /// </remarks>
        Baudrate38400,
        /// <summary>
        /// Selects a serial communication speed of 57,600 baud.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 8 (0x08).
        /// </remarks>
        Baudrate57600,
        /// <summary>
        /// Selects a serial communication speed of 115,200 baud.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 9 (0x09).
        /// </remarks>
        Baudrate115200
    }
}
