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

using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Push protection parameters.
    /// </summary>
    public class GXPushProtectionParameters
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXPushProtectionParameters" /> class.
        /// </summary>

        public GXPushProtectionParameters()
        {
            KeyInfo = new GXDLMSDataProtectionKey();
        }

        /// <summary>
        /// Protection type.
        /// </summary>
        public ProtectionType ProtectionType
        {
            get;
            set;
        }

        /// <summary>
        /// Transaction Id.
        /// </summary>
        public byte[] TransactionId
        {
            get;
            set;
        }

        /// <summary>
        /// Originator system title.
        /// </summary>
        public byte[] OriginatorSystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Recipient system title.
        /// </summary>
        public byte[] RecipientSystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Other information.
        /// </summary>
        public byte[] OtherInformation
        {
            get;
            set;
        }

        /// <summary>
        /// Key info.
        /// </summary>
        public GXDLMSDataProtectionKey KeyInfo
        {
            get;
            set;
        }
    }
}
