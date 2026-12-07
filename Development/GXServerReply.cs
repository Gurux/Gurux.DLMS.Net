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

namespace Gurux.DLMS
{
    /// <summary>
    /// Carries incoming request data, reply data and server transfer state.
    /// </summary>
    public class GXServerReply
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXServerReply" /> class with the specified value.
        /// </summary>
        /// <param name="data">Received data.</param>
        public GXServerReply(byte[] data)
        {
            Data = data;
        }

        ///<summary>
        /// Gets or sets the incoming transport bytes supplied to the server.
        /// </summary>
        public byte[] Data
        {
            get;
            set;
        }

        ///<summary>
        /// Gets or sets the encoded response frame to send to the client.
        /// </summary>
        public byte[] Reply
        {
            get;
            set;
        }

        ///<summary>
        /// Gets or sets addressing and transport information for the current client connection.
        /// </summary>
        public GXDLMSConnectionEventArgs ConnectionInfo
        {
            get;
            set;
        }

        ///<summary>
        /// Gets whether the server can send another GBT block or HDLC frame without waiting for a request.
        /// </summary>
        public bool IsStreaming
        {
            get
            {
                return (GbtCount != 0 && MoreData == RequestTypes.None) ||
                    (HdlcWindowCount != 0 && (MoreData & RequestTypes.Frame) != 0);
            }
        }

        ///<summary>
        /// Gets the flags identifying pending transport frames or application data blocks.
        /// </summary>
        public RequestTypes MoreData
        {
            get;
            internal set;
        }

        ///<summary>
        /// Gets the number of general block transfer blocks remaining in the current send window.
        /// </summary>
        public byte GbtCount
        {
            get;
            internal set;
        }

        ///<summary>
        /// Gets the number of HDLC frames remaining in the current send window.
        /// </summary>
        public byte HdlcWindowCount
        {
            get;
            internal set;
        }

        ///<summary>
        /// Gets the command received in the current server request.
        /// </summary>
        public Command Command
        {
            get;
            internal set;
        }

        /// <summary>
        /// Gets or sets the gateway header information associated with the request.
        /// </summary>
        public GXDLMSGateway Gateway
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the baud rate requested during optical port negotiation.
        /// </summary>
        public int NewBaudRate
        {
            get;
            set;
        }
    }
}
