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
using System.Xml.Serialization;
using System.Collections.Generic;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{

    /// <summary>Configures SMTP authentication, service endpoint, and sender address for outgoing mail.</summary>
    /// <remarks>Initializes the protocol attributes with standard defaults.</remarks>
    /// <param name="ln">Six-component logical name.</param>
    /// <param name="sn">Short name address.</param>
    public class GXDLMSSmtpSetup(string ln, ushort sn) : GXDLMSObject(ObjectType.SmtpSetup, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        public GXDLMSSmtpSetup() : this("0.0.25.5.0.255", 0)
        {
        }

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        /// <param name="ln">Six-component logical name.</param>
        public GXDLMSSmtpSetup(string ln) : this(ln, 0)
        {
        }

        /// <summary>TCP SMTP service port.</summary>
        [XmlIgnore]
        public ushort ServerPort { get; set; } = 25;

        /// <summary>Octets identifying the SMTP user.</summary>
        [XmlIgnore]
        public byte[] UserName { get; set; } = [];

        /// <summary>Authentication password; empty octets disable authentication.</summary>
        [XmlIgnore]
        public byte[] LoginPassword { get; set; } = [];

        /// <summary>DNS name or dotted IP address of the SMTP server.</summary>
        [XmlIgnore]
        public byte[] ServerAddress { get; set; } = [];

        /// <summary>Sender address used in outgoing mail.</summary>
        [XmlIgnore]
        public byte[] SenderAddress { get; set; } = [];

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, ServerPort, UserName, LoginPassword, ServerAddress, SenderAddress];
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = [];
            for (int index = 1; index <= 6; ++index)
            {
                if (all || (index == 1 ? string.IsNullOrEmpty(LogicalName) : CanRead(index)))
                {
                    attributes.Add(index);
                }
            }
            return [.. attributes];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 6;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc/>
        public override DataType GetDataType(int index)
        {
            return index switch
            {
                1 => DataType.OctetString,
                2 => DataType.UInt16,
                3 => DataType.OctetString,
                4 => DataType.OctetString,
                5 => DataType.OctetString,
                6 => DataType.OctetString,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex, nameof(index)),
            };
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemServerPort, Properties.Resources.CosemUserName, Properties.Resources.CosemLoginPassword, Properties.Resources.CosemServerAddress, Properties.Resources.CosemSenderAddress];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [];
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1: return GXCommon.LogicalNameToBytes(LogicalName);
                case 2: return ServerPort;
                case 3: return UserName;
                case 4: return LoginPassword;
                case 5: return ServerAddress;
                case 6: return SenderAddress;
                default: e.Error = ErrorCode.ReadWriteDenied; return null;
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1: LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2: ServerPort = Convert.ToUInt16(e.Value);
                    break;
                case 3: UserName = (byte[])e.Value;
                    break;
                case 4: LoginPassword = (byte[])e.Value;
                    break;
                case 5: ServerAddress = (byte[])e.Value;
                    break;
                case 6: SenderAddress = (byte[])e.Value;
                    break;
                default: e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc/>
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            ServerPort = (ushort)reader.ReadElementContentAsInt("ServerPort");
            UserName = GXCommon.HexToBytes(reader.ReadElementContentAsString("UserName"));
            LoginPassword = GXCommon.HexToBytes(reader.ReadElementContentAsString("LoginPassword"));
            ServerAddress = GXCommon.HexToBytes(reader.ReadElementContentAsString("ServerAddress"));
            SenderAddress = GXCommon.HexToBytes(reader.ReadElementContentAsString("SenderAddress"));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("ServerPort", ServerPort);
            writer.WriteElementString("UserName", GXCommon.ToHex(UserName, false));
            writer.WriteElementString("LoginPassword", GXCommon.ToHex(LoginPassword, false));
            writer.WriteElementString("ServerAddress", GXCommon.ToHex(ServerAddress, false));
            writer.WriteElementString("SenderAddress", GXCommon.ToHex(SenderAddress, false));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
