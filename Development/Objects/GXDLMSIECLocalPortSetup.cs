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
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object configures the meter's local communication port, including its opening procedure, negotiated speed and local access passwords.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when setting up a local reading probe and checking the initial baud rate and meter address.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability depends on the object version reported by the meter (version 0: attributes 1-9; version 1: attributes 1-9). Use the version-specific descriptions above when an attribute's meaning or representation differs.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSIecLocalPortSetup" />.</para>
    /// <para>COSEM interface class 19.</para>
    /// </remarks>
    public class GXDLMSIECLocalPortSetup : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIECLocalPortSetup" /> class.
        /// </summary>
        public GXDLMSIECLocalPortSetup()
        : this("0.0.20.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIECLocalPortSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSIECLocalPortSetup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIECLocalPortSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSIECLocalPortSetup(string ln, ushort sn)
        : base(ObjectType.IecLocalPortSetup, ln, sn)
        {
            Version = 1;
        }

        /// <summary>
        /// <para>Selects the protocol behavior used when communication starts on the port.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Default mode).</para>
        /// </remarks>
        [XmlIgnore()]
        public OpticalProtocolMode DefaultMode
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the communication rate used for the initial opening exchange.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Default baud rate).</para>
        /// </remarks>
        [XmlIgnore()]
        public BaudRate DefaultBaudrate
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the communication rate proposed by the meter for the session after the opening exchange.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Proposed baud rate).</para>
        /// </remarks>
        [XmlIgnore()]
        public BaudRate ProposedBaudrate
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the minimum delay between receiving a request and beginning the response.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Response time).</para>
        /// </remarks>
        [XmlIgnore()]
        public LocalPortResponseTime ResponseTime
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Holds the address used to select the meter during local communication.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Device address).</para>
        /// </remarks>
        [XmlIgnore()]
        public string DeviceAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Holds the password for the local protocol's P1 password operation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Password 1).</para>
        /// </remarks>
        [XmlIgnore()]
        public string Password1
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Holds the password for the local protocol's P2 password operation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Password 2).</para>
        /// </remarks>
        [XmlIgnore()]
        public string Password2
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Holds the W5 password reserved for national applications.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Password 5).</para>
        /// </remarks>
        [XmlIgnore()]
        public string Password5
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, DefaultMode, DefaultBaudrate,
                              ProposedBaudrate, ResponseTime, DeviceAddress,
                              Password1, Password2, Password5
                            };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = new List<int>();
            //LN is static and read only once.
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                attributes.Add(1);
            }
            //DefaultMode
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            //DefaultBaudrate
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //ProposedBaudrate
            if (all || !base.IsRead(4))
            {
                attributes.Add(4);
            }
            //ResponseTime
            if (all || !base.IsRead(5))
            {
                attributes.Add(5);
            }
            //DeviceAddress
            if (all || !base.IsRead(6))
            {
                attributes.Add(6);
            }
            //Password1
            if (all || !base.IsRead(7))
            {
                attributes.Add(7);
            }
            //Password2
            if (all || !base.IsRead(8))
            {
                attributes.Add(8);
            }
            //Password5
            if (all || !base.IsRead(9))
            {
                attributes.Add(9);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             "Default Mode",
                             "Default Baud rate",
                             "Proposed Baud rate",
                             "Response Time",
                             "Device Address",
                             "Password 1",
                             "Password 2",
                             "Password 5"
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
            return 1;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 9;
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
                    return DataType.Enum;
                case 3:
                    return DataType.Enum;
                case 4:
                    return DataType.Enum;
                case 5:
                    return DataType.Enum;
                case 6:
                    return DataType.OctetString;
                case 7:
                    return DataType.OctetString;
                case 8:
                    return DataType.OctetString;
                case 9:
                    return DataType.OctetString;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    return this.DefaultMode;
                case 3:
                    return this.DefaultBaudrate;
                case 4:
                    return this.ProposedBaudrate;
                case 5:
                    return this.ResponseTime;
                case 6:
                    if (DeviceAddress == null)
                    {
                        return null;
                    }
                    return ASCIIEncoding.ASCII.GetBytes(DeviceAddress);
                case 7:
                    if (Password1 == null)
                    {
                        return null;
                    }
                    return ASCIIEncoding.ASCII.GetBytes(Password1);
                case 8:
                    if (Password2 == null)
                    {
                        return null;
                    }
                    return ASCIIEncoding.ASCII.GetBytes(Password2);
                case 9:
                    if (Password5 == null)
                    {
                        return null;
                    }
                    return ASCIIEncoding.ASCII.GetBytes(Password5);
            }

            e.Error = ErrorCode.ReadWriteDenied;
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
                    DefaultMode = (OpticalProtocolMode)Convert.ToInt32(e.Value);
                    break;
                case 3:
                    DefaultBaudrate = (BaudRate)Convert.ToInt32(e.Value);
                    break;
                case 4:
                    ProposedBaudrate = (BaudRate)Convert.ToInt32(e.Value);
                    break;
                case 5:
                    ResponseTime = (LocalPortResponseTime)Convert.ToInt32(e.Value);
                    break;
                case 6:
                    if (e.Value is byte[])
                    {
                        DeviceAddress = GXDLMSClient.ChangeType((byte[])e.Value, DataType.String, settings.UseUtc2NormalTime).ToString();
                    }
                    else
                    {
                        DeviceAddress = Convert.ToString(e.Value);
                    }
                    break;
                case 7:
                    if (e.Value is byte[])
                    {
                        Password1 = GXDLMSClient.ChangeType((byte[])e.Value, DataType.String, settings.UseUtc2NormalTime).ToString();
                    }
                    else
                    {
                        Password1 = Convert.ToString(e.Value);
                    }
                    break;
                case 8:
                    if (e.Value is byte[])
                    {
                        Password2 = GXDLMSClient.ChangeType((byte[])e.Value, DataType.String, settings.UseUtc2NormalTime).ToString();
                    }
                    else
                    {
                        Password2 = Convert.ToString(e.Value);
                    }
                    break;
                case 9:
                    if (e.Value is byte[])
                    {
                        Password5 = GXDLMSClient.ChangeType((byte[])e.Value, DataType.String, settings.UseUtc2NormalTime).ToString();
                    }
                    else
                    {
                        Password5 = Convert.ToString(e.Value);
                    }
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            DefaultMode = (OpticalProtocolMode)reader.ReadElementContentAsInt("DefaultMode");
            DefaultBaudrate = (BaudRate)reader.ReadElementContentAsInt("DefaultBaudrate");
            ProposedBaudrate = (BaudRate)reader.ReadElementContentAsInt("ProposedBaudrate");
            ResponseTime = (LocalPortResponseTime)reader.ReadElementContentAsInt("ResponseTime");
            DeviceAddress = reader.ReadElementContentAsString("DeviceAddress");
            Password1 = reader.ReadElementContentAsString("Password1");
            Password2 = reader.ReadElementContentAsString("Password2");
            Password5 = reader.ReadElementContentAsString("Password5");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("DefaultMode", (int)DefaultMode);
            writer.WriteElementString("DefaultBaudrate", (int)DefaultBaudrate);
            writer.WriteElementString("ProposedBaudrate", (int)ProposedBaudrate);
            writer.WriteElementString("ResponseTime", (int)ResponseTime);
            writer.WriteElementString("DeviceAddress", DeviceAddress);
            writer.WriteElementString("Password1", Password1);
            writer.WriteElementString("Password2", Password2);
            writer.WriteElementString("Password5", Password5);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
