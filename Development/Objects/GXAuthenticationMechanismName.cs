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
using System.Xml.Serialization;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Identifies the authentication mechanism used by a DLMS association.
    /// </summary>
    public class GXAuthenticationMechanismName
    {       
        /// <summary>
        /// Initializes a new instance of the <see cref="GXAuthenticationMechanismName" /> class.
        /// </summary>
        public GXAuthenticationMechanismName()
        {
            JointIsoCtt = 2;
            Country = 16;
            CountryName = 756;
            IdentifiedOrganization = 5;
            DlmsUA = 8;
            AuthenticationMechanismName = 2;
            MechanismId = Authentication.None;
        }

        /// <summary>
        /// Gets or sets the joint ISO/ITU-T branch of the object identifier.
        /// </summary>
        [XmlIgnore()]
        public byte JointIsoCtt
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the country branch of the object identifier.
        /// </summary>
        [XmlIgnore()]
        public byte Country
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the country identifier in the object identifier.
        /// </summary>
        [XmlIgnore()]
        public UInt16 CountryName
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the organization branch of the object identifier.
        /// </summary>
        [XmlIgnore()]
        public byte IdentifiedOrganization
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the DLMS User Association identifier component.
        /// </summary>
        [XmlIgnore()]
        public byte DlmsUA
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the authentication-mechanism branch of the object identifier.
        /// </summary>
        [XmlIgnore()]
        public byte AuthenticationMechanismName
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the authentication mechanism identifier.
        /// </summary>
        public Authentication MechanismId
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return JointIsoCtt.ToString() + " " + Country.ToString() + " " + 
                CountryName.ToString() + " " + IdentifiedOrganization.ToString() + " " + 
                DlmsUA.ToString() + " " + AuthenticationMechanismName.ToString() + " " + 
                MechanismId.ToString();
        }
    }
}
