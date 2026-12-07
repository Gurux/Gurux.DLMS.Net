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
using System.ComponentModel;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>
    /// Describes an OBIS logical name, object type, and associated attribute settings.
    /// </summary>
#if !WINDOWS_UWP && !__MOBILE__
    [Serializable]
    [TypeConverter(typeof(GXObisCodeConverter)), RefreshProperties(RefreshProperties.All)]
#endif
    public class GXObisCode
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXObisCode" /> class.
        /// </summary>
        public GXObisCode()
        {
            Attributes = new GXAttributeCollection();
            Attributes.Parent = this;
        }

        /// <summary>
        /// Returns the COSEM object type name.
        /// </summary>
        /// <returns>The name of the object type.</returns>
        public override string ToString()
        {
            return ObjectType.ToString();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXObisCode" /> class.
        /// </summary>
        /// <param name="ln">The OBIS logical name of the object.</param>
        /// <param name="objectType">The object type.</param>
        /// <param name="index">The attribute index associated with this OBIS definition.</param>
        public GXObisCode(string ln, ObjectType objectType, int index)
            : this(ln, objectType, null)
        {
            AttributeIndex = index;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXObisCode" /> class.
        /// </summary>
        /// <param name="ln">The OBIS logical name of the object.</param>
        /// <param name="objectType">The object type.</param>
        /// <param name="description">The description.</param>
        public GXObisCode(string ln, ObjectType objectType, string description) : this()
        {
            LogicalName = ln;
            ObjectType = objectType;
            Description = description;
        }

        /// <summary>
        /// Attribute index.
        /// </summary>
        [XmlIgnore()]
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        public int AttributeIndex
        {
            get;
            set;
        }

        /// <summary>
        /// Logical name of the OBIS item.
        /// </summary>
        public string LogicalName
        {
            get;
            set;
        }

        /// <summary>
        /// Description of the OBIS item.
        /// </summary>
        [DefaultValue("")]
        public string Description
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether this object is added by default. Some meters do not provide an association view.
        /// Set this value to true to include the OBIS definition without discovering it from the meter.
        /// </summary>
        [DefaultValue(false)]
        public bool Append
        {
            get;
            set;
        }

        /// <summary>
        /// UI data type. This is obsolete. Use ObjectType instead.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(null)]
        public string UIDataType
        {
            get;
            set;
        }
     
        /// <summary>
        /// Interface type. This is obsolete. Use ObjectType instead.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(null)]
        public string Interface
        {
            get
            {
                //TODO: return null after java supports this.
                return this.ObjectType.ToString();
            }
            set
            {
                ObjectType = (ObjectType)Enum.Parse(typeof(ObjectType), value);
            }
        }

        /// <summary>
        /// Object type.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [DefaultValue(ObjectType.None)]
        public ObjectType ObjectType
        {
            get;
            set;
        }

        /// <summary>
        /// Object version.
        /// </summary>
        [DefaultValue(0)]
        public int Version
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the attribute settings associated with this object.
        /// </summary>
        public GXAttributeCollection Attributes
        {
            get;
            set;
        }
    }
}
