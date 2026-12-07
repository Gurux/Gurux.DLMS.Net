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

using Gurux.DLMS.Ecdsa;
using System;
using System.Collections.Generic;
using System.IO;

namespace Gurux.DLMS.ASN
{
    /// <summary>
    /// Stores PKCS #8 private-key containers and supports lookup by the associated public key.
    /// </summary>
    public class GXPkcs8Collection : List<GXPkcs8>
    {
        /// <summary>
        /// Finds the private-key container whose public key matches the supplied key.
        /// </summary>
        /// <param name="key">The public key associated with the desired private key.</param>
        /// <returns>The matching private key container, or null if none is found.</returns>
        public GXPkcs8 Find(GXPublicKey key)
        {
            foreach(GXPkcs8 it in this)
            {
                if (it.PublicKey.Equals(key))
                {
                    return it;
                }
            }
            return null;
        }

        /// <summary>
        /// Loads PKCS #8 key containers from PEM and CER files in a directory, skipping files that cannot be parsed.
        /// </summary>
        /// <param name="path">The certificate directory to search.</param>
        public void Import(string path)
        {
            foreach (string it in Directory.GetFiles(path))
            {
                string ext = Path.GetExtension(it);
                if (string.Compare(ext, ".pem", true) == 0 || string.Compare(ext, ".cer", true) == 0)
                {
                    try
                    {
                        GXPkcs8 cert = GXPkcs8.Load(it);
                        Add(cert);
                    }
                    catch (Exception)
                    {
                        System.Diagnostics.Debug.WriteLine("Failed to load PKCS #8 certificate." + it);
                    }
                }
            }
        }
    }
}