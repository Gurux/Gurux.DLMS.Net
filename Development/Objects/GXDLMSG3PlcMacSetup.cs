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
    /// <para>Configures addressing, security and access to the shared power line channel for a G3 modem. Neighbour information helps the modem choose suitable transmission settings.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, check the network identifier and neighbour table while commissioning a meter on a G3 network.</para>
    /// <para><b>Versions</b></para>
    /// <para>The installed component exposes attributes 1-22 for versions 0 and 1, attributes 1-25 for version 2, and attributes 1-26 for version 3. Version 3 changes attribute 10 to the POS table entry lifetime.</para>
    /// <para>The component uses the version 1 field meanings for version 0 as well. It does not implement the original version 0 layout with 11 attributes and its different addressing, security and timer definitions.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSG3PlcMacSetup" />.</para>
    /// <para>COSEM interface class 91.</para>
    /// </remarks>
    public class GXDLMSG3PlcMacSetup : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>COSEM attribute 27, version 4 and later.</summary>
        public byte MacPosRecentEntryThreshold { get; set; } = 120;

        /// <summary>COSEM attribute 28, version 4 and later.</summary>
        public ushort MacPosRecentEntries { get; set; } = 1;

        /// <summary>COSEM attribute 29, version 4 and later.</summary>
        public byte MacPreambleLength { get; set; } = 8;

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSG3PlcMacSetup" /> class.
        /// </summary>
        public GXDLMSG3PlcMacSetup()
        : this("0.0.29.1.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSG3PlcMacSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSG3PlcMacSetup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSG3PlcMacSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSG3PlcMacSetup(string ln, ushort sn)
        : base(ObjectType.G3PlcMacSetup, ln, sn)
        {
            Version = 3;
            KeyTable = new List<DLMS.GXKeyValuePair<byte, byte[]>>();
            ShortAddress = 0xFFFF;
            RcCoord = 0xFFFF;
            PANId = 0xFFFF;
            FrameCounter = 0;
            //ToneMask
            TmrTtl = 2;
            MaxFrameRetries = 5;
            NeighbourTableEntryTtl = 255;
            HighPriorityWindowSize = 7;
            CscmFairnessLimit = 25;
            BeaconRandomizationWindowLength = 12;
            A = 8;
            K = 5;
            MinCwAttempts = 10;
            CenelecLegacyMode = 1;
            FccLegacyMode = 1;
            MaxBe = 8;
            MaxCsmaBackoffs = 50;
            MinBe = 3;
        }

        /// <summary>
        /// <para>Contains the short address used by this device on the local network.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x53.
        /// <para>COSEM attribute 2 (MacShortAddress).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 ShortAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the route cost to the coordinator for use in beacon announcements.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x10F.
        /// <para>COSEM attribute 3 (MacRcCoord).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 RcCoord
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the personal area network to which the device belongs.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x50.
        /// <para>COSEM attribute 4 (MacPANId).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 PANId
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Stores indexed encryption keys used to protect link layer frames.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x71.
        /// <para>COSEM attribute 5 (MacKeyTable).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXKeyValuePair<byte, byte[]>> KeyTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Tracks the security frame number used to distinguish new protected frames from replayed frames.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x77.
        /// <para>COSEM attribute 6 (MacFrameCounter).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 FrameCounter
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects which carrier frequencies the modem may use for communication.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x110.
        /// <para>COSEM attribute 7 (MacToneMask).</para>
        /// </remarks>
        [XmlIgnore()]
        public string ToneMask
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how long learned tone map settings remain usable before they need refreshing, in minutes.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x10D.
        /// <para>COSEM attribute 8 (MacTmrTtl).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte TmrTtl
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits how often a frame is sent again after an unsuccessful transmission.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x59.
        /// <para>COSEM attribute 9 (MacMaxFrameRetries).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MaxFrameRetries
        {
            get;
            set;
        }

        /// <summary>
        /// <para><b>MacNeighbourTableEntryTtl (versions 0-2)</b></para>
        /// <para>Sets how long a neighbour table entry remains valid, in minutes.</para>
        /// <para><b>MacPosTableEntryTtl (version 3)</b></para>
        /// <para>Sets how long direct-neighbour reachability entries in the POS table remain valid, in minutes.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x10E.
        /// <para>COSEM attribute 10 (MacNeighbourTableEntryTtl).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte NeighbourTableEntryTtl
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists nearby devices and learned settings such as usable tones, modulation, gain and link quality.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x010A.
        /// <para>COSEM attribute 11 (MacNeighbourTable).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSNeighbourTable[] NeighbourTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the number of channel access slots reserved for high priority traffic.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x0100.
        /// <para>COSEM attribute 12 (MacHighPriorityWindowSize).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte HighPriorityWindowSize
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the number of failed backoffs used by the fairness mechanism before resetting its waiting range.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x10C.
        /// <para>COSEM attribute 13 (MacCscmFairnessLimit).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte CscmFairnessLimit
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the time range over which beacon transmission is randomly delayed to reduce collisions.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x111.
        /// <para>COSEM attribute 14 (MacBeaconRandomizationWindowLength).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte BeaconRandomizationWindowLength
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Controls how quickly the adaptive contention window is reduced after channel access conditions improve.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x0112.
        /// <para>COSEM attribute 15 (MacA).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte A
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Adjusts the rate at which the channel access fairness limit adapts.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x113.
        /// <para>COSEM attribute 16 (MacK).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte K
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the number of consecutive transmission attempts made with the minimum contention window.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x114.
        /// <para>COSEM attribute 17 (MacMinCwAttempts).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MinCwAttempts
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports whether the modem uses older or newer interleaving behaviour in the CENELEC frequency band.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x115.
        /// <para>COSEM attribute 18 (MacCenelecLegacyMode).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte CenelecLegacyMode
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports whether the modem uses older or newer modulation and interleaving behaviour in the FCC frequency band.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x116.
        /// <para>COSEM attribute 19 (MacFCCLegacyMode).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte FccLegacyMode
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the upper limit of the exponent that determines the random channel access waiting range.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x47.
        /// <para>COSEM attribute 20 (MacMaxBe).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MaxBe
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits the number of times channel access may be deferred before an attempt fails.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x4E.
        /// <para>COSEM attribute 21 (MacMaxCsmaBackoffs).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MaxCsmaBackoffs
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the lower limit of the exponent that determines the random channel access waiting range.</para>
        /// </summary>
        /// <remarks>
        /// PIB attribute 0x4F.
        /// <para>COSEM attribute 22 (MacMinBe).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MinBe
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Controls whether broadcast transmissions use the maximum contention window to reduce collisions.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 23 (MacBroadcastMaxCwEnabled).</para>
        /// </remarks>
        [XmlIgnore()]
        public bool MacBroadcastMaxCwEnabled
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reduces the modem output level by the configured attenuation in decibels.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 24 (MacTransmitAtten).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MacTransmitAtten
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists devices within direct communication range, with information used to track their reachability.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 25 (MacPosTable).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSMacPosTable[] MacPosTable
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how long received frame identifiers are retained to recognise and reject duplicate frames.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 26 (MacDuplicateDetectionTtl).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MacDuplicateDetectionTtl
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            object[] result = new object[] { LogicalName, ShortAddress, RcCoord, PANId, KeyTable , FrameCounter ,
                ToneMask , TmrTtl , MaxFrameRetries , NeighbourTableEntryTtl , NeighbourTable , HighPriorityWindowSize,
            CscmFairnessLimit, BeaconRandomizationWindowLength, A, K, MinCwAttempts, CenelecLegacyMode,
                FccLegacyMode, MaxBe,MaxCsmaBackoffs, MinBe,
            MacBroadcastMaxCwEnabled, MacTransmitAtten, MacPosTable, MacDuplicateDetectionTtl};
            if (Version >= 4) {
                System.Array.Resize(ref result, 29);
                result[26] = MacPosRecentEntryThreshold;
                result[27] = MacPosRecentEntries;
                result[28] = MacPreambleLength;
            }
            return result;
        }

        /// <summary>
        /// Encodes G3-PLC MAC neighbour entries as a DLMS array.
        /// </summary>
        /// <param name="tables">The table entries to encode.</param>
        /// <returns>The DLMS-encoded array of MAC neighbour entries.</returns>
        private static byte[] GetNeighbourTables(GXDLMSNeighbourTable[] tables)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8((byte)DataType.Array);
            if (tables == null)
            {
                bb.SetUInt8(0);
            }
            else
            {
                GXCommon.SetObjectCount(tables.Length, bb);
                foreach (GXDLMSNeighbourTable it in tables)
                {
                    bb.SetUInt8((byte)DataType.Structure);
                    bb.SetUInt8(11);
                    GXCommon.SetData(null, bb, DataType.UInt16, it.ShortAddress);
                    GXCommon.SetData(null, bb, DataType.Boolean, it.Enabled);
                    GXCommon.SetData(null, bb, DataType.BitString, it.ToneMap);
                    GXCommon.SetData(null, bb, DataType.Enum, it.Modulation);
                    GXCommon.SetData(null, bb, DataType.Int8, it.TxGain);
                    GXCommon.SetData(null, bb, DataType.Enum, it.TxRes);
                    GXCommon.SetData(null, bb, DataType.BitString, it.TxCoeff);
                    GXCommon.SetData(null, bb, DataType.UInt8, it.Lqi);
                    GXCommon.SetData(null, bb, DataType.Int8, it.PhaseDifferential);
                    GXCommon.SetData(null, bb, DataType.UInt8, it.TMRValidTime);
                    GXCommon.SetData(null, bb, DataType.UInt8, it.NeighbourValidTime);
                }
            }
            return bb.Array();
        }

        /// <summary>
        /// Encodes G3-PLC MAC position entries as a DLMS array.
        /// </summary>
        /// <param name="tables">The table entries to encode.</param>
        /// <returns>The DLMS-encoded array of MAC position entries.</returns>
        private static byte[] GetPosTables(GXDLMSMacPosTable[] tables)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8((byte)DataType.Array);
            if (tables == null)
            {
                bb.SetUInt8(0);
            }
            else
            {
                GXCommon.SetObjectCount(tables.Length, bb);
                foreach (GXDLMSMacPosTable it in tables)
                {
                    bb.SetUInt8((byte)DataType.Structure);
                    bb.SetUInt8(3);
                    GXCommon.SetData(null, bb, DataType.UInt16, it.ShortAddress);
                    GXCommon.SetData(null, bb, DataType.UInt8, it.LQI);
                    GXCommon.SetData(null, bb, DataType.UInt8, it.ValidTime);
                }
            }
            return bb.Array();
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                List<GXDLMSNeighbourTable> list = new List<GXDLMSNeighbourTable>();
                UInt16 index = (UInt16)e.Value;
                foreach (GXDLMSNeighbourTable it in NeighbourTable)
                {
                    if (it.ShortAddress == index)
                    {
                        list.Add(it);
                    }
                }
                return GetNeighbourTables(list.ToArray());
            }
            else if (e.Index == 2)
            {
                List<GXDLMSMacPosTable> list = new List<GXDLMSMacPosTable>();
                UInt16 index = (UInt16)e.Value;
                foreach (GXDLMSMacPosTable it in MacPosTable)
                {
                    if (it.ShortAddress == index)
                    {
                        list.Add(it);
                    }
                }
                return GetPosTables(list.ToArray());

            }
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
            //MacShortAddress
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //MacRcCoord
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //MacPANId
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //MackeyTable
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //MacFrameCounter
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //MacToneMask
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //MacTmrTtl
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            //MacMaxFrameRetries
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //MacneighbourTableEntryTtl
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            //MacNeighbourTable
            if (all || CanRead(11))
            {
                attributes.Add(11);
            }
            //MachighPriorityWindowSize
            if (all || CanRead(12))
            {
                attributes.Add(12);
            }
            //MacCscmFairnessLimit
            if (all || CanRead(13))
            {
                attributes.Add(13);
            }
            //MacBeaconRandomizationWindowLength
            if (all || CanRead(14))
            {
                attributes.Add(14);
            }
            //MacA
            if (all || CanRead(15))
            {
                attributes.Add(15);
            }
            //MacK
            if (all || CanRead(16))
            {
                attributes.Add(16);
            }
            //MacMinCwAttempts
            if (all || CanRead(17))
            {
                attributes.Add(17);
            }
            //MacCenelecLegacyMode
            if (all || CanRead(18))
            {
                attributes.Add(18);
            }
            //MacFCCLegacyMode
            if (all || CanRead(19))
            {
                attributes.Add(19);
            }
            //MacMaxBe
            if (all || CanRead(20))
            {
                attributes.Add(20);
            }
            //MacMaxCsmaBackoffs,
            if (all || CanRead(21))
            {
                attributes.Add(21);
            }
            //MacMinBe
            if (all || CanRead(22))
            {
                attributes.Add(22);
            }
            //MacBroadcastMaxCwEnabled
            if (Version >= 2 && (all || CanRead(23)))
            {
                attributes.Add(23);
            }
            //MacTransmitAtten
            if (Version >= 2 && (all || CanRead(24)))
            {
                attributes.Add(24);
            }
            //MacPosTable
            if (Version >= 2 && (all || CanRead(25)))
            {
                attributes.Add(25);
            }
            //MacDuplicateDetectionTtl
            if (Version > 2)
            {
                if (all || CanRead(26))
                {
                    attributes.Add(26);
                }
            }
            if (Version >= 4) {
                for (int i = 27; i <= 29; ++i) {
                    if (all || CanRead(i)) { attributes.Add(i); }
                }
            }
            return attributes.ToArray();
        }

        /// <summary>
        /// Retrieves the MAC neighbour table.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="address">MAC short address</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <seealso cref="ParseNeighbourTableEntry(GXByteBuffer)" />
        public byte[][] GetNeighbourTableEntry(GXDLMSClient client, UInt16 address)
        {
            return client.Method(this, 1, address);
        }

        /// <summary>
        /// Converts decoded G3-PLC MAC neighbour structures into local table entries.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The neighbour table entries decoded from the value.</returns>
        private static GXDLMSNeighbourTable[] ParseNeighbourTableEntry(object value)
        {
            List<GXDLMSNeighbourTable> list = new List<GXDLMSNeighbourTable>();
            if (value != null)
            {
                foreach (object tmp in (IEnumerable<object>)value)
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
                    GXDLMSNeighbourTable it = new GXDLMSNeighbourTable();
                    it.ShortAddress = Convert.ToUInt16(arr[0]);
                    it.Enabled = Convert.ToBoolean(arr[1]);
                    it.ToneMap = Convert.ToString(arr[2]);
                    it.Modulation = (Modulation)Convert.ToInt32(arr[3]);
                    it.TxGain = Convert.ToSByte(arr[4]);
                    it.TxRes = (GainResolution)Convert.ToInt32(arr[5]);
                    it.TxCoeff = Convert.ToString(arr[6]);
                    it.Lqi = Convert.ToByte(arr[7]);
                    it.PhaseDifferential = Convert.ToSByte(arr[8]);
                    it.TMRValidTime = Convert.ToByte(arr[9]);
                    it.NeighbourValidTime = Convert.ToByte(arr[10]);
                    list.Add(it);
                }
            }
            return list.ToArray();
        }

        /// <summary>
        /// Decodes the neighbour-table entries returned by the device.
        /// </summary>
        /// <param name="reply">Received reply</param>
        /// <returns>The decoded neighbour-table entries.</returns>
        /// <seealso cref="GetNeighbourTableEntry" />
        public GXDLMSNeighbourTable[] ParseNeighbourTableEntry(GXByteBuffer reply)
        {
            GXDataInfo info = new GXDataInfo();
            object value = GXCommon.GetData(null, reply, info);
            return ParseNeighbourTableEntry(value);
        }

        /// <summary>
        /// Retrieves the mac POS table.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="address">MAC short address</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        /// <seealso cref="ParsePosTableEntry(GXByteBuffer)" />
        public byte[][] GetPosTableEntry(GXDLMSClient client, UInt16 address)
        {
            return client.Method(this, 2, address);
        }

        /// <summary>
        /// Converts decoded G3-PLC MAC position structures into local table entries.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <returns>The MAC position entries decoded from the value.</returns>
        private static GXDLMSMacPosTable[] ParsePosTableEntry(object value)
        {
            List<GXDLMSMacPosTable> list = new List<GXDLMSMacPosTable>();
            if (value != null)
            {
                foreach (object tmp in (IEnumerable<object>)value)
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
                    GXDLMSMacPosTable it = new GXDLMSMacPosTable();
                    it.ShortAddress = Convert.ToUInt16(arr[0]);
                    it.LQI = Convert.ToByte(arr[1]);
                    it.ValidTime = Convert.ToByte(arr[2]);
                    list.Add(it);
                }
            }
            return list.ToArray();
        }

        /// <summary>
        /// Decodes the MAC position-table entries returned by the device.
        /// </summary>
        /// <param name="reply">Received reply</param>
        /// <returns>The decoded MAC position-table entries.</returns>
        /// <seealso cref="GetPosTableEntry" />
        public GXDLMSMacPosTable[] ParsePosTableEntry(GXByteBuffer reply)
        {
            GXDataInfo info = new GXDataInfo();
            object value = GXCommon.GetData(null, reply, info);
            return ParsePosTableEntry(value);
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            string[] result = new string[] { Internal.GXCommon.GetLogicalNameString(), "MacShortAddress", "MacRcCoord", "MacPANId", "MacKeyTable ", "MacFrameCounter",
                "MacToneMask", "MacTmrTtl", "MacMaxFrameRetries", "MacNeighbourTableEntryTtl", "MacNeighbourTable", "MacHighPriorityWindowSize",
                "MacCscmFairnessLimit", "MacBeaconRandomizationWindowLength", "MacA", "MacK", "MacMinCwAttempts", "MacCenelecLegacyMode",
                "MacFCCLegacyMode", "MacMaxBe", "MacMaxCsmaBackoffs", "MacMinBe",
            "MacBroadcastMaxCwEnabled", "MacTransmitAtten", "MacPosTable", "MacDuplicateDetectionTtl"};
            if (Version >= 4) {
                System.Array.Resize(ref result, 29);
                result[26] = "Mac pos recent entry threshold";
                result[27] = "Mac pos recent entries";
                result[28] = "Mac preamble length";
            }
            return result;
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "MAC get neighbour table entry", "MAC get POS tableentry" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 4;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            if (Version >= 4) { return 29; }
            if (Version >= 3)
            {
                return 26;
            }
            if (Version == 2)
            {
                return 25;
            }
            return 22;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            if (Version >= 3)
            {
                return 2;
            }
            return 1;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            if (Version >= 4) {
                switch (index) {
                case 27: return DataType.UInt8;
                case 28: return DataType.UInt16;
                case 29: return DataType.UInt8;
                default: break;
                }
            }
            switch (index)
            {
                case 1:
                    return DataType.OctetString;
                case 2:
                    return DataType.UInt16;
                //MacRcCoord
                case 3:
                    return DataType.UInt16;
                //MacPANId
                case 4:
                    return DataType.UInt16;
                //MackeyTable
                case 5:
                    return DataType.Array;
                //MacFrameCounter
                case 6:
                    return DataType.UInt32;
                //MacToneMask
                case 7:
                    return DataType.BitString;
                //MacTmrTtl
                case 8:
                    return DataType.UInt8;
                //MacMaxFrameRetries
                case 9:
                    return DataType.UInt8;
                //MacneighbourTableEntryTtl
                case 10:
                    return DataType.UInt8;
                //MacNeighbourTable
                case 11:
                    return DataType.Array;
                //MachighPriorityWindowSize
                case 12:
                    return DataType.UInt8;
                //MacCscmFairnessLimit
                case 13:
                    return DataType.UInt8;
                //MacBeaconRandomizationWindowLength
                case 14:
                    return DataType.UInt8;
                //MacA
                case 15:
                    return DataType.UInt8;
                //MacK
                case 16:
                    return DataType.UInt8;
                //MacMinCwAttempts
                case 17:
                    return DataType.UInt8;
                //MacCenelecLegacyMode
                case 18:
                    return DataType.UInt8;
                //MacFCCLegacyMode
                case 19:
                    return DataType.UInt8;
                //MacMaxBe
                case 20:
                    return DataType.UInt8;
                //MacMaxCsmaBackoffs
                case 21:
                    return DataType.UInt8;
                //MacMinBe
                case 22:
                    return DataType.UInt8;
                //MacBroadcastMaxCwEnabled
                case 23:
                    return DataType.Boolean;
                //MacTransmitAtten
                case 24:
                    return DataType.UInt8;
                //MacPosTable
                case 25:
                    return DataType.Array;
                case 26:
                    //MacDuplicateDetectionTtl
                    return DataType.UInt8;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (Version >= 4) {
                switch (e.Index) {
                case 27: return MacPosRecentEntryThreshold;
                case 28: return MacPosRecentEntries;
                case 29: return MacPreambleLength;
                default: break;
                }
            }
            object ret;
            switch (e.Index)
            {
                case 1:
                    ret = GXCommon.LogicalNameToBytes(LogicalName);
                    break;
                case 2:
                    ret = ShortAddress;
                    break;
                case 3:
                    ret = RcCoord;
                    break;
                case 4:
                    ret = PANId;
                    break;
                case 5:
                    {
                        GXByteBuffer bb = new GXByteBuffer();
                        bb.SetUInt8((byte)DataType.Array);
                        if (KeyTable == null)
                        {
                            bb.SetUInt8(0);
                        }
                        else
                        {
                            GXCommon.SetObjectCount(KeyTable.Count, bb);
                            foreach (GXKeyValuePair<byte, byte[]> it in KeyTable)
                            {
                                bb.SetUInt8((byte)DataType.Structure);
                                bb.SetUInt8(2);
                                GXCommon.SetData(settings, bb, DataType.UInt8, it.Key);
                                GXCommon.SetData(settings, bb, DataType.OctetString, it.Value);
                            }
                        }
                        ret = bb.Array();
                        break;
                    }
                case 6:
                    ret = FrameCounter;
                    break;
                case 7:
                    ret = ToneMask;
                    break;
                case 8:
                    ret = TmrTtl;
                    break;
                case 9:
                    ret = MaxFrameRetries;
                    break;
                case 10:
                    ret = NeighbourTableEntryTtl;
                    break;
                case 11:
                    ret = GetNeighbourTables(NeighbourTable);
                    break;
                case 12:
                    ret = HighPriorityWindowSize;
                    break;
                case 13:
                    ret = CscmFairnessLimit;
                    break;
                case 14:
                    ret = BeaconRandomizationWindowLength;
                    break;
                case 15:
                    ret = A;
                    break;
                case 16:
                    ret = K;
                    break;
                case 17:
                    ret = MinCwAttempts;
                    break;
                case 18:
                    ret = CenelecLegacyMode;
                    break;
                case 19:
                    ret = FccLegacyMode;
                    break;
                case 20:
                    ret = MaxBe;
                    break;
                case 21:
                    ret = MaxCsmaBackoffs;
                    break;
                case 22:
                    ret = MinBe;
                    break;
                case 23:
                    ret = MacBroadcastMaxCwEnabled;
                    break;
                case 24:
                    ret = MacTransmitAtten;
                    break;
                case 25:
                    ret = GetPosTables(MacPosTable);
                    break;
                case 26:
                    ret = MacDuplicateDetectionTtl;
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
            if (Version >= 4) {
                switch (e.Index) {
                case 27: MacPosRecentEntryThreshold = Convert.ToByte(e.Value); return;
                case 28: MacPosRecentEntries = Convert.ToUInt16(e.Value); return;
                case 29: MacPreambleLength = Convert.ToByte(e.Value); return;
                default: break;
                }
            }
            switch (e.Index)
            {
                case 1:
                    LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2:
                    ShortAddress = Convert.ToUInt16(e.Value);
                    break;
                case 3:
                    RcCoord = Convert.ToUInt16(e.Value);
                    break;
                case 4:
                    PANId = Convert.ToUInt16(e.Value);
                    break;
                case 5:
                    {
                        KeyTable.Clear();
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
                                KeyTable.Add(new GXKeyValuePair<byte, byte[]>(Convert.ToByte(arr[0]), (byte[])arr[1]));
                            }
                        }

                        break;
                    }

                case 6:
                    FrameCounter = Convert.ToUInt32(e.Value);
                    break;
                case 7:
                    ToneMask = Convert.ToString(e.Value);
                    break;
                case 8:
                    TmrTtl = Convert.ToByte(e.Value);
                    break;
                case 9:
                    MaxFrameRetries = Convert.ToByte(e.Value);
                    break;
                case 10:
                    NeighbourTableEntryTtl = Convert.ToByte(e.Value);
                    break;
                case 11:
                    NeighbourTable = ParseNeighbourTableEntry(e.Value);
                    break;
                case 12:
                    HighPriorityWindowSize = Convert.ToByte(e.Value);
                    break;
                case 13:
                    CscmFairnessLimit = Convert.ToByte(e.Value);
                    break;
                case 14:
                    BeaconRandomizationWindowLength = Convert.ToByte(e.Value);
                    break;
                case 15:
                    A = Convert.ToByte(e.Value);
                    break;
                case 16:
                    K = Convert.ToByte(e.Value);
                    break;
                case 17:
                    MinCwAttempts = Convert.ToByte(e.Value);
                    break;
                case 18:
                    CenelecLegacyMode = Convert.ToByte(e.Value);
                    break;
                case 19:
                    FccLegacyMode = Convert.ToByte(e.Value);
                    break;
                case 20:
                    MaxBe = Convert.ToByte(e.Value);
                    break;
                case 21:
                    MaxCsmaBackoffs = Convert.ToByte(e.Value);
                    break;
                case 22:
                    MinBe = Convert.ToByte(e.Value);
                    break;
                case 23:
                    MacBroadcastMaxCwEnabled = Convert.ToBoolean(e.Value);
                    break;
                case 24:
                    MacTransmitAtten = Convert.ToByte(e.Value);
                    break;
                case 25:
                    MacPosTable = ParsePosTableEntry(e.Value);
                    break;
                case 26:
                    MacDuplicateDetectionTtl = Convert.ToByte(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>
        /// Reads G3-PLC MAC key entries from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        private void LoadKeyTable(GXXmlReader reader)
        {
            KeyTable.Clear();
            if (reader.IsStartElement("KeyTable", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    byte k = (byte)reader.ReadElementContentAsInt("Key");
                    byte[] d = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("Data"));
                    KeyTable.Add(new GXKeyValuePair<byte, byte[]>(k, d));
                }
                reader.ReadEndElement("KeyTable");
            }
        }

        /// <summary>
        /// Reads G3-PLC MAC neighbour entries from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        private void LoadNeighbourTable(GXXmlReader reader)
        {
            List<GXDLMSNeighbourTable> list = new List<GXDLMSNeighbourTable>();
            if (reader.IsStartElement("NeighbourTable", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSNeighbourTable it = new GXDLMSNeighbourTable();
                    it.ShortAddress = (UInt16)reader.ReadElementContentAsInt("ShortAddress");
                    it.Enabled = reader.ReadElementContentAsInt("Enabled") != 0;
                    it.ToneMap = reader.ReadElementContentAsString("ToneMap");
                    it.Modulation = (Modulation)reader.ReadElementContentAsInt("Modulation");
                    it.TxGain = (sbyte)reader.ReadElementContentAsInt("TxGain");
                    it.TxRes = (GainResolution)reader.ReadElementContentAsInt("TxRes");
                    it.TxCoeff = reader.ReadElementContentAsString("TxCoeff");
                    it.Lqi = (byte)reader.ReadElementContentAsInt("Lqi");
                    it.PhaseDifferential = (sbyte)reader.ReadElementContentAsInt("PhaseDifferential");
                    it.TMRValidTime = (byte)reader.ReadElementContentAsInt("TMRValidTime");
                    it.NeighbourValidTime = (byte)reader.ReadElementContentAsInt("NeighbourValidTime");
                    list.Add(it);
                }
                reader.ReadEndElement("NeighbourTable");
            }
            NeighbourTable = list.ToArray();
        }


        /// <summary>
        /// Reads the G3-PLC MAC position table from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        private void LoadMacPosTable(GXXmlReader reader)
        {
            List<GXDLMSMacPosTable> list = new List<GXDLMSMacPosTable>();
            if (reader.IsStartElement("MacPosTable", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSMacPosTable it = new GXDLMSMacPosTable();
                    it.ShortAddress = (UInt16)reader.ReadElementContentAsInt("ShortAddress");
                    it.LQI = (byte)reader.ReadElementContentAsInt("LQI");
                    it.ValidTime = (byte)reader.ReadElementContentAsInt("ValidTime");
                    list.Add(it);
                }
                reader.ReadEndElement("MacPosTable");
            }
            MacPosTable = list.ToArray();
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            ShortAddress = (UInt16)reader.ReadElementContentAsInt("ShortAddress");
            RcCoord = (UInt16)reader.ReadElementContentAsInt("RcCoord");
            PANId = (UInt16)reader.ReadElementContentAsInt("PANId");
            LoadKeyTable(reader);
            FrameCounter = (UInt16)reader.ReadElementContentAsInt("FrameCounter");
            ToneMask = reader.ReadElementContentAsString("ToneMask");
            TmrTtl = (byte)reader.ReadElementContentAsInt("TmrTtl");
            MaxFrameRetries = (byte)reader.ReadElementContentAsInt("MaxFrameRetries");
            NeighbourTableEntryTtl = (byte)reader.ReadElementContentAsInt("NeighbourTableEntryTtl");
            LoadNeighbourTable(reader);
            HighPriorityWindowSize = (byte)reader.ReadElementContentAsInt("HighPriorityWindowSize");
            CscmFairnessLimit = (byte)reader.ReadElementContentAsInt("CscmFairnessLimit");
            BeaconRandomizationWindowLength = (byte)reader.ReadElementContentAsInt("BeaconRandomizationWindowLength");
            A = (byte)reader.ReadElementContentAsInt("A");
            K = (byte)reader.ReadElementContentAsInt("K");
            MinCwAttempts = (byte)reader.ReadElementContentAsInt("MinCwAttempts");
            CenelecLegacyMode = (byte)reader.ReadElementContentAsInt("CenelecLegacyMode");
            FccLegacyMode = (byte)reader.ReadElementContentAsInt("FccLegacyMode");
            MaxBe = (byte)reader.ReadElementContentAsInt("MaxBe");
            MaxCsmaBackoffs = (byte)reader.ReadElementContentAsInt("MaxCsmaBackoffs");
            MinBe = (byte)reader.ReadElementContentAsInt("MinBe");
            MacBroadcastMaxCwEnabled = reader.ReadElementContentAsInt("MacBroadcastMaxCwEnabled") != 0;
            MacTransmitAtten = (byte)reader.ReadElementContentAsInt("MacTransmitAtten");
            LoadMacPosTable(reader);
            MacDuplicateDetectionTtl = (byte)reader.ReadElementContentAsInt("MacDuplicateDetectionTtl");
        }

        /// <summary>
        /// Writes G3-PLC MAC key entries to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        void SaveKeyTable(GXXmlWriter writer)
        {
            writer.WriteStartElement("KeyTable");
            if (KeyTable != null)
            {
                foreach (GXKeyValuePair<byte, byte[]> it in KeyTable)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Key", it.Key);
                    writer.WriteElementString("Data", GXDLMSTranslator.ToHex(it.Value));
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();//KeyTable
        }

        /// <summary>
        /// Writes G3-PLC MAC neighbour entries to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        void SaveNeighbourTable(GXXmlWriter writer)
        {
            writer.WriteStartElement("NeighbourTable");
            if (NeighbourTable != null)
            {
                foreach (GXDLMSNeighbourTable it in NeighbourTable)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("ShortAddress", it.ShortAddress);
                    writer.WriteElementString("Enabled", it.Enabled);
                    writer.WriteElementString("ToneMap", it.ToneMap);
                    writer.WriteElementString("Modulation", (int)it.Modulation);
                    writer.WriteElementString("TxGain", it.TxGain);
                    writer.WriteElementString("TxRes", (int)it.TxRes);
                    writer.WriteElementString("TxCoeff", it.TxCoeff);
                    writer.WriteElementString("Lqi", it.Lqi);
                    writer.WriteElementString("PhaseDifferential", it.PhaseDifferential);
                    writer.WriteElementString("TMRValidTime", it.TMRValidTime);
                    writer.WriteElementString("NeighbourValidTime", it.NeighbourValidTime);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();//NeighbourTable
        }

        /// <summary>
        /// Writes the G3-PLC MAC position table to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        void SaveMacPosTable(GXXmlWriter writer)
        {
            writer.WriteStartElement("MacPosTable");
            if (MacPosTable != null)
            {
                foreach (GXDLMSMacPosTable it in MacPosTable)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("ShortAddress", it.ShortAddress);
                    writer.WriteElementString("LQI", it.LQI);
                    writer.WriteElementString("ValidTime", it.ValidTime);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();//MacPosTable
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("ShortAddress", ShortAddress);
            writer.WriteElementString("RcCoord", RcCoord);
            writer.WriteElementString("PANId", PANId);
            SaveKeyTable(writer);
            writer.WriteElementString("FrameCounter", FrameCounter);
            writer.WriteElementString("ToneMask", ToneMask);
            writer.WriteElementString("TmrTtl", TmrTtl);
            writer.WriteElementString("MaxFrameRetries", MaxFrameRetries);
            writer.WriteElementString("NeighbourTableEntryTtl", NeighbourTableEntryTtl);
            SaveNeighbourTable(writer);
            writer.WriteElementString("HighPriorityWindowSize", HighPriorityWindowSize);
            writer.WriteElementString("CscmFairnessLimit", CscmFairnessLimit);
            writer.WriteElementString("BeaconRandomizationWindowLength", BeaconRandomizationWindowLength);
            writer.WriteElementString("A", A);
            writer.WriteElementString("K", K);
            writer.WriteElementString("MinCwAttempts", MinCwAttempts);
            writer.WriteElementString("CenelecLegacyMode", CenelecLegacyMode);
            writer.WriteElementString("FccLegacyMode", FccLegacyMode);
            writer.WriteElementString("MaxBe", MaxBe);
            writer.WriteElementString("MaxCsmaBackoffs", MaxCsmaBackoffs);
            writer.WriteElementString("MinBe", MinBe);
            writer.WriteElementString("MacBroadcastMaxCwEnabled", MacBroadcastMaxCwEnabled);
            writer.WriteElementString("MacTransmitAtten", MacTransmitAtten);
            SaveMacPosTable(writer);
            writer.WriteElementString("MacDuplicateDetectionTtl", MacDuplicateDetectionTtl);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
