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
using System.Xml.Serialization;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Enums;
using System.Globalization;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>A demand register calculates an average measurement over a defined interval. It keeps the current calculation and the result of the previous completed interval.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to inspect average electrical demand over successive 15-minute intervals.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSDemandRegister" />.</para>
    /// <para>COSEM interface class 5.</para>
    /// </remarks>
    public class GXDLMSDemandRegister : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// The base-10 exponent used to scale the raw demand values.
        /// </summary>
        protected int scaler;

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDemandRegister" /> class.
        /// </summary>
        public GXDLMSDemandRegister()
        : base(ObjectType.DemandRegister)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDemandRegister" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSDemandRegister(string ln)
        : base(ObjectType.DemandRegister, ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDemandRegister" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSDemandRegister(string ln, ushort sn)
        : base(ObjectType.DemandRegister, ln, sn)
        {
        }

        /// <summary>
        /// <para>Shows the average being calculated for the current interval.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Current average value).</para>
        /// </remarks>
        [XmlIgnore()]
        public object CurrentAverageValue
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the average from the last completed interval.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Last average value).</para>
        /// </remarks>
        [XmlIgnore()]
        public object LastAverageValue
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the power-of-ten multiplier used to convert a raw register value to its engineering value. The encoded COSEM scaler is the base-10 exponent of this multiplier.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Scaler and unit).</para>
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
        /// <para>COSEM attribute 4 (Scaler and unit).</para>
        /// </remarks>
        [DefaultValue(Unit.None)]
        public Unit Unit
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Provides status information associated with the measurement.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Status).</para>
        /// </remarks>
        [XmlIgnore()]
        public Object Status
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Records the capture time associated with the last completed average.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Capture time).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime CaptureTime
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Records when the current averaging interval began.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Start time current).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime StartTimeCurrent
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the averaging period in seconds.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Period).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 Period
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines how many periods are used in the demand calculation, including sliding-demand calculations.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Number of periods).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 NumberOfPeriods
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override bool IsRead(int index)
        {
            if (index == 4)
            {
                return this.Unit != Unit.None;
            }
            return base.IsRead(index);
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, CurrentAverageValue, LastAverageValue, new GXStructure{ Scaler, Unit },
                              Status, CaptureTime, StartTimeCurrent, Period, NumberOfPeriods
                            };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = new List<int>();
            //LN is static and read only once.
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                attributes.Add(1);
            }

            //Scaler and Unit
            if (all || !IsRead(4))
            {
                attributes.Add(4);
            }
            //CurrentAverageValue
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }

            //LastAverageValue
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //Status
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //CaptureTime
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //StartTimeCurrent
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //Period
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            //NumberOfPeriods
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             "Current Average Value",
                             "Last Average Value",
                             "Scaler and Unit",
                             "Status",
                             "Capture Time",
                             "Start Time Current",
                             "Period",
                             "Number Of Periods"
                            };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Reset", "Next period" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 9;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 2;
        }

        /// <inheritdoc />
        public override DataType GetUIDataType(int index)
        {
            if (index == 6 || index == 7)
            {
                return DataType.DateTime;
            }
            return base.GetUIDataType(index);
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
                    if (dt == DataType.None && CurrentAverageValue != null)
                    {
                        dt = GXCommon.GetDLMSDataType(CurrentAverageValue.GetType());
                    }
                    break;
                case 3:
                    dt = base.GetDataType(index);
                    if (dt == DataType.None && LastAverageValue != null)
                    {
                        dt = GXCommon.GetDLMSDataType(LastAverageValue.GetType());
                    }
                    break;
                case 4:
                    dt = DataType.Array;
                    break;
                case 5:
                    dt = base.GetDataType(index);
                    if (dt == DataType.None && Status != null)
                    {
                        dt = GXCommon.GetDLMSDataType(Status.GetType());
                    }
                    break;
                case 6:
                    dt = DataType.OctetString;
                    break;
                case 7:
                    dt = DataType.OctetString;
                    break;
                case 8:
                    dt = DataType.UInt32;
                    break;
                case 9:
                    dt = DataType.UInt16;
                    break;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
            return dt;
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
                if (!settings.IsServer && Scaler != 1 && CurrentAverageValue != null)
                {
                    Type type = CurrentAverageValue.GetType();                    
                    object tmp;
                    tmp = Convert.ToDouble(CurrentAverageValue) / Scaler;
                    if (type != null)
                    {
                        tmp = Convert.ChangeType(tmp, type);
                    }
                    return tmp;
                }
                return CurrentAverageValue;
            }
            if (e.Index == 3)
            {
                //If client set new value.
                if (!settings.IsServer && Scaler != 1 && LastAverageValue != null)
                {
                    DataType dt = base.GetDataType(3);
                    if (dt == DataType.None && LastAverageValue != null)
                    {
                        dt = GXCommon.GetDLMSDataType(LastAverageValue.GetType());
                    }
                    object tmp;
                    tmp = Convert.ToDouble(LastAverageValue) / Scaler;
                    if (dt != DataType.None)
                    {
                        tmp = Convert.ChangeType(tmp, GXCommon.GetDataType(dt));
                    }
                    return tmp;
                }
                return LastAverageValue;
            }
            if (e.Index == 4)
            {
                e.ByteArray = true;
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8(2);
                GXCommon.SetData(settings, data, DataType.Int8, scaler);
                GXCommon.SetData(settings, data, DataType.Enum, Unit);
                return data.Array();
            }
            if (e.Index == 5)
            {
                return Status;
            }
            if (e.Index == 6)
            {
                return CaptureTime;
            }
            if (e.Index == 7)
            {
                return StartTimeCurrent;
            }
            if (e.Index == 8)
            {
                return Period;
            }
            if (e.Index == 9)
            {
                return NumberOfPeriods;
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
                    try
                    {
                        if (settings.IsServer)
                        {
                            CurrentAverageValue = e.Value;
                        }
                        else
                        {
                            CurrentAverageValue = Convert.ToDouble(e.Value) * Scaler;
                        }
                    }
                    catch (Exception)
                    {
                        //Sometimes scaler is set for wrong Object type.
                        CurrentAverageValue = e.Value;
                    }
                }
                else
                {
                    CurrentAverageValue = e.Value;
                }
            }
            else if (e.Index == 3)
            {
                if (Scaler != 1 && e.Value != null && !e.User)
                {
                    try
                    {
                        SetDataType(e.Index, GXCommon.GetDLMSDataType(e.Value.GetType()));
                        if (settings.IsServer)
                        {
                            LastAverageValue = e.Value;
                        }
                        else
                        {
                            LastAverageValue = Convert.ToDouble(e.Value) * Scaler;
                        }
                    }
                    catch (Exception)
                    {
                        //Sometimes scaler is set for wrong Object type.
                        LastAverageValue = e.Value;
                    }
                }
                else
                {
                    LastAverageValue = e.Value;
                }
            }
            else if (e.Index == 4)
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
            else if (e.Index == 5)
            {
                Status = Convert.ToInt32(e.Value);
            }
            else if (e.Index == 6)
            {
                if (e.Value == null)
                {
                    CaptureTime = new GXDateTime(DateTime.MinValue);
                }
                else
                {
                    if (e.Value is byte[])
                    {
                        e.Value = GXDLMSClient.ChangeType((byte[])e.Value, DataType.DateTime, settings.UseUtc2NormalTime);
                    }
                    else if (e.Value is string)
                    {
                        e.Value = new GXDateTime((string)e.Value);
                    }
                    CaptureTime = (GXDateTime)e.Value;
                }
            }
            else if (e.Index == 7)
            {
                if (e.Value == null)
                {
                    StartTimeCurrent = new GXDateTime(DateTime.MinValue);
                }
                else
                {
                    if (e.Value is byte[])
                    {
                        e.Value = GXDLMSClient.ChangeType((byte[])e.Value, DataType.DateTime, settings.UseUtc2NormalTime);
                    }
                    else if (e.Value is string)
                    {
                        e.Value = new GXDateTime((string)e.Value);
                    }
                    StartTimeCurrent = (GXDateTime)e.Value;
                }
            }
            else if (e.Index == 8)
            {
                Period = Convert.ToUInt32(e.Value);
            }
            else if (e.Index == 9)
            {
                NumberOfPeriods = Convert.ToUInt16(e.Value);
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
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

        /// <summary>
        /// Builds the request to invoke the next period action.
        /// <para>Closes the current measuring period.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] NextPeriod(GXDLMSClient client)
        {
            return client.Method(this, 2, (sbyte)0);
        }

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            // Resets the value to the default value.
            // The default value is an instance specific constant.
            if (e.Index == 1)
            {
                CurrentAverageValue = LastAverageValue = null;
                CaptureTime = StartTimeCurrent = new GXDateTime(DateTime.Now);
            }
            else if (e.Index == 2)
            {
                LastAverageValue = CurrentAverageValue;
                CurrentAverageValue = null;
                CaptureTime = StartTimeCurrent = new GXDateTime(DateTime.Now);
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
            CurrentAverageValue = reader.ReadElementContentAsObject("CurrentAverageValue", null, this, 2);
            LastAverageValue = reader.ReadElementContentAsObject("LastAverageValue", null, this, 3);
            Scaler = reader.ReadElementContentAsDouble("Scaler", 1);
            Unit = (Unit)reader.ReadElementContentAsInt("Unit");
            Status = reader.ReadElementContentAsObject("Status", null, this, 5);
            string str = reader.ReadElementContentAsString("CaptureTime");
            if (str == null)
            {
                CaptureTime = null;
            }
            else
            {
                CaptureTime = new GXDateTime(str, CultureInfo.InvariantCulture);
            }
            str = reader.ReadElementContentAsString("StartTimeCurrent");
            if (str == null)
            {
                StartTimeCurrent = null;
            }
            else
            {
                StartTimeCurrent = new GXDateTime(str, CultureInfo.InvariantCulture);
            }
            Period = (UInt32)reader.ReadElementContentAsInt("Period");
            NumberOfPeriods = (UInt16)reader.ReadElementContentAsInt("NumberOfPeriods");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementObject("CurrentAverageValue", CurrentAverageValue, GetDataType(2), GetUIDataType(2));
            writer.WriteElementObject("LastAverageValue", LastAverageValue);
            writer.WriteElementString("Scaler", Scaler, 1);
            writer.WriteElementString("Unit", (int)Unit);
            writer.WriteElementObject("Status", Status);
            writer.WriteElementString("CaptureTime", CaptureTime);
            writer.WriteElementString("StartTimeCurrent", StartTimeCurrent);
            writer.WriteElementString("Period", Period);
            writer.WriteElementString("NumberOfPeriods", NumberOfPeriods);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
