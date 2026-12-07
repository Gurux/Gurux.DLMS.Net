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

namespace Gurux.DLMS.Plc
{
    /// <summary>
    /// Describes a meter reported by PLC discovery.
    /// </summary>
    public class GXDLMSPlcMeterInfo
    {
        /// <summary>
        /// Gets or sets the source MAC address of the discovery response.
        /// </summary>
        public UInt16 SourceAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the destination MAC address of the discovery response.
        /// </summary>
        public UInt16 DestinationAddress
        {
            get;
            set;
        }
        /// <summary>
        /// Gets or sets the discovered meter system title.
        /// </summary>
        public byte[] SystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the reported alarm descriptor; zero is retained when the response omits it.
        /// </summary>
        public byte AlarmDescriptor
        {
            get;
            set;
        }
    }
}