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
using System.ComponentModel;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>
    /// Specifies the protocol used to start a meter connection.
    /// </summary>
    public enum StartProtocolType
    {
        /// <summary>
        /// IEC.
        /// </summary>
        IEC = 1,

        /// <summary>
        /// DLMS.
        /// </summary>
        DLMS = 2
    }

    /// <summary>
    /// Contains manufacturer-specific communication settings and OBIS code definitions.
    /// </summary>
#if !WINDOWS_UWP
    [Serializable]
#endif
    public class GXManufacturer
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXManufacturer" /> class.
        /// </summary>
        public GXManufacturer()
        {
            StartProtocol = StartProtocolType.IEC;
            ObisCodes = new GXObisCodeCollection();
            Settings = new List<GXAuthentication>();
            ServerSettings = new List<GXServerAddress>();
        }

        /// <summary>
        /// Manufacturer Identification.
        /// </summary>
        /// <remarks>
        /// Device returns manufacturer ID when connection to the meter is made.
        /// </remarks>
        public string Identification
        {
            get;
            set;
        }

        /// <summary>
        /// Real name of the manufacturer.
        /// </summary>
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// Is Logical name referencing used.
        /// </summary>
        [DefaultValue(false)]
        [XmlElement("UseLN")]
        public bool UseLogicalNameReferencing
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the manufacturer-specific OBIS code definitions.
        /// </summary>
#if !WINDOWS_UWP
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [Browsable(false)]
#endif
        public GXObisCodeCollection ObisCodes
        {
            get;
            set;
        }

        /// <summary>
        /// Is IEC 62056-47 supported.
        /// </summary>
        [DefaultValue(false)]
        //[Obsolete("Use Objects", false)]
        public bool UseIEC47
        {
            get;
            set;
        }

        /// <summary>
        /// Used standard.
        /// </summary>
        [DefaultValue(Standard.DLMS)]
        public Standard Standard
        {
            get;
            set;
        }

        /// <summary>
        /// Standard says that Time zone is from normal time to UTC in minutes.
        /// If meter is configured to use UTC time (UTC to normal time) set this to true.
        /// Example. Italy, Saudi Arabia and India standards are using UTC time zone, not DLMS standard time zone.
        /// </summary>
        [DefaultValue(false)]
        public bool UtcTimeZone
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the IEC address sent before starting HDLC communication when required by the meter.
        /// </summary>
        [DefaultValue(null)]
        public string IecAddress
        {
            get;
            set;
        }



        /// <summary>
        /// Is IEC 62056-21 skipped when using serial port connection.
        /// </summary>
        [DefaultValue(StartProtocolType.IEC)]
        public StartProtocolType StartProtocol
        {
            get;
            set;
        }

        /// <summary>
        /// Web address where is more information.
        /// </summary>
        public string WebAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Address info.
        /// </summary>
        public string Address
        {
            get;
            set;
        }


        /// <summary>
        /// Additional info.
        /// </summary>
        public string Info
        {
            get;
            set;
        }

        /// <summary>
        /// Is manufacturer setting removed.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [XmlIgnore()]
        public bool Removed
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the available authentication configurations.
        /// </summary>
        // [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public List<GXAuthentication> Settings
        {
            get;
            set;
        }

        /// <summary>
        /// Server settings
        /// </summary>
        public List<GXServerAddress> ServerSettings
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the manufacturer-specific behavior flags.
        /// </summary>
        public ManufactureSettings ManucatureSettings
        {
            get;
            set;
        }

        /// <summary>
        /// Used GMAC Security type.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(Gurux.DLMS.Enums.Security.None)]
        public Gurux.DLMS.Enums.Security Security
        {
            get;
            set;
        }

        /// <summary>
        /// Used Signing.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(Signing.None)]
        public Signing Signing
        {
            get;
            set;
        }


        /// <summary>
        /// System Title.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(null)]
        public byte[] SystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Server System Title.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(null)]
        public byte[] ServerSystemTitle
        {
            get;
            set;
        }


        /// <summary>
        /// GMAC block cipher key.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(null)]
        public byte[] BlockCipherKey
        {
            get;
            set;
        }

        /// <summary>
        /// GMAC authentication key.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(null)]
        public byte[] AuthenticationKey
        {
            get;
            set;
        }

        /// <summary>
        /// Finds the manufacturer authentication settings for the requested authentication level.
        /// </summary>
        /// <param name="authentication">The authentication.</param>
        /// <returns>The first matching authentication settings, or null when no match exists.</returns>
        public GXAuthentication GetAuthentication(Authentication authentication)
        {
            foreach (GXAuthentication it in Settings)
            {
                if (it.Type == authentication)
                {
                    return it;
                }
            }
            return null;
        }

        /// <summary>
        /// Returns the selected authentication settings, or the first available settings.
        /// </summary>
        /// <returns>The selected settings, the first available settings if none are selected, or null when the list is empty.</returns>
        public GXAuthentication GetActiveAuthentication()
        {
            foreach (GXAuthentication it in Settings)
            {
                if (it.Selected)
                {
                    return it;
                }
            }
            if (Settings.Count != 0)
            {
                return Settings[0];
            }
            return null;
        }

        /// <summary>
        /// Finds the server address settings for the requested address type.
        /// </summary>
        /// <param name="type">The requested type.</param>
        /// <returns>The first matching server address settings, or null when no match exists.</returns>
        public GXServerAddress GetServer(HDLCAddressType type)
        {
            foreach (GXServerAddress it in this.ServerSettings)
            {
                if (it.HDLCAddress == type)
                {
                    return it;
                }
            }
            return null;
        }

        /// <summary>
        /// Returns the selected server address settings, or the first available settings.
        /// </summary>
        /// <returns>The selected server settings, the first available settings if none are selected, or null when the list is empty.</returns>
        public GXServerAddress GetActiveServer()
        {
            foreach (GXServerAddress it in this.ServerSettings)
            {
                if (it.Selected)
                {
                    return it;
                }
            }
            if (this.ServerSettings.Count != 0)
            {
                return this.ServerSettings[0];
            }
            return null;
        }

        /// <summary>
        /// Returns the manufacturer identification and display name.
        /// </summary>
        /// <returns>The identification in brackets followed by the manufacturer name.</returns>
        public override string ToString()
        {
            return "["+ Identification + "] " + Name;
        }

        /// <summary>
        /// Supported interface types.
        /// </summary>
        [DefaultValue(0)]
        public UInt32 SupporterdInterfaces
        {
            get;
            set;
        }

        /// <summary>
        /// IEC serial number can be used with HDLC framing.
        /// </summary>
        public string IecSerialNumber
        {
            get;
            set;
        }
    }
}