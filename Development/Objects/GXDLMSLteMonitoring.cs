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
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object reports LTE network timers and radio service quality.</para>
    /// <para>This object reports LTE network parameters and radio service quality, including LTE Cat M1 and narrowband IoT operation.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to investigate weak cellular coverage or understand a battery-powered meter's network sleep and wake timing.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability in the supplied component help depends on the object version (version 0: attributes 1-2; version 1: attributes 1-3). Use the version-specific descriptions above where provided.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSLteMonitoring" />.</para>
    /// <para>COSEM interface class 151.</para>
    /// </remarks>
    public class GXDLMSLteMonitoring : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSLteMonitoring" /> class.
        /// </summary>
        public GXDLMSLteMonitoring()
        : this("0.0.25.11.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSLteMonitoring" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSLteMonitoring(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSLteMonitoring" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSLteMonitoring(string ln, ushort sn)
        : base(ObjectType.LteMonitoring, ln, sn)
        {
            Version = 1;
            NetworkParameters = new GXLteNetworkParameters();
            QualityOfService = new GXLteQualityOfService();
        }

        /// <summary>
        /// <para><b>Quality of service (version 0)</b></para>
        /// <para>Reports network timers T3402 and T3412, received signal quality RSRQ, received signal strength RSRP and the minimum required reception level qRxlevMin.</para>
        /// <para><b>Network parameters (version 1)</b></para>
        /// <para>Reports network timers and parameters for power saving, extended paging and coverage, including T3402, T3412 extended, T3324, extended DRX, paging time window and qRxlevMin.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Quality of service).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXLteNetworkParameters NetworkParameters
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports radio quality RSRQ, received signal level RSRP, signal-to-noise information and the coverage enhancement mode.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Quality of service).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXLteQualityOfService QualityOfService
        {
            get;
            set;
        }


        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName,
            NetworkParameters,
            QualityOfService};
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
            //NetworkParameters
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            if (Version > 0)
            {
                //QualityOfService
                if (all || CanRead(3))
                {
                    attributes.Add(3);
                }
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {
                Internal.GXCommon.GetLogicalNameString(),
                "Network parameters",
                "Quality of service"};
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 1;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            if (Version == 0)
            {
                return 2;
            }
            return 3;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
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
                    return DataType.Structure;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            object ret = null;
            GXByteBuffer buff = new GXByteBuffer();
            switch (e.Index)
            {
                case 1:
                    ret = GXCommon.LogicalNameToBytes(LogicalName);
                    break;
                case 2:
                    buff.SetUInt8(DataType.Structure);
                    if (Version == 0)
                    {
                        GXCommon.SetObjectCount(5, buff);
                        GXCommon.SetData(settings, buff, DataType.UInt16, NetworkParameters.T3402);
                        GXCommon.SetData(settings, buff, DataType.UInt16, NetworkParameters.T3412);
                        GXCommon.SetData(settings, buff, DataType.UInt8, QualityOfService.SignalQuality);
                        GXCommon.SetData(settings, buff, DataType.UInt8, QualityOfService.SignalLevel);
                        GXCommon.SetData(settings, buff, DataType.Int8, NetworkParameters.QRxlevMinCE);
                    }
                    else
                    {
                        GXCommon.SetObjectCount(9, buff);
                        GXCommon.SetData(settings, buff, DataType.UInt16, NetworkParameters.T3402);
                        GXCommon.SetData(settings, buff, DataType.UInt16, NetworkParameters.T3412);
                        GXCommon.SetData(settings, buff, DataType.UInt32, NetworkParameters.T3412ext2);
                        GXCommon.SetData(settings, buff, DataType.UInt16, NetworkParameters.T3324);
                        GXCommon.SetData(settings, buff, DataType.UInt32, NetworkParameters.TeDRX);
                        GXCommon.SetData(settings, buff, DataType.UInt16, NetworkParameters.TPTW);
                        GXCommon.SetData(settings, buff, DataType.Int8, NetworkParameters.QRxlevMin);
                        GXCommon.SetData(settings, buff, DataType.Int8, NetworkParameters.QRxlevMinCE);
                        GXCommon.SetData(settings, buff, DataType.Int8, NetworkParameters.QRxLevMinCE1);
                    }
                    ret = buff.Array();
                    break;
                case 3:
                    if (Version == 0)
                    {
                        e.Error = ErrorCode.ReadWriteDenied;
                    }
                    else
                    {
                        buff.SetUInt8(DataType.Structure);
                        GXCommon.SetObjectCount(4, buff);
                        GXCommon.SetData(settings, buff, DataType.Int8, QualityOfService.SignalQuality);
                        GXCommon.SetData(settings, buff, DataType.Int8, QualityOfService.SignalLevel);
                        GXCommon.SetData(settings, buff, DataType.Int8, QualityOfService.SignalToNoiseRatio);
                        GXCommon.SetData(settings, buff, DataType.Enum, QualityOfService.CoverageEnhancement);
                        ret = buff.Array();
                    }
                    break;
                default:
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
                    {
                        GXStructure s = e.Value as GXStructure;
                        if (Version == 0)
                        {
                            NetworkParameters.T3402 = Convert.ToUInt16(s[0]);
                            NetworkParameters.T3412 = Convert.ToUInt16(s[1]);
                            QualityOfService.SignalQuality = Convert.ToSByte(s[2]);
                            QualityOfService.SignalLevel = Convert.ToSByte(s[3]);
                            QualityOfService.SignalToNoiseRatio = Convert.ToSByte(s[4]);
                        }
                        else
                        {
                            NetworkParameters.T3402 = Convert.ToUInt16(s[0]);
                            NetworkParameters.T3412 = Convert.ToUInt16(s[1]);
                            NetworkParameters.T3412ext2 = Convert.ToUInt32(s[2]);
                            NetworkParameters.T3324 = Convert.ToUInt16(s[3]);
                            NetworkParameters.TeDRX = Convert.ToUInt32(s[4]);
                            NetworkParameters.TPTW = Convert.ToUInt16(s[5]);
                            NetworkParameters.QRxlevMin = Convert.ToSByte(s[6]);
                            NetworkParameters.QRxlevMinCE = Convert.ToSByte(s[7]);
                            NetworkParameters.QRxLevMinCE1 = Convert.ToSByte(s[8]);
                        }
                    }
                    break;
                case 3:
                    if (Version == 0)
                    {
                        e.Error = ErrorCode.ReadWriteDenied;
                    }
                    else
                    {
                        GXStructure s = e.Value as GXStructure;
                        QualityOfService.SignalQuality = (sbyte)s[0];
                        QualityOfService.SignalLevel = (sbyte)s[1];
                        QualityOfService.SignalToNoiseRatio = (sbyte)s[2];
                        QualityOfService.CoverageEnhancement = (LteCoverageEnhancement)Convert.ToByte(s[3]);
                    }
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            NetworkParameters.T3402 = (UInt16)reader.ReadElementContentAsInt("T3402");
            NetworkParameters.T3412 = (UInt16)reader.ReadElementContentAsInt("T3412");
            NetworkParameters.T3412ext2 = (UInt32)reader.ReadElementContentAsInt("T3412ext2");
            NetworkParameters.T3324 = (UInt16)reader.ReadElementContentAsInt("T3324");
            NetworkParameters.TeDRX = (UInt32)reader.ReadElementContentAsInt("TeDRX");
            NetworkParameters.TPTW = (UInt16)reader.ReadElementContentAsInt("TPTW");
            NetworkParameters.QRxlevMin = (sbyte)reader.ReadElementContentAsInt("QRxlevMin");
            NetworkParameters.QRxlevMinCE = (sbyte)reader.ReadElementContentAsInt("QRxlevMinCE");
            NetworkParameters.QRxLevMinCE1 = (sbyte)reader.ReadElementContentAsInt("QRxLevMinCE1");
            QualityOfService.SignalQuality = (sbyte)reader.ReadElementContentAsInt("SignalQuality");
            QualityOfService.SignalLevel = (sbyte)reader.ReadElementContentAsInt("SignalLevel");
            QualityOfService.SignalToNoiseRatio = (sbyte)reader.ReadElementContentAsInt("SignalToNoiseRatio");
            QualityOfService.CoverageEnhancement = (LteCoverageEnhancement)reader.ReadElementContentAsInt("CoverageEnhancement");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("T3402", NetworkParameters.T3402);
            writer.WriteElementString("T3412", NetworkParameters.T3412);
            writer.WriteElementString("T3412ext2", NetworkParameters.T3412ext2);
            writer.WriteElementString("T3324", NetworkParameters.T3324);
            writer.WriteElementString("TeDRX", NetworkParameters.TeDRX);
            writer.WriteElementString("TPTW", NetworkParameters.TPTW);
            writer.WriteElementString("QRxlevMin", NetworkParameters.QRxlevMin);
            writer.WriteElementString("QRxlevMinCE", NetworkParameters.QRxlevMinCE);
            writer.WriteElementString("QRxLevMinCE1", NetworkParameters.QRxLevMinCE1);
            writer.WriteElementString("SignalQuality", QualityOfService.SignalQuality);
            writer.WriteElementString("SignalLevel", QualityOfService.SignalLevel);
            writer.WriteElementString("SignalToNoiseRatio", QualityOfService.SignalToNoiseRatio);
            writer.WriteElementString("CoverageEnhancement", (int)QualityOfService.CoverageEnhancement);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
