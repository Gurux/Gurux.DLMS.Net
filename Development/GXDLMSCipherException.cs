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

namespace Gurux.DLMS
{
    /// <summary>
    /// Reports a failure while processing a ciphered DLMS message.
    /// </summary>
    public class GXDLMSCipherException : Exception
    {
        /// <summary>
        /// Initializes a new instance with the specified error information.
        /// </summary>
        /// <param name="message">Message describing the error.</param>
        public GXDLMSCipherException(string message)
            : base(message)
        {

        }

        /// <summary>
        /// Initializes a new instance with the specified error information.
        /// </summary>
        public GXDLMSCipherException()
        {
        }

        /// <summary>
        /// Initializes a new instance with the specified error information.
        /// </summary>
        /// <param name="message">Message describing the error.</param>
        /// <param name="innerException">Exception that caused this error.</param>
        public GXDLMSCipherException(string message, Exception innerException) : base(message, innerException)
        {
        }
    }
}
