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
using Gurux.DLMS.Secure;

namespace Gurux.DLMS
{
    /// <summary>
    /// Holds the session state, tag lookup and value-format options used while encoding XML into DLMS PDUs.
    /// </summary>
    internal class GXDLMSXmlSettings
    {
        public AssociationResult result = AssociationResult.Accepted;
        public SourceDiagnostic diagnostic = SourceDiagnostic.None;
        public int serviceError = -1;
        public byte reason = 0;
        public Command command;
        public int count = 0;
        public byte requestType = 0xFF;
        public uint? longInvokeId;

        /// <summary>
        /// GW network ID.
        /// </summary>
        public Command gwCommand = 0;

        /// <summary>
        /// GW network ID.
        /// </summary>
        public byte networkId = 0;

        /// <summary>
        /// GW physical device address.
        /// </summary>
        public byte[] physicalDeviceAddress = null;
        public GXByteBuffer attributeDescriptor = new GXByteBuffer();
        public GXByteBuffer data = new GXByteBuffer();
        public GXDLMSSettings settings = new GXDLMSSettings(true, InterfaceType.HDLC);
        public SortedList<string, int> tags = new SortedList<string, int>();
        public GXDateTime time = DateTime.MinValue;

        /// <summary>
        /// Is xml used as a reply template.
        /// </summary>
        public bool template;

        /// <summary>
        /// Are numeric values shows as hex.
        /// </summary>
        private bool showNumericsAsHex;
        public bool showStringAsHex = false;

        /// <summary>
        /// Gets the XML dialect used to interpret tag names and values.
        /// </summary>
        public TranslatorOutputType OutputType
        {
            get;
            private set;
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="list">The tag-name lookup table to populate or use for XML conversion.</param>
        /// <param name="type">Interface or translation type to use.</param>
        /// <param name="numericsAsHex">Whether numeric values are represented as hexadecimal.</param>
        /// <param name="hex">Whether string values are represented as hexadecimal.</param>
        public GXDLMSXmlSettings(TranslatorOutputType type,
                                 bool numericsAsHex, bool hex, SortedList<string, int> list)
        {
            OutputType = type;
            showNumericsAsHex = type == TranslatorOutputType.SimpleXml && numericsAsHex;
            showStringAsHex = hex;
            settings.InterfaceType = InterfaceType.PDU;
            settings.Cipher = new GXCiphering(ASCIIEncoding.ASCII.GetBytes("ABCDEFGH"));
            tags = list;
        }

        /// <summary>
        /// Parses an integer using the configured decimal or hexadecimal numeric format.
        /// </summary>
        /// <param name="value">The value to convert or append.</param>
        /// <returns>The parsed integer in the requested CLR numeric type.</returns>
        public int ParseInt(string value)
        {
            if (showNumericsAsHex)
            {
                return int.Parse(value, System.Globalization.NumberStyles.AllowHexSpecifier);
            }
            return int.Parse(value);
        }

        /// <summary>
        /// Parses an integer using the configured decimal or hexadecimal numeric format.
        /// </summary>
        /// <param name="value">The value to convert or append.</param>
        /// <returns>The parsed integer in the requested CLR numeric type.</returns>
        public sbyte ParseSignedByte(string value)
        {
            return showNumericsAsHex
                ? sbyte.Parse(value, System.Globalization.NumberStyles.AllowHexSpecifier)
                : sbyte.Parse(value);
        }

        /// <summary>
        /// Parses an integer using the configured decimal or hexadecimal numeric format.
        /// </summary>
        /// <param name="value">The value to convert or append.</param>
        /// <returns>The parsed integer in the requested CLR numeric type.</returns>
        public short ParseShort(string value)
        {
            if (showNumericsAsHex)
            {
                return short.Parse(value, System.Globalization.NumberStyles.AllowHexSpecifier);
            }
            return short.Parse(value);
        }

        /// <summary>
        /// Parses an integer using the configured decimal or hexadecimal numeric format.
        /// </summary>
        /// <param name="value">The value to convert or append.</param>
        /// <returns>The parsed integer in the requested CLR numeric type.</returns>
        public long ParseLong(String value)
        {
            if (showNumericsAsHex)
            {
                return long.Parse(value, System.Globalization.NumberStyles.AllowHexSpecifier);
            }
            return long.Parse(value);
        }

        /// <summary>
        /// Parses an integer using the configured decimal or hexadecimal numeric format.
        /// </summary>
        /// <param name="value">The value to convert or append.</param>
        /// <returns>The parsed integer in the requested CLR numeric type.</returns>
        public UInt64 ParseULong(String value)
        {
            if (showNumericsAsHex)
            {
                return UInt64.Parse(value, System.Globalization.NumberStyles.AllowHexSpecifier);
            }
            return UInt64.Parse(value);
        }
    }
}
