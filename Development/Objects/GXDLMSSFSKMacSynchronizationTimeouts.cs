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
    /// <para>Configures when an S-FSK device selects an initiator or abandons an inactive or invalid connection.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, set a recovery timeout so a meter eventually searches again when its concentrator stops communicating.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSSFSKMacSynchronizationTimeouts" />.</para>
    /// <para>COSEM interface class 52.</para>
    /// </remarks>
    public class GXDLMSSFSKMacSynchronizationTimeouts : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSFSKMacSynchronizationTimeouts" /> class.
        /// </summary>
        public GXDLMSSFSKMacSynchronizationTimeouts()
        : this("0.0.26.2.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSFSKMacSynchronizationTimeouts" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSSFSKMacSynchronizationTimeouts(string ln)
        : base(ObjectType.SFSKMacSynchronizationTimeouts, ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSFSKMacSynchronizationTimeouts" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSSFSKMacSynchronizationTimeouts(string ln, ushort sn)
        : base(ObjectType.SFSKMacSynchronizationTimeouts, ln, sn)
        {
        }

        /// <summary>
        /// <para>Sets how many seconds the device searches before selecting the initiator with the strongest signal. Zero disables this timed search feature.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (SearchInitiatorTimeout).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 SearchInitiatorTimeout
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how many seconds a newly detected physical frame may remain unconfirmed by a valid MAC frame before synchronisation is lost.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (SynchronizationConfirmationTimeout).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 SynchronizationConfirmationTimeout
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how many minutes the device may remain without an individually addressed message before returning to its unconfigured state.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (TimeOutNotAddressed).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 TimeOutNotAddressed
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how many seconds the device may remain without a correctly formed MAC frame before losing frame synchronisation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (TimeOutFrameNotOK).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 TimeOutFrameNotOK
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, SearchInitiatorTimeout, SynchronizationConfirmationTimeout, TimeOutNotAddressed, TimeOutFrameNotOK };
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
            //SearchInitiatorTimeout
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //SynchronizationConfirmationTimeout
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //TimeOutNotAddressed
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //TimeOutFrameNotOK
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "SearchInitiatorTimeout", "SynchronizationConfirmationTimeout", "TimeOutNotAddressed", "TimeOutFrameNotOK" };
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
            return 5;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            DataType ret;
            switch (index)
            {
                case 1:
                    ret = DataType.OctetString;
                    break;
                case 2:
                    ret = DataType.UInt16;
                    break;
                case 3:
                    ret = DataType.UInt16;
                    break;
                case 4:
                    ret = DataType.UInt16;
                    break;
                case 5:
                    ret = DataType.UInt16;
                    break;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
            return ret;
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            object ret;
            switch (e.Index)
            {
                case 1:
                    ret = GXCommon.LogicalNameToBytes(LogicalName);
                    break;
                case 2:
                    ret = SearchInitiatorTimeout;
                    break;
                case 3:
                    ret = SynchronizationConfirmationTimeout;
                    break;
                case 4:
                    ret = TimeOutNotAddressed;
                    break;
                case 5:
                    ret = TimeOutFrameNotOK;
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    ret = null;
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
                    SearchInitiatorTimeout = (ushort)e.Value;
                    break;
                case 3:
                    SynchronizationConfirmationTimeout = (ushort)e.Value;
                    break;
                case 4:
                    TimeOutNotAddressed = (ushort)e.Value;
                    break;
                case 5:
                    TimeOutFrameNotOK = (ushort)e.Value;
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            SearchInitiatorTimeout = (UInt16)reader.ReadElementContentAsInt("SearchInitiatorTimeout");
            SynchronizationConfirmationTimeout = (UInt16)reader.ReadElementContentAsInt("SynchronizationConfirmationTimeout");
            TimeOutNotAddressed = (UInt16)reader.ReadElementContentAsInt("TimeOutNotAddressed");
            TimeOutFrameNotOK = (UInt16)reader.ReadElementContentAsInt("TimeOutFrameNotOK");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("SearchInitiatorTimeout", SearchInitiatorTimeout);
            writer.WriteElementString("SynchronizationConfirmationTimeout", SynchronizationConfirmationTimeout);
            writer.WriteElementString("TimeOutNotAddressed", TimeOutNotAddressed);
            writer.WriteElementString("TimeOutFrameNotOK", TimeOutFrameNotOK);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
