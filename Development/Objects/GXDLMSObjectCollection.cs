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
using System.Linq;
using System.Text;
using System.Collections;
using Gurux.DLMS.Enums;
using System.IO;
using Gurux.DLMS.Internal;
using System.Globalization;

namespace Gurux.DLMS.Objects
{

    /// <summary>
    /// Collection of DLMS objects.
    /// </summary>
    public class GXDLMSObjectCollection : IList<GXDLMSObject>,
                            ICollection<GXDLMSObject>, IEnumerable<GXDLMSObject>
    {

        /// <summary>Stores the COSEM objects in collection order.</summary>
        private List<GXDLMSObject> _objects;

        #region Protected Properties

        /// <summary>
        /// Returns the list of items in the class.
        /// </summary>
        protected List<GXDLMSObject> Items
        {
            get { return this._objects; }
            private set { this._objects = value; }
        }
        #endregion


        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSObjectCollection" /> class.
        /// </summary>
        public GXDLMSObjectCollection()
            : this(0)
        {
            //Nothing to do
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSObjectCollection" /> class.
        /// </summary>
        /// <param name="capacity">Initial number of object references that the collection can store without resizing.</param>
        public GXDLMSObjectCollection(int capacity)
        {
            this.Items = new List<GXDLMSObject>(capacity);
        }

        #region IList Methods

        /// <summary>
        /// Gets or sets the element at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the element to get or set.</param>
        /// <returns>The element at the specified index.</returns>
        public GXDLMSObject this[int index]
        {
            get { return this.Items[index]; }
            set { this.Items[index] = value; }
        }

        /// <summary>
        /// Inserts an item to the System.Collections.Generic.IList at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index at which item should be inserted.</param>
        /// <param name="item">The object to insert into the System.Collections.Generic.IList.</param>
        public void Insert(int index, GXDLMSObject item)
        {
            this.Items.Insert(index, item);
        }

        /// <summary>
        /// Removes the System.Collections.Generic.IList item at the specified index.
        /// </summary>
        /// <param name="index">The zero-based index of the item to remove.</param>
        public void RemoveAt(int index)
        {
            if (Items[index].Parent == this)
            {
                Items[index].Parent = null;
            }
            this.Items.RemoveAt(index);
        }
        #endregion

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSObjectCollection" /> class.
        /// </summary>
        /// <param name="parent">Owner associated with the collection.</param>
        public GXDLMSObjectCollection(Object parent)
            : this(0)
        {
            this.Parent = parent;
        }

        /// <summary>
        /// Gets or sets the collection or owner associated with this instance.
        /// </summary>
        public object Parent
        {
            get;
            internal set;
        }

        /// <summary>
        /// Gets or sets the object that contains data about the control.
        /// </summary>
        public object Tag
        {
            get;
            set;
        }

        /// <summary>
        /// Returns the objects whose interface classes match the requested types.
        /// </summary>
        ///
        /// <param name="type">The data type or interface class to use.</param>
        /// <returns>A new collection containing the matching object references.</returns>
        public GXDLMSObjectCollection GetObjects(ObjectType type)
        {
            GXDLMSObjectCollection items = new GXDLMSObjectCollection();
            foreach (GXDLMSObject it in this)
            {
                if (it.ObjectType == type)
                {
                    items.Add(it);
                }
            }
            return items;
        }

        /// <summary>
        /// Returns the objects whose interface classes match the requested types.
        /// </summary>
        ///
        /// <param name="types">The interface classes to include.</param>
        /// <returns>A new collection containing the matching object references.</returns>
        public GXDLMSObjectCollection GetObjects(ObjectType[] types)
        {
            GXDLMSObjectCollection items = new GXDLMSObjectCollection();
            foreach (GXDLMSObject it in this)
            {
                if (types.Contains(it.ObjectType))
                {
                    items.Add(it);
                }
            }
            return items;
        }

        /// <summary>
        /// Finds an object by its interface class and logical name.
        /// </summary>
        ///
        /// <param name="type">The data type or interface class to use.</param>
        /// <param name="ln">The six-part OBIS logical name of the object.</param>
        /// <returns>The matching object, or <see langword="null" /> if no object matches.</returns>
        public GXDLMSObject FindByLN(ObjectType type, string ln)
        {
            foreach (GXDLMSObject it in this)
            {
                if ((type == ObjectType.None || it.ObjectType == type) && it.LogicalName.Trim() == ln)
                {
                    return it;
                }
            }
            return null;
        }

        /// <summary>
        /// Finds an object by its interface class and logical name.
        /// </summary>
        ///
        /// <param name="type">The data type or interface class to use.</param>
        /// <param name="ln">The six-part OBIS logical name of the object.</param>
        /// <returns>The matching object, or <see langword="null" /> if no object matches.</returns>
        public GXDLMSObject FindByLN(ObjectType type, byte[] ln)
        {
            string name = GXCommon.ToLogicalName(ln);
            foreach (GXDLMSObject it in this)
            {
                if ((type == ObjectType.None || it.ObjectType == type) && it.LogicalName.Trim() == name)
                {
                    return it;
                }
            }
            return null;
        }


        /// <summary>
        /// Finds an object by its short name.
        /// </summary>
        ///
        /// <param name="sn">The short name of the object.</param>
        /// <returns>The matching object, or <see langword="null" /> if no object matches.</returns>
        public GXDLMSObject FindBySN(ushort sn)
        {
            foreach (GXDLMSObject it in this)
            {
                if (it.ShortName == sn)
                {
                    return it;
                }
            }
            return null;
        }

        /// <summary>
        /// Adds the supplied objects to the collection.
        /// </summary>
        ///
        /// <param name="collection">The objects to add to the collection.</param>
        public void AddRange(IEnumerable<GXDLMSObject> collection)
        {
            foreach (GXDLMSObject it in collection)
            {
                Add(it);
            }
        }

        /// <inheritdoc />
        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.Append('[');
            foreach (GXDLMSObject it in this)
            {
                if (sb.Length != 1)
                {
                    sb.Append(", ");
                }
                sb.Append(it.Name.ToString());
            }
            sb.Append(']');
            return sb.ToString();
        }

        #region IList<GXDLMSObject> Members

        /// <summary>
        /// Determines the index of a specific item in the System.Collections.Generic.IList.
        /// </summary>
        /// <param name="item">The object to locate in the System.Collections.Generic.IList.</param>
        /// <returns>The index of item if found in the list; otherwise, -1.</returns>
        public int IndexOf(GXDLMSObject item)
        {
            return _objects.IndexOf(item);
        }

        #endregion

        #region ICollection<GXDLMSObject> Members

        /// <summary>
        /// Adds an object to the collection.
        /// </summary>
        ///
        /// <param name="item">The object to locate, add or remove.</param>
        public void Add(GXDLMSObject item)
        {
            _objects.Add(item);
            if (item.Parent == null)
            {
                item.Parent = this;
            }
        }

        /// <summary>
        /// Removes all objects from the collection.
        /// </summary>
        public void Clear()
        {
            _objects.Clear();
        }

        /// <summary>
        /// Determines whether the collection contains the specified object.
        /// </summary>
        ///
        /// <param name="item">The object to locate, add or remove.</param>
        /// <returns><see langword="true" /> if the object is present; otherwise, <see langword="false" />.</returns>
        public bool Contains(GXDLMSObject item)
        {
            return _objects.Contains(item);
        }

        /// <summary>
        /// Copies the objects to an array, starting at the specified array index.
        /// </summary>
        ///
        /// <param name="array">The destination array.</param>
        /// <param name="arrayIndex">The zero-based destination index in the array.</param>
        public void CopyTo(GXDLMSObject[] array, int arrayIndex)
        {
            _objects.CopyTo(array, arrayIndex);
        }

        /// <summary>
        /// Gets the number of objects in the collection.
        /// </summary>
        public int Count
        {
            get
            {
                return _objects.Count;
            }
        }

        /// <summary>
        /// Gets whether the collection prevents modification.
        /// </summary>
        public bool IsReadOnly
        {
            get
            {
                return false;
            }
        }

        /// <summary>
        /// Removes the specified object from the collection.
        /// </summary>
        ///
        /// <param name="item">The object to locate, add or remove.</param>
        /// <returns><see langword="true" /> if the object was removed; otherwise, <see langword="false" />.</returns>
        public bool Remove(GXDLMSObject item)
        {
            if (item.Parent == this)
            {
                item.Parent = null;
            }
            return _objects.Remove(item);
        }

        #endregion

        #region IEnumerable<GXDLMSObject> Members

        /// <summary>
        /// Returns an enumerator over the objects in the collection.
        /// </summary>
        ///
        /// <returns>An enumerator over the COSEM objects in collection order.</returns>
        public IEnumerator<GXDLMSObject> GetEnumerator()
        {
            return _objects.GetEnumerator();
        }

        #endregion

        #region IEnumerable Members

        /// <inheritdoc />
        IEnumerator IEnumerable.GetEnumerator()
        {
            return _objects.GetEnumerator();
        }

        #endregion

        #region ICollection<GXDLMSObject> Members


        /// <inheritdoc />
        void ICollection<GXDLMSObject>.Clear()
        {
            _objects.Clear();
        }

        /// <inheritdoc />
        bool ICollection<GXDLMSObject>.Contains(GXDLMSObject item)
        {
            return _objects.Contains(item);
        }

        #endregion

        /// <summary>
        ///  Load COSEM objects from the file.
        /// </summary>
        /// <param name="filename"> File path.</param>
        /// <returns>Collection of serialized COSEM objects.</returns>
        public static GXDLMSObjectCollection Load(string filename)
        {
            using (Stream stream = File.OpenRead(filename))
            {
                return Load(stream);
            }
        }

        /// <summary>
        ///  Load COSEM objects from the file.
        /// </summary>
        /// <param name="filename"> File path.</param>
        /// <param name="objects">Collection to populate from the XML input.</param>
        public static void Load(string filename, GXDLMSObjectCollection objects)
        {
            using (Stream stream = File.OpenRead(filename))
            {
                Load(stream, objects);
            }
        }

        /// <summary>
        ///  Load COSEM objects from the file.
        /// </summary>
        /// <param name="stream">Stream.</param>
        /// <returns>Collection of serialized COSEM objects.</returns>
        public static GXDLMSObjectCollection Load(Stream stream)
        {
            GXDLMSObjectCollection objects = new GXDLMSObjectCollection();
            Load(stream, objects);
            return objects;
        }

        /// <summary>
        ///  Load COSEM objects from the file.
        /// </summary>
        /// <param name="stream">Stream.</param>
        /// <param name="objects">Collection of COSEM objects.</param>
        public static void Load(Stream stream, GXDLMSObjectCollection objects)
        {
            GXDLMSObject obj = null;
            String target;
            ObjectType type;
            using (GXXmlReader reader = new GXXmlReader(stream))
            {
                reader.Objects = objects;
                while (!reader.EOF)
                {
                    if (reader.IsStartElement())
                    {
                        target = reader.Name;
                        if (string.Compare("Objects", target, true) == 0)
                        {
                            //Skip.
                            reader.Read();
                        }
                        else if (target.StartsWith("GXDLMS"))
                        {
                            string str = target.Substring(6);
                            reader.Read();
                            type = GXXmlReader.ParseObjectType(str);
                            obj = GXDLMSClient.CreateObject(type);
                            obj.Version = 0;
                        }
                        else if (string.Compare("Object", target, true) == 0)
                        {
                            int r = 0;
                            string str = reader.GetAttribute(0);
                            if (int.TryParse(str, out r))
                            {
                                type = (ObjectType)r;
                            }
                            else
                            {
                                type = (ObjectType)Enum.Parse(typeof(ObjectType), str);
                            }
                            reader.Read();
                            obj = GXDLMSClient.CreateObject(type);
                            obj.Version = 0;
                            reader.Objects.Add(obj);
                        }
                        else if (string.Compare("SN", target, true) == 0)
                        {
                            obj.ShortName = (UInt16)reader.ReadElementContentAsInt("SN");
                        }
                        else if (string.Compare("LN", target, true) == 0)
                        {
                            obj.LogicalName = reader.ReadElementContentAsString("LN");
                            GXDLMSObject tmp = reader.Objects.FindByLN(obj.ObjectType, obj.LogicalName);
                            if (tmp == null)
                            {
                                reader.Objects.Add(obj);
                            }
                            else
                            {
                                //Version must be update because component might be added to the association view.
                                tmp.Version = obj.Version;
                                obj = tmp;
                            }
                        }
                        else if (string.Compare("Description", target, true) == 0)
                        {
                            obj.Description = reader.ReadElementContentAsString("Description");
                        }
                        else if (string.Compare("Version", target, true) == 0)
                        {
                            obj.Version = (UInt16)reader.ReadElementContentAsInt("Version");
                        }
                        else if (string.Compare("Access", target, true) == 0)
                        {
                            int pos = 0;
                            foreach (byte it in reader.ReadElementContentAsString("Access"))
                            {
                                ++pos;
                                obj.SetAccess(pos, (AccessMode)(it - 0x30));
                            }
                        }
                        else if (string.Compare("Access3", target, true) == 0)
                        {
                            string tmp = reader.ReadElementContentAsString("Access3");
                            if (tmp != null)
                            {
                                for (int pos = 0; pos != tmp.Length / 4; ++pos)
                                {
                                    obj.SetAccess3(1 + pos, (AccessMode3)(int.Parse(tmp.Substring(4 * pos, 4), NumberStyles.HexNumber) & ~0x8000));
                                }
                            }
                        }
                        else if (string.Compare("MethodAccess", target, true) == 0)
                        {
                            int pos = 0;
                            foreach (byte it in reader.ReadElementContentAsString("MethodAccess"))
                            {
                                ++pos;
                                obj.SetMethodAccess(pos, (MethodAccessMode)(it - 0x30));
                            }
                        }
                        else if (string.Compare("MethodAccess3", target, true) == 0)
                        {
                            string tmp = reader.ReadElementContentAsString("MethodAccess3");
                            if (tmp != null)
                            {
                                for (int pos = 0; pos != tmp.Length / 4; ++pos)
                                {
                                    obj.SetMethodAccess3(1 + pos, (MethodAccessMode3)(int.Parse(tmp.Substring(4 * pos, 4), NumberStyles.HexNumber) & ~0x8000));
                                }
                            }
                        }
                        else if (obj != null)
                        {
                            (obj as IGXDLMSBase).Load(reader);
                            obj = null;
                        }
                        else
                        {
                            throw new System.Xml.XmlException(string.Format(System.Globalization.CultureInfo.CurrentCulture, Properties.Resources.UnexpectedCOSEMElement, reader.Name));
                        }
                    }
                    else
                    {
                        reader.Read();
                    }
                }
                foreach (GXDLMSObject it in reader.Objects)
                {
                    (it as IGXDLMSBase).PostLoad(reader);
                }
            }
        }

        /// <summary>
        /// Save COSEM objects to the file.
        /// </summary>
        /// <param name="filename">File name.</param>
        /// <param name="settings">XML write settings.</param>
        public void Save(string filename, GXXmlWriterSettings settings)
        {
            bool ignoreDescription = false;
            if (settings != null)
            {
                ignoreDescription = settings.IgnoreDescription;
            }
            using (Stream stream = File.Create(filename))
            {
                Save(stream, settings);
            }
        }

        /// <summary>
        /// Save COSEM objects to the file.
        /// </summary>
        /// <param name="stream">Stream.</param>
        /// <param name="settings">XML write settings.</param>
        public void Save(Stream stream, GXXmlWriterSettings settings)
        {
            bool omitXmlDeclaration = false;
            bool ignoreDescription = false;
            if (settings != null)
            {
                ignoreDescription = settings.IgnoreDescription;
                omitXmlDeclaration = settings.OmitXmlDeclaration;
            }
            int index = 0;
            if (settings != null)
            {
                index = settings.Index;
            }
            int lnVersion = 2;
            foreach (GXDLMSObject it in this)
            {
                if (it is GXDLMSAssociationLogicalName)
                {
                    lnVersion = it.Version;
                    break;
                }
            }

            using (GXXmlWriter writer = new GXXmlWriter(stream, settings))
            {
                if (!ignoreDescription)
                {
                    writer.WriteStartDocument();
                }
                writer.WriteStartElement("Objects");
                foreach (GXDLMSObject it in this)
                {
                    if (it is IGXDLMSBase)
                    {
                        if (index < 2)
                        {
                            if (settings == null || !settings.Old)
                            {
                                writer.WriteStartElement("GXDLMS" + it.ObjectType.ToString());
                            }
                            else
                            {
                                writer.WriteStartElement("Object");
                                writer.WriteAttributeString("Type", ((int)it.ObjectType).ToString());
                            }
                        }
                        if (index == 0)
                        {
                            // Add SN
                            if (it.ShortName != 0)
                            {
                                writer.WriteElementString("SN", it.ShortName);
                            }
                            // Add LN
                            writer.WriteElementString("LN", it.LogicalName);
                            // Add Version
                            if (it.Version != 0)
                            {
                                writer.WriteElementString("Version", it.Version);
                                if (it is GXDLMSAssociationLogicalName)
                                {
                                    lnVersion = it.Version;
                                }
                            }
                            // Add description if given.
                            if (!ignoreDescription && !string.IsNullOrEmpty(it.Description))
                            {
                                writer.WriteElementString("Description", it.Description);
                            }
                            //Add access rights.
                            if (lnVersion < 3 || it.ObjectType == ObjectType.AssociationShortName)
                            {
                                StringBuilder sb = new StringBuilder();
                                for (int pos = 1; pos != (it as IGXDLMSBase).GetAttributeCount() + 1; ++pos)
                                {
                                    sb.Append(((int)it.GetAccess(pos)).ToString());
                                }
                                writer.WriteElementString("Access", sb.ToString());
                                sb.Length = 0;
                                for (int pos = 1; pos != (it as IGXDLMSBase).GetMethodCount() + 1; ++pos)
                                {
                                    sb.Append(((int)it.GetMethodAccess(pos)).ToString());
                                }
                                writer.WriteElementString("MethodAccess", sb.ToString());
                            }
                            else
                            {
                                StringBuilder sb = new StringBuilder();
                                int value;
                                for (int pos = 1; pos != (it as IGXDLMSBase).GetAttributeCount() + 1; ++pos)
                                {
                                    // Set highest bit to save integer with two chars.
                                    value = 0x8000 | (int)it.GetAccess3(pos);
                                    sb.Append(value.ToString("X"));
                                }
                                writer.WriteElementString("Access3", sb.ToString());
                                sb.Length = 0;
                                for (int pos = 1; pos != (it as IGXDLMSBase).GetMethodCount() + 1; ++pos)
                                {
                                    // Set highest bit to save integer with two chars.
                                    value = 0x8000 | (int)it.GetMethodAccess3(pos);
                                    sb.Append(value.ToString("X"));
                                }
                                writer.WriteElementString("MethodAccess3", sb.ToString());
                            }
                        }
                        if (settings == null || settings.Values)
                        {
                            (it as IGXDLMSBase).Save(writer);
                        }
                        if (index < 2)
                        {
                            // Close object.
                            writer.WriteEndElement();
                        }
                    }
                }
                writer.WriteEndElement();
                if (!ignoreDescription)
                {
                    writer.WriteEndDocument();
                }
            }
        }
    }
}
