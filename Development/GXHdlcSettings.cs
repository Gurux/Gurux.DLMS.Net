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
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects;

namespace Gurux.DLMS
{
    /// <summary>
    /// Configures HDLC information field lengths, window sizes and frame sequencing.
    /// </summary>
    public class GXHdlcSettings
    {
        private GXDLMSSettings settings;

        /// <summary>
        /// Initializes a new instance of the <see cref="GXHdlcSettings" /> class with the specified value.
        /// </summary>
        /// <param name="s">The protocol settings whose HDLC state is configured.</param>
        internal GXHdlcSettings(GXDLMSSettings s)
        {
            settings = s;
            MaxInfoRX = GXHdlcSettingsDefault.DefaultMaxInfoRX;
            MaxInfoTX = GXHdlcSettingsDefault.DefaultMaxInfoTX;
            WindowSizeRX = GXHdlcSettingsDefault.DefaultWindowSizeRX;
            WindowSizeTX = GXHdlcSettingsDefault.DefaultWindowSizeTX;
        }

        /// <summary>
        /// Copies the information field lengths and window sizes from an HDLC setup object.
        /// </summary>
        /// <param name="hdlc">The HDLC setup to apply, or null to leave the settings unchanged.</param>
        internal void Update(GXDLMSHdlcSetup hdlc)
        {
            if (hdlc != null)
            {
                MaxInfoRX = hdlc.MaximumInfoLengthReceive;
                MaxInfoTX = hdlc.MaximumInfoLengthTransmit;
                WindowSizeRX = hdlc.WindowSizeReceive;
                WindowSizeTX = hdlc.WindowSizeTransmit;
            }
        }

        /// <summary>
        /// Gets or sets whether the transmit and receive length limits include the complete HDLC frame rather than only its information field.
        /// </summary>
        public bool UseFrameSize
        {
            get;
            set;
        }

        private UInt16 maxInfoTX = 128, maxInfoRX = 128;

        /// <summary>
        /// Gets or sets the maximum transmitted HDLC information field length in bytes.
        /// </summary>
        /// <remarks>
        /// DefaultValue is 128. Minimum value is 32 and max value is 2030.
        /// </remarks>
        public UInt16 MaxInfoTX
        {
            get
            {
                return maxInfoTX;
            }
            set
            {
                if (value < 32 || value > 2030)
                {
                    throw new ArgumentOutOfRangeException(nameof(MaxInfoTX));
                }
                maxInfoTX = value;
            }
        }

        /// <summary>
        /// Gets or sets the maximum received HDLC information field length in bytes.
        /// </summary>
        /// <remarks>
        /// DefaultValue is 128. Minimum value is 32 and max value is 2030.
        /// </remarks>
        public UInt16 MaxInfoRX
        {
            get
            {
                return maxInfoRX;
            }
            set
            {
                if (value < 32 || value > 2030)
                {
                    throw new ArgumentOutOfRangeException(nameof(MaxInfoRX));
                }
                maxInfoRX = value;
            }
        }

        private byte windowSizeTX = 1, windowSizeRX = 1;

        /// <summary>
        /// Gets or sets the maximum number of transmitted HDLC frames that may remain unacknowledged.
        /// </summary>
        /// <remarks>
        /// DefaultValue is 1. Minimum value is 1 and max value is 7.
        /// </remarks>
        public byte WindowSizeTX
        {
            get
            {
                return windowSizeTX;
            }
            set
            {
                if (value > 7)
                {
                    throw new ArgumentOutOfRangeException(nameof(WindowSizeTX));
                }
                windowSizeTX = value;
            }
        }

        /// <summary>
        /// Gets or sets the maximum number of received HDLC frames before acknowledgement.
        /// </summary>
        /// <remarks>
        /// DefaultValue is 1. Minimum value is 1 and max value is 7.
        /// </remarks>
        public byte WindowSizeRX
        {
            get
            {
                return windowSizeRX;
            }
            set
            {
                if (value > 7)
                {
                    throw new ArgumentOutOfRangeException(nameof(WindowSizeRX));
                }
                windowSizeRX = value;
            }
        }

        /// <summary>
        /// Gets or sets the encoded HDLC sender control field, including sequence state.
        /// </summary>
        public byte SenderFrame
        {
            get
            {
                return settings.SenderFrame;
            }
            set
            {
                settings.SenderFrame = value;
            }
        }

        /// <summary>
        /// Gets or sets the encoded HDLC receiver control field, including sequence state.
        /// </summary>
        public byte ReceiverFrame
        {
            get
            {
                return settings.ReceiverFrame;
            }
            set
            {
                settings.ReceiverFrame = value;
            }
        }
    }
}