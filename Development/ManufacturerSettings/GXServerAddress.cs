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
using System.Text;
using System.Xml.Serialization;
using System.ComponentModel;

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>
    /// Available HDLC Address types.
    /// </summary>
    /// <remarks>
    /// Read more from HDLC Address counting from here:
    /// https://www.gurux.fi/index.php?q=node/336
    /// </remarks>
    public enum HDLCAddressType : int
    {
        /// <summary>
        /// Default HDLC Address count is used.
        /// </summary>
        /// <remarks>
        /// Newer meters usually support this method.
        /// </remarks>
        [XmlEnum("0")]
        Default,

        /// <summary>
        /// HDLC Address is counted from serial number.
        /// </summary>
        [XmlEnum("1")]
        SerialNumber,

        /// <summary>
        /// Custom HDLC address counting is used.
        /// <remarks>
        /// Some older meters require this method.
        /// </remarks>
        /// </summary>
        [XmlEnum("2")]
        Custom
    }

    /// <summary>
    /// Server address settings.
    /// </summary>
#if !WINDOWS_UWP
    [Serializable]
#endif
    public class GXServerAddress
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXServerAddress" /> class.
        /// </summary>
        public GXServerAddress()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXServerAddress" /> class.
        /// </summary>
        /// <param name="address">The server address calculation method.</param>
        /// <param name="value">The physical server address.</param>
        /// <param name="enabled">Reserved parameter; this constructor does not apply its value.</param>
        public GXServerAddress(HDLCAddressType address, int value, bool enabled)
        {
            HDLCAddress = address;
            PhysicalAddress = value;
        }

        /// <summary>
        /// Gets or sets whether this server address configuration is selected.
        /// </summary>
        [DefaultValue(false)]
        public bool Selected
        {
            get;
            set;
        }

        /// <summary>
        /// HDLC address type.
        /// </summary>
        public HDLCAddressType HDLCAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Used formula.
        /// </summary>
        public string Formula
        {
            get;
            set;
        }

        /// <summary>
        /// Physical address of the meter.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(null)]
        public int PhysicalAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Logical address of the meter.
        /// </summary>
        [DefaultValue(0)]
        public int LogicalAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Custom address size of the meter.
        /// </summary>
        /// <remarks>
        /// Some meters require fixed address size.
        /// </remarks>
        [DefaultValue(0)]
        public int Size
        {
            get;
            set;
        }
    }
}
