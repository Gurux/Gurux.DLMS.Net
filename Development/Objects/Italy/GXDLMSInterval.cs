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

using Gurux.DLMS.Objects.Italy.Enums;
using System.Xml.Serialization;

namespace Gurux.DLMS.Objects.Italy
{
    /// <summary>
    /// Defines the starting hour, tariff band and enabled state of a tariff-plan interval.
    /// </summary>
    public class GXDLMSInterval
    {
        /// <summary>
        /// Start hour of the interval.
        /// </summary>
        /// <remarks>
        /// Possible values 0-23.
        /// </remarks>
        [XmlIgnore()]
        public byte StartHour
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the tariff band used during the interval.
        /// </summary>
        [XmlIgnore()]
        public DefaultTariffBand IntervalTariff
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether the interval is enabled.
        /// </summary>
        [XmlIgnore()]
        public bool UseInterval
        {
            get;
            set;
        }
    }
}
