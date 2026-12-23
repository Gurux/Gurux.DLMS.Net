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

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Contains identification and signal-quality information for the serving GSM cell.
    /// </summary>
    public class GXDLMSGSMCellInfo
    {
        /// <summary>
        /// Four byte cell ID.
        /// </summary>
        public UInt32 CellId
        {
            get;
            set;
        }

        /// <summary>
        ///  Two byte location area code (LAC).
        /// </summary>
        public UInt16 LocationId
        {
            get;
            set;
        }

        /// <summary>
        ///  Signal quality.
        /// </summary>
        public byte SignalQuality
        {
            get;
            set;
        }

        /// <summary>
        /// Bit Error Rate.
        /// </summary>
        public byte Ber
        {
            get;
            set;
        }

        /// <summary>
        /// Mobile Country Code.
        /// </summary>
        public UInt16 MobileCountryCode
        {
            get;
            set;
        }

        /// <summary>
        ///  Mobile Network Code.
        /// </summary>
        public UInt16 MobileNetworkCode
        {
            get;
            set;
        }

        /// <summary>
        ///  Absolute radio frequency channel number.
        /// </summary>
        public UInt32 ChannelNumber
        {
            get;
            set;
        }

    }
}
