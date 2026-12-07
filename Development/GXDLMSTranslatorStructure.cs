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
using System.Text;
using System.Collections.Generic;
using System;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS
{
    /// <summary>
    /// This class is used internally in GXDLMSTranslator to save generated xml.
    /// </summary>
    internal class GXDLMSTranslatorStructure
    {
        /// <summary>
        /// Is comment added already. Nested comments are not allowed in a XML.
        /// </summary>
        int comments = 0;
        /// <summary>
        /// Gets the XML dialect used to interpret tag names and values.
        /// </summary>
        public TranslatorOutputType OutputType
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets whether generated XML element names omit the namespace prefix.
        /// </summary>
        public bool OmitNameSpace
        {
            get;
            private set;
        }


        /// <summary>
        /// The indentation level; each level adds two spaces.
        /// </summary>
        private int offset;

        /// <summary>
        /// The indentation level; each level adds two spaces.
        /// </summary>
        public int Offset
        {
            get
            {
                return offset;
            }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("offset");
                }
                offset = value;
            }
        }
        internal StringBuilder sb = new StringBuilder();
        private SortedList<int, string> tags;

        /// <summary>
        /// Returns the XML element name for a DLMS data type.
        /// </summary>
        /// <param name="type">The service variant combined with the command to select the element name.</param>
        /// <returns>The XML element name for the requested DLMS data type.</returns>
        public String GetDataType(DataType type)
        {
            return GetTag(GXDLMS.DataTypeOffset + (int)type);
        }

        /**
      Are numeric values shows as hex.
         */
        private bool showNumericsAsHex;

        /// <summary>
        /// Gets or sets whether string values are represented as hexadecimal bytes.
        /// </summary>
        public bool ShowStringAsHex
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether diagnostic XML comments are included.
        /// </summary>
        public bool Comments
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether formatted output suppresses indentation and line breaks.
        /// </summary>
        public bool IgnoreSpaces
        {
            get;
            set;
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="list">List of tags.</param>
        /// <param name="hex">Whether string values are represented as hexadecimal.</param>
        /// <param name="comments">Whether XML comments are included.</param>
        /// <param name="type">Interface or translation type to use.</param>
        /// <param name="omitNameSpace">Whether XML namespaces are omitted.</param>
        /// <param name="numericsAshex">Whether numeric values are represented as hexadecimal.</param>
        public GXDLMSTranslatorStructure(TranslatorOutputType type, bool omitNameSpace, bool numericsAshex, bool hex, bool comments, SortedList<int, string> list)
        {
            OutputType = type;
            OmitNameSpace = omitNameSpace;
            showNumericsAsHex = numericsAshex;
            ShowStringAsHex = hex;
            Comments = comments;
            tags = list;
        }

        /// <summary>
        /// Returns the XML text accumulated by this translator output builder.
        /// </summary>
        /// <returns>The generated XML text.</returns>
        public override string ToString()
        {
            return sb.ToString();
        }

        /// <summary>
        /// Append spaces.
        /// </summary>
        void AppendSpaces()
        {
            if (IgnoreSpaces)
            {
                sb.Append(' ');
            }
            else if (offset > 0)
            {
                sb.Append(' ', 2 * offset);
            }
        }

        /// <summary>
        /// Appends an XML output line, applying the configured dialect and indentation.
        /// </summary>
        /// <param name="str">The text to append to the XML output.</param>
        public void AppendLine(string str)
        {
            if (IgnoreSpaces)
            {
                sb.Append(str);
            }
            else
            {
                AppendSpaces();
                sb.AppendLine(str);
            }
        }

        /// <summary>
        /// Resolves an internal tag identifier to its XML name, including the namespace prefix when required.
        /// </summary>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        /// <returns>The resolved XML name, or an UNKNOWN label containing the unrecognized identifier.</returns>
        private string GetTag(int tag)
        {
            try
            {
                if (OutputType == TranslatorOutputType.SimpleXml || OmitNameSpace)
                {
                    return tags[tag];
                }
                return "x:" + tags[tag];
            }
            catch (KeyNotFoundException)
            {
                return "UNKNOWN(" + tag + ")";
            }

        }

        /// <summary>
        /// Appends an XML output line, applying the configured dialect and indentation.
        /// </summary>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        /// <param name="name">The attribute name used for Simple XML; null selects the default for value lines or omits the attribute for opening tags.</param>
        /// <param name="value">The value to convert or append.</param>
        public void AppendLine(Enum tag, string name, object value)
        {
            AppendLine(Convert.ToInt32(tag), name, value);
        }

        /// <summary>
        /// Appends an XML output line, applying the configured dialect and indentation.
        /// </summary>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        /// <param name="name">The attribute name used for Simple XML; null selects the default for value lines or omits the attribute for opening tags.</param>
        /// <param name="value">The value to convert or append.</param>
        public void AppendLine(int tag, string name, object value)
        {
            AppendLine(GetTag(tag), name, value);
        }

        /// <summary>
        /// Appends an XML output line, applying the configured dialect and indentation.
        /// </summary>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        /// <param name="name">The attribute name used for Simple XML; null selects the default for value lines or omits the attribute for opening tags.</param>
        /// <param name="value">The value to convert or append.</param>
        public void AppendLine(string tag, string name, object value)
        {
            AppendSpaces();
            sb.Append('<');
            sb.Append(tag);
            if (OutputType == TranslatorOutputType.SimpleXml)
            {
                sb.Append(' ');
                if (name == null)
                {
                    sb.Append("Value");
                }
                else
                {
                    sb.Append(name);
                }
                sb.Append("=\"");
            }
            else
            {
                sb.Append('>');
            }
            if (value is byte)
            {
                sb.Append(IntegerToHex((byte)value, 2));
            }
            else if (value is sbyte)
            {
                sb.Append(IntegerToHex((sbyte)value, 2));
            }
            else if (value is UInt16)
            {
                sb.Append(IntegerToHex((UInt16)value, 4));
            }
            else if (value is Int16)
            {
                sb.Append(IntegerToHex((Int16)value, 4));
            }
            else if (value is UInt32)
            {
                sb.Append(IntegerToHex((UInt32)value, 8));
            }
            else if (value is Int32)
            {
                sb.Append(IntegerToHex((Int32)value, 8));
            }
            else if (value is UInt64)
            {
                sb.Append(IntegerToHex((UInt64)value));
            }
            else if (value is Int64)
            {
                sb.Append(IntegerToHex((Int64)value, 16));
            }
            else if (value is byte[])
            {
                sb.Append(GXCommon.ToHex((byte[])value, true));
            }
            else if (value is sbyte[])
            {
                sb.Append(GXCommon.ToHex((byte[])value, true));
            }
            else
            {
                sb.Append(Convert.ToString(value));
            }
            if (OutputType == TranslatorOutputType.SimpleXml)
            {
                sb.Append("\" />");
            }
            else
            {
                sb.Append("</");
                sb.Append(tag);
                sb.Append('>');
            }
            sb.Append('\r');
            sb.Append('\n');
        }

        /// <summary>
        /// Start comment section.
        /// </summary>
        /// <param name="comment">Comment to add.</param>
        public void StartComment(string comment)
        {
            // Is comment added already. Nested comments are not allowed in a XML.
            if (Comments)
            {
                AppendSpaces();
                if (comments == 0)
                {
                    sb.Append("<!-- ");
                }
                else
                {
                    sb.Append("# ");
                }
                ++comments;
                sb.Append(comment);
                sb.Append('\r');
                sb.Append('\n');
                ++offset;
            }
        }

        /// <summary>
        /// End comment section.
        /// </summary>
        public void EndComment()
        {
            if (Comments)
            {
                --comments;
                --offset;
                if (comments == 0)
                {
                    AppendSpaces();
                    sb.Append("-->");
                }
                sb.Append('\r');
                sb.Append('\n');
            }
        }

        /// <summary>
        /// Append comment.
        /// </summary>
        /// <param name="comment">Comment to add.</param>
        public void AppendComment(string comment)
        {
            if (Comments)
            {
                AppendSpaces();
                if (comments == 0)
                {
                    sb.Append("<!-- ");
                    sb.Append(comment);
                    sb.Append(" -->");
                }
                else
                {
                    sb.Append("# ");
                    sb.Append(comment);
                }
                sb.Append('\r');
                sb.Append('\n');
            }
        }

        /// <summary>
        /// Appends text or a tag boundary to the accumulated XML output.
        /// </summary>
        /// <param name="value">The value to convert or append.</param>
        public void Append(String value)
        {
            sb.Append(value);
        }

        /// <summary>
        /// Appends text or a tag boundary to the accumulated XML output.
        /// </summary>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        /// <param name="start">Whether to append an opening tag rather than a closing tag.</param>
        public void Append(int tag, bool start)
        {
            if (start)
            {
                sb.Append('<');
            }
            else
            {
                sb.Append("</");
            }
            sb.Append(GetTag(tag));
            sb.Append('>');
        }

        /// <summary>
        /// Appends an opening XML element and increases the indentation level.
        /// </summary>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        /// <param name="name">The attribute name used for Simple XML; null selects the default for value lines or omits the attribute for opening tags.</param>
        /// <param name="value">The value to convert or append.</param>
        public void AppendStartTag(Enum tag, string name, string value)
        {
            AppendStartTag(Convert.ToInt32(tag), name, value);
        }

        /// <summary>
        /// Appends an opening XML element and increases the indentation level.
        /// </summary>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        /// <param name="name">The attribute name used for Simple XML; null selects the default for value lines or omits the attribute for opening tags.</param>
        /// <param name="value">The value to convert or append.</param>
        public void AppendStartTag(int tag, string name, string value)
        {
            AppendStartTag(tag, name, value, false);
        }

        /// <summary>
        /// Appends an opening XML element and increases the indentation level.
        /// </summary>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        /// <param name="name">The attribute name used for Simple XML; null selects the default for value lines or omits the attribute for opening tags.</param>
        /// <param name="value">The value to convert or append.</param>
        /// <param name="plain">Whether to suppress the line break after an opening tag or indentation before a closing tag.</param>
        public void AppendStartTag(int tag, string name, string value, bool plain)
        {
            AppendSpaces();
            sb.Append('<');
            sb.Append(GetTag(tag));
            if (OutputType == TranslatorOutputType.SimpleXml && name != null)
            {
                sb.Append(' ');
                sb.Append(name);
                sb.Append("=\"");
                sb.Append(value);
                sb.Append("\" >");
            }
            else
            {
                sb.Append(">");
            }
            if (!plain)
            {
                sb.AppendLine("");
            }
            ++offset;
        }

        /// <summary>
        /// Appends an opening XML element and increases the indentation level.
        /// </summary>
        /// <param name="cmd">The DLMS command or element identifier.</param>
        public void AppendStartTag(Enum cmd)
        {
            AppendSpaces();
            sb.Append("<");
            sb.Append(GetTag(Convert.ToInt32(cmd)));
            sb.AppendLine(">");
            ++offset;
        }

        /// <summary>
        /// Appends an opening XML element and increases the indentation level.
        /// </summary>
        /// <param name="cmd">The DLMS command or element identifier.</param>
        /// <param name="type">The service variant combined with the command to select the element name.</param>
        public void AppendStartTag(Command cmd, Enum type)
        {
            AppendSpaces();
            sb.Append("<");
            sb.Append(GetTag((int)cmd << 8 | Convert.ToByte(type)));
            sb.AppendLine(">");
            ++offset;
        }

        /// <summary>
        /// Appends a closing XML element and decreases the indentation level.
        /// </summary>
        /// <param name="cmd">The DLMS command or element identifier.</param>
        public void AppendEndTag(Enum cmd)
        {
            AppendEndTag(Convert.ToInt32(cmd));
        }

        /// <summary>
        /// Appends a closing XML element and decreases the indentation level.
        /// </summary>
        /// <param name="cmd">The DLMS command or element identifier.</param>
        /// <param name="plain">Whether to suppress the line break after an opening tag or indentation before a closing tag.</param>
        public void AppendEndTag(Enum cmd, bool plain)
        {
            AppendEndTag(Convert.ToInt32(cmd), plain);
        }

        /// <summary>
        /// Appends a closing XML element and decreases the indentation level.
        /// </summary>
        /// <param name="cmd">The DLMS command or element identifier.</param>
        /// <param name="type">The service variant combined with the command to select the element name.</param>
        public void AppendEndTag(Command cmd, Enum type)
        {
            AppendEndTag((int)cmd << 8 | Convert.ToByte(type));
        }

        /// <summary>
        /// Appends a closing XML element and decreases the indentation level.
        /// </summary>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        public void AppendEndTag(int tag)
        {
            AppendEndTag(tag, false);
        }

        /// <summary>
        /// Appends a closing XML element and decreases the indentation level.
        /// </summary>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        /// <param name="plain">Whether to suppress the line break after an opening tag or indentation before a closing tag.</param>
        public void AppendEndTag(int tag, bool plain)
        {
            --Offset;
            if (!plain)
            {
                AppendSpaces();
            }
            sb.Append("</");
            sb.Append(GetTag(tag));
            sb.Append(">");
            sb.AppendLine("");
        }

        /// <summary>
        /// Appends an XML element with no content.
        /// </summary>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        public void AppendEmptyTag(int tag)
        {
            AppendEmptyTag(tags[tag]);
        }

        /// <summary>
        /// Appends an XML element with no content.
        /// </summary>
        /// <param name="tag">The internal identifier or XML name of the element.</param>
        public void AppendEmptyTag(String tag)
        {
            AppendSpaces();
            sb.Append("<");
            sb.Append(tag);
            sb.AppendLine("/>");
        }

        /// <summary>
        /// Remove \r\n.
        /// </summary>
        public void Trim()
        {
            sb.Length = sb.Length - 2;
        }

        /// <summary>
        /// Get XML Length.
        /// </summary>
        /// <returns>XML Length.</returns>
        public int GetXmlLength()
        {
            return sb.Length;
        }

        /// <summary>
        /// Set XML Length.
        /// </summary>
        /// <param name="value">XML Length.</param>
        public void SetXmlLength(int value)
        {
            sb.Length = value;
        }

        /// <summary>
        /// Convert integer to string.
        /// </summary>
        /// <param name="value">Conveted value.</param>
        /// <param name="desimals">Desimal count.</param>
        /// <returns>Integer value as a string.</returns>
        public string IntegerToHex(long value, int desimals)
        {
            return IntegerToHex(value, desimals, false);
        }

        /// <summary>
        /// Convert integer to string.
        /// </summary>
        /// <param name="value">Conveted value.</param>
        /// <param name="desimals">Desimal count.</param>
        /// <param name="forceHex">Force value as hex.</param>
        /// <returns>Integer value as a string.</returns>
        public string IntegerToHex(long value, int desimals, bool forceHex)
        {
            if (forceHex || (showNumericsAsHex && OutputType == TranslatorOutputType.SimpleXml))
            {
                string ret = value.ToString("X" + desimals.ToString());
                if (value < 0)
                {
                    ret = ret.Substring(ret.Length - desimals, desimals);
                }
                return ret;
            }
            return value.ToString();
        }

        /// <summary>
        /// Convert integer to string.
        /// </summary>
        /// <param name="value">Conveted value.</param>
        /// <param name="desimals">Desimal count.</param>
        /// <param name="forceHex">Force value as hex.</param>
        /// <returns>Integer value as a string.</returns>
        public string IntegerToHex(UInt64 value, int desimals, bool forceHex)
        {
            if (showNumericsAsHex
                    && OutputType == TranslatorOutputType.SimpleXml)
            {
                return value.ToString("X" + desimals.ToString());
            }
            return value.ToString();
        }

        /// <summary>
        /// Convert integer to string.
        /// </summary>
        /// <param name="value">Conveted value.</param>
        /// <returns>Integer value as a string.</returns>
        public string IntegerToHex(UInt64 value)
        {
            if (showNumericsAsHex
                    && OutputType == TranslatorOutputType.SimpleXml)
            {
                return value.ToString("X16");
            }
            return value.ToString();
        }
    }
}
