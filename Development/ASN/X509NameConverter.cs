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
using System;

namespace Gurux.DLMS.ASN
{
    /// <summary>
    /// Converts between X509Name values and ASN.1 object identifier strings.
    /// </summary>
    public static class X509NameConverter
    {
        /// <summary>
        /// Returns the dotted ASN.1 object identifier for the specified value.
        /// </summary>
        /// <param name="value">The input value.</param>
        /// <returns>The dotted object identifier.</returns>
        public static string GetString(X509Name value)
        {
            string ret;
            switch (value)
            {
                case X509Name.C:
                    ret = "2.5.4.6";
                    break;
                case X509Name.O:
                    ret = "2.5.4.10";
                    break;
                case X509Name.OU:
                    ret = "2.5.4.11";
                    break;
                case X509Name.T:
                    ret = "2.5.4.12";
                    break;
                case X509Name.CN:
                    ret = "2.5.4.3";
                    break;
                case X509Name.STREET:
                    ret = "2.5.4.9";
                    break;
                case X509Name.SerialNumber:
                    ret = "2.5.4.5";
                    break;
                case X509Name.L:
                    ret = "2.5.4.7";
                    break;
                case X509Name.ST:
                    ret = "2.5.4.8";
                    break;
                case X509Name.SurName:
                    ret = "2.5.4.4";
                    break;
                case X509Name.GivenName:
                    ret = "2.5.4.42";
                    break;
                case X509Name.Initials:
                    ret = "2.5.4.43";
                    break;
                case X509Name.Generation:
                    ret = "2.5.4.44";
                    break;
                case X509Name.UniqueIdentifier:
                    ret = "2.5.4.45";
                    break;
                case X509Name.BusinessCategory:
                    ret = "2.5.4.15";
                    break;
                case X509Name.PostalCode:
                    ret = "2.5.4.17";
                    break;
                case X509Name.DnQualifier:
                    ret = "2.5.4.46";
                    break;
                case X509Name.Pseudonym:
                    ret = "2.5.4.65";
                    break;
                case X509Name.DateOfBirth:
                    ret = "1.3.6.1.5.5.7.9.1";
                    break;
                case X509Name.PlaceOfBirth:
                    ret = "1.3.6.1.5.5.7.9.2";
                    break;
                case X509Name.Gender:
                    ret = "1.3.6.1.5.5.7.9.3";
                    break;
                case X509Name.CountryOfCitizenship:
                    ret = "1.3.6.1.5.5.7.9.4";
                    break;
                case X509Name.CountryOfResidence:
                    ret = "1.3.6.1.5.5.7.9.5";
                    break;
                case X509Name.NameAtBirth:
                    ret = "1.3.36.8.3.14";
                    break;
                case X509Name.PostalAddress:
                    ret = "2.5.4.16";
                    break;
                case X509Name.DmdName:
                    ret = "2.5.4.54";
                    break;
                case X509Name.TelephoneNumber:
                    ret = "2.5.4.20";
                    break;
                case X509Name.Name:
                    ret = "2.5.4.41";
                    break;
                case X509Name.E:
                    ret = "1.2.840.113549.1.9.1";
                    break;
                case X509Name.DC:
                    ret = "0.9.2342.19200300.100.1.25";
                    break;
                case X509Name.UID:
                    ret = "0.9.2342.19200300.100.1.1";
                    break;
                default:
                    throw new ArgumentOutOfRangeException("Invalid X509Name. " + value);
            }
            return ret;
        }

        /// <summary>
        /// Converts a dotted ASN.1 object identifier to its corresponding enumeration value.
        /// </summary>
        /// <param name="value">The input value.</param>
        /// <returns>The corresponding enumeration value.</returns>
        public static X509Name FromString(string value)
        {
            X509Name ret;
            switch (value)
            {
                case "2.5.4.6":
                    ret = X509Name.C;
                    break;
                case "2.5.4.10":
                    ret = X509Name.O;
                    break;
                case "2.5.4.11":
                    ret = X509Name.OU;
                    break;
                case "2.5.4.12":
                    ret = X509Name.T;
                    break;
                case "2.5.4.3":
                    ret = X509Name.CN;
                    break;
                case "2.5.4.9":
                    ret = X509Name.STREET;
                    break;
                case "2.5.4.5":
                    ret = X509Name.SerialNumber;
                    break;
                case "2.5.4.7":
                    ret = X509Name.L;
                    break;
                case "2.5.4.8":
                    ret = X509Name.ST;
                    break;
                case "2.5.4.4":
                    ret = X509Name.SurName;
                    break;
                case "2.5.4.42":
                    ret = X509Name.GivenName;
                    break;
                case "2.5.4.43":
                    ret = X509Name.Initials;
                    break;
                case "2.5.4.44":
                    ret = X509Name.Generation;
                    break;
                case "2.5.4.45":
                    ret = X509Name.UniqueIdentifier;
                    break;
                case "2.5.4.15":
                    ret = X509Name.BusinessCategory;
                    break;
                case "2.5.4.17":
                    ret = X509Name.PostalCode;
                    break;
                case "2.5.4.46":
                    ret = X509Name.DnQualifier;
                    break;
                case "2.5.4.65":
                    ret = X509Name.Pseudonym;
                    break;
                case "1.3.6.1.5.5.7.9.1":
                    ret = X509Name.DateOfBirth;
                    break;
                case "1.3.6.1.5.5.7.9.2":
                    ret = X509Name.PlaceOfBirth;
                    break;
                case "1.3.6.1.5.5.7.9.3":
                    ret = X509Name.Gender;
                    break;
                case "1.3.6.1.5.5.7.9.4":
                    ret = X509Name.CountryOfCitizenship;
                    break;
                case "1.3.6.1.5.5.7.9.5":
                    ret = X509Name.CountryOfResidence;
                    break;
                case "1.3.36.8.3.14":
                    ret = X509Name.NameAtBirth;
                    break;
                case "2.5.4.16":
                    ret = X509Name.PostalAddress;
                    break;
                case "2.5.4.54":
                    ret = X509Name.DmdName;
                    break;
                case "2.5.4.20":
                    ret = X509Name.TelephoneNumber;
                    break;
                case "2.5.4.41":
                    ret = X509Name.Name;
                    break;
                case "1.2.840.113549.1.9.1":
                    ret = X509Name.E;
                    break;
                case "0.9.2342.19200300.100.1.25":
                    ret = X509Name.DC;
                    break;
                case "0.9.2342.19200300.100.1.1":
                    ret = X509Name.UID;
                    break;
                default:
                    ret = X509Name.None;
                    break;
            }
            return ret;
        }
    }
}