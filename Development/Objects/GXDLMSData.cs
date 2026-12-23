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
    /// <para>A Data object holds a value whose meaning is identified by its logical name. The value may be a simple item or a structured collection.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to read a device identifier, a configuration value or another item that does not need register scaling.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSData" />.</para>
    /// <para>COSEM interface class 1.</para>
    /// </remarks>
    public class GXDLMSData : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// <para>Contains the stored data. Its type and meaning depend on the particular object instance.</para>
        /// <para>For a Unix-time instance, the value is the number of seconds since 1 January 1970 at 00:00 UTC. The Unix-time editor shows that instant in the local time zone; other Data instances can hold entirely different kinds of values.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Value).</para>
        /// </remarks>
        [XmlIgnore()]
        public object Value
        {
            get;
            set;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSData" /> class.
        /// </summary>
        public GXDLMSData()
        : this(null, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSData" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSData(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSData" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSData(string ln, ushort sn)
        : base(ObjectType.Data, ln, sn)
        {
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Value };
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
            //Value
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { GXCommon.GetLogicalNameString(), "Value" };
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
            return 2;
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
                    {
                        //Value.
                        DataType dt = base.GetDataType(index);
                        if (dt == DataType.None && Value != null)
                        {
                            dt = GXCommon.GetDLMSDataType(Value.GetType());
                            //If user has set initial value.
                            if (dt == DataType.String)
                            {
                                dt = DataType.None;
                            }
                        }
                        return dt;
                    }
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
                    return Value;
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
                    DataType dt = GetDataType(2);
                    if (!e.User && e.Value != null && (dt == DataType.None || dt == DataType.DateTime || dt == DataType.String))
                    {
                        DataType dt2 = GXCommon.GetDLMSDataType(e.Value.GetType());
                        if (dt != dt2)
                        {
                            SetDataType(2, dt2);
                        }
                    }
                    dt = GetUIDataType(2);
                    if (dt == DataType.DateTime && (e.Value is UInt32 || e.Value is UInt64 || e.Value is Int32 || e.Value is Int64))
                    {
                        Value = GXDateTime.FromUnixTime(Convert.ToUInt32(e.Value)).Value.UtcDateTime;
                    }
                    else
                    {
                        Value = e.Value;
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
            Value = reader.ReadElementContentAsObject("Value", null, this, 2);
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementObject("Value", Value, GetDataType(2), GetUIDataType(2));
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
