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
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{      
    /// <summary>
    /// <para>Shows the health and traffic statistics of an M-Bus communication link.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, compare received signal strength and failed frames when investigating missed wireless meter readings.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSMBusDiagnostic" />.</para>
    /// <para>COSEM interface class 77.</para>
    /// </remarks>
    public class GXDLMSMBusDiagnostic : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusDiagnostic" /> class.
        /// </summary>
        public GXDLMSMBusDiagnostic()
        : this("0.0.24.9.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusDiagnostic" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSMBusDiagnostic(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusDiagnostic" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSMBusDiagnostic(string ln, ushort sn)
        : base(ObjectType.MBusDiagnostic, ln, sn)
        {
            BroadcastFrames = new List<GXBroadcastFrameCounter>();
            CaptureTime = new GXCaptureTime();
        }

        /// <summary>
        /// <para>Shows the strength of the last received wireless M-Bus signal in dBm. This applies to bidirectional wireless communication.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Received signal strength).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte ReceivedSignalStrength
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the channel on which communication is taking place.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Channel Id).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte ChannelId
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports the current condition of the communication link.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Link status).</para>
        /// </remarks>
        [XmlIgnore()]
        public MBusLinkStatus LinkStatus
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Records broadcast reception counts separately for each client identifier, together with the time of the last received frame.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Broadcast frames).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXBroadcastFrameCounter> BroadcastFrames
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts frames transmitted by the interface.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Transmissions).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 Transmissions
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts received frames that passed their checksum check.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Received frames).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 ReceivedFrames
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts received frames that failed their checksum check.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Failed received frames).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 FailedReceivedFrames
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the most recently changed diagnostic attribute and records when it changed.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Capture time).</para>
        /// </remarks>
        /// <seealso cref="ReceivedSignalStrength" />
        /// <seealso cref="LinkStatus" />
        /// <seealso cref="Transmissions" />
        /// <seealso cref="ReceivedFrames" />
        /// <seealso cref="FailedReceivedFrames" />
        [XmlIgnore()]
        public GXCaptureTime CaptureTime
        {
            get;
            set;
        }

        /// <summary>
        /// Reset value.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0);
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, ReceivedSignalStrength ,ChannelId
                ,LinkStatus ,BroadcastFrames,Transmissions ,ReceivedFrames
                ,FailedReceivedFrames,CaptureTime };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                ReceivedSignalStrength = 0;
                Transmissions = 0;
                ReceivedFrames = 0;
                FailedReceivedFrames = 0;
                CaptureTime = null;
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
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
            //ReceivedSignalStrength
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //ChannelId
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //LinkStatus 
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //BroadcastFrames
            if (all || !base.IsRead(5))
            {
                attributes.Add(5);
            }
            //Transmissions
            if (all || !base.IsRead(6))
            {
                attributes.Add(6);
            }
            //ReceivedFrames
            if (all || !base.IsRead(7))
            {
                attributes.Add(7);
            }
            //FailedReceivedFrames
            if (all || !base.IsRead(8))
            {
                attributes.Add(8);
            }
            //CaptureTime
            if (all || !base.IsRead(9))
            {
                attributes.Add(9);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { GXCommon.GetLogicalNameString(), "Received signal strength ","Channel Id"
                ,"Link status" ,"Broadcast frames","Transmissions" ,"Received frames"
                ,"Failed received frames","Capture time"};
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Reset" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 9;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            switch (index)
            {
                case 1:
                    return DataType.OctetString;
                case 2:
                    return DataType.UInt8;
                case 3:
                    return DataType.UInt8;
                case 4:
                    return DataType.Enum;
                case 5:
                    return DataType.Array;
                case 6:
                    return DataType.UInt32;
                case 7:
                    return DataType.UInt32;
                case 8:
                    return DataType.UInt32;
                case 9:
                    return DataType.Structure;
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
                    return ReceivedSignalStrength;
                case 3:
                    return ChannelId;
                case 4:
                    return LinkStatus;
                case 5:
                    {
                        int cnt = BroadcastFrames.Count;
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Array);
                        //Add count
                        GXCommon.SetObjectCount(cnt, data);
                        if (cnt != 0)
                        {
                            foreach (var it in BroadcastFrames)
                            {
                                data.SetUInt8((byte)DataType.Structure);
                                data.SetUInt8((byte)3); //Count
                                GXCommon.SetData(settings, data, DataType.UInt8, it.ClientId);
                                GXCommon.SetData(settings, data, DataType.UInt32, it.Counter);
                                GXCommon.SetData(settings, data, DataType.DateTime, it.TimeStamp);
                            }
                        }
                        return data.Array();
                    }
                case 6:
                    return Transmissions;
                case 7:
                    return ReceivedFrames;
                case 8:
                    return FailedReceivedFrames;
                case 9:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Structure);
                        //Add count
                        GXCommon.SetObjectCount(2, data);
                        GXCommon.SetData(settings, data, DataType.UInt8, CaptureTime.AttributeId);
                        GXCommon.SetData(settings, data, DataType.DateTime, CaptureTime.TimeStamp ?? new GXDateTime(DateTime.MinValue));
                        return data.Array();
                    }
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
                    ReceivedSignalStrength = Convert.ToByte(e.Value);
                    break;
                case 3:
                    ChannelId = Convert.ToByte(e.Value);
                    break;
                case 4:
                    LinkStatus = (MBusLinkStatus)Convert.ToByte(e.Value);
                    break;
                case 5:
                    BroadcastFrames.Clear();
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
                            //Time stamp should be date-time.
                            GXDateTime timeStamp;
                            if (item[2] is GXDateTime dt)
                            {
                                timeStamp = dt;
                            }
                            else if (item[2] is byte[] ba)
                            {
                                timeStamp = (GXDateTime)GXDLMSClient.ChangeType(ba, DataType.DateTime, settings.UseUtc2NormalTime);
                            }
                            else
                            {
                                timeStamp = null;
                            }
                            BroadcastFrames.Add(new GXBroadcastFrameCounter()
                            {
                                ClientId = (byte)item[0],
                                Counter = (UInt32)item[1],
                                TimeStamp = timeStamp
                            });
                        }
                    }
                    break;
                case 6:
                    Transmissions = Convert.ToUInt32(e.Value);
                    break;
                case 7:
                    ReceivedFrames = Convert.ToUInt32(e.Value);
                    break;
                case 8:
                    FailedReceivedFrames = Convert.ToUInt32(e.Value);
                    break;
                case 9:
                    if (e.Value != null)
                    {
                        List<object> item;
                        if (e.Value is List<object>)
                        {
                            item = (List<object>)e.Value;
                        }
                        else
                        {
                            item = new List<object>((object[])e.Value);
                        }
                        CaptureTime.AttributeId = (byte)item[0];
                        //TimeStamp should be date time.
                        if (item[1] is GXDateTime dt)
                        {
                            CaptureTime.TimeStamp = dt;
                        }
                        else if (item[1] is byte[] ba)
                        {
                            CaptureTime.TimeStamp = (GXDateTime)GXDLMSClient.ChangeType(ba, DataType.DateTime, settings.UseUtc2NormalTime);
                        }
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
            string str;
            ReceivedSignalStrength = (byte)reader.ReadElementContentAsInt("ReceivedSignalStrength");
            ChannelId = (byte)reader.ReadElementContentAsInt("ChannelId");
            LinkStatus = (MBusLinkStatus)reader.ReadElementContentAsInt("LinkStatus");
            BroadcastFrames.Clear();
            if (reader.IsStartElement("BroadcastFrames", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    var item = new GXBroadcastFrameCounter()
                    {
                        ClientId = (byte)reader.ReadElementContentAsInt("ClientId"),
                        Counter = (byte)reader.ReadElementContentAsInt("Counter")
                    };
                    str = reader.ReadElementContentAsString("TimeStamp");
                    if (str == null)
                    {
                        item.TimeStamp = null;
                    }
                    else
                    {
                        item.TimeStamp = new GXDateTime(str, CultureInfo.InvariantCulture);
                    }
                    BroadcastFrames.Add(item);
                }
                reader.ReadEndElement("BroadcastFrames");
            }
            Transmissions = (UInt32)reader.ReadElementContentAsInt("Transmissions");
            ReceivedFrames = (UInt32)reader.ReadElementContentAsInt("ReceivedFrames");
            FailedReceivedFrames = (UInt32)reader.ReadElementContentAsInt("FailedReceivedFrames");
            if (reader.IsStartElement("CaptureTime", true))
            {
                CaptureTime.AttributeId = (byte)reader.ReadElementContentAsInt("AttributeId");
                str = reader.ReadElementContentAsString("TimeStamp");
                if (str == null)
                {
                    CaptureTime.TimeStamp = null;
                }
                else
                {
                    CaptureTime.TimeStamp = new GXDateTime(str, CultureInfo.InvariantCulture);
                }
                reader.ReadEndElement("CaptureTime");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("ReceivedSignalStrength", ReceivedSignalStrength);
            writer.WriteElementString("ChannelId", ChannelId);
            writer.WriteElementString("LinkStatus", (byte)LinkStatus);
            writer.WriteStartElement("BroadcastFrames");
            if (BroadcastFrames != null)
            {
                foreach (var it in BroadcastFrames)
                {
                    writer.WriteStartElement("Item");
                    //Some meters are returning time here, not date-time.
                    writer.WriteElementString("ClientId", it.ClientId);
                    writer.WriteElementString("Counter", it.Counter);
                    writer.WriteElementString("TimeStamp", it.TimeStamp);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteElementString("Transmissions", Transmissions);
            writer.WriteElementString("ReceivedFrames", ReceivedFrames);
            writer.WriteElementString("FailedReceivedFrames", FailedReceivedFrames);
            writer.WriteStartElement("CaptureTime");
            writer.WriteElementString("AttributeId", CaptureTime.AttributeId);
            writer.WriteElementString("TimeStamp", CaptureTime.TimeStamp ?? new GXDateTime(DateTime.MinValue));
            writer.WriteEndElement();
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
