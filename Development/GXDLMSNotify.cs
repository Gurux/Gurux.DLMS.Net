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

using Gurux.DLMS.Enums;
using System.Collections.Generic;
using Gurux.DLMS.Objects;
using System;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Secure;
using System.ComponentModel;

namespace Gurux.DLMS
{

    /// <summary>
    /// Builds DLMS notification and push messages for delivery to clients.
    /// </summary>
    public class GXDLMSNotify
    {

        /// <summary>
        /// DLMS settings.
        /// </summary>
        protected GXDLMSSettings Settings;

        /// <summary>Builds a confirmed push or retries the pending payload with its original invoke ID.</summary>
        /// <param name="settings">Session used to encode the notification.</param>
        /// <param name="push">Push setup storing the pending state.</param>
        /// <param name="date">Meter timestamp for a new notification.</param>
        /// <param name="body">Encoded payload, or null to retry.</param>
        /// <param name="timeout">Confirmation timeout in seconds.</param>
        /// <returns>Transport frames, or an empty array if no retry is due.</returns>
        /// <exception cref="InvalidOperationException">Logical name referencing is disabled, another push is pending, or protection changed before a retry.</exception>
        internal static byte[][] SendConfirmed(GXDLMSSettings settings, GXDLMSPushSetup push,
            DateTime date, byte[] body, uint timeout = 0)
        {
            if (!settings.UseLogicalNameReferencing)
            {
                throw new InvalidOperationException(Properties.Resources.ConfirmedPushRequiresLogicalNameReferencing);
            }
            var pending = push.Pending;
            long now = System.Diagnostics.Stopwatch.GetTimestamp();
            if (body != null)
            {
                if (pending != null)
                {
                    throw new InvalidOperationException(Properties.Resources.PushConfirmationPending);
                }
                pending = new GXDLMSPushSetup.PendingPush
                {
                    Id = 0x40000000u | ((uint)settings.longInvokeID & 0xFFFFFF) |
                        (settings.Priority == Priority.High ? 0x80000000u : 0),
                    Body = body, Date = date, Protected = settings.IsCiphered(false)
                };
            }
            else
            {
                if (pending == null)
                {
                    return new byte[0][];
                }
                double elapsed = (now - pending.Started) / (double)System.Diagnostics.Stopwatch.Frequency;
                if (elapsed < timeout)
                {
                    return new byte[0][];
                }
                if (pending.Retries >= push.NumberOfRetries)
                {
                    push.Pending = null;
                    return new byte[0][];
                }
                var d = push.RepetitionDelay2;
                double delay = Math.Ceiling(Math.Min(d.Max, d.Min * Math.Pow(d.Exponent / 100.0, pending.Retries)));
                if (elapsed < timeout + delay)
                {
                    return new byte[0][];
                }
                if (pending.Protected != settings.IsCiphered(false))
                {
                    throw new InvalidOperationException(Properties.Resources.PushProtectionChanged);
                }
            }
            var p = new GXDLMSLNParameters(settings, pending.Id, Command.DataNotification, 0,
                null, new GXByteBuffer(pending.Body), 0xff, Command.None);
            p.time = pending.Date;
            p.time.Skip |= DateTimeSkips.Ms;
            var frames = GXDLMS.GetLnMessages(p);
            if (body == null)
            {
                ++pending.Retries;
            }
            else
            {
                settings.longInvokeID = (settings.longInvokeID + 1) & 0xFFFFFF;
            }
            pending.Started = now;
            push.Pending = pending;
            return frames;
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSNotify" /> class with the specified configuration.
        /// </summary>
        /// <param name="useLogicalNameReferencing">True to use logical-name referencing; false to use short-name referencing.</param>
        /// <param name="clientAddress">The destination client address.</param>
        /// <param name="serverAddress">The source server address.</param>
        /// <param name="interfaceType">The transport framing used for generated messages.</param>
        public GXDLMSNotify(bool useLogicalNameReferencing,
            int clientAddress, int serverAddress, InterfaceType interfaceType)
        {
            Settings = new GXDLMSSettings(true, interfaceType);
            Settings.CryptoNotifier = new GXCryptoNotifier();
            Settings.UseLogicalNameReferencing = useLogicalNameReferencing;
            Settings.ServerAddress = serverAddress;
            Settings.ClientAddress = clientAddress;
        }

        /// <summary>
        /// Gets or sets the negotiated service capabilities used to generate notifications.
        /// </summary>
        public Conformance Conformance
        {
            get
            {
                return Settings.NegotiatedConformance;
            }
            set
            {
                Settings.NegotiatedConformance = value;
            }
        }

        /// <summary>
        /// Gets or sets an optional converter that is reused when OBIS code information is resolved.
        /// </summary>
        /// <remarks>
        /// Creating a converter is expensive because it loads all standard OBIS codes.
        /// Keep one converter per <see cref="Enums.Standard"/> in the application and assign it here to avoid that.
        /// The standard of the given converter is used. If null, a new converter is created when needed.
        /// </remarks>
        public GXDLMSConverter Converter
        {
            get
            {
                return Settings.Converter;
            }
            set
            {
                Settings.Converter = value;
            }
        }

        /// <summary>
        /// Gets or sets the priority encoded in notification and report messages.
        /// </summary>
        public Priority Priority
        {
            get
            {
                return Settings.Priority;
            }
            set
            {
                Settings.Priority = value;
            }
        }

        /// <summary>
        /// Gets the legacy HDLC settings accessor. Use <see cref="HdlcSettings" /> instead.
        /// </summary>
        [Obsolete("Use HdlcSettings instead.")]
        public GXHdlcSettings Limits
        {
            get
            {
                return (GXHdlcSettings)Settings.Hdlc;
            }
        }

        /// <summary>
        /// Gets the HDLC frame length and window settings used for notification transport.
        /// </summary>
        public GXHdlcSettings HdlcSettings
        {
            get
            {
                return Settings.Hdlc;
            }
        }

        /// <summary>
        /// Gets or sets the maximum received PDU size in bytes.
        /// </summary>
        /// <remarks>
        /// PDU size tells maximum size of PDU packet.
        /// Value can be from 0 to 0xFFFF. By default the value is 0xFFFF.
        /// </remarks>
        /// <seealso cref="UseLogicalNameReferencing"/>
        [DefaultValue(0xFFFF)]
        public ushort MaxReceivePDUSize
        {
            get
            {
                return Settings.MaxPduSize;
            }
            set
            {
                Settings.MaxPduSize = value;
            }
        }

        /// <summary>
        /// Gets or sets whether messages use logical-name referencing instead of short-name referencing.
        /// </summary>
        /// <remarks>
        /// Referencing depends on the device to communicate with.
        /// Normally, a device supports only either Logical or Short name referencing.
        /// The referencing is defined by the device manufacturer.
        /// The configured referencing must match the peer when encoding and decoding application messages.
        /// </remarks>
        /// <seealso cref="MaxReceivePDUSize"/>
        [DefaultValue(false)]
        public bool UseLogicalNameReferencing
        {
            get
            {
                return Settings.UseLogicalNameReferencing;
            }
            private set
            {
                Settings.UseLogicalNameReferencing = value;
            }
        }

        /// <summary>
        /// Gets or sets the confirmed or unconfirmed service class encoded in messages.
        /// </summary>
        public ServiceClass ServiceClass
        {
            get
            {
                return Settings.ServiceClass;
            }
            set
            {
                Settings.ServiceClass = value;
            }
        }

        /// <summary>
        /// Gets the COSEM object collection used to resolve and update reported objects.
        /// </summary>
        public GXDLMSObjectCollection Objects
        {
            get
            {
                return Settings.Objects;
            }
        }

        ///<summary>
        /// Parses received transport frames and DLMS data using the configured interface.
        ///</summary>
        ///<param name="reply">
        /// The received data from the device.
        ///</param>
        ///<param name="data">
        /// Information from the received data.
        ///</param>
        ///<returns>
        /// True when a response for the active request is available; false for incomplete input or separately routed notification traffic.
        ///</returns>
        public bool GetData(GXByteBuffer reply, GXReplyData data)
        {
            return GXDLMS.GetData(Settings, reply, data, null);
        }

        ///<summary>
        /// Parses received transport frames and DLMS data using the configured interface.
        ///</summary>
        ///<param name="reply">
        /// The received data from the device.
        ///</param>
        ///<param name="data">
        /// Information from the received data.
        ///</param>
        ///<returns>
        /// True when a response for the active request is available; false for incomplete input or separately routed notification traffic.
        ///</returns>
        /// <param name="notify">Receives an unsolicited notification, when present.</param>
        public bool GetData(GXByteBuffer reply, GXReplyData data, GXReplyData notify)
        {
            return GXDLMS.GetData(Settings, reply, data, notify);
        }

        /// <summary>
        /// Reads and appends a COSEM attribute value to the buffer using its DLMS data encoding.
        /// </summary>
        /// <param name="obj">COSEM object.</param>
        /// <param name="index">Attribute index.</param>
        /// <param name="buff">The destination buffer for the encoded attribute value.</param>
        /// <remarks>
        /// Use this method to construct the body passed to GenerateDataNotificationMessages.
        /// The application defines the structure of the Data-Notification body.
        /// The sender and receiver must agree on the content and order of its fields.
        /// </remarks>
        /// <param name="settings">DLMS communication settings.</param>
        internal static void AddData(GXDLMSSettings settings, GXDLMSObject obj, int index, GXByteBuffer buff)
        {
            DataType dt;
            object value = (obj as IGXDLMSBase).GetValue(settings, new ValueEventArgs(settings, obj, index, 0, null));
            dt = obj.GetDataType(index);
            if (dt == DataType.None && value != null)
            {
                dt = GXDLMSConverter.GetDLMSDataType(value);
            }
            GXCommon.SetData(settings, buff, dt, value);
        }

        /// <summary>
        /// Reads and appends a COSEM attribute value to the buffer using its DLMS data encoding.
        /// </summary>
        /// <param name="obj">COSEM object.</param>
        /// <param name="index">Attribute index.</param>
        /// <param name="buff">The destination buffer for the encoded attribute value.</param>
        /// <remarks>
        /// Use this method to construct the body passed to GenerateDataNotificationMessages.
        /// The application defines the structure of the Data-Notification body.
        /// The sender and receiver must agree on the content and order of its fields.
        /// </remarks>
        /// <seealso cref="GenerateDataNotificationMessages(DateTime, byte[])"/>
        public void AddData(GXDLMSObject obj, int index, GXByteBuffer buff)
        {
            AddData(Settings, obj, index, buff);
        }

        /// <summary>
        /// Generates data notification message(s).
        /// </summary>
        /// <param name="time">The notification timestamp, or DateTime.MinValue or DateTime.MaxValue to omit it.</param>
        /// <param name="data">Notification body.</param>
        /// <returns>Generated data notification message(s).</returns>
        public byte[][] GenerateDataNotificationMessages(DateTime time, byte[] data)
        {
            byte[][] reply;
            if (UseLogicalNameReferencing)
            {
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.DataNotification, 0, null, new GXByteBuffer(data), 0xff, Command.None);
                p.time = time;
                reply = GXDLMS.GetLnMessages(p);
            }
            else
            {
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, Command.DataNotification, 1, 0, new GXByteBuffer(data), null);
                reply = GXDLMS.GetSnMessages(p);
            }
            if ((Settings.NegotiatedConformance & Conformance.GeneralBlockTransfer) == 0 && reply.Length != 1)
            {
                throw new ArgumentException(Properties.Resources.DataIsNotFitToOnePDU);
            }
            return reply;
        }

        /// <summary>
        /// Generates data notification message(s).
        /// </summary>
        /// <param name="time">The notification timestamp, or DateTime.MinValue or DateTime.MaxValue to omit it.</param>
        /// <param name="data">Notification body.</param>
        /// <returns>Generated data notification message(s).</returns>
        public byte[][] GenerateDataNotificationMessages(DateTime time, GXByteBuffer data)
        {
            byte[][] reply;
            if (UseLogicalNameReferencing)
            {
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.DataNotification, 0, null, data, 0xff, Command.None);
                p.time = time;
                p.time.Skip |= DateTimeSkips.Ms;
                reply = GXDLMS.GetLnMessages(p);
            }
            else
            {
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, Command.DataNotification, 1, 0, data, null);
                reply = GXDLMS.GetSnMessages(p);
            }
            return reply;
        }

        /// <summary>
        /// Generates data notification message.
        /// </summary>
        /// <param name="time">The notification timestamp, or DateTime.MinValue or DateTime.MaxValue to omit it.</param>
        /// <param name="objects">List of objects and attribute indexes to notify.</param>
        /// <returns>Generated data notification message(s).</returns>
        public byte[][] GenerateDataNotificationMessages(DateTime time, List<KeyValuePair<GXDLMSObject, int>> objects)
        {
            if (objects == null)
            {
                throw new ArgumentNullException("objects");
            }
            GXByteBuffer buff = new GXByteBuffer();
            buff.SetUInt8(DataType.Structure);
            GXCommon.SetObjectCount(objects.Count, buff);
            foreach (KeyValuePair<GXDLMSObject, int> it in objects)
            {
                AddData(it.Key, it.Value, buff);
            }
            byte[][] reply;
            if (UseLogicalNameReferencing)
            {
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.DataNotification, 0, null, buff, 0xff, Command.None);
                p.time = time;
                reply = GXDLMS.GetLnMessages(p);
            }
            else
            {
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, Command.DataNotification, 1, 0, buff, null);
                reply = GXDLMS.GetSnMessages(p);
            }
            return reply;
        }

        /// <summary>Poll from the transport loop. Send returned frames, if any, on the original connection.</summary>
        /// <param name="push">Push setup holding the pending notification and retry policy.</param>
        /// <param name="timeoutSeconds">Seconds to wait for confirmation before applying the repetition delay.</param>
        /// <returns>Frames to resend on the original connection, or an empty array when no retry is due.</returns>
        /// <exception cref="InvalidOperationException">Logical name referencing is disabled or the protection mode has changed.</exception>
        public byte[][] RetryPush(GXDLMSPushSetup push, uint timeoutSeconds)
        {
            return GXDLMSNotify.SendConfirmed(Settings, push, default, null, timeoutSeconds);
        }

        /// <summary>
        /// Generates notification messages containing the attribute values selected by the push setup.
        /// </summary>
        /// <param name="date">The push timestamp, or DateTime.MinValue or DateTime.MaxValue to omit it.</param>
        /// <param name="push">Target Push object.</param>
        /// <returns>Generated data notification message(s).</returns>
        public byte[][] GeneratePushSetupMessages(DateTime date, GXDLMSPushSetup push)
        {
            if (push == null)
            {
                throw new ArgumentNullException("push");
            }
            GXByteBuffer buff = new GXByteBuffer();
            buff.SetUInt8((byte)DataType.Structure);
            GXCommon.SetObjectCount(push.PushObjectList.Count, buff);
            foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in push.PushObjectList)
            {
                if (it.Value.AttributeIndex == 0)
                {
                    buff.SetUInt8(DataType.Structure);
                    int count = (it.Key as IGXDLMSBase).GetAttributeCount();
                    GXCommon.SetObjectCount(count, buff);
                    for (int index = 1; index <= count; ++index)
                    {
                        AddData(it.Key, index, buff);
                    }
                }
                else
                {
                    AddData(it.Key, it.Value.AttributeIndex, buff);
                }
            }
            if (push.Version >= 2 && push.PushOperationMethod == Gurux.DLMS.Objects.Enums.PushOperationMethod.Confirmed)
            {
                return GXDLMSNotify.SendConfirmed(Settings, push, date, buff.Array());
            }
            var previous = Settings.ServiceClass;
            try
            {
                Settings.ServiceClass = ServiceClass.UnConfirmed;
                return GenerateDataNotificationMessages(date, buff);
            }
            finally
            {
                Settings.ServiceClass = previous;
            }
        }

        /// <summary>
        /// Resolves the push object descriptors and applies the received values to their attributes.
        /// </summary>
        /// <param name="data">The decoded push body, including its object descriptors and reported values.</param>
        /// <returns>The resolved objects paired with their reported attribute indexes.</returns>
        public List<KeyValuePair<GXDLMSObject, int>> ParsePush(List<object> data)
        {
            int index;
            GXDLMSObject obj;
            object value;
            DataType dt;
            List<KeyValuePair<GXDLMSObject, int>> items = new List<KeyValuePair<GXDLMSObject, int>>();
            if (data != null)
            {
                GXDLMSConverter c = Converter ?? new GXDLMSConverter();
                GXDLMSObjectCollection objects = new GXDLMSObjectCollection();
                foreach (List<object> it in (List<object>)data[0])
                {
                    int classID = ((UInt16)(it[0])) & 0xFFFF;
                    if (classID > 0)
                    {
                        GXDLMSObject comp;
                        comp = this.Objects.FindByLN((ObjectType)classID, GXCommon.ToLogicalName(it[1] as byte[]));
                        if (comp == null)
                        {
                            comp = GXDLMSClient.CreateDLMSObject(Settings, classID, 0, 0, it[1], null, 2);
                            c.UpdateOBISCodeInformation(comp);
                            objects.Add(comp);
                        }
                        if ((comp is IGXDLMSBase))
                        {
                            items.Add(new KeyValuePair<GXDLMSObject, int>(comp, (sbyte)it[2]));
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine(string.Format("Unknown object : {0} {1}",
                                classID, GXCommon.ToLogicalName((byte[])it[1])));
                        }
                    }
                }
                for (int pos = 0; pos < data.Count; ++pos)
                {
                    obj = items[pos].Key as GXDLMSObject;
                    value = data[pos];
                    index = items[pos].Value;
                    if (value is byte[] && (dt = obj.GetUIDataType(index)) != DataType.None)
                    {
                        value = GXDLMSClient.ChangeType(value as byte[], dt, Settings.UseUtc2NormalTime);
                    }
                    ValueEventArgs e = new ValueEventArgs(Settings, obj, index, 0, null);
                    e.Value = value;
                    (obj as IGXDLMSBase).SetValue(Settings, e);
                }
            }
            return items;
        }

        /// <summary>
        /// Generates an Event-Notification for logical-name referencing or an Information-Report for short-name referencing.
        /// </summary>
        /// <param name="time">Send time.</param>
        /// <param name="list">List of COSEM object and attribute index to report.</param>
        /// <returns>The encoded report frames in transmission order.</returns>
        public byte[][] GenerateReport(DateTime time, List<KeyValuePair<GXDLMSObject, int>> list)
        {
            if (list == null || list.Count == 0)
            {
                throw new ArgumentNullException("list");
            }
            if (UseLogicalNameReferencing && list.Count != 1)
            {
                throw new ArgumentException(Properties.Resources.OnlyOneObjectCanSendWithEvent);
            }

            GXByteBuffer buff = new GXByteBuffer();
            byte[][] reply;
            if (UseLogicalNameReferencing)
            {
                foreach (KeyValuePair<GXDLMSObject, int> it in list)
                {
                    buff.SetUInt16((ushort)it.Key.ObjectType);
                    buff.Set(GXCommon.LogicalNameToBytes(it.Key.LogicalName));
                    buff.SetUInt8((byte)it.Value);
                    AddData(it.Key, it.Value, buff);
                }
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.EventNotification, 0, null, buff, 0xff, Command.None);
                p.time = time;
                reply = GXDLMS.GetLnMessages(p);
            }
            else
            {
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, Command.InformationReport, list.Count, 0xFF, null, buff);
                foreach (KeyValuePair<GXDLMSObject, int> it in list)
                {
                    // Add variable type.
                    buff.SetUInt8(VariableAccessSpecification.VariableName);
                    int sn = it.Key.ShortName;
                    sn += (it.Value - 1) * 8;
                    buff.SetUInt16((UInt16)sn);
                }
                GXCommon.SetObjectCount(list.Count, buff);
                foreach (KeyValuePair<GXDLMSObject, int> it in list)
                {
                    AddData(it.Key, it.Value, buff);
                }
                reply = GXDLMS.GetSnMessages(p);
            }
            return reply;
        }


        /// <summary>
        /// Generates Event-Notification messages for the selected attribute.
        /// </summary>
        /// <param name="time">Send time.</param>
        /// <param name="item">COSEM object and attribute index to report.</param>
        /// <returns>The encoded report frames in transmission order.</returns>
        public byte[][] GenerateEventNotification(DateTime time, KeyValuePair<GXDLMSObject, int> item)
        {
            GXByteBuffer buff = new GXByteBuffer();
            byte[][] reply;
            if (UseLogicalNameReferencing)
            {
                buff.SetUInt16((ushort)item.Key.ObjectType);
                buff.Set(GXCommon.LogicalNameToBytes(item.Key.LogicalName));
                buff.SetUInt8((byte)item.Value);
                AddData(item.Key, item.Value, buff);
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.EventNotification, 0, null, buff, 0xff, Command.None);
                p.time = time;
                reply = GXDLMS.GetLnMessages(p);
            }
            else
            {
                throw new Exception(Properties.Resources.UseGenerateInformationReportWhenShortNameReferencingIs);
            }
            return reply;
        }

        /// <summary>
        /// Generates Information-Report messages for the selected attributes.
        /// </summary>
        /// <param name="time">Send time.</param>
        /// <param name="list">List of COSEM object and attribute index to report.</param>
        /// <returns>The encoded report frames in transmission order.</returns>
        public byte[][] GenerateInformationReport(DateTime time, List<KeyValuePair<GXDLMSObject, int>> list)
        {
            if (list == null || list.Count == 0)
            {
                throw new ArgumentNullException("list");
            }
            GXByteBuffer buff = new GXByteBuffer();
            byte[][] reply;
            if (UseLogicalNameReferencing)
            {
                throw new Exception(Properties.Resources.UseGenerateEventNotificationWhenLogicalNameReferencingIs);
            }
            else
            {
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, Command.InformationReport, list.Count, 0xFF, null, buff);
                foreach (KeyValuePair<GXDLMSObject, int> it in list)
                {
                    // Add variable type.
                    buff.SetUInt8(VariableAccessSpecification.VariableName);
                    int sn = it.Key.ShortName;
                    sn += (it.Value - 1) * 8;
                    buff.SetUInt16((UInt16)sn);
                }
                GXCommon.SetObjectCount(list.Count, buff);
                foreach (KeyValuePair<GXDLMSObject, int> it in list)
                {
                    AddData(it.Key, it.Value, buff);
                }
                reply = GXDLMS.GetSnMessages(p);
            }
            return reply;
        }
    }
}
