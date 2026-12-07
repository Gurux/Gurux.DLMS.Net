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
using System;

namespace Gurux.DLMS
{
    /// <summary>
    /// Carries the descriptors, data and block transfer state used to build a short name PDU.
    /// </summary>
    internal class GXDLMSSNParameters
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
        /// Item Count.
        /// </summary>
        public int count;

        /// <summary>
        /// Are there more data to send or more data to receive.
        /// </summary>
        public bool multipleBlocks;

        /// <summary>
        /// Block index.
        /// </summary>
        public UInt16 blockIndex;

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSNParameters" /> class with the specified configuration.
        /// </summary>
        /// <param name="forSettings">DLMS settings.</param>
        /// <param name="forCommand">Command.</param>
        /// <param name="forCommandType">Command type.</param>
        /// <param name="forAttributeDescriptor">The encoded short name variable access descriptors.</param>
        /// <param name="forData">The encoded values or block payload to include in the PDU.</param>
        /// <param name="forCount">Number of items in the request.</param>
        internal GXDLMSSNParameters(GXDLMSSettings forSettings, Command forCommand, int forCount,
            byte forCommandType,
           GXByteBuffer forAttributeDescriptor, GXByteBuffer forData)
        {
            settings = forSettings;
            blockIndex = (UInt16)settings.BlockIndex;
            command = forCommand;
            count = forCount;
            requestType = forCommandType;
            attributeDescriptor = forAttributeDescriptor;
            data = forData;
            time = DateTime.MinValue;
            multipleBlocks = false;
            if (settings != null)
            {
                settings.Command = forCommand;
            }
        }
    }
}
