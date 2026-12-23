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
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{

    /// <summary>
    /// Selects the common object class, logical-name pattern and attributes captured by a Register table.
    /// </summary>
    public class GXDLMSRegisterTableDefinition
    {

        /// <summary>Gets or sets the common interface class of the captured objects.</summary>
        public ObjectType ClassId { get; set; } = ObjectType.Register;

        /// <summary>Gets or sets the common six-part logical name, with group E set to 255.</summary>
        public string LogicalName { get; set; } = "0.0.0.0.255.255";

        /// <summary>Gets or sets the group E identifiers of the cells, in capture order.</summary>
        public byte[] GroupEValues { get; set; } = new byte[0];

        /// <summary>Gets or sets the attribute index; zero selects all public attributes.</summary>
        public sbyte AttributeIndex { get; set; } = 2;

        /// <summary>Checks the logical-name wildcard, class identifier, cell list and attribute index.</summary>
        /// <exception cref="ArgumentException">The definition cannot be represented by the Register table structure.</exception>
        internal void Validate()
        {
            byte[] ln = GXCommon.LogicalNameToBytes(LogicalName);
            if (ln.Length != 6 || ln[4] != 255 || (int)ClassId <= 0 ||
                (int)ClassId > UInt16.MaxValue || AttributeIndex < 0 || GroupEValues == null)
            {
                throw new ArgumentException(Properties.Resources.RegisterTableInvalidDefinition);
            }
        }
    }
}
