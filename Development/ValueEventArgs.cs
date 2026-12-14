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
using Gurux.DLMS.Objects;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS
{
    /// <summary>
    /// Provides the target, value and access status for a COSEM attribute or method operation.
    /// </summary>
    public class ValueEventArgs
    {
        /// <summary>
        /// Target COSEM object.
        /// </summary>
        public GXDLMSObject Target
        {
            get;
            private set;
        }

        /// <summary>
        /// DLMS server.
        /// </summary>
        internal GXDLMSServer Server
        {
            get;
            set;
        }

        /// <summary>
        /// Attribute index of queried object.
        /// </summary>
        public int Index
        {
            get;
            set;
        }

        /// <summary>
        /// object value
        /// </summary>
        public object Value
        {
            get;
            set;
        }

        /// <summary>
        /// Is request handled.
        /// </summary>
        public bool Handled
        {
            get;
            set;
        }

        /// <summary>
        /// Parameterised access selector.
        /// </summary>
        public int Selector
        {
            get;
            internal set;
        }

        /// <summary>
        /// Optional parameters.
        /// </summary>
        public object Parameters
        {
            get;
            internal set;
        }

        /// <summary>
        /// Occurred error.
        /// </summary>
        public ErrorCode Error
        {
            get;
            set;
        }

        /// <summary>
        /// Is user updating the value.
        /// </summary>
        /// <remarks>
        /// This is used example with register object. Scaler is not used if user is updating the value.
        /// </remarks>
        public bool User
        {
            get;
            set;
        }

        /// <summary>
        /// Is action. This is reserved for internal use.
        /// </summary>
        internal bool action;

        // Set only by autonomous server scheduling, never by client request decoding.
        internal bool Internal;

        /// <summary>
        /// DLMS settings.
        /// </summary>
        public GXDLMSSettings Settings
        {
            get;
            private set;
        }

        /// <summary>
        /// Is value max PDU size skipped when converting data to bytes.
        /// </summary>
        public bool SkipMaxPduSize
        {
            get;
            set;
        }

        /// <summary>
        /// Is reply handled as byte array or octet string.
        /// </summary>
        public bool ByteArray
        {
            get;
            set;
        }


        /// <summary>
        /// Row to PDU is used with Profile Generic to tell how many rows are fit to one PDU.
        /// </summary>
        public UInt16 RowToPdu
        {
            get;
            set;
        }

        /// <summary>
        /// Rows begin index.
        /// </summary>
        public UInt32 RowBeginIndex
        {
            get;
            set;
        }

        /// <summary>
        /// Rows end index.
        /// </summary>
        public UInt32 RowEndIndex
        {
            get;
            set;
        }

        ///<summary>
        /// Received invoke ID.
        ///</summary>
        public UInt32 InvokeId
        {
            get;
            set;
        }

        /// <summary>The verified protection of the request that initiated the operation.</summary>
        internal Command CipheredCommand { get; set; }

        /// <summary>Signing requirements inherited by continuations or nested operations.</summary>
        internal int SigningAccess { get; set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValueEventArgs" /> class with the specified configuration.
        /// </summary>
        internal ValueEventArgs(GXDLMSServer server, GXDLMSObject target, int index, int selector, object parameters)
        {
            Server = server;
            Settings = server == null ? null : server.Settings;
            Target = target;
            Index = (byte)index;
            Selector = selector;
            Parameters = parameters;
        }


        /// <summary>
        /// Initializes a new instance of the <see cref="ValueEventArgs" /> class with the specified configuration.
        /// </summary>
        internal ValueEventArgs(GXDLMSSettings settings, GXDLMSObject target, int index, int selector, object parameters)
        {
            Settings = settings;
            Target = target;
            Index = (byte)index;
            Selector = selector;
            Parameters = parameters;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ValueEventArgs" /> class with the specified configuration.
        /// </summary>
        /// <param name="target">Target COSEM object.</param>
        /// <param name="index">One-based attribute or row index.</param>
        /// <param name="selector">Selective access selector.</param>
        /// <param name="parameters">Selective access parameters.</param>
        public ValueEventArgs(GXDLMSObject target, int index, int selector, object parameters)
        {
            Target = target;
            Index = (byte)index;
            Selector = selector;
            Parameters = parameters;
        }
    }
}
