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
namespace Gurux.DLMS.Extension
{
    /// <summary>
    /// Provides external key storage and cryptographic operations for DLMS communication.
    /// </summary>
    public interface IGXDLMSExtension
    {
        /// <summary>
        /// Retrieves the cryptographic keys requested in the supplied parameters from external storage.
        /// </summary>
        /// <param name="sender">The object requesting the keys.</param>
        /// <param name="args">Identifies the requested key and carries the key material supplied by the extension.</param>
        void GetKeys(object sender, GXCryptoKeyParameter args);

        /// <summary>
        /// Called to encrypt or decrypt the data using external Hardware Security Module.
        /// </summary>
        /// <param name="sender">The object requesting the cryptographic operation.</param>
        /// <param name="args">The operation parameters and input data, updated with the operation result.</param>
        void Crypt(object sender, GXCryptoKeyParameter args);
    }
}
