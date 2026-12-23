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

namespace Gurux.DLMS.Ecdsa
{
    /// <summary>
    /// DLMS specific exception class for certificate exceptions.
    /// </summary>
    /// <remarks>
    /// https://www.gurux.fi/Gurux.DLMS.Secure
    /// </remarks>
#if !WINDOWS_UWP
    [Serializable]
#endif //!WINDOWS_UWP
    public class GXDLMSCertificateException : Exception
    {
        /// <summary>
        /// Initializes a certificate error with the supplied error details.
        /// </summary>
        /// <param name="message">The message.</param>
        public GXDLMSCertificateException(string message)
            : base(message)
        {
            HelpLink = "https://gurux.fi/Gurux.DLMS.Secure";
        }

        /// <summary>
        /// Initializes a certificate error with the default exception message.
        /// </summary>
        public GXDLMSCertificateException()
        {
            HelpLink = "https://gurux.fi/Gurux.DLMS.Secure";
        }

        /// <summary>
        /// Initializes a certificate error with a message and the exception that caused it.
        /// </summary>
        /// <param name="message">The message.</param>
        /// <param name="innerException">The inner exception.</param>
        public GXDLMSCertificateException(string message, Exception innerException) : base(message, innerException)
        {
            HelpLink = "https://gurux.fi/Gurux.DLMS.Secure";
        }
    }
}
