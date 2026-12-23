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
using System.Xml.Serialization;
using System.Collections.Generic;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{

    /// <summary>Describes a physical sensor and monitors its raw and processed measurements against script thresholds.</summary>
    public class GXDLMSSensorManager : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        public GXDLMSSensorManager() : this("0.0.0.0.0.0", 0)
        {
        }

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        /// <param name="ln">Six-component logical name.</param>
        public GXDLMSSensorManager(string ln) : this(ln, 0)
        {
        }

        /// <summary>Initializes the protocol attributes with standard defaults.</summary>
        /// <param name="ln">Six-component logical name.</param>
        /// <param name="sn">Short name address.</param>
        public GXDLMSSensorManager(string ln, ushort sn) : base(ObjectType.SensorManager, ln, sn)
        {
            SerialNumber = [];
            MetrologicalIdentification = [];
            OutputType = 0;
            AdjustmentMethod = [];
            SealingMethod = 0;
            RawValue = null;
            Unit = Unit.None;
            Status = null;
            CaptureTime = new GXDateTime();
            RawValueThresholds = [];
            RawValueActions = [];
            ProcessedValue = new GXDLMSMonitoredValue { LogicalName = "0.0.0.0.0.0" };
            ProcessedValueThresholds = [];
            ProcessedValueActions = [];
        }

        /// <summary>Sensor serial number octets.</summary>
        [XmlIgnore]
        public byte[] SerialNumber { get; set; }

        /// <summary>Calibration and metrological identification octets.</summary>
        [XmlIgnore]
        public byte[] MetrologicalIdentification { get; set; }

        /// <summary>Physical sensor output type defined by COSEM.</summary>
        [XmlIgnore]
        public SensorOutputType OutputType { get; set; }

        /// <summary>Sensor adjustment method description.</summary>
        [XmlIgnore]
        public byte[] AdjustmentMethod { get; set; }

        /// <summary>Seal type: none, mechanical, electronic or software.</summary>
        [XmlIgnore]
        public SensorSealingMethod SealingMethod { get; set; }

        /// <summary>Physical value captured from the sensor.</summary>
        [XmlIgnore]
        public object RawValue { get; set; }

        /// <summary>Scaling exponent and engineering unit for raw values.</summary>
        [XmlIgnore]
        public sbyte Scaler { get; set; }

        /// <summary>Engineering unit of the raw sensor value.</summary>
        [XmlIgnore]
        public Unit Unit { get; set; }

        /// <summary>Instance-specific status of the latest raw value.</summary>
        [XmlIgnore]
        public object Status { get; set; }

        /// <summary>Timestamp at which the raw value was captured.</summary>
        [XmlIgnore]
        public GXDateTime CaptureTime { get; set; }

        /// <summary>Thresholds with the same data type as the raw value.</summary>
        [XmlIgnore]
        public object[] RawValueThresholds { get; set; }

        /// <summary>Scripts executed when raw thresholds are crossed.</summary>
        [XmlIgnore]
        public GXDLMSActionSet[] RawValueActions { get; set; }

        /// <summary>COSEM object attribute holding the processed sensor value.</summary>
        [XmlIgnore]
        public GXDLMSMonitoredValue ProcessedValue { get; set; }

        /// <summary>Thresholds with the same data type as the processed value.</summary>
        [XmlIgnore]
        public object[] ProcessedValueThresholds { get; set; }

        /// <summary>Scripts executed when processed thresholds are crossed.</summary>
        [XmlIgnore]
        public GXDLMSActionSet[] ProcessedValueActions { get; set; }

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            return [LogicalName, SerialNumber, MetrologicalIdentification, OutputType, AdjustmentMethod, SealingMethod, RawValue, new object[] { Scaler, Unit }, Status, CaptureTime, RawValueThresholds, RawValueActions, ProcessedValue, ProcessedValueThresholds, ProcessedValueActions];
        }

        /// <summary>Requests restoration of the sensor raw value to its configured default and updates its capture timestamp.</summary>
        /// <param name="client">Client encoding the request.</param>
        /// <returns>Encoded action request frames.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0, DataType.Int8);
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = [];
            for (int index = 1; index <= 15; ++index)
            {
                if (all || (index == 1 ? string.IsNullOrEmpty(LogicalName) : CanRead(index)))
                {
                    attributes.Add(index);
                }
            }
            return [.. attributes];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 15;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc/>
        public override DataType GetDataType(int index)
        {
            return index switch
            {
                1 => DataType.OctetString,
                2 => DataType.OctetString,
                3 => DataType.OctetString,
                4 => DataType.Enum,
                5 => DataType.OctetString,
                6 => DataType.Enum,
                7 => base.GetDataType(index) == DataType.None ? GXDLMSConverter.GetDLMSDataType(RawValue) : base.GetDataType(index),
                8 => DataType.Structure,
                9 => base.GetDataType(index) == DataType.None ? GXDLMSConverter.GetDLMSDataType(Status) : base.GetDataType(index),
                10 => DataType.DateTime,
                11 => DataType.Array,
                12 => DataType.Array,
                13 => DataType.Structure,
                14 => DataType.Array,
                15 => DataType.Array,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex, nameof(index)),
            };
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemSerialNumber, Properties.Resources.CosemMetrologicalIdentification, Properties.Resources.CosemOutputType, Properties.Resources.CosemAdjustmentMethod, Properties.Resources.CosemSealingMethod, Properties.Resources.CosemRawValue, Properties.Resources.CosemScalerUnit, Properties.Resources.CosemMeasurementStatus, Properties.Resources.CosemCaptureTime, Properties.Resources.CosemRawValueThresholds, Properties.Resources.CosemRawValueActions, Properties.Resources.CosemProcessedValue, Properties.Resources.CosemProcessedValueThresholds, Properties.Resources.CosemProcessedValueActions];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [Properties.Resources.ResetLabel];
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1: return GXCommon.LogicalNameToBytes(LogicalName);
                case 2: return SerialNumber;
                case 3: return MetrologicalIdentification;
                case 4: return OutputType;
                case 5: return AdjustmentMethod;
                case 6: return SealingMethod;
                case 7: return RawValue;
                case 8: return Encode(settings, DataType.Structure, new GXStructure { Scaler, new GXEnum((byte)Unit) });
                case 9: return Status;
                case 10: return CaptureTime;
                case 11: return Encode(settings, DataType.Array, RawValueThresholds);
                case 12: return Encode(settings, DataType.Array, ActionValues(RawValueActions));
                case 13: return Encode(settings, DataType.Structure, ProcessedValues());
                case 14: return Encode(settings, DataType.Array, ProcessedValueThresholds);
                case 15: return Encode(settings, DataType.Array, ActionValues(ProcessedValueActions));
                default: e.Error = ErrorCode.ReadWriteDenied; return null;
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1: LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2: SerialNumber = (byte[])e.Value;
                    break;
                case 3: MetrologicalIdentification = (byte[])e.Value;
                    break;
                case 4: OutputType = (SensorOutputType)Convert.ToByte(e.Value);
                    break;
                case 5: AdjustmentMethod = (byte[])e.Value;
                    break;
                case 6: SealingMethod = (SensorSealingMethod)Convert.ToByte(e.Value);
                    break;
                case 7: RawValue = e.Value;
                    break;
                case 8:
                    IList<object> scaler = (IList<object>)e.Value;
                    Scaler = Convert.ToSByte(scaler[0]);
                    Unit = (Unit)Convert.ToByte(scaler[1]);
                    break;
                case 9: Status = e.Value;
                    break;
                case 10: CaptureTime = e.Value is GXDateTime captured ? captured : (GXDateTime)GXDLMSClient.ChangeType((byte[])e.Value, DataType.DateTime, settings.UseUtc2NormalTime);
                    break;
                case 11: RawValueThresholds = [.. (IEnumerable<object>)e.Value];
                    break;
                case 12: RawValueActions = DecodeActions(e.Value);
                    break;
                case 13: ProcessedValue = DecodeProcessed(e.Value);
                    break;
                case 14: ProcessedValueThresholds = [.. (IEnumerable<object>)e.Value];
                    break;
                case 15: ProcessedValueActions = DecodeActions(e.Value);
                    break;
                default: e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc/>
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                RawValue = DefaultRawValue;
                CaptureTime = new GXDateTime(DateTime.Now);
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
            DefaultRawValue = reader.ReadElementContentAsObject("DefaultRawValue", null, null, 0);
            SerialNumber = GXCommon.HexToBytes(reader.ReadElementContentAsString("SerialNumber"));
            MetrologicalIdentification = GXCommon.HexToBytes(reader.ReadElementContentAsString("MetrologicalIdentification"));
            OutputType = (SensorOutputType)reader.ReadElementContentAsInt("OutputType");
            AdjustmentMethod = GXCommon.HexToBytes(reader.ReadElementContentAsString("AdjustmentMethod"));
            SealingMethod = (SensorSealingMethod)reader.ReadElementContentAsInt("SealingMethod");
            RawValue = reader.ReadElementContentAsObject("RawValue", null, this, 7);
            Scaler = (sbyte)reader.ReadElementContentAsInt("Scaler");
            Unit = (Unit)reader.ReadElementContentAsInt("Unit");
            Status = reader.ReadElementContentAsObject("Status", null, this, 9);
            object captureTime = reader.ReadElementContentAsObject("CaptureTime", new GXDateTime(), null, 0);
            CaptureTime = captureTime is GXDateTime captured ? captured : (GXDateTime)GXDLMSClient.ChangeType((byte[])captureTime, DataType.DateTime, false);
            RawValueThresholds = [.. (IEnumerable<object>)reader.ReadElementContentAsObject("RawValueThresholds", null, null, 0)];
            RawValueActions = DecodeActions(reader.ReadElementContentAsObject("RawValueActions", null, null, 0));
            ProcessedValue = DecodeProcessed(reader.ReadElementContentAsObject("ProcessedValue", null, null, 0));
            ProcessedValueThresholds = [.. (IEnumerable<object>)reader.ReadElementContentAsObject("ProcessedValueThresholds", null, null, 0)];
            ProcessedValueActions = DecodeActions(reader.ReadElementContentAsObject("ProcessedValueActions", null, null, 0));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementObject("DefaultRawValue", DefaultRawValue);
            writer.WriteElementString("SerialNumber", GXCommon.ToHex(SerialNumber, false));
            writer.WriteElementString("MetrologicalIdentification", GXCommon.ToHex(MetrologicalIdentification, false));
            writer.WriteElementString("OutputType", (int)OutputType);
            writer.WriteElementString("AdjustmentMethod", GXCommon.ToHex(AdjustmentMethod, false));
            writer.WriteElementString("SealingMethod", (int)SealingMethod);
            writer.WriteElementObject("RawValue", RawValue, GetDataType(7), GetUIDataType(7));
            writer.WriteElementString("Scaler", Scaler);
            writer.WriteElementString("Unit", (int)Unit);
            writer.WriteElementObject("Status", Status, GetDataType(9), GetUIDataType(9));
            writer.WriteElementObject("CaptureTime", CaptureTime);
            writer.WriteElementObject("RawValueThresholds", ThresholdValues(RawValueThresholds));
            writer.WriteElementObject("RawValueActions", ActionValues(RawValueActions));
            writer.WriteElementObject("ProcessedValue", ProcessedValues());
            writer.WriteElementObject("ProcessedValueThresholds", ThresholdValues(ProcessedValueThresholds));
            writer.WriteElementObject("ProcessedValueActions", ActionValues(ProcessedValueActions));
        }


        /// <summary>Instance-specific default restored by the reset method.</summary>
        [XmlIgnore]
        public object DefaultRawValue { get; set; }

        /// <summary>Serializes a typed COSEM value.</summary>
        /// <param name="settings">Protocol settings.</param>
        /// <param name="type">Outer wire type.</param>
        /// <param name="value">Typed value to encode.</param>
        /// <returns>Encoded AXDR value.</returns>
        private static byte[] Encode(GXDLMSSettings settings, DataType type, object value)
        {
            GXByteBuffer data = new();
            GXCommon.SetData(settings, data, type, value);
            return data.Array();
        }

        /// <summary>Builds the processed attribute reference.</summary>
        /// <returns>Class ID, logical name and signed attribute index.</returns>
        private GXStructure ProcessedValues()
        {
            GXDLMSMonitoredValue reference = ProcessedValue ?? new GXDLMSMonitoredValue { LogicalName = "0.0.0.0.0.0" };
            return [(ushort)reference.ObjectType, GXCommon.LogicalNameToBytes(reference.LogicalName), (sbyte)reference.AttributeIndex];
        }

        /// <summary>Decodes a processed attribute reference.</summary>
        /// <param name="value">Three-field COSEM structure.</param>
        /// <returns>The referenced object attribute.</returns>
        private static GXDLMSMonitoredValue DecodeProcessed(object value)
        {
            if (value == null)
            {
                return new GXDLMSMonitoredValue { LogicalName = "0.0.0.0.0.0" };
            }
            IList<object> fields = (IList<object>)value;
            return new GXDLMSMonitoredValue { ObjectType = (ObjectType)Convert.ToUInt16(fields[0]), LogicalName = GXCommon.ToLogicalName(fields[1]), AttributeIndex = Convert.ToSByte(fields[2]) };
        }

        /// <summary>Converts threshold actions into their nested COSEM structures.</summary>
        /// <param name="actions">Up and down script references.</param>
        /// <returns>The action_set array.</returns>
        private static GXArray ActionValues(GXDLMSActionSet[] actions)
        {
            GXArray values = [];
            foreach (GXDLMSActionSet action in actions ?? [])
            {
                values.Add(new GXStructure { new GXStructure { GXCommon.LogicalNameToBytes(action.ActionUp.LogicalName), action.ActionUp.ScriptSelector }, new GXStructure { GXCommon.LogicalNameToBytes(action.ActionDown.LogicalName), action.ActionDown.ScriptSelector } });
            }
            return values;
        }

        /// <summary>Decodes threshold crossing scripts.</summary>
        /// <param name="value">Array of nested up/down action structures.</param>
        /// <returns>Typed script action pairs.</returns>
        private static GXDLMSActionSet[] DecodeActions(object value)
        {
            List<GXDLMSActionSet> actions = [];
            foreach (object item in (IEnumerable<object>)value ?? Array.Empty<object>())
            {
                IList<object> fields = (IList<object>)item;
                IList<object> up = (IList<object>)fields[0];
                IList<object> down = (IList<object>)fields[1];
                GXDLMSActionSet action = new();
                action.ActionUp.LogicalName = GXCommon.ToLogicalName(up[0]);
                action.ActionUp.ScriptSelector = Convert.ToUInt16(up[1]);
                action.ActionDown.LogicalName = GXCommon.ToLogicalName(down[0]);
                action.ActionDown.ScriptSelector = Convert.ToUInt16(down[1]);
                actions.Add(action);
            }
            return [.. actions];
        }


        /// <summary>Preserves the individual CHOICE types in a threshold array.</summary>
        /// <param name="thresholds">Thresholds in configured order.</param>
        /// <returns>Typed COSEM array for persistence.</returns>
        private static GXArray ThresholdValues(object[] thresholds)
        {
            GXArray values = [.. thresholds ?? []];
            return values;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
