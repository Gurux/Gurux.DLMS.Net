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
using Gurux.DLMS.Internal;

namespace Gurux.DLMS
{
    /// <summary>
    /// Stores M-Bus frame addressing and transport settings for carrying DLMS PDUs.
    /// </summary>
    public class GXMBusSettings
    {
        /// <summary>
        /// Gets or sets the M-Bus device identification number.
        /// </summary>
        public UInt32 Id
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the M-Bus manufacturer identifier.
        /// </summary>
        public string ManufacturerId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the M-Bus device version.
        /// </summary>
        public byte Version
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the M-Bus device medium or meter type.
        /// </summary>
        public MBusMeterType MeterType
        {
            get;
            set;
        }
    }
}