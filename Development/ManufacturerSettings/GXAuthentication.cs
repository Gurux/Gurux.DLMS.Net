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
using System.ComponentModel;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>
    /// Stores the authentication mechanism, credentials, and client address used to connect to a server.
    /// </summary>
#if !WINDOWS_UWP
    [Serializable]
#endif
    public class GXAuthentication
    {
        /// <summary>
        /// Initializes authentication settings.
        /// </summary>
        public GXAuthentication()
        {
        }

        /// <summary>
        /// Returns the name of the configured authentication mechanism.
        /// </summary>
        /// <returns>The authentication mechanism name.</returns>
        public override string ToString()
        {
            return Type.ToString();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXAuthentication" /> class.
        /// </summary>
        /// <param name="type">Authentication type</param>
        /// <param name="clientAddress">Client address.</param>
        public GXAuthentication(Authentication type, int clientAddress) :
            this(type, "", clientAddress)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXAuthentication" /> class.
        /// </summary>
        /// <param name="pw">Used password.</param>
        /// <param name="clientAddress">Client address.</param>
        /// <param name="type">The authentication mechanism. For no authentication, the password is cleared.</param>
        public GXAuthentication(Authentication type, string pw, int clientAddress)
        {
            Type = type;
            if (type == Authentication.None)
            {
                Password = "";
            }
            else
            {
                Password = pw;
            }
            ClientAddress = clientAddress;
        }

        /// <summary>
        /// Gets or sets whether these authentication settings are selected.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(false)]
        public bool Selected
        {
            get;
            set;
        }

        /// <summary>
        /// Authentication type
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        public Authentication Type
        {
            get;
            set;
        }

        /// <summary>
        /// Name of authentication.
        /// </summary>
        [DefaultValue(null)]
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether the connection uses a pre-established association.
        /// </summary>
        [DefaultValue(false)]
        public bool PreEstablished
        {
            get;
            set;
        }

        /// <summary>
        /// Client address.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(0)]
        public int ClientAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the legacy client identifier. Use <see cref="ClientAddress" /> instead; assigned values are converted to an integer.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(0)]
        public object ClientID
        {
            get
            {
                return ClientAddress;
            }
            set
            {
                ClientAddress = Convert.ToInt32(value);
            }
        }

        /// <summary>
        /// Used password.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(null)]
        public string Password
        {
            get;
            set;
        }
    }
}
