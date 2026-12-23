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
    /// Save COSEM object to the file.
    /// </summary>
    public class GXXmlWriter : IDisposable
    {
        XmlWriter writer = null;
        Stream stream = null;
        GXXmlWriterSettings Settings = null;

        /// <summary>
        /// Gets whether XML output omits values equal to their defaults.
        /// </summary>
        private bool IgnoreDefaultValues
        {
            get
            {
                if (Settings == null)
                {
                    return false;

                }
                return Settings.IgnoreDefaultValues;
            }
        }

        /// <summary>
        /// Gets whether date and time values are serialized using meter time.
        /// </summary>
        private bool UseMeterTime
        {
            get
            {
                if (Settings == null)
                {
                    return false;
                }
                return Settings.UseMeterTime;
            }
        }


        /// <summary>
        /// Releases the resources held by the underlying XML stream.
        /// </summary>
        public void Dispose()
        {
            if (writer != null)
            {
#if !WINDOWS_UWP
                writer.Close();
#else
                writer.Dispose();
#endif
                writer = null;
            }
            if (stream != null)
            {
#if !WINDOWS_UWP
                stream.Close();
#endif
                stream.Dispose();
                stream = null;
            }
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXXmlWriter" /> class.
        /// </summary>
        /// <param name="filename">File name.</param>
        public GXXmlWriter(string filename) : this(filename, null)
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXXmlWriter" /> class.
        /// </summary>
        /// <param name="filename">File name.</param>
        /// <param name="settings">Serialization settings.</param>
        public GXXmlWriter(string filename, GXXmlWriterSettings settings)
        {
            Settings = settings;
            XmlWriterSettings s = new XmlWriterSettings()
            {
                Indent = true,
                IndentChars = "  ",
                NewLineOnAttributes = false
            };
            if (File.Exists(filename))
            {
                stream = File.Open(filename, FileMode.Truncate);
            }
            else
            {
                stream = File.Open(filename, FileMode.CreateNew);
            }
            writer = XmlWriter.Create(stream, s);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXXmlWriter" /> class.
        /// </summary>
        /// <param name="s">Stream.</param>
        public GXXmlWriter(Stream s) : this(s, null)
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXXmlWriter" /> class.
        /// </summary>
        /// <param name="s">Stream.</param>
        /// <param name="settings">Serialization settings.</param>
        public GXXmlWriter(Stream s, GXXmlWriterSettings settings)
        {
            Settings = settings;
            XmlWriterSettings s2 = new XmlWriterSettings()
            {
                Indent = true,
                IndentChars = "  ",
                NewLineOnAttributes = false
            };
            writer = XmlWriter.Create(s, s2);
        }

        /// <summary>
        /// Writes the XML declaration at the start of the document.
        /// </summary>
        public void WriteStartDocument()
        {
            writer.WriteStartDocument();
        }

        /// <summary>
        /// Writes the start tag of the named XML element.
        /// </summary>
        ///
        /// <param name="name">The XML element or attribute name.</param>
        public void WriteStartElement(string name)
        {
            writer.WriteStartElement(name);
        }

        /// <summary>
        /// Writes an XML attribute with the specified name and value.
        /// </summary>
        ///
        /// <param name="name">The XML element or attribute name.</param>
        /// <param name="value">The value to encode or assign.</param>
        public void WriteAttributeString(string name, string value)
        {
            writer.WriteAttributeString(name, value);
        }

        /// <summary>
        /// Writes a named XML element containing the supplied value.
        /// </summary>
        ///
        /// <param name="name">The XML element or attribute name.</param>
        /// <param name="value">The value to encode or assign.</param>
        /// <remarks>Zero values are omitted when default values are ignored.</remarks>
        public void WriteElementString(string name, UInt64 value)
        {
            if (!IgnoreDefaultValues || value != 0)
            {
                writer.WriteElementString(name, value.ToString());
            }
        }

        /// <summary>
        /// Writes a named XML element containing the supplied value.
        /// </summary>
        ///
        /// <param name="name">The XML element or attribute name.</param>
        /// <param name="value">The value to encode or assign.</param>
        /// <remarks>Numbers use the invariant culture. Values equal to the default are omitted when default values are ignored.</remarks>
        public void WriteElementString(string name, double value)
        {
            WriteElementString(name, value, 0);
        }

        /// <summary>
        /// Writes a named XML element containing the supplied value.
        /// </summary>
        ///
        /// <param name="name">The XML element or attribute name.</param>
        /// <param name="value">The value to encode or assign.</param>
        /// <param name="defaultValue">Value that causes the element to be omitted when default values are ignored.</param>
        /// <remarks>Numbers use the invariant culture. Values equal to the default are omitted when default values are ignored.</remarks>
        public void WriteElementString(string name, double value, double defaultValue)
        {
            if (!IgnoreDefaultValues || value != defaultValue)
            {
                writer.WriteElementString(name, value.ToString(CultureInfo.InvariantCulture));
            }
        }

        /// <summary>
        /// Writes a named XML element containing the supplied value.
        /// </summary>
        ///
        /// <param name="name">The XML element or attribute name.</param>
        /// <param name="value">The value to encode or assign.</param>
        /// <remarks>Zero values are omitted when default values are ignored.</remarks>
        public void WriteElementString(string name, int value)
        {
            if (!IgnoreDefaultValues || value != 0)
            {
                writer.WriteElementString(name, value.ToString());
            }
        }

        /// <summary>
        /// Writes a named XML element containing the supplied value.
        /// </summary>
        ///
        /// <param name="name">The XML element or attribute name.</param>
        /// <param name="value">The value to encode or assign.</param>
        /// <remarks>Text is truncated at the first null character. Null or empty strings are omitted when default values are ignored.</remarks>
        public void WriteElementString(string name, string value)
        {
            if (!string.IsNullOrEmpty(value))
            {
                int eof = value.IndexOf('\0');
                if (eof != -1)
                {
                    value = value.Substring(0, eof);
                }
                writer.WriteElementString(name, value);
            }
            else if (!IgnoreDefaultValues)
            {
                writer.WriteElementString(name, "");
            }
        }

        /// <summary>
        /// Writes a named XML element containing the supplied value.
        /// </summary>
        ///
        /// <param name="name">The XML element or attribute name.</param>
        /// <param name="value">The value to encode or assign.</param>
        /// <remarks>Boolean values are written as 1 or 0. False is omitted when default values are ignored.</remarks>
        public void WriteElementString(string name, bool value)
        {
            if (!IgnoreDefaultValues || value)
            {
                writer.WriteElementString(name, value ? "1" : "0");
            }
        }

        /// <summary>
        /// Writes a named XML element containing the supplied value.
        /// </summary>
        ///
        /// <param name="name">The XML element or attribute name.</param>
        /// <param name="value">The value to encode or assign.</param>
        /// <remarks>Date and time values use the invariant culture and the configured meter or local time zone. Null and minimum date values are omitted when default values are ignored.</remarks>
        public void WriteElementString(string name, GXDateTime value)
        {
            if (value != null && value != DateTime.MinValue)
            {
                string str;
                if (UseMeterTime)
                {
                    str = value.ToFormatMeterString(System.Globalization.CultureInfo.InvariantCulture);
                }
                else
                {
                    str = value.ToFormatString(System.Globalization.CultureInfo.InvariantCulture);
                }
                writer.WriteElementString(name, str);
            }
            else if (!IgnoreDefaultValues)
            {
                writer.WriteElementString(name, "");
            }
        }

        /// <summary>
        /// Writes an array or structure and its nested values as typed XML items.
        /// </summary>
        /// <param name="data">The destination or source buffer containing DLMS-encoded data.</param>
        void WriteArray(object data)
        {
            if (data is List<object>)
            {
                foreach (object tmp in (List<object>)data)
                {
                    if (tmp is byte[])
                    {
                        WriteElementObject("Item", tmp);
                    }
                    else if (tmp is GXArray)
                    {
                        writer.WriteStartElement("Item");
                        writer.WriteAttributeString("Type", ((int)DataType.Array).ToString());
                        WriteArray(tmp);
                        writer.WriteEndElement();
                    }
                    else if (tmp is GXStructure)
                    {
                        writer.WriteStartElement("Item");
                        writer.WriteAttributeString("Type", ((int)DataType.Structure).ToString());
                        WriteArray(tmp);
                        writer.WriteEndElement();
                    }
                    else if (tmp is Enum)
                    {
                        WriteElementObject("Item", Convert.ToInt32(tmp));
                    }
                    else
                    {
                        WriteElementObject("Item", tmp);
                    }
                }
            }
        }

        /// <summary>
        /// Writes a named XML element containing the supplied typed value.
        /// </summary>
        ///
        /// <param name="name">The XML element or attribute name.</param>
        /// <param name="value">The value to encode or assign.</param>
        public void WriteElementObject(string name, object value)
        {
            if (value != null || !IgnoreDefaultValues)
            {
                DataType dt = GXDLMSConverter.GetDLMSDataType(value);
                WriteElementObject(name, value, dt, DataType.None);
            }
        }

        /// <summary>
        /// Write object value to file.
        /// </summary>
        /// <param name="name">Object name.</param>
        /// <param name="value">Object value.</param>
        /// <param name="dt">DLMS data type written in the Type attribute.</param>
        /// <param name="uiType">Data type used to format the value and, when needed, written in the UIType attribute.</param>
        public void WriteElementObject(string name, object value, DataType dt, DataType uiType)
        {
            if (value != null)
            {
                if (IgnoreDefaultValues && value is DateTime && ((DateTime)value == DateTime.MinValue || (DateTime)value == DateTime.MaxValue))
                {
                    return;
                }

                writer.WriteStartElement(name);
                writer.WriteAttributeString("Type", ((int)dt).ToString());
                if (uiType != DataType.None && dt != uiType && (uiType != DataType.String || dt == DataType.OctetString))
                {
                    writer.WriteAttributeString("UIType", ((int)uiType).ToString());
                }
                else if (value is float || value is double)
                {
                    if (value is double)
                    {
                        writer.WriteAttributeString("UIType", ((int)DataType.Float64).ToString());
                    }
                    else
                    {
                        writer.WriteAttributeString("UIType", ((int)DataType.Float32).ToString());
                    }
                }
                if (dt == DataType.Array || dt == DataType.Structure)
                {
                    WriteArray(value);
                }
                else
                {
                    if (value is GXDateTime)
                    {
                        if (UseMeterTime)
                        {
                            writer.WriteString(((GXDateTime)value).ToFormatMeterString(CultureInfo.InvariantCulture));
                        }
                        else
                        {
                            writer.WriteString(((GXDateTime)value).ToFormatString(CultureInfo.InvariantCulture));
                        }
                    }
                    else if (value is DateTime)
                    {
                        writer.WriteString(((DateTime)value).ToString(CultureInfo.InvariantCulture));
                    }
                    else if (value is byte[])
                    {
                        writer.WriteString(GXDLMSTranslator.ToHex((byte[])value));
                    }
                    else
                    {
                        writer.WriteString(Convert.ToString(value, CultureInfo.InvariantCulture));
                    }
                }
                writer.WriteEndElement();
            }
            else if (!IgnoreDefaultValues)
            {
                writer.WriteStartElement(name);
                writer.WriteAttributeString("Type", "0");
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// Write End Element tag.
        /// </summary>
        public void WriteEndElement()
        {
            writer.WriteEndElement();
        }

        /// <summary>
        /// Write End document tag.
        /// </summary>
        public void WriteEndDocument()
        {
            writer.WriteEndDocument();
        }

        /// <summary>
        /// Flushes buffered XML output to the underlying stream.
        /// </summary>
        public void Flush()
        {
            writer.Flush();
        }
    }
}
