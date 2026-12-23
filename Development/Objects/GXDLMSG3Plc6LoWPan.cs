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
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>Controls how IPv6 traffic is carried and routed over a G3 power line network. It includes route discovery, network membership and link security settings.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, inspect the routing table when a meter can reach a nearby meter but cannot reach the data concentrator.</para>
    /// <para><b>Versions</b></para>
    /// <para>Version 0 provides attributes 1-16. Version 1 provides attributes 1-19. Version 2 adds attributes 20-21, and version 3 adds attributes 22-23.</para>
    /// <para>The installed component uses the version 1 field meanings for attributes 4, 5, 14, 15 and 16 in version 0 as well. It does not implement the original version 0 tone mask, discovery wait, millisecond path discovery timer or group master key transition timers at those indexes.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSG3Plc6LoWPan" />.</para>
    /// <para>COSEM interface class 92.</para>
    /// </remarks>
    public class GXDLMSG3Plc6LoWPan : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>COSEM attribute 24, version 4 and later.</summary>
        public ushort DelayLowLqi { get; set; } = 0;

        /// <summary>COSEM attribute 25, version 4 and later.</summary>
        public ushort DelayHighLqi { get; set; } = 0;

        /// <summary>COSEM attribute 26, version 4 and later.</summary>
        public byte RreqJitterLowLqi { get; set; } = 52;

        /// <summary>COSEM attribute 27, version 4 and later.</summary>
        public byte RreqJitterHighLqi { get; set; } = 120;

        /// <summary>COSEM attribute 28, version 4 and later.</summary>
        public bool TrickleDataEnabled { get; set; } = false;

        /// <summary>COSEM attribute 29, version 4 and later.</summary>
        public byte TrickleLqiThresholdLow { get; set; } = 80;

        /// <summary>COSEM attribute 30, version 4 and later.</summary>
        public byte TrickleStep { get; set; } = 1;

        /// <summary>COSEM attribute 31, version 4 and later.</summary>
        public ushort TrickleImin { get; set; } = 1200;

        /// <summary>COSEM attribute 32, version 4 and later.</summary>
        public byte TrickleMaxKi { get; set; } = 3;

        /// <summary>COSEM attribute 33, version 4 and later.</summary>
        public bool TrickleAdaptiveImin { get; set; } = true;

        /// <summary>COSEM attribute 34, version 4 and later.</summary>
        public bool TrickleAdaptiveKi { get; set; } = false;

        /// <summary>COSEM attribute 35, version 4 and later.</summary>
        public bool ClusterTrickleEnabled { get; set; } = false;

        /// <summary>COSEM attribute 36, version 4 and later.</summary>
        public byte ClusterMinLqi { get; set; } = 90;

        /// <summary>COSEM attribute 37, version 4 and later.</summary>
        public byte ClusterTrickleK { get; set; } = 3;

        /// <summary>COSEM attribute 38, version 4 and later.</summary>
        public byte ClusterRreqRouteCostDeviation { get; set; } = 4;

        /// <summary>COSEM attribute 39, version 4 and later.</summary>
        public ushort ClusterTrickleI { get; set; } = 0;

        /// <summary>COSEM attribute 40, version 4 and later.</summary>
        public byte TrickleLqiThresholdHigh { get; set; } = 90;

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSG3Plc6LoWPan" /> class.
        /// </summary>
        public GXDLMSG3Plc6LoWPan()
        : this("0.0.29.2.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSG3Plc6LoWPan" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSG3Plc6LoWPan(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSG3Plc6LoWPan" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSG3Plc6LoWPan(string ln, ushort sn)
        : base(ObjectType.G3Plc6LoWPan, ln, sn)
        {
            Version = 3;
            BlacklistTable = new List<GXKeyValuePair<UInt16, UInt16>>();
            ContextInformationTable = new List<GXDLMSContextInformationTable>();
            RoutingConfiguration = new List<GXDLMSRoutingConfiguration>();
            RoutingTable = new List<GXDLMSRoutingTable>();
            BroadcastLogTable = new List<GXDLMSBroadcastLogTable>();
            MaxHops = 8;
            WeakLqiValue = 52;
            SecurityLevel = 5;
            BroadcastLogTableEntryTtl = 2;
            MaxJoinWaitTime = 20;
            PathDiscoveryTime = 40;
            ActiveKeyIndex = 0;
            MetricType = 0xF;
            CoordShortAddress = 0;
            DisableDefaultRouting = false;
            DeviceType = DeviceType.NotDefined;
        }

        /// <summary>
        /// <para>Limits how many forwarding steps a packet may take before it is discarded.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x0F.
        /// <para>COSEM attribute 2 (MaxHops).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MaxHops
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the link quality level below which a neighbouring link is treated as weak during routing.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x1A.
        /// <para>COSEM attribute 3 (WeakLqiValue).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte WeakLqiValue
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects the protection applied to adaptation layer traffic, such as authentication and encryption.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x00.
        /// <para>COSEM attribute 4 (SecurityLevel).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte SecurityLevel
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists IPv6 prefixes that can be shortened when packet headers are compressed.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x01.
        /// <para>COSEM attribute 5 (PrefixTable).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] PrefixTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets route discovery and route maintenance parameters, including timing, retries and route cost calculation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (RoutingConfiguration).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXDLMSRoutingConfiguration> RoutingConfiguration
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how long received broadcast identifiers remain in the duplicate detection log.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x02.
        /// <para>COSEM attribute 7 (BroadcastLogTableEntryTtl).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 BroadcastLogTableEntryTtl
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists known destinations, the next hop towards each one, route cost and remaining route lifetime.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x03.
        /// <para>COSEM attribute 8 (RoutingTable).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXDLMSRoutingTable> RoutingTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Stores the IPv6 compression contexts used to shorten packet headers and their remaining lifetimes.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x07.
        /// <para>COSEM attribute 9 (ContextInformationTable).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXDLMSContextInformationTable> ContextInformationTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists neighbours temporarily excluded from routing and how long each exclusion lasts.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x1E.
        /// <para>COSEM attribute 10 (BlacklistTable).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXKeyValuePair<UInt16, UInt16>> BlacklistTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Records recently seen broadcast sources and sequence numbers so repeated copies are discarded.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x0B.
        /// <para>COSEM attribute 11 (BroadcastLogTable).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXDLMSBroadcastLogTable> BroadcastLogTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the multicast groups to which the device belongs.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x0E.
        /// <para>COSEM attribute 12 (GroupTable).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16[] GroupTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits how long a device waits for a response while joining the network.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x20.
        /// <para>COSEM attribute 13 (MaxJoinWaitTime).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 MaxJoinWaitTime
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the time allowed for discovering a route to a destination, in seconds.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x21.
        /// <para>COSEM attribute 14 (PathDiscoveryTime).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte PathDiscoveryTime
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects the group master key used to protect outgoing traffic.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x22.
        /// <para>COSEM attribute 15 (ActiveKeyIndex).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte ActiveKeyIndex
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects the method used to calculate and compare route costs.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x3.
        /// <para>COSEM attribute 16 (MetricType).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MetricType
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the short network address of the coordinator.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x8.
        /// <para>COSEM attribute 17 (CoordShortAddress).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 CoordShortAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Controls whether the normal LOADng route discovery mechanism is disabled.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0xF0.
        /// <para>COSEM attribute 18 (DisableDefaultRouting).</para>
        /// </remarks>
        [XmlIgnore()]
        public bool DisableDefaultRouting
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the device role, such as a network device or the network coordinator.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x10.
        /// <para>COSEM attribute 19 (DeviceType).</para>
        /// </remarks>
        [XmlIgnore()]
        public DeviceType DeviceType
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Controls whether joining the network automatically creates a default route to the coordinator.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x24
        /// <para>COSEM attribute 20 (Default coord route enabled).</para>
        /// </remarks>
        [XmlIgnore()]
        public bool DefaultCoordRouteEnabled
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists destination addresses for devices whose connectivity is provided by this router.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x23.
        /// <para>COSEM attribute 21 (Destination address).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16[] DestinationAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the link quality boundary below which a link is regarded as unreliable when calculating route cost.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 22 (Low LQI).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte LowLQI
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the link quality boundary above which a link is regarded as reliable when calculating route cost.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 23 (High LQI).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte HighLQI
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            object[] result = new object[] { LogicalName, MaxHops, WeakLqiValue , SecurityLevel, PrefixTable , RoutingConfiguration , BroadcastLogTableEntryTtl ,
            RoutingTable,ContextInformationTable, BlacklistTable, BroadcastLogTable, GroupTable,MaxJoinWaitTime,  PathDiscoveryTime,
            ActiveKeyIndex, MetricType,CoordShortAddress, DisableDefaultRouting, DeviceType,
            DefaultCoordRouteEnabled, DestinationAddress, LowLQI, HighLQI };
            if (Version >= 4) {
                System.Array.Resize(ref result, 40);
                result[23] = DelayLowLqi;
                result[24] = DelayHighLqi;
                result[25] = RreqJitterLowLqi;
                result[26] = RreqJitterHighLqi;
                result[27] = TrickleDataEnabled;
                result[28] = TrickleLqiThresholdLow;
                result[29] = TrickleStep;
                result[30] = TrickleImin;
                result[31] = TrickleMaxKi;
                result[32] = TrickleAdaptiveImin;
                result[33] = TrickleAdaptiveKi;
                result[34] = ClusterTrickleEnabled;
                result[35] = ClusterMinLqi;
                result[36] = ClusterTrickleK;
                result[37] = ClusterRreqRouteCostDeviation;
                result[38] = ClusterTrickleI;
                result[39] = TrickleLqiThresholdHigh;
            }
            return result;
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
            //MaxHops
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //WeakLqiValue
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //SecurityLevel
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //PrefixTable
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //RoutingConfiguration
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //BroadcastLogTableEntryTtl
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //RoutingTable
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            //ContextInformationTable
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //BlacklistTable
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            //BroadcastLogTable
            if (all || CanRead(11))
            {
                attributes.Add(11);
            }
            //GroupTable
            if (all || CanRead(12))
            {
                attributes.Add(12);
            }
            //MaxJoinWaitTime
            if (all || CanRead(13))
            {
                attributes.Add(13);
            }
            //PathDiscoveryTime
            if (all || CanRead(14))
            {
                attributes.Add(14);
            }
            //ActiveKeyIndex
            if (all || CanRead(15))
            {
                attributes.Add(15);
            }
            //MetricType
            if (all || CanRead(16))
            {
                attributes.Add(16);
            }
            if (Version > 0)
            {
                //CoordShortAddress
                if (all || CanRead(17))
                {
                    attributes.Add(17);
                }
                //DisableDefaultRouting
                if (all || CanRead(18))
                {
                    attributes.Add(18);
                }
                //DeviceType
                if (all || CanRead(19))
                {
                    attributes.Add(19);
                }
                if (Version > 1)
                {
                    //DefaultCoordRouteEnabled
                    if (all || CanRead(20))
                    {
                        attributes.Add(20);
                    }
                    //DestinationAddress
                    if (all || CanRead(21))
                    {
                        attributes.Add(21);
                    }
                    if (Version > 2)
                    {
                        //LowLQI
                        if (all || CanRead(22))
                        {
                            attributes.Add(22);
                        }
                        //HighLQI
                        if (all || CanRead(23))
                        {
                            attributes.Add(23);
                        }
                    }
                }
            }
            if (Version >= 4) {
                for (int i = 24; i <= 40; ++i) {
                    if (all || CanRead(i)) { attributes.Add(i); }
                }
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            string[] result = new string[] { Internal.GXCommon.GetLogicalNameString(), "MaxHops", "WeakLqiValue",
                "SecurityLevel", "PrefixTable", "RoutingConfiguration", "BroadcastLogTableEntryTtl",
                "RoutingTable", "ContextInformationTable", "BlacklistTable", "BroadcastLogTable",
                "GroupTable", "MaxJoinWaitTime", " PathDiscoveryTime", "ActiveKeyIndex",
                "MetricType", "CoordShortAddress", "DisableDefaultRouting", "DeviceType",
                "Default coord route enabled", "Destination address",
                "Low LQI", "High LQI"};
            if (Version >= 4) {
                System.Array.Resize(ref result, 40);
                result[23] = "Delay low lqi";
                result[24] = "Delay high lqi";
                result[25] = "Rreq jitter low lqi";
                result[26] = "Rreq jitter high lqi";
                result[27] = "Trickle data enabled";
                result[28] = "Trickle lqi threshold low";
                result[29] = "Trickle step";
                result[30] = "Trickle imin";
                result[31] = "Trickle max ki";
                result[32] = "Trickle adaptive imin";
                result[33] = "Trickle adaptive ki";
                result[34] = "Cluster trickle enabled";
                result[35] = "Cluster min lqi";
                result[36] = "Cluster trickle k";
                result[37] = "Cluster rreq route cost deviation";
                result[38] = "Cluster trickle i";
                result[39] = "Trickle lqi threshold high";
            }
            return result;
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 4;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            if (Version >= 4) { return 40; }
            if (Version == 0)
            {
                return 16;
            }
            if (Version == 1)
            {
                return 19;
            }
            if (Version == 2)
            {
                return 21;
            }
            //Version 3.
            return 23;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            if (Version >= 4) {
                switch (index) {
                case 24: return DataType.UInt16;
                case 25: return DataType.UInt16;
                case 26: return DataType.UInt8;
                case 27: return DataType.UInt8;
                case 28: return DataType.Boolean;
                case 29: return DataType.UInt8;
                case 30: return DataType.UInt8;
                case 31: return DataType.UInt16;
                case 32: return DataType.UInt8;
                case 33: return DataType.Boolean;
                case 34: return DataType.Boolean;
                case 35: return DataType.Boolean;
                case 36: return DataType.UInt8;
                case 37: return DataType.UInt8;
                case 38: return DataType.UInt8;
                case 39: return DataType.UInt16;
                case 40: return DataType.UInt8;
                default: break;
                }
            }
            //LN.
            if (index == 1)
            {
                return DataType.OctetString;
            }
            //MaxHops
            if (index == 2)
            {
                return DataType.UInt8;
            }
            //WeakLqiValue
            if (index == 3)
            {
                return DataType.UInt8;
            }
            //SecurityLevel
            if (index == 4)
            {
                return DataType.UInt8;
            }
            //PrefixTable
            if (index == 5)
            {
                return DataType.Array;
            }
            //RoutingConfiguration
            if (index == 6)
            {
                return DataType.Array;
            }
            //BroadcastLogTableEntryTtl
            if (index == 7)
            {
                return DataType.UInt16;
            }
            //RoutingTable
            if (index == 8)
            {
                return DataType.Array;
            }
            //ContextInformationTable
            if (index == 9)
            {
                return DataType.Array;
            }
            //BlacklistTable
            if (index == 10)
            {
                return DataType.Array;
            }
            //BroadcastLogTable
            if (index == 11)
            {
                return DataType.Array;
            }
            //GroupTable
            if (index == 12)
            {
                return DataType.Array;
            }
            //MaxJoinWaitTime
            if (index == 13)
            {
                return DataType.UInt16;
            }
            //PathDiscoveryTime
            if (index == 14)
            {
                return DataType.UInt8;
            }
            //ActiveKeyIndex
            if (index == 15)
            {
                return DataType.UInt8;
            }
            //MetricType
            if (index == 16)
            {
                return DataType.UInt8;
            }
            if (Version > 0)
            {
                //CoordShortAddress
                if (index == 17)
                {
                    return DataType.UInt16;
                }
                //DisableDefaultRouting
                if (index == 18)
                {
                    return DataType.Boolean;
                }
                //DeviceType
                if (index == 19)
                {
                    return DataType.Enum;
                }
                if (Version > 1)
                {
                    //DefaultCoordRouteEnabled
                    if (index == 20)
                    {
                        return DataType.Boolean;
                    }
                    //DestinationAddress
                    if (index == 21)
                    {
                        return DataType.Array;
                    }
                    //LowLQI
                    if (index == 22)
                    {
                        return DataType.UInt8;
                    }
                    //HighLQI
                    if (index == 23)
                    {
                        return DataType.UInt8;
                    }

                }
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (Version >= 4) {
                switch (e.Index) {
                case 24: return DelayLowLqi;
                case 25: return DelayHighLqi;
                case 26: return RreqJitterLowLqi;
                case 27: return RreqJitterHighLqi;
                case 28: return TrickleDataEnabled;
                case 29: return TrickleLqiThresholdLow;
                case 30: return TrickleStep;
                case 31: return TrickleImin;
                case 32: return TrickleMaxKi;
                case 33: return TrickleAdaptiveImin;
                case 34: return TrickleAdaptiveKi;
                case 35: return ClusterTrickleEnabled;
                case 36: return ClusterMinLqi;
                case 37: return ClusterTrickleK;
                case 38: return ClusterRreqRouteCostDeviation;
                case 39: return ClusterTrickleI;
                case 40: return TrickleLqiThresholdHigh;
                default: break;
                }
            }
            if (e.Index == 1)
            {
                return GXCommon.LogicalNameToBytes(LogicalName);
            }
            if (e.Index == 2)
            {
                return MaxHops;
            }
            if (e.Index == 3)
            {
                return WeakLqiValue;
            }
            if (e.Index == 4)
            {
                return SecurityLevel;
            }
            if (e.Index == 5)
            {
                GXByteBuffer bb = new GXByteBuffer();
                bb.SetUInt8((byte)DataType.Array);
                if (PrefixTable == null)
                {
                    bb.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(PrefixTable.Length, bb);
                    foreach (var it in PrefixTable)
                    {
                        GXCommon.SetData(settings, bb, DataType.UInt8, it);
                    }
                }
                return bb.Array();
            }
            if (e.Index == 6)
            {
                GXByteBuffer bb = new GXByteBuffer();
                bb.SetUInt8((byte)DataType.Array);
                if (RoutingConfiguration == null)
                {
                    bb.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(RoutingConfiguration.Count, bb);
                    foreach (GXDLMSRoutingConfiguration it in RoutingConfiguration)
                    {
                        bb.SetUInt8((byte)DataType.Structure);
                        bb.SetUInt8(14);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.NetTraversalTime);
                        GXCommon.SetData(settings, bb, DataType.UInt16, it.RoutingTableEntryTtl);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.Kr);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.Km);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.Kc);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.Kq);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.Kh);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.Krt);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.RreqRetries);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.RreqReqWait);
                        GXCommon.SetData(settings, bb, DataType.UInt16, it.BlacklistTableEntryTtl);
                        GXCommon.SetData(settings, bb, DataType.Boolean, it.UnicastRreqGenEnable);
                        GXCommon.SetData(settings, bb, DataType.Boolean, it.RlcEnabled);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.AddRevLinkCost);
                    }
                }
                return bb.Array();
            }
            if (e.Index == 7)
            {
                return BroadcastLogTableEntryTtl;
            }
            if (e.Index == 8)
            {
                GXByteBuffer bb = new GXByteBuffer();
                bb.SetUInt8((byte)DataType.Array);
                if (RoutingTable == null)
                {
                    bb.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(RoutingTable.Count, bb);
                    foreach (GXDLMSRoutingTable it in RoutingTable)
                    {
                        bb.SetUInt8((byte)DataType.Structure);
                        bb.SetUInt8(6);
                        GXCommon.SetData(settings, bb, DataType.UInt16, it.DestinationAddress);
                        GXCommon.SetData(settings, bb, DataType.UInt16, it.NextHopAddress);
                        GXCommon.SetData(settings, bb, DataType.UInt16, it.RouteCost);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.HopCount);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.WeakLinkCount);
                        GXCommon.SetData(settings, bb, DataType.UInt16, it.ValidTime);
                    }
                }
                return bb.Array();
            }
            if (e.Index == 9)
            {
                GXByteBuffer bb = new GXByteBuffer();
                bb.SetUInt8((byte)DataType.Array);
                if (ContextInformationTable == null)
                {
                    bb.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(ContextInformationTable.Count, bb);
                    foreach (GXDLMSContextInformationTable it in ContextInformationTable)
                    {
                        bb.SetUInt8((byte)DataType.Structure);
                        bb.SetUInt8(5);
                        GXCommon.SetData(settings, bb, DataType.BitString, it.CID);
                        if (it.Context == null)
                        {
                            GXCommon.SetData(settings, bb, DataType.UInt8, 0);
                        }
                        else
                        {
                            GXCommon.SetData(settings, bb, DataType.UInt8, it.Context.Length);
                        }
                        GXCommon.SetData(settings, bb, DataType.OctetString, it.Context);
                        GXCommon.SetData(settings, bb, DataType.Boolean, it.Compression);
                        GXCommon.SetData(settings, bb, DataType.UInt16, it.ValidLifetime);
                    }
                }
                return bb.Array();
            }
            if (e.Index == 10)
            {
                GXByteBuffer bb = new GXByteBuffer();
                bb.SetUInt8((byte)DataType.Array);
                if (BlacklistTable == null)
                {
                    bb.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(BlacklistTable.Count, bb);
                    foreach (var it in BlacklistTable)
                    {
                        bb.SetUInt8((byte)DataType.Structure);
                        bb.SetUInt8(2);
                        GXCommon.SetData(settings, bb, DataType.UInt16, it.Key);
                        GXCommon.SetData(settings, bb, DataType.UInt16, it.Value);
                    }
                }
                return bb.Array();
            }
            if (e.Index == 11)
            {
                GXByteBuffer bb = new GXByteBuffer();
                bb.SetUInt8((byte)DataType.Array);
                if (BroadcastLogTable == null)
                {
                    bb.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(BroadcastLogTable.Count, bb);
                    foreach (GXDLMSBroadcastLogTable it in BroadcastLogTable)
                    {
                        bb.SetUInt8((byte)DataType.Structure);
                        bb.SetUInt8(3);
                        GXCommon.SetData(settings, bb, DataType.UInt16, it.SourceAddress);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.SequenceNumber);
                        GXCommon.SetData(settings, bb, DataType.UInt16, it.ValidTime);
                    }
                }
                return bb.Array();
            }
            if (e.Index == 12)
            {
                GXByteBuffer bb = new GXByteBuffer();
                bb.SetUInt8((byte)DataType.Array);
                if (GroupTable == null)
                {
                    bb.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(GroupTable.Length, bb);
                    foreach (UInt16 it in GroupTable)
                    {
                        GXCommon.SetData(settings, bb, DataType.UInt16, it);
                    }
                }
                return bb.Array();
            }
            if (e.Index == 13)
            {
                return MaxJoinWaitTime;
            }
            if (e.Index == 14)
            {
                return PathDiscoveryTime;
            }
            if (e.Index == 15)
            {
                return ActiveKeyIndex;
            }
            if (e.Index == 16)
            {
                return MetricType;
            }
            if (e.Index == 17)
            {
                return CoordShortAddress;
            }
            if (e.Index == 18)
            {
                return DisableDefaultRouting;
            }
            if (e.Index == 19)
            {
                return DeviceType;
            }
            if (e.Index == 20)
            {
                return DefaultCoordRouteEnabled;
            }
            if (e.Index == 21)
            {
                GXByteBuffer bb = new GXByteBuffer();
                bb.SetUInt8((byte)DataType.Array);
                if (DestinationAddress == null)
                {
                    bb.SetUInt8(0);
                }
                else
                {
                    GXCommon.SetObjectCount(DestinationAddress.Length, bb);
                    foreach (UInt16 it in DestinationAddress)
                    {
                        GXCommon.SetData(settings, bb, DataType.UInt16, it);
                    }
                }
                return bb.Array();
            }
            if (e.Index == 22)
            {
                return LowLQI;
            }
            if (e.Index == 23)
            {
                return HighLQI;
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (Version >= 4) {
                switch (e.Index) {
                case 24: DelayLowLqi = Convert.ToUInt16(e.Value); return;
                case 25: DelayHighLqi = Convert.ToUInt16(e.Value); return;
                case 26: RreqJitterLowLqi = Convert.ToByte(e.Value); return;
                case 27: RreqJitterHighLqi = Convert.ToByte(e.Value); return;
                case 28: TrickleDataEnabled = Convert.ToBoolean(e.Value); return;
                case 29: TrickleLqiThresholdLow = Convert.ToByte(e.Value); return;
                case 30: TrickleStep = Convert.ToByte(e.Value); return;
                case 31: TrickleImin = Convert.ToUInt16(e.Value); return;
                case 32: TrickleMaxKi = Convert.ToByte(e.Value); return;
                case 33: TrickleAdaptiveImin = Convert.ToBoolean(e.Value); return;
                case 34: TrickleAdaptiveKi = Convert.ToBoolean(e.Value); return;
                case 35: ClusterTrickleEnabled = Convert.ToBoolean(e.Value); return;
                case 36: ClusterMinLqi = Convert.ToByte(e.Value); return;
                case 37: ClusterTrickleK = Convert.ToByte(e.Value); return;
                case 38: ClusterRreqRouteCostDeviation = Convert.ToByte(e.Value); return;
                case 39: ClusterTrickleI = Convert.ToUInt16(e.Value); return;
                case 40: TrickleLqiThresholdHigh = Convert.ToByte(e.Value); return;
                default: break;
                }
            }
            switch (e.Index)
            {
                case 1:
                    LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2:
                    MaxHops = Convert.ToByte(e.Value);
                    break;
                case 3:
                    WeakLqiValue = Convert.ToByte(e.Value);
                    break;
                case 4:
                    SecurityLevel = Convert.ToByte(e.Value);
                    break;
                case 5:
                    {
                        List<byte> list = new List<byte>();
                        if (e.Value != null)
                        {
                            foreach (var it in (IEnumerable<object>)e.Value)
                            {
                                list.Add(Convert.ToByte(it));
                            }
                        }
                        PrefixTable = list.ToArray();
                        break;
                    }

                case 6:
                    {
                        RoutingConfiguration.Clear();
                        if (e.Value != null)
                        {
                            foreach (object tmp in (IEnumerable<object>)e.Value)
                            {
                                List<object> arr;
                                if (tmp is List<object>)
                                {
                                    arr = (List<object>)tmp;
                                }
                                else
                                {
                                    arr = new List<object>((object[])tmp);
                                }
                                GXDLMSRoutingConfiguration it = new GXDLMSRoutingConfiguration();
                                it.NetTraversalTime = Convert.ToByte(arr[0]);
                                it.RoutingTableEntryTtl = Convert.ToUInt16(arr[1]);
                                it.Kr = Convert.ToByte(arr[2]);
                                it.Km = Convert.ToByte(arr[3]);
                                it.Kc = Convert.ToByte(arr[4]);
                                it.Kq = Convert.ToByte(arr[5]);
                                it.Kh = Convert.ToByte(arr[6]);
                                it.Krt = Convert.ToByte(arr[7]);
                                it.RreqRetries = Convert.ToByte(arr[8]);
                                it.RreqReqWait = Convert.ToByte(arr[9]);
                                it.BlacklistTableEntryTtl = Convert.ToUInt16(arr[10]);
                                it.UnicastRreqGenEnable = Convert.ToBoolean(arr[11]);
                                it.RlcEnabled = Convert.ToBoolean(arr[12]);
                                it.AddRevLinkCost = Convert.ToByte(arr[13]);
                                RoutingConfiguration.Add(it);
                            }
                        }

                        break;
                    }

                case 7:
                    BroadcastLogTableEntryTtl = Convert.ToUInt16(e.Value);
                    break;
                case 8:
                    {
                        RoutingTable.Clear();
                        if (e.Value != null)
                        {
                            foreach (object tmp in (IEnumerable<object>)e.Value)
                            {
                                List<object> arr;
                                if (tmp is List<object>)
                                {
                                    arr = (List<object>)tmp;
                                }
                                else
                                {
                                    arr = new List<object>((object[])tmp);
                                }
                                GXDLMSRoutingTable it = new GXDLMSRoutingTable();
                                it.DestinationAddress = Convert.ToUInt16(arr[0]);
                                it.NextHopAddress = Convert.ToUInt16(arr[1]);
                                it.RouteCost = Convert.ToUInt16(arr[2]);
                                it.HopCount = Convert.ToByte(arr[3]);
                                it.WeakLinkCount = Convert.ToByte(arr[4]);
                                it.ValidTime = Convert.ToUInt16(arr[5]);
                                RoutingTable.Add(it);
                            }
                        }

                        break;
                    }

                case 9:
                    {
                        ContextInformationTable.Clear();
                        if (e.Value != null)
                        {
                            foreach (object tmp in (IEnumerable<object>)e.Value)
                            {
                                List<object> arr;
                                if (tmp is List<object>)
                                {
                                    arr = (List<object>)tmp;
                                }
                                else
                                {
                                    arr = new List<object>((object[])tmp);
                                }
                                GXDLMSContextInformationTable it = new GXDLMSContextInformationTable();
                                it.CID = Convert.ToString(arr[0]);
                                it.Context = (byte[])arr[2];
                                it.Compression = Convert.ToBoolean(arr[3]);
                                it.ValidLifetime = Convert.ToUInt16(arr[4]);
                                ContextInformationTable.Add(it);
                            }
                        }

                        break;
                    }

                case 10:
                    {
                        List<GXKeyValuePair<ushort, ushort>> list = new List<GXKeyValuePair<ushort, ushort>>();
                        if (e.Value != null)
                        {
                            foreach (object tmp in (IEnumerable<object>)e.Value)
                            {
                                List<object> arr;
                                if (tmp is List<object>)
                                {
                                    arr = (List<object>)tmp;
                                }
                                else
                                {
                                    arr = new List<object>((object[])tmp);
                                }
                                list.Add(new GXKeyValuePair<ushort, ushort>(Convert.ToUInt16(arr[0]), Convert.ToUInt16(arr[1])));
                            }
                        }
                        BlacklistTable = list;
                        break;
                    }

                case 11:
                    {
                        BroadcastLogTable.Clear();
                        if (e.Value != null)
                        {
                            foreach (object tmp in (IEnumerable<object>)e.Value)
                            {
                                List<object> arr;
                                if (tmp is List<object>)
                                {
                                    arr = (List<object>)tmp;
                                }
                                else
                                {
                                    arr = new List<object>((object[])tmp);
                                }
                                GXDLMSBroadcastLogTable it = new GXDLMSBroadcastLogTable();
                                it.SourceAddress = Convert.ToUInt16(arr[0]);
                                it.SequenceNumber = Convert.ToByte(arr[1]);
                                it.ValidTime = Convert.ToUInt16(arr[2]);
                                BroadcastLogTable.Add(it);
                            }
                        }

                        break;
                    }

                case 12:
                    {
                        List<ushort> list = new List<ushort>();
                        if (e.Value != null)
                        {
                            foreach (object it in (IEnumerable<object>)e.Value)
                            {
                                list.Add(Convert.ToUInt16(it));
                            }
                        }
                        GroupTable = list.ToArray();
                        break;
                    }

                case 13:
                    MaxJoinWaitTime = Convert.ToUInt16(e.Value);
                    break;
                case 14:
                    PathDiscoveryTime = Convert.ToByte(e.Value);
                    break;
                case 15:
                    ActiveKeyIndex = Convert.ToByte(e.Value);
                    break;
                case 16:
                    MetricType = Convert.ToByte(e.Value);
                    break;
                case 17:
                    CoordShortAddress = Convert.ToUInt16(e.Value);
                    break;
                case 18:
                    DisableDefaultRouting = (bool)e.Value;
                    break;
                case 19:
                    DeviceType = (DeviceType)Convert.ToInt32(e.Value);
                    break;
                case 20:
                    DefaultCoordRouteEnabled = Convert.ToBoolean(e.Value);
                    break;
                case 21:
                    {
                        List<ushort> list = new List<ushort>();
                        if (e.Value != null)
                        {
                            foreach (object it in (IEnumerable<object>)e.Value)
                            {
                                list.Add(Convert.ToUInt16(it));
                            }
                        }
                        DestinationAddress = list.ToArray();
                        break;
                    }

                case 22:
                    LowLQI = Convert.ToByte(e.Value);
                    break;
                case 23:
                    HighLQI = Convert.ToByte(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>
        /// Reads the G3-PLC IPv6 prefix table from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        private void LoadPrefixTable(GXXmlReader reader)
        {
            List<byte> list = new List<byte>();
            if (reader.IsStartElement("PrefixTable", true))
            {
                while (reader.IsStartElement("Value", false))
                {
                    list.Add((byte)reader.ReadElementContentAsInt("Value", 0));
                }
                reader.ReadEndElement("PrefixTable");
            }
            PrefixTable = list.ToArray();
        }

        /// <summary>
        /// Reads G3-PLC routing configuration entries from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        private void LoadRoutingConfiguration(GXXmlReader reader)
        {
            RoutingConfiguration.Clear();
            if (reader.IsStartElement("RoutingConfiguration", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSRoutingConfiguration it = new GXDLMSRoutingConfiguration();
                    RoutingConfiguration.Add(it);
                    it.NetTraversalTime = (byte)reader.ReadElementContentAsInt("NetTraversalTime");
                    it.RoutingTableEntryTtl = (UInt16)reader.ReadElementContentAsInt("RoutingTableEntryTtl");
                    it.Kr = (byte)reader.ReadElementContentAsInt("Kr");
                    it.Km = (byte)reader.ReadElementContentAsInt("Km");
                    it.Kc = (byte)reader.ReadElementContentAsInt("Kc");
                    it.Kq = (byte)reader.ReadElementContentAsInt("Kq");
                    it.Kh = (byte)reader.ReadElementContentAsInt("Kh");
                    it.Krt = (byte)reader.ReadElementContentAsInt("Krt");
                    it.RreqRetries = (byte)reader.ReadElementContentAsInt("RreqRetries");
                    it.RreqReqWait = (byte)reader.ReadElementContentAsInt("RreqReqWait");
                    it.BlacklistTableEntryTtl = (UInt16)reader.ReadElementContentAsInt("BlacklistTableEntryTtl");
                    it.UnicastRreqGenEnable = reader.ReadElementContentAsInt("UnicastRreqGenEnable") != 0;
                    it.RlcEnabled = reader.ReadElementContentAsInt("RlcEnabled") != 0;
                    it.AddRevLinkCost = (byte)reader.ReadElementContentAsInt("AddRevLinkCost");
                }
                reader.ReadEndElement("RoutingConfiguration");
            }
        }

        /// <summary>
        /// Reads G3-PLC route entries from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        private void LoadRoutingTable(GXXmlReader reader)
        {
            RoutingTable.Clear();
            if (reader.IsStartElement("RoutingTable", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSRoutingTable it = new GXDLMSRoutingTable();
                    RoutingTable.Add(it);
                    it.DestinationAddress = (UInt16)reader.ReadElementContentAsInt("DestinationAddress");
                    it.NextHopAddress = (UInt16)reader.ReadElementContentAsInt("NextHopAddress");
                    it.RouteCost = (UInt16)reader.ReadElementContentAsInt("RouteCost");
                    it.HopCount = (byte)reader.ReadElementContentAsInt("HopCount");
                    it.WeakLinkCount = (byte)reader.ReadElementContentAsInt("WeakLinkCount");
                    it.ValidTime = (UInt16)reader.ReadElementContentAsInt("ValidTime");
                }
                reader.ReadEndElement("RoutingTable");
            }
        }

        /// <summary>
        /// Reads IPv6 address-compression context entries from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        private void LoadContextInformationTable(GXXmlReader reader)
        {
            ContextInformationTable.Clear();
            if (reader.IsStartElement("ContextInformationTable", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSContextInformationTable it = new GXDLMSContextInformationTable();
                    ContextInformationTable.Add(it);
                    it.CID = reader.ReadElementContentAsString("CID");
                    it.Context = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("Context"));
                    it.Compression = reader.ReadElementContentAsInt("Compression") != 0;
                    it.ValidLifetime = (UInt16)reader.ReadElementContentAsInt("ValidLifetime");
                }
                reader.ReadEndElement("ContextInformationTable");
            }
        }

        /// <summary>
        /// Reads blacklisted G3-PLC neighbour entries from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        private void LoadBlacklistTable(GXXmlReader reader)
        {
            BlacklistTable.Clear();
            if (reader.IsStartElement("BlacklistTable", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    UInt16 k = (UInt16)reader.ReadElementContentAsInt("Key");
                    UInt16 v = (UInt16)reader.ReadElementContentAsInt("Value");
                    BlacklistTable.Add(new GXKeyValuePair<UInt16, UInt16>(k, v));
                }
                reader.ReadEndElement("BlacklistTable");
            }
        }

        /// <summary>
        /// Reads the G3-PLC broadcast log from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        private void LoadBroadcastLogTable(GXXmlReader reader)
        {
            BroadcastLogTable.Clear();
            if (reader.IsStartElement("BroadcastLogTable", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSBroadcastLogTable it = new GXDLMSBroadcastLogTable();
                    BroadcastLogTable.Add(it);
                    it.SourceAddress = (UInt16)reader.ReadElementContentAsInt("SourceAddress");
                    it.SequenceNumber = (byte)reader.ReadElementContentAsInt("SequenceNumber");
                    it.ValidTime = (UInt16)reader.ReadElementContentAsInt("ValidTime");
                }
                reader.ReadEndElement("BroadcastLogTable");
            }
        }

        /// <summary>
        /// Reads G3-PLC multicast group addresses from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        private void LoadGroupTable(GXXmlReader reader)
        {
            List<UInt16> list = new List<UInt16>();
            if (reader.IsStartElement("GroupTable", true))
            {
                while (reader.IsStartElement("Value", false))
                {
                    list.Add((UInt16)reader.ReadElementContentAsInt("Value"));
                }
                reader.ReadEndElement("GroupTable");
            }
            GroupTable = list.ToArray();
        }

        /// <summary>
        /// Reads G3-PLC destination addresses from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        private void LoadDestinationAddress(GXXmlReader reader)
        {
            List<UInt16> list = new List<UInt16>();
            if (reader.IsStartElement("DestinationAddress", true))
            {
                while (reader.IsStartElement("Value", false))
                {
                    list.Add((UInt16)reader.ReadElementContentAsInt("Value"));
                }
                reader.ReadEndElement("DestinationAddress");
            }
            DestinationAddress = list.ToArray();
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            MaxHops = (byte)reader.ReadElementContentAsInt("MaxHops");
            WeakLqiValue = (byte)reader.ReadElementContentAsInt("WeakLqiValue");
            SecurityLevel = (byte)reader.ReadElementContentAsInt("SecurityLevel");
            LoadPrefixTable(reader);
            LoadRoutingConfiguration(reader);
            BroadcastLogTableEntryTtl = (UInt16)reader.ReadElementContentAsInt("BroadcastLogTableEntryTtl");
            LoadRoutingTable(reader);
            LoadContextInformationTable(reader);
            LoadBlacklistTable(reader);
            LoadBroadcastLogTable(reader);
            LoadGroupTable(reader);
            MaxJoinWaitTime = (UInt16)reader.ReadElementContentAsInt("MaxJoinWaitTime");
            PathDiscoveryTime = (byte)reader.ReadElementContentAsInt("PathDiscoveryTime");
            ActiveKeyIndex = (byte)reader.ReadElementContentAsInt("ActiveKeyIndex");
            MetricType = (byte)reader.ReadElementContentAsInt("MetricType");
            CoordShortAddress = (UInt16)reader.ReadElementContentAsInt("CoordShortAddress");
            DisableDefaultRouting = reader.ReadElementContentAsInt("DisableDefaultRouting") != 0;
            DeviceType = (DeviceType)reader.ReadElementContentAsInt("DeviceType");
            DefaultCoordRouteEnabled = reader.ReadElementContentAsInt("DefaultCoordRouteEnabled") != 0;
            LoadDestinationAddress(reader);
            LowLQI = (byte)reader.ReadElementContentAsInt("LowLQI");
            HighLQI = (byte)reader.ReadElementContentAsInt("HighLQI");
        }

        /// <summary>
        /// Writes the G3-PLC IPv6 prefix table to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SavePrefixTable(GXXmlWriter writer)
        {
            if (PrefixTable != null)
            {
                writer.WriteStartElement("PrefixTable");
                foreach (object it in PrefixTable)
                {
                    writer.WriteElementObject("Value", it);
                }
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// Writes G3-PLC routing configuration entries to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SaveRoutingConfiguration(GXXmlWriter writer)
        {
            if (RoutingConfiguration != null)
            {
                writer.WriteStartElement("RoutingConfiguration");
                foreach (GXDLMSRoutingConfiguration it in RoutingConfiguration)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("NetTraversalTime", it.NetTraversalTime);
                    writer.WriteElementString("RoutingTableEntryTtl", it.RoutingTableEntryTtl);
                    writer.WriteElementString("Kr", it.Kr);
                    writer.WriteElementString("Km", it.Km);
                    writer.WriteElementString("Kc", it.Kc);
                    writer.WriteElementString("Kq", it.Kq);
                    writer.WriteElementString("Kh", it.Kh);
                    writer.WriteElementString("Krt", it.Krt);
                    writer.WriteElementString("RreqRetries", it.RreqRetries);
                    writer.WriteElementString("RreqReqWait", it.RreqReqWait);
                    writer.WriteElementString("BlacklistTableEntryTtl", it.BlacklistTableEntryTtl);
                    writer.WriteElementString("UnicastRreqGenEnable", it.UnicastRreqGenEnable);
                    writer.WriteElementString("RlcEnabled", it.RlcEnabled);
                    writer.WriteElementString("AddRevLinkCost", it.AddRevLinkCost);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// Writes G3-PLC route entries to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SaveRoutingTable(GXXmlWriter writer)
        {
            if (RoutingTable != null)
            {
                writer.WriteStartElement("RoutingTable");
                foreach (GXDLMSRoutingTable it in RoutingTable)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("DestinationAddress", it.DestinationAddress);
                    writer.WriteElementString("NextHopAddress", it.NextHopAddress);
                    writer.WriteElementString("RouteCost", it.RouteCost);
                    writer.WriteElementString("HopCount", it.HopCount);
                    writer.WriteElementString("WeakLinkCount", it.WeakLinkCount);
                    writer.WriteElementString("ValidTime", it.ValidTime);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// Writes IPv6 address-compression context entries to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SaveContextInformationTable(GXXmlWriter writer)
        {
            if (ContextInformationTable != null)
            {
                writer.WriteStartElement("ContextInformationTable");
                foreach (GXDLMSContextInformationTable it in ContextInformationTable)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("CID", it.CID);
                    writer.WriteElementString("Context", GXDLMSTranslator.ToHex(it.Context));
                    writer.WriteElementString("Compression", it.Compression);
                    writer.WriteElementString("ValidLifetime", it.ValidLifetime);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// Writes blacklisted G3-PLC neighbour entries to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SaveBlacklistTable(GXXmlWriter writer)
        {
            if (BlacklistTable != null)
            {
                writer.WriteStartElement("BlacklistTable");
                foreach (GXKeyValuePair<UInt16, UInt16> it in BlacklistTable)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementObject("Key", it.Key);
                    writer.WriteElementObject("Value", it.Value);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// Writes the G3-PLC broadcast log to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SaveBroadcastLogTable(GXXmlWriter writer)
        {
            if (BroadcastLogTable != null)
            {
                writer.WriteStartElement("BroadcastLogTable");
                foreach (GXDLMSBroadcastLogTable it in BroadcastLogTable)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementObject("SourceAddress", it.SourceAddress);
                    writer.WriteElementObject("SequenceNumber", it.SequenceNumber);
                    writer.WriteElementObject("ValidTime", it.ValidTime);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// Writes G3-PLC multicast group addresses to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SaveGroupTable(GXXmlWriter writer)
        {
            if (GroupTable != null)
            {
                writer.WriteStartElement("GroupTable");
                foreach (UInt16 it in GroupTable)
                {
                    writer.WriteElementObject("Value", it);
                }
                writer.WriteEndElement();
            }
        }

        /// <summary>
        /// Writes G3-PLC destination addresses to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        private void SaveDestinationAddress(GXXmlWriter writer)
        {
            if (DestinationAddress != null)
            {
                writer.WriteStartElement("DestinationAddress");
                foreach (UInt16 it in DestinationAddress)
                {
                    writer.WriteElementObject("Value", it);
                }
                writer.WriteEndElement();
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("MaxHops", MaxHops);
            writer.WriteElementString("WeakLqiValue", WeakLqiValue);
            writer.WriteElementString("SecurityLevel", SecurityLevel);
            SavePrefixTable(writer);
            SaveRoutingConfiguration(writer);
            writer.WriteElementString("BroadcastLogTableEntryTtl", BroadcastLogTableEntryTtl);
            SaveRoutingTable(writer);
            SaveContextInformationTable(writer);
            SaveBlacklistTable(writer);
            SaveBroadcastLogTable(writer);
            SaveGroupTable(writer);
            writer.WriteElementString("MaxJoinWaitTime", MaxJoinWaitTime);
            writer.WriteElementString("PathDiscoveryTime", PathDiscoveryTime);
            writer.WriteElementString("ActiveKeyIndex", ActiveKeyIndex);
            writer.WriteElementString("MetricType", MetricType);
            writer.WriteElementString("CoordShortAddress", CoordShortAddress);
            writer.WriteElementString("DisableDefaultRouting", DisableDefaultRouting);
            writer.WriteElementString("DeviceType", (int)DeviceType);
            writer.WriteElementString("DefaultCoordRouteEnabled", DefaultCoordRouteEnabled);
            SaveDestinationAddress(writer);
            writer.WriteElementString("LowLQI", LowLQI);
            writer.WriteElementString("HighLQI", HighLQI);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
