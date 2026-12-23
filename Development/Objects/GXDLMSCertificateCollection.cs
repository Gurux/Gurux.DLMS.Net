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

using Gurux.DLMS.ASN;
using Gurux.DLMS.Objects.Enums;
using System.Collections.Generic;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Certificate info.
    /// </summary>
    public class GXDLMSCertificateCollection : List<GXDLMSCertificateInfo>
    {
        /// <summary>
        /// Finds the first certificate satisfying the entity and subject matching rules.
        /// </summary>
        /// <param name="entity">Certificate entity.</param>
        /// <param name="type">The requested certificate type; this implementation does not filter by type.</param>
        /// <param name="systemtitle">The system title converted to a subject for client certificate matching.</param>
        /// <returns>The first matching certificate, or null if none is found.</returns>
        /// <remarks>Server searches match the entity alone. Client searches also require an exact subject match.</remarks>
        public GXDLMSCertificateInfo Find(CertificateEntity entity, CertificateType type, byte[] systemtitle)
        {
            string subject = GXAsn1Converter.SystemTitleToSubject(systemtitle);
            foreach (GXDLMSCertificateInfo it in this)
            {
                if ((it.Entity == CertificateEntity.Server && entity == CertificateEntity.Server) ||
                    (it.Entity == CertificateEntity.Client && entity == CertificateEntity.Client)
                    && it.Subject == subject)
                {
                    return it;
                }
            }
            return null;
        }
    }
}
