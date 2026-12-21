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
using System.Globalization;
using System.Runtime;

namespace Gurux.DLMS.Objects
{

    /// <summary>
    /// <para>Push setup defines which object values a device sends automatically, where it sends them and how delivery is retried. It supports event-driven reporting without a separate read request for every value.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to send a daily reading or an alarm report to a collection server.</para>
    /// <para>Use <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAutoConnect">Auto connect</see> when the meter must establish a connection for the collection service to perform subsequent reads, rather than only delivering selected values in a push message.</para>
    /// <para><b>Versions</b></para>
    /// <para>Version 0 provides attributes 1-7. Version 1 adds attributes 8-10. Version 2 adds attributes 11-13 and changes attribute 7 to a structured retry-delay configuration.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSPushSetup" />.</para>
    /// <para>COSEM interface class 40.</para>
    /// </remarks>
    public class GXDLMSPushSetup : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>Retains the original notification and retry state until confirmation or expiry.</summary>
        internal sealed class PendingPush
        {

            /// <summary>Long invoke ID including priority and service class.</summary>
            internal uint Id;

            /// <summary>Encoded notification payload reused for retries.</summary>
            internal byte[] Body;

            /// <summary>Original notification timestamp.</summary>
            internal DateTime Date;

            /// <summary>Stopwatch timestamp of the most recent send attempt.</summary>
            internal long Started;

            /// <summary>Number of retries already encoded.</summary>
            internal int Retries;

            /// <summary>Whether the original notification used message protection.</summary>
            internal bool Protected;
        }

        /// <summary>Notification awaiting confirmation, or null when idle.</summary>
        internal PendingPush Pending;

        /// <summary>Whether this push is awaiting an application confirmation.</summary>
        [System.Xml.Serialization.XmlIgnore]
        public bool ConfirmationPending => Pending != null;

        /// <summary>Accept a matching confirmation once, using the local receipt time.</summary>
        /// <param name="reply">Decoded confirmation to validate against the pending invoke ID and protection.</param>
        /// <returns>True if the confirmation matched and cleared the pending notification.</returns>
        public bool HandlePushConfirmation(GXReplyData reply)
        {
            var pending = Pending;
            if (pending == null || reply == null || !reply.IsComplete || reply.Error != 0 ||
                reply.MoreData != RequestTypes.None || reply.Command != Command.DataNotificationConfirm ||
                (reply.InvokeId & 0x40FFFFFF) != (pending.Id & 0x40FFFFFF) ||
                (pending.Protected && reply.CipheredCommand == Command.None))
            {
                return false;
            }
            LastConfirmationDateTime = new GXDateTime(DateTime.Now);
            Pending = null;
            return true;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPushSetup" /> class.
        /// </summary>
        public GXDLMSPushSetup()
        : this("0.7.25.9.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPushSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSPushSetup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPushSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSPushSetup(string ln, ushort sn)
        : base(ObjectType.PushSetup, ln, sn)
        {
            //Default version is zero bacause most of the meters are using it
            //and version 2 sends a different structure.
            Version = 0;
            CommunicationWindow = new List<KeyValuePair<GXDateTime, GXDateTime>>();
            PushObjectList = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
            RepetitionDelay2 = new GXRepetitionDelay();
            ConfirmationParameters = new GXPushConfirmationParameter();
        }

        /// <summary>
        /// Selects the transport service used to deliver push messages to <see cref="Destination" />.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Send destination and method).</para>
        /// </remarks>
        public ServiceType Service
        {
            get;
            set;
        }

        /// <summary>
        /// Specifies the push destination in the address format required by <see cref="Service" />. Supported destinations depend on the meter.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Send destination and method).</para>
        /// </remarks>
        public string Destination
        {
            get;
            set;
        }

        /// <summary>
        /// Selects the message representation used for pushed data.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Send destination and method).</para>
        /// </remarks>
        public MessageType Message
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the objects, attributes and optional element selections included in the push message.</para>
        /// <para>The receiving application needs the capture list to interpret the values. The existing Gurux guidance recommends including the Logical Device Name to identify the sender. A push can include its object-list attribute as self-description, or identify the Push setup instance so the receiver can use a previously known capture list. Including the full list increases the message size.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Object list).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> PushObjectList
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the time windows during which push communication is allowed.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Communication window).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<KeyValuePair<GXDateTime, GXDateTime>> CommunicationWindow
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the maximum initial random delay in seconds, helping spread traffic from many devices.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Randomisation start interval).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 RandomisationStartInterval
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how many retries may follow an unsuccessful attempt.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Number of retries).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte NumberOfRetries
        {
            get;
            set;
        }


        /// <summary>
        /// Sets the delay in seconds between push delivery attempts for versions 0 and 1. Version 2 uses <see cref="RepetitionDelay2" />.
        /// </summary>
        /// <remarks>
        /// Version 2 is using RepetitionDelay2.
        /// <para>COSEM attribute 7 (Repetition delay).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 RepetitionDelay
        {
            get;
            set;
        }

        /// <summary>
        /// Defines the minimum delay, exponential growth factor and maximum delay for successive push delivery attempts in version 2. Versions 0 and 1 use <see cref="RepetitionDelay" />.
        /// </summary>
        /// <remarks>
        /// Version 0 and 1 use RepetitionDelay.
        /// <para>COSEM attribute 7 (Repetition delay).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXRepetitionDelay RepetitionDelay2
        {
            get;
            set;
        }

        /// <summary>
        /// <para>References the communication port used for the push.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Port reference).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSObject PortReference
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Specifies the client service access point used for the push destination.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Push client sap).</para>
        /// </remarks>
        [XmlIgnore()]
        public sbyte PushClientSAP
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the security protection applied to the pushed data.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (Push protection parameters).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXPushProtectionParameters[] PushProtectionParameters
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects the push delivery and confirmation behavior.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 11 (Push operation method).</para>
        /// </remarks>
        [XmlIgnore()]
        public PushOperationMethod PushOperationMethod
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the timing parameters for confirming a push.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 12 (Confirmation parameters).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXPushConfirmationParameter ConfirmationParameters
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Records the date and time of the most recently confirmed push.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 13 (Last confirmation date time).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime LastConfirmationDateTime
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            if (Version == 0)
            {
                return new object[] { LogicalName,
                PushObjectList,
                Service + " " + Destination + " " + Message,
                CommunicationWindow,
                RandomisationStartInterval,
                NumberOfRetries,
                RepetitionDelay};
            }
            if (Version == 1)
            {
                return new object[] { LogicalName,
                PushObjectList,
                Service + " " + Destination + " " + Message,
                CommunicationWindow,
                RandomisationStartInterval,
                NumberOfRetries,
                RepetitionDelay,
                PortReference,
                PushClientSAP,
                PushProtectionParameters,
                PushOperationMethod,
                ConfirmationParameters,
                LastConfirmationDateTime};
            }
            return new object[] { LogicalName,
                PushObjectList,
                Service + " " + Destination + " " + Message,
                CommunicationWindow,
                RandomisationStartInterval,
                NumberOfRetries,
                RepetitionDelay2,
                PortReference,
                PushClientSAP,
                PushProtectionParameters,
                PushOperationMethod,
                ConfirmationParameters,
                LastConfirmationDateTime};
        }

        /// <summary>
        /// Get received objects from push message.
        /// </summary>
        /// <param name="values">Received values.</param>
        /// <returns>Clone of captured COSEM objects.</returns>
        /// <param name="client">The DLMS client providing the session settings and object context.</param>
        public void GetPushValues(
            GXDLMSClient client,
            List<object> values)
        {
            if (values.Count != PushObjectList.Count)
            {
                throw new Exception(Properties.Resources.PushValueCountMismatch);
            }
            int pos = 0;
            List<KeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> objects = new List<KeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
            foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in PushObjectList)
            {
                objects.Add(new KeyValuePair<GXDLMSObject, GXDLMSCaptureObject>(it.Key,
                    new GXDLMSCaptureObject(it.Value.AttributeIndex, it.Value.DataIndex)));
                if (it.Value.AttributeIndex == 0)
                {
                    List<object> tmp = (List<object>)values[pos];
                    for (int index = 1; index <= (it.Key as IGXDLMSBase).GetAttributeCount(); ++index)
                    {
                        client.UpdateValue(it.Key, index, tmp[index - 1]);
                    }
                }
                else
                {
                    client.UpdateValue(it.Key, it.Value.AttributeIndex, values[pos]);
                }
                ++pos;
            }
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                //Only TCP/IP push is allowed at the moment.
                if (Service != ServiceType.Tcp || Message != MessageType.CosemApdu ||
                        PushObjectList.Count == 0)
                {
                    e.Error = ErrorCode.HardwareFault;
                    return null;
                }
                return null;
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <summary>
        /// Builds the request to invoke the activate action.
        /// <para>Trigger push message.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        [Obsolete("Use Push method instead.")]
        public byte[][] Activate(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0);
        }

        /// <summary>
        /// Builds the request to invoke the push action.
        /// <para>Trigger push message.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Push(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0);
        }

        /// <summary>
        /// Reset the push process.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 2, (sbyte)0);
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
            //PushObjectList
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //SendDestinationAndMethod
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //CommunicationWindow
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //RandomisationStartInterval
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //NumberOfRetries
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //RepetitionDelay
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            if (Version > 0)
            {
                //PortReference
                if (all || CanRead(8))
                {
                    attributes.Add(8);
                }
                //PushClientSAP
                if (all || CanRead(9))
                {
                    attributes.Add(9);
                }
                //PushProtectionParameters
                if (all || CanRead(10))
                {
                    attributes.Add(10);
                }
                if (Version > 1)
                {
                    //PushOperationMethod
                    if (all || CanRead(11))
                    {
                        attributes.Add(11);
                    }
                    //ConfirmationParameters
                    if (all || CanRead(12))
                    {
                        attributes.Add(12);
                    }
                    //LastConfirmationDateTime
                    if (all || CanRead(13))
                    {
                        attributes.Add(13);
                    }
                }
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(),
                Properties.Resources.CosemObjectList,
                Properties.Resources.CosemSendDestinationAndMethod,
                Properties.Resources.CosemCommunicationWindow,
                Properties.Resources.CosemRandomisationStartInterval,
                Properties.Resources.CosemNumberOfRetries,
                Properties.Resources.CosemRepetitionDelay,
                Properties.Resources.CosemPortReference,
                Properties.Resources.CosemPushClientSAP,
                Properties.Resources.CosemPushProtectionParameters,
                Properties.Resources.CosemPushOperationMethod,
                Properties.Resources.CosemConfirmationParameters,
                Properties.Resources.CosemLastConfirmationDateTime};
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            if (Version < 2)
            {
                return new string[] { Properties.Resources.CosemPush };
            }
            return new string[] { Properties.Resources.CosemPush, Properties.Resources.ResetLabel };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 3;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            if (Version == 0)
            {
                return 7;
            }
            if (Version == 1)
            {
                return 10;
            }
            return 13;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            if (Version < 2)
            {
                return 1;
            }
            return 2;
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
                return DataType.Array;
            }
            if (index == 3)
            {
                return DataType.Structure;
            }
            if (index == 4)
            {
                return DataType.Array;
            }
            if (index == 5)
            {
                return DataType.UInt16;
            }
            if (index == 6)
            {
                return DataType.UInt8;
            }
            if (index == 7)
            {
                if (Version < 2)
                {
                    return DataType.UInt16;
                }
                return DataType.Structure;
            }
            if (Version > 0)
            {
                //PortReference
                if (index == 8)
                {
                    return DataType.OctetString;
                }
                //PushClientSAP
                if (index == 9)
                {
                    return DataType.Int8;
                }
                //PushProtectionParameters
                if (index == 10)
                {
                    return DataType.Array;
                }
                if (Version > 1)
                {
                    //PushOperationMethod
                    if (index == 11)
                    {
                        return DataType.Enum;
                    }
                    //ConfirmationParameters
                    if (index == 12)
                    {
                        return DataType.Structure;
                    }
                    //LastConfirmationDateTime
                    if (index == 13)
                    {
                        return DataType.DateTime;
                    }
                }
            }
            throw new ArgumentException(Properties.Resources.GetDataTypeFailedInvalidAttributeIndex);
        }

        /// <summary>
        /// Encodes the push capture-object descriptors for the current interface-class version.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <returns>The encoded push-object descriptor array.</returns>
        private object GetPushObjectList(GXDLMSSettings settings)
        {
            GXByteBuffer buff = new GXByteBuffer();
            buff.SetUInt8(DataType.Array);
            GXCommon.SetObjectCount(PushObjectList.Count, buff);
            foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in PushObjectList)
            {
                buff.SetUInt8(DataType.Structure);
                if (Version < 1)
                {
                    buff.SetUInt8(4);
                    GXCommon.SetData(settings, buff, DataType.UInt16, it.Key.ObjectType);
                    GXCommon.SetData(settings, buff, DataType.OctetString, GXCommon.LogicalNameToBytes(it.Key.LogicalName));
                    GXCommon.SetData(settings, buff, DataType.Int8, it.Value.AttributeIndex);
                    GXCommon.SetData(settings, buff, DataType.UInt16, it.Value.DataIndex);
                }
                else
                {
                    buff.SetUInt8((byte)(Version == 1 ? 5 : 6));
                    GXCommon.SetData(settings, buff, DataType.UInt16, it.Key.ObjectType);
                    GXCommon.SetData(settings, buff, DataType.OctetString, GXCommon.LogicalNameToBytes(it.Key.LogicalName));
                    GXCommon.SetData(settings, buff, DataType.Int8, it.Value.AttributeIndex);
                    GXCommon.SetData(settings, buff, DataType.UInt16, it.Value.DataIndex);
                    //restriction_element
                    buff.SetUInt8(DataType.Structure);
                    buff.SetUInt8(2);
                    GXCommon.SetData(settings, buff, DataType.Enum, it.Value.Restriction.Type);
                    switch (it.Value.Restriction.Type)
                    {
                        case RestrictionType.None:
                            GXCommon.SetData(settings, buff, DataType.None, null);
                            break;
                        case RestrictionType.Date:
                            buff.SetUInt8(DataType.Structure);
                            buff.SetUInt8(2);
                            GXCommon.SetData(settings, buff, DataType.OctetString, it.Value.Restriction.From);
                            GXCommon.SetData(settings, buff, DataType.OctetString, it.Value.Restriction.To);
                            break;
                        case RestrictionType.Entry:
                            buff.SetUInt8(DataType.Structure);
                            buff.SetUInt8(2);
                            GXCommon.SetData(settings, buff, Version >= 3 ? DataType.UInt32 : DataType.UInt16, it.Value.Restriction.From);
                            GXCommon.SetData(settings, buff, Version >= 3 ? DataType.UInt32 : DataType.UInt16, it.Value.Restriction.To);
                            break;
                    }
                    if (Version > 1)
                    {
                        if (it.Value.Columns != null)
                        {
                            buff.SetUInt8(DataType.Array);
                            GXCommon.SetObjectCount(it.Value.Columns.Count, buff);
                            foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it2 in it.Value.Columns)
                            {
                                buff.SetUInt8(DataType.Structure);
                                buff.SetUInt8(4);
                                GXCommon.SetData(settings, buff, DataType.UInt16, it2.Key.ObjectType);
                                GXCommon.SetData(settings, buff, DataType.OctetString, GXCommon.LogicalNameToBytes(it2.Key.LogicalName));
                                GXCommon.SetData(settings, buff, DataType.Int8, it2.Value.AttributeIndex);
                                GXCommon.SetData(settings, buff, DataType.UInt16, it2.Value.DataIndex);
                            }
                        }
                        else
                        {
                            buff.SetUInt8(DataType.Array);
                            buff.SetUInt8(0);
                        }
                    }
                }
            }
            return buff.Array();
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            GXByteBuffer buff = new GXByteBuffer();
            object ret;
            switch (e.Index)
            {
                case 1:
                    ret = GXCommon.LogicalNameToBytes(LogicalName);
                    break;
                case 2:
                    ret = GetPushObjectList(settings);
                    break;
                case 3:
                    buff.SetUInt8(DataType.Structure);
                    buff.SetUInt8(3);
                    GXCommon.SetData(settings, buff, DataType.Enum, Service);
                    if (Destination != null)
                    {
                        //LN can be used with HDLC
                        if (Service == ServiceType.Hdlc)
                        {
                            try
                            {
                                byte[] tmp = GXCommon.LogicalNameToBytes(Destination);
                                if (tmp.Length == 6 && tmp[5] == 0xFF)
                                {
                                    GXCommon.SetData(settings, buff, DataType.OctetString, tmp);
                                }
                                else
                                {
                                    GXCommon.SetData(settings, buff, DataType.OctetString, ASCIIEncoding.ASCII.GetBytes(Destination));
                                }
                            }
                            catch (Exception)
                            {
                                GXCommon.SetData(settings, buff, DataType.OctetString, ASCIIEncoding.ASCII.GetBytes(Destination));
                            }
                        }
                        else
                        {
                            GXCommon.SetData(settings, buff, DataType.OctetString, ASCIIEncoding.ASCII.GetBytes(Destination));
                        }
                    }
                    else
                    {
                        GXCommon.SetData(settings, buff, DataType.OctetString, null);
                    }
                    GXCommon.SetData(settings, buff, DataType.Enum, Message);
                    ret = buff.Array();
                    break;
                case 4:
                    buff.SetUInt8(DataType.Array);
                    GXCommon.SetObjectCount(CommunicationWindow.Count, buff);
                    foreach (KeyValuePair<GXDateTime, GXDateTime> it in CommunicationWindow)
                    {
                        buff.SetUInt8(DataType.Structure);
                        buff.SetUInt8(2);
                        GXCommon.SetData(settings, buff, DataType.OctetString, it.Key);
                        GXCommon.SetData(settings, buff, DataType.OctetString, it.Value);
                    }
                    ret = buff.Array();
                    break;
                case 5:
                    ret = RandomisationStartInterval;
                    break;
                case 6:
                    ret = NumberOfRetries;
                    break;
                case 7:
                    if (Version < 2)
                    {
                        ret = RepetitionDelay;
                    }
                    else
                    {
                        buff.SetUInt8(DataType.Structure);
                        GXCommon.SetObjectCount(3, buff);
                        GXCommon.SetData(settings, buff, DataType.UInt16, RepetitionDelay2.Min);
                        GXCommon.SetData(settings, buff, DataType.UInt16, RepetitionDelay2.Exponent);
                        GXCommon.SetData(settings, buff, DataType.UInt16, RepetitionDelay2.Max);
                        ret = buff.Array();
                    }
                    break;
                case 8:
                    if (PortReference != null)
                    {
                        ret = GXCommon.LogicalNameToBytes(PortReference.LogicalName);
                    }
                    else
                    {
                        ret = null;
                    }
                    break;
                case 9:
                    ret = PushClientSAP;
                    break;
                case 10:
                    buff.SetUInt8(DataType.Array);
                    GXCommon.SetObjectCount((PushProtectionParameters ?? new GXPushProtectionParameters[0]).Length, buff);
                    foreach (GXPushProtectionParameters it in PushProtectionParameters ?? new GXPushProtectionParameters[0])
                    {
                        buff.SetUInt8(DataType.Structure);
                        buff.SetUInt8(2);
                        GXCommon.SetData(settings, buff, DataType.Enum, it.ProtectionType);
                        buff.SetUInt8(DataType.Structure);
                        buff.SetUInt8(5);
                        GXCommon.SetData(settings, buff, DataType.OctetString, it.TransactionId);
                        GXCommon.SetData(settings, buff, DataType.OctetString, it.OriginatorSystemTitle);
                        GXCommon.SetData(settings, buff, DataType.OctetString, it.RecipientSystemTitle);
                        GXCommon.SetData(settings, buff, DataType.OctetString, it.OtherInformation);
                        buff.SetUInt8(DataType.Structure);
                        buff.SetUInt8(2);
                        GXCommon.SetData(settings, buff, DataType.Enum, it.KeyInfo.DataProtectionKeyType);
                        if (it.KeyInfo.DataProtectionKeyType == DataProtectionKeyType.Identified)
                        {
                            // Identified key options are the enum CHOICE itself.
                            GXCommon.SetData(settings, buff, DataType.Enum, it.KeyInfo.IdentifiedKey.KeyType);
                        }
                        else if (it.KeyInfo.DataProtectionKeyType == DataProtectionKeyType.Wrapped)
                        {
                            buff.SetUInt8(DataType.Structure);
                            buff.SetUInt8(2);
                            GXCommon.SetData(settings, buff, DataType.Enum, it.KeyInfo.WrappedKey.KeyType);
                            GXCommon.SetData(settings, buff, DataType.OctetString, it.KeyInfo.WrappedKey.Key);
                        }
                        else if (it.KeyInfo.DataProtectionKeyType == DataProtectionKeyType.Agreed)
                        {
                            buff.SetUInt8(DataType.Structure);
                            buff.SetUInt8(2);
                            GXCommon.SetData(settings, buff, DataType.OctetString, it.KeyInfo.AgreedKey.Parameters);
                            GXCommon.SetData(settings, buff, DataType.OctetString, it.KeyInfo.AgreedKey.Data);
                        }
                    }
                    ret = buff.Array();
                    break;
                case 11:
                    ret = PushOperationMethod;
                    break;
                case 12:
                    buff.SetUInt8(DataType.Structure);
                    GXCommon.SetObjectCount(2, buff);
                    GXCommon.SetData(settings, buff, DataType.DateTime, ConfirmationParameters.StartDate ?? new GXDateTime(DateTime.MinValue));
                    GXCommon.SetData(settings, buff, DataType.UInt32, ConfirmationParameters.Interval);
                    ret = buff.Array();
                    break;
                case 13:
                    ret = LastConfirmationDateTime ?? new GXDateTime(DateTime.MinValue);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    ret = null;
                    break;
            }
            return ret;
        }

        /// <summary>
        /// Deserializes attribute 2 and updates PushObjectList.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <param name="e">The attribute-access arguments, including the value and block-transfer state.</param>
        private void SetPushObject(GXDLMSSettings settings, ValueEventArgs e)
        {
            PushObjectList.Clear();
            List<object> it;
            if (e.Value != null)
            {
                foreach (object t in (IEnumerable<object>)e.Value)
                {
                    if (t is List<object>)
                    {
                        it = (List<object>)t;
                    }
                    else
                    {
                        it = new List<object>((object[])t);
                    }
                    ObjectType type = (ObjectType)Convert.ToUInt16(it[0]);
                    string ln = GXCommon.ToLogicalName(it[1]);
                    GXDLMSObject obj = settings.Objects.FindByLN(type, ln);
                    if (obj == null)
                    {
                        obj = GXDLMSClient.CreateObject(type);
                        obj.LogicalName = ln;
                    }
                    GXDLMSCaptureObject co = new GXDLMSCaptureObject(Convert.ToInt32(it[2]), Convert.ToInt32(it[3]));
                    PushObjectList.Add(new GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>(obj, co));
                    if (Version >= 1)
                    {
                        GXStructure restriction = (GXStructure)it[4];
                        co.Restriction.Type = (RestrictionType)Convert.ToInt32(restriction[0]);
                        switch (co.Restriction.Type)
                        {
                            case RestrictionType.None:
                                break;
                            case RestrictionType.Date:
                            case RestrictionType.Entry:
                                var bounds = (IList<object>)restriction[1];
                                co.Restriction.From = bounds[0];
                                co.Restriction.To = bounds[1];
                                break;
                            default:
                                throw new ArgumentOutOfRangeException(Properties.Resources.InvalidRestrictionType);
                        }
                    }
                    if (Version >= 2)
                    {
                        foreach (GXStructure c in (GXArray)it[5])
                        {
                            type = (ObjectType)Convert.ToUInt16(c[0]);
                            ln = GXCommon.ToLogicalName(c[1]);
                            obj = settings.Objects.FindByLN(type, ln);
                            if (obj == null)
                            {
                                obj = GXDLMSClient.CreateObject(type);
                                obj.LogicalName = ln;
                            }
                            co.Columns.Add(new GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>(obj,
                                new GXDLMSCaptureObject(Convert.ToInt32(c[2]), Convert.ToInt32(c[3]))));
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Updates push protection settings from the decoded attribute value.
        /// </summary>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void GetPushProtectionParameters(ValueEventArgs e)
        {
            List<GXPushProtectionParameters> list = new List<GXPushProtectionParameters>();
            if (e.Value != null)
            {
                foreach (GXStructure it in (GXArray)e.Value)
                {
                    GXPushProtectionParameters p = new GXPushProtectionParameters();
                    p.ProtectionType = (ProtectionType)Convert.ToInt32(it[0]);
                    GXStructure options = (GXStructure)it[1];
                    p.TransactionId = (byte[])options[0];
                    p.OriginatorSystemTitle = (byte[])options[1];
                    p.RecipientSystemTitle = (byte[])options[2];
                    p.OtherInformation = (byte[])options[3];
                    GXStructure keyInfo = (GXStructure)options[4];
                    p.KeyInfo.DataProtectionKeyType = (DataProtectionKeyType)Convert.ToInt32(keyInfo[0]);
                    GXStructure data = keyInfo[1] as GXStructure;
                    if (p.KeyInfo.DataProtectionKeyType == DataProtectionKeyType.Identified)
                    {
                        if (data != null && data.Count != 1)
                        {
                            throw new ArgumentException(Properties.Resources.InvalidIdentifiedKeyOptions);
                        }
                        p.KeyInfo.IdentifiedKey.KeyType = (DataProtectionIdentifiedKeyType)Convert.ToInt32(data == null ? keyInfo[1] : data[0]);
                    }
                    else if (p.KeyInfo.DataProtectionKeyType == DataProtectionKeyType.Wrapped)
                    {
                        p.KeyInfo.WrappedKey.KeyType = (DataProtectionWrappedKeyType)Convert.ToInt32(data[0]);
                        p.KeyInfo.WrappedKey.Key = (byte[])data[1];
                    }
                    else if (p.KeyInfo.DataProtectionKeyType == DataProtectionKeyType.Agreed)
                    {
                        p.KeyInfo.AgreedKey.Parameters = (byte[])data[0];
                        p.KeyInfo.AgreedKey.Data = (byte[])data[1];
                    }
                    list.Add(p);
                }
            }
            PushProtectionParameters = list.ToArray();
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
                    SetPushObject(settings, e);
                    break;
                case 3:
                    {
                        List<object> tmp = null;
                        if (e.Value is List<object>)
                        {
                            tmp = (List<object>)e.Value;
                        }
                        else
                        {
                            tmp = new List<object>((object[])e.Value);
                        }
                        if (tmp != null)
                        {
                            Service = (ServiceType)Convert.ToInt32(tmp[0]);
                            //LN can be used with HDLC
                            if (Service == ServiceType.Hdlc && ((byte[])tmp[1]).Length == 6 && ((byte[])tmp[1])[5] == 0xFF)
                            {
                                Destination = GXCommon.ToLogicalName((byte[])tmp[1]);
                            }
                            else
                            {
                                object str = GXDLMSClient.ChangeType((byte[])tmp[1], DataType.String, settings.UseUtc2NormalTime);
                                if (str is string)
                                {
                                    Destination = (string)str;
                                }
                                else
                                {
                                    Destination = GXCommon.ToHex((byte[])tmp[1], true);
                                }
                            }
                            Message = (MessageType)Convert.ToInt32(tmp[2]);
                        }

                        break;
                    }

                case 4:
                    {
                        CommunicationWindow.Clear();
                        if (e.Value is List<object>)
                        {
                            foreach (List<object> it in e.Value as List<object>)
                            {
                                GXDateTime start = GXDLMSClient.ChangeType((byte[])it[0], DataType.DateTime, settings.UseUtc2NormalTime) as GXDateTime;
                                GXDateTime end = GXDLMSClient.ChangeType((byte[])it[1], DataType.DateTime, settings.UseUtc2NormalTime) as GXDateTime;
                                CommunicationWindow.Add(new KeyValuePair<GXDateTime, GXDateTime>(start, end));
                            }
                        }

                        break;
                    }

                case 5:
                    RandomisationStartInterval = (ushort)e.Value;
                    break;
                case 6:
                    NumberOfRetries = (byte)e.Value;
                    break;
                case 7:
                    {
                        if (Version < 2)
                        {
                            RepetitionDelay = (ushort)e.Value;
                        }
                        else
                        {
                            if (e.Value is GXStructure s)
                            {
                                RepetitionDelay2.Min = (ushort)s[0];
                                RepetitionDelay2.Exponent = (ushort)s[1];
                                RepetitionDelay2.Max = (ushort)s[2];
                            }
                        }

                        break;
                    }

                default:
                    if (Version > 0 && e.Index == 8)
                    {
                        PortReference = null;
                        if (e.Value is byte[] bv)
                        {
                            string ln = GXCommon.ToLogicalName(bv);
                            if (ln != "0.0.0.0.0.0")
                            {
                                PortReference = settings.Objects.FindByLN(ObjectType.None, ln);
                            }
                        }
                    }
                    else if (Version > 0 && e.Index == 9)
                    {
                        PushClientSAP = (sbyte)e.Value;
                    }
                    else if (Version > 0 && e.Index == 10)
                    {
                        GetPushProtectionParameters(e);
                    }
                    else if (Version > 1 && e.Index == 11)
                    {
                        PushOperationMethod = (PushOperationMethod)Convert.ToInt32(e.Value);
                    }
                    else if (Version > 1 && e.Index == 12)
                    {
                        if (e.Value is GXStructure s)
                        {
                            ConfirmationParameters.StartDate = (GXDateTime)s[0];
                            ConfirmationParameters.Interval = Convert.ToUInt32(s[1]);
                        }
                        else
                        {
                            e.Error = ErrorCode.ReadWriteDenied;
                        }
                    }
                    else if (Version > 1 && e.Index == 13)
                    {
                        LastConfirmationDateTime = (GXDateTime)e.Value;
                    }
                    else
                    {
                        e.Error = ErrorCode.ReadWriteDenied;
                    }

                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            PushObjectList.Clear();
            if (reader.IsStartElement("ObjectList", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("ObjectType");
                    string ln = reader.ReadElementContentAsString("LN");
                    int ai = reader.ReadElementContentAsInt("AI");
                    int di = reader.ReadElementContentAsInt("DI");
                    reader.ReadEndElement("Item");
                    GXDLMSCaptureObject co = new GXDLMSCaptureObject(ai, di);
                    GXDLMSObject obj = reader.Objects.FindByLN(ot, ln);
                    if (obj == null)
                    {
                        obj = GXDLMSClient.CreateObject(ot);
                        obj.LogicalName = ln;
                    }
                    PushObjectList.Add(new GXKeyValuePair<Objects.GXDLMSObject, Objects.GXDLMSCaptureObject>(obj, co));
                }
                reader.ReadEndElement("ObjectList");
            }

            Service = (ServiceType)reader.ReadElementContentAsInt("Service");
            Destination = reader.ReadElementContentAsString("Destination");
            Message = (MessageType)reader.ReadElementContentAsInt("Message");
            CommunicationWindow.Clear();
            if (reader.IsStartElement("CommunicationWindow", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDateTime start = new GXDateTime(reader.ReadElementContentAsString("Start"), CultureInfo.InvariantCulture);
                    GXDateTime end = new GXDateTime(reader.ReadElementContentAsString("End"), CultureInfo.InvariantCulture);
                    CommunicationWindow.Add(new KeyValuePair<DLMS.GXDateTime, DLMS.GXDateTime>(start, end));
                }
                reader.ReadEndElement("CommunicationWindow");
            }
            RandomisationStartInterval = (ushort)reader.ReadElementContentAsInt("RandomisationStartInterval");
            NumberOfRetries = (byte)reader.ReadElementContentAsInt("NumberOfRetries");
            if (Version < 2)
            {
                RepetitionDelay = (ushort)reader.ReadElementContentAsInt("RepetitionDelay");
            }
            else
            {
                if (reader.IsStartElement("RepetitionDelay", true))
                {
                    RepetitionDelay2.Min = (ushort)reader.ReadElementContentAsInt("Min");
                    RepetitionDelay2.Exponent = (ushort)reader.ReadElementContentAsInt("Exponent");
                    RepetitionDelay2.Max = (ushort)reader.ReadElementContentAsInt("Max");
                }
                reader.ReadEndElement("RepetitionDelay");
            }
            if (Version > 0)
            {
                PortReference = null;
                string ln = reader.ReadElementContentAsString("PortReference")?.Trim();
                if (!string.IsNullOrEmpty(ln) && ln != "0.0.0.0.0.0")
                {
                    PortReference = reader.Objects.FindByLN(ObjectType.None, ln);
                    if (PortReference == null)
                    {
                        PortReference = GXDLMSClient.CreateObject(ObjectType.IecHdlcSetup);
                        PortReference.LogicalName = ln;
                    }
                }
                PushClientSAP = (sbyte)reader.ReadElementContentAsInt("PushClientSAP");
                if (reader.IsStartElement("PushProtectionParameters", true))
                {
                    List<GXPushProtectionParameters> list = new List<GXPushProtectionParameters>();
                    while (reader.IsStartElement("Item", true))
                    {
                        GXPushProtectionParameters it = new GXPushProtectionParameters();
                        it.ProtectionType = (ProtectionType)reader.ReadElementContentAsInt("ProtectionType");
                        it.TransactionId = GXCommon.HexToBytes(reader.ReadElementContentAsString("TransactionId"));
                        it.OriginatorSystemTitle = GXCommon.HexToBytes(reader.ReadElementContentAsString("OriginatorSystemTitle"));
                        it.RecipientSystemTitle = GXCommon.HexToBytes(reader.ReadElementContentAsString("RecipientSystemTitle"));
                        it.OtherInformation = GXCommon.HexToBytes(reader.ReadElementContentAsString("OtherInformation"));
                        it.KeyInfo.DataProtectionKeyType = (DataProtectionKeyType)reader.ReadElementContentAsInt("DataProtectionKeyType");
                        it.KeyInfo.IdentifiedKey.KeyType = (DataProtectionIdentifiedKeyType)reader.ReadElementContentAsInt("IdentifiedKey");
                        it.KeyInfo.WrappedKey.KeyType = (DataProtectionWrappedKeyType)reader.ReadElementContentAsInt("WrappedKeyType");
                        it.KeyInfo.WrappedKey.Key = GXCommon.HexToBytes(reader.ReadElementContentAsString("WrappedKey"));
                        it.KeyInfo.AgreedKey.Parameters = GXCommon.HexToBytes(reader.ReadElementContentAsString("WrappedKeyParameters"));
                        it.KeyInfo.AgreedKey.Data = GXCommon.HexToBytes(reader.ReadElementContentAsString("AgreedKeyData"));
                        list.Add(it);
                    }
                    reader.ReadEndElement("PushProtectionParameters");
                    PushProtectionParameters = list.ToArray();
                }
                if (Version > 1)
                {
                    PushOperationMethod = (PushOperationMethod)reader.ReadElementContentAsInt("PushOperationMethod");
                    ConfirmationParameters.StartDate = reader.ReadElementContentAsDateTime("ConfirmationParametersStartDate");
                    ConfirmationParameters.Interval = (UInt32)reader.ReadElementContentAsInt("ConfirmationParametersInterval");
                    LastConfirmationDateTime = reader.ReadElementContentAsDateTime("LastConfirmationDateTime");
                }
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            if (PushObjectList != null)
            {
                writer.WriteStartElement("ObjectList");
                foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in PushObjectList)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("ObjectType", (int)it.Key.ObjectType);
                    writer.WriteElementString("LN", it.Key.LogicalName);
                    writer.WriteElementString("AI", it.Value.AttributeIndex);
                    writer.WriteElementString("DI", it.Value.DataIndex);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
            writer.WriteElementString("Service", (int)Service);
            writer.WriteElementString("Destination", Destination);
            writer.WriteElementString("Message", (int)Message);
            if (CommunicationWindow != null)
            {
                writer.WriteStartElement("CommunicationWindow");
                foreach (KeyValuePair<GXDateTime, GXDateTime> it in CommunicationWindow)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Start", it.Key);
                    writer.WriteElementString("End", it.Value);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
            writer.WriteElementString("RandomisationStartInterval", RandomisationStartInterval);
            writer.WriteElementString("NumberOfRetries", NumberOfRetries);
            if (Version < 2)
            {
                writer.WriteElementString("RepetitionDelay", RepetitionDelay);
            }
            else
            {
                writer.WriteStartElement("RepetitionDelay");
                writer.WriteElementString("Min", RepetitionDelay2.Min);
                writer.WriteElementString("Exponent", RepetitionDelay2.Exponent);
                writer.WriteElementString("Max", RepetitionDelay2.Max);
                writer.WriteEndElement();
            }
            if (Version > 0)
            {
                if (PortReference != null)
                {
                    writer.WriteElementString("PortReference", PortReference.LogicalName);
                }
                writer.WriteElementString("PushClientSAP", PushClientSAP);
                if (PushProtectionParameters != null)
                {
                    writer.WriteStartElement("PushProtectionParameters");
                    foreach (var it in PushProtectionParameters)
                    {
                        writer.WriteStartElement("Item");
                        writer.WriteElementString("ProtectionType", (byte)it.ProtectionType);
                        writer.WriteElementString("TransactionId", GXCommon.ToHex(it.TransactionId, false));
                        writer.WriteElementString("OriginatorSystemTitle", GXCommon.ToHex(it.OriginatorSystemTitle, false));
                        writer.WriteElementString("RecipientSystemTitle", GXCommon.ToHex(it.RecipientSystemTitle, false));
                        writer.WriteElementString("OtherInformation", GXCommon.ToHex(it.OtherInformation, false));
                        writer.WriteElementString("DataProtectionKeyType", (int)it.KeyInfo.DataProtectionKeyType);
                        writer.WriteElementString("IdentifiedKey", (int)it.KeyInfo.IdentifiedKey.KeyType);
                        writer.WriteElementString("WrappedKeyType", (int)it.KeyInfo.WrappedKey.KeyType);
                        writer.WriteElementString("WrappedKey", GXCommon.ToHex(it.KeyInfo.WrappedKey.Key, false));
                        writer.WriteElementString("WrappedKeyParameters", GXCommon.ToHex(it.KeyInfo.AgreedKey.Parameters, false));
                        writer.WriteElementString("AgreedKeyData", GXCommon.ToHex(it.KeyInfo.AgreedKey.Data, false));
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();
                }
                if (Version > 1)
                {
                    writer.WriteElementString("PushOperationMethod", (int)PushOperationMethod);
                    writer.WriteElementString("ConfirmationParametersStartDate", ConfirmationParameters.StartDate ?? new GXDateTime(DateTime.MinValue));
                    writer.WriteElementString("ConfirmationParametersInterval", ConfirmationParameters.Interval);
                    writer.WriteElementString("LastConfirmationDateTime", LastConfirmationDateTime);
                }
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
            //Update port reference.
            if (PortReference != null)
            {
                GXDLMSObject target = (GXDLMSObject)reader.Objects.FindByLN(ObjectType.None,
                    PortReference.LogicalName);
                if (target != null && target != PortReference)
                {
                    PortReference = target;
                }
                //Upload object list after load.
                if (PushObjectList != null && PushObjectList.Count != 0)
                {
                    List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> objects = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
                    foreach (var it in PushObjectList)
                    {
                        var obj = it.Key;
                        target = reader.Objects.FindByLN(obj.ObjectType, obj.LogicalName);
                        if (target != null && target != obj)
                        {
                            obj = target;
                        }
                        objects.Add(new GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>(obj, it.Value));
                    }
                    PushObjectList.Clear();
                    PushObjectList.AddRange(objects);
                }
            }
        }
        #endregion
    }
}

