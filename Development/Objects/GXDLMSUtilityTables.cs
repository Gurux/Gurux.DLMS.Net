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
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>Utility tables exposes a table identified by a table number as a sequence of bytes. The meaning of those bytes belongs to the table format used by the device.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to read a utility-specific table that is transported through a standard object interface.</para>
    /// <para>The existing Gurux documentation uses this interface to map ANSI C12.19 table data to DLMS objects.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSUtilityTables" />.</para>
    /// <para>The length attribute is computed from <see cref="Buffer" />; it has no separate property.</para>
    /// <para>COSEM interface class 26.</para>
    /// </remarks>
    public class GXDLMSUtilityTables : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSUtilityTables" /> class.
        /// </summary>
        public GXDLMSUtilityTables()
        : this("0.0.65.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSUtilityTables" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSUtilityTables(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSUtilityTables" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSUtilityTables(string ln, ushort sn)
        : base(ObjectType.UtilityTables, ln, sn)
        {
        }

        /// <summary>
        /// <para>Identifies the table represented by this object.</para>
        /// <para>For an ANSI C12.19 mapping, this is the ANSI table number.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Table id).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 TableId
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the table data as bytes.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Buffer).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] Buffer
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            UInt32 len = 0;
            if (Buffer != null)
            {
                len = (UInt32)Buffer.Length;
            }
            return new object[] { LogicalName, TableId, len, Buffer };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = new List<int>();
            //LN is static and read only once.
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                attributes.Add(1);
            }
            //TableId
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //Length
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //Buffer
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Table Id", "Length", "Buffer" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 4;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            switch (index)
            {
                case 1:
                    return DataType.OctetString;
                case 2:
                    return DataType.UInt16;
                case 3:
                    return DataType.UInt32;
                case 4:
                    return DataType.OctetString;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    return TableId;
                case 3:
                    return Buffer == null ? 0 : Buffer.Length;
                case 4:
                    return Buffer;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2:
                    TableId = Convert.ToUInt16(e.Value);
                    break;
                case 3:
                    //Skip len.
                    break;
                case 4:
                    if (e.Value is string)
                    {
                        Buffer = GXCommon.HexToBytes((string)e.Value);
                    }
                    else
                    {
                        Buffer = (byte[])e.Value;
                    }
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            TableId = (UInt16)reader.ReadElementContentAsInt("Id", 0);
            Buffer = GXCommon.HexToBytes(reader.ReadElementContentAsString("Buffer", null));
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Id", TableId);
            writer.WriteElementString("Buffer", GXCommon.ToHex(Buffer, true));
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
