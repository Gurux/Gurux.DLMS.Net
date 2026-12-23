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
namespace Gurux.DLMS.Objects
{

    /// <summary>Identifies an attestation certificate using its entity and ASN.1 identity octets.</summary>
    public class GXDLMSAttestationCertificate
    {

        /// <summary>Certificate role: zero root CA, one qualification CA, two manufacturer CA, three device certificate.</summary>
        public byte CertificateEntity { get; set; }

        /// <summary>ASN.1 encoded certificate serial number.</summary>
        public byte[] SerialNumber { get; set; } = [];

        /// <summary>ASN.1 encoded issuer name.</summary>
        public byte[] Issuer { get; set; } = [];

        /// <summary>ASN.1 encoded subject name.</summary>
        public byte[] Subject { get; set; } = [];

        /// <summary>Converts certificate information into its typed wire structure.</summary>
        /// <returns>Four certificate identity fields in normative order.</returns>
        internal GXStructure ToStructure()
        {
            return [new GXEnum(CertificateEntity), SerialNumber, Issuer, Subject];
        }

        /// <summary>Decodes a certificate information structure.</summary>
        /// <param name="value">The decoded four-field structure.</param>
        /// <returns>The certificate identity record.</returns>
        internal static GXDLMSAttestationCertificate FromStructure(object value)
        {
            IList<object> fields = (IList<object>)value;
            return new GXDLMSAttestationCertificate { CertificateEntity = Convert.ToByte(fields[0]), SerialNumber = (byte[])fields[1], Issuer = (byte[])fields[2], Subject = (byte[])fields[3] };
        }
    }
}
