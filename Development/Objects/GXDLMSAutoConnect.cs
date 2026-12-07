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
using System.Globalization;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object controls outgoing connections or messages initiated by a meter. It defines connection timing, retry behavior and destinations.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to arrange a meter's scheduled connection to a collection system and retry after a failed attempt.</para>
    /// <para>A meter-initiated connection is useful when the collection service cannot initiate a connection to the meter, for example when the meter's IP address changes.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability depends on the object version reported by the meter (version 0: attributes 1-6; version 1: attributes 1-6; version 2: attributes 1-6). Use the version-specific descriptions above when an attribute's meaning or representation differs.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAutoConnect" />.</para>
    /// <para>COSEM interface class 29.</para>
    /// </remarks>
    public class GXDLMSAutoConnect : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAutoConnect" /> class.
        /// </summary>
        public GXDLMSAutoConnect()
        : this("0.0.2.1.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAutoConnect" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSAutoConnect(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAutoConnect" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSAutoConnect(string ln, ushort sn)
        : base(ObjectType.AutoConnect, ln, sn)
        {
            CallingWindow = new List<KeyValuePair<GXDateTime, GXDateTime>>();
            Version = 2;
        }

        /// <summary>
        /// <para><b>Mode (version 0)</b></para>
        /// <para>Selects whether automatic dialling is disabled, always allowed, limited to the calling window, or allowed outside the window for alarms. Values 200-255 are manufacturer specific.</para>
        /// <para><b>Mode (version 1)</b></para>
        /// <para>Selects automatic dialling timing or delivery by SMS over the mobile or telephone network, or by email. Values 200-255 are manufacturer specific.</para>
        /// <para><b>Mode (version 2)</b></para>
        /// <para>Selects dialling and message delivery behavior, or packet network connection modes 101-104. Packet modes keep the device connected permanently or during the calling window, or connect when the connect method is invoked. Values 200-255 are manufacturer specific.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Mode).</para>
        /// </remarks>
        [XmlIgnore()]
        public AutoConnectMode Mode
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the maximum number of retries after unsuccessful connection attempts.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Repetitions).</para>
        /// </remarks>
        [XmlIgnore()]
        public int Repetitions
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the wait in seconds before retrying a failed connection. Zero leaves the delay unspecified.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Repetition delay).</para>
        /// </remarks>
        [XmlIgnore()]
        public int RepetitionDelay
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the periods during which outgoing connection activity is allowed, subject to the selected mode.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Calling window).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<KeyValuePair<GXDateTime, GXDateTime>> CallingWindow
        {
            get;
            set;
        }

        /// <summary>
        /// <para><b>Phone list (version 0)</b></para>
        /// <para>Lists telephone numbers the modem calls for outgoing communication.</para>
        /// <para><b>Destinations (versions 1-2)</b></para>
        /// <para>Lists remote destinations, such as telephone numbers or email addresses, used for outgoing communication.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Phone list).</para>
        /// </remarks>
        [XmlIgnore()]
        public string[] Destinations
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Mode, Repetitions, RepetitionDelay,
                              CallingWindow.ToArray(), Destinations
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
            //Mode
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //Repetitions
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //RepetitionDelay
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //CallingWindow
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //Destinations
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             "Mode",
                             "Repetitions",
                             "Repetition Delay",
                             "Calling Window",
                             "Destinations"
                            };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            if (Version == 0)
            {
                return new string[0];
            }
            return new string[] { "Connect" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 2;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 6;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            if (Version == 0)
            {
                return 0;
            }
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
                return DataType.Enum;
            }
            if (index == 3)
            {
                return DataType.UInt8;
            }
            if (index == 4)
            {
                return DataType.UInt16;
            }
            if (index == 5)
            {
                return DataType.Array;
            }
            if (index == 6)
            {
                return DataType.Array;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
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
                    ret = (byte)Mode;
                    break;
                case 3:
                    ret = Repetitions;
                    break;
                case 4:
                    ret = RepetitionDelay;
                    break;
                case 5:
                    {
                        int cnt = CallingWindow.Count;
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Array);
                        //Add count
                        GXCommon.SetObjectCount(cnt, data);
                        if (cnt != 0)
                        {
                            foreach (var it in CallingWindow)
                            {
                                data.SetUInt8((byte)DataType.Structure);
                                data.SetUInt8(2); //Count
                                GXCommon.SetData(settings, data, DataType.OctetString, it.Key); //start_time
                                GXCommon.SetData(settings, data, DataType.OctetString, it.Value); //end_time
                            }
                        }
                        ret = data.Array();
                        break;
                    }
                case 6:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Array);
                        if (Destinations == null)
                        {
                            //Add count
                            GXCommon.SetObjectCount(0, data);
                        }
                        else
                        {
                            int cnt = Destinations.Length;
                            //Add count
                            GXCommon.SetObjectCount(cnt, data);
                            foreach (string it in Destinations)
                            {
                                if (DestinationsAsString)
                                {
                                    GXCommon.SetData(settings, data, DataType.String, it); //destination
                                }
                                else
                                {
                                    GXCommon.SetData(settings, data, DataType.OctetString, Encoding.ASCII.GetBytes(it)); //destination
                                }
                            }
                        }
                        ret = data.Array();
                        break;
                    }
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
            if (e.Index == 1)
            {
                LogicalName = GXCommon.ToLogicalName(e.Value);
            }
            else if (e.Index == 2)
            {
                Mode = (AutoConnectMode)Convert.ToInt32(e.Value);
            }
            else if (e.Index == 3)
            {
                Repetitions = Convert.ToInt32(e.Value);
            }
            else if (e.Index == 4)
            {
                RepetitionDelay = Convert.ToInt32(e.Value);
            }
            else if (e.Index == 5)
            {
                CallingWindow.Clear();
                if (e.Value != null)
                {
                    List<object> item;
                    foreach (object tmp in (IEnumerable<object>)e.Value)
                    {
                        if (tmp is List<object>)
                        {
                            item = (List<object>)tmp;
                        }
                        else
                        {
                            item = new List<object>((object[])tmp);
                        }
                        GXDateTime start = (GXDateTime)GXDLMSClient.ChangeType((byte[])item[0], DataType.DateTime, settings.UseUtc2NormalTime);
                        GXDateTime end = (GXDateTime)GXDLMSClient.ChangeType((byte[])item[1], DataType.DateTime, settings.UseUtc2NormalTime);
                        CallingWindow.Add(new KeyValuePair<GXDateTime, GXDateTime>(start, end));
                    }
                }
            }
            else if (e.Index == 6)
            {
                Destinations = null;
                if (e.Value != null)
                {
                    List<object> arr;
                    if (e.Value is List<object>)
                    {
                        arr = (List<object>)e.Value;
                    }
                    else
                    {
                        arr = new List<object>((object[])e.Value);
                    }
                    List<string> items = new List<string>();
                    foreach (object item in arr)
                    {
                        string it;
                        if (item is byte[])
                        {
                            it = GXDLMSClient.ChangeType((byte[])item, DataType.String, false).ToString();
                        }
                        else
                        {
                            it = Convert.ToString(item);
                            DestinationsAsString = true;
                        }
                        items.Add(it);
                    }
                    Destinations = items.ToArray();
                }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        bool DestinationsAsString = false;

        /// <summary>
        /// Initiates the connection process.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Connect(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0);
        }

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index != 1)
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            Mode = (AutoConnectMode)reader.ReadElementContentAsInt("Mode");
            Repetitions = reader.ReadElementContentAsInt("Repetitions");
            RepetitionDelay = reader.ReadElementContentAsInt("RepetitionDelay");
            CallingWindow.Clear();
            if (reader.IsStartElement("CallingWindow", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDateTime start = new GXDateTime(reader.ReadElementContentAsString("Start"), CultureInfo.InvariantCulture);
                    GXDateTime end = new GXDateTime(reader.ReadElementContentAsString("End"), CultureInfo.InvariantCulture);
                    CallingWindow.Add(new KeyValuePair<DLMS.GXDateTime, DLMS.GXDateTime>(start, end));
                }
                reader.ReadEndElement("CallingWindow");
            }
            Destinations = reader.ReadElementContentAsString("Destinations", "").Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries);
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Mode", (int)Mode);
            writer.WriteElementString("Repetitions", Repetitions);
            writer.WriteElementString("RepetitionDelay", RepetitionDelay);
            writer.WriteStartElement("CallingWindow");
            if (CallingWindow != null)
            {
                foreach (KeyValuePair<GXDateTime, GXDateTime> it in CallingWindow)
                {
                    writer.WriteStartElement("Item");
                    //Some meters are returning time here, not date-time.
                    writer.WriteElementString("Start", new GXDateTime(it.Key));
                    writer.WriteElementString("End", new GXDateTime(it.Value));
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            if (Destinations != null)
            {
                writer.WriteElementString("Destinations", string.Join(";", Destinations));
            }
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
