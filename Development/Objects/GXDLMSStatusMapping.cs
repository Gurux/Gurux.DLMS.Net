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
    /// <para>This object explains the bits in a meter status word by linking them to entries in a status reference table. It separates the current status value from the meaning of each bit.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to interpret an alarm or event status word whose bits refer to a shared status table.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSStatusMapping" />.</para>
    /// <para>COSEM interface class 63.</para>
    /// </remarks>
    public class GXDLMSStatusMapping : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// <para>Holds the current status value. Its contents are interpreted as bits even when the value is carried in a number or string.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Status word).</para>
        /// </remarks>
        [XmlIgnore()]
        public object StatusWord
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the reference status table and maps bit positions to its entries. A starting entry can describe consecutive mappings, or a list can map each bit separately.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Mapping table).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXMappingTable MappingTable
        {
            get;
            set;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSStatusMapping" /> class.
        /// </summary>
        public GXDLMSStatusMapping()
        : this("0.0.96.5.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSStatusMapping" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSStatusMapping(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSStatusMapping" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSStatusMapping(string ln, ushort sn)
        : base(ObjectType.StatusMapping, ln, sn)
        {
            MappingTable = new GXMappingTable();
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, StatusWord, MappingTable };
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
            //StatusWord
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //MappingTable
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { GXCommon.GetLogicalNameString(), "Status word", "Mapping table" };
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
            return 3;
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
                    //Logical name.
                    return DataType.OctetString;
                case 2:
                    //StatusWord.
                    DataType dt = base.GetDataType(index);
                    if (dt == DataType.None && StatusWord != null)
                    {
                        dt = GXCommon.GetDLMSDataType(StatusWord.GetType());
                        //If user has set initial value.
                        if (dt == DataType.String)
                        {
                            dt = DataType.None;
                        }
                    }
                    return dt;
                case 3:
                    //MappingTable.
                    return DataType.Structure;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <inheritdoc />
        public override DataType GetUIDataType(int index)
        {
            return GetDataType(index);
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    return StatusWord;
                case 3:
                    GXByteBuffer data = new GXByteBuffer();
                    data.SetUInt8((byte)DataType.Structure);
                    //Add count
                    data.SetUInt8((byte)2);
                    GXCommon.SetData(settings, data, DataType.UInt8, MappingTable.RefefenceTableId);
                    GXCommon.SetData(settings, data, GXDLMSConverter.GetDLMSDataType(MappingTable.RefefenceTableMapping), MappingTable.RefefenceTableMapping);
                    return data.Array();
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
                    StatusWord = e.Value;
                    break;
                case 3:
                    GXStructure s = e.Value as GXStructure;
                    if (s != null && s.Count == 2)
                    {
                        MappingTable.RefefenceTableId = (byte)s[0];
                        MappingTable.RefefenceTableMapping = s[1];
                    }
                    else
                    {
                        e.Error = ErrorCode.ReadWriteDenied;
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
            StatusWord = reader.ReadElementContentAsObject("StatusWord", null, this, 2);
            MappingTable.RefefenceTableId = (byte)reader.ReadElementContentAsInt("TableId");
            MappingTable.RefefenceTableMapping = reader.ReadElementContentAsObject("RefefenceTableMapping", null, this, 3);
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementObject("StatusWord", StatusWord, GetDataType(2), GetUIDataType(2));
            writer.WriteElementString("TableId", MappingTable.RefefenceTableId);
            DataType dt = DataType.None;
            if (MappingTable.RefefenceTableMapping != null)
            {
                dt = GXCommon.GetDLMSDataType(MappingTable.RefefenceTableMapping.GetType());
            }
            writer.WriteElementObject("RefefenceTableMapping", MappingTable.RefefenceTableMapping, dt, DataType.None);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
