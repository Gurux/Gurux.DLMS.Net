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
    /// <para>Records traffic and communication problems at the G3 power line link layer. Comparing readings over time helps reveal congestion or poor links.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, compare missing acknowledgements and checksum errors before and after repairing a noisy connection.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability in the supplied component help depends on the object version (version 0: attributes 1-10; version 1: attributes 1-10). Use the version-specific descriptions above where provided.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSG3PlcMacLayerCounters" />.</para>
    /// <para>COSEM interface class 90.</para>
    /// </remarks>
    public class GXDLMSG3PlcMacLayerCounters : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// <para>Counts data packets successfully sent.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute: 0x0101.
        /// <para>COSEM attribute 2 (TxDataPacketCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 TxDataPacketCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts data packets successfully received.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute: 0x0102.
        /// <para>COSEM attribute 3 (RxDataPacketCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 RxDataPacketCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts link management command packets successfully sent.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute: 0x0103.
        /// <para>COSEM attribute 4 (TxCmdPacketCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 TxCmdPacketCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts link management command packets successfully received.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute: 0x0104.
        /// <para>COSEM attribute 5 (RxCmdPacketCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 RxCmdPacketCount

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts attempts abandoned after reaching the channel access backoff limit.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute: 0x0105.
        /// <para>COSEM attribute 6 (CSMAFailCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 CSMAFailCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts unicast data transmissions for which the expected acknowledgement did not arrive.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute: 0x0106.
        /// <para>COSEM attribute 7 (CSMANoAckCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 CSMANoAckCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts received frames that failed the CRC integrity check.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute: 0x0109.
        /// <para>COSEM attribute 8 (BadCrcCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 BadCrcCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts broadcast data frames sent.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute: 0x0108.
        /// <para>COSEM attribute 9 (TxDataBroadcastCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 TxDataBroadcastCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts broadcast data frames successfully received.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute: 0x0107.
        /// <para>COSEM attribute 10 (RxDataBroadcastCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 RxDataBroadcastCount
        {
            get;
            set;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSG3PlcMacLayerCounters" /> class.
        /// </summary>
        public GXDLMSG3PlcMacLayerCounters()
        : this("0.0.29.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSG3PlcMacLayerCounters" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSG3PlcMacLayerCounters(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSG3PlcMacLayerCounters" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSG3PlcMacLayerCounters(string ln, ushort sn)
        : base(ObjectType.G3PlcMacLayerCounters, ln, sn)
        {
            Version = 1;
        }



        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, TxDataPacketCount, RxDataPacketCount, TxCmdPacketCount ,
           RxCmdPacketCount,  CSMAFailCount, CSMANoAckCount, BadCrcCount,TxDataBroadcastCount,  RxDataBroadcastCount};
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                TxDataPacketCount = RxDataPacketCount = TxCmdPacketCount = RxCmdPacketCount = CSMAFailCount = CSMANoAckCount = BadCrcCount = TxDataBroadcastCount = RxDataBroadcastCount = 0;
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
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
            //TxDataPacketCount
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //RxDataPacketCount
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //TxCmdPacketCount
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //RxCmdPacketCount
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //CSMAFailCount
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //CSMANoAckCount
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //BadCrcCount
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            //TxDataBroadcastCount
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //RxDataBroadcastCount
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "TxDataPacketCount", "RxDataPacketCount", "TxCmdPacketCount",
           "RxCmdPacketCount", " CSMAFailCount", "CSMANoAckCount", "BadCrcCount", "TxDataBroadcastCount", " RxDataBroadcastCount" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Reset" };
        }
        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 1;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 10;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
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
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                case 8:
                case 9:
                case 10:
                    ret = DataType.UInt32;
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
                    ret = TxDataPacketCount;
                    break;
                case 3:
                    ret = RxDataPacketCount;
                    break;
                case 4:
                    ret = TxCmdPacketCount;
                    break;
                case 5:
                    ret = RxCmdPacketCount;
                    break;
                case 6:
                    ret = CSMAFailCount;
                    break;
                case 7:
                    ret = CSMANoAckCount;
                    break;
                case 8:
                    ret = BadCrcCount;
                    break;
                case 9:
                    ret = TxDataBroadcastCount;
                    break;
                case 10:
                    ret = RxDataBroadcastCount;
                    break;
                default:
                    ret = null;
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
                    TxDataPacketCount = Convert.ToUInt32(e.Value);
                    break;
                case 3:
                    RxDataPacketCount = Convert.ToUInt32(e.Value);
                    break;
                case 4:
                    TxCmdPacketCount = Convert.ToUInt32(e.Value);
                    break;
                case 5:
                    RxCmdPacketCount = Convert.ToUInt32(e.Value);
                    break;
                case 6:
                    CSMAFailCount = Convert.ToUInt32(e.Value);
                    break;
                case 7:
                    CSMANoAckCount = Convert.ToUInt32(e.Value);
                    break;
                case 8:
                    BadCrcCount = Convert.ToUInt32(e.Value);
                    break;
                case 9:
                    TxDataBroadcastCount = Convert.ToUInt32(e.Value);
                    break;
                case 10:
                    RxDataBroadcastCount = Convert.ToUInt32(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            TxDataPacketCount = (UInt16)reader.ReadElementContentAsInt("TxDataPacketCount");
            RxDataPacketCount = (UInt16)reader.ReadElementContentAsInt("RxDataPacketCount");
            TxCmdPacketCount = (UInt16)reader.ReadElementContentAsInt("TxCmdPacketCount");
            RxCmdPacketCount = (UInt16)reader.ReadElementContentAsInt("RxCmdPacketCount");
            CSMAFailCount = (UInt16)reader.ReadElementContentAsInt("CSMAFailCount");
            CSMANoAckCount = (UInt16)reader.ReadElementContentAsInt("CSMANoAckCount");
            BadCrcCount = (UInt16)reader.ReadElementContentAsInt("BadCrcCount");
            TxDataBroadcastCount = (UInt16)reader.ReadElementContentAsInt("TxDataBroadcastCount");
            RxDataBroadcastCount = (UInt16)reader.ReadElementContentAsInt("RxDataBroadcastCount");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("TxDataPacketCount", TxDataPacketCount);
            writer.WriteElementString("RxDataPacketCount", RxDataPacketCount);
            writer.WriteElementString("TxCmdPacketCount", TxCmdPacketCount);
            writer.WriteElementString("RxCmdPacketCount", RxCmdPacketCount);
            writer.WriteElementString("CSMAFailCount", CSMAFailCount);
            writer.WriteElementString("CSMANoAckCount", CSMANoAckCount);
            writer.WriteElementString("BadCrcCount", BadCrcCount);
            writer.WriteElementString("TxDataBroadcastCount", TxDataBroadcastCount);
            writer.WriteElementString("RxDataBroadcastCount", RxDataBroadcastCount);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
