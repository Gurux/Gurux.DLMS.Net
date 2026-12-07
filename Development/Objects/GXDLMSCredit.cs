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
    /// <para>A credit object represents one source of spendable credit, such as purchased credit, emergency credit or an allowance. Its settings control when that credit can be selected and used.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to inspect the remaining emergency credit and the conditions under which it becomes available.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCredit" />.</para>
    /// <para>COSEM interface class 112.</para>
    /// </remarks>
    public class GXDLMSCredit : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCredit" /> class.
        /// </summary>
        public GXDLMSCredit()
        : this("0.0.19.10.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCredit" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSCredit(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCredit" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSCredit(string ln, ushort sn)
        : base(ObjectType.Credit, ln, sn)
        {
            CreditConfiguration = CreditConfiguration.None;
        }

        /// <summary>
        /// <para>Shows the present credit balance.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCredit
        /// <para>COSEM attribute 2 (Current credit amount).</para>
        /// </remarks>
        [XmlIgnore()]
        public int CurrentCreditAmount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the kind of credit, such as token credit or emergency credit.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCredit
        /// <para>COSEM attribute 3 (Type).</para>
        /// </remarks>
        [XmlIgnore()]
        public CreditType Type
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the order in which this credit is considered relative to other credits.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCredit
        /// <para>COSEM attribute 4 (Priority).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte Priority
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the balance at which a low-credit warning is raised.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCredit
        /// <para>COSEM attribute 5 (Warning threshold).</para>
        /// </remarks>
        [XmlIgnore()]
        public int WarningThreshold
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the lower limit to which this credit may be consumed.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCredit
        /// <para>COSEM attribute 6 (Limit).</para>
        /// </remarks>
        [XmlIgnore()]
        public int Limit
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Controls credit behavior, including whether confirmation or other selection conditions apply.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCredit
        /// <para>COSEM attribute 7 (Credit configuration).</para>
        /// </remarks>
        [XmlIgnore()]
        public CreditConfiguration CreditConfiguration
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the current credit state, such as available, selected or exhausted.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCredit
        /// <para>COSEM attribute 8 (Status).</para>
        /// </remarks>
        [XmlIgnore()]
        public CreditStatus Status
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the amount used when this credit is preset or restored under its configured rules.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCredit
        /// <para>COSEM attribute 9 (Preset credit amount).</para>
        /// </remarks>
        [XmlIgnore()]
        public int PresetCreditAmount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the level used to determine whether this credit can become available.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCredit
        /// <para>COSEM attribute 10 (Credit available threshold).</para>
        /// </remarks>
        [XmlIgnore()]
        public int CreditAvailableThreshold
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines when time-based or consumption-based credit is automatically reset to the preset amount. Wildcard date and time fields allow a repeating reset; an entirely unspecified time disables this reset.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCredit
        /// <para>COSEM attribute 11 (Period).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime Period
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, CurrentCreditAmount, Type, 
                Priority, WarningThreshold, Limit, 
                CreditConfiguration, Status, PresetCreditAmount, CreditAvailableThreshold, Period };
        }

        /// <summary>
        /// Builds the request to invoke the update amount action.
        /// <para>Adds the signed adjustment to the current credit amount.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="value">The signed amount to add to the current credit amount, using the account's monetary scale.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>

        public byte[][] UpdateAmount(GXDLMSClient client, Int32 value)
        {
            return client.Method(this, 1, value, DataType.Int32);
        }

        /// <summary>
        /// Builds the request to invoke the set amount to value action.
        /// <para>Sets the current credit amount to the specified value.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="value">The new current credit amount, using the account's monetary scale.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>

        public byte[][] SetAmountToValue(GXDLMSClient client, Int32 value)
        {
            return client.Method(this, 2, value, DataType.Int32);
        }

        /// <summary>
        /// Builds the request to invoke the invoke credit action.
        /// <para>Requests the specified credit status transition.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="value">The requested credit status.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>

        public byte[][] InvokeCredit(GXDLMSClient client, CreditStatus value)
        {
            return client.Method(this, 3, (byte) value, DataType.UInt8);
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    CurrentCreditAmount += Convert.ToInt32(e.Parameters);
                    break;
                case 2:
                    CurrentCreditAmount = Convert.ToInt32(e.Parameters);
                    break;
                case 3:
                    if ((CreditConfiguration & CreditConfiguration.Confirmation) != 0 &&  Status == CreditStatus.Selectable)
                    {
                        Status = CreditStatus.Invoked;
                    }
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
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
            //CurrentCreditAmount
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //Type
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //Priority
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //WarningThreshold
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //Limit
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //creditConfiguration
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //Status
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            //PresetCreditAmount
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //CreditAvailableThreshold
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            //Period
            if (all || CanRead(11))
            {
                attributes.Add(11);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        public override DataType GetUIDataType(int index)
        {
            //Period
            if (index == 11)
            {
                return DataType.DateTime;
            }
            return base.GetUIDataType(index);
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "CurrentCreditAmount", "Type",
                "Priority", "WarningThreshold", "Limit", "CreditConfiguration", "Status",
                "PresetCreditAmount", "CreditAvailableThreshold", "Period"
            };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Update amount", "Set amount to value", "Invoke credit" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 11;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 3;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            switch (index)
            {
                case 1:
                    return DataType.OctetString;
                case 2:
                    return DataType.Int32;
                case 3:
                    return DataType.Enum;
                case 4:
                    return DataType.UInt8;
                case 5:
                    return DataType.Int32;
                case 6:
                    return DataType.Int32;
                case 7:
                    return DataType.BitString;
                case 8:
                    return DataType.Enum;
                case 9:
                    return DataType.Int32;
                case 10:
                    return DataType.Int32;
                case 11:
                    return DataType.OctetString;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    return CurrentCreditAmount;
                case 3:
                    return Type;
                case 4:
                    return Priority;
                case 5:
                    return WarningThreshold;
                case 6:
                    return Limit;
                case 7:
                    return new GXBitString((byte) CreditConfiguration, 5);
                case 8:
                    return Status;
                case 9:
                    return PresetCreditAmount;
                case 10:
                    return CreditAvailableThreshold;
                case 11:
                    return Period;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return null;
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
                    CurrentCreditAmount = (int)e.Value;
                    break;
                case 3:
                    Type = (CreditType)Convert.ToByte(e.Value);
                    break;
                case 4:
                    Priority = (byte)e.Value;
                    break;
                case 5:
                    WarningThreshold = (int)e.Value;
                    break;
                case 6:
                    Limit = (int)e.Value;
                    break;
                case 7:
                    CreditConfiguration = (CreditConfiguration)Convert.ToByte(e.Value);
                    break;
                case 8:
                    Status = (CreditStatus)Convert.ToByte(e.Value);
                    break;
                case 9:
                    PresetCreditAmount = (int)e.Value;
                    break;
                case 10:
                    CreditAvailableThreshold = (int)e.Value;
                    break;
                case 11:
                    if (e.Value == null)
                    {
                        Period = new GXDateTime(DateTime.MinValue);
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
                        if (e.Value is GXDateTime)
                        {
                            Period = (GXDateTime)e.Value;
                        }
                    }
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            CurrentCreditAmount = reader.ReadElementContentAsInt("CurrentCreditAmount");
            Type = (CreditType)reader.ReadElementContentAsInt("Type");
            Priority = (byte)reader.ReadElementContentAsInt("Priority");
            WarningThreshold = reader.ReadElementContentAsInt("WarningThreshold");
            Limit = reader.ReadElementContentAsInt("Limit");
            CreditConfiguration = (CreditConfiguration)reader.ReadElementContentAsInt("CreditConfiguration");
            Status = (CreditStatus)reader.ReadElementContentAsInt("Status");
            PresetCreditAmount = reader.ReadElementContentAsInt("PresetCreditAmount");
            CreditAvailableThreshold = reader.ReadElementContentAsInt("CreditAvailableThreshold");
            string str = reader.ReadElementContentAsString("Period");
            if (str != null)
            {
                Period = new GXDateTime(str, System.Globalization.CultureInfo.InvariantCulture);
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("CurrentCreditAmount", CurrentCreditAmount);
            writer.WriteElementString("Type", (byte)Type);
            writer.WriteElementString("Priority", Priority);
            writer.WriteElementString("WarningThreshold", WarningThreshold);
            writer.WriteElementString("Limit", Limit);
            writer.WriteElementString("CreditConfiguration", (byte)CreditConfiguration);
            writer.WriteElementString("Status", (byte)Status);
            writer.WriteElementString("PresetCreditAmount", PresetCreditAmount);
            writer.WriteElementString("CreditAvailableThreshold", CreditAvailableThreshold);
            writer.WriteElementString("Period", Period);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
