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
    /// <para>Configures the radio frequency signalling used over the power line and the device's link layer addressing and repeater behaviour.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, check signalling frequencies and the initiator address when a meter cannot synchronise with its concentrator.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSSFSKPhyMacSetUp" />.</para>
    /// <para>COSEM interface class 50.</para>
    /// </remarks>
    public class GXDLMSSFSKPhyMacSetUp : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// <para>Identifies the mains electrical phase used by the initiator.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (InitiatorElectricalPhase).</para>
        /// </remarks>
        [XmlIgnore()]
        public InitiatorElectricalPhase InitiatorElectricalPhase
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the electrical phase difference between this device and its initiator.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (DeltaElectricalPhase).</para>
        /// </remarks>
        [XmlIgnore()]
        public DeltaElectricalPhase DeltaElectricalPhase
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits the amplification used when receiving power line signals.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (MaxReceivingGain).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MaxReceivingGain
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits the signal gain used when transmitting onto the power line.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (MaxTransmittingGain).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MaxTransmittingGain
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the received signal level that allows a sufficiently strong initiator to be selected promptly.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (SearchInitiatorThreshold).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte SearchInitiatorThreshold
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the mark frequency of the S-FSK power-line carrier.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Frequency).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 MarkFrequency
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the space frequency of the S-FSK power-line carrier.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Frequency).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 SpaceFrequency
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the individual MAC address used to select this device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (MacAddress).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 MacAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists group MAC addresses for which this device accepts traffic.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (MacGroupAddresses).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16[] MacGroupAddresses
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Controls whether the device may act as a repeater, including automatic repeater selection where supported.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (Repeater).</para>
        /// </remarks>
        [XmlIgnore()]
        public Repeater Repeater
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports whether the device is currently acting as a repeater.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 11 (RepeaterStatus).</para>
        /// </remarks>
        [XmlIgnore()]
        public bool RepeaterStatus
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Records the smallest difference between initial and remaining forwarding credit seen in valid addressed frames. It helps indicate the repetition distance from the sender.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 12 (MinDeltaCredit).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MinDeltaCredit
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the MAC address of the initiator used for synchronisation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 13 (InitiatorMacAddress).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 InitiatorMacAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports whether the device is locked to its initiator for synchronisation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 14 (SynchronizationLocked).</para>
        /// </remarks>
        [XmlIgnore()]
        public bool SynchronizationLocked
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects the bit rate used for S-FSK transmissions.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 15 (TransmissionSpeed).</para>
        /// </remarks>
        [XmlIgnore()]
        public BaudRate TransmissionSpeed
        {
            get;
            set;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSFSKPhyMacSetUp" /> class.
        /// </summary>
        public GXDLMSSFSKPhyMacSetUp()
        : this("0.0.26.0.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSFSKPhyMacSetUp" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSSFSKPhyMacSetUp(string ln)
        : base(ObjectType.SFSKPhyMacSetUp, ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSFSKPhyMacSetUp" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSSFSKPhyMacSetUp(string ln, ushort sn)
        : base(ObjectType.SFSKPhyMacSetUp, ln, sn)
        {
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, InitiatorElectricalPhase, DeltaElectricalPhase, MaxReceivingGain,
                              MaxTransmittingGain, SearchInitiatorThreshold, new Object[] { MarkFrequency, SpaceFrequency },
                              MacAddress, MacGroupAddresses, Repeater, RepeaterStatus, MinDeltaCredit, InitiatorMacAddress,
                              SynchronizationLocked, TransmissionSpeed
                            };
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
            //InitiatorElectricalPhase
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //DeltaElectricalPhase
            attributes.Add(3);

            //MaxReceivingGain
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //MaxTransmittingGain
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //SearchInitiatorThreshold
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //MarkFrequency, SpaceFrequency
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //MacAddress
            attributes.Add(8);

            //MacGroupAddresses
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //Repeater
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            //RepeaterStatus
            attributes.Add(11);

            //MinDeltaCredit
            attributes.Add(12);

            //InitiatorMacAddress,
            attributes.Add(13);

            //SynchronizationLocked
            attributes.Add(14);

            //TransmissionSpeed
            if (all || CanRead(15))
            {
                attributes.Add(15);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "InitiatorElectricalPhase", "DeltaElectricalPhase", "MaxReceivingGain",
                              "MaxTransmittingGain", "SearchInitiatorThreshold", "Frequency",
                              "MacAddress", "MacGroupAddresses", "Repeater", "RepeaterStatus", "MinDeltaCredit", "InitiatorMacAddress",
                              "SynchronizationLocked", "TransmissionSpeed"
                            };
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
            return 15;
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
            //LogicalName
            switch (index)
            {
                case 1:
                    ret = DataType.OctetString;
                    break;
                case 2:
                    ret = DataType.Enum;
                    break;
                case 3:
                    ret = DataType.Enum;
                    break;
                case 4:
                    ret = DataType.UInt8;
                    break;
                case 5:
                    ret = DataType.UInt8;
                    break;
                case 6:
                    ret = DataType.UInt8;
                    break;
                case 7:
                    ret = DataType.Structure;
                    break;
                case 8:
                    ret = DataType.UInt16;
                    break;
                case 9:
                    ret = DataType.Array;
                    break;
                case 10:
                    ret = DataType.Enum;
                    break;
                case 11:
                    ret = DataType.Boolean;
                    break;
                case 12:
                    ret = DataType.UInt8;
                    break;
                case 13:
                    ret = DataType.UInt16;
                    break;
                case 14:
                    ret = DataType.Boolean;
                    break;
                case 15:
                    ret = DataType.Enum;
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
                    ret = InitiatorElectricalPhase;
                    break;
                case 3:
                    ret = DeltaElectricalPhase;
                    break;
                case 4:
                    ret = MaxReceivingGain;
                    break;
                case 5:
                    ret = MaxTransmittingGain;
                    break;
                case 6:
                    ret = SearchInitiatorThreshold;
                    break;
                case 7:
                    {
                        GXByteBuffer bb = new GXByteBuffer();
                        bb.SetUInt8(DataType.Structure);
                        bb.SetUInt8(2);
                        GXCommon.SetData(settings, bb, DataType.UInt32, MarkFrequency);
                        GXCommon.SetData(settings, bb, DataType.UInt32, SpaceFrequency);
                        ret = bb.Array();
                        break;
                    }

                case 8:
                    ret = MacAddress;
                    break;
                case 9:
                    {
                        GXByteBuffer bb = new GXByteBuffer();
                        bb.SetUInt8(DataType.Array);
                        if (MacGroupAddresses == null)
                        {
                            bb.SetUInt8(0);
                        }
                        else
                        {
                            GXCommon.SetObjectCount(MacGroupAddresses.Length, bb);
                            foreach (ushort it in MacGroupAddresses)
                            {
                                GXCommon.SetData(settings, bb, DataType.UInt16, it);
                            }
                        }
                        ret = bb.Array();
                        break;
                    }

                case 10:
                    ret = Repeater;
                    break;
                case 11:
                    ret = RepeaterStatus;
                    break;
                case 12:
                    ret = MinDeltaCredit;
                    break;
                case 13:
                    ret = InitiatorMacAddress;
                    break;
                case 14:
                    ret = SynchronizationLocked;
                    break;
                case 15:
                    ret = TransmissionSpeed;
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
                    InitiatorElectricalPhase = (InitiatorElectricalPhase)Convert.ToInt32(e.Value);
                    break;
                case 3:
                    DeltaElectricalPhase = (DeltaElectricalPhase)Convert.ToInt32(e.Value);
                    break;
                case 4:
                    MaxReceivingGain = (byte)e.Value;
                    break;
                case 5:
                    MaxTransmittingGain = (byte)e.Value;
                    break;
                case 6:
                    SearchInitiatorThreshold = (byte)e.Value;
                    break;
                case 7:
                    {
                        if (e.Value != null)
                        {
                            List<object> tmp;
                            if (e.Value is List<object>)
                            {
                                tmp = (List<object>)e.Value;
                            }
                            else
                            {
                                tmp = new List<object>((object[])e.Value);
                            }
                            MarkFrequency = (uint)tmp[0];
                            SpaceFrequency = (uint)tmp[1];
                        }
                        else
                        {
                            MarkFrequency = 0;
                            SpaceFrequency = 0;
                        }

                        break;
                    }

                case 8:
                    MacAddress = (ushort)e.Value;
                    break;
                case 9:
                    {
                        List<ushort> list = new List<ushort>();
                        if (e.Value != null)
                        {
                            foreach (object it in (IEnumerable<object>)e.Value)
                            {
                                list.Add((ushort)it);
                            }
                        }
                        MacGroupAddresses = list.ToArray();
                        break;
                    }

                case 10:
                    Repeater = (Repeater)Convert.ToInt32(e.Value);
                    break;
                case 11:
                    RepeaterStatus = (bool)e.Value;
                    break;
                case 12:
                    MinDeltaCredit = (byte)e.Value;
                    break;
                case 13:
                    InitiatorMacAddress = (ushort)e.Value;
                    break;
                case 14:
                    SynchronizationLocked = (bool)e.Value;
                    break;
                case 15:
                    TransmissionSpeed = (BaudRate)Convert.ToInt32(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            InitiatorElectricalPhase = (InitiatorElectricalPhase)reader.ReadElementContentAsInt("InitiatorElectricalPhase");
            DeltaElectricalPhase = (DeltaElectricalPhase)reader.ReadElementContentAsInt("DeltaElectricalPhase");
            MaxReceivingGain = (byte)reader.ReadElementContentAsInt("MaxReceivingGain");
            MaxTransmittingGain = (byte)reader.ReadElementContentAsInt("MaxTransmittingGain");
            SearchInitiatorThreshold = (byte)reader.ReadElementContentAsInt("SearchInitiatorThreshold");
            MarkFrequency = (UInt32)reader.ReadElementContentAsInt("MarkFrequency");
            SpaceFrequency = (UInt32)reader.ReadElementContentAsInt("SpaceFrequency");
            MacAddress = (UInt16)reader.ReadElementContentAsInt("MacAddress");
            List<UInt16> list = new List<ushort>();
            if (reader.IsStartElement("MacGroupAddresses", true))
            {
                while (reader.IsStartElement("Value", false))
                {
                    list.Add((UInt16)reader.ReadElementContentAsInt("Value"));
                }
                reader.ReadEndElement("MacGroupAddresses");
            }
            MacGroupAddresses = list.ToArray();
            Repeater = (Repeater)reader.ReadElementContentAsInt("Repeater");
            RepeaterStatus = reader.ReadElementContentAsInt("RepeaterStatus") != 0;
            MinDeltaCredit = (byte)reader.ReadElementContentAsInt("MinDeltaCredit");
            InitiatorMacAddress = (UInt16)reader.ReadElementContentAsInt("InitiatorMacAddress");
            SynchronizationLocked = reader.ReadElementContentAsInt("SynchronizationLocked") != 0;
            TransmissionSpeed = (BaudRate)reader.ReadElementContentAsInt("TransmissionSpeed");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("InitiatorElectricalPhase", (int)InitiatorElectricalPhase);
            writer.WriteElementString("DeltaElectricalPhase", (int)DeltaElectricalPhase);
            writer.WriteElementString("MaxReceivingGain", MaxReceivingGain);
            writer.WriteElementString("MaxTransmittingGain", MaxTransmittingGain);
            writer.WriteElementString("SearchInitiatorThreshold", SearchInitiatorThreshold);
            writer.WriteElementString("MarkFrequency", MarkFrequency);
            writer.WriteElementString("SpaceFrequency", SpaceFrequency);
            writer.WriteElementString("MacAddress", MacAddress);
            writer.WriteStartElement("MacGroupAddresses");
            if (MacGroupAddresses != null)
            {
                foreach (UInt16 it in MacGroupAddresses)
                {
                    writer.WriteElementString("Value", it.ToString());
                }
            }
            writer.WriteEndElement();
            writer.WriteElementString("Repeater", (int)Repeater);
            writer.WriteElementString("RepeaterStatus", RepeaterStatus);
            writer.WriteElementString("MinDeltaCredit", MinDeltaCredit);
            writer.WriteElementString("InitiatorMacAddress", InitiatorMacAddress);
            writer.WriteElementString("SynchronizationLocked", SynchronizationLocked);
            writer.WriteElementString("TransmissionSpeed", (int)TransmissionSpeed);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
