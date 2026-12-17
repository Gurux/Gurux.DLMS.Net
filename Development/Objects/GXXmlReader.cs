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

using Gurux.DLMS.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Xml;

namespace Gurux.DLMS.Objects
{

    /// <summary>
    /// Reads COSEM object values and metadata from an XML file or stream.
    /// </summary>
    public class GXXmlReader : IDisposable
    {

        /// <summary>Resolves a COSEM type while ignoring differences in case and underscores.</summary>
        /// <param name="name">Type name without the GXDLMS prefix.</param>
        /// <returns>Object type represented by the XML name.</returns>
        /// <exception cref="ArgumentException">The name cannot be parsed as an object type.</exception>
        internal static ObjectType ParseObjectType(string name)
        {
            // Different bindings capitalise acronyms and separate IEC numbers differently.
            string key = name.Replace("_", "");
            foreach (string candidate in Enum.GetNames(typeof(ObjectType)))
            {
                if (string.Equals(key, candidate.Replace("_", ""), StringComparison.OrdinalIgnoreCase))
                {
                    return (ObjectType)Enum.Parse(typeof(ObjectType), candidate);
                }
            }
            return (ObjectType)Enum.Parse(typeof(ObjectType), name);
        }

        /// <summary>Underlying reader positioned at the current COSEM XML node.</summary>
        XmlReader _reader = null;

        /// <summary>
        /// Collection of read objects.
        /// </summary>
        public GXDLMSObjectCollection Objects
        {
            get;
            internal set;
        }


        /// <summary>
        /// Releases the resources held by the underlying XML stream.
        /// </summary>
        public void Dispose()
        {
            if (_reader != null)
            {
#if !WINDOWS_UWP
                _reader.Close();
#endif
                _reader = null;
            }
        }

        /// <summary>
        /// Initializes an XML reader and an empty collection for the deserialized COSEM objects.
        /// </summary>
        /// <param name="stream">The stream containing the serialized COSEM objects.</param>
        internal GXXmlReader(Stream stream)
        {
            _reader = XmlReader.Create(stream);
            Objects = new GXDLMSObjectCollection();
        }

        /// <summary>
        /// Initializes an XML reader and an empty collection for the deserialized COSEM objects.
        /// </summary>
        /// <param name="filename">The path of the XML file containing the serialized COSEM objects.</param>
        internal GXXmlReader(string filename)
        {
            _reader = XmlReader.Create(filename);
            Objects = new GXDLMSObjectCollection();
        }

        /// <summary>
        /// Gets the qualified name of the current XML node.
        /// </summary>
        public string Name
        {
            get
            {
                return _reader.Name;
            }
        }

        /// <summary>
        /// Advances past XML comments and whitespace to the next significant node.
        /// </summary>
        private void GetNext()
        {
            while (_reader.NodeType == XmlNodeType.Comment || _reader.NodeType == XmlNodeType.Whitespace)
            {
                _reader.Read();
            }
        }

        /// <summary>
        /// Gets whether the XML reader has reached the end of the input.
        /// </summary>
        public bool EOF
        {
            get
            {
                return _reader.EOF;
            }
        }

        /// <summary>
        /// Advances the XML reader to the next node.
        /// </summary>
        ///
        /// <returns><see langword="true" /> if another XML node was read; otherwise, <see langword="false" />.</returns>
        public bool Read()
        {
            return _reader.Read();
        }

        /// <summary>
        /// Consumes the end tag of the named XML element when present.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        public void ReadEndElement(string name)
        {
            GetNext();
            if (_reader.NodeType == XmlNodeType.EndElement && string.Compare(name, _reader.Name, true) == 0)
            {
                _reader.Read();
                GetNext();
            }
        }

        /// <summary>
        /// Determines whether the current XML node is a start element.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <param name="getNext">Whether to consume a matching start tag and skip a matching end tag.</param>
        /// <returns><see langword="true" /> if a matching start element is found; consumed empty elements return false; otherwise, <see langword="false" />.</returns>
        public bool IsStartElement(string name, bool getNext)
        {
            GetNext();
            bool ret = _reader.IsStartElement(name);
            if (getNext && (ret || (_reader.NodeType == XmlNodeType.EndElement && string.Compare(name, _reader.Name, true) == 0)))
            {
                bool isEmpty = _reader.IsEmptyElement;
                _reader.Read();
                if (!ret)
                {
                    ret = IsStartElement(name, getNext);
                }
                else if (isEmpty)
                {
                    if (_reader.NodeType == XmlNodeType.Whitespace)
                    {
                        ret = IsStartElement(name, getNext);
                    }
                    ret = false;
                }
            }
            GetNext();
            return ret;
        }

        /// <summary>
        /// Determines whether the current XML node is a start element.
        /// </summary>
        ///
        /// <returns><see langword="true" /> if the current node is a start element; otherwise, <see langword="false" />.</returns>
        public bool IsStartElement()
        {
            return _reader.IsStartElement();
        }

        /// <summary>
        /// Reads an attribute value by its zero-based position.
        /// </summary>
        ///
        /// <param name="index">Zero-based position of the XML attribute.</param>
        /// <returns>The text read from the XML input.</returns>
        public string GetAttribute(int index)
        {
            return _reader.GetAttribute(index);
        }

        /// <summary>Indicates whether the current element declares an explicit DLMS type.</summary>
        internal bool HasTypeAttribute
        {
            get { return _reader.GetAttribute("Type") != null; }
        }

        /// <summary>
        /// Reads the named XML element and converts its content to int.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <returns>The decoded content, or zero when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public int ReadElementContentAsInt(string name)
        {
            return ReadElementContentAsInt(name, 0);
        }

        /// <summary>
        /// Reads the named XML element and converts its content to int.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <param name="defaultValue">Value returned when the current element name does not match.</param>
        /// <returns>The decoded content, or <paramref name="defaultValue" /> when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public int ReadElementContentAsInt(string name, int defaultValue)
        {
            GetNext();
            if (string.Compare(name, _reader.Name, true) == 0)
            {
                int ret = _reader.ReadElementContentAsInt();
                GetNext();
                return ret;
            }
            return defaultValue;
        }

        /// <summary>
        /// Reads the named XML element and converts its content to long.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <returns>The decoded content, or zero when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public long ReadElementContentAsLong(string name)
        {
            return ReadElementContentAsLong(name, 0);
        }

        /// <summary>
        /// Reads the named XML element and converts its content to long.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <param name="defaultValue">Value returned when the current element name does not match.</param>
        /// <returns>The decoded content, or <paramref name="defaultValue" /> when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public long ReadElementContentAsLong(string name, long defaultValue)
        {
            GetNext();
            if (string.Compare(name, _reader.Name, true) == 0)
            {
                long ret = _reader.ReadElementContentAsLong();
                return ret;
            }
            return defaultValue;
        }

        /// <summary>
        /// Reads the named XML element and converts its content to UInt64.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <returns>The decoded content, or zero when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public UInt64 ReadElementContentAsULong(string name)
        {
            return ReadElementContentAsULong(name, 0);
        }

        /// <summary>
        /// Reads the named XML element and converts its content to UInt64.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <param name="defaultValue">Value returned when the current element name does not match.</param>
        /// <returns>The decoded content, or <paramref name="defaultValue" /> when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public UInt64 ReadElementContentAsULong(string name, UInt64 defaultValue)
        {
            GetNext();
            if (string.Compare(name, _reader.Name, true) == 0)
            {
                UInt64 ret = Convert.ToUInt64(_reader.ReadElementContentAsString());
                return ret;
            }
            return defaultValue;
        }


        /// <summary>
        /// Reads the named XML element and converts its content to double.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <param name="defaultValue">Value returned when the current element name does not match.</param>
        /// <returns>The decoded content, or <paramref name="defaultValue" /> when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public double ReadElementContentAsDouble(string name, double defaultValue)
        {
            GetNext();
            if (string.Compare(name, _reader.Name, true) == 0)
            {
                string str = _reader.ReadElementContentAsString();
                double ret = double.Parse(str, CultureInfo.InvariantCulture);
                return ret;
            }
            return defaultValue;
        }

        /// <summary>
        /// Reads the current XML array or structure contents into an object array.
        /// </summary>
        /// <returns>The decoded array elements in their original order.</returns>
        object[] ReadArray()
        {
            List<object> list = new List<object>();
            while (IsStartElement("Item", false))
            {
                list.Add(ReadElementContentAsObject("Item", null, null, 0));
            }
            return list.ToArray();
        }

        /// <summary>
        /// Reads the named XML element and converts its content to object.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <param name="defaultValue">Value returned when the current element name does not match.</param>
        /// <param name="obj">The COSEM object associated with the value.</param>
        /// <param name="index">The one-based attribute index.</param>
        /// <returns>The decoded content, or <paramref name="defaultValue" /> when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public object ReadElementContentAsObject(string name, object defaultValue, GXDLMSObject obj, byte index)
        {
            GetNext();
            if (string.Compare(name, _reader.Name, true) == 0)
            {
                object ret;
                DataType uiType;
                if (_reader.AttributeCount == 0)
                {
                    ret = null;
                    string str = _reader.ReadElementContentAsString();
                    if (obj != null)
                    {
                        obj.SetDataType(index, DataType.None);
                    }
                }
                else
                {
                    string tmp = _reader.GetAttribute("Type") ?? _reader.GetAttribute(0);
                    DataType dt = (DataType)Enum.Parse(typeof(DataType), tmp);
                    if (obj != null)
                    {
                        obj.SetDataType(index, dt);
                    }
                    string ui = _reader.GetAttribute("UIType");
                    if (!string.IsNullOrEmpty(ui))
                    {
                        uiType = (DataType)Enum.Parse(typeof(DataType), ui);
                    }
                    else
                    {
                        uiType = dt;
                    }
                    if (obj != null && obj.GetUIDataType(index) == DataType.None)
                    {
                        obj.SetUIDataType(index, uiType);
                    }
                    if (dt == DataType.Array || dt == DataType.Structure)
                    {
                        _reader.Read();
                        GetNext();
                        ret = ReadArray();
                        ReadEndElement(name);
                        return ret;
                    }
                    else
                    {
                        string str = _reader.ReadElementContentAsString();
                        if (uiType == DataType.Boolean && (str == "0" || str == "1"))
                        {
                            ret = str == "1";
                        }
                        else
                        {
                            ret = GXDLMSConverter.ChangeType(str, uiType, CultureInfo.InvariantCulture);
                        }
                    }
                }
                while (!(_reader.NodeType == XmlNodeType.Element || _reader.NodeType == XmlNodeType.EndElement))
                {
                    _reader.Read();
                }
                return ret;
            }
            return defaultValue;
        }

        /// <summary>
        /// Reads the named XML element and converts its content to string.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <returns>The decoded content, or <see langword="null" /> when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public string ReadElementContentAsString(string name)
        {
            return ReadElementContentAsString(name, null);
        }

        /// <summary>
        /// Reads the named XML element and converts its content to string.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <param name="defaultValue">Value returned when the current element name does not match.</param>
        /// <returns>The decoded content, or <paramref name="defaultValue" /> when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public string ReadElementContentAsString(string name, string defaultValue)
        {
            GetNext();
            if (string.Compare(name, _reader.Name, true) == 0)
            {
                string ret = _reader.ReadElementContentAsString();
                GetNext();
                return ret;
            }
            return defaultValue;
        }

        /// <summary>
        /// Reads the named XML element and converts its content to GXDateTime.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <returns>The decoded content, or <see langword="null" /> when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public GXDateTime ReadElementContentAsDateTime(string name)
        {
            GetNext();
            if (string.Compare(name, _reader.Name, true) == 0)
            {
                string ret = _reader.ReadElementContentAsString();
                GetNext();
                return new GXDateTime(ret, CultureInfo.InvariantCulture);
            }
            return null;
        }

        /// <summary>
        /// Reads the named XML element and converts its content to GXDate.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <returns>The decoded content, or <see langword="null" /> when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public GXDate ReadElementContentAsDate(string name)
        {
            GetNext();
            if (string.Compare(name, _reader.Name, true) == 0)
            {
                string ret = _reader.ReadElementContentAsString();
                GetNext();
                return new GXDate(ret, CultureInfo.InvariantCulture);
            }
            return null;
        }

        /// <summary>
        /// Reads the named XML element and converts its content to GXTime.
        /// </summary>
        ///
        /// <param name="name">Name of the XML element to read.</param>
        /// <returns>The decoded content, or <see langword="null" /> when the current element name does not match.</returns>
        /// <remarks>Element names are compared without regard to case. An unmatched element is left unread.</remarks>
        public GXTime ReadElementContentAsTime(string name)
        {
            GetNext();
            if (string.Compare(name, _reader.Name, true) == 0)
            {
                string ret = _reader.ReadElementContentAsString();
                GetNext();
                return new GXTime(ret, CultureInfo.InvariantCulture);
            }
            return null;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            if (_reader != null)
            {
                return _reader.NodeType + ", Name=\"" + _reader.Name + "\"";
            }
            return base.ToString();
        }
    }
}
