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

    /// <summary>Configures the G3 hybrid RF MAC and exposes typed, version-dependent RF neighbour information.</summary>
    public class GXDLMSG3PlcHybridRfMacSetup : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>Maximum RF CSMA backoff exponent; this must exceed the minimum exponent.</summary>
        [XmlIgnore]
        public byte MacMaxBeRf { get; set; }

        /// <summary>Maximum number of RF channel-access backoff attempts.</summary>
        [XmlIgnore]
        public byte MacMaxCsmaBackoffsRf { get; set; }

        /// <summary>Maximum number of RF frame retransmissions.</summary>
        [XmlIgnore]
        public byte MacMaxFrameRetriesRf { get; set; }

        /// <summary>Minimum RF CSMA backoff exponent.</summary>
        [XmlIgnore]
        public byte MacMinBeRf { get; set; }

        /// <summary>Outgoing RF MAC frame counter used for frame ciphering.</summary>
        [XmlIgnore]
        public uint MacFrameCounterRf { get; set; }

        /// <summary>Retention time in seconds for RF source-address and sequence-number duplicate detection.</summary>
        [XmlIgnore]
        public byte MacDuplicateDetectionTtlRf { get; set; }

        /// <summary>RF personal operating space entries for neighbouring devices.</summary>
        [XmlIgnore]
        public GXDLMSHybridRfPosEntry[] MacPosTableRf { get; set; }

        /// <summary>IEEE 802.15.4 RF operating mode identifier.</summary>
        [XmlIgnore]
        public byte MacOperatingModeRf { get; set; }

        /// <summary>RF channel number used for scanning and data transmission.</summary>
        [XmlIgnore]
        public ushort MacChannelNumberRf { get; set; }

        /// <summary>Percentage of the permitted RF transmission time used in the current measurement window.</summary>
        [XmlIgnore]
        public byte MacDutyCycleUsageRf { get; set; }

        /// <summary>Sliding-window RF duty-cycle measurement period, in seconds.</summary>
        [XmlIgnore]
        public ushort MacDutyCyclePeriodRf { get; set; }

        /// <summary>Permitted RF transmission time within the measurement period, in seconds.</summary>
        [XmlIgnore]
        public ushort MacDutyCycleLimitRf { get; set; }

        /// <summary>RF duty-cycle percentage at which transmissions are stopped.</summary>
        [XmlIgnore]
        public byte MacDutyCycleThresholdRf { get; set; }

        /// <summary>Whether RF physical-layer transmission and reception are disabled.</summary>
        [XmlIgnore]
        public bool MacDisablePhyRf { get; set; }

        /// <summary>IEEE 802.15.4 frequency-band enumeration value.</summary>
        [XmlIgnore]
        public byte MacFrequencyBandRf { get; set; }

        /// <summary>Attenuation in decibels applied to all RF transmissions.</summary>
        [XmlIgnore]
        public byte MacTransmitAttenRf { get; set; }

        /// <summary>Maximum RF transmit-power adjustment in decibels per adaptation step.</summary>
        [XmlIgnore]
        public byte MacAdaptivePowerStepRf { get; set; }

        /// <summary>Reverse LQI threshold above which RF transmit power is reduced; 255 disables the threshold.</summary>
        [XmlIgnore]
        public byte MacAdaptivePowerHighBoundRf { get; set; }

        /// <summary>Reverse LQI threshold below which RF transmit power is increased; zero disables the threshold.</summary>
        [XmlIgnore]
        public byte MacAdaptivePowerLowBoundRf { get; set; }

        /// <summary>Number of recently refreshed RF neighbours above the low trickle LQI threshold.</summary>
        [XmlIgnore]
        public ushort MacPosRecentEntriesRf { get; set; }

        /// <summary>Frequency-hopping control flag as specified by the G3 hybrid RF MAC PIB.</summary>
        [XmlIgnore]
        public bool MacHoppingEnabledRf { get; set; }

        /// <summary>Time in milliseconds between the start of consecutive RF broadcast slots.</summary>
        [XmlIgnore]
        public ushort MacBroadcastIntervalDurationRf { get; set; }

        /// <summary>Duration of an RF broadcast slot, in milliseconds.</summary>
        [XmlIgnore]
        public byte MacBroadcastSlotDurationRf { get; set; }

        /// <summary>Duration of an RF unicast slot, in milliseconds.</summary>
        [XmlIgnore]
        public byte MacUnicastSlotDurationRf { get; set; }

        /// <summary>129-bit channel availability map, with one bit for each numbered RF channel.</summary>
        [XmlIgnore]
        public string MacExtendedBitmapRf { get; set; }

        /// <summary>RF beacon randomization window, in milliseconds.</summary>
        [XmlIgnore]
        public ushort MacBeaconRandomizationWindowLengthRf { get; set; }

        /// <summary>Additional RF channel listening time after beacon randomization, in milliseconds.</summary>
        [XmlIgnore]
        public byte MacAdditionalChannelScanTimeRf { get; set; }

        /// <summary>Maximum number of retries following a clear-channel-assessment failure.</summary>
        [XmlIgnore]
        public byte MacMaxCcaAttemptsRetriesRf { get; set; }

        /// <summary>Minimum interval between transmissions on the same RF channel, in milliseconds.</summary>
        [XmlIgnore]
        public ushort MacMinInterTxIntervalRf { get; set; }

        /// <summary>Initial RF frame retransmission delay, in milliseconds.</summary>
        [XmlIgnore]
        public ushort MacInitialRetryTimeRf { get; set; }

        /// <summary>Maximum RF frame retransmission delay, in milliseconds.</summary>
        [XmlIgnore]
        public ushort MacMaximumRetryTimeRf { get; set; }

        /// <summary>Maximum absolute local clock drift in parts per million; 255 means unspecified.</summary>
        [XmlIgnore]
        public byte MacMaxClockDriftRf { get; set; }

        /// <summary>Short address used to calculate the device frequency-hopping unicast channel.</summary>
        [XmlIgnore]
        public ushort MacFhUnicastScheduleAddressRf { get; set; }

        /// <summary>Current frequency-hopping unicast slot number.</summary>
        [XmlIgnore]
        public ushort MacFhUnicastSlotNumberRf { get; set; }

        /// <summary>Offset from the start of the current unicast slot, in milliseconds.</summary>
        [XmlIgnore]
        public byte MacFhUnicastOffsetRf { get; set; }

        /// <summary>Minimum guard time used by the RF frequency-hopping mechanism, in milliseconds.</summary>
        [XmlIgnore]
        public byte MacMinGuardTimeRf { get; set; }

        /// <summary>Maximum number of broadcast intervals to wait during RF broadcast resynchronization.</summary>
        [XmlIgnore]
        public byte MacMaxBcastResyncWaitUnitRf { get; set; }

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSG3PlcHybridRfMacSetup() : this("0.0.29.4.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        public GXDLMSG3PlcHybridRfMacSetup(string ln) : this(ln, 0)
        {
        }

        /// <summary>Initializes a logical-name or short-name instance.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        /// <param name="sn">Base short name, or zero for logical-name referencing.</param>
        public GXDLMSG3PlcHybridRfMacSetup(string ln, ushort sn) : base(ObjectType.G3PlcHybridRfMacSetup, ln, sn)
        {
            Version = 1;
            MacMaxBeRf = 8;
            MacMaxCsmaBackoffsRf = 4;
            MacMaxFrameRetriesRf = 3;
            MacMinBeRf = 3;
            MacFrameCounterRf = 0;
            MacDuplicateDetectionTtlRf = 3;
            MacPosTableRf = [];
            MacOperatingModeRf = 1;
            MacChannelNumberRf = 29;
            MacDutyCycleUsageRf = 0;
            MacDutyCyclePeriodRf = 3600;
            MacDutyCycleLimitRf = 90;
            MacDutyCycleThresholdRf = 90;
            MacFrequencyBandRf = 4;
            MacTransmitAttenRf = 0;
            MacAdaptivePowerStepRf = 3;
            MacAdaptivePowerHighBoundRf = 104;
            MacAdaptivePowerLowBoundRf = 0;
            MacBroadcastIntervalDurationRf = 400;
            MacBroadcastSlotDurationRf = 100;
            MacUnicastSlotDurationRf = 100;
            MacExtendedBitmapRf = new string('1', 129);
            MacBeaconRandomizationWindowLengthRf = 12000;
            MacAdditionalChannelScanTimeRf = 50;
            MacMaxCcaAttemptsRetriesRf = 15;
            MacMinInterTxIntervalRf = 0;
            MacInitialRetryTimeRf = 50;
            MacMaximumRetryTimeRf = 1000;
            MacMaxClockDriftRf = 20;
            MacFhUnicastScheduleAddressRf = 65535;
            MacMinGuardTimeRf = 2;
            MacMaxBcastResyncWaitUnitRf = 5;
        }

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            if (Version == 0)
            {
                return [LogicalName, MacMaxBeRf, MacMaxCsmaBackoffsRf, MacMaxFrameRetriesRf, MacMinBeRf, MacFrameCounterRf, MacDuplicateDetectionTtlRf, MacPosTableRf, MacOperatingModeRf, MacChannelNumberRf, MacDutyCycleUsageRf, MacDutyCyclePeriodRf, MacDutyCycleLimitRf, MacDutyCycleThresholdRf, MacDisablePhyRf];
            }

            return [LogicalName, MacMaxBeRf, MacMaxCsmaBackoffsRf, MacMaxFrameRetriesRf, MacMinBeRf, MacFrameCounterRf, MacDuplicateDetectionTtlRf, MacPosTableRf, MacOperatingModeRf, MacChannelNumberRf, MacDutyCycleUsageRf, MacDutyCyclePeriodRf, MacDutyCycleLimitRf, MacDutyCycleThresholdRf, MacDisablePhyRf, MacFrequencyBandRf, MacTransmitAttenRf, MacAdaptivePowerStepRf, MacAdaptivePowerHighBoundRf, MacAdaptivePowerLowBoundRf, MacPosRecentEntriesRf, MacHoppingEnabledRf, MacBroadcastIntervalDurationRf, MacBroadcastSlotDurationRf, MacUnicastSlotDurationRf, MacExtendedBitmapRf, MacBeaconRandomizationWindowLengthRf, MacAdditionalChannelScanTimeRf, MacMaxCcaAttemptsRetriesRf, MacMinInterTxIntervalRf, MacInitialRetryTimeRf, MacMaximumRetryTimeRf, MacMaxClockDriftRf, MacFhUnicastScheduleAddressRf, MacFhUnicastSlotNumberRf, MacFhUnicastOffsetRf, MacMinGuardTimeRf, MacMaxBcastResyncWaitUnitRf];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 1;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return Version == 0 ? 15 : 38;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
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
                return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemPlcMacMaxBeRf, Properties.Resources.CosemPlcMacMaxCsmaBackoffsRf, Properties.Resources.CosemPlcMacMaxFrameRetriesRf, Properties.Resources.CosemPlcMacMinBeRf, Properties.Resources.CosemPlcMacFrameCounterRf, Properties.Resources.CosemPlcMacDuplicateDetectionTtlRf, Properties.Resources.CosemPlcMacPosTableRf, Properties.Resources.CosemPlcMacOperatingModeRf, Properties.Resources.CosemPlcMacChannelNumberRf, Properties.Resources.CosemPlcMacDutyCycleUsageRf, Properties.Resources.CosemPlcMacDutyCyclePeriodRf, Properties.Resources.CosemPlcMacDutyCycleLimitRf, Properties.Resources.CosemPlcMacDutyCycleThresholdRf, Properties.Resources.CosemPlcMacDisablePhyRf];
            }

            return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemPlcMacMaxBeRf, Properties.Resources.CosemPlcMacMaxCsmaBackoffsRf, Properties.Resources.CosemPlcMacMaxFrameRetriesRf, Properties.Resources.CosemPlcMacMinBeRf, Properties.Resources.CosemPlcMacFrameCounterRf, Properties.Resources.CosemPlcMacDuplicateDetectionTtlRf, Properties.Resources.CosemPlcMacPosTableRf, Properties.Resources.CosemPlcMacOperatingModeRf, Properties.Resources.CosemPlcMacChannelNumberRf, Properties.Resources.CosemPlcMacDutyCycleUsageRf, Properties.Resources.CosemPlcMacDutyCyclePeriodRf, Properties.Resources.CosemPlcMacDutyCycleLimitRf, Properties.Resources.CosemPlcMacDutyCycleThresholdRf, Properties.Resources.CosemPlcMacDisablePhyRf, Properties.Resources.CosemPlcMacFrequencyBandRf, Properties.Resources.CosemPlcMacTransmitAttenRf, Properties.Resources.CosemPlcMacAdaptivePowerStepRf, Properties.Resources.CosemPlcMacAdaptivePowerHighBoundRf, Properties.Resources.CosemPlcMacAdaptivePowerLowBoundRf, Properties.Resources.CosemPlcMacPosRecentEntriesRf, Properties.Resources.CosemPlcMacHoppingEnabledRf, Properties.Resources.CosemPlcMacBroadcastIntervalDurationRf, Properties.Resources.CosemPlcMacBroadcastSlotDurationRf, Properties.Resources.CosemPlcMacUnicastSlotDurationRf, Properties.Resources.CosemPlcMacExtendedBitmapRf, Properties.Resources.CosemPlcMacBeaconRandomizationWindowLengthRf, Properties.Resources.CosemPlcMacAdditionalChannelScanTimeRf, Properties.Resources.CosemPlcMacMaxCcaAttemptsRetriesRf, Properties.Resources.CosemPlcMacMinInterTxIntervalRf, Properties.Resources.CosemPlcMacInitialRetryTimeRf, Properties.Resources.CosemPlcMacMaximumRetryTimeRf, Properties.Resources.CosemPlcMacMaxClockDriftRf, Properties.Resources.CosemPlcMacFhUnicastScheduleAddressRf, Properties.Resources.CosemPlcMacFhUnicastSlotNumberRf, Properties.Resources.CosemPlcMacFhUnicastOffsetRf, Properties.Resources.CosemPlcMacMinGuardTimeRf, Properties.Resources.CosemPlcMacMaxBcastResyncWaitUnitRf];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [Properties.Resources.CosemPlcGetPosTableEntry];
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
                2 => DataType.UInt8,
                3 => DataType.UInt8,
                4 => DataType.UInt8,
                5 => DataType.UInt8,
                6 => DataType.UInt32,
                7 => Version == 0 ? DataType.BitString : DataType.UInt8,
                8 => DataType.Array,
                9 => DataType.UInt8,
                10 => DataType.UInt16,
                11 => DataType.UInt8,
                12 => DataType.UInt16,
                13 => DataType.UInt16,
                14 => DataType.UInt8,
                15 => DataType.Boolean,
                16 => DataType.Enum,
                17 => DataType.UInt8,
                18 => DataType.UInt8,
                19 => DataType.UInt8,
                20 => DataType.UInt8,
                21 => DataType.UInt16,
                22 => DataType.Boolean,
                23 => DataType.UInt16,
                24 => DataType.UInt8,
                25 => DataType.UInt8,
                26 => DataType.BitString,
                27 => DataType.UInt16,
                28 => DataType.UInt8,
                29 => DataType.UInt8,
                30 => DataType.UInt16,
                31 => DataType.UInt16,
                32 => DataType.UInt16,
                33 => DataType.UInt8,
                34 => DataType.UInt16,
                35 => DataType.UInt16,
                36 => DataType.UInt8,
                37 => DataType.UInt8,
                38 => DataType.UInt8,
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
                case 2: return MacMaxBeRf;
                case 3: return MacMaxCsmaBackoffsRf;
                case 4: return MacMaxFrameRetriesRf;
                case 5: return MacMinBeRf;
                case 6: return MacFrameCounterRf;
                case 7: return Version == 0 ? (object)new GXBitString(MacDuplicateDetectionTtlRf, 8) : MacDuplicateDetectionTtlRf;
                case 8: e.ByteArray = true; return EncodeMacPosTableRf(settings, MacPosTableRf);
                case 9: return MacOperatingModeRf;
                case 10: return MacChannelNumberRf;
                case 11: return MacDutyCycleUsageRf;
                case 12: return MacDutyCyclePeriodRf;
                case 13: return MacDutyCycleLimitRf;
                case 14: return MacDutyCycleThresholdRf;
                case 15: return MacDisablePhyRf;
                case 16: return MacFrequencyBandRf;
                case 17: return MacTransmitAttenRf;
                case 18: return MacAdaptivePowerStepRf;
                case 19: return MacAdaptivePowerHighBoundRf;
                case 20: return MacAdaptivePowerLowBoundRf;
                case 21: return MacPosRecentEntriesRf;
                case 22: return MacHoppingEnabledRf;
                case 23: return MacBroadcastIntervalDurationRf;
                case 24: return MacBroadcastSlotDurationRf;
                case 25: return MacUnicastSlotDurationRf;
                case 26: return MacExtendedBitmapRf;
                case 27: return MacBeaconRandomizationWindowLengthRf;
                case 28: return MacAdditionalChannelScanTimeRf;
                case 29: return MacMaxCcaAttemptsRetriesRf;
                case 30: return MacMinInterTxIntervalRf;
                case 31: return MacInitialRetryTimeRf;
                case 32: return MacMaximumRetryTimeRf;
                case 33: return MacMaxClockDriftRf;
                case 34: return MacFhUnicastScheduleAddressRf;
                case 35: return MacFhUnicastSlotNumberRf;
                case 36: return MacFhUnicastOffsetRf;
                case 37: return MacMinGuardTimeRf;
                case 38: return MacMaxBcastResyncWaitUnitRf;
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
                case 2: MacMaxBeRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 3: MacMaxCsmaBackoffsRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 4: MacMaxFrameRetriesRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 5: MacMinBeRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 6: MacFrameCounterRf = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 7: MacDuplicateDetectionTtlRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 8:
                    {
                        List<GXDLMSHybridRfPosEntry> entries = [];
                        if (e.Value != null)
                        {
                            foreach (object value in (IEnumerable<object>)e.Value)
                            {
                                IList<object> row = value is IList<object> list ? list : [.. (IEnumerable<object>)value];
                                if (row.Count != (Version == 0 ? 7 : 12))
                                {
                                    e.Error = ErrorCode.UnmatchedType;
                                    return;
                                }
                                GXDLMSHybridRfPosEntry entry = new();
                                entry.ShortAddress = Convert.ToUInt16(row[0], CultureInfo.InvariantCulture);
                                entry.ForwardLqi = Convert.ToByte(row[1], CultureInfo.InvariantCulture);
                                entry.ReverseLqi = Convert.ToByte(row[2], CultureInfo.InvariantCulture);
                                entry.DutyCycle = Convert.ToByte(row[3], CultureInfo.InvariantCulture);
                                entry.ForwardTxPowerOffset = Convert.ToByte(row[4], CultureInfo.InvariantCulture);
                                entry.ReverseTxPowerOffset = Convert.ToByte(row[5], CultureInfo.InvariantCulture);
                                entry.PosValidTime = Convert.ToByte(row[6], CultureInfo.InvariantCulture);
                                if (Version > 0)
                                {
                                    entry.SlotNumber = Convert.ToUInt16(row[7], CultureInfo.InvariantCulture);
                                }
                                if (Version > 0)
                                {
                                    entry.Offset = Convert.ToByte(row[8], CultureInfo.InvariantCulture);
                                }
                                if (Version > 0)
                                {
                                    entry.ClockDrift = Convert.ToByte(row[9], CultureInfo.InvariantCulture);
                                }
                                if (Version > 0)
                                {
                                    entry.TimingAccuracy = Convert.ToByte(row[10], CultureInfo.InvariantCulture);
                                }
                                if (Version > 0)
                                {
                                    entry.ReverseLqiValidTime = Convert.ToByte(row[11], CultureInfo.InvariantCulture);
                                }
                                entries.Add(entry);
                            }
                        }
                        MacPosTableRf = [.. entries];
                        break;
                    }
                case 9: MacOperatingModeRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 10: MacChannelNumberRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 11: MacDutyCycleUsageRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 12: MacDutyCyclePeriodRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 13: MacDutyCycleLimitRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 14: MacDutyCycleThresholdRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 15: MacDisablePhyRf = Convert.ToBoolean(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 16: MacFrequencyBandRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 17: MacTransmitAttenRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 18: MacAdaptivePowerStepRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 19: MacAdaptivePowerHighBoundRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 20: MacAdaptivePowerLowBoundRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 21: MacPosRecentEntriesRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 22: MacHoppingEnabledRf = Convert.ToBoolean(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 23: MacBroadcastIntervalDurationRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 24: MacBroadcastSlotDurationRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 25: MacUnicastSlotDurationRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 26: MacExtendedBitmapRf = Convert.ToString(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 27: MacBeaconRandomizationWindowLengthRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 28: MacAdditionalChannelScanTimeRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 29: MacMaxCcaAttemptsRetriesRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 30: MacMinInterTxIntervalRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 31: MacInitialRetryTimeRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 32: MacMaximumRetryTimeRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 33: MacMaxClockDriftRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 34: MacFhUnicastScheduleAddressRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 35: MacFhUnicastSlotNumberRf = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 36: MacFhUnicastOffsetRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 37: MacMinGuardTimeRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 38: MacMaxBcastResyncWaitUnitRf = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                    break;
                default: e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>Encodes the typed MacPosTableRf rows as an A-XDR array of structures.</summary>
        /// <param name="settings">Protocol settings used by the A-XDR encoder.</param>
        /// <param name="entries">Rows to serialize; null represents an empty array.</param>
        /// <returns>Complete A-XDR array including its type tag.</returns>
        private byte[] EncodeMacPosTableRf(GXDLMSSettings settings, GXDLMSHybridRfPosEntry[] entries)
        {
            GXByteBuffer data = new();
            data.SetUInt8(DataType.Array);
            GXCommon.SetObjectCount(entries == null ? 0 : entries.Length, data);
            if (entries != null)
            {
                foreach (GXDLMSHybridRfPosEntry entry in entries)
                {
                    data.SetUInt8(DataType.Structure);
                    GXCommon.SetObjectCount(Version == 0 ? 7 : 12, data);
                    GXCommon.SetData(settings, data, DataType.UInt16, entry.ShortAddress);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.ForwardLqi);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.ReverseLqi);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.DutyCycle);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.ForwardTxPowerOffset);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.ReverseTxPowerOffset);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.PosValidTime);
                    if (Version > 0)
                    {
                        GXCommon.SetData(settings, data, DataType.UInt16, entry.SlotNumber);
                    }
                    if (Version > 0)
                    {
                        GXCommon.SetData(settings, data, DataType.UInt8, entry.Offset);
                    }
                    if (Version > 0)
                    {
                        GXCommon.SetData(settings, data, DataType.UInt8, entry.ClockDrift);
                    }
                    if (Version > 0)
                    {
                        GXCommon.SetData(settings, data, DataType.UInt8, entry.TimingAccuracy);
                    }
                    if (Version > 0)
                    {
                        GXCommon.SetData(settings, data, DataType.UInt8, entry.ReverseLqiValidTime);
                    }
                }
            }
            return data.Array();
        }

        /// <summary>Builds a request to retrieve the RF POS rows for one MAC short address.</summary>
        /// <param name="client">Client that builds the action request.</param>
        /// <param name="shortAddress">Neighbour MAC short address.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] GetPosTableEntry(GXDLMSClient client, ushort shortAddress)
        {
            return client.Method(this, 1, shortAddress, DataType.UInt16);
        }

        /// <inheritdoc/>
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index != 1 || ((IGXDLMSBase)this).GetMethodCount() == 0)
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
            if (e.Parameters == null)
            {
                e.Error = ErrorCode.UnmatchedType;
                return null;
            }
            ushort address = Convert.ToUInt16(e.Parameters, CultureInfo.InvariantCulture);
            return EncodeMacPosTableRf(settings, [.. (MacPosTableRf ?? []).Where(entry => entry.ShortAddress == address)]);
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            MacMaxBeRf = (byte)reader.ReadElementContentAsInt("MacMaxBeRf");
            MacMaxCsmaBackoffsRf = (byte)reader.ReadElementContentAsInt("MacMaxCsmaBackoffsRf");
            MacMaxFrameRetriesRf = (byte)reader.ReadElementContentAsInt("MacMaxFrameRetriesRf");
            MacMinBeRf = (byte)reader.ReadElementContentAsInt("MacMinBeRf");
            MacFrameCounterRf = (uint)reader.ReadElementContentAsULong("MacFrameCounterRf");
            MacDuplicateDetectionTtlRf = (byte)reader.ReadElementContentAsInt("MacDuplicateDetectionTtlRf");
            List<GXDLMSHybridRfPosEntry> macPosTableRf = [];
            if (reader.IsStartElement("MacPosTableRf", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSHybridRfPosEntry entry = new();
                    entry.ShortAddress = (ushort)reader.ReadElementContentAsInt("ShortAddress");
                    entry.ForwardLqi = (byte)reader.ReadElementContentAsInt("ForwardLqi");
                    entry.ReverseLqi = (byte)reader.ReadElementContentAsInt("ReverseLqi");
                    entry.DutyCycle = (byte)reader.ReadElementContentAsInt("DutyCycle");
                    entry.ForwardTxPowerOffset = (byte)reader.ReadElementContentAsInt("ForwardTxPowerOffset");
                    entry.ReverseTxPowerOffset = (byte)reader.ReadElementContentAsInt("ReverseTxPowerOffset");
                    entry.PosValidTime = (byte)reader.ReadElementContentAsInt("PosValidTime");
                    if (Version > 0)
                    {
                        entry.SlotNumber = (ushort)reader.ReadElementContentAsInt("SlotNumber");
                    }
                    if (Version > 0)
                    {
                        entry.Offset = (byte)reader.ReadElementContentAsInt("Offset");
                    }
                    if (Version > 0)
                    {
                        entry.ClockDrift = (byte)reader.ReadElementContentAsInt("ClockDrift");
                    }
                    if (Version > 0)
                    {
                        entry.TimingAccuracy = (byte)reader.ReadElementContentAsInt("TimingAccuracy");
                    }
                    if (Version > 0)
                    {
                        entry.ReverseLqiValidTime = (byte)reader.ReadElementContentAsInt("ReverseLqiValidTime");
                    }
                    macPosTableRf.Add(entry);
                }
                reader.ReadEndElement("MacPosTableRf");
            }
            MacPosTableRf = [.. macPosTableRf];
            MacOperatingModeRf = (byte)reader.ReadElementContentAsInt("MacOperatingModeRf");
            MacChannelNumberRf = (ushort)reader.ReadElementContentAsInt("MacChannelNumberRf");
            MacDutyCycleUsageRf = (byte)reader.ReadElementContentAsInt("MacDutyCycleUsageRf");
            MacDutyCyclePeriodRf = (ushort)reader.ReadElementContentAsInt("MacDutyCyclePeriodRf");
            MacDutyCycleLimitRf = (ushort)reader.ReadElementContentAsInt("MacDutyCycleLimitRf");
            MacDutyCycleThresholdRf = (byte)reader.ReadElementContentAsInt("MacDutyCycleThresholdRf");
            MacDisablePhyRf = reader.ReadElementContentAsInt("MacDisablePhyRf") != 0;
            if (Version > 0)
            {
                MacFrequencyBandRf = (byte)reader.ReadElementContentAsInt("MacFrequencyBandRf");
            }
            if (Version > 0)
            {
                MacTransmitAttenRf = (byte)reader.ReadElementContentAsInt("MacTransmitAttenRf");
            }
            if (Version > 0)
            {
                MacAdaptivePowerStepRf = (byte)reader.ReadElementContentAsInt("MacAdaptivePowerStepRf");
            }
            if (Version > 0)
            {
                MacAdaptivePowerHighBoundRf = (byte)reader.ReadElementContentAsInt("MacAdaptivePowerHighBoundRf");
            }
            if (Version > 0)
            {
                MacAdaptivePowerLowBoundRf = (byte)reader.ReadElementContentAsInt("MacAdaptivePowerLowBoundRf");
            }
            if (Version > 0)
            {
                MacPosRecentEntriesRf = (ushort)reader.ReadElementContentAsInt("MacPosRecentEntriesRf");
            }
            if (Version > 0)
            {
                MacHoppingEnabledRf = reader.ReadElementContentAsInt("MacHoppingEnabledRf") != 0;
            }
            if (Version > 0)
            {
                MacBroadcastIntervalDurationRf = (ushort)reader.ReadElementContentAsInt("MacBroadcastIntervalDurationRf");
            }
            if (Version > 0)
            {
                MacBroadcastSlotDurationRf = (byte)reader.ReadElementContentAsInt("MacBroadcastSlotDurationRf");
            }
            if (Version > 0)
            {
                MacUnicastSlotDurationRf = (byte)reader.ReadElementContentAsInt("MacUnicastSlotDurationRf");
            }
            if (Version > 0)
            {
                MacExtendedBitmapRf = reader.ReadElementContentAsString("MacExtendedBitmapRf");
            }
            if (Version > 0)
            {
                MacBeaconRandomizationWindowLengthRf = (ushort)reader.ReadElementContentAsInt("MacBeaconRandomizationWindowLengthRf");
            }
            if (Version > 0)
            {
                MacAdditionalChannelScanTimeRf = (byte)reader.ReadElementContentAsInt("MacAdditionalChannelScanTimeRf");
            }
            if (Version > 0)
            {
                MacMaxCcaAttemptsRetriesRf = (byte)reader.ReadElementContentAsInt("MacMaxCcaAttemptsRetriesRf");
            }
            if (Version > 0)
            {
                MacMinInterTxIntervalRf = (ushort)reader.ReadElementContentAsInt("MacMinInterTxIntervalRf");
            }
            if (Version > 0)
            {
                MacInitialRetryTimeRf = (ushort)reader.ReadElementContentAsInt("MacInitialRetryTimeRf");
            }
            if (Version > 0)
            {
                MacMaximumRetryTimeRf = (ushort)reader.ReadElementContentAsInt("MacMaximumRetryTimeRf");
            }
            if (Version > 0)
            {
                MacMaxClockDriftRf = (byte)reader.ReadElementContentAsInt("MacMaxClockDriftRf");
            }
            if (Version > 0)
            {
                MacFhUnicastScheduleAddressRf = (ushort)reader.ReadElementContentAsInt("MacFhUnicastScheduleAddressRf");
            }
            if (Version > 0)
            {
                MacFhUnicastSlotNumberRf = (ushort)reader.ReadElementContentAsInt("MacFhUnicastSlotNumberRf");
            }
            if (Version > 0)
            {
                MacFhUnicastOffsetRf = (byte)reader.ReadElementContentAsInt("MacFhUnicastOffsetRf");
            }
            if (Version > 0)
            {
                MacMinGuardTimeRf = (byte)reader.ReadElementContentAsInt("MacMinGuardTimeRf");
            }
            if (Version > 0)
            {
                MacMaxBcastResyncWaitUnitRf = (byte)reader.ReadElementContentAsInt("MacMaxBcastResyncWaitUnitRf");
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("MacMaxBeRf", MacMaxBeRf);
            writer.WriteElementString("MacMaxCsmaBackoffsRf", MacMaxCsmaBackoffsRf);
            writer.WriteElementString("MacMaxFrameRetriesRf", MacMaxFrameRetriesRf);
            writer.WriteElementString("MacMinBeRf", MacMinBeRf);
            writer.WriteElementString("MacFrameCounterRf", MacFrameCounterRf);
            writer.WriteElementString("MacDuplicateDetectionTtlRf", MacDuplicateDetectionTtlRf);
            writer.WriteStartElement("MacPosTableRf");
            if (MacPosTableRf != null)
            {
                foreach (GXDLMSHybridRfPosEntry entry in MacPosTableRf)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("ShortAddress", entry.ShortAddress);
                    writer.WriteElementString("ForwardLqi", entry.ForwardLqi);
                    writer.WriteElementString("ReverseLqi", entry.ReverseLqi);
                    writer.WriteElementString("DutyCycle", entry.DutyCycle);
                    writer.WriteElementString("ForwardTxPowerOffset", entry.ForwardTxPowerOffset);
                    writer.WriteElementString("ReverseTxPowerOffset", entry.ReverseTxPowerOffset);
                    writer.WriteElementString("PosValidTime", entry.PosValidTime);
                    if (Version > 0)
                    {
                        writer.WriteElementString("SlotNumber", entry.SlotNumber);
                    }
                    if (Version > 0)
                    {
                        writer.WriteElementString("Offset", entry.Offset);
                    }
                    if (Version > 0)
                    {
                        writer.WriteElementString("ClockDrift", entry.ClockDrift);
                    }
                    if (Version > 0)
                    {
                        writer.WriteElementString("TimingAccuracy", entry.TimingAccuracy);
                    }
                    if (Version > 0)
                    {
                        writer.WriteElementString("ReverseLqiValidTime", entry.ReverseLqiValidTime);
                    }
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteElementString("MacOperatingModeRf", MacOperatingModeRf);
            writer.WriteElementString("MacChannelNumberRf", MacChannelNumberRf);
            writer.WriteElementString("MacDutyCycleUsageRf", MacDutyCycleUsageRf);
            writer.WriteElementString("MacDutyCyclePeriodRf", MacDutyCyclePeriodRf);
            writer.WriteElementString("MacDutyCycleLimitRf", MacDutyCycleLimitRf);
            writer.WriteElementString("MacDutyCycleThresholdRf", MacDutyCycleThresholdRf);
            writer.WriteElementString("MacDisablePhyRf", MacDisablePhyRf);
            if (Version > 0)
            {
                writer.WriteElementString("MacFrequencyBandRf", MacFrequencyBandRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacTransmitAttenRf", MacTransmitAttenRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacAdaptivePowerStepRf", MacAdaptivePowerStepRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacAdaptivePowerHighBoundRf", MacAdaptivePowerHighBoundRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacAdaptivePowerLowBoundRf", MacAdaptivePowerLowBoundRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacPosRecentEntriesRf", MacPosRecentEntriesRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacHoppingEnabledRf", MacHoppingEnabledRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacBroadcastIntervalDurationRf", MacBroadcastIntervalDurationRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacBroadcastSlotDurationRf", MacBroadcastSlotDurationRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacUnicastSlotDurationRf", MacUnicastSlotDurationRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacExtendedBitmapRf", MacExtendedBitmapRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacBeaconRandomizationWindowLengthRf", MacBeaconRandomizationWindowLengthRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacAdditionalChannelScanTimeRf", MacAdditionalChannelScanTimeRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacMaxCcaAttemptsRetriesRf", MacMaxCcaAttemptsRetriesRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacMinInterTxIntervalRf", MacMinInterTxIntervalRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacInitialRetryTimeRf", MacInitialRetryTimeRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacMaximumRetryTimeRf", MacMaximumRetryTimeRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacMaxClockDriftRf", MacMaxClockDriftRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacFhUnicastScheduleAddressRf", MacFhUnicastScheduleAddressRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacFhUnicastSlotNumberRf", MacFhUnicastSlotNumberRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacFhUnicastOffsetRf", MacFhUnicastOffsetRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacMinGuardTimeRf", MacMinGuardTimeRf);
            }
            if (Version > 0)
            {
                writer.WriteElementString("MacMaxBcastResyncWaitUnitRf", MacMaxBcastResyncWaitUnitRf);
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
