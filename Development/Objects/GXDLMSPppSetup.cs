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
using System.Text;
using System.Xml.Serialization;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object configures a point-to-point connection that can carry IP communication. It links the physical port to link negotiation, IP negotiation and authentication settings.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when a meter reaches an IP network through a modem or another point-to-point link.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSPPPSetup" />.</para>
    /// <para>COSEM interface class 44.</para>
    /// </remarks>
    public class GXDLMSPppSetup : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPppSetup" /> class.
        /// </summary>
        public GXDLMSPppSetup()
        : this("0.0.25.3.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPppSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSPppSetup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPppSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSPppSetup(string ln, ushort sn)
        : base(ObjectType.PppSetup, ln, sn)
        {
            LCPOptions = new GXDLMSPppSetupLcpOption[0];
            IPCPOptions = new GXDLMSPppSetupIPCPOption[0];
        }

        /// <summary>
        /// <para>Identifies the setup object for the physical interface that carries the PPP connection.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Physical layer reference).</para>
        /// </remarks>
        [XmlIgnore()]
        public string PHYReference
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists link negotiation options, such as receive size, authentication protocol and compression settings.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (LCP options).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSPppSetupLcpOption[] LCPOptions
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists options negotiated for IP communication over the PPP link, such as IP addressing.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (IPCP options).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSPppSetupIPCPOption[] IPCPOptions
        {
            get;
            set;
        }

        /// <summary>
        /// PPP authentication procedure type.
        /// </summary>
        [XmlIgnore()]
        public PppAuthenticationType Authentication
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the user name included in the PPP authentication attribute.
        /// </summary>
        [XmlIgnore()]
        public byte[] UserName
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the password included in the PPP authentication attribute.
        /// </summary>
        [XmlIgnore()]
        public byte[] Password
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            StringBuilder sb = new StringBuilder();
            if (UserName != null)
            {
                sb.Append(ASCIIEncoding.ASCII.GetString(UserName));
            }
            if (Password != null)
            {
                if (sb.Length != 0)
                {
                    sb.Append(" ");
                }
                sb.Append(ASCIIEncoding.ASCII.GetString(Password));
            }
            return new object[] { LogicalName, PHYReference, LCPOptions, IPCPOptions, sb.ToString() };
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
            //PHYReference
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            //LCPOptions
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //IPCPOptions
            if (all || !base.IsRead(4))
            {
                attributes.Add(4);
            }
            //PPPAuthentication
            if (all || !base.IsRead(5))
            {
                attributes.Add(5);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "PHY Reference",
                              "LCP Options", "IPCP Options", "PPP Authentication"
                            };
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
            return 5;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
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
                return DataType.OctetString;
            }
            if (index == 3)
            {
                return DataType.Array;
            }
            if (index == 4)
            {
                return DataType.Array;
            }
            if (index == 5)
            {
                if (UserName == null || UserName.Length == 0)
                {
                    return DataType.None;
                }
                return DataType.Structure;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                return GXCommon.LogicalNameToBytes(LogicalName);
            }
            if (e.Index == 2)
            {
                return GXCommon.LogicalNameToBytes(PHYReference);
            }
            if (e.Index == 3)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                if (LCPOptions == null)
                {
                    data.SetUInt8(0);
                }
                else
                {
                    data.SetUInt8((byte)LCPOptions.Length);
                    foreach (GXDLMSPppSetupLcpOption it in LCPOptions)
                    {
                        data.SetUInt8((byte)DataType.Structure);
                        data.SetUInt8((byte)3);
                        GXCommon.SetData(settings, data, DataType.UInt8, it.Type);
                        GXCommon.SetData(settings, data, DataType.UInt8, it.Length);
                        GXCommon.SetData(settings, data, GXDLMSConverter.GetDLMSDataType(it.Data), it.Data);
                    }
                }
                return data.Array();
            }
            if (e.Index == 4)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                if (IPCPOptions == null)
                {
                    data.SetUInt8(0);
                }
                else
                {
                    data.SetUInt8((byte)IPCPOptions.Length);
                    foreach (GXDLMSPppSetupIPCPOption it in IPCPOptions)
                    {
                        data.SetUInt8((byte)DataType.Structure);
                        data.SetUInt8((byte)3);
                        GXCommon.SetData(settings, data, DataType.UInt8, it.Type);
                        GXCommon.SetData(settings, data, DataType.UInt8, it.Length);
                        GXCommon.SetData(settings, data, GXDLMSConverter.GetDLMSDataType(it.Data), it.Data);
                    }
                }
                return data.Array();
            }
            else if (e.Index == 5)
            {
                if (UserName == null || UserName.Length == 0)
                {
                    return null;
                }
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8(2);
                GXCommon.SetData(settings, data, DataType.OctetString, UserName);
                GXCommon.SetData(settings, data, DataType.OctetString, Password);
                return data.Array();
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                LogicalName = GXCommon.ToLogicalName(e.Value);
            }
            else if (e.Index == 2)
            {
                PHYReference = GXCommon.ToLogicalName(e.Value);
            }
            else if (e.Index == 3)
            {
                List<GXDLMSPppSetupLcpOption> items = new List<GXDLMSPppSetupLcpOption>();
                if (e.Value is List<object>)
                {
                    foreach (List<object> item in (List<object>)e.Value)
                    {
                        GXDLMSPppSetupLcpOption it = new GXDLMSPppSetupLcpOption();
                        it.Type = (PppSetupLcpOptionType)Convert.ToByte(item[0]);
                        it.Length = Convert.ToByte(item[1]);
                        it.Data = item[2];
                        items.Add(it);
                    }
                }
                LCPOptions = items.ToArray();
            }
            else if (e.Index == 4)
            {
                List<GXDLMSPppSetupIPCPOption> items = new List<GXDLMSPppSetupIPCPOption>();
                if (e.Value is List<object>)
                {
                    foreach (List<object> item in (List<object>)e.Value)
                    {
                        GXDLMSPppSetupIPCPOption it = new GXDLMSPppSetupIPCPOption();
                        it.Type = (PppSetupIPCPOptionType)Convert.ToByte(item[0]);
                        it.Length = Convert.ToByte(item[1]);
                        it.Data = item[2];
                        items.Add(it);
                    }
                }
                IPCPOptions = items.ToArray();
            }
            else if (e.Index == 5)
            {
                if (e.Value != null)
                {
                    UserName = (byte[])((List<object>)e.Value)[0];
                    Password = (byte[])((List<object>)e.Value)[1];
                }
                else
                {
                    UserName = Password = null;
                }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            PHYReference = reader.ReadElementContentAsString("PHYReference");
            List<GXDLMSPppSetupLcpOption> options = new List<GXDLMSPppSetupLcpOption>();
            if (reader.IsStartElement("LCPOptions", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSPppSetupLcpOption it = new GXDLMSPppSetupLcpOption();
                    it.Type = (PppSetupLcpOptionType)reader.ReadElementContentAsInt("Type");
                    it.Length = (byte)reader.ReadElementContentAsInt("Length");
                    it.Data = reader.ReadElementContentAsObject("Data", null, null, 0);
                }
                reader.ReadEndElement("LCPOptions");
            }
            LCPOptions = options.ToArray();

            List<GXDLMSPppSetupIPCPOption> list = new List<GXDLMSPppSetupIPCPOption>();
            if (reader.IsStartElement("IPCPOptions", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSPppSetupIPCPOption it = new GXDLMSPppSetupIPCPOption();
                    it.Type = (PppSetupIPCPOptionType)reader.ReadElementContentAsInt("Type");
                    it.Length = (byte)reader.ReadElementContentAsInt("Length");
                    it.Data = reader.ReadElementContentAsObject("Data", null, null, 0);
                }
                reader.ReadEndElement("IPCPOptions");
            }
            IPCPOptions = list.ToArray();

            UserName = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("UserName"));
            Password = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("Password"));
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("PHYReference", PHYReference);
            writer.WriteStartElement("LCPOptions");
            if (LCPOptions != null)
            {
                foreach (GXDLMSPppSetupLcpOption it in LCPOptions)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Type", (int)it.Type);
                    writer.WriteElementString("Length", it.Length);
                    writer.WriteElementObject("Data", it.Data);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteStartElement("IPCPOptions");
            if (IPCPOptions != null)
            {
                foreach (GXDLMSPppSetupIPCPOption it in IPCPOptions)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Type", (int)it.Type);
                    writer.WriteElementString("Length", it.Length);
                    writer.WriteElementObject("Data", it.Data);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteElementString("UserName", GXDLMSTranslator.ToHex(UserName));
            writer.WriteElementString("Password", GXDLMSTranslator.ToHex(Password));
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
