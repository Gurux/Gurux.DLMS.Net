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
    /// <summary>Stores the callbacks used for PDU inspection, key lookup and external cryptographic operations.</summary>
    internal class GXCryptoNotifier
    {
        /// <summary>Receives a PDU and the object that produced it.</summary>
        internal Action<object, byte[]> pdu;

        /// <summary>Supplies cryptographic keys requested by the client or translator.</summary>
        internal Action<object, GXCryptoKeyParameter> keys;

        /// <summary>
        /// Encrypt or decrypt the data using external Hardware Security Module.
        /// </summary>
        internal Action<object, GXCryptoKeyParameter> crypto;
    }
}
