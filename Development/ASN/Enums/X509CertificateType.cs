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

namespace Gurux.DLMS.ASN.Enums
{

    /// <summary>
    /// Identifies X.509 certificate extension object identifiers.
    /// </summary>
    public enum X509CertificateType
    {
        /// <summary>
        /// No value is specified.
        /// </summary>
        None,

        /// <summary>
        /// Old Authority Key Identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.1</c>.</remarks>
        OldAuthorityKeyIdentifier,

        /// <summary>
        /// Old Primary Key Attributes.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.2</c>.</remarks>
        OldPrimaryKeyAttributes,

        /// <summary>
        /// Certificate Policies.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.3</c>.</remarks>
        CertificatePolicies,

        /// <summary>
        /// Primary key usage restriction extension.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.4</c>.</remarks>
        OrimaryKeyUsageRestriction,

        /// <summary>
        /// Subject Directory Attributes.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.9</c>.</remarks>
        SubjectDirectoryAttributes,

        /// <summary>
        /// Subject Key Identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.14</c>.</remarks>
        SubjectKeyIdentifier,

        /// <summary>
        /// Key Usage.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.15</c>.</remarks>
        KeyUsage,

        /// <summary>
        /// Private Key Usage Period.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.16</c>.</remarks>
        PrivateKeyUsagePeriod,

        /// <summary>
        /// Subject Alternative Name.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.17</c>.</remarks>
        SubjectAlternativeName,

        /// <summary>
        /// Issuer Alternative Name.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.18</c>.</remarks>
        IssuerAlternativeName,

        /// <summary>
        /// Basic Constraints.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.19</c>.</remarks>
        BasicConstraints,

        /// <summary>
        /// Crl Number.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.20</c>.</remarks>
        CrlNumber,

        /// <summary>
        /// Reason Code.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.21</c>.</remarks>
        ReasonCode,

        /// <summary>
        /// Hold Instruction Code.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.23</c>.</remarks>
        HoldInstructionCode,

        /// <summary>
        /// Invalidity Date.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.24</c>.</remarks>
        InvalidityDate,

        /// <summary>
        /// Delta Crl Indicator.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.27</c>.</remarks>
        DeltaCrlIndicator,

        /// <summary>
        /// Issuing Distribution Point.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.28</c>.</remarks>
        IssuingDistributionPoint,

        /// <summary>
        /// Certificate Issuer.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.29</c>.</remarks>
        CertificateIssuer,

        /// <summary>
        /// Name Constraints.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.30</c>.</remarks>
        NameConstraints,

        /// <summary>
        /// Crl Distribution Points.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.31</c>.</remarks>
        CrlDistributionPoints,

        /// <summary>
        /// Certificate Policies2.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.32</c>.</remarks>
        CertificatePolicies2,

        /// <summary>
        /// Policy Mappings.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.33</c>.</remarks>
        PolicyMappings,

        /// <summary>
        /// Authority Key Identifier.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.35</c>.</remarks>
        AuthorityKeyIdentifier,

        /// <summary>
        /// Policy Constraints.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.36</c>.</remarks>
        PolicyConstraints,

        /// <summary>
        /// Extended Key Usage.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.37</c>.</remarks>
        ExtendedKeyUsage,

        /// <summary>
        /// Freshest Crl.
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.29.46</c>.</remarks>
        FreshestCrl
    }
}