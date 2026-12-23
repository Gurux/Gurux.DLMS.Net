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
using System.Xml.Serialization;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.ManufacturerSettings
{
    /// <summary>
    /// Describes the data type, access rights, and presentation of a DLMS attribute or method.
    /// </summary>
#if !WINDOWS_UWP
    [Serializable]
#endif
    public class GXDLMSAttributeSettings : Attribute
    {
        /// <summary>
        /// Attribute data type.
        /// </summary>
        private DataType type;

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAttributeSettings" /> class.
        /// </summary>
        /// <param name="index">The COSEM attribute or method index.</param>
        public GXDLMSAttributeSettings(int index)
            : this()
        {
            Index = index;
            if (index == 1)
            {
                Type = DataType.OctetString;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAttributeSettings" /> class.
        /// </summary>
        public GXDLMSAttributeSettings()
        {
            Access3 = AccessMode3.Read | AccessMode3.Write;
            Access = AccessMode.ReadWrite;
            Values = new GXObisValueItemCollection();
            UIType = DataType.None;
        }

        /// <summary>
        /// Copies these settings to the supplied target.
        /// </summary>
        /// <param name="target">The destination settings.</param>
        public void CopyTo(GXDLMSAttributeSettings target)
        {
            target.Name = this.Name;
            target.Index = Index;
            target.Type = Type;
            target.UIType = UIType;
            target.Access = Access;
            target.Static = Static;
            target.Values = Values;
            target.Order = Order;
            target.MinimumVersion = MinimumVersion;
            target.Xml = Xml;
        }

        /// <summary>
        /// Hide TypeId.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
        public override object TypeId
        {
            get
            {
                return base.TypeId;
            }
        }
#endif

        /// <summary>
        /// Returns a label containing the attribute name and index.
        /// </summary>
        /// <returns>The name followed by the index, or an attribute label when no name is set.</returns>
        public override string ToString()
        {
            if (string.IsNullOrEmpty(Name))
            {
                return "Attribute #" + Index.ToString();
            }
            return Name + Index.ToString();
        }

        /// <summary>
        /// Attribute name.
        /// </summary>
        [DefaultValue(null)]
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// Attribute Index.
        /// </summary>
        public int Index
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the collection that owns these attribute settings.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [XmlIgnore]
        public GXAttributeCollection Parent
        {
            get;
            set;
        }

        /// <summary>
        /// Attribute data type.
        /// </summary>
        [DefaultValue(DataType.None)]
        public DataType Type
        {
            get
            {
                if (Index == 1 && type == DataType.None)
                {
                    return DataType.OctetString;
                }
                return type;
            }
            set
            {
                type = value;
            }
        }

        /// <summary>
        /// Gets or sets the data type used to display the attribute value.
        /// </summary>
        [DefaultValue(DataType.None)]
        public DataType UIType
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets attribute access rights for association versions before version 3.
        /// </summary>
        [DefaultValue(AccessMode.ReadWrite)]
        public AccessMode Access
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets attribute access rights for association version 3.
        /// </summary>
        [DefaultValue(AccessMode3.Read | AccessMode3.Write)]
        public AccessMode3 Access3
        {
            get;
            set;
        }

        /// <summary>
        /// Gets the attribute access rights as a display string.
        /// </summary>
        public string AccessModeAsString
        {
            get
            {
                if (Access != AccessMode.NoAccess)
                {
                    return Access.ToString();
                }
                return Access3.ToString();
            }
        }


        /// <summary>
        /// Gets or sets method access rights for association versions before version 3.
        /// </summary>
        [DefaultValue(MethodAccessMode.NoAccess)]
        public MethodAccessMode MethodAccess
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets method access rights for association version 3.
        /// </summary>
        [DefaultValue(MethodAccessMode3.NoAccess)]
        public MethodAccessMode3 MethodAccess3
        {
            get;
            set;
        }

        /// <summary>
        /// Gets the method access rights as a display string.
        /// </summary>
        [XmlIgnore]
        public string MethodAccessAsString
        {
            get
            {
                if (MethodAccess != MethodAccessMode.NoAccess)
                {
                    return MethodAccess.ToString();
                }
                return MethodAccess3.ToString();
            }
        }


        /// <summary>
        /// Gets or sets whether the attribute value is static.
        /// </summary>
        [DefaultValue(false)]
        public bool Static
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether data must always be sent using block transfer.
        /// </summary>
        /// <remarks>
        /// Some meters can handle only blocks. This property is used to force send all data in blocks.
        /// </remarks>
        [DefaultValue(false)]
        public bool ForceToBlocks
        {
            get;
            set;
        }

        /// <summary>
        /// Attribute values.
        /// </summary>
        public GXObisValueItemCollection Values
        {
            get;
            set;
        }

        /// <summary>
        /// XML Data template.
        /// </summary>
        /// <remarks>
        /// Xml template can be used to visualize complex data.
        /// </remarks>
        [DefaultValue(null)]
        public string Xml
        {
            get;
            set;
        }

        /// <summary>
        /// How this value is visualized on the UI.
        /// </summary>
        public ValueFieldType UIValueType
        {
            get;
            set;
        }


        /// <summary>
        /// Read order.
        /// </summary>
        [XmlIgnore()]
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        public int Order
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the minimum COSEM object version that implements this attribute.
        /// </summary>
        [DefaultValue(0)]
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        public int MinimumVersion
        {
            get;
            set;
        }

        /// <summary>
        /// Available Access selector values.
        /// </summary>
        public byte AccessSelector
        {
            get;
            set;
        }
    }
}
