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

namespace Gurux.DLMS.ASN.Enums
{

    /// <summary>
    /// Identifies the attributes used in X.509 distinguished names.
    /// </summary>
    public enum X509Name
    {
        /// <summary>
        /// No value is specified.
        /// </summary>
        None,

        /// <summary>country code - StringType(SIZE(2)) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.6</c>.</remarks>
        C,

        /// <summary>organization - StringType(SIZE(1..64)) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.10</c>.</remarks>
        O,

        /// <summary>organizational unit name - StringType(SIZE(1..64)) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.11</c>.</remarks>
        OU,

        /// <summary>Title </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.12</c>.</remarks>
        T,

        /// <summary>common name - StringType(SIZE(1..64)) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.3</c>.</remarks>
        CN,

        /// <summary>street - StringType(SIZE(1..64)) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.9</c>.</remarks>
        STREET,

        /// <summary>device serial number name - StringType(SIZE(1..64)) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.5</c>.</remarks>
        SerialNumber,

        /// <summary>locality name - StringType(SIZE(1..64)) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.7</c>.</remarks>
        L,

        /// <summary>state, or province name - StringType(SIZE(1..64)) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.8</c>.</remarks>
        ST,

        /// <summary>Naming attributes of type X520name </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.4</c>.</remarks>
        SurName,

        /// <summary>Given name. </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.42</c>.</remarks>
        GivenName,

        /// <summary>Initials. </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.43</c>.</remarks>
        Initials,

        /// <summary>Generation. </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.44</c>.</remarks>
        Generation,

        /// <summary>Unique identifier. </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.45</c>.</remarks>
        UniqueIdentifier,

        /// <summary>businessCategory - DirectoryString(SIZE(1..128)) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.15</c>.</remarks>
        BusinessCategory,

        /// <summary>postalCode - DirectoryString(SIZE(1..40)) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.17</c>.</remarks>
        PostalCode,

        /// <summary>dnQualifier - DirectoryString(SIZE(1..64)) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.46</c>.</remarks>
        DnQualifier,

        /// <summary>RFC 3039 Pseudonym - DirectoryString(SIZE(1..64)) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.65</c>.</remarks>
        Pseudonym,

        /// <summary>RFC 3039 DateOfBirth - GeneralizedTime - YYYYMMDD000000Z </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.6.1.5.5.7.9.1</c>.</remarks>
        DateOfBirth,

        /// <summary>RFC 3039 PlaceOfBirth - DirectoryString(SIZE(1..128)) </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.6.1.5.5.7.9.2</c>.</remarks>
        PlaceOfBirth,

        /// <summary>RFC 3039 DateOfBirth - PrintableString (SIZE(1 -- "M", "F", "m" or "f") </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.6.1.5.5.7.9.3</c>.</remarks>
        Gender,

        /// <summary>RFC 3039 CountryOfCitizenship - PrintableString (SIZE (2 -- ISO 3166)) codes only </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.6.1.5.5.7.9.4</c>.</remarks>
        CountryOfCitizenship,

        /// <summary>RFC 3039 CountryOfCitizenship - PrintableString (SIZE (2 -- ISO 3166)) codes only </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.6.1.5.5.7.9.5</c>.</remarks>
        CountryOfResidence,

        /// <summary>ISIS-MTT NameAtBirth - DirectoryString(SIZE(1..64)) </summary>
        /// <remarks>ASN.1 object identifier: <c>1.3.36.8.3.14</c>.</remarks>
        NameAtBirth,

        /// <summary>RFC 3039 PostalAddress - SEQUENCE SIZE (1..6 OF DirectoryString(SIZE(1..30))) </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.16</c>.</remarks>
        PostalAddress,

        /// <summary>RFC 2256 dmdName </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.54</c>.</remarks>
        DmdName,

        /// <summary>id-at-telephoneNumber </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.20</c>.</remarks>
        TelephoneNumber,

        /// <summary>id-at-name </summary>
        /// <remarks>ASN.1 object identifier: <c>2.5.4.41</c>.</remarks>
        Name,

        /// <summary>email address in Verisign certificates </summary>
        /// <remarks>ASN.1 object identifier: <c>1.2.840.113549.1.9.1</c>.</remarks>
        E,

        /// <summary>
        /// Domain component
        /// </summary>
        /// <remarks>ASN.1 object identifier: <c>0.9.2342.19200300.100.1.25</c>.</remarks>
        DC,

        /// <summary>LDAP User id. </summary>
        /// <remarks>ASN.1 object identifier: <c>0.9.2342.19200300.100.1.1</c>.</remarks>
        UID
    }
}