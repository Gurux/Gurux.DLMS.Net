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

namespace Gurux.DLMS.ASN
{
    /// <summary>
    /// Represents an ASN.1 UTF8String value.
    /// </summary>
    public class GXAsn1Utf8String
    {
        /// <summary>
        /// Initializes a UTF8String with no text assigned.
        /// </summary>
        public GXAsn1Utf8String()
        {

        }

        /// <summary>
        /// Initializes a UTF8String with the supplied text.
        /// </summary>
        /// <param name="str">UTF8 String.</param>
        public GXAsn1Utf8String(string str)
        {
            Value = str;
        }

        /// <summary>
        /// Gets or sets the string represented by this ASN.1 value.
        /// </summary>
        public string Value
        {
            get;
            private set;
        }

        /// <summary>
        /// Returns a textual representation of this value.
        /// </summary>
        /// <returns>The formatted value.</returns>
        public override sealed string ToString()
        {
            return Value;
        }
    }

}