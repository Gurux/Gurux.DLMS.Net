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

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>
    /// Contains attribute values and their display text.
    /// </summary>
#if !WINDOWS_UWP
    [Serializable]
#endif
    public class GXObisValueItemCollection : List<GXObisValueItem>, IList<GXObisValueItem>
    {
        #region IList<GXObisValueItem> Members

        /// <summary>
        /// Inserts new GXObisValueItem item to the collection.
        /// </summary>
        /// <param name="index">The zero-based position at which to insert the item.</param>
        /// <param name="item">The mapping to insert if its numeric device value is not already present.</param>
        new public void Insert(int index, GXObisValueItem item)
        {
            if (!this.Contains(item))
            {
                base.Insert(index, item);
            }
        }

        #endregion

        #region ICollection<GXObisValueItem> Members

        /// <summary>
        /// Add new GXObisValueItem item to the collection.
        /// </summary>
        /// <param name="item">The item.</param>
        public new void Add(GXObisValueItem item)
        {
            if (!this.Contains(item))
            {
                base.Add(item);
            }
        }

        /// <summary>
        /// Determines whether a mapping with the same numeric device value is in the collection.
        /// </summary>
        /// <param name="item">The GXObisValueItem to locate in the collection.</param>
        /// <returns>True when a mapping with the same numeric device value exists; otherwise, false.</returns>
        new public bool Contains(GXObisValueItem item)
        {
            foreach (GXObisValueItem it in this)
            {
                if (it.Value == item.Value)
                {
                    return true;
                }
            }
            return false;
        }


        #endregion
    }
}
