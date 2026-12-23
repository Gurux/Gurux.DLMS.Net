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
using System.Globalization;
using System.Linq;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>Configures hybrid RF route metrics and exposes version-dependent route and blacklist tables.</summary>
    public class GXDLMSG3PlcHybrid6LoWPANAdaptationLayerSetup : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>Hybrid routes, including the next-hop medium and version-dependent router indication.</summary>
        [XmlIgnore]
        public GXDLMSHybridRoutingTable[] AdpRoutingTable { get; set; }

        /// <summary>Blacklisted hybrid neighbours, their remaining valid times, and their communication media.</summary>
        [XmlIgnore]
        public GXDLMSHybridBlacklistEntry[] AdpBlacklistTable { get; set; }

        /// <summary>RF link quality below which a neighbour link is considered unreliable.</summary>
        [XmlIgnore]
        public byte AdpLowLqiValueRf { get; set; }

        /// <summary>RF link quality above which a neighbour link is considered reliable.</summary>
        [XmlIgnore]
        public byte AdpHighLqiValueRf { get; set; }

        /// <summary>RF routing metric weights for link quality, hops, route load, and duty cycle.</summary>
        [XmlIgnore]
        public GXDLMSHybridRoutingConfiguration[] AdpRoutingConfigurationRf { get; set; }

        /// <summary>Whether a failed transmission may be retried using the backup communication medium.</summary>
        [XmlIgnore]
        public bool AdpUseBackupMedia { get; set; }

        /// <summary>RF link quality below which a neighbour link is considered weak.</summary>
        [XmlIgnore]
        public byte AdpWeakLqiValueRf { get; set; }

        /// <summary>Low RF LQI threshold used to schedule broadcasts and select redundancy neighbours.</summary>
        [XmlIgnore]
        public byte AdpTrickleLqiThresholdLowRf { get; set; }

        /// <summary>RREQ retransmission delay for low-quality RF links, in milliseconds.</summary>
        [XmlIgnore]
        public ushort AdpDelayLowLqiRf { get; set; }

        /// <summary>RREQ retransmission delay for high-quality RF links, in milliseconds.</summary>
        [XmlIgnore]
        public ushort AdpDelayHighLqiRf { get; set; }

        /// <summary>RREQ retransmission jitter setting for low-quality RF links.</summary>
        [XmlIgnore]
        public byte AdpRreqJitterLowLqiRf { get; set; }

        /// <summary>RREQ retransmission jitter setting for high-quality RF links.</summary>
        [XmlIgnore]
        public byte AdpRreqJitterHighLqiRf { get; set; }

        /// <summary>RF cluster trickle interval, in milliseconds.</summary>
        [XmlIgnore]
        public ushort AdpClusterTrickleIRf { get; set; }

        /// <summary>RF cluster trickle redundancy constant.</summary>
        [XmlIgnore]
        public byte AdpClusterTrickleKRf { get; set; }

        /// <summary>Minimum RF link quality required for membership in the same cluster.</summary>
        [XmlIgnore]
        public byte AdpClusterMinLqiRf { get; set; }

        /// <summary>Whether last-gasp operation is enabled after loss of AC power.</summary>
        [XmlIgnore]
        public bool AdpLastGasp { get; set; }

        /// <summary>Interval between neighbour probing operations, in minutes; zero disables probing.</summary>
        [XmlIgnore]
        public byte AdpProbingInterval { get; set; }

        /// <summary>High RF LQI threshold used to increment the trickle counter.</summary>
        [XmlIgnore]
        public byte AdpTrickleLqiThresholdHighRf { get; set; }

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSG3PlcHybrid6LoWPANAdaptationLayerSetup() : this("0.0.29.5.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        public GXDLMSG3PlcHybrid6LoWPANAdaptationLayerSetup(string ln) : this(ln, 0)
        {
        }

        /// <summary>Initializes a logical-name or short-name instance.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        /// <param name="sn">Base short name, or zero for logical-name referencing.</param>
        public GXDLMSG3PlcHybrid6LoWPANAdaptationLayerSetup(string ln, ushort sn) : base(ObjectType.G3PlcHybrid6LoWPANAdaptationLayerSetup, ln, sn)
        {
            Version = 1;
            AdpRoutingTable = [];
            AdpBlacklistTable = [];
            AdpLowLqiValueRf = 75;
            AdpHighLqiValueRf = 150;
            AdpRoutingConfigurationRf = [];
            AdpUseBackupMedia = true;
            AdpWeakLqiValueRf = 85;
            AdpTrickleLqiThresholdLowRf = 85;
            AdpDelayLowLqiRf = 1500;
            AdpDelayHighLqiRf = 300;
            AdpRreqJitterLowLqiRf = 60;
            AdpRreqJitterHighLqiRf = 180;
            AdpClusterTrickleKRf = 3;
            AdpClusterMinLqiRf = 90;
            AdpProbingInterval = 0;
            AdpTrickleLqiThresholdHighRf = 95;
        }

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            if (Version == 0)
            {
                return [LogicalName, AdpRoutingTable, AdpBlacklistTable, AdpLowLqiValueRf, AdpHighLqiValueRf, AdpRoutingConfigurationRf, AdpUseBackupMedia];
            }

            return [LogicalName, AdpRoutingTable, AdpBlacklistTable, AdpLowLqiValueRf, AdpHighLqiValueRf, AdpRoutingConfigurationRf, AdpUseBackupMedia, AdpWeakLqiValueRf, AdpTrickleLqiThresholdLowRf, AdpDelayLowLqiRf, AdpDelayHighLqiRf, AdpRreqJitterLowLqiRf, AdpRreqJitterHighLqiRf, AdpClusterTrickleIRf, AdpClusterTrickleKRf, AdpClusterMinLqiRf, AdpLastGasp, AdpProbingInterval, AdpTrickleLqiThresholdHighRf];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 1;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return Version == 0 ? 7 : 19;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> indices = [];
            for (int index = 1; index <= ((IGXDLMSBase)this).GetAttributeCount(); ++index)
            {
                if (all || (index == 1 ? string.IsNullOrEmpty(LogicalName) : CanRead(index)))
                {
                    indices.Add(index);
                }
            }
            return [.. indices];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            if (Version == 0)
            {
                return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemPlcAdpRoutingTable, Properties.Resources.CosemPlcAdpBlacklistTable, Properties.Resources.CosemPlcAdpLowLqiValueRf, Properties.Resources.CosemPlcAdpHighLqiValueRf, Properties.Resources.CosemPlcAdpRoutingConfigurationRf, Properties.Resources.CosemPlcAdpUseBackupMedia];
            }

            return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemPlcAdpRoutingTable, Properties.Resources.CosemPlcAdpBlacklistTable, Properties.Resources.CosemPlcAdpLowLqiValueRf, Properties.Resources.CosemPlcAdpHighLqiValueRf, Properties.Resources.CosemPlcAdpRoutingConfigurationRf, Properties.Resources.CosemPlcAdpUseBackupMedia, Properties.Resources.CosemPlcAdpWeakLqiValueRf, Properties.Resources.CosemPlcAdpTrickleLqiThresholdLowRf, Properties.Resources.CosemPlcAdpDelayLowLqiRf, Properties.Resources.CosemPlcAdpDelayHighLqiRf, Properties.Resources.CosemPlcAdpRreqJitterLowLqiRf, Properties.Resources.CosemPlcAdpRreqJitterHighLqiRf, Properties.Resources.CosemPlcAdpClusterTrickleIRf, Properties.Resources.CosemPlcAdpClusterTrickleKRf, Properties.Resources.CosemPlcAdpClusterMinLqiRf, Properties.Resources.CosemPlcAdpLastGasp, Properties.Resources.CosemPlcAdpProbingInterval, Properties.Resources.CosemPlcAdpTrickleLqiThresholdHighRf];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [];
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentOutOfRangeException">The attribute is not supported by this object version.</exception>
        public override DataType GetDataType(int index)
        {
            if (index < 1 || index > ((IGXDLMSBase)this).GetAttributeCount())
            {
                throw new ArgumentOutOfRangeException(nameof(index), Properties.Resources.CosemPlcInvalidAttributeIndex);
            }
            return index switch
            {
                1 => DataType.OctetString,
                2 => DataType.Array,
                3 => DataType.Array,
                4 => DataType.UInt8,
                5 => DataType.UInt8,
                6 => DataType.Array,
                7 => DataType.Boolean,
                8 => DataType.UInt8,
                9 => DataType.UInt8,
                10 => DataType.UInt16,
                11 => DataType.UInt16,
                12 => DataType.UInt8,
                13 => DataType.UInt8,
                14 => DataType.UInt16,
                15 => DataType.UInt8,
                16 => DataType.UInt8,
                17 => DataType.Boolean,
                18 => DataType.UInt8,
                19 => DataType.UInt8,
                _ => throw new ArgumentOutOfRangeException(nameof(index), Properties.Resources.CosemPlcInvalidAttributeIndex),
            };
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > ((IGXDLMSBase)this).GetAttributeCount())
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
            switch (e.Index)
            {
                case 1: return GXCommon.LogicalNameToBytes(LogicalName);
                case 2: e.ByteArray = true; return EncodeAdpRoutingTable(settings, AdpRoutingTable);
                case 3: e.ByteArray = true; return EncodeAdpBlacklistTable(settings, AdpBlacklistTable);
                case 4: return AdpLowLqiValueRf;
                case 5: return AdpHighLqiValueRf;
                case 6: e.ByteArray = true; return EncodeAdpRoutingConfigurationRf(settings, AdpRoutingConfigurationRf);
                case 7: return AdpUseBackupMedia;
                case 8: return AdpWeakLqiValueRf;
                case 9: return AdpTrickleLqiThresholdLowRf;
                case 10: return AdpDelayLowLqiRf;
                case 11: return AdpDelayHighLqiRf;
                case 12: return AdpRreqJitterLowLqiRf;
                case 13: return AdpRreqJitterHighLqiRf;
                case 14: return AdpClusterTrickleIRf;
                case 15: return AdpClusterTrickleKRf;
                case 16: return AdpClusterMinLqiRf;
                case 17: return AdpLastGasp;
                case 18: return AdpProbingInterval;
                case 19: return AdpTrickleLqiThresholdHighRf;
                default: e.Error = ErrorCode.ReadWriteDenied; return null;
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > ((IGXDLMSBase)this).GetAttributeCount())
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return;
            }
            switch (e.Index)
            {
                case 1: LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2:
                    {
                        List<GXDLMSHybridRoutingTable> entries = [];
                        if (e.Value != null)
                        {
                            foreach (object value in (IEnumerable<object>)e.Value)
                            {
                                IList<object> row = value is IList<object> list ? list : [.. (IEnumerable<object>)value];
                                if (row.Count != (Version == 0 ? 7 : 8))
                                {
                                    e.Error = ErrorCode.UnmatchedType;
                                    return;
                                }
                                GXDLMSHybridRoutingTable entry = new();
                                entry.DestinationAddress = Convert.ToUInt16(row[0], CultureInfo.InvariantCulture);
                                entry.NextHopAddress = Convert.ToUInt16(row[1], CultureInfo.InvariantCulture);
                                entry.RouteCost = Convert.ToUInt16(row[2], CultureInfo.InvariantCulture);
                                entry.HopCount = Convert.ToByte(row[3], CultureInfo.InvariantCulture);
                                entry.WeakLinkCount = Convert.ToByte(row[4], CultureInfo.InvariantCulture);
                                entry.ValidTime = Convert.ToUInt16(row[5], CultureInfo.InvariantCulture);
                                entry.MediaType = (HybridPlcMediaType)Convert.ToByte(row[6], CultureInfo.InvariantCulture);
                                if (Version > 0)
                                {
                                    entry.IsRouter = Convert.ToBoolean(row[7], CultureInfo.InvariantCulture);
                                }
                                entries.Add(entry);
                            }
                        }
                        AdpRoutingTable = [.. entries];
                        break;
                    }
                case 3:
                    {
                        List<GXDLMSHybridBlacklistEntry> entries = [];
                        if (e.Value != null)
                        {
                            foreach (object value in (IEnumerable<object>)e.Value)
                            {
                                IList<object> row = value is IList<object> list ? list : [.. (IEnumerable<object>)value];
                                if (row.Count != 3)
                                {
                                    e.Error = ErrorCode.UnmatchedType;
                                    return;
                                }
                                GXDLMSHybridBlacklistEntry entry = new();
                                entry.BlacklistedNeighbourAddress = Convert.ToUInt16(row[0], CultureInfo.InvariantCulture);
                                entry.ValidTime = Convert.ToUInt16(row[1], CultureInfo.InvariantCulture);
                                entry.MediaType = (HybridPlcMediaType)Convert.ToByte(row[2], CultureInfo.InvariantCulture);
                                entries.Add(entry);
                            }
                        }
                        AdpBlacklistTable = [.. entries];
                        break;
                    }
                case 4: AdpLowLqiValueRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 5: AdpHighLqiValueRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 6:
                    {
                        List<GXDLMSHybridRoutingConfiguration> entries = [];
                        if (e.Value != null)
                        {
                            foreach (object value in (IEnumerable<object>)e.Value)
                            {
                                IList<object> row = value is IList<object> list ? list : [.. (IEnumerable<object>)value];
                                if (row.Count != 4)
                                {
                                    e.Error = ErrorCode.UnmatchedType;
                                    return;
                                }
                                GXDLMSHybridRoutingConfiguration entry = new();
                                entry.Kq = Convert.ToByte(row[0], CultureInfo.InvariantCulture);
                                entry.Kh = Convert.ToByte(row[1], CultureInfo.InvariantCulture);
                                entry.Krt = Convert.ToByte(row[2], CultureInfo.InvariantCulture);
                                entry.Kdc = Convert.ToByte(row[3], CultureInfo.InvariantCulture);
                                entries.Add(entry);
                            }
                        }
                        AdpRoutingConfigurationRf = [.. entries];
                        break;
                    }
                case 7: AdpUseBackupMedia = Convert.ToBoolean(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 8: AdpWeakLqiValueRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 9: AdpTrickleLqiThresholdLowRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 10: AdpDelayLowLqiRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 11: AdpDelayHighLqiRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 12: AdpRreqJitterLowLqiRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 13: AdpRreqJitterHighLqiRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 14: AdpClusterTrickleIRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 15: AdpClusterTrickleKRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 16: AdpClusterMinLqiRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 17: AdpLastGasp = Convert.ToBoolean(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 18: AdpProbingInterval = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 19: AdpTrickleLqiThresholdHighRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                default: e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>Encodes the typed AdpRoutingTable rows as an A-XDR array of structures.</summary>
        /// <param name="settings">Protocol settings used by the A-XDR encoder.</param>
        /// <param name="entries">Rows to serialize; null represents an empty array.</param>
        /// <returns>Complete A-XDR array including its type tag.</returns>
        private byte[] EncodeAdpRoutingTable(GXDLMSSettings settings, GXDLMSHybridRoutingTable[] entries)
        {
            GXByteBuffer data = new();
            data.SetUInt8(DataType.Array);
            GXCommon.SetObjectCount(entries == null ? 0 : entries.Length, data);
            if (entries != null)
            {
                foreach (GXDLMSHybridRoutingTable entry in entries)
                {
                    data.SetUInt8(DataType.Structure);
                    GXCommon.SetObjectCount(Version == 0 ? 7 : 8, data);
                    GXCommon.SetData(settings, data, DataType.UInt16, entry.DestinationAddress);
                    GXCommon.SetData(settings, data, DataType.UInt16, entry.NextHopAddress);
                    GXCommon.SetData(settings, data, DataType.UInt16, entry.RouteCost);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.HopCount);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.WeakLinkCount);
                    GXCommon.SetData(settings, data, DataType.UInt16, entry.ValidTime);
                    GXCommon.SetData(settings, data, DataType.Enum, entry.MediaType);
                    if (Version > 0)
                    {
                        GXCommon.SetData(settings, data, DataType.Boolean, entry.IsRouter);
                    }
                }
            }
            return data.Array();
        }

        /// <summary>Encodes the typed AdpBlacklistTable rows as an A-XDR array of structures.</summary>
        /// <param name="settings">Protocol settings used by the A-XDR encoder.</param>
        /// <param name="entries">Rows to serialize; null represents an empty array.</param>
        /// <returns>Complete A-XDR array including its type tag.</returns>
        private byte[] EncodeAdpBlacklistTable(GXDLMSSettings settings, GXDLMSHybridBlacklistEntry[] entries)
        {
            GXByteBuffer data = new();
            data.SetUInt8(DataType.Array);
            GXCommon.SetObjectCount(entries == null ? 0 : entries.Length, data);
            if (entries != null)
            {
                foreach (GXDLMSHybridBlacklistEntry entry in entries)
                {
                    data.SetUInt8(DataType.Structure);
                    GXCommon.SetObjectCount(3, data);
                    GXCommon.SetData(settings, data, DataType.UInt16, entry.BlacklistedNeighbourAddress);
                    GXCommon.SetData(settings, data, DataType.UInt16, entry.ValidTime);
                    GXCommon.SetData(settings, data, DataType.Enum, entry.MediaType);
                }
            }
            return data.Array();
        }

        /// <summary>Encodes the typed AdpRoutingConfigurationRf rows as an A-XDR array of structures.</summary>
        /// <param name="settings">Protocol settings used by the A-XDR encoder.</param>
        /// <param name="entries">Rows to serialize; null represents an empty array.</param>
        /// <returns>Complete A-XDR array including its type tag.</returns>
        private byte[] EncodeAdpRoutingConfigurationRf(GXDLMSSettings settings, GXDLMSHybridRoutingConfiguration[] entries)
        {
            GXByteBuffer data = new();
            data.SetUInt8(DataType.Array);
            GXCommon.SetObjectCount(entries == null ? 0 : entries.Length, data);
            if (entries != null)
            {
                foreach (GXDLMSHybridRoutingConfiguration entry in entries)
                {
                    data.SetUInt8(DataType.Structure);
                    GXCommon.SetObjectCount(4, data);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.Kq);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.Kh);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.Krt);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.Kdc);
                }
            }
            return data.Array();
        }

        /// <inheritdoc/>
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            List<GXDLMSHybridRoutingTable> adpRoutingTable = [];
            if (reader.IsStartElement("AdpRoutingTable", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSHybridRoutingTable entry = new();
                    entry.DestinationAddress = (ushort)reader.ReadElementContentAsInt("DestinationAddress");
                    entry.NextHopAddress = (ushort)reader.ReadElementContentAsInt("NextHopAddress");
                    entry.RouteCost = (ushort)reader.ReadElementContentAsInt("RouteCost");
                    entry.HopCount = (byte)reader.ReadElementContentAsInt("HopCount");
                    entry.WeakLinkCount = (byte)reader.ReadElementContentAsInt("WeakLinkCount");
                    entry.ValidTime = (ushort)reader.ReadElementContentAsInt("ValidTime");
                    entry.MediaType = (HybridPlcMediaType)reader.ReadElementContentAsInt("MediaType");
                    if (Version > 0)
                    {
                        entry.IsRouter = reader.ReadElementContentAsInt("IsRouter") != 0;
                    }
                    adpRoutingTable.Add(entry);
                }
                reader.ReadEndElement("AdpRoutingTable");
            }
            AdpRoutingTable = [.. adpRoutingTable];
            List<GXDLMSHybridBlacklistEntry> adpBlacklistTable = [];
            if (reader.IsStartElement("AdpBlacklistTable", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSHybridBlacklistEntry entry = new();
                    entry.BlacklistedNeighbourAddress = (ushort)reader.ReadElementContentAsInt("BlacklistedNeighbourAddress");
                    entry.ValidTime = (ushort)reader.ReadElementContentAsInt("ValidTime");
                    entry.MediaType = (HybridPlcMediaType)reader.ReadElementContentAsInt("MediaType");
                    adpBlacklistTable.Add(entry);
                }
                reader.ReadEndElement("AdpBlacklistTable");
            }
            AdpBlacklistTable = [.. adpBlacklistTable];
            AdpLowLqiValueRf = (byte)reader.ReadElementContentAsInt("AdpLowLqiValueRf");
            AdpHighLqiValueRf = (byte)reader.ReadElementContentAsInt("AdpHighLqiValueRf");
            List<GXDLMSHybridRoutingConfiguration> adpRoutingConfigurationRf = [];
            if (reader.IsStartElement("AdpRoutingConfigurationRf", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSHybridRoutingConfiguration entry = new();
                    entry.Kq = (byte)reader.ReadElementContentAsInt("Kq");
                    entry.Kh = (byte)reader.ReadElementContentAsInt("Kh");
                    entry.Krt = (byte)reader.ReadElementContentAsInt("Krt");
                    entry.Kdc = (byte)reader.ReadElementContentAsInt("Kdc");
                    adpRoutingConfigurationRf.Add(entry);
                }
                reader.ReadEndElement("AdpRoutingConfigurationRf");
            }
            AdpRoutingConfigurationRf = [.. adpRoutingConfigurationRf];
            AdpUseBackupMedia = reader.ReadElementContentAsInt("AdpUseBackupMedia") != 0;
            if (Version > 0)
            {
                AdpWeakLqiValueRf = (byte)reader.ReadElementContentAsInt("AdpWeakLqiValueRf");
            }
            if (Version > 0)
            {
                AdpTrickleLqiThresholdLowRf = (byte)reader.ReadElementContentAsInt("AdpTrickleLqiThresholdLowRf");
            }
            if (Version > 0)
            {
                AdpDelayLowLqiRf = (ushort)reader.ReadElementContentAsInt("AdpDelayLowLqiRf");
            }
            if (Version > 0)
            {
                AdpDelayHighLqiRf = (ushort)reader.ReadElementContentAsInt("AdpDelayHighLqiRf");
            }
            if (Version > 0)
            {
                AdpRreqJitterLowLqiRf = (byte)reader.ReadElementContentAsInt("AdpRreqJitterLowLqiRf");
            }
            if (Version > 0)
            {
                AdpRreqJitterHighLqiRf = (byte)reader.ReadElementContentAsInt("AdpRreqJitterHighLqiRf");
            }
            if (Version > 0)
            {
                AdpClusterTrickleIRf = (ushort)reader.ReadElementContentAsInt("AdpClusterTrickleIRf");
            }
            if (Version > 0)
            {
                AdpClusterTrickleKRf = (byte)reader.ReadElementContentAsInt("AdpClusterTrickleKRf");
            }
            if (Version > 0)
            {
                AdpClusterMinLqiRf = (byte)reader.ReadElementContentAsInt("AdpClusterMinLqiRf");
            }
            if (Version > 0)
            {
                AdpLastGasp = reader.ReadElementContentAsInt("AdpLastGasp") != 0;
            }
            if (Version > 0)
            {
                AdpProbingInterval = (byte)reader.ReadElementContentAsInt("AdpProbingInterval");
            }
            if (Version > 0)
            {
                AdpTrickleLqiThresholdHighRf = (byte)reader.ReadElementContentAsInt("AdpTrickleLqiThresholdHighRf");
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteStartElement("AdpRoutingTable");
            if (AdpRoutingTable != null)
            {
                foreach (GXDLMSHybridRoutingTable entry in AdpRoutingTable)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("DestinationAddress", entry.DestinationAddress);
                    writer.WriteElementString("NextHopAddress", entry.NextHopAddress);
                    writer.WriteElementString("RouteCost", entry.RouteCost);
                    writer.WriteElementString("HopCount", entry.HopCount);
                    writer.WriteElementString("WeakLinkCount", entry.WeakLinkCount);
                    writer.WriteElementString("ValidTime", entry.ValidTime);
                    writer.WriteElementString("MediaType", (int)entry.MediaType);
                    if (Version > 0)
                    {
                        writer.WriteElementString("IsRouter", entry.IsRouter);
                    }
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteStartElement("AdpBlacklistTable");
            if (AdpBlacklistTable != null)
            {
                foreach (GXDLMSHybridBlacklistEntry entry in AdpBlacklistTable)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("BlacklistedNeighbourAddress", entry.BlacklistedNeighbourAddress);
                    writer.WriteElementString("ValidTime", entry.ValidTime);
                    writer.WriteElementString("MediaType", (int)entry.MediaType);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteElementString("AdpLowLqiValueRf", AdpLowLqiValueRf);
            writer.WriteElementString("AdpHighLqiValueRf", AdpHighLqiValueRf);
            writer.WriteStartElement("AdpRoutingConfigurationRf");
            if (AdpRoutingConfigurationRf != null)
            {
                foreach (GXDLMSHybridRoutingConfiguration entry in AdpRoutingConfigurationRf)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Kq", entry.Kq);
                    writer.WriteElementString("Kh", entry.Kh);
                    writer.WriteElementString("Krt", entry.Krt);
                    writer.WriteElementString("Kdc", entry.Kdc);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteElementString("AdpUseBackupMedia", AdpUseBackupMedia);
            if (Version > 0)
            {
                writer.WriteElementString("AdpWeakLqiValueRf", AdpWeakLqiValueRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("AdpTrickleLqiThresholdLowRf", AdpTrickleLqiThresholdLowRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("AdpDelayLowLqiRf", AdpDelayLowLqiRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("AdpDelayHighLqiRf", AdpDelayHighLqiRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("AdpRreqJitterLowLqiRf", AdpRreqJitterLowLqiRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("AdpRreqJitterHighLqiRf", AdpRreqJitterHighLqiRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("AdpClusterTrickleIRf", AdpClusterTrickleIRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("AdpClusterTrickleKRf", AdpClusterTrickleKRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("AdpClusterMinLqiRf", AdpClusterMinLqiRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("AdpLastGasp", AdpLastGasp);
            }
            if (Version > 0)
            {
                writer.WriteElementString("AdpProbingInterval", AdpProbingInterval);
            }
            if (Version > 0)
            {
                writer.WriteElementString("AdpTrickleLqiThresholdHighRf", AdpTrickleLqiThresholdHighRf);
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
