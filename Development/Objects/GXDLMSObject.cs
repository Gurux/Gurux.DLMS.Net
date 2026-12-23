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
using Gurux.DLMS.ManufacturerSettings;
using System.Xml.Serialization;
using System.IO;
using System.Reflection;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>
    /// Provides the base implementation of a DLMS/COSEM interface object.
    /// </summary>
    /// <remarks>
    /// <para>COSEM interface classes describe the application data exposed by a meter; the communication services are defined separately by DLMS.</para>
    /// <para>To support a manufacturer-specific interface class, derive from this class, implement <see cref="IGXDLMSBase" />, and register a handler for <see cref="GXDLMSClient.OnCustomObject" /> to create instances when reading the association view.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects" /> and <see href="https://www.gurux.fi/Gurux.DLMS.Objects.custom">manufacturer-specific objects</see>.</para>
    /// </remarks>
    public class GXDLMSObject
    {
        /// <summary>
        /// Determines whether an attribute can be treated as already read, including attributes that cannot be read.
        /// </summary>
        /// <param name="index">Attribute index to read.</param>
        /// <returns>True if the attribute is unreadable, or has a recorded read time and no pending status entry; otherwise false.</returns>
        virtual public bool IsRead(int index)
        {
            if (!CanRead(index))
            {
                return true;
            }
            lock (Status)
            {
                //If value is changed or value is not read yet.
                return !(Status.ContainsKey(index) ||
                     GetLastReadTime(index) == DateTime.MinValue);
            }
        }

        /// <summary>
        /// Determines whether the configured access rights allow an attribute to be read.
        /// </summary>
        /// <param name="index">Attribute index of the object.</param>
        /// <returns>True, if attribute of the object is readable.</returns>
        public bool CanRead(int index)
        {
            //Association version number is not known
            //and for this reason all access levels must be checked.
            AccessMode access = GetAccess(index);
            return (access & AccessMode.Read) != 0 ||
                (access == AccessMode.AuthenticatedRead) ||
                (access == AccessMode.AuthenticatedReadWrite) ||
                (GetAccess3(index) & AccessMode3.Read) != 0;
        }

        SortedDictionary<int, GXStatusInfo> Status = new SortedDictionary<int, GXStatusInfo>();

        /// <summary>
        /// Occurs when an object attribute value changes.
        /// </summary>
        public event Action<GXDLMSObject, bool, int, object> OnChange;

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSObject" /> class.
        /// </summary>
        public GXDLMSObject()
        : this(ObjectType.None, null, 0)
        {
        }

        /// <summary>
        /// Constructor,
        /// </summary>
        protected GXDLMSObject(ObjectType objectType)
        : this(objectType, null, 0)
        {
        }

        /// <summary>
        /// Validate logical name.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name of the object.</param>
        public static void ValidateLogicalName(String ln)
        {
            string[] items = ln.Split('.');
            if (items.Length != 6)
            {
                throw new GXDLMSException("Invalid Logical Name.");
            }
        }

        /// <summary>
        /// Constructor,
        /// </summary>
        protected GXDLMSObject(ObjectType objectType, string ln, ushort sn)
        {
            Attributes = new Gurux.DLMS.ManufacturerSettings.GXAttributeCollection();
            MethodAttributes = new Gurux.DLMS.ManufacturerSettings.GXAttributeCollection();
            ObjectType = objectType;
            this.ShortName = sn;
            if (ln != null)
            {
                ValidateLogicalName(ln);
            }
            this.LogicalName = ln;
        }

        /// <summary>
        /// Gets the object collection that owns this COSEM object, or null if it is not assigned to a collection.
        /// </summary>
#if !WINDOWS_UWP
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
#endif
        [System.Xml.Serialization.XmlIgnore()]
        public Gurux.DLMS.Objects.GXDLMSObjectCollection Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// Creates and returns a copy of this object.
        /// </summary>
        /// <returns>Cloned object.</returns>
        public GXDLMSObject Clone()
        {
            GXDLMSObjectCollection objs = new GXDLMSObjectCollection();
            objs.Add(this);
            using (Stream stream = new MemoryStream())
            {
                GXXmlWriterSettings settings = new GXXmlWriterSettings();
                objs.Save(stream, settings);
                stream.Seek(0, SeekOrigin.Begin);
                objs = GXDLMSObjectCollection.Load(stream);
                return objs[0];
            }
        }

        /// <summary>
        ///  Check are content of the objects equal.
        /// </summary>
        /// <param name="obj1">Object 1</param>
        /// <param name="obj2">Object 2</param>
        /// <returns> True, if content of the objects is equal.</returns>
        public static bool Equals(GXDLMSObject obj1, GXDLMSObject obj2)
        {
            List<Type> types = new List<Type>(GXDLMSClient.GetObjectTypes());
            types.Add(typeof(GXDLMSAttributeSettings));
            types.Add(typeof(GXDLMSAttribute));
            using (Stream stream = new MemoryStream())
            {
                string expected;
                XmlSerializer x = new XmlSerializer(obj1.GetType(), types.ToArray());
                x.Serialize(stream, obj1);
                stream.Seek(0, SeekOrigin.Begin);
                using (StreamReader sr = new StreamReader(stream))
                {
                    expected = sr.ReadToEnd();
                }
                stream.Seek(0, SeekOrigin.Begin);
                x.Serialize(stream, obj2);
                using (StreamReader sr = new StreamReader(stream))
                {
                    string actual = sr.ReadToEnd();
                    return expected == actual;
                }
            }
        }

        /// <summary>
        /// Logical or Short Name of DLMS object.
        /// </summary>
        /// <returns>The object name and description.</returns>
        public override string ToString()
        {
            if (ShortName != 0)
            {
                return ShortName.ToString() + " " + Description;
            }
            return LogicalName + " " + Description;
        }

        /// <summary>
        /// Interface type of the DLMS object.
        /// </summary>
#if !WINDOWS_UWP
        [ReadOnly(true)]
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
#endif
        [System.Xml.Serialization.XmlIgnore()]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public ObjectType ObjectType
        {
            get;
            internal set;
        }

        /// <summary>
        /// Gets or sets application-defined data associated with this COSEM object.
        /// </summary>
#if !WINDOWS_UWP
        [ReadOnly(true)]
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
#endif
        [System.Xml.Serialization.XmlIgnore()]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public object Tag
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the COSEM interface-class version, which determines the available attributes, actions and their representations.
        /// </summary>
#if !WINDOWS_UWP
        [ReadOnly(true)]
#endif
        public virtual int Version
        {
            get;
            set;
        }

        /// <summary>
        /// The base name of the object, if using SN.
        /// </summary>
        /// <remarks>
        /// When using SN referencing, retrieves the base name of the DLMS object.
        /// When using LN referencing, the value is 0.
        /// </remarks>
#if !WINDOWS_UWP
        [ReadOnly(true)]
#endif
        [DefaultValue(0)]
        public ushort ShortName
        {
            get;
            set;
        }

        /// <summary>
        /// Logical or Short Name of DLMS object.
        /// </summary>
        ///
        public object Name
        {
            get
            {
                if (ShortName != 0)
                {
                    return ShortName;
                }
                return LogicalName;
            }
        }

        /// <summary>
        /// Identifies this object instance by its six-part OBIS code. Use it to distinguish instances of the same COSEM interface class.
        /// </summary>
        /// <remarks>
        /// COSEM attribute 1 for every interface class.
        /// </remarks>
        public virtual string LogicalName
        {
            get;
            set;
        }

        /// <summary>
        /// Description of DLMS object.
        /// </summary>
        [DefaultValue(null)]
        public string Description
        {
            get;
            set;
        }

        /// <summary>
        /// Object attribute collection.
        /// </summary>
#if !WINDOWS_UWP
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
#endif
        [EditorBrowsable(EditorBrowsableState.Never)]
        [XmlArray("Attributes")]
        [XmlArrayItem("Item")]
        public GXAttributeCollection Attributes
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets metadata and access settings for the COSEM methods.
        /// </summary>
#if !WINDOWS_UWP
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
#endif
        [EditorBrowsable(EditorBrowsableState.Never)]
        [XmlArray("Methods")]
        [XmlArrayItem("Item")]
        public GXAttributeCollection MethodAttributes
        {
            get;
            set;
        }

        /// <summary>
        /// Clears pending value changes for the selected attribute, or all attributes when the index is zero.
        /// </summary>
        /// <param name="attributeIndex">Attribute index of the object.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ClearDirty(int attributeIndex)
        {
            if (attributeIndex == 0)
            {
                lock (Status)
                {
                    Status.Clear();
                }
            }
            else
            {
                lock (Status)
                {
                    if (Status.ContainsKey(attributeIndex))
                    {
                        Status[attributeIndex].Value = null;
                    }
                }
            }
            if (OnChange != null)
            {
                OnChange(this, false, attributeIndex, null);
            }
        }

        /// <summary>
        /// Removes read-time and pending-change status for the selected attribute, or all attributes when the index is zero.
        /// </summary>
        /// <param name="attributeIndex">Attribute index of the COSEM object.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void ClearStatus(int attributeIndex)
        {
            if (attributeIndex == 0)
            {
                lock (Status)
                {
                    Status.Clear();
                }
            }
            else
            {
                lock (Status)
                {
                    Status.Remove(attributeIndex);
                }
            }
            if (OnChange != null)
            {
                OnChange(this, false, attributeIndex, null);
            }
        }

        /// <summary>
        /// Determines whether the selected attribute has a pending value change.
        /// </summary>
        /// <param name="attributeIndex">Attribute index of the object.</param>
        /// <param name="value">Receives the pending value, or null if no non-null pending value is recorded.</param>
        /// <returns>Returns True if attribute is changed.</returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public bool GetDirty(int attributeIndex, out object value)
        {
            lock (Status)
            {
                if (Status.ContainsKey(attributeIndex))
                {
                    value = Status[attributeIndex].Value;
                    return value != null;
                }
            }
            value = null;
            return false;
        }

        /// <summary>
        /// Returns the indices of attributes with non-null pending values.
        /// </summary>
        /// <returns>Collection of dirty attribute index.</returns>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public int[] GetDirtyAttributeIndexes()
        {
            List<int> list = new List<int>();
            lock (Status)
            {
                foreach (var it in Status)
                {
                    if (it.Value != null && it.Value.Value != null)
                    {
                        list.Add(it.Key);
                    }
                }
            }
            return list.ToArray();
        }

        /// <summary>
        /// Update dirty state of attribute index.
        /// </summary>
        /// <param name="attributeIndex">The one-based index of the target attribute.</param>
        /// <param name="value">The value to encode or assign.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void UpdateDirty(int attributeIndex, object value)
        {
            lock (Status)
            {
                if (!Status.ContainsKey(attributeIndex))
                {
                    GXStatusInfo s = new GXStatusInfo();
                    s.Value = value;
                    Status.Add(attributeIndex, s);
                }
                else
                {
                    Status[attributeIndex].Value = value;
                }
            }
            if (OnChange != null)
            {
                OnChange(this, true, attributeIndex, value);
            }
        }

        /// <summary>
        /// Returns time when attribute was last time read.
        /// </summary>
        /// <param name="attributeIndex">Attribute index.</param>
        /// <returns>Time when the attribute was last read, or DateTime.MinValue if it has not been read.</returns>
        public DateTime GetLastReadTime(int attributeIndex)
        {
            lock (Status)
            {
                if (!Status.ContainsKey(attributeIndex))
                {
                    return DateTime.MinValue;
                }
                return Status[attributeIndex].Read;
            }
        }

        /// <summary>
        /// Set time when attribute was last time read.
        /// </summary>
        /// <param name="attributeIndex">The one-based index of the target attribute.</param>
        /// <param name="tm">Timestamp to record for the attribute.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetLastReadTime(int attributeIndex, DateTime tm)
        {
            lock (Status)
            {
                if (!Status.ContainsKey(attributeIndex))
                {
                    GXStatusInfo s = new GXStatusInfo();
                    s.Read = tm;
                    Status.Add(attributeIndex, s);
                }
                else
                {
                    Status[attributeIndex].Read = tm;
                }
            }
        }

        /// <summary>
        /// Returns last error.
        /// </summary>
        /// <param name="attributeIndex">Attribute index.</param>
        /// <returns>Last exception.</returns>
        public Exception GetLastError(int attributeIndex)
        {
            lock (Status)
            {
                if (!Status.ContainsKey(attributeIndex))
                {
                    return null;
                }
                return Status[attributeIndex].Error;
            }
        }

        /// <summary>
        /// Returns last errors.
        /// </summary>
        /// <returns>Last exception.</returns>
        public SortedDictionary<int, Exception> GetLastErrors()
        {
            SortedDictionary<int, Exception> errors = new SortedDictionary<int, Exception>();
            lock (Status)
            {
                foreach (var it in Status)
                {
                    if (it.Value.Error != null)
                    {
                        errors.Add(it.Key, it.Value.Error);
                    }
                }
            }
            return errors;
        }

        /// <summary>
        /// Set time when attribute was last time read.
        /// </summary>
        /// <param name="attributeIndex">>Attribute index.</param>
        /// <param name="error">Last Error.</param>
        [EditorBrowsable(EditorBrowsableState.Never)]
        public void SetLastError(int attributeIndex, Exception error)
        {
            lock (Status)
            {
                if (!Status.ContainsKey(attributeIndex))
                {
                    GXStatusInfo s = new GXStatusInfo();
                    s.Error = error;
                    Status.Add(attributeIndex, s);
                }
                else
                {
                    Status[attributeIndex].Error = error;
                }
            }
        }

        /// <summary>
        /// Returns attribute access mode.
        /// </summary>
        /// <param name="index">Attribute index.</param>
        /// <returns>Access permissions configured for the selected attribute.</returns>
        public AccessMode GetAccess(int index)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, null);
            return att.Access;
        }

        /// <summary>
        /// Set attribute access.
        /// </summary>
        /// <param name="index">The one-based attribute index.</param>
        /// <param name="access">Access permissions to assign.</param>
        public void SetAccess(int index, AccessMode access)
        {
            if (access > AccessMode.AuthenticatedReadWrite)
            {
                throw new ArgumentOutOfRangeException(nameof(access));
            }

            GXDLMSAttributeSettings att = GetAttribute(index, Attributes);
            att.Access = access;
            att.Access3 = AccessMode3.NoAccess;
        }

        /// <summary>
        /// Returns the configured access permissions.
        /// </summary>
        /// <param name="index">Attribute index.</param>
        /// <returns>Access permissions configured for the selected attribute.</returns>
        public AccessMode3 GetAccess3(int index)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, null);
            return att.Access3;
        }

        /// <summary>
        /// Set attribute access.
        /// </summary>
        /// <param name="index">The one-based attribute index.</param>
        /// <param name="access">Access permissions to assign.</param>
        public void SetAccess3(int index, AccessMode3 access)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, Attributes);
            att.Access3 = access;
            att.Access = AccessMode.NoAccess;
        }

        /// <summary>
        /// Returns is Method attribute read only.
        /// </summary>
        /// <param name="index">Method Attribute index.</param>
        /// <returns>Access permissions configured for the selected method.</returns>
        public MethodAccessMode GetMethodAccess(int index)
        {
            GXDLMSAttributeSettings att = MethodAttributes.Find(index);
            if (att != null)
            {
                return att.MethodAccess;
            }
            return MethodAccessMode.Access;
        }

        /// <summary>
        /// Set Method attribute access.
        /// </summary>
        /// <param name="index">Method Attribute index.</param>
        /// <param name="access">Method access mode.</param>
        public void SetMethodAccess(int index, MethodAccessMode access)
        {
            if (access > MethodAccessMode.AuthenticatedAccess)
            {
                throw new ArgumentOutOfRangeException(nameof(access));
            }
            GXDLMSAttributeSettings att = MethodAttributes.Find(index);
            if (att == null)
            {
                att = new GXDLMSAttributeSettings(index);
                MethodAttributes.Add(att);
            }
            att.MethodAccess = access;
            att.MethodAccess3 = MethodAccessMode3.NoAccess;
        }

        /// <summary>
        /// Returns is Method attribute read only.
        /// </summary>
        /// <param name="index">Method Attribute index.</param>
        /// <returns>Access permissions configured for the selected method.</returns>
        public MethodAccessMode3 GetMethodAccess3(int index)
        {
            GXDLMSAttributeSettings att = MethodAttributes.Find(index);
            if (att != null)
            {
                return att.MethodAccess3;
            }
            return MethodAccessMode3.Access;
        }

        /// <summary>
        /// Set Method attribute access.
        /// </summary>
        /// <param name="index">The one-based attribute index.</param>
        /// <param name="access">Access permissions to assign.</param>
        public void SetMethodAccess3(int index, MethodAccessMode3 access)
        {
            GXDLMSAttributeSettings att = MethodAttributes.Find(index);
            if (att == null)
            {
                att = new GXDLMSAttributeSettings(index);
                MethodAttributes.Add(att);
            }
            att.MethodAccess3 = access;
            att.MethodAccess = MethodAccessMode.NoAccess;
        }

        /// <summary>
        /// Returns device data type of selected attribute index.
        /// </summary>
        /// <param name="index">Attribute index of the object.</param>
        /// <returns>Device data type of the object.</returns>
        public virtual DataType GetDataType(int index)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, null);
            return att.Type;
        }

        /// <summary>
        /// Returns UI data type of selected index.
        /// </summary>
        /// <param name="index">Attribute index of the object.</param>
        /// <returns>UI data type of the object.</returns>
        public virtual DataType GetUIDataType(int index)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, null);
            return att.UIType;
        }

        /// <summary>
        /// Returns an array containing the COSEM object's attribute values.
        /// </summary>
        /// <returns>Attribute values in attribute index order.</returns>
        /// <exception cref="NotImplementedException">The base implementation must be overridden by the COSEM object class.</exception>
        public virtual object[] GetValues()
        {
            throw new NotImplementedException("GetValues");
        }

        /// <summary>
        /// Finds attribute settings or creates default settings when none are defined.
        /// </summary>
        /// <param name="index">One-based attribute index.</param>
        /// <param name="attributes">Collection to receive newly created settings, or null to leave them unrecorded.</param>
        /// <returns>Existing or new attribute settings. Attribute 1 defaults to read-only access.</returns>
        protected GXDLMSAttributeSettings GetAttribute(int index, GXAttributeCollection attributes)
        {
            GXDLMSAttributeSettings att = this.Attributes.Find(index);
            if (att == null)
            {
                att = new GXDLMSAttributeSettings(index);
                //LN is read only.
                if (index == 1)
                {
                    att.Access = AccessMode.Read;
                }
                if (attributes != null)
                {
                    attributes.Add(att);
                }
            }
            return att;
        }

        /// <summary>
        /// Sets the DLMS data type used to encode the selected attribute.
        /// </summary>
        /// <param name="index">The one-based attribute index.</param>
        /// <param name="type">The data type or interface class to use.</param>
        public void SetDataType(int index, DataType type)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, Attributes);
            att.Type = type;
        }

        /// <summary>
        /// Sets the data type used to present an attribute value to the application.
        /// </summary>
        ///
        /// <param name="index">The one-based attribute index.</param>
        /// <param name="type">The data type or interface class to use.</param>
        public void SetUIDataType(int index, DataType type)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, Attributes);
            att.UIType = type;
        }

        /// <summary>
        /// Marks an attribute as static or dynamic for subsequent read selection.
        /// </summary>
        ///
        /// <param name="index">The one-based attribute index.</param>
        /// <param name="isStatic">Whether the attribute is static and can be read only once.</param>
        public void SetStatic(int index, bool isStatic)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, Attributes);
            att.Static = isStatic;
        }

        /// <summary>
        /// Update enumeration values.
        /// </summary>
        /// <param name="index">The one-based attribute index.</param>
        /// <param name="values">Enumeration values and their display names.</param>
        public void SetValues(int index, GXObisValueItemCollection values)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, Attributes);
            att.Values.Clear();
            att.Values.AddRange(values);
        }

        /// <summary>
        /// Update XML template.
        /// </summary>
        /// <param name="index">The one-based attribute index.</param>
        /// <param name="xml">XML template for displaying or editing the attribute.</param>
        public void SetXml(int index, string xml)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, Attributes);
            att.Xml = xml;
        }

        /// <summary>
        /// How this value is visualized on the UI.
        /// </summary>
        /// <param name="index">The one-based attribute index.</param>
        /// <param name="value">The value to encode or assign.</param>
        public void SetUIValueType(int index, ValueFieldType value)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, Attributes);
            att.UIValueType = value;
        }

        /// <summary>
        /// How this value is visualized on the UI.
        /// </summary>
        /// <param name="index">The one-based attribute index.</param>
        /// <returns>Presentation field type configured for the selected attribute.</returns>
        public ValueFieldType GetUIValueType(int index)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, null);
            return att.UIValueType;
        }

        /// <summary>
        /// Determines whether an attribute has been marked as static.
        /// </summary>
        ///
        /// <param name="index">The one-based attribute index.</param>
        /// <returns><see langword="true" /> if the attribute is static; otherwise, <see langword="false" />.</returns>
        public bool GetStatic(int index)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, null);
            return att.Static;
        }

        /// <summary>
        /// Server calls this when it's started.
        /// </summary>
        internal virtual void Start(GXDLMSServer server)
        {

        }

        /// <summary>
        /// Server calls this when it's closed.
        /// </summary>
        internal virtual void Stop(GXDLMSServer server)
        {

        }

        /// <summary>
        /// Copy content.
        /// </summary>
        /// <param name="target">Target object.</param>
        public void CopyTo(GXDLMSObject target)
        {
            foreach (PropertyInfo it in GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (it.CanRead && it.CanWrite)
                {
                    object value = it.GetValue(this, null);
                    it.SetValue(target, value, null);
                }
            }
        }

        /// <summary>
        /// Returns the access selector value.
        /// </summary>
        /// <param name="index">Method attribute index.</param>
        /// <returns>Access selector value.</returns>
        public byte GetAccessSelector(int index)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, Attributes);
            return att.AccessSelector;
        }

        /// <summary>
        /// Set Method attribute access.
        /// </summary>
        /// <param name="index">Method attribute index.</param>
        /// <param name="value">Access selector value.</param>
        public void SetAccessSelector(int index, byte value)
        {
            GXDLMSAttributeSettings att = GetAttribute(index, Attributes);
            att.AccessSelector = value;
        }

    }
}
