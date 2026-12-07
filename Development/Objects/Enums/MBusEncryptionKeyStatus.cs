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
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Gurux.DLMS.Objects.Enums
{
/// <summary>
/// Reports how far configuration and transfer of the M-Bus encryption key have progressed.
/// </summary>
/// <remarks>
/// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
/// </remarks>
public enum MBusEncryptionKeyStatus
{
    /// <summary>
    /// No M-Bus encryption key is configured.
    /// </summary>
    /// <remarks>
    /// COSEM enumeration code: 0 (0x00).
    /// </remarks>
    NoEncryptionKey = 0,

    /// <summary>
    /// The key has been set locally.
    /// </summary>
    /// <remarks>
    /// COSEM enumeration code: 1 (0x01).
    /// </remarks>
    EncryptionKeySet,

    /// <summary>
    /// The key has been transferred to the M-Bus device.
    /// </summary>
    /// <remarks>
    /// COSEM enumeration code: 2 (0x02).
    /// </remarks>
    EncryptionKeyTransferred,

    /// <summary>
    /// The key has both been set locally and transferred to the M-Bus device.
    /// </summary>
    /// <remarks>
    /// COSEM enumeration code: 3 (0x03).
    /// </remarks>
    EncryptionKeySetAndTransferred,

    /// <summary>
    /// The configured key is being used for M-Bus encryption.
    /// </summary>
    /// <remarks>
    /// COSEM enumeration code: 4 (0x04).
    /// </remarks>
    EncryptionKeyInUse
}
}
