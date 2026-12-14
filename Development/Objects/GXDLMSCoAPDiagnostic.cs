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
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object reports activity and problems in the meter's CoAP communication layers. Its counters help distinguish message delivery problems from request handling or block transfer failures.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when a CoAP connection is slow or unreliable and you need to check retries, errors or incomplete transfers.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCoAPDiagnostic" />.</para>
    /// <para>COSEM interface class 153.</para>
    /// </remarks>
    public class GXDLMSCoAPDiagnostic : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCoAPDiagnostic" /> class.
        /// </summary>
        public GXDLMSCoAPDiagnostic()
        : this("0.0.25.17.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCoAPDiagnostic" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSCoAPDiagnostic(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCoAPDiagnostic" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSCoAPDiagnostic(string ln, ushort sn)
        : base(ObjectType.CoAPDiagnostic, ln, sn)
        {
            MessagesCounter = new GXCoapMessagesCounter();
            RequestResponseCounter = new GXCoapRequestResponseCounter();
            BtCounter = new GXCoapBtCounter();
            CaptureTime = new GXCoapCaptureTime();
        }

        /// <summary>
        /// <para>Groups counts of sent, received and repeated messages, acknowledgements, resets and dropped messages. It also reports responses sent separately from acknowledgements and abandoned transmissions.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Messages counter).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXCoapMessagesCounter MessagesCounter
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Groups counts of requests, successful responses and client or server errors in both directions. These counts describe application exchanges rather than retransmissions.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Request response counter).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXCoapRequestResponseCounter RequestResponseCounter
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts block transfers that started, completed or timed out. Use it to find failures when larger messages are split into blocks.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Block transfer counter).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXCoapBtCounter BtCounter
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Records an attribute identifier and the time of the most recent recorded counter change or reset.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Capture time).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXCoapCaptureTime CaptureTime
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName,
                MessagesCounter,
                RequestResponseCounter,
                BtCounter,
                CaptureTime};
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
            //MessagesCounter
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //RequestResponseCounter
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //BtCounter
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //CaptureTime
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(),
                "Messages counter",
                "Request response counter",
                "BT counter",
                "Capture time"};
        }

        /// <summary>
        /// Reset diagnostic values.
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
            return 5;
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
                case 3:
                case 4:
                case 5:
                    return DataType.Structure;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            GXByteBuffer buff = new GXByteBuffer();
            object ret = null;
            switch (e.Index)
            {
                case 1:
                    ret = GXCommon.LogicalNameToBytes(LogicalName);
                    break;
                case 2:
                    buff.SetUInt8(DataType.Structure);
                    GXCommon.SetObjectCount(10, buff);
                    GXCommon.SetData(settings, buff, DataType.UInt32, MessagesCounter.Tx);
                    GXCommon.SetData(settings, buff, DataType.UInt32, MessagesCounter.Rx);
                    GXCommon.SetData(settings, buff, DataType.UInt32, MessagesCounter.TxResend);
                    GXCommon.SetData(settings, buff, DataType.UInt32, MessagesCounter.TxReset);
                    GXCommon.SetData(settings, buff, DataType.UInt32, MessagesCounter.RxReset);
                    GXCommon.SetData(settings, buff, DataType.UInt32, MessagesCounter.TxAck);
                    GXCommon.SetData(settings, buff, DataType.UInt32, MessagesCounter.RxAck);
                    GXCommon.SetData(settings, buff, DataType.UInt32, MessagesCounter.RxDrop);
                    GXCommon.SetData(settings, buff, DataType.UInt32, MessagesCounter.TxNonPiggybacked);
                    GXCommon.SetData(settings, buff, DataType.UInt32, MessagesCounter.MaxRtxExceeded);
                    ret = buff.Array();
                    break;
                case 3:
                    buff.SetUInt8(DataType.Structure);
                    GXCommon.SetObjectCount(8, buff);
                    GXCommon.SetData(settings, buff, DataType.UInt32, RequestResponseCounter.RxRequests);
                    GXCommon.SetData(settings, buff, DataType.UInt32, RequestResponseCounter.TxRequests);
                    GXCommon.SetData(settings, buff, DataType.UInt32, RequestResponseCounter.RxResponse);
                    GXCommon.SetData(settings, buff, DataType.UInt32, RequestResponseCounter.TxResponse);
                    GXCommon.SetData(settings, buff, DataType.UInt32, RequestResponseCounter.TxClientError);
                    GXCommon.SetData(settings, buff, DataType.UInt32, RequestResponseCounter.RxClientError);
                    GXCommon.SetData(settings, buff, DataType.UInt32, RequestResponseCounter.TxServerError);
                    GXCommon.SetData(settings, buff, DataType.UInt32, RequestResponseCounter.RxServerError);
                    ret = buff.Array();
                    break;
                case 4:
                    buff.SetUInt8(DataType.Structure);
                    GXCommon.SetObjectCount(3, buff);
                    GXCommon.SetData(settings, buff, DataType.UInt32, BtCounter.BlockWiseTransferStarted);
                    GXCommon.SetData(settings, buff, DataType.UInt32, BtCounter.BlockWiseTransferCompleted);
                    GXCommon.SetData(settings, buff, DataType.UInt32, BtCounter.BlockWiseTransferTimeout);
                    ret = buff.Array();
                    break;
                case 5:
                    buff.SetUInt8(DataType.Structure);
                    GXCommon.SetObjectCount(2, buff);
                    GXCommon.SetData(settings, buff, DataType.UInt8, CaptureTime.AttributeId);
                    GXCommon.SetData(settings, buff, DataType.DateTime, CaptureTime.TimeStamp ?? new GXDateTime(DateTime.MinValue));
                    ret = buff.Array();
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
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
                    {
                        GXStructure s = e.Value as GXStructure;
                        MessagesCounter.Tx = (UInt32)s[0];
                        MessagesCounter.Rx = (UInt32)s[1];
                        MessagesCounter.TxResend = (UInt32)s[2];
                        MessagesCounter.TxReset = (UInt32)s[3];
                        MessagesCounter.RxReset = (UInt32)s[4];
                        MessagesCounter.TxAck = (UInt32)s[5];
                        MessagesCounter.RxAck = (UInt32)s[6];
                        MessagesCounter.RxDrop = (UInt32)s[7];
                        MessagesCounter.TxNonPiggybacked = (UInt32)s[8];
                        MessagesCounter.MaxRtxExceeded = (UInt32)s[9];
                    }
                    break;
                case 3:
                    {
                        GXStructure s = e.Value as GXStructure;
                        RequestResponseCounter.RxRequests = (UInt32)s[0];
                        RequestResponseCounter.TxRequests = (UInt32)s[1];
                        RequestResponseCounter.RxResponse = (UInt32)s[2];
                        RequestResponseCounter.TxResponse = (UInt32)s[3];
                        RequestResponseCounter.TxClientError = (UInt32)s[4];
                        RequestResponseCounter.RxClientError = (UInt32)s[5];
                        RequestResponseCounter.TxServerError = (UInt32)s[6];
                        RequestResponseCounter.RxServerError = (UInt32)s[7];
                    }
                    break;
                case 4:
                    {
                        GXStructure s = e.Value as GXStructure;
                        BtCounter.BlockWiseTransferStarted = (UInt32)s[0];
                        BtCounter.BlockWiseTransferCompleted = (UInt32)s[1];
                        BtCounter.BlockWiseTransferTimeout = (UInt32)s[2];
                    }
                    break;
                case 5:
                    {
                        GXStructure s = e.Value as GXStructure;
                        CaptureTime.AttributeId = (byte)s[0];
                        CaptureTime.TimeStamp = (GXDateTime)s[1];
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
            MessagesCounter.Tx = (UInt32)reader.ReadElementContentAsLong("Tx");
            MessagesCounter.Rx = (UInt32)reader.ReadElementContentAsLong("Rx");
            MessagesCounter.TxResend = (UInt32)reader.ReadElementContentAsLong("TxResend");
            MessagesCounter.TxReset = (UInt32)reader.ReadElementContentAsLong("TxReset");
            MessagesCounter.RxReset = (UInt32)reader.ReadElementContentAsLong("RxReset");
            MessagesCounter.TxAck = (UInt32)reader.ReadElementContentAsLong("TxAck");
            MessagesCounter.RxAck = (UInt32)reader.ReadElementContentAsLong("RxAck");
            MessagesCounter.RxDrop = (UInt32)reader.ReadElementContentAsLong("RxDrop");
            MessagesCounter.TxNonPiggybacked = (UInt32)reader.ReadElementContentAsLong("TxNonPiggybacked");
            MessagesCounter.MaxRtxExceeded = (UInt32)reader.ReadElementContentAsLong("MaxRtxExceeded");

            RequestResponseCounter.RxRequests = (UInt32)reader.ReadElementContentAsLong("RxRequests");
            RequestResponseCounter.TxRequests = (UInt32)reader.ReadElementContentAsLong("TxRequests");
            RequestResponseCounter.RxResponse = (UInt32)reader.ReadElementContentAsLong("RxResponse");
            RequestResponseCounter.TxResponse = (UInt32)reader.ReadElementContentAsLong("TxResponse");
            RequestResponseCounter.TxClientError = (UInt32)reader.ReadElementContentAsLong("TxClientError");
            RequestResponseCounter.RxClientError = (UInt32)reader.ReadElementContentAsLong("RxClientError");
            RequestResponseCounter.TxServerError = (UInt32)reader.ReadElementContentAsLong("TxServerError");
            RequestResponseCounter.RxServerError = (UInt32)reader.ReadElementContentAsLong("RxServerError");
            BtCounter.BlockWiseTransferStarted = (UInt32)reader.ReadElementContentAsLong("TransferStarted");
            BtCounter.BlockWiseTransferCompleted = (UInt32)reader.ReadElementContentAsLong("TransferCompleted");
            BtCounter.BlockWiseTransferTimeout = (UInt32)reader.ReadElementContentAsLong("TransferTimeout");
            CaptureTime.AttributeId = (byte)reader.ReadElementContentAsInt("AttributeId");
            CaptureTime.TimeStamp = reader.ReadElementContentAsDateTime("TimeStamp");

        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Tx", MessagesCounter.Tx);
            writer.WriteElementString("Rx", MessagesCounter.Rx);
            writer.WriteElementString("TxResend", MessagesCounter.TxResend);
            writer.WriteElementString("TxReset", MessagesCounter.TxReset);
            writer.WriteElementString("RxReset", MessagesCounter.RxReset);
            writer.WriteElementString("TxAck", MessagesCounter.TxAck);
            writer.WriteElementString("RxAck", MessagesCounter.RxAck);
            writer.WriteElementString("RxDrop", MessagesCounter.RxDrop);
            writer.WriteElementString("TxNonPiggybacked", MessagesCounter.TxNonPiggybacked);
            writer.WriteElementString("MaxRtxExceeded", MessagesCounter.MaxRtxExceeded);
            writer.WriteElementString("RxRequests", RequestResponseCounter.RxRequests);
            writer.WriteElementString("TxRequests", RequestResponseCounter.TxRequests);
            writer.WriteElementString("RxResponse", RequestResponseCounter.RxResponse);
            writer.WriteElementString("TxResponse", RequestResponseCounter.TxResponse);
            writer.WriteElementString("TxClientError", RequestResponseCounter.TxClientError);
            writer.WriteElementString("RxClientError", RequestResponseCounter.RxClientError);
            writer.WriteElementString("TxServerError", RequestResponseCounter.TxServerError);
            writer.WriteElementString("RxServerError", RequestResponseCounter.RxServerError);
            writer.WriteElementString("TransferStarted", BtCounter.BlockWiseTransferStarted);
            writer.WriteElementString("TransferCompleted", BtCounter.BlockWiseTransferCompleted);
            writer.WriteElementString("TransferTimeout", BtCounter.BlockWiseTransferTimeout);
            writer.WriteElementString("AttributeId", CaptureTime.AttributeId);
            writer.WriteElementString("TimeStamp", CaptureTime.TimeStamp ?? new GXDateTime(DateTime.MinValue));
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
