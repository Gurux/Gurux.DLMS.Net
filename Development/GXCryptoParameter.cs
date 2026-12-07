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
using Gurux.DLMS.Enums;
using System.Globalization;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS
{
    /// <summary>
    /// Carries the input, output and security parameters for an external cryptographic operation.
    /// </summary>
    public class GXCryptoParameter
    {
        /// <summary>Gets whether to encrypt outgoing data (true) or decrypt incoming data (false).</summary>
        public bool Encrypt
        {
            get;
            internal set;
        }

        /// <summary>Gets the DLMS security suite used for the operation.</summary>
        public SecuritySuite SecuritySuite
        {
            get;
            internal set;
        }

        /// <summary>Gets the system title associated with the cryptographic operation.</summary>
        public byte[] SystemTitle
        {
            get;
            internal set;
        }

        /// <summary>Gets or sets the bytes to process for the requested encryption or decryption operation.</summary>
        public byte[] Data
        {
            get;
            set;
        }
    }
}
