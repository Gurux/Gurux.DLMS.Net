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

namespace Gurux.DLMS
{
    using System;

    /// <summary>
    /// Represents a mutable key and value pair.
    /// </summary>
    /// <typeparam name="K">Type of the key.</typeparam>
    /// <typeparam name="V">Type of the value.</typeparam>
#if !WINDOWS_UWP
    [Serializable]
#endif
    public struct GXKeyValuePair<K, V>
    {
        private K _key;
        private V _value;

        /// <summary>
        /// Gets or sets the key of the pair.
        /// </summary>
        public K Key
        {
            get
            {
                return _key;
            }
            set
            {
                _key = value;
            }
        }

        /// <summary>
        /// Gets or sets the value of the pair.
        /// </summary>
        public V Value
        {
            get
            {
                return _value;
            }
            set
            {
                _value = value;
            }
        }

        /// <summary>
        /// Initializes a mutable key and value pair with the specified key and value.
        /// </summary>
        /// <param name="key">The non-null key of the pair.</param>
        /// <param name="value">The value to associate with the key.</param>
        public GXKeyValuePair(K key, V value)
        {
            if (key == null)
            {
                throw new InvalidOperationException("Invalid key.");
            }
            _key = key;
            _value = value;
        }
    }
}
