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
    /// <para>Identifies the initiator currently responsible for an S-FSK server on a power line network.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, verify that a meter is associated with the expected concentrator after registration.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSSFSKActiveInitiator" />.</para>
    /// <para>COSEM interface class 51.</para>
    /// </remarks>
    public class GXDLMSSFSKActiveInitiator : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSFSKActiveInitiator" /> class.
        /// </summary>
        public GXDLMSSFSKActiveInitiator()
        : this("0.0.26.1.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSFSKActiveInitiator" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSSFSKActiveInitiator(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSFSKActiveInitiator" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSSFSKActiveInitiator(string ln, ushort sn)
        : base(ObjectType.SFSKActiveInitiator, ln, sn)
        {
        }

        /// <summary>
        /// Gets or sets the system title of the active S-FSK initiator.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Active Initiator).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] SystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the MAC address of the active S-FSK initiator.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Active Initiator).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 MacAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the logical service access point selector of the active S-FSK initiator.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Active Initiator).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte LSapSelector
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, new object[] { SystemTitle, MacAddress, LSapSelector } };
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
            //Active Initiator
            attributes.Add(2);
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Active Initiator" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Reset NEW not synchronized" };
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
            return 1;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            if (index == 1)
            {
                return DataType.OctetString;
            }
            if (index == 2)
            {
                return DataType.Structure;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            object ret;
            if (e.Index == 1)
            {
                ret = GXCommon.LogicalNameToBytes(LogicalName);
            }
            else if (e.Index == 2)
            {
                GXByteBuffer bb = new GXByteBuffer();
                bb.SetUInt8(DataType.Structure);
                bb.SetUInt8(3);
                GXCommon.SetData(settings, bb, DataType.OctetString, SystemTitle);
                GXCommon.SetData(settings, bb, DataType.UInt16, MacAddress);
                GXCommon.SetData(settings, bb, DataType.UInt8, LSapSelector);
                ret = bb.Array();
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
                ret = null;
            }
            return ret;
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
                    {
                        if (e.Value != null)
                        {
                            List<object> tmp;
                            if (e.Value is List<object>)
                            {
                                tmp = (List<object>)e.Value;
                            }
                            else
                            {
                                tmp = new List<object>((object[])e.Value);
                            }
                            SystemTitle = (byte[])tmp[0];
                            MacAddress = (ushort)tmp[1];
                            LSapSelector = (byte)tmp[2];
                        }
                        else
                        {
                            SystemTitle = null;
                            MacAddress = 0;
                            LSapSelector = 0;
                        }
                        break;
                    }

                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            SystemTitle = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("SystemTitle"));
            MacAddress = (UInt16)reader.ReadElementContentAsInt("MacAddress");
            LSapSelector = (byte)reader.ReadElementContentAsInt("LSapSelector");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("SystemTitle", GXDLMSTranslator.ToHex(SystemTitle));
            writer.WriteElementString("MacAddress", MacAddress);
            writer.WriteElementString("LSapSelector", LSapSelector);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
