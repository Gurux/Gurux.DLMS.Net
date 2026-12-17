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
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>
    /// <para>This object configures time synchronization with an NTP server. It defines the server endpoint and any authentication needed to trust its time responses.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to keep a network-connected meter's clock synchronized with a central time service.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSNtpSetup" />.</para>
    /// <para>COSEM interface class 100.</para>
    /// </remarks>
    public class GXDLMSNtpSetup : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSNtpSetup" /> class.
        /// </summary>
        public GXDLMSNtpSetup()
        : this("0.0.25.10.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSNtpSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSNtpSetup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSNtpSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSNtpSetup(string ln, ushort sn)
        : base(ObjectType.NtpSetup, ln, sn)
        {
            Port = 123;
            Keys = new SortedDictionary<UInt32, byte[]>();
        }

        /// <summary>
        /// <para>Enables or disables NTP time synchronization.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Activated).</para>
        /// </remarks>
        [XmlIgnore()]
        public bool Activated
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the time server by a resolvable host name or a textual IPv4 or IPv6 address.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Server address).</para>
        /// </remarks>
        [XmlIgnore()]
        public string ServerAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the server's UDP port. The usual NTP port is 123.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Port).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 Port
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects no authentication, shared secret authentication or the supported autokey mechanism.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Authentication).</para>
        /// </remarks>
        [XmlIgnore()]
        public NtpAuthenticationMethod Authentication
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists shared authentication keys and their identifiers for shared secret operation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Keys).</para>
        /// </remarks>
        [XmlIgnore()]
        public SortedDictionary<UInt32, byte[]> Keys
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Holds the server public key used by the supported IFF autokey authentication scheme.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Client key).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] ClientKey
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] {
                LogicalName,
                Activated,
                ServerAddress,
                Port,
                Authentication,
                Keys,
                ClientKey
            };
        }

        /// <summary>
        /// Synchronizes the time of the DLMS server with the NTP server.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Synchronize(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0);
        }

        /// <summary>
        /// Adds a new symmetric authentication key to authentication key array.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="id">The identifier of the NTP authentication key.</param>
        /// <param name="key">The NTP authentication key bytes associated with the identifier.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] AddAuthenticationKey(GXDLMSClient client, UInt32 id, byte[] key)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            bb.SetUInt8(DataType.UInt32);
            bb.SetUInt32(id);
            bb.SetUInt8(DataType.OctetString);
            GXCommon.SetObjectCount(key.Length, bb);
            bb.Set(key);
            return client.Method(this, 2, bb.Array(), DataType.Structure);
        }

        /// <summary>
        /// Remove symmetric authentication key.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="id">The identifier of the NTP authentication key.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] DeleteAuthenticationKey(GXDLMSClient client, UInt32 id)
        {
            return client.Method(this, 3, id);
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                //Server must handle this. Do nothing...
            }
            else if (e.Index == 2)
            {
                GXStructure tmp = (GXStructure)e.Parameters;
                Keys[(UInt32)tmp[0]] = (byte[])tmp[1];
            }
            else if (e.Index == 3)
            {
                Keys.Remove((UInt32)e.Parameters);
            }
            else
            {
                e.Error = ErrorCode.InconsistentClass;
            }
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
            //Activated
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //ServerAddress
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //Port
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //Authentication
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //Keys
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //ClientKey
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { GXCommon.GetLogicalNameString(), Properties.Resources.CosemActivated, Properties.Resources.CosemServerAddress, Properties.Resources.CosemPort, Properties.Resources.CosemAuthentication, Properties.Resources.CosemKeys, Properties.Resources.CosemClientKey };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { Properties.Resources.CosemSynchronize, Properties.Resources.CosemAddAuthenticationKey, Properties.Resources.CosemDeleteAuthenticationKey };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 7;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 3;
        }

        /// <inheritdoc cref="GXDLMSObject.GetUIDataType(int)" />
        public override DataType GetUIDataType(int index)
        {
            if (index == 3)
            {
                return DataType.String;
            }
            return base.GetUIDataType(index);
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            DataType dt;
            switch (index)
            {
                case 1:
                    dt = DataType.OctetString;
                    break;
                case 2:
                    dt = DataType.Boolean;
                    break;
                case 3:
                    dt = DataType.OctetString;
                    break;
                case 4:
                    dt = DataType.UInt16;
                    break;
                case 5:
                    dt = DataType.Enum;
                    break;
                case 6:
                    dt = DataType.Array;
                    break;
                case 7:
                    dt = DataType.OctetString;
                    break;
                default:
                    throw new ArgumentException(Properties.Resources.GetDataTypeFailedInvalidAttributeIndex);
            }
            return dt;
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            object ret;
            switch (e.Index)
            {
                case 1:
                    ret = GXCommon.LogicalNameToBytes(LogicalName);
                    break;
                case 2:
                    ret = Activated;
                    break;
                case 3:
                    ret = ServerAddress == null ? null : System.Text.Encoding.ASCII.GetBytes(ServerAddress);
                    break;
                case 4:
                    ret = Port;
                    break;
                case 5:
                    ret = Authentication;
                    break;
                case 6:
                    GXByteBuffer bb = new GXByteBuffer();
                    bb.SetUInt8((byte)DataType.Array);
                    //Add count
                    GXCommon.SetObjectCount(Keys.Count, bb);
                    foreach (var it in Keys)
                    {
                        bb.SetUInt8(DataType.Structure);
                        bb.SetUInt8(2); //Count
                        bb.SetUInt8(DataType.UInt32);
                        bb.SetUInt32(it.Key);
                        bb.SetUInt8(DataType.OctetString);
                        GXCommon.SetObjectCount(it.Value.Length, bb);
                        bb.Set(it.Value);
                    }
                    ret = bb.Array();
                    break;
                case 7:
                    ret = ClientKey;
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    ret = null;
                    break;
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
                    Activated = (bool)e.Value;
                    break;
                case 3:
                    if (e.Value is byte[])
                    {
                        ServerAddress = ASCIIEncoding.ASCII.GetString((byte[])e.Value);
                    }
                    else if (e.Value is string str)
                    {
                        ServerAddress = str;
                    }
                    else
                    {
                        ServerAddress = null;
                    }
                    break;
                case 4:
                    Port = Convert.ToUInt16(e.Value);
                    break;
                case 5:
                    Authentication = (NtpAuthenticationMethod)Convert.ToInt32(e.Value);
                    break;
                case 6:
                    Keys.Clear();
                    if (e.Value != null)
                    {
                        foreach (GXStructure it in (GXArray)e.Value)
                        {
                            Keys[(UInt32)it[0]] = (byte[])it[1];
                        }
                    }
                    break;
                case 7:
                    ClientKey = (byte[])e.Value;
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            Activated = reader.ReadElementContentAsInt("Activated", 1) != 0;
            ServerAddress = reader.ReadElementContentAsString("ServerAddress", null);
            Port = (UInt16)reader.ReadElementContentAsInt("Port", 0);
            Authentication = (NtpAuthenticationMethod)reader.ReadElementContentAsInt("Authentication", 0);
            Keys.Clear();
            if (reader.IsStartElement("Keys", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    UInt32 Id = (UInt32)reader.ReadElementContentAsInt("ID");
                    byte[] key = GXCommon.HexToBytes(reader.ReadElementContentAsString("Key"));
                    Keys[Id] = key;
                }
                reader.ReadEndElement("Keys");
            }
            ClientKey = GXCommon.HexToBytes(reader.ReadElementContentAsString("ClientKey", null));
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Activated", Activated);
            writer.WriteElementString("ServerAddress", ServerAddress);
            writer.WriteElementString("Port", Port);
            writer.WriteElementString("Authentication", (int)Authentication);
            writer.WriteStartElement("Keys");
            foreach (var it in Keys)
            {
                writer.WriteStartElement("Item");
                writer.WriteElementString("ID", it.Key.ToString());
                writer.WriteElementString("Key", GXCommon.ToHex(it.Value, false));
                writer.WriteEndElement();
            }
            writer.WriteEndElement();//Keys
            writer.WriteElementString("ClientKey", GXCommon.ToHex(ClientKey, false));
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
