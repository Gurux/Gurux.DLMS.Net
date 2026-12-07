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
    /// <para>Shows a PRIME node's assigned identities, network role and current beacon arrangement.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, check whether a meter is connected as a terminal or forwarding traffic as a switch.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSPrimeNbOfdmPlcMacFunctionalParameters" />.</para>
    /// <para>COSEM interface class 83.</para>
    /// </remarks>
    public class GXDLMSPrimeNbOfdmPlcMacFunctionalParameters : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcMacFunctionalParameters" /> class.
        /// </summary>
        public GXDLMSPrimeNbOfdmPlcMacFunctionalParameters()
        : this("0.0.28.3.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcMacFunctionalParameters" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSPrimeNbOfdmPlcMacFunctionalParameters(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcMacFunctionalParameters" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSPrimeNbOfdmPlcMacFunctionalParameters(string ln, ushort sn)
        : base(ObjectType.PrimeNbOfdmPlcMacFunctionalParameters, ln, sn)
        {
        }

        /// <summary>
        /// <para>Contains the local node identifier assigned when this node registered.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (LnId).</para>
        /// </remarks>
        [XmlIgnore()]
        public short LnId
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the local switch identifier assigned when the node became a switch. It is not used while the node is a terminal.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (LsId).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte LsId
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the switch through which this node joins the subnetwork. It does not apply to a base node.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (SId).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte SId
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the subnetwork address to which the node is registered.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (SNa).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] Sna
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports whether the node is disconnected, a terminal, a switch or a base node.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (State).</para>
        /// </remarks>
        [XmlIgnore()]
        public MacState State
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the length, in symbols, of the shared contention period in the current frame.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (ScpLength).</para>
        /// </remarks>
        [XmlIgnore()]
        public Int16 ScpLength
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows how deep this node is in the subnetwork hierarchy.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (NodeHierarchyLevel).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte NodeHierarchyLevel

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows how many beacon slots are provided in the current frame.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (BeaconSlotCount).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte BeaconSlotCount

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the slot in which this node receives its parent switch's beacon.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (BeaconRxSlot).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte BeaconRxSlot

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the slot in which this node sends its own beacon, when its role requires one.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 11 (BeaconTxSlot).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte BeaconTxSlot

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the number of frames between received beacons. Zero means a beacon is received in every frame.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 12 (BeaconRxFrequency).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte BeaconRxFrequency

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the number of frames between transmitted beacons. Zero means a beacon is sent in every frame.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 13 (BeaconTxFrequency).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte BeaconTxFrequency

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows supported functions, such as switching, multicast, retransmission and direct connections, as capability flags.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 14 (Capabilities).</para>
        /// </remarks>
        [XmlIgnore()]
        public MacCapabilities Capabilities

        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, LnId, LsId, SId, Sna , State, ScpLength, NodeHierarchyLevel, BeaconSlotCount,
                BeaconRxSlot, BeaconTxSlot, BeaconRxFrequency , BeaconTxFrequency, Capabilities };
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
            //LnId
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //LsId
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //SId
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //SNa
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //State
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //ScpLength
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //NodeHierarchyLevel
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            //BeaconSlotCount
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //BeaconRxSlot
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            //BeaconTxSlot
            if (all || CanRead(11))
            {
                attributes.Add(11);
            }
            //BeaconRxFrequency
            if (all || CanRead(12))
            {
                attributes.Add(12);
            }
            //BeaconTxFrequency
            if (all || CanRead(13))
            {
                attributes.Add(13);
            }
            //Capabilities
            if (all || CanRead(14))
            {
                attributes.Add(14);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "LnId", "LsId", "SId", "SNa" , "State", "ScpLength",
                "NodeHierarchyLevel", "BeaconSlotCount", "BeaconRxSlot", "BeaconTxSlot", "BeaconRxFrequency" , "BeaconTxFrequency", "Capabilities" };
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
            return 14;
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
                    return DataType.Int16;
                case 3:
                    return DataType.UInt8;
                case 4:
                    return DataType.UInt8;
                case 5:
                    return DataType.OctetString;
                case 6:
                    return DataType.Enum;
                case 7:
                    return DataType.Int16;
                case 8:
                    return DataType.UInt8;
                case 9:
                    return DataType.UInt8;
                case 10:
                    return DataType.UInt8;
                case 11:
                    return DataType.UInt8;
                case 12:
                    return DataType.UInt8;
                case 13:
                    return DataType.UInt8;
                case 14:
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
                    return LnId;
                case 3:
                    return LsId;
                case 4:
                    return SId;
                case 5:
                    return Sna;
                case 6:
                    return State;
                case 7:
                    return ScpLength;
                case 8:
                    return NodeHierarchyLevel;
                case 9:
                    return BeaconSlotCount;
                case 10:
                    return BeaconRxSlot;
                case 11:
                    return BeaconTxSlot;
                case 12:
                    return BeaconRxFrequency;
                case 13:
                    return BeaconTxFrequency;
                case 14:
                    return Capabilities;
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
                    LnId = Convert.ToInt16(e.Value);
                    break;
                case 3:
                    LsId = Convert.ToByte(e.Value);
                    break;
                case 4:
                    SId = Convert.ToByte(e.Value);
                    break;
                case 5:
                    Sna = (byte[])e.Value;
                    break;
                case 6:
                    State = (MacState)Convert.ToByte(e.Value);
                    break;
                case 7:
                    ScpLength = Convert.ToInt16(e.Value);
                    break;
                case 8:
                    NodeHierarchyLevel = Convert.ToByte(e.Value);
                    break;
                case 9:
                    BeaconSlotCount = Convert.ToByte(e.Value);
                    break;
                case 10:
                    BeaconRxSlot = Convert.ToByte(e.Value);
                    break;
                case 11:
                    BeaconTxSlot = Convert.ToByte(e.Value);
                    break;
                case 12:
                    BeaconRxFrequency = Convert.ToByte(e.Value);
                    break;
                case 13:
                    BeaconTxFrequency = Convert.ToByte(e.Value);
                    break;
                case 14:
                    Capabilities = (MacCapabilities)Convert.ToUInt16(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            LnId = (short)reader.ReadElementContentAsInt("LnId");
            LsId = (byte)reader.ReadElementContentAsInt("LsId");
            SId = (byte)reader.ReadElementContentAsInt("SId");
            Sna = GXCommon.HexToBytes(reader.ReadElementContentAsString("SNa"));
            State = (MacState)reader.ReadElementContentAsInt("State");
            ScpLength = (byte)reader.ReadElementContentAsInt("ScpLength");
            NodeHierarchyLevel = (byte)reader.ReadElementContentAsInt("NodeHierarchyLevel");
            BeaconSlotCount = (byte)reader.ReadElementContentAsInt("BeaconSlotCount");
            BeaconRxSlot = (byte)reader.ReadElementContentAsInt("BeaconRxSlot");
            BeaconTxSlot = (byte)reader.ReadElementContentAsInt("BeaconTxSlot");
            BeaconRxFrequency = (byte)reader.ReadElementContentAsInt("BeaconRxFrequency");
            BeaconTxFrequency = (byte)reader.ReadElementContentAsInt("BeaconTxFrequency");
            Capabilities = (MacCapabilities)reader.ReadElementContentAsInt("Capabilities");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("LnId", LnId);
            writer.WriteElementString("LsId", LsId);
            writer.WriteElementString("SId", SId);
            writer.WriteElementString("SNa", GXCommon.ToHex(Sna, false));
            writer.WriteElementString("State", (int)State);
            writer.WriteElementString("ScpLength", ScpLength);
            writer.WriteElementString("NodeHierarchyLevel", NodeHierarchyLevel);
            writer.WriteElementString("BeaconSlotCount", BeaconSlotCount);
            writer.WriteElementString("BeaconRxSlot", BeaconRxSlot);
            writer.WriteElementString("BeaconTxSlot", BeaconTxSlot);
            writer.WriteElementString("BeaconRxFrequency", BeaconRxFrequency);
            writer.WriteElementString("BeaconTxFrequency", BeaconTxFrequency);
            writer.WriteElementString("Capabilities", (int)Capabilities);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
