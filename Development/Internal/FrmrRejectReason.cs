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

namespace Gurux.DLMS.Internal
{
    /// <summary>
    /// FRMR reject reasons.
    /// </summary>
    [Flags]
    public enum FrmrRejectReason : byte
    {
        /// <summary>
        /// No value is specified.
        /// </summary>
        None = 0,

        /// <summary>
        /// Control field is invalid.
        /// </summary>
        InvalidControlField = 1,   // W
        /// <summary>
        /// Frame state is invalid.
        /// </summary>
        InvalidFrameState = 2,   // X
        /// <summary>
        /// Indicates that the information provided exceeds the allowed length.
        /// </summary>
        InformationTooLong = 4,   // Y
        /// <summary>
        /// Invalid N(R)
        /// </summary>
        InvalidNr = 8    // Z
    }
}
