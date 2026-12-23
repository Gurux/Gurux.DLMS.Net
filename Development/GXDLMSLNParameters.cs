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
using Gurux.DLMS.Internal;
using System;

namespace Gurux.DLMS
{
    /// <summary>
    /// Carries the descriptors, data and block transfer state used to build a logical name PDU.
    /// </summary>
    internal class GXDLMSLNParameters
    {
        /// <summary>
        /// DLMS settings.
        /// </summary>
        public GXDLMSSettings settings;

        /// <summary>
        /// DLMS Command.
        /// </summary>
        public Command command;

        /// <summary>
        ///Received Ciphered command.
        /// </summary>
        public Command cipheredCommand;

        /// <summary>
        /// Request type.
        /// </summary>
        public byte requestType;

        /// <summary>
        /// Attribute descriptor.
        /// </summary>
        public GXByteBuffer attributeDescriptor;

        /// <summary>
        /// Data.
        /// </summary>
        public GXByteBuffer data;

        /// <summary>
        /// Send date and time. This is used in Data notification messages.
        /// </summary>
        public GXDateTime time;

        /// <summary>
        /// Reply status.
        /// </summary>
        public byte status;

        /// <summary>
        /// Are there more data to send or more data to receive.
        /// </summary>
        public bool multipleBlocks;

        /// <summary>
        /// Is this last block in send.
        /// </summary>
        public bool lastBlock;

        /// <summary>
        /// Block index.
        /// </summary>
        public uint blockIndex;

        /// <summary>
        /// Block number ack.
        /// </summary>
        public UInt16 blockNumberAck;

        ///<summary>
        /// Received invoke ID.
        ///</summary>
        public UInt32 InvokeId;

        ///<summary>
        /// GBT window size.
        ///</summary>
        public byte GbtWindowSize;

        ///<summary>
        /// Is GBT streaming used.
        ///</summary>
        public bool Streaming;

        /// <summary>
        /// Access mode.
        /// </summary>
        public int AccessMode;

        /// <summary>Whether this logical client request already has a response obligation queued.</summary>
        internal bool ResponseSigningQueued;

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSLNParameters" /> class with the specified configuration.
        /// </summary>
        ///
        /// <param name="forSettings">DLMS settings.</param>
        /// <param name="forCommand">Command.</param>
        /// <param name="forCommandType">Command type.</param>
        /// <param name="forAttributeDescriptor">Attribute descriptor,</param>
        /// <param name="forData">Data,</param>
        /// <param name="invokeId">Invocation identifier.</param>
        /// <param name="forStatus">Response status.</param>
        /// <param name="forCipheredCommand">Original ciphered command.</param>
        public GXDLMSLNParameters(GXDLMSSettings forSettings, 
            UInt32 invokeId, 
            Command forCommand, 
            byte forCommandType,
            GXByteBuffer forAttributeDescriptor, 
            GXByteBuffer forData, 
            byte forStatus, 
            Command forCipheredCommand)
        {
            settings = forSettings;
            InvokeId = invokeId;
            blockIndex = settings.BlockIndex;
            blockNumberAck = settings.BlockNumberAck;
            command = forCommand;
            cipheredCommand = forCipheredCommand;
            requestType = forCommandType;
            attributeDescriptor = forAttributeDescriptor;
            data = forData;
            time = null;
            status = forStatus;
            multipleBlocks = settings.ForceToBlocks || forSettings.Count != forSettings.Index;
            lastBlock = forSettings.Count == forSettings.Index;
            GbtWindowSize = 1;
            settings.Command = forCommand;
            if (forCommand == Command.GetRequest && forCommandType != (byte)GetCommandType.NextDataBlock)
            {
                settings.CommandType = forCommandType;
            }
        }
    }
}
