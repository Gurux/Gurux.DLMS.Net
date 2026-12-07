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
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>Exposes waveform samples retained before and after a trigger, their exact trigger time and measurement scale.</summary>
    /// <remarks>COSEM interface class 66, version 0. Physical sample acquisition is provided by the hosting application.</remarks>
    /// <remarks>Initializes a waveform monitoring object with logical and short names.</remarks>
    /// <param name="ln">The six-part OBIS logical name identifying the monitored quantity.</param>
    /// <param name="sn">The base short name used with short-name referencing.</param>
    public class GXDLMSMeasurementDataMonitoring(string ln, ushort sn) : GXDLMSObject(ObjectType.MeasurementDataMonitoring, ln, sn), IGXDLMSBase
    {

        /// <summary>Stores the signed decimal exponent encoded in the scaler/unit structure.</summary>
        private sbyte _scaler;

        /// <summary>Stores the numeric type used in the compact-array contents description.</summary>
        private DataType _waveformDataType = DataType.Int16;

        /// <summary>Initializes an instance with an unspecified logical name.</summary>
        public GXDLMSMeasurementDataMonitoring() : this(null, 0)
        {
        }

        /// <summary>Initializes a waveform monitoring object with a logical name.</summary>
        /// <param name="ln">The six-part OBIS logical name identifying the monitored quantity.</param>
        public GXDLMSMeasurementDataMonitoring(string ln) : this(ln, 0)
        {
        }

        /// <summary>Gets or sets the raw, homogeneous numeric waveform samples retained around the trigger point.</summary>
        /// <remarks>COSEM attribute 2 is a compact array. The companion specification selects the numeric sample type.</remarks>
        [XmlIgnore]
        public GXArray WaveformData { get; set; } = [];

        /// <summary>Gets or sets the numeric type of the waveform samples, including the type of an empty compact array.</summary>
        /// <remarks>This local encoding setting is not a separate COSEM attribute. New instances use signed 16-bit samples.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The type is not one of the ten numeric waveform alternatives.</exception>
        [XmlIgnore]
        public DataType WaveformDataType
        {
            get { return _waveformDataType; }
            set
            {
                if (!IsSampleType(value))
                {
                    throw new ArgumentOutOfRangeException(nameof(value), Properties.Resources.CosemMeasurementInvalidSampleType);
                }
                _waveformDataType = value;
            }
        }

        /// <summary>Gets or sets the microseconds-clock timestamp at which capture was triggered.</summary>
        /// <remarks>COSEM attribute 3 preserves the complete unsigned 64-bit timestamp.</remarks>
        [XmlIgnore]
        public ulong TriggerTime { get; set; }

        /// <summary>Gets or sets the origin and event cause of waveform capture.</summary>
        /// <remarks>COSEM attribute 4 contains an enumeration and an unsigned 16-bit cause code.</remarks>
        [XmlIgnore]
        public GXDLMSMeasurementTriggerSource TriggerSource { get; set; } = new GXDLMSMeasurementTriggerSource();

        /// <summary>Gets or sets the waveform status defined by the applicable companion specification.</summary>
        /// <remarks>COSEM attribute 5. Codes are profile-defined and are preserved without assigning invented meanings.</remarks>
        [XmlIgnore]
        public byte Status { get; set; }

        /// <summary>Gets or sets the number of waveform measurements sampled per cycle.</summary>
        /// <remarks>COSEM attribute 6. This is measurements per cycle, rather than a frequency in hertz.</remarks>
        [XmlIgnore]
        public uint SamplingRate { get; set; }

        /// <summary>Gets or sets the number of samples retained before the trigger point.</summary>
        /// <remarks>COSEM attribute 7. Both capture-window sample counts must be nonzero to enable capture.</remarks>
        [XmlIgnore]
        public uint NumberOfSamplesBeforeTrigger { get; set; }

        /// <summary>Gets or sets the number of samples recorded after the trigger point.</summary>
        /// <remarks>COSEM attribute 8. The waveform sample count is the sum of attributes 7 and 8.</remarks>
        [XmlIgnore]
        public uint NumberOfSamplesAfterTrigger { get; set; }

        /// <summary>Gets or sets the power-of-ten multiplier converting raw samples to engineering values.</summary>
        /// <remarks>COSEM attribute 9 encodes the base-10 exponent of this multiplier together with the unit.</remarks>
        /// <exception cref="ArgumentOutOfRangeException">The value is not a positive power of ten representable by a signed byte exponent.</exception>
        [XmlIgnore]
        public double Scaler
        {
            get { return Math.Pow(10, _scaler); }
            set
            {
                double exponent = Math.Log10(value);
                if (double.IsNaN(exponent) || double.IsInfinity(exponent) || exponent < sbyte.MinValue || exponent > sbyte.MaxValue || Math.Abs(exponent - Math.Round(exponent)) > 1e-10)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), Properties.Resources.CosemMeasurementInvalidScaler);
                }
                _scaler = (sbyte)Math.Round(exponent);
            }
        }

        /// <summary>Gets or sets the physical unit associated with the scaled waveform samples in attribute 9.</summary>
        [XmlIgnore]
        public Unit Unit { get; set; }

        /// <summary>Builds COSEM action 1 to abort waveform capture in the remote device.</summary>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The request frames to send to the device.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0, DataType.Int8);
        }

        /// <summary>Builds COSEM action 2 to retain samples before and after the trigger point.</summary>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The request frames to send to the device.</returns>
        public byte[][] Trigger(GXDLMSClient client)
        {
            return client.Method(this, 2, (sbyte)0, DataType.Int8);
        }

        /// <summary>Allows a hosting application to abort its physical waveform acquisition process.</summary>
        /// <returns>True when the host accepted the abort request; false when no sampler is attached.</returns>
        /// <remarks>Override this hook in a server-specific subclass. The default does not fabricate a hardware result.</remarks>
        protected virtual bool ResetCapture()
        {
            return false;
        }

        /// <summary>Allows a hosting application to trigger physical waveform acquisition and update the captured attributes.</summary>
        /// <returns>True when the host accepted the capture request; false when no sampler is attached.</returns>
        /// <remarks>Override this hook in a server-specific subclass. The default does not fabricate waveform samples or timestamps.</remarks>
        protected virtual bool TriggerCapture()
        {
            return false;
        }

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, WaveformData, TriggerTime, TriggerSource, Status, SamplingRate, NumberOfSamplesBeforeTrigger, NumberOfSamplesAfterTrigger, new GXStructure { Scaler, Unit }];
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            var attributes = new List<int>();
            for (int index = 1; index <= 9; ++index)
            {
                if (all || (index == 1 ? string.IsNullOrEmpty(LogicalName) : CanRead(index)))
                {
                    attributes.Add(index);
                }
            }
            return [.. attributes];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount() { return 9; }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount() { return 2; }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion() { return 0; }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemMeasurementWaveformData, Properties.Resources.CosemMeasurementTriggerTime, Properties.Resources.CosemMeasurementTriggerSource, Properties.Resources.CosemMeasurementStatus, Properties.Resources.CosemMeasurementSamplingRate, Properties.Resources.CosemMeasurementSamplesBefore, Properties.Resources.CosemMeasurementSamplesAfter, Properties.Resources.ScalerAndUnitLabel];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [Properties.Resources.ResetLabel, Properties.Resources.CosemMeasurementTrigger];
        }

        /// <inheritdoc/>
        public override DataType GetDataType(int index)
        {
            return index switch
            {
                1 => DataType.OctetString,
                2 => DataType.CompactArray,
                3 => DataType.UInt64,
                4 or 9 => DataType.Structure,
                5 => DataType.Enum,
                6 or 7 or 8 => DataType.UInt32,
                _ => throw new ArgumentOutOfRangeException(nameof(index), Properties.Resources.CosemInvalidAttributeIndex),
            };
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1: return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    e.ByteArray = true;
                    return EncodeWaveform(settings);
                case 3: return TriggerTime;
                case 4:
                    if (TriggerSource == null || (byte)TriggerSource.Origin > 1)
                    {
                        e.Error = ErrorCode.UnmatchedType;
                        return null;
                    }
                    var source = new GXByteBuffer();
                    source.SetUInt8(DataType.Structure);
                    source.SetUInt8(2);
                    GXCommon.SetData(settings, source, DataType.Enum, TriggerSource.Origin);
                    GXCommon.SetData(settings, source, DataType.UInt16, TriggerSource.Cause);
                    e.ByteArray = true;
                    return source.Array();
                case 5: return Status;
                case 6: return SamplingRate;
                case 7: return NumberOfSamplesBeforeTrigger;
                case 8: return NumberOfSamplesAfterTrigger;
                case 9:
                    var unit = new GXByteBuffer();
                    unit.SetUInt8(DataType.Structure);
                    unit.SetUInt8(2);
                    GXCommon.SetData(settings, unit, DataType.Int8, _scaler);
                    GXCommon.SetData(settings, unit, DataType.Enum, Unit);
                    e.ByteArray = true;
                    return unit.Array();
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    return null;
            }
        }

        /// <summary>Encodes homogeneous numeric samples as compact-array type, element description and untagged contents.</summary>
        /// <param name="settings">The DLMS session settings used for scalar encoding.</param>
        /// <returns>The complete AXDR compact-array encoding.</returns>
        /// <exception cref="ArgumentException">The samples have incompatible or unsupported numeric types.</exception>
        private byte[] EncodeWaveform(GXDLMSSettings settings)
        {
            var contents = new GXByteBuffer();
            if (WaveformData != null)
            {
                foreach (object value in WaveformData)
                {
                    if (value == null || GXDLMSConverter.GetDLMSDataType(value.GetType()) != WaveformDataType)
                    {
                        throw new ArgumentException(Properties.Resources.CosemMeasurementInvalidSamples);
                    }
                    var item = new GXByteBuffer();
                    GXCommon.SetData(settings, item, WaveformDataType, value);
                    contents.Set(item.Array(), 1, item.Size - 1);
                }
            }
            var data = new GXByteBuffer();
            data.SetUInt8(DataType.CompactArray);
            data.SetUInt8(WaveformDataType);
            GXCommon.SetObjectCount(contents.Size, data);
            data.Set(contents.Array());
            return data.Array();
        }

        /// <summary>Checks the numeric alternatives permitted for compact waveform samples.</summary>
        /// <param name="type">The DLMS element type to validate.</param>
        /// <returns>True for a waveform-compatible integer or floating-point type.</returns>
        private static bool IsSampleType(DataType type)
        {
            return type == DataType.Int8 || type == DataType.Int16 || type == DataType.Int32 || type == DataType.Int64 || type == DataType.UInt8 || type == DataType.UInt16 || type == DataType.UInt32 || type == DataType.UInt64 || type == DataType.Float32 || type == DataType.Float64;
        }

        /// <summary>Validates an incoming waveform without changing the existing samples.</summary>
        /// <param name="value">The decoded compact-array sample collection.</param>
        /// <param name="type">The numeric type inferred from nonempty samples or retained for an empty collection.</param>
        /// <returns>A validated copy of the homogeneous samples.</returns>
        /// <exception cref="ArgumentException">The value is not a homogeneous numeric collection.</exception>
        private GXArray ParseWaveform(object value, out DataType type)
        {
            type = WaveformDataType;
            var samples = new GXArray();
            if (value == null)
            {
                return samples;
            }
            if (value is not IList list || value is byte[])
            {
                throw new ArgumentException(Properties.Resources.CosemMeasurementInvalidSamples);
            }
            foreach (object sample in list)
            {
                if (sample == null)
                {
                    throw new ArgumentException(Properties.Resources.CosemMeasurementInvalidSamples);
                }
                DataType sampleType = GXDLMSConverter.GetDLMSDataType(sample.GetType());
                if (samples.Count == 0)
                {
                    type = sampleType;
                }
                if (!IsSampleType(sampleType) || sampleType != type)
                {
                    throw new ArgumentException(Properties.Resources.CosemMeasurementInvalidSamples);
                }
                samples.Add(sample);
            }
            return samples;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            try
            {
                switch (e.Index)
                {
                    case 1: LogicalName = GXCommon.ToLogicalName(e.Value);
                        break;
                    case 2:
                        DataType type;
                        GXArray samples = ParseWaveform(e.Value, out type);
                        WaveformData = samples;
                        WaveformDataType = type;
                        break;
                    case 3: TriggerTime = Convert.ToUInt64(e.Value, CultureInfo.InvariantCulture);
                        break;
                    case 4:
                        if (e.Value is not IList fields || fields.Count != 2)
                        {
                            throw new ArgumentException(Properties.Resources.CosemMeasurementInvalidSource);
                        }
                        byte origin = Convert.ToByte(fields[0], CultureInfo.InvariantCulture);
                        ushort cause = Convert.ToUInt16(fields[1], CultureInfo.InvariantCulture);
                        if (origin > 1 || (origin == 0 && cause != 0))
                        {
                            throw new ArgumentException(Properties.Resources.CosemMeasurementInvalidSource);
                        }
                        TriggerSource = new GXDLMSMeasurementTriggerSource { Origin = (MeasurementTriggerOrigin)origin, Cause = cause };
                        break;
                    case 5: Status = Convert.ToByte(e.Value, CultureInfo.InvariantCulture);
                        break;
                    case 6: SamplingRate = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                        break;
                    case 7: NumberOfSamplesBeforeTrigger = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                        break;
                    case 8: NumberOfSamplesAfterTrigger = Convert.ToUInt32(e.Value, CultureInfo.InvariantCulture);
                        break;
                    case 9:
                        if (e.Value is not IList scalerUnit || scalerUnit.Count != 2)
                        {
                            throw new ArgumentException(Properties.Resources.CosemMeasurementInvalidScaler);
                        }
                        sbyte exponent = Convert.ToSByte(scalerUnit[0], CultureInfo.InvariantCulture);
                        Unit unit = (Unit)Convert.ToByte(scalerUnit[1], CultureInfo.InvariantCulture);
                        _scaler = exponent;
                        Unit = unit;
                        break;
                    default: e.Error = ErrorCode.ReadWriteDenied;
                        break;
                }
            }
            catch (Exception ex) when (ex is ArgumentException || ex is FormatException || ex is OverflowException || ex is InvalidCastException)
            {
                e.Error = ErrorCode.UnmatchedType;
            }
        }

        /// <inheritdoc/>
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                if (!ResetCapture())
                {
                    e.Error = ErrorCode.ReadWriteDenied;
                }
            }
            else if (e.Index == 2)
            {
                if (NumberOfSamplesBeforeTrigger == 0 || NumberOfSamplesAfterTrigger == 0 || !TriggerCapture())
                {
                    e.Error = ErrorCode.ReadWriteDenied;
                }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            return null;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            WaveformDataType = (DataType)reader.ReadElementContentAsInt("WaveformDataType", (int)DataType.Int16);
            object waveform = reader.ReadElementContentAsObject("WaveformData", new GXArray(), this, 2);
            DataType type;
            WaveformData = ParseWaveform(waveform, out type);
            WaveformDataType = type;
            TriggerTime = ulong.Parse(reader.ReadElementContentAsString("TriggerTime", "0"), CultureInfo.InvariantCulture);
            TriggerSource = new GXDLMSMeasurementTriggerSource
            {
                Origin = (MeasurementTriggerOrigin)reader.ReadElementContentAsInt("TriggerOrigin"),
                Cause = (ushort)reader.ReadElementContentAsInt("TriggerCause")
            };
            Status = (byte)reader.ReadElementContentAsInt("Status");
            SamplingRate = (uint)reader.ReadElementContentAsLong("SamplingRate");
            NumberOfSamplesBeforeTrigger = (uint)reader.ReadElementContentAsLong("NumberOfSamplesBeforeTrigger");
            NumberOfSamplesAfterTrigger = (uint)reader.ReadElementContentAsLong("NumberOfSamplesAfterTrigger");
            _scaler = (sbyte)reader.ReadElementContentAsInt("Scaler");
            Unit = (Unit)reader.ReadElementContentAsInt("Unit");
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("WaveformDataType", (int)WaveformDataType);
            writer.WriteElementObject("WaveformData", WaveformData ?? [], DataType.Array, DataType.None);
            writer.WriteElementString("TriggerTime", TriggerTime);
            writer.WriteElementString("TriggerOrigin", (int)(TriggerSource == null ? MeasurementTriggerOrigin.Remote : TriggerSource.Origin));
            writer.WriteElementString("TriggerCause", TriggerSource == null ? 0 : TriggerSource.Cause);
            writer.WriteElementString("Status", Status);
            writer.WriteElementString("SamplingRate", SamplingRate);
            writer.WriteElementString("NumberOfSamplesBeforeTrigger", NumberOfSamplesBeforeTrigger);
            writer.WriteElementString("NumberOfSamplesAfterTrigger", NumberOfSamplesAfterTrigger);
            writer.WriteElementString("Scaler", _scaler);
            writer.WriteElementString("Unit", (int)Unit);
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
