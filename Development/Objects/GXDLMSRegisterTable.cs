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
using System.ComponentModel;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{

    /// <summary>
    /// <para>Register table object is used to group homogeneous entries.</para>
    /// </summary>
    /// <remarks>
    /// <para>Cell identifiers select group E of each source object's logical name. Values are stored in capture order as raw protocol values; the common scaler and unit are exposed separately.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSRegisterTable" />.</para>
    /// <para>COSEM interface class 61.</para>
    /// </remarks>
    public class GXDLMSRegisterTable : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>
        /// Stores the signed base-10 exponent encoded in the scaler/unit attribute.
        /// </summary>
        private sbyte _scaler;

        /// <summary>Initializes a Register table with an unspecified logical name.</summary>
        public GXDLMSRegisterTable() : this(null, 0) { }

        /// <summary>Initializes a Register table with a logical name.</summary>
        /// <param name="ln">The six-part OBIS logical name.</param>
        public GXDLMSRegisterTable(string ln) : this(ln, 0) { }

        /// <summary>Initializes a Register table with logical and short names.</summary>
        /// <param name="ln">The six-part OBIS logical name.</param>
        /// <param name="sn">The short name of the object.</param>
        public GXDLMSRegisterTable(string ln, ushort sn) : base(ObjectType.RegisterTable, ln, sn) { }

        /// <summary>
        /// Gets or sets the captured raw attribute values, in cell-definition order.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2.</para>
        /// </remarks>
        [XmlIgnore]
        public GXArray TableCellValues { get; set; } = new GXArray();

        /// <summary>
        /// Gets or sets the common object identity, cell identifiers and captured attribute.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3.</para>
        /// </remarks>
        [XmlIgnore]
        public GXDLMSRegisterTableDefinition TableCellDefinition { get; set; } = new GXDLMSRegisterTableDefinition();

        /// <summary>
        /// Gets or sets the power-of-ten multiplier applied to raw numeric cell values.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4.</para>
        /// </remarks>
        /// <exception cref="ArgumentOutOfRangeException">The multiplier is not a positive power of ten with an Int8 exponent.</exception>
        [DefaultValue(1.0)]
        public double Scaler
        {
            get { return Math.Pow(10, _scaler); }
            set
            {
                double exponent = Math.Log10(value);
                if (Double.IsNaN(exponent) || Double.IsInfinity(exponent) ||
                    exponent < SByte.MinValue || exponent > SByte.MaxValue ||
                    Math.Abs(exponent - Math.Round(exponent)) > 1e-10)
                {
                    throw new ArgumentOutOfRangeException(nameof(value), Properties.Resources.RegisterTableInvalidScaler);
                }
                _scaler = (sbyte)Math.Round(exponent);
            }
        }

        /// <summary>
        /// Gets or sets the common measurement unit of captured Register values.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4.</para>
        /// </remarks>
        [DefaultValue(Unit.None)]
        public Unit Unit { get; set; } = Unit.None;

        /// <summary>
        /// Clears the captured values while retaining the cell definition and scaler/unit.
        /// </summary>
        public void Reset() { TableCellValues = new GXArray(); }

        /// <summary>
        /// Builds the request to invoke the reset action.
        /// <para>This action is used to reset value to default value.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames.</returns>
        public byte[][] Reset(GXDLMSClient client) { return client.Method(this, 1, (sbyte)0); }

        /// <summary>
        /// Builds the request to invoke the capture action.
        /// <para>Copies the target values to the table cell values list</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames.</returns>
        public byte[][] Capture(GXDLMSClient client) { return client.Method(this, 2, (sbyte)0); }

        /// <summary>
        /// Captures the configured attributes from the local server's objects.
        /// </summary>
        /// <param name="server">The server providing object values and capture callbacks.</param>
        /// <exception cref="ArgumentNullException">The server is null.</exception>
        /// <exception cref="GXDLMSException">A source object is unavailable or a read fails.</exception>
        public void Capture(GXDLMSServer server)
        {
            if (server == null)
            {
                throw new ArgumentNullException(nameof(server));
            }

            ErrorCode error = Capture(server.Settings, server);
            if (error != ErrorCode.Ok)
            {
                throw new GXDLMSException((int)error);
            }
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, TableCellValues, TableCellDefinition, new GXStructure { Scaler, Unit } };
        }

        /// <inheritdoc />
        /// <exception cref="ArgumentException">The attribute index is outside the range 1 to 4.</exception>
        public override DataType GetDataType(int index)
        {
            switch (index)
            {
                case 1: return DataType.OctetString;
                case 2: return DataType.Array;
                case 3:
                case 4: return DataType.Structure;
                default: throw new ArgumentException(Properties.Resources.RegisterTableInvalidAttributeIndex, nameof(index));
            }
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount() { return 4; }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount() { return 2; }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion() { return 0; }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new[] { GXCommon.GetLogicalNameString(), Properties.Resources.RegisterTableCellValuesLabel, Properties.Resources.RegisterTableCellDefinitionLabel, Properties.Resources.ScalerAndUnitLabel };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames() { return new[] { Properties.Resources.ResetLabel, Properties.Resources.CaptureLabel }; }

        /// <inheritdoc />
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = new List<int>();
            if (all || String.IsNullOrEmpty(LogicalName))
            {
                attributes.Add(1);
            }

            if (all || (CanRead(3) && !IsRead(3)))
            {
                attributes.Add(3);
            }

            if (all || (CanRead(4) && !IsRead(4)))
            {
                attributes.Add(4);
            }

            if (all || CanRead(2))
            {
                attributes.Add(2);
            }

            return attributes.ToArray();
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                return GXCommon.LogicalNameToBytes(LogicalName);
            }

            GXByteBuffer data = new GXByteBuffer();
            switch (e.Index)
            {
                case 2:
                    GXCommon.SetData(settings, data, DataType.Array, TableCellValues ?? new GXArray());
                    break;
                case 3:
                    TableCellDefinition.Validate();
                    data.SetUInt8(DataType.Structure);
                    data.SetUInt8(4);
                    GXCommon.SetData(settings, data, DataType.UInt16, (ushort)TableCellDefinition.ClassId);
                    GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(TableCellDefinition.LogicalName));
                    data.SetUInt8(DataType.Array);
                    GXCommon.SetObjectCount(TableCellDefinition.GroupEValues.Length, data);
                    foreach (byte value in TableCellDefinition.GroupEValues)
                    {
                        GXCommon.SetData(settings, data, DataType.UInt8, value);
                    }

                    GXCommon.SetData(settings, data, DataType.Int8, TableCellDefinition.AttributeIndex);
                    break;
                case 4:
                    data.SetUInt8(DataType.Structure);
                    data.SetUInt8(2);
                    GXCommon.SetData(settings, data, DataType.Int8, _scaler);
                    GXCommon.SetData(settings, data, DataType.Enum, Unit);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    return null;
            }
            e.ByteArray = true;
            return data.Array();
        }

        /// <summary>
        /// Validates that a decoded attribute is an array or structure rather than an octet string.
        /// </summary>
        /// <param name="value">The decoded DLMS attribute value.</param>
        /// <returns>The collection of decoded fields or cells.</returns>
        /// <exception cref="ArgumentException">The value is not a collection, or it is an octet string.</exception>
        private static IList AsList(object value)
        {
            if (value is IList list && !(value is byte[]))
            {
                return list;
            }

            throw new ArgumentException(Properties.Resources.RegisterTableExpectedCollection, nameof(value));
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
                    GXArray values = new GXArray();
                    if (e.Value != null)
                    {
                        foreach (object value in AsList(e.Value))
                        {
                            values.Add(value);
                        }
                    }

                    TableCellValues = values;
                    break;
                case 3:
                    IList definition = AsList(e.Value);
                    if (definition.Count != 4)
                    {
                        throw new ArgumentException(Properties.Resources.RegisterTableDefinitionFieldCount);
                    }

                    IList groups = AsList(definition[2]);
                    byte[] cells = new byte[groups.Count];
                    for (int pos = 0; pos != cells.Length; ++pos)
                    {
                        cells[pos] = Convert.ToByte(groups[pos]);
                    }

                    GXDLMSRegisterTableDefinition parsed = new GXDLMSRegisterTableDefinition
                    {
                        ClassId = (ObjectType)Convert.ToUInt16(definition[0]),
                        LogicalName = GXCommon.ToLogicalName(definition[1]),
                        GroupEValues = cells,
                        AttributeIndex = Convert.ToSByte(definition[3])
                    };
                    parsed.Validate();
                    TableCellDefinition = parsed;
                    // Reading the definition after the cells must not discard the client's values.
                    if (settings != null && settings.IsServer)
                    {
                        Reset();
                    }
                    break;
                case 4:
                    IList scalerUnit = AsList(e.Value);
                    if (scalerUnit.Count != 2)
                    {
                        throw new ArgumentException(Properties.Resources.RegisterTableScalerUnitFieldCount);
                    }

                    sbyte exponent = Convert.ToSByte(scalerUnit[0]);
                    Unit unit = (Unit)Convert.ToByte(scalerUnit[1]);
                    _scaler = exponent;
                    Unit = unit;
                    break;
                default: e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>
        /// Reads an attribute through server callbacks and takes a copy retaining its DLMS data type.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <param name="server">The server supplying read callbacks, or null when callbacks are unavailable.</param>
        /// <param name="target">The object supplying the cell value.</param>
        /// <param name="index">The one-based source attribute index.</param>
        /// <returns>A snapshot of the attribute value with no mutable references to the source.</returns>
        /// <exception cref="GXDLMSException">Reading fails or returns incomplete encoded data.</exception>
        private static object ReadCell(GXDLMSSettings settings, GXDLMSServer server, GXDLMSObject target, int index)
        {
            ValueEventArgs e = server == null
                ? new ValueEventArgs(settings, target, index, 0, null)
                : new ValueEventArgs(server, target, index, 0, null);
            ValueEventArgs[] args = { e };
            if (server != null)
            {
                server.NotifyRead(args);
            }

            if (e.Error != ErrorCode.Ok)
            {
                throw new GXDLMSException((int)e.Error);
            }

            object value = e.Handled ? e.Value : ((IGXDLMSBase)target).GetValue(settings, e);
            e.Value = value;
            if (server != null)
            {
                server.NotifyPostRead(args);
            }

            if (e.Error != ErrorCode.Ok)
            {
                throw new GXDLMSException((int)e.Error);
            }

            value = e.Value;
            GXByteBuffer data;
            if (e.ByteArray && value is byte[] encoded)
            {
                data = new GXByteBuffer(encoded);
            }
            else
            {
                data = new GXByteBuffer();
                GXCommon.SetData(settings, data, target.GetDataType(index), value);
            }
            GXDataInfo info = new GXDataInfo();
            object snapshot = GXCommon.GetData(settings, data, info);
            if (!info.Complete || data.Available != 0)
            {
                throw new GXDLMSException((int)ErrorCode.UnmatchedType);
            }

            return snapshot;
        }

        /// <summary>
        /// Replaces the table values only after all configured cells have been captured successfully.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <param name="server">The server providing object values and capture callbacks.</param>
        /// <returns>The access error encountered, or <see cref="ErrorCode.Ok" /> after a successful capture.</returns>
        /// <exception cref="GXDLMSException">A source attribute or read callback reports an access error.</exception>
        private ErrorCode Capture(GXDLMSSettings settings, GXDLMSServer server)
        {
            if (settings == null)
            {
                return ErrorCode.UnavailableObject;
            }

            TableCellDefinition.Validate();
            byte[] ln = GXCommon.LogicalNameToBytes(TableCellDefinition.LogicalName);
            GXArray values = new GXArray();
            foreach (byte group in TableCellDefinition.GroupEValues)
            {
                ln[4] = group;
                GXDLMSObject target = settings.Objects.FindByLN(TableCellDefinition.ClassId, GXCommon.ToLogicalName(ln));
                if (!(target is IGXDLMSBase api) || target == this)
                {
                    return ErrorCode.UndefinedObject;
                }

                int index = TableCellDefinition.AttributeIndex;
                if (index > api.GetAttributeCount())
                {
                    return ErrorCode.ReadWriteDenied;
                }

                if (index == 0)
                {
                    GXStructure attributes = new GXStructure();
                    for (int pos = 1; pos <= api.GetAttributeCount(); ++pos)
                    {
                        if (!target.CanRead(pos))
                        {
                            return ErrorCode.ReadWriteDenied;
                        }

                        attributes.Add(ReadCell(settings, server, target, pos));
                    }
                    values.Add(attributes);
                }
                else
                {
                    if (!target.CanRead(index))
                    {
                        return ErrorCode.ReadWriteDenied;
                    }

                    values.Add(ReadCell(settings, server, target, index));
                }
            }
            TableCellValues = values;
            return ErrorCode.Ok;
        }

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                Reset();
            }
            else if (e.Index == 2)
            {
                try { e.Error = Capture(settings, e.Server); }
                catch (GXDLMSException ex) { e.Error = (ErrorCode)ex.ErrorCode; }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }

            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            Unit = (Unit)reader.ReadElementContentAsInt("Unit");
            Scaler = reader.ReadElementContentAsDouble("Scaler", 1);
            TableCellValues = new GXArray();
            string encodedValues = reader.ReadElementContentAsString("TableCellValues");
            object values = null;
            if (!String.IsNullOrEmpty(encodedValues))
            {
                GXByteBuffer data = new GXByteBuffer(GXCommon.HexToBytes(encodedValues));
                GXDataInfo info = new GXDataInfo();
                values = GXCommon.GetData(null, data, info);
                if (!info.Complete || data.Available != 0)
                {
                    throw new ArgumentException(Properties.Resources.RegisterTableInvalidSavedValues);
                }
            }
            if (values != null)
            {
                foreach (object value in AsList(values))
                {
                    TableCellValues.Add(value);
                }
            }

            if (reader.IsStartElement("TableCellDefinition", true))
            {
                GXDLMSRegisterTableDefinition definition = new GXDLMSRegisterTableDefinition();
                definition.ClassId = (ObjectType)reader.ReadElementContentAsInt("ClassId");
                definition.LogicalName = reader.ReadElementContentAsString("LogicalName");
                IList items;
                if (reader.IsStartElement("GroupEValues", false) && !reader.HasTypeAttribute)
                {
                    List<byte> groupValues = new List<byte>();
                    reader.IsStartElement("GroupEValues", true);
                    while (reader.IsStartElement("Item", false))
                    {
                        groupValues.Add(checked((byte)reader.ReadElementContentAsInt("Item")));
                    }
                    reader.ReadEndElement("GroupEValues");
                    items = groupValues;
                }
                else
                {
                    object groups = reader.ReadElementContentAsObject("GroupEValues", null, null, 0);
                    items = AsList(groups ?? new object[0]);
                }
                definition.GroupEValues = new byte[items.Count];
                for (int pos = 0; pos != items.Count; ++pos)
                {
                    definition.GroupEValues[pos] = Convert.ToByte(items[pos]);
                }

                definition.AttributeIndex = checked((sbyte)reader.ReadElementContentAsInt("AttributeIndex", 2));
                reader.ReadEndElement("TableCellDefinition");
                definition.Validate();
                TableCellDefinition = definition;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Unit", (int)Unit);
            writer.WriteElementString("Scaler", Scaler, 1);
            // Preserve the exact DLMS types, including nested structures and enum cells.
            GXByteBuffer encodedValues = new GXByteBuffer();
            GXCommon.SetData(null, encodedValues, DataType.Array, TableCellValues ?? new GXArray());
            writer.WriteElementString("TableCellValues", GXCommon.ToHex(encodedValues.Array(), false));
            TableCellDefinition.Validate();
            writer.WriteStartElement("TableCellDefinition");
            writer.WriteElementString("ClassId", (int)TableCellDefinition.ClassId);
            writer.WriteElementString("LogicalName", TableCellDefinition.LogicalName);
            GXArray groups = new GXArray();
            foreach (byte value in TableCellDefinition.GroupEValues)
            {
                groups.Add(value);
            }

            writer.WriteElementObject("GroupEValues", groups, DataType.Array, DataType.Array);
            // The writer omits integer zero by default, but zero selects all attributes.
            writer.WriteElementString("AttributeIndex", TableCellDefinition.AttributeIndex.ToString(System.Globalization.CultureInfo.InvariantCulture));
            writer.WriteEndElement();
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader) { }
    }
}
