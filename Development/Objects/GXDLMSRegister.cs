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
using System.ComponentModel;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>A register holds a measurement together with its scale and physical unit. The scale tells a reader how to convert the stored number into the displayed engineering value.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to read an energy total, voltage or another scaled measurement.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSRegister" />.</para>
    /// <para>COSEM interface class 3.</para>
    /// </remarks>
    public class GXDLMSRegister : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// The base-10 exponent used to scale the raw register value.
        /// </summary>
        protected int scaler;

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSRegister" /> class.
        /// </summary>
        public GXDLMSRegister()
        : base(ObjectType.Register)
        {
        }

        /// <summary>
        /// Initializes register storage for the specified COSEM interface class and object address.
        /// </summary>
        /// <param name="type">The register or derived register interface class.</param>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        internal GXDLMSRegister(ObjectType type, string ln, ushort sn)
        : base(type, ln, sn)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSRegister" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSRegister(string ln)
        : this(ObjectType.Register, ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSRegister" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSRegister(string ln, ushort sn)
        : this(ObjectType.Register, ln, sn)
        {
        }

        /// <summary>
        /// Gets or sets the power-of-ten multiplier used to convert a raw register value to its engineering value. The encoded COSEM scaler is the base-10 exponent of this multiplier.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Scaler and unit).</para>
        /// </remarks>
        [DefaultValue(1.0)]
        public double Scaler
        {
            get
            {
                return Math.Pow(10, scaler);
            }
            set
            {
                scaler = (int)Math.Log10(value);
            }
        }

        /// <summary>
        /// Gets or sets the physical unit associated with the scaled register value.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Scaler and unit).</para>
        /// </remarks>
        [DefaultValue(Unit.None)]
        public Unit Unit
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the measurement value.</para>
        /// <para>Read Scaler and unit (attribute 3) before interpreting an unscaled measurement.</para>
        /// </summary>
        /// <remarks>
        /// Register value is not serialized because XML serializer can't handle all cases.
        /// <para>COSEM attribute 2 (Value).</para>
        /// </remarks>
#if !WINDOWS_UWP
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
#endif
        [System.Xml.Serialization.XmlIgnore()]
        public object Value
        {
            get;
            set;
        }

        /// <summary>
        /// Builds the request to invoke the reset action.
        /// <para>This action is used to reset value to default value.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0);
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Value, new GXStructure { Scaler, Unit } };
        }

        #region IGXDLMSBase Members


        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            // Resets the value to the default value.
            // The default value is an instance specific constant.
            if (e.Index == 1)
            {
                Value = null;
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            return null;
        }

        /// <inheritdoc />
        public override bool IsRead(int index)
        {
            if (index == 3)
            {
                return this.Unit != Unit.None;
            }
            return base.IsRead(index);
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
            //ScalerUnit
            if (all || !IsRead(3))
            {
                attributes.Add(3);
            }
            //Value
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Value", "Scaler and Unit" };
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
            return 3;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            DataType dt;
            switch (index)
            {
                case 1:
                    dt = DataType.OctetString;
                    break;
                case 2:
                    dt = base.GetDataType(index);
                    if (dt == DataType.None && Value != null)
                    {
                        dt = GXCommon.GetDLMSDataType(Value.GetType());
                    }
                    break;
                case 3:
                    dt = DataType.Structure;
                    break;
                case 4 when this is GXDLMSExtendedRegister:
                    dt = base.GetDataType(index);
                    break;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
            return dt;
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
                    //If client set new value.
                    if (!settings.IsServer && Scaler != 1 && Value != null)
                    {
                        DataType dt = base.GetDataType(2);
                        if (dt == DataType.None && Value != null)
                        {
                            dt = GXCommon.GetDLMSDataType(Value.GetType());
                            //If user has set initial value.
                            if (dt == DataType.String)
                            {
                                dt = DataType.None;
                            }
                        }
                        ret = Convert.ToDouble(Value) / Scaler;
                        if (dt != DataType.None)
                        {
                            ret = Convert.ChangeType(ret, GXCommon.GetDataType(dt));
                        }
                    }
                    else
                    {
                        ret = Value;
                    }
                    break;
                case 3:
                    e.ByteArray = true;
                    GXByteBuffer data = new GXByteBuffer();
                    data.SetUInt8((byte)DataType.Structure);
                    data.SetUInt8(2);
                    GXCommon.SetData(settings, data, DataType.Int8, scaler);
                    GXCommon.SetData(settings, data, DataType.Enum, Unit);
                    ret = data.Array();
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
                    if (Scaler != 1 && e.Value != null && !e.User)
                    {
                        try
                        {
                            if (settings != null && settings.IsServer)
                            {
                                Value = e.Value;
                            }
                            else
                            {
                                Value = Convert.ToDouble(e.Value) * Scaler;
                            }
                        }
                        catch (Exception)
                        {
                            //Sometimes scaler is set for wrong Object type.
                            Value = e.Value;
                        }
                    }
                    else
                    {
                        Value = e.Value;
                    }
                    break;
                case 3:
                    {
                        if (e.Value == null)
                        {
                            Scaler = 1;
                            Unit = Unit.None;
                        }
                        else
                        {
                            List<object> arr;
                            if (e.Value is List<object>)
                            {
                                arr = (List<object>)e.Value;
                            }
                            else
                            {
                                arr = new List<object>((object[])e.Value);
                            }
                            if (arr.Count != 2)
                            {
                                throw new Exception("SetValue failed. Invalid scaler unit value.");
                            }
                            scaler = Convert.ToInt32(arr[0]);
                            Unit = (Unit)(Convert.ToInt32(arr[1]) & 0xFF);
                        }

                        break;
                    }
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            Unit = (Unit)reader.ReadElementContentAsInt("Unit", 0);
            Scaler = reader.ReadElementContentAsDouble("Scaler", 1);
            Value = reader.ReadElementContentAsObject("Value", null, this, 2);
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Unit", (int)Unit);
            writer.WriteElementString("Scaler", Scaler, 1);
            writer.WriteElementObject("Value", Value, GetDataType(2), GetUIDataType(2));
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
