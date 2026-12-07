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

    /// <summary>Tracks ISO/IEC 14908 network and adaptation-layer traffic counters, with reset support in version one.</summary>
    public class GXDLMSIsoIec14908Status : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>Count of network packets received with CRC errors or fewer than eight bytes.</summary>
        [XmlIgnore]
        public ushort TransmissionErrors { get; set; }

        /// <summary>Count of transactions without the expected acknowledgement after all configured retries.</summary>
        [XmlIgnore]
        public ushort TransmitTxFailure { get; set; }

        /// <summary>Count of transaction retries, excluding repeated-service messages.</summary>
        [XmlIgnore]
        public ushort TransmitTxRetries { get; set; }

        /// <summary>Count of incoming packets discarded because the transaction database was full.</summary>
        [XmlIgnore]
        public ushort ReceiveTxFull { get; set; }

        /// <summary>Count of addressed messages discarded because no application buffer was available.</summary>
        [XmlIgnore]
        public ushort LostMessages { get; set; }

        /// <summary>Count of messages lost because the network buffer was missing or too small.</summary>
        [XmlIgnore]
        public ushort MissedMessages { get; set; }

        /// <summary>Count of layer-2 messages with a valid CRC, including messages addressed to other nodes.</summary>
        [XmlIgnore]
        public ushort Layer2Received { get; set; }

        /// <summary>Count of messages transmitted from layer 3 of the protocol processor.</summary>
        [XmlIgnore]
        public ushort Layer3Received { get; set; }

        /// <summary>Count of received messages delivered to the adaptation layer.</summary>
        [XmlIgnore]
        public uint MessagesReceived { get; set; }

        /// <summary>Count of correct messages received at the adaptation layer.</summary>
        [XmlIgnore]
        public uint MessagesValidated { get; set; }

        /// <summary>Instance-specific reset values for the resettable counters, in attribute order.</summary>
        /// <remarks>Configure these values before invoking reset when the device defaults differ from zero.</remarks>
        [XmlIgnore]
        public uint[] ResetDefaults { get; set; } = new uint[10];

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSIsoIec14908Status() : this("0.0.32.2.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        public GXDLMSIsoIec14908Status(string ln) : this(ln, 0)
        {
        }

        /// <summary>Initializes a logical-name or short-name instance.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        /// <param name="sn">Base short name, or zero for logical-name referencing.</param>
        public GXDLMSIsoIec14908Status(string ln, ushort sn) : base(ObjectType.IsoIec14908Status, ln, sn)
        {
            Version = 1;
            TransmissionErrors = 0;
            TransmitTxFailure = 0;
            TransmitTxRetries = 0;
            ReceiveTxFull = 0;
            LostMessages = 0;
            MissedMessages = 0;
            Layer2Received = 0;
            Layer3Received = 0;
            MessagesReceived = 0;
            MessagesValidated = 0;
        }

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, TransmissionErrors, TransmitTxFailure, TransmitTxRetries, ReceiveTxFull, LostMessages, MissedMessages, Layer2Received, Layer3Received, MessagesReceived, MessagesValidated];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 1;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 11;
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
            return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemPlcTransmissionErrors, Properties.Resources.CosemPlcTransmitTxFailure, Properties.Resources.CosemPlcTransmitTxRetries, Properties.Resources.CosemPlcReceiveTxFull, Properties.Resources.CosemPlcLostMessages, Properties.Resources.CosemPlcMissedMessages, Properties.Resources.CosemPlcLayer2Received, Properties.Resources.CosemPlcLayer3Received, Properties.Resources.CosemPlcMessagesReceived, Properties.Resources.CosemPlcMessagesValidated];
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
                2 => DataType.UInt16,
                3 => DataType.UInt16,
                4 => DataType.UInt16,
                5 => DataType.UInt16,
                6 => DataType.UInt16,
                7 => DataType.UInt16,
                8 => DataType.UInt16,
                9 => DataType.UInt16,
                10 => DataType.UInt32,
                11 => DataType.UInt32,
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
                case 2: return TransmissionErrors;
                case 3: return TransmitTxFailure;
                case 4: return TransmitTxRetries;
                case 5: return ReceiveTxFull;
                case 6: return LostMessages;
                case 7: return MissedMessages;
                case 8: return Layer2Received;
                case 9: return Layer3Received;
                case 10: return MessagesReceived;
                case 11: return MessagesValidated;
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
                case 2: TransmissionErrors = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 3: TransmitTxFailure = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 4: TransmitTxRetries = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 5: ReceiveTxFull = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 6: LostMessages = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 7: MissedMessages = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 8: Layer2Received = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 9: Layer3Received = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 10: MessagesReceived = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 11: MessagesValidated = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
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
            if (ResetDefaults == null || ResetDefaults.Length != 10 || ResetDefaults[0] > ushort.MaxValue || ResetDefaults[1] > ushort.MaxValue || ResetDefaults[2] > ushort.MaxValue || ResetDefaults[3] > ushort.MaxValue || ResetDefaults[4] > ushort.MaxValue || ResetDefaults[5] > ushort.MaxValue || ResetDefaults[6] > ushort.MaxValue || ResetDefaults[7] > ushort.MaxValue)
            {
                e.Error = ErrorCode.UnmatchedType;
                return null;
            }
            TransmissionErrors = (ushort)ResetDefaults[0];
            TransmitTxFailure = (ushort)ResetDefaults[1];
            TransmitTxRetries = (ushort)ResetDefaults[2];
            ReceiveTxFull = (ushort)ResetDefaults[3];
            LostMessages = (ushort)ResetDefaults[4];
            MissedMessages = (ushort)ResetDefaults[5];
            Layer2Received = (ushort)ResetDefaults[6];
            Layer3Received = (ushort)ResetDefaults[7];
            MessagesReceived = (uint)ResetDefaults[8];
            MessagesValidated = (uint)ResetDefaults[9];
            return null;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            TransmissionErrors = (ushort)reader.ReadElementContentAsInt("TransmissionErrors");
            TransmitTxFailure = (ushort)reader.ReadElementContentAsInt("TransmitTxFailure");
            TransmitTxRetries = (ushort)reader.ReadElementContentAsInt("TransmitTxRetries");
            ReceiveTxFull = (ushort)reader.ReadElementContentAsInt("ReceiveTxFull");
            LostMessages = (ushort)reader.ReadElementContentAsInt("LostMessages");
            MissedMessages = (ushort)reader.ReadElementContentAsInt("MissedMessages");
            Layer2Received = (ushort)reader.ReadElementContentAsInt("Layer2Received");
            Layer3Received = (ushort)reader.ReadElementContentAsInt("Layer3Received");
            MessagesReceived = (uint)reader.ReadElementContentAsULong("MessagesReceived");
            MessagesValidated = (uint)reader.ReadElementContentAsULong("MessagesValidated");
            ResetDefaults[0] = (uint)reader.ReadElementContentAsULong("DefaultTransmissionErrors");
            ResetDefaults[1] = (uint)reader.ReadElementContentAsULong("DefaultTransmitTxFailure");
            ResetDefaults[2] = (uint)reader.ReadElementContentAsULong("DefaultTransmitTxRetries");
            ResetDefaults[3] = (uint)reader.ReadElementContentAsULong("DefaultReceiveTxFull");
            ResetDefaults[4] = (uint)reader.ReadElementContentAsULong("DefaultLostMessages");
            ResetDefaults[5] = (uint)reader.ReadElementContentAsULong("DefaultMissedMessages");
            ResetDefaults[6] = (uint)reader.ReadElementContentAsULong("DefaultLayer2Received");
            ResetDefaults[7] = (uint)reader.ReadElementContentAsULong("DefaultLayer3Received");
            ResetDefaults[8] = (uint)reader.ReadElementContentAsULong("DefaultMessagesReceived");
            ResetDefaults[9] = (uint)reader.ReadElementContentAsULong("DefaultMessagesValidated");
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("TransmissionErrors", TransmissionErrors);
            writer.WriteElementString("TransmitTxFailure", TransmitTxFailure);
            writer.WriteElementString("TransmitTxRetries", TransmitTxRetries);
            writer.WriteElementString("ReceiveTxFull", ReceiveTxFull);
            writer.WriteElementString("LostMessages", LostMessages);
            writer.WriteElementString("MissedMessages", MissedMessages);
            writer.WriteElementString("Layer2Received", Layer2Received);
            writer.WriteElementString("Layer3Received", Layer3Received);
            writer.WriteElementString("MessagesReceived", MessagesReceived);
            writer.WriteElementString("MessagesValidated", MessagesValidated);
            writer.WriteElementString("DefaultTransmissionErrors", (ulong)(ResetDefaults != null && ResetDefaults.Length > 0 ? ResetDefaults[0] : 0));
            writer.WriteElementString("DefaultTransmitTxFailure", (ulong)(ResetDefaults != null && ResetDefaults.Length > 1 ? ResetDefaults[1] : 0));
            writer.WriteElementString("DefaultTransmitTxRetries", (ulong)(ResetDefaults != null && ResetDefaults.Length > 2 ? ResetDefaults[2] : 0));
            writer.WriteElementString("DefaultReceiveTxFull", (ulong)(ResetDefaults != null && ResetDefaults.Length > 3 ? ResetDefaults[3] : 0));
            writer.WriteElementString("DefaultLostMessages", (ulong)(ResetDefaults != null && ResetDefaults.Length > 4 ? ResetDefaults[4] : 0));
            writer.WriteElementString("DefaultMissedMessages", (ulong)(ResetDefaults != null && ResetDefaults.Length > 5 ? ResetDefaults[5] : 0));
            writer.WriteElementString("DefaultLayer2Received", (ulong)(ResetDefaults != null && ResetDefaults.Length > 6 ? ResetDefaults[6] : 0));
            writer.WriteElementString("DefaultLayer3Received", (ulong)(ResetDefaults != null && ResetDefaults.Length > 7 ? ResetDefaults[7] : 0));
            writer.WriteElementString("DefaultMessagesReceived", (ulong)(ResetDefaults != null && ResetDefaults.Length > 8 ? ResetDefaults[8] : 0));
            writer.WriteElementString("DefaultMessagesValidated", (ulong)(ResetDefaults != null && ResetDefaults.Length > 9 ? ResetDefaults[9] : 0));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
