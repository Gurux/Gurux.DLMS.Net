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

using Gurux.DLMS.ASN.Enums;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.ASN
{
    /// <summary>
    /// Associates a PKCS #10 signing request with its requested DLMS certificate purpose.
    /// </summary>
    public class GXCertificateRequest
    {
        /// <summary>
        /// Initializes a certificate request without an assigned signing request or purpose.
        /// </summary>
        public GXCertificateRequest()
        {

        }

        /// <summary>
        /// Creates a certificate request with its intended certificate usage.
        /// </summary>
        /// <param name="certificateType">The certificate type.</param>
        /// <param name="certificate">The certificate.</param>
        public GXCertificateRequest(CertificateType certificateType, GXPkcs10 certificate)
        {
            Certificate = certificate;
            CertificateType = certificateType;
        }

        /// <summary>
        /// Gets or sets the DLMS certificate purpose requested for the public key.
        /// </summary>
        public CertificateType CertificateType
        {
            get;
            set;
        }

        /// <summary>
        /// Indicates the purpose for which the certified public key is used.
        /// </summary>
        public ExtendedKeyUsage ExtendedKeyUsage
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the PKCS #10 certificate signing request.
        /// </summary>
        public GXPkcs10 Certificate
        {
            get;
            set;
        }
    }
}