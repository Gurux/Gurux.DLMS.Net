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
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Enums;
using System.Globalization;
using System.Text;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object controls how a meter answers incoming modem calls. It can share a telephone line by limiting answering times, accepted calls and ring counts.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to let a meter answer during a nightly reading window while leaving a shared line available during the day.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability depends on the object version reported by the meter (version 0: attributes 1-6; version 1: attributes 1-6; version 2: attributes 1-7). Use the version-specific descriptions above when an attribute's meaning or representation differs.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAutoAnswer" />.</para>
    /// <para>COSEM interface class 28.</para>
    /// </remarks>
    public class GXDLMSAutoAnswer : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAutoAnswer" /> class.
        /// </summary>
        public GXDLMSAutoAnswer()
        : this("0.0.2.2.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAutoAnswer" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSAutoAnswer(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAutoAnswer" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSAutoAnswer(string ln, ushort sn)
        : base(ObjectType.AutoAnswer, ln, sn)
        {
            Version = 2;
            ListeningWindow = new List<KeyValuePair<GXDateTime, GXDateTime>>();
            AllowedCallers = new List<KeyValuePair<string, CallType>>();
        }

        /// <summary>
        /// <para>Selects how incoming calls are handled, including dedicated or shared line operation and limits based on calls or successful sessions.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Mode).</para>
        /// </remarks>
        [XmlIgnore()]
        public AutoAnswerMode Mode
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the start and end times of periods in which the meter can answer. Date patterns can make the periods repeat.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Listening window).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<KeyValuePair<GXDateTime, GXDateTime>> ListeningWindow
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows whether answering is active, inactive or locked for the current window. The next listening window can enable answering again.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Status).</para>
        /// </remarks>
        [XmlIgnore()]
        public AutoAnswerStatus Status
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the call limit used by shared line modes. Zero means there is no limit.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Number of calls).</para>
        /// </remarks>
        [XmlIgnore()]
        public int NumberOfCalls
        {
            get;
            set;
        }

        /// <summary>
        /// Sets the number of rings before answering a call received within a listening window.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Number of rings).</para>
        /// </remarks>
        [XmlIgnore()]
        public int NumberOfRingsInListeningWindow
        {
            get;
            set;
        }

        /// <summary>
        /// Sets the number of rings before answering a call received outside the listening windows.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Number of rings).</para>
        /// </remarks>
        [XmlIgnore()]
        public int NumberOfRingsOutListeningWindow
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists caller numbers accepted for normal calls or wake-up requests. Caller identification support is required.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Allowed callers).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<KeyValuePair<string, CallType>> AllowedCallers
        {
            get;
            set;
        }



        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Mode, ListeningWindow.ToArray(), Status,
                              NumberOfCalls, NumberOfRingsInListeningWindow + "/" + NumberOfRingsOutListeningWindow,
                              AllowedCallers};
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
            //Mode is static and read only once.
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            //ListeningWindow is static and read only once.
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //Status is not static.
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }

            //NumberOfCalls is static and read only once.
            if (all || !base.IsRead(5))
            {
                attributes.Add(5);
            }
            //NumberOfRingsInListeningWindow is static and read only once.
            if (all || !base.IsRead(6))
            {
                attributes.Add(6);
            }
            if (Version > 1)
            {
                //Allowed callers.
                if (all || !base.IsRead(7))
                {
                    attributes.Add(7);
                }
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            if (Version > 1)
            {
                return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             "Mode",
                             "Listening Window",
                             "Status",
                             "Number Of Calls",
                             "Number Of Rings In Listening Window",
                             "Allowed callers"};
            }
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             "Mode",
                             "Listening Window",
                             "Status",
                             "Number Of Calls",
                             "Number Of Rings In Listening Window"};
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 2;
        }


        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            if (Version > 1)
            {
                return 7;
            }
            return 6;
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
                return DataType.Enum;
            }
            if (index == 5)
            {
                return DataType.UInt8;
            }
            if (index == 6)
            {
                return DataType.Array;
            }
            if (Version > 1)
            {
                if (index == 7)
                {
                    return DataType.Array;
                }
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
                return (byte)Mode;
            }
            if (e.Index == 3)
            {
                int cnt = ListeningWindow.Count;
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                //Add count
                GXCommon.SetObjectCount(cnt, data);
                if (cnt != 0)
                {
                    foreach (var it in ListeningWindow)
                    {
                        data.SetUInt8((byte)DataType.Structure);
                        data.SetUInt8((byte)2); //Count
                        GXCommon.SetData(settings, data, DataType.OctetString, it.Key); //start_time
                        GXCommon.SetData(settings, data, DataType.OctetString, it.Value); //end_time
                    }
                }
                return data.Array();
            }
            if (e.Index == 4)
            {
                return Status;
            }
            if (e.Index == 5)
            {
                return NumberOfCalls;
            }
            if (e.Index == 6)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                //Add count
                GXCommon.SetObjectCount(2, data);
                GXCommon.SetData(settings, data, DataType.UInt8, NumberOfRingsInListeningWindow);
                GXCommon.SetData(settings, data, DataType.UInt8, NumberOfRingsOutListeningWindow);
                return data.Array();
            }
            if (e.Index == 7)
            {
                int cnt = AllowedCallers.Count;
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                //Add count
                GXCommon.SetObjectCount(cnt, data);
                if (cnt != 0)
                {
                    foreach (var it in AllowedCallers)
                    {
                        data.SetUInt8((byte)DataType.Structure);
                        data.SetUInt8((byte)2); //Count
                        //Caller_id.
                        GXCommon.SetData(settings, data, DataType.OctetString, ASCIIEncoding.ASCII.GetBytes(it.Key));
                        //Call type.
                        GXCommon.SetData(settings, data, DataType.Enum, it.Value);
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
                Mode = (AutoAnswerMode)Convert.ToInt32(e.Value);
            }
            else if (e.Index == 3)
            {
                ListeningWindow.Clear();
                if (e.Value != null)
                {
                    foreach (object tmp in (IEnumerable<object>)e.Value)
                    {
                        List<object> item;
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
                        ListeningWindow.Add(new KeyValuePair<GXDateTime, GXDateTime>(start, end));
                    }
                }
            }
            else if (e.Index == 4)
            {
                Status = (AutoAnswerStatus)Convert.ToInt32(e.Value);
            }
            else if (e.Index == 5)
            {
                NumberOfCalls = Convert.ToInt32(e.Value);
            }
            else if (e.Index == 6)
            {
                NumberOfRingsInListeningWindow = NumberOfRingsOutListeningWindow = 0;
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
                    NumberOfRingsInListeningWindow = Convert.ToInt32(arr[0]);
                    NumberOfRingsOutListeningWindow = Convert.ToInt32(arr[1]);
                }
            }
            else if (e.Index == 7)
            {
                AllowedCallers.Clear();
                if (e.Value != null)
                {
                    foreach (object tmp in (IEnumerable<object>)e.Value)
                    {
                        List<object> item;
                        if (tmp is List<object>)
                        {
                            item = (List<object>)tmp;
                        }
                        else
                        {
                            item = new List<object>((object[])tmp);
                        }
                        string callerId = ASCIIEncoding.ASCII.GetString((byte[])item[0]);
                        CallType callType = (CallType)Convert.ToInt32(item[1]);
                        AllowedCallers.Add(new KeyValuePair<string, CallType>(callerId, callType));
                    }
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
            Mode = (AutoAnswerMode)reader.ReadElementContentAsInt("Mode");
            ListeningWindow.Clear();
            if (reader.IsStartElement("ListeningWindow", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDateTime start = new GXDateTime(reader.ReadElementContentAsString("Start"), CultureInfo.InvariantCulture);
                    GXDateTime end = new GXDateTime(reader.ReadElementContentAsString("End"), CultureInfo.InvariantCulture);
                    ListeningWindow.Add(new KeyValuePair<DLMS.GXDateTime, DLMS.GXDateTime>(start, end));
                }
                reader.ReadEndElement("ListeningWindow");
            }
            Status = (AutoAnswerStatus)reader.ReadElementContentAsInt("Status");
            NumberOfCalls = reader.ReadElementContentAsInt("NumberOfCalls");
            NumberOfRingsInListeningWindow = reader.ReadElementContentAsInt("NumberOfRingsInListeningWindow");
            NumberOfRingsOutListeningWindow = reader.ReadElementContentAsInt("NumberOfRingsOutListeningWindow");
            if (reader.IsStartElement("AllowedCallers", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    string callerId = reader.ReadElementContentAsString("Id");
                    CallType callType = (CallType)reader.ReadElementContentAsInt("Type");
                    AllowedCallers.Add(new KeyValuePair<string, CallType>(callerId, callType));
                }
                reader.ReadEndElement("AllowedCallers");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Mode", (int)Mode);
            if (ListeningWindow != null)
            {
                writer.WriteStartElement("ListeningWindow");
                foreach (KeyValuePair<GXDateTime, GXDateTime> it in ListeningWindow)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Start", it.Key);
                    writer.WriteElementString("End", it.Value);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
            writer.WriteElementString("Status", (int)Status);
            writer.WriteElementString("NumberOfCalls", NumberOfCalls);
            writer.WriteElementString("NumberOfRingsInListeningWindow", NumberOfRingsInListeningWindow);
            writer.WriteElementString("NumberOfRingsOutListeningWindow", NumberOfRingsOutListeningWindow);
            if (AllowedCallers != null)
            {
                writer.WriteStartElement("AllowedCallers");
                foreach (KeyValuePair<string, CallType> it in AllowedCallers)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Id", it.Key);
                    writer.WriteElementString("Type", (int)it.Value);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
