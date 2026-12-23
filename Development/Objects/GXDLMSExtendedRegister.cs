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
using Gurux.DLMS.Internal;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>An extended register adds status and a capture timestamp to a scaled measurement. This helps a reader interpret both the value and the circumstances of its capture.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it for a captured maximum or a billing reading that needs an associated status and time.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSExtendedRegister" />.</para>
    /// <para>The value, scaler and unit are inherited from <see cref="GXDLMSRegister" />. The reset action clears the value and updates the capture time.</para>
    /// <para>COSEM interface class 4.</para>
    /// </remarks>
    public class GXDLMSExtendedRegister : GXDLMSRegister, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSExtendedRegister" /> class.
        /// </summary>
        public GXDLMSExtendedRegister()
        : base(ObjectType.ExtendedRegister, null, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSExtendedRegister" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSExtendedRegister(string ln)
        : base(ObjectType.ExtendedRegister, ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSExtendedRegister" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSExtendedRegister(string ln, ushort sn)
        : base(ObjectType.ExtendedRegister, ln, sn)
        {
        }

        /// <summary>
        /// <para>Contains status information associated with the value.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Status).</para>
        /// </remarks>
        [XmlIgnore()]
        public object Status
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Records when the value was captured.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Capture time).</para>
        /// </remarks>
        [XmlIgnore()]
        public DateTime CaptureTime
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override DataType GetUIDataType(int index)
        {
            if (index == 5)
            {
                return DataType.DateTime;
            }
            return base.GetUIDataType(index);
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Value, new GXStructure { Scaler, Unit }, Status, CaptureTime };
        }

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            // Resets the value to the default value.
            // The default value is an instance specific constant.
            if (e.Index == 1)
            {
                Value = null;
                CaptureTime = DateTime.Now;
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
                return Unit != 0;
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
            //Status
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //CaptureTime
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             "Value",
                             "Scaler and Unit",
                             "Status",
                             "CaptureTime"
                            };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 5;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            if (index == 1)
            {
                return DataType.OctetString;
            }
            if (index == 2)
            {
                return base.GetDataType(index);
            }
            if (index == 3)
            {
                return DataType.Array;
            }
            if (index == 4)
            {
                return base.GetDataType(index);
            }
            if (index == 5)
            {
                return DataType.OctetString;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }


        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                return GXCommon.LogicalNameToBytes(LogicalName);
            }
            if (e.Index == 2)
            {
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
                    object tmp;
                    tmp = Convert.ToDouble(Value) / Scaler;
                    if (dt != DataType.None)
                    {
                        tmp = Convert.ChangeType(tmp, GXCommon.GetDataType(dt));
                    }
                    return tmp;
                }
                return Value;
            }
            if (e.Index == 3)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8(2);
                GXCommon.SetData(settings, data, DataType.Int8, scaler);
                GXCommon.SetData(settings, data, DataType.Enum, Unit);
                return data.Array();
            }
            if (e.Index == 4)
            {
                return Status;
            }
            if (e.Index == 5)
            {
                return CaptureTime;
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                LogicalName = GXCommon.ToLogicalName(e.Value);
            }
            else if (e.Index == 2)
            {
                if (Scaler != 1 && e.Value != null && !e.User)
                {
                    SetDataType(2, GXCommon.GetDLMSDataType(e.Value.GetType()));
                    try
                    {
                        if (settings.IsServer)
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
            }
            else if (e.Index == 3)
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
                        throw new Exception("setValue failed. Invalid scaler unit value.");
                    }
                    scaler = Convert.ToInt32(arr[0]);
                    Unit = (Unit)Convert.ToInt32(arr[1]);
                }
            }
            else if (e.Index == 4)
            {
                Status = e.Value;
            }
            else if (e.Index == 5)
            {
                if (e.Value is byte[])
                {
                    e.Value = GXDLMSClient.ChangeType((byte[])e.Value, DataType.DateTime, settings == null ? false : settings.UseUtc2NormalTime);
                }
                else if (e.Value is string)
                {
                    e.Value = new GXDateTime((string)e.Value);
                }
                //Actaris meters might return null.
                if (e.Value == null)
                {
                    CaptureTime = new GXDateTime();
                }
                else
                {
                    CaptureTime = ((GXDateTime)e.Value).Value.LocalDateTime;
                }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            Unit = (Unit)reader.ReadElementContentAsInt("Unit", 0);
            Scaler = reader.ReadElementContentAsDouble("Scaler", 1);
            Value = reader.ReadElementContentAsObject("Value", null, this, 2);
            Status = reader.ReadElementContentAsObject("Status", null, this, 4);
            GXDateTime dt = reader.ReadElementContentAsDateTime("CaptureTime");
            if (dt == null)
            {
                CaptureTime = DateTime.MinValue;
            }
            else
            {
                CaptureTime = dt.Value.ToLocalTime().LocalDateTime;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Unit", (int)Unit);
            writer.WriteElementString("Scaler", Scaler, 1);
            writer.WriteElementObject("Value", Value, GetDataType(2), GetUIDataType(2));
            writer.WriteElementObject("Status", Status);
            writer.WriteElementString("CaptureTime", CaptureTime);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
