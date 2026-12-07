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
    /// <para>Records successful traffic and channel access problems in the PRIME link layer.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, inspect busy channel and access failure counts to investigate congestion.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSPrimeNbOfdmPlcMacCounters" />.</para>
    /// <para>COSEM interface class 84.</para>
    /// </remarks>
    public class GXDLMSPrimeNbOfdmPlcMacCounters : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcMacCounters" /> class.
        /// </summary>
        public GXDLMSPrimeNbOfdmPlcMacCounters()
        : this("0.0.28.4.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcMacCounters" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSPrimeNbOfdmPlcMacCounters(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcMacCounters" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSPrimeNbOfdmPlcMacCounters(string ln, ushort sn)
        : base(ObjectType.PrimeNbOfdmPlcMacCounters, ln, sn)
        {
        }

        /// <summary>
        /// <para>Counts data packets successfully transmitted.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (TxDataPktCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 TxDataPktCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts data packets successfully received.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (RxDataPktCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 RxDataPktCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts link control packets successfully transmitted.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (TxCtrlPktCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 TxCtrlPktCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts link control packets successfully received.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (RxCtrlPktCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 RxCtrlPktCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts transmission requests that failed to gain channel access after the permitted attempts.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (CsmaFailCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 CsmaFailCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts channel access attempts that found the channel busy.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (CsmaChBusyCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 CsmaChBusyCount
        {
            get;
            set;
        }

        /// <summary>
        /// Reset all counters.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0);
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, TxDataPktCount, RxDataPktCount, TxCtrlPktCount, RxCtrlPktCount, CsmaFailCount, CsmaChBusyCount };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                TxDataPktCount = RxDataPktCount = TxCtrlPktCount = RxCtrlPktCount = CsmaFailCount = CsmaChBusyCount = 0;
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
            //TxDataPktCount
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //RxDataPktCount
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //TxCtrlPktCount
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //RxCtrlPktCount
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //CsmaFailCount
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //CsmaChBusyCount
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "TxDataPktCount", "RxDataPktCount", "TxCtrlPktCount",
                "RxCtrlPktCount", "CsmaFailCount", "CsmaChBusyCount" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Reset" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 7;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            switch (index)
            {
                case 1:
                    return DataType.OctetString;
                case 2:
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                    return DataType.UInt32;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    return TxDataPktCount;
                case 3:
                    return RxDataPktCount;
                case 4:
                    return TxCtrlPktCount;
                case 5:
                    return RxCtrlPktCount;
                case 6:
                    return CsmaFailCount;
                case 7:
                    return CsmaChBusyCount;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return null;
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
                    TxDataPktCount = Convert.ToUInt32(e.Value);
                    break;
                case 3:
                    RxDataPktCount = Convert.ToUInt32(e.Value);
                    break;
                case 4:
                    TxCtrlPktCount = Convert.ToUInt32(e.Value);
                    break;
                case 5:
                    RxCtrlPktCount = Convert.ToUInt32(e.Value);
                    break;
                case 6:
                    CsmaFailCount = Convert.ToUInt32(e.Value);
                    break;
                case 7:
                    CsmaChBusyCount = Convert.ToUInt32(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            TxDataPktCount = (UInt32)reader.ReadElementContentAsLong("TxDataPktCount");
            RxDataPktCount = (UInt32)reader.ReadElementContentAsLong("RxDataPktCount");
            TxCtrlPktCount = (UInt32)reader.ReadElementContentAsLong("TxCtrlPktCount");
            RxCtrlPktCount = (UInt32)reader.ReadElementContentAsLong("RxCtrlPktCount");
            CsmaFailCount = (UInt32)reader.ReadElementContentAsLong("CsmaFailCount");
            CsmaChBusyCount = (UInt32)reader.ReadElementContentAsLong("CsmaChBusyCount");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("TxDataPktCount", TxDataPktCount);
            writer.WriteElementString("RxDataPktCount", RxDataPktCount);
            writer.WriteElementString("TxCtrlPktCount", TxCtrlPktCount);
            writer.WriteElementString("RxCtrlPktCount", RxCtrlPktCount);
            writer.WriteElementString("CsmaFailCount", CsmaFailCount);
            writer.WriteElementString("CsmaChBusyCount", CsmaChBusyCount);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
