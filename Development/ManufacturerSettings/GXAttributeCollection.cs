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

namespace Gurux.DLMS.ManufacturerSettings
{
#if !WINDOWS_UWP
    /// <summary>
    /// Provides property grid metadata for an indexed collection entry.
    /// </summary>
    internal class GXCollectionPropertyDescriptor : PropertyDescriptor
    {
        /// <summary>
        /// Internal list of properties.
        /// </summary>
        protected System.Collections.IList _list = null;

        /// <summary>
        /// Index of the current instance.
        /// </summary>
        protected int Index = -1;

        /// <summary>
        /// Initializes a new instance of the GXCollectionPropertyDescriptor class.
        /// </summary>
        /// <param name="idx">Index of the new instance.</param>
        /// <param name="list">Collection list.</param>
        public GXCollectionPropertyDescriptor(int idx, System.Collections.IList list) :
            base("#" + idx.ToString(), null)
        {
            _list = list;
            this.Index = idx;
        }

        /// <summary>
        /// Can always reset the value.
        /// </summary>
        /// <param name="component">The component.</param>
        public override bool CanResetValue(object component)
        {
            return false;
        }

        /// <summary>
        /// Returns the type of the component.
        /// </summary>
        public override Type ComponentType
        {
            get
            {
                return _list.GetType();
            }
        }

        /// <summary>
        /// Returns value of property of the component in at position Index.
        /// </summary>
        /// <param name="component">The component.</param>
        public override object GetValue(object component)
        {
            if (_list.Count <= Index)
            {
                return string.Empty;
            }
            return _list[Index];
        }

        /// <summary>
        /// Never true.
        /// </summary>
        public override bool IsReadOnly
        {
            get
            {
                return true;
            }
        }

        /// <summary>
        /// Type of property of the component at position Index.
        /// </summary>
        public override Type PropertyType
        {
            get
            {
                return _list[Index].GetType();
            }
        }

        /// <summary>
        /// Always true.
        /// </summary>
        /// <param name="component">The component.</param>
        public override bool ShouldSerializeValue(object component)
        {
            return true;
        }

        /// <summary>
        /// Not used, just for compiler
        /// </summary>
        /// <param name="component">The component.</param>
        public override void ResetValue(object component)
        {
            //Not used, just for compiler
        }

        /// <summary>
        /// Not used, just for compiler
        /// </summary>
        /// <param name="component">The component.</param>
        /// <param name="value">The input value.</param>
        public override void SetValue(object component, object value)
        {
            //Not used, just for compiler
        }
    }

    /// <summary>
    /// A helper class for showing a media type in the property grid.
    /// </summary>
    /// <remarks>
    /// The GXAttributeCollectionPropertyDescriptor is used to set default settings for the media type.
    /// <br />
    /// Example: The port number in TCP/IP protocol.
    /// </remarks>
    internal class GXAttributeCollectionPropertyDescriptor : GXCollectionPropertyDescriptor
    {
        /// <summary>
        /// Initializes a descriptor for an attribute collection entry.
        /// </summary>
        /// <param name="coll">The collection containing the entry.</param>
        /// <param name="idx">The zero-based index of the entry.</param>
        public GXAttributeCollectionPropertyDescriptor(GXAttributeCollection coll, int idx)
            : base(idx, coll)
        {
        }

        /// <summary>
        /// Gets the attribute collection represented by this property descriptor.
        /// </summary>
        GXAttributeCollection List
        {
            get
            {
                return (GXAttributeCollection)_list;
            }
        }

        /// <summary>
        /// Gets the attribute label, or an empty string when the entry is unavailable.
        /// </summary>
        public override string DisplayName
        {
            get
            {
                if (Index >= List.Count)
                {
                    return string.Empty;
                }
                return List[Index].ToString();
            }
        }

        /// <summary>
        /// Gets the attribute name followed by the property description, or an empty string for an unavailable entry.
        /// </summary>
        public override string Description
        {
            get
            {
                if (Index >= List.Count)
                {
                    return string.Empty;
                }
                return List[Index].Name + "Media properties";
            }
        }

        /// <summary>
        /// Returns value of property of the component in at position Index.
        /// </summary>
        /// <param name="component">The component.</param>
        public override object GetValue(object component)
        {
            if (_list.Count <= Index)
            {
                return string.Empty;
            }
            GXDLMSAttributeSettings a = List[Index];
            return a.Access.ToString() + "[" + a.Type + " / " + a.UIType + "]";
        }

        /// <summary>
        /// Gets the attribute name, or an empty string when the entry is unavailable.
        /// </summary>
        public override string Name
        {
            get
            {
                if (Index >= List.Count)
                {
                    return string.Empty;
                }
                return List[Index].Name.ToString();
            }
        }

        /// <summary>
        /// Leaves the attribute settings unchanged; resetting is not supported by this descriptor.
        /// </summary>
        /// <param name="component">The component associated with the descriptor.</param>
        public override void ResetValue(object component)
        {

        }
    }

    /// <summary>
    /// This is a special type converter which will be associated with the GXAttributeCollection class.
    /// It converts an GXAttribute object to a string representation for use in a property grid.
    /// </summary>
    internal class AllowedGXAttributesConverter : ExpandableObjectConverter
    {
        /// <summary>
        /// Allows displaying the + symbol in the property grid.
        /// </summary>
        /// <param name="context">An ITypeDescriptorContext that provides a format context.</param>
        /// <returns>True to find properties of this object.</returns>
        public override bool GetPropertiesSupported(ITypeDescriptorContext context)
        {
            return true;
        }

        /// <summary>
        /// Converts given value object to the specified destination type.
        /// </summary>
        /// <param name="context">An ITypeDescriptorContext that provides a format context.</param>
        /// <param name="culture">Culture info.</param>
        /// <param name="value">Value to convert.</param>
        /// <param name="destType">Destination type.</param>
        /// <returns>Converted value.</returns>
        public override object ConvertTo(ITypeDescriptorContext context, System.Globalization.CultureInfo culture, object value, Type destType)
        {
            if (destType == typeof(string) && value is GXAttributeCollection)
            {
                string data = "";
                if (((GXAttributeCollection)value).Count == 0)
                {
                    return data;
                }
                foreach (GXDLMSAttributeSettings type in ((GXAttributeCollection)value))
                {
                    data += type.Name + ", ";
                }
                if (data.Length > 1)
                {
                    data = data.Remove(data.Length - 2, 2);
                }
                return data;
            }
            return base.ConvertTo(context, culture, value, destType);
        }

        /// <summary>
        /// Loops through all device types and adds them to the property list.
        /// </summary>
        /// <param name="context">An ITypeDescriptorContext that provides a format context.</param>
        /// <param name="value">An Object that specifies the type of array for which to get properties.</param>
        /// <param name="attributes">An array of type Attribute that is used as a filter.</param>
        /// <returns>Collection of properties exposed to this data type.</returns>
        public override PropertyDescriptorCollection GetProperties(ITypeDescriptorContext context, object value, Attribute[] attributes)
        {
            GXAttributeCollection list = (GXAttributeCollection)value;
            PropertyDescriptorCollection pds = new PropertyDescriptorCollection(null);
            for (int pos = 0; pos < list.Count; ++pos)
            {
                PropertyDescriptor pd = new GXAttributeCollectionPropertyDescriptor(list, pos);
                pds.Add(pd);
            }
            return pds;
        }
    }
#endif //WINDOWS_UWP

    /// <summary>
    /// Contains attribute settings indexed by DLMS attribute number.
    /// </summary>
#if !WINDOWS_UWP
    [Serializable]
    [TypeConverter(typeof(AllowedGXAttributesConverter))]
#endif
    public class GXAttributeCollection : List<GXDLMSAttributeSettings>, IList<GXDLMSAttributeSettings>
    {
        /// <summary>
        /// Parent object.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false)]
#endif
        [XmlIgnore]
        public object Parent
        {
            get;
            set;
        }

        /// <summary>
        /// Finds attribute settings by attribute index.
        /// </summary>
        /// <param name="index">The one-based attribute index.</param>
        /// <returns>The first settings entry with the requested index, or null when no entry matches.</returns>
        public GXDLMSAttributeSettings Find(int index)
        {
            foreach (GXDLMSAttributeSettings it in this)
            {
                if (it.Index == index)
                {
                    return it;
                }
            }
            return null;
        }

        #region ICollection<GXDLMSObject> Members

        /// <summary>
        /// Adds attribute settings to the collection and assigns this collection as their parent.
        /// </summary>
        /// <param name="item">The item.</param>
        public new void Add(GXDLMSAttributeSettings item)
        {
            item.Parent = this;
            base.Add(item);
        }
        #endregion
    }
}
