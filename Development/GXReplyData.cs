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
using Gurux.DLMS.Enums;

namespace Gurux.DLMS
{
    /// <summary>
    /// Stores parsed response data and the state of a DLMS transfer.
    /// </summary>
    public class GXReplyData
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXReplyData" /> class with the specified configuration.
        /// </summary>
        /// <param name="more">Is more data available.</param>
        /// <param name="cmd"> Received command.</param>
        /// <param name="buff">Received data.</param>
        /// <param name="complete">Is frame complete.</param>
        /// <param name="error">Received error ID.</param>
        internal GXReplyData(RequestTypes more, Command cmd, GXByteBuffer buff, bool complete, byte error)
        {
            Data = new GXByteBuffer();
            Clear();
            MoreData = more;
            Command = cmd;
            Data = buff;
            IsComplete = complete;
            Error = error;
        }

        ///<summary>
        /// Gets or sets the XML output builder used when translating incoming data.
        /// </summary>
        internal GXDLMSTranslatorStructure Xml
        {
            get;
            set;
        }

        ///<summary>
        /// Initializes a new instance of <see cref="GXReplyData"/> with default values.
        ///</summary>
        public GXReplyData()
        {
            Data = new GXByteBuffer();
            Clear();
        }

        /// <summary>
        /// Gets or sets whether the received message uses broadcast addressing or protection.
        /// </summary>
        public bool Broadcast
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the DLMS data type of the parsed value.
        /// </summary>
        public DataType DataType
        {
            get;
            set;
        }

        ///<summary>
        /// Gets or sets the decoded value returned by the device.
        /// </summary>
        public object Value
        {
            get;
            set;
        }

        ///<summary>
        /// Gets or sets the saved decode position used when peeking at partial data.
        /// </summary>
        public int ReadPosition
        {
            get;
            set;
        }

        ///<summary>
        /// Gets or sets the length in bytes of the transport frame being parsed.
        /// </summary>
        public int PacketLength
        {
            get;
            set;
        }

        ///<summary>
        /// Gets or sets whether the PDU is returned as encoded bytes without decoding its data values.
        /// </summary>
        public bool RawPdu
        {
            get;
            set;
        }


        ///<summary>
        /// Gets or sets the command identified in the received PDU.
        /// </summary>
        public Command Command
        {
            get;
            internal set;
        }

        /// <summary>
        /// Gets or sets the service-specific request or response variant.
        /// </summary>
        internal byte CommandType
        {
            get;
            set;
        }

        ///<summary>
        /// Gets or sets the outer ciphered command associated with the decrypted PDU.
        /// </summary>
        public Command CipheredCommand
        {
            get;
            internal set;
        }


        ///<summary>
        /// Gets or sets the buffer containing received PDU bytes and accumulated block data.
        /// </summary>
        public GXByteBuffer Data
        {
            get;
            set;
        }

        ///<summary>
        /// Gets or sets whether a complete transport frame has been received.
        /// </summary>
        public bool IsComplete
        {
            get;
            internal set;
        }

        ///<summary>
        /// Gets or sets the control field of the received HDLC frame.
        /// </summary>
        public byte FrameId
        {
            get;
            internal set;
        }

        ///<summary>
        /// Gets or sets the invocation identifier received with the response.
        /// </summary>
        public UInt32 InvokeId
        {
            get;
            internal set;
        }

        ///<summary>
        /// Gets or sets the sender's system title extracted from a protected notification.
        /// </summary>
        ///<remarks>
        /// System title is set when ciphered notify packet is received.
        ///</remarks>
        public byte[] SystemTitle
        {
            get;
            internal set;
        }

        ///<summary>
        /// Gets or sets the access result code reported by the device; zero indicates success.
        /// </summary>
        public short Error
        {
            get;
            set;
        }

        ///<summary>
        /// Gets or sets the flags identifying empty frames or blocks encountered during the transfer.
        /// </summary>
        public RequestTypes EmptyResponses
        {
            get;
            set;
        }


        ///<summary>
        /// Gets or sets the expected number of elements in the decoded collection.
        /// </summary>
        /// <seealso cref="Count"/>
        ///<seealso cref="Peek"/>
        public int TotalCount
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the buffer position used when resuming ciphered or general block transfer processing.
        /// </summary>
        public int CipherIndex
        {
            get;
            set;
        }

        ///<summary>
        /// Data notification date time.
        ///</summary>
        public DateTime Time
        {
            get;
            set;
        }

        /// <summary>
        /// GBT block number.
        /// </summary>
        public UInt16 BlockNumber
        {
            get;
            set;
        }

        /// <summary>
        /// GBT block number ACK.
        /// </summary>
        public UInt16 BlockNumberAck
        {
            get;
            set;
        }

        /// <summary>
        /// Is GBT streaming in use.
        /// </summary>
        internal bool Streaming
        {
            get;
            set;
        }

        /// <summary>
        /// GBT Window size.
        /// </summary>
        /// <remarks>
        /// This is for internal use.
        /// </remarks>
        internal byte GbtWindowSize
        {
            get;
            set;
        }

        /// <summary>
        /// Is HDLC streaming in progress.
        /// </summary>
        /// <remarks>
        /// This is for internal use.
        /// </remarks>
        internal bool HdlcStreaming
        {
            get;
            set;
        }

        /// <summary>
        /// Client address of the notification message.
        /// </summary>
        [Obsolete("Use TargetAddress instead.")]
        public int ClientAddress
        {
            get
            {
                return TargetAddress;
            }
            set
            {
                TargetAddress = value;
            }
        }

        /// <summary>
        /// Client address of the notification message.
        /// </summary>
        /// <remarks>
        /// Notification message sets this. This is also used with XML parser.
        /// </remarks>
        public int TargetAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Server address of the notification message.
        /// </summary>
        /// <remarks>
        /// Notification message sets this.
        /// </remarks>
        [Obsolete("Use SourceAddress instead.")]
        public int ServerAddress
        {
            get
            {
                return SourceAddress;
            }
            set
            {
                SourceAddress = value;
            }
        }

        /// <summary>
        /// Server address of the notification message.
        /// </summary>
        /// <remarks>
        /// Notification message sets this. This is also used with XML parser.
        /// </remarks>
        public int SourceAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Gateway information.
        /// </summary>
        public GXDLMSGateway Gateway
        {
            get;
            set;
        }

        /// <summary>
        /// PRIME data concentrator notification information.
        /// </summary>
        public GXDLMSPrimeDataConcentrator PrimeDc
        {
            get;
            set;
        }

        /// <summary>
        /// Is GBT or HDLC streaming used.
        /// </summary>
        /// <returns>True if the transfer can continue without an acknowledgement; otherwise false.</returns>
        public bool IsStreaming()
        {
            return ((MoreData & RequestTypes.Frame) == 0 &&
                Streaming && (BlockNumberAck * GbtWindowSize) + 1 > BlockNumber) ||
                ((MoreData & RequestTypes.Frame) == RequestTypes.Frame && HdlcStreaming);
        }

        ///<summary>
        /// Reset data values to default.
        ///</summary>
        public void Clear()
        {
            MoreData = RequestTypes.None;
            CipheredCommand = Command = Command.None;
            CommandType = 0;
            Data.Capacity = 0;
            IsComplete = false;
            Error = 0;
            TotalCount = 0;
            Value = null;
            ReadPosition = 0;
            PacketLength = 0;
            DataType = DataType.None;
            CipherIndex = 0;
            Time = DateTime.MinValue;
            GbtWindowSize = 0;
            if (Xml != null)
            {
                Xml.SetXmlLength(0);
            }
            InvokeId = 0;
        }

        /// <summary>
        /// Gets whether further frames or blocks are expected and no access error has occurred.
        /// </summary>
        public bool IsMoreData
        {
            get
            {
                return MoreData != RequestTypes.None && Error == 0;
            }
        }

        /// <summary>
        /// Gets whether the received frame or command is an unsolicited notification.
        /// </summary>
        public bool IsNotify
        {
            get
            {
                return FrameId == 0x13 || Command == Command.EventNotification || Command == Command.DataNotification || Command == Command.InformationReport;
            }
        }

        /// <summary>
        /// Gets the flags indicating which frame or block continuations are still expected.
        /// </summary>
        public RequestTypes MoreData
        {
            get;
            internal set;
        }

        /// <summary>
        /// Gets the text describing the response error.
        /// </summary>
        public string ErrorMessage
        {
            get
            {
                return GXDLMS.GetDescription((ErrorCode)Error);
            }
        }

        /// <summary>
        /// Gets the number of decoded list elements currently available when peeking at partial data.
        /// </summary>
        /// <seealso cref="Peek"/>
        /// <seealso cref="TotalCount"/>
        public int Count
        {
            get
            {
                if (Value is List<object>)
                {
                    return ((List<object>)Value).Count;
                }
                return 0;
            }
        }

        /// <summary>
        /// Is value try to peek.
        /// </summary>
        /// <seealso cref="Count"/>
        /// <seealso cref="TotalCount"/>
        public bool Peek
        {
            get;
            set;
        }

        /// <summary>
        /// Get content of reply data as string.
        /// </summary>
        /// <returns>Text representation of the value.</returns>
        public override string ToString()
        {
            if (Xml != null)
            {
                return Xml.ToString();
            }
            if (Data == null)
            {
                return "";
            }
            return Gurux.DLMS.Internal.GXCommon.ToHex(Data.Data, true, 0, Data.Size);
        }
    }
}
