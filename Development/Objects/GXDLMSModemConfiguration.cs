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
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object configures communication between a meter and its modem. It supplies the serial rate, startup commands and modem-specific response strings.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when fitting a modem that needs a particular initialization sequence or uses different response text.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSModemConfiguration" />.</para>
    /// <para>COSEM interface class 27.</para>
    /// </remarks>
    public class GXDLMSModemConfiguration : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Returns the default modem response strings recognized during initialization and connection.
        /// </summary>
        /// <returns>The default modem response strings.</returns>
        static string[] DefaultProfiles()
        {
            return new string[] {"OK", "CONNECT", "RING", "NO CARRIER", "ERROR", "CONNECT 1200", "NO DIAL TONE",
                             "BUSY", "NO ANSWER", "CONNECT 600", "CONNECT 2400", "CONNECT 4800", "CONNECT 9600",
                             "CONNECT 14 400", "CONNECT 28 800", "CONNECT 33 600", "CONNECT 56 000"
                            };
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSModemConfiguration" /> class.
        /// </summary>
        public GXDLMSModemConfiguration()
        : this("0.0.2.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSModemConfiguration" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSModemConfiguration(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSModemConfiguration" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSModemConfiguration(string ln, ushort sn)
        : base(ObjectType.ModemConfiguration, ln, sn)
        {
            InitialisationStrings = new GXDLMSModemInitialisation[0];
            CommunicationSpeed = BaudRate.Baudrate300;
            ModemProfile = DefaultProfiles();
        }

        /// <summary>
        /// <para>Sets the rate between the meter and modem. This may differ from the speed of the external network connection.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Communication speed).</para>
        /// </remarks>
        [XmlIgnore()]
        public BaudRate CommunicationSpeed
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists startup commands and their expected responses, in execution order. Each entry includes the wait in milliseconds after its matching response before the next command is sent.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Initialization strings).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSModemInitialisation[] InitialisationStrings
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Maps familiar modem responses such as connect, busy or no carrier to the text used by the installed modem.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Modem profile).</para>
        /// </remarks>
        [XmlIgnore()]
        public string[] ModemProfile
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, CommunicationSpeed, InitialisationStrings, ModemProfile };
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
            //CommunicationSpeed
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            //InitialisationStrings
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //ModemProfile
            if (all || !base.IsRead(4))
            {
                attributes.Add(4);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Communication Speed",
                              "Initialisation Strings", "Modem Profile"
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
            if (index == 1)
            {
                return DataType.OctetString;
            }
            if (index == 2)
            {
                return DataType.Enum;
            }
            if (index == 3)
            {
                return DataType.Array;
            }
            if (index == 4)
            {
                return DataType.Array;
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
                return CommunicationSpeed;
            }
            if (e.Index == 3)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                //Add count
                int cnt = 0;
                if (InitialisationStrings != null)
                {
                    cnt = InitialisationStrings.Length;
                }
                GXCommon.SetObjectCount(cnt, data);
                if (cnt != 0)
                {
                    foreach (GXDLMSModemInitialisation it in InitialisationStrings)
                    {
                        data.SetUInt8((byte)DataType.Structure);
                        data.SetUInt8((byte)3); //Count
                        GXCommon.SetData(settings, data, DataType.OctetString, ASCIIEncoding.ASCII.GetBytes(it.Request));
                        GXCommon.SetData(settings, data, DataType.OctetString, ASCIIEncoding.ASCII.GetBytes(it.Response));
                        GXCommon.SetData(settings, data, DataType.UInt16, it.Delay);
                    }
                }
                return data.Array();
            }
            if (e.Index == 4)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                //Add count
                int cnt = 0;
                if (ModemProfile != null)
                {
                    cnt = ModemProfile.Length;
                }
                GXCommon.SetObjectCount(cnt, data);
                if (cnt != 0)
                {
                    foreach (string it in ModemProfile)
                    {
                        GXCommon.SetData(settings, data, DataType.OctetString, ASCIIEncoding.ASCII.GetBytes(it));
                    }
                }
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
                CommunicationSpeed = (BaudRate)Convert.ToInt32(e.Value);
            }
            else if (e.Index == 3)
            {
                InitialisationStrings = null;
                if (e.Value != null)
                {
                    List<GXDLMSModemInitialisation> items = new List<GXDLMSModemInitialisation>();
                    foreach (object tmp in (IEnumerable<object>)e.Value)
                    {
                        List<object> it;
                        if (tmp is List<object>)
                        {
                            it = (List<object>)tmp;
                        }
                        else
                        {
                            it = new List<object>((object[])tmp);
                        }
                        GXDLMSModemInitialisation item = new GXDLMSModemInitialisation();
                        item.Request = ASCIIEncoding.ASCII.GetString((byte[])it[0]);
                        item.Response = ASCIIEncoding.ASCII.GetString((byte[])it[1]);
                        if (it.Count > 2)
                        {
                            item.Delay = Convert.ToUInt16(it[2]);
                        }
                        items.Add(item);
                    }
                    InitialisationStrings = items.ToArray();
                }
            }
            else if (e.Index == 4)
            {
                ModemProfile = null;
                if (e.Value != null)
                {
                    List<string> items = new List<string>();
                    foreach (object it in (IEnumerable<object>)e.Value)
                    {
                        items.Add(GXDLMSClient.ChangeType((byte[])it, DataType.String, false).ToString().Trim());
                    }
                    ModemProfile = items.ToArray();
                }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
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
            CommunicationSpeed = (BaudRate)reader.ReadElementContentAsInt("CommunicationSpeed");
            if (reader.IsStartElement("InitialisationStrings", true))
            {
                while (reader.IsStartElement("Initialisation", true))
                {
                    GXDLMSModemInitialisation it = new GXDLMSModemInitialisation();
                    it.Request = reader.ReadElementContentAsString("Request");
                    it.Response = reader.ReadElementContentAsString("Response");
                    it.Delay = (UInt16)reader.ReadElementContentAsInt("Delay");
                }
                reader.ReadEndElement("InitialisationStrings");
            }
            ModemProfile = reader.ReadElementContentAsString("ModemProfile", "").Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("CommunicationSpeed", (int)CommunicationSpeed, (int)BaudRate.Baudrate300);
            writer.WriteStartElement("InitialisationStrings");
            if (InitialisationStrings != null)
            {
                foreach (GXDLMSModemInitialisation it in InitialisationStrings)
                {
                    writer.WriteStartElement("Initialisation");
                    writer.WriteElementString("Request", it.Request);
                    writer.WriteElementString("Response", it.Response);
                    writer.WriteElementString("Delay", it.Delay);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            string str = null;
            if (ModemProfile != null)
            {
                str = string.Join(";", ModemProfile);
            }
            writer.WriteElementString("ModemProfile", str);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
