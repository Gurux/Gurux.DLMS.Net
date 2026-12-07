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
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Maps status-word bit positions to entries in a reference status table.
    /// </summary>
    public class GXMappingTable
    {
        /// <summary>
        /// Gets or sets the identifier of the reference status table.
        /// </summary>
        [XmlIgnore()]
        public byte RefefenceTableId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the reference-table entry or entry list used to interpret status-word bits.
        /// </summary>
        [XmlIgnore()]
        public object RefefenceTableMapping
        {
            get;
            set;
        }
    }
}
