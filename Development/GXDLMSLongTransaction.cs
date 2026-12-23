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
    /// Retains the targets and buffered data of a server transaction spanning multiple blocks.
    /// </summary>
    class GXDLMSLongTransaction
    {
        /// <summary>
        /// Executed command.
        /// </summary>
        public Command command;

        /// <summary>
        /// Targets.
        /// </summary>
        public ValueEventArgs[] targets;

        /// <summary>
        /// Extra data from PDU.
        /// </summary>
        public GXByteBuffer data;

        /// <summary>Signing requirements of the operation whose blocks are being transferred.</summary>
        public int SigningAccess { get; set; }

        /// <summary>Whether each received block was carried by a verified general-signing envelope.</summary>
        public bool AllBlocksSigned { get; set; }

        /// <summary>Authentication and encryption verified on every received block.</summary>
        public Security BlockSecurity { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSLongTransaction" /> class with the specified configuration.
        /// </summary>
        ///
        /// <param name="forCommand">The command whose multi-block transaction is being retained.</param>
        /// <param name="forData">The buffered transaction payload; its bytes are copied into a new buffer.</param>
        /// <param name="forTargets">Objects and attributes participating in the transaction.</param>
        public GXDLMSLongTransaction(ValueEventArgs[] forTargets, Command forCommand, GXByteBuffer forData)
        {
            targets = forTargets;
            command = forCommand;
            data = new GXByteBuffer();
            data.Set(forData.Data, forData.Position, forData.Size - forData.Position);
        }
    }
}
