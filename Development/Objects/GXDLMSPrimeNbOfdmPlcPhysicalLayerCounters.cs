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
    /// <para>Records corrupted bursts and queue overflows in the PRIME physical layer.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, distinguish electrical noise from queue overload by comparing CRC errors with dropped data counts.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSPrimeNbOfdmPlcPhysicalLayerCounters" />.</para>
    /// <para>COSEM interface class 81.</para>
    /// </remarks>
    public class GXDLMSPrimeNbOfdmPlcPhysicalLayerCounters : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcPhysicalLayerCounters" /> class.
        /// </summary>
        public GXDLMSPrimeNbOfdmPlcPhysicalLayerCounters()
        : this("0.0.28.1.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcPhysicalLayerCounters" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSPrimeNbOfdmPlcPhysicalLayerCounters(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcPhysicalLayerCounters" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSPrimeNbOfdmPlcPhysicalLayerCounters(string ln, ushort sn)
        : base(ObjectType.PrimeNbOfdmPlcPhysicalLayerCounters, ln, sn)
        {
        }

        /// <summary>
        /// <para>Counts received bursts whose CRC integrity check failed.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (CrcIncorrectCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 CrcIncorrectCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts bursts whose CRC passed but whose physical header contained an invalid protocol value, revealing an error missed by the CRC.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (CrcFailedCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 CrcFailedCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts occasions when the transmit queue was full and new or queued data had to be discarded.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (TxDropCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 TxDropCount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts occasions when the receive queue was full and newly received or queued data had to be discarded.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (RxDropCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 RxDropCount
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, CrcIncorrectCount, CrcFailedCount, TxDropCount, RxDropCount };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                CrcIncorrectCount = CrcFailedCount = TxDropCount = RxDropCount = 0;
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
            //CrcIncorrectCount
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //CrcFailedCount
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //TxDropCount
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //RxDropCount
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "CrcIncorrectCount", "CrcFailedCount", "TxDropCount", "RxDropCount" };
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
            return 5;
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
                    return DataType.UInt16;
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
                    return CrcIncorrectCount;
                case 3:
                    return CrcFailedCount;
                case 4:
                    return TxDropCount;
                case 5:
                    return RxDropCount;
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
                    CrcIncorrectCount = Convert.ToUInt16(e.Value);
                    break;
                case 3:
                    CrcFailedCount = Convert.ToUInt16(e.Value);
                    break;
                case 4:
                    TxDropCount = Convert.ToUInt16(e.Value);
                    break;
                case 5:
                    RxDropCount = Convert.ToUInt16(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            CrcIncorrectCount = (UInt16)reader.ReadElementContentAsInt("CrcIncorrectCount");
            CrcFailedCount = (UInt16)reader.ReadElementContentAsInt("CrcFailedCount");
            TxDropCount = (UInt16)reader.ReadElementContentAsInt("TxDropCount");
            RxDropCount = (UInt16)reader.ReadElementContentAsInt("RxDropCount");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("CrcIncorrectCount", CrcIncorrectCount);
            writer.WriteElementString("CrcFailedCount", CrcFailedCount);
            writer.WriteElementString("TxDropCount", TxDropCount);
            writer.WriteElementString("RxDropCount", RxDropCount);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
