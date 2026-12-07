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
    /// <para>Sets the communication speed of a wired M-Bus port acting as the master.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, select the speed required by the heat meters connected to a gateway.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSMBusMasterPortSetup" />.</para>
    /// <para>COSEM interface class 74.</para>
    /// </remarks>
    public class GXDLMSMBusMasterPortSetup : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusMasterPortSetup" /> class.
        /// </summary>
        public GXDLMSMBusMasterPortSetup()
        : base(ObjectType.MBusMasterPortSetup)
        {
            CommSpeed = BaudRate.Baudrate2400;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusMasterPortSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSMBusMasterPortSetup(string ln)
        : base(ObjectType.MBusMasterPortSetup, ln, 0)
        {
            CommSpeed = BaudRate.Baudrate2400;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusMasterPortSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSMBusMasterPortSetup(string ln, ushort sn)
        : base(ObjectType.MBusMasterPortSetup, ln, sn)
        {
            CommSpeed = BaudRate.Baudrate2400;
        }

        /// <summary>
        /// <para>Selects the baud rate used by the master port to communicate with attached M-Bus devices.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Comm Speed).</para>
        /// </remarks>
        [XmlIgnore()]
        public BaudRate CommSpeed
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, CommSpeed };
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
            //CommSpeed
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Comm Speed" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 2;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            if (index == 1)
            {
                return DataType.OctetString;
            }
            //CommSpeed
            if (index == 2)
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
                return CommSpeed;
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
                CommSpeed = (BaudRate)Convert.ToInt32(e.Value);
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            CommSpeed = (BaudRate)reader.ReadElementContentAsInt("CommSpeed");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("CommSpeed", ((int)CommSpeed), (int)BaudRate.Baudrate2400);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
