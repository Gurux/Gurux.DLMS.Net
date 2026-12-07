// --------------------------------------------------------------------------
// Gurux Ltd
//
// Copyright (c) Gurux Ltd.
//
// This file is part of Gurux Device Framework.
//
// Commit: $Format:%H$
// Date:   $Format:%cI$
//
// This software is available under either of the following licenses:
//
// 1. GNU General Public License, version 2 only (GPL-2.0-only).
//    See the LICENSE file included with this distribution.
//
// 2. A commercial license granted by Gurux Ltd under a separate written
//    agreement. Use under this option requires a valid commercial license
//    and is governed by the terms of that agreement.
//
// If you have not obtained a commercial license from Gurux Ltd,
// use of this software is governed by GPL-2.0-only.
//
// Commercial licensing: https://www.gurux.fi/
//
// SPDX-License-Identifier: GPL-2.0-only OR LicenseRef-Gurux-Commercial
// --------------------------------------------------------------------------

using System;
using System.Text;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Identifies a firmware image available for activation, including its size and signature.
    /// </summary>
    public class GXDLMSImageActivateInfo
    {
        /// <summary>
        /// Image size is the size of the Image(s) to be activated. Expressed in octets;
        /// </summary>
        public ulong Size
        {
            get;
            set;
        }

        /// <summary>
        /// Image identification is the identification of the Image(s)
        /// to be activated, and may contain information like
        /// manufacturer, device type, version information, etc.
        /// </summary>
        public byte[] Identification
        {
            get;
            set;
        }

        /// <summary>
        /// Image signature is the signature of the Image(s) to be activated.
        /// </summary>
        public byte[] Signature
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            if (GXByteBuffer.IsAsciiString(Identification))
            {
                sb.Append(ASCIIEncoding.ASCII.GetString(Identification));
            }
            else
            {
                sb.Append(Internal.GXCommon.ToHex(Identification, false));
            }
            sb.Append(" ");
            if (GXByteBuffer.IsAsciiString(Signature))
            {
                sb.Append(ASCIIEncoding.ASCII.GetString(Signature));
            }
            else
            {
                sb.Append(Internal.GXCommon.ToHex(Signature, false));
            }
            sb.Append(" ");
            sb.Append(Convert.ToString(Size));
            return sb.ToString();
        }
    }
}
