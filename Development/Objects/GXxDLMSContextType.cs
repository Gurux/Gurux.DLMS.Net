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

using Gurux.DLMS.Enums;
using System;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Contains the service capabilities and message-size limits of an xDLMS association.
    /// </summary>
    public class GXxDLMSContextType
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXxDLMSContextType" /> class.
        /// </summary>
        public GXxDLMSContextType()
        {
            DlmsVersionNumber = 6;
        }

        /// <summary>
        /// Gets or sets the supported xDLMS services.
        /// </summary>
        public Conformance Conformance
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the maximum PDU size, in bytes, that the association can receive.
        /// </summary>
        public UInt16 MaxReceivePduSize
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the maximum PDU size, in bytes, that the association can send.
        /// </summary>
        public UInt16 MaxSendPduSize
        {
            get;
            set;
        }

        /// <summary>
        /// Dlms Version Number.
        /// </summary>
        public Byte DlmsVersionNumber
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the quality of service requested for the association.
        /// </summary>
        public sbyte QualityOfService
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the ciphering information exchanged during association establishment.
        /// </summary>
        public byte[] CypheringInfo
        {
            get;
            set;
        }


        /// <inheritdoc />
        public override string ToString()
        {
            return Conformance + " " + MaxReceivePduSize.ToString() + " " + MaxSendPduSize.ToString()
                 + " " + DlmsVersionNumber.ToString() + " " + QualityOfService.ToString() + " " +
                 Internal.GXCommon.ToHex(CypheringInfo, true);
        }
    };
}
