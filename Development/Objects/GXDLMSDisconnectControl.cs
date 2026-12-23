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
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>Disconnect control represents a supply switch and the rules governing disconnection and reconnection. It distinguishes the physical output from the control state.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to check whether supply is disconnected and whether reconnection requires a local action.</para>
    /// <para><b>Versions</b></para>
    /// <para>Versions 0 and 1 have the same attribute indexes. Version 2 adds manual disconnect and reconnect. Version 1 extends the available control modes; interpret the mode value according to the object version.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSDisconnectControl" />.</para>
    /// <para>COSEM interface class 70.</para>
    /// </remarks>
    public class GXDLMSDisconnectControl : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDisconnectControl" /> class.
        /// </summary>
        public GXDLMSDisconnectControl()
        : this("0.0.96.3.10.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDisconnectControl" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSDisconnectControl(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDisconnectControl" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSDisconnectControl(string ln, ushort sn)
        : base(ObjectType.DisconnectControl, ln, sn)
        {
            Version = 1;
        }

        /// <summary>
        /// <para>Shows whether the physical output is connected or disconnected.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Output state).</para>
        /// </remarks>
        [XmlIgnore()]
        public bool OutputState
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the control state, such as disconnected, connected or ready for reconnection.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Control state).</para>
        /// </remarks>
        [XmlIgnore()]
        public ControlState ControlState
        {
            get;
            set;
        }

        /// <summary>
        /// <para><b>Control mode (version 0)</b></para>
        /// <para>Selects modes 0-6, defining the allowed disconnection and reconnection transitions and the roles of remote, manual and local control.</para>
        /// <para><b>Control mode (version 1)</b></para>
        /// <para>Selects modes 0-7, defining the allowed disconnection and reconnection transitions. Mode 7 permits local or remote reconnection from ready for reconnection to connected, as well as manual reconnection.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Control mode).</para>
        /// </remarks>
        [XmlIgnore()]
        public ControlMode ControlMode
        {
            get;
            set;
        }

        /// <summary>
        /// Builds the request to invoke the remote disconnect action.
        /// <para>Remote disconnect.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] RemoteDisconnect(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0);
        }

        /// <summary>
        /// Builds the request to invoke the remote reconnect action.
        /// <para>Remote reconnect.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] RemoteReconnect(GXDLMSClient client)
        {
            return client.Method(this, 2, (sbyte)0);
        }

        /// <summary>Builds a version 2 manual disconnect request.</summary>
        public byte[][] ManualDisconnect(GXDLMSClient client)
        {
            if (Version < 2) throw new InvalidOperationException();
            return client.Method(this, 3, (sbyte)0);
        }

        /// <summary>Builds a version 2 manual reconnect request.</summary>
        public byte[][] ManualReconnect(GXDLMSClient client)
        {
            if (Version < 2) throw new InvalidOperationException();
            return client.Method(this, 4, (sbyte)0);
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, OutputState, ControlState, ControlMode };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            int action = e.Index;
            if (Version < 2 || action < 1 || action > 4)
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
            int mode = (int)ControlMode;
            int next = (int)ControlState;
            if (mode == 0)
                next = 1;
            else if (action == 1)
                next = 0;
            else if (action == 2 && next == 0)
                next = (mode == 2 || mode == 4 || mode == 7) ? 1 : 2;
            else if (action == 2 && next == 2 && mode == 7)
                next = 1;
            else if (action == 3 && next == 1 && (mode == 1 || mode == 2 || mode == 5))
                next = 2;
            else if (action == 4 && next == 2)
                next = 1;
            ControlState = (ControlState)next;
            OutputState = next == 1;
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
            //OutputState
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //ControlState
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //ControlMode
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             "Output State",
                             "Control State",
                             "Control Mode"
                            };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            if (Version >= 2) {
            return new string[] { "Remote disconnect", "Remote reconnect", "Manual disconnect", "Manual reconnect" };
        }
        return new string[] { "Remote disconnect", "Remote reconnect" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 2;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 4;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return Version >= 2 ? 4 : 2;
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
                return DataType.Boolean;
            }
            if (index == 3)
            {
                return DataType.Enum;
            }
            if (index == 4)
            {
                return DataType.Enum;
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
                return OutputState;
            }
            if (e.Index == 3)
            {
                return ControlState;
            }
            if (e.Index == 4)
            {
                return ControlMode;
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
                OutputState = Convert.ToBoolean(e.Value);
            }
            else if (e.Index == 3)
            {
                ControlState = (ControlState)Convert.ToInt32(e.Value);
            }
            else if (e.Index == 4)
            {
                ControlMode = (ControlMode)Convert.ToInt32(e.Value);
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            OutputState = reader.ReadElementContentAsInt("OutputState") != 0;
            ControlState = (ControlState)reader.ReadElementContentAsInt("ControlState");
            ControlMode = (ControlMode)reader.ReadElementContentAsInt("ControlMode");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("OutputState", OutputState);
            writer.WriteElementString("ControlState", (int)ControlState);
            writer.WriteElementString("ControlMode", (int)ControlMode);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
