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
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>Reports ISO/IEC 14908 signal quality, module state, and communication failures.</summary>
    public class GXDLMSIsoIec14908Diagnostic : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>Quality and inactivity status derived from the last packet received by this device.</summary>
        [XmlIgnore]
        public IsoIec14908SignalQuality PlcSignalQualityStatus { get; set; }

        /// <summary>Last state received from the power line communication module.</summary>
        [XmlIgnore]
        public IsoIec14908ModuleState ComModuleState { get; set; }

        /// <summary>Received-message status byte, including the transceiver phase in the three high bits.</summary>
        [XmlIgnore]
        public byte ReceivedMessageStatus { get; set; }

        /// <summary>Count of addressed inbound packets discarded because no lower-layer receive buffer was available.</summary>
        [XmlIgnore]
        public ushort NoReceiveBuffer { get; set; }

        /// <summary>Count of adaptation-layer transmissions attempted while no stack buffer was available.</summary>
        [XmlIgnore]
        public ushort TransmitNoData { get; set; }

        /// <summary>Count of overflows of the MAC predictive backlog counter.</summary>
        [XmlIgnore]
        public ushort BacklogOverflows { get; set; }

        /// <summary>Count of acknowledgements or responses received after their transaction had completed.</summary>
        [XmlIgnore]
        public ushort LateAck { get; set; }

        /// <summary>Count of invalid frequencies detected by the communication stack.</summary>
        [XmlIgnore]
        public ushort FrequencyInvalid { get; set; }

        /// <summary>Instance-specific reset values for the resettable counters, in attribute order.</summary>
        /// <remarks>Configure these values before invoking reset when the device defaults differ from zero.</remarks>
        [XmlIgnore]
        public uint[] ResetDefaults { get; set; } = new uint[5];

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSIsoIec14908Diagnostic() : this("0.0.32.3.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        public GXDLMSIsoIec14908Diagnostic(string ln) : this(ln, 0)
        {
        }

        /// <summary>Initializes a logical-name or short-name instance.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        /// <param name="sn">Base short name, or zero for logical-name referencing.</param>
        public GXDLMSIsoIec14908Diagnostic(string ln, ushort sn) : base(ObjectType.IsoIec14908Diagnostic, ln, sn)
        {
            Version = 1;
            NoReceiveBuffer = 0;
            TransmitNoData = 0;
            BacklogOverflows = 0;
            LateAck = 0;
            FrequencyInvalid = 0;
        }

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, PlcSignalQualityStatus, ComModuleState, ReceivedMessageStatus, NoReceiveBuffer, TransmitNoData, BacklogOverflows, LateAck, FrequencyInvalid];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 1;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 9;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return Version == 0 ? 0 : 1;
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
            return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemPlcPlcSignalQualityStatus, Properties.Resources.CosemPlcComModuleState, Properties.Resources.CosemPlcReceivedMessageStatus, Properties.Resources.CosemPlcNoReceiveBuffer, Properties.Resources.CosemPlcTransmitNoData, Properties.Resources.CosemPlcBacklogOverflows, Properties.Resources.CosemPlcLateAck, Properties.Resources.CosemPlcFrequencyInvalid];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            if (Version == 0)
            {
                return [];
            }

            return [Properties.Resources.ResetLabel];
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
                2 => DataType.Enum,
                3 => DataType.Enum,
                4 => DataType.UInt8,
                5 => DataType.UInt16,
                6 => DataType.UInt16,
                7 => DataType.UInt16,
                8 => DataType.UInt16,
                9 => DataType.UInt16,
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
                case 2: return PlcSignalQualityStatus;
                case 3: return ComModuleState;
                case 4: return ReceivedMessageStatus;
                case 5: return NoReceiveBuffer;
                case 6: return TransmitNoData;
                case 7: return BacklogOverflows;
                case 8: return LateAck;
                case 9: return FrequencyInvalid;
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
                case 2: PlcSignalQualityStatus = (IsoIec14908SignalQuality)Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 3: ComModuleState = (IsoIec14908ModuleState)Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 4: ReceivedMessageStatus = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 5: NoReceiveBuffer = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 6: TransmitNoData = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 7: BacklogOverflows = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 8: LateAck = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 9: FrequencyInvalid = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                default: e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>Builds a request to restore the object's counters to their configured defaults.</summary>
        /// <param name="client">Client that builds the action request.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0, DataType.Int8);
        }

        /// <inheritdoc/>
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index != 1 || ((IGXDLMSBase)this).GetMethodCount() == 0)
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
            if (e.Parameters == null || Convert.ToInt32(e.Parameters, CultureInfo.InvariantCulture) != 0)
            {
                e.Error = ErrorCode.UnmatchedType;
                return null;
            }
            if (ResetDefaults == null || ResetDefaults.Length != 5 || ResetDefaults[0] > ushort.MaxValue || ResetDefaults[1] > ushort.MaxValue || ResetDefaults[2] > ushort.MaxValue || ResetDefaults[3] > ushort.MaxValue || ResetDefaults[4] > ushort.MaxValue)
            {
                e.Error = ErrorCode.UnmatchedType;
                return null;
            }
            NoReceiveBuffer = (ushort)ResetDefaults[0];
            TransmitNoData = (ushort)ResetDefaults[1];
            BacklogOverflows = (ushort)ResetDefaults[2];
            LateAck = (ushort)ResetDefaults[3];
            FrequencyInvalid = (ushort)ResetDefaults[4];
            return null;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            PlcSignalQualityStatus = (IsoIec14908SignalQuality)reader.ReadElementContentAsInt("PlcSignalQualityStatus");
            ComModuleState = (IsoIec14908ModuleState)reader.ReadElementContentAsInt("ComModuleState");
            ReceivedMessageStatus = (byte)reader.ReadElementContentAsInt("ReceivedMessageStatus");
            NoReceiveBuffer = (ushort)reader.ReadElementContentAsInt("NoReceiveBuffer");
            TransmitNoData = (ushort)reader.ReadElementContentAsInt("TransmitNoData");
            BacklogOverflows = (ushort)reader.ReadElementContentAsInt("BacklogOverflows");
            LateAck = (ushort)reader.ReadElementContentAsInt("LateAck");
            FrequencyInvalid = (ushort)reader.ReadElementContentAsInt("FrequencyInvalid");
            ResetDefaults[0] = (uint)reader.ReadElementContentAsULong("DefaultNoReceiveBuffer");
            ResetDefaults[1] = (uint)reader.ReadElementContentAsULong("DefaultTransmitNoData");
            ResetDefaults[2] = (uint)reader.ReadElementContentAsULong("DefaultBacklogOverflows");
            ResetDefaults[3] = (uint)reader.ReadElementContentAsULong("DefaultLateAck");
            ResetDefaults[4] = (uint)reader.ReadElementContentAsULong("DefaultFrequencyInvalid");
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("PlcSignalQualityStatus", (int)PlcSignalQualityStatus);
            writer.WriteElementString("ComModuleState", (int)ComModuleState);
            writer.WriteElementString("ReceivedMessageStatus", ReceivedMessageStatus);
            writer.WriteElementString("NoReceiveBuffer", NoReceiveBuffer);
            writer.WriteElementString("TransmitNoData", TransmitNoData);
            writer.WriteElementString("BacklogOverflows", BacklogOverflows);
            writer.WriteElementString("LateAck", LateAck);
            writer.WriteElementString("FrequencyInvalid", FrequencyInvalid);
            writer.WriteElementString("DefaultNoReceiveBuffer", (ulong)(ResetDefaults != null && ResetDefaults.Length > 0 ? ResetDefaults[0] : 0));
            writer.WriteElementString("DefaultTransmitNoData", (ulong)(ResetDefaults != null && ResetDefaults.Length > 1 ? ResetDefaults[1] : 0));
            writer.WriteElementString("DefaultBacklogOverflows", (ulong)(ResetDefaults != null && ResetDefaults.Length > 2 ? ResetDefaults[2] : 0));
            writer.WriteElementString("DefaultLateAck", (ulong)(ResetDefaults != null && ResetDefaults.Length > 3 ? ResetDefaults[3] : 0));
            writer.WriteElementString("DefaultFrequencyInvalid", (ulong)(ResetDefaults != null && ResetDefaults.Length > 4 ? ResetDefaults[4] : 0));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
