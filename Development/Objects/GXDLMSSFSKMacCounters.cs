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
    /// <para>Records synchronisation history, repeated traffic and frame integrity results on an S-FSK network.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, inspect synchronisation losses and CRC failures when a meter repeatedly disappears from the network.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSSFSKMacCounters" />.</para>
    /// <para>COSEM interface class 53.</para>
    /// </remarks>
    public class GXDLMSSFSKMacCounters : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSFSKMacCounters" /> class.
        /// </summary>
        public GXDLMSSFSKMacCounters()
        : this("0.0.26.3.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSFSKMacCounters" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSSFSKMacCounters(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSSFSKMacCounters" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSSFSKMacCounters(string ln, ushort sn)
        : base(ObjectType.SFSKMacCounters, ln, sn)
        {
            SynchronizationRegister = new List<KeyValuePair<ushort, uint>>();
            BroadcastFramesCounter = new List<KeyValuePair<ushort, uint>>();
        }


        /// <summary>
        /// <para>Records how often the device has synchronised with each initiator.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (SynchronizationRegister).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<KeyValuePair<UInt16, UInt32>> SynchronizationRegister
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the number of desynchronizations caused by the physical layer.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Desynchronization listing).</para>
        /// </remarks>
        public UInt32 PhysicalLayerDesynchronization
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the number of desynchronizations caused by the not-addressed timeout.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Desynchronization listing).</para>
        /// </remarks>
        public UInt32 TimeOutNotAddressedDesynchronization
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the number of desynchronizations caused by the invalid-frame timeout.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Desynchronization listing).</para>
        /// </remarks>
        public UInt32 TimeOutFrameNotOkDesynchronization
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the number of desynchronizations caused by a write request.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Desynchronization listing).</para>
        /// </remarks>
        public UInt32 WriteRequestDesynchronization
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the number of desynchronizations caused by an unexpected initiator.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Desynchronization listing).</para>
        /// </remarks>
        public UInt32 WrongInitiatorDesynchronization
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts received broadcast frames separately for each source MAC address.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (BroadcastFramesCounter).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<KeyValuePair<UInt16, UInt32>> BroadcastFramesCounter
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts repetition phases in which the device forwards a received frame as a repeater. Several copies sent during one repetition phase count only once.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (RepetitionsCounter).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 RepetitionsCounter
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts transmission phases initiated by the device, including repetitions of its own frame. Forwarding a received frame is counted separately as a repetition phase.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (TransmissionsCounter).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 TransmissionsCounter
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts received frames that passed their CRC integrity check.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (CrcOkFramesCounter).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 CrcOkFramesCounter
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts received frames that failed their CRC integrity check.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (CrcNOkFramesCounter).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 CrcNOkFramesCounter
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, SynchronizationRegister, new object[] {PhysicalLayerDesynchronization, TimeOutNotAddressedDesynchronization, TimeOutFrameNotOkDesynchronization, WriteRequestDesynchronization, WrongInitiatorDesynchronization },
                              BroadcastFramesCounter, RepetitionsCounter, TransmissionsCounter, CrcOkFramesCounter, CrcNOkFramesCounter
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
            if (CanRead(2))
            {
                attributes.Add(2);
            }
            if (CanRead(3))
            {
                attributes.Add(3);
            }
            if (CanRead(4))
            {
                attributes.Add(4);
            }
            if (CanRead(5))
            {
                attributes.Add(5);
            }
            if (CanRead(6))
            {
                attributes.Add(6);
            }
            if (CanRead(7))
            {
                attributes.Add(7);
            }
            if (CanRead(8))
            {
                attributes.Add(8);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "SynchronizationRegister", "Desynchronization listing", "BroadcastFramesCounter",
                              "RepetitionsCounter", "TransmissionsCounter", "CrcOkFramesCounter", "CrcNOkFramesCounter"
                            };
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
            return 8;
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
                    ret = DataType.Array;
                    break;
                case 3:
                    ret = DataType.Structure;
                    break;
                case 4:
                    ret = DataType.Array;
                    break;
                case 5:
                    ret = DataType.UInt32;
                    break;
                case 6:
                    ret = DataType.UInt32;
                    break;
                case 7:
                    ret = DataType.UInt32;
                    break;
                case 8:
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
                    {
                        GXByteBuffer bb = new GXByteBuffer();
                        bb.SetUInt8(DataType.Array);
                        if (SynchronizationRegister == null)
                        {
                            bb.SetUInt8(0);
                        }
                        else
                        {
                            GXCommon.SetObjectCount(SynchronizationRegister.Count, bb);
                            foreach (var it in SynchronizationRegister)
                            {
                                bb.SetUInt8(DataType.Structure);
                                bb.SetUInt8(2);
                                GXCommon.SetData(settings, bb, DataType.UInt16, it.Key);
                                GXCommon.SetData(settings, bb, DataType.UInt32, it.Value);
                            }
                        }
                        ret = bb.Array();
                    }
                    break;
                case 3:
                    {
                        GXByteBuffer bb = new GXByteBuffer();
                        bb.SetUInt8(DataType.Structure);
                        bb.SetUInt8(5);
                        GXCommon.SetData(settings, bb, DataType.UInt32, PhysicalLayerDesynchronization);
                        GXCommon.SetData(settings, bb, DataType.UInt32, TimeOutNotAddressedDesynchronization);
                        GXCommon.SetData(settings, bb, DataType.UInt32, TimeOutFrameNotOkDesynchronization);
                        GXCommon.SetData(settings, bb, DataType.UInt32, WriteRequestDesynchronization);
                        GXCommon.SetData(settings, bb, DataType.UInt32, WrongInitiatorDesynchronization);
                        ret = bb.Array();
                    }
                    break;
                case 4:
                    {
                        GXByteBuffer bb = new GXByteBuffer();
                        bb.SetUInt8(DataType.Array);
                        if (BroadcastFramesCounter == null)
                        {
                            bb.SetUInt8(0);
                        }
                        else
                        {
                            GXCommon.SetObjectCount(BroadcastFramesCounter.Count, bb);
                            foreach (var it in BroadcastFramesCounter)
                            {
                                bb.SetUInt8(DataType.Structure);
                                bb.SetUInt8(2);
                                GXCommon.SetData(settings, bb, DataType.UInt16, it.Key);
                                GXCommon.SetData(settings, bb, DataType.UInt32, it.Value);
                            }
                        }
                        ret = bb.Array();
                    }
                    break;
                case 5:
                    ret = RepetitionsCounter;
                    break;
                case 6:
                    ret = TransmissionsCounter;
                    break;
                case 7:
                    ret = CrcOkFramesCounter;
                    break;
                case 8:
                    ret = CrcNOkFramesCounter;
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
                    {
                        SynchronizationRegister.Clear();
                        if (e.Value != null)
                        {
                            foreach (object tmp in (IEnumerable<object>)e.Value)
                            {
                                List<object> it;
                                if (tmp is List<object>)
                                {
                                    it = (List<object>)tmp;
                                }
                                else
                                {
                                    it = new List<object>((object[])tmp);
                                }
                                SynchronizationRegister.Add(new KeyValuePair<ushort, uint>((ushort)it[0], (uint)it[1]));
                            }
                        }
                    }
                    break;
                case 3:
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
                            PhysicalLayerDesynchronization = (uint)tmp[0];
                            TimeOutNotAddressedDesynchronization = (uint)tmp[1];
                            TimeOutFrameNotOkDesynchronization = (uint)tmp[2];
                            WriteRequestDesynchronization = (uint)tmp[3];
                            WrongInitiatorDesynchronization = (uint)tmp[4];
                        }
                        else
                        {
                            PhysicalLayerDesynchronization = 0;
                            TimeOutNotAddressedDesynchronization = 0;
                            TimeOutFrameNotOkDesynchronization = 0;
                            WriteRequestDesynchronization = 0;
                            WrongInitiatorDesynchronization = 0;
                        }
                    }
                    break;
                case 4:
                    {
                        BroadcastFramesCounter.Clear();
                        if (e.Value != null)
                        {
                            foreach (List<object> it in (IEnumerable<object>)e.Value)
                            {
                                BroadcastFramesCounter.Add(new KeyValuePair<ushort, uint>((ushort)it[0], (uint)it[1]));
                            }
                        }
                    }
                    break;
                case 5:
                    RepetitionsCounter = (uint)e.Value;
                    break;
                case 6:
                    TransmissionsCounter = (uint)e.Value;
                    break;
                case 7:
                    CrcOkFramesCounter = (uint)e.Value;
                    break;
                case 8:
                    CrcNOkFramesCounter = (uint)e.Value;
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            SynchronizationRegister.Clear();
            if (reader.IsStartElement("SynchronizationRegisters", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    UInt16 k = (UInt16)reader.ReadElementContentAsInt("Key");
                    UInt32 v = (UInt32)reader.ReadElementContentAsInt("Value");
                    SynchronizationRegister.Add(new KeyValuePair<UInt16, UInt32>(k, v));
                }
                reader.ReadEndElement("SynchronizationRegisters");
            }
            PhysicalLayerDesynchronization = (UInt16)reader.ReadElementContentAsInt("PhysicalLayerDesynchronization");
            TimeOutNotAddressedDesynchronization = (UInt16)reader.ReadElementContentAsInt("TimeOutNotAddressedDesynchronization");
            TimeOutFrameNotOkDesynchronization = (UInt16)reader.ReadElementContentAsInt("TimeOutFrameNotOkDesynchronization");
            WriteRequestDesynchronization = (UInt16)reader.ReadElementContentAsInt("WriteRequestDesynchronization");
            WrongInitiatorDesynchronization = (UInt16)reader.ReadElementContentAsInt("WrongInitiatorDesynchronization");
            BroadcastFramesCounter.Clear();
            if (reader.IsStartElement("BroadcastFramesCounters", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    UInt16 k = (UInt16)reader.ReadElementContentAsInt("Key");
                    UInt32 v = (UInt32)reader.ReadElementContentAsInt("Value");
                    BroadcastFramesCounter.Add(new KeyValuePair<UInt16, UInt32>(k, v));
                }
                reader.ReadEndElement("BroadcastFramesCounters");
            }
            RepetitionsCounter = (UInt16)reader.ReadElementContentAsInt("RepetitionsCounter");
            TransmissionsCounter = (UInt16)reader.ReadElementContentAsInt("TransmissionsCounter");
            CrcOkFramesCounter = (UInt16)reader.ReadElementContentAsInt("CrcOkFramesCounter");
            CrcNOkFramesCounter = (UInt16)reader.ReadElementContentAsInt("CrcNOkFramesCounter");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            if (SynchronizationRegister != null)
            {
                writer.WriteStartElement("SynchronizationRegisters");
                foreach (KeyValuePair<UInt16, UInt32> it in SynchronizationRegister)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Key", it.Key);
                    writer.WriteElementString("Value", it.Value);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
            writer.WriteElementString("PhysicalLayerDesynchronization", PhysicalLayerDesynchronization);
            writer.WriteElementString("TimeOutNotAddressedDesynchronization", TimeOutNotAddressedDesynchronization);
            writer.WriteElementString("TimeOutFrameNotOkDesynchronization", TimeOutFrameNotOkDesynchronization);
            writer.WriteElementString("WriteRequestDesynchronization", WriteRequestDesynchronization);
            writer.WriteElementString("WrongInitiatorDesynchronization", WrongInitiatorDesynchronization);
            if (BroadcastFramesCounter != null)
            {
                writer.WriteStartElement("BroadcastFramesCounters");
                foreach (KeyValuePair<UInt16, UInt32> it in BroadcastFramesCounter)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Key", it.Key);
                    writer.WriteElementString("Value", it.Value);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
            writer.WriteElementString("RepetitionsCounter", RepetitionsCounter);
            writer.WriteElementString("TransmissionsCounter", TransmissionsCounter);
            writer.WriteElementString("CrcOkFramesCounter", CrcOkFramesCounter);
            writer.WriteElementString("CrcNOkFramesCounter", CrcNOkFramesCounter);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
