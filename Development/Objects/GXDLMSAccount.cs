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

using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Serialization;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>An account brings together the credit balances, charges and payment settings used to manage a supply contract. It provides an overall view of the money available and the debts linked to that account.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to inspect a prepaid electricity account and see how its credits, top-ups and standing charges are coordinated.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount" />.</para>
    /// <para>COSEM interface class 111.</para>
    /// </remarks>
    public class GXDLMSAccount : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAccount" /> class.
        /// </summary>
        public GXDLMSAccount()
        : this("0.0.19.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAccount" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSAccount(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAccount" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSAccount(string ln, ushort sn)
        : base(ObjectType.Account, ln, sn)
        {
            PaymentMode = PaymentMode.Credit;
            AccountStatus = AccountStatus.NewInactiveAccount;
            CreditReferences = new List<string>();
            ChargeReferences = new List<string>();
            CreditChargeConfigurations = new List<GXCreditChargeConfiguration>();
            TokenGatewayConfigurations = new List<GXTokenGatewayConfiguration>();
            Currency = new GXCurrency();
        }

        /// <summary>
        /// Selects the payment mode. It is encoded together with <see cref="AccountStatus" /> in the payment mode attribute.
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 2 (Payment mode).</para>
        /// </remarks>
        [XmlIgnore()]
        public PaymentMode PaymentMode
        {
            get;
            set;
        }

        /// <summary>
        /// Reports the account state, such as active or closed. It is encoded together with <see cref="PaymentMode" /> in the payment mode attribute.
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 2 (Payment mode).</para>
        /// </remarks>
        [XmlIgnore()]
        public AccountStatus AccountStatus
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Gives the index in Credit references of the credit currently being used.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 3 (Current credit in use).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte CurrentCreditInUse

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports flags describing the current credit situation, including conditions that affect whether supply can continue.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 4 (Current credit status).</para>
        /// </remarks>
        [XmlIgnore()]
        public AccountCreditStatus CurrentCreditStatus
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the combined credit currently available to the account.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 5 (Available credit).</para>
        /// </remarks>
        [XmlIgnore()]
        public int AvailableCredit
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the credit needed to clear negative balances and restore repayable credit, including the clearance threshold. This amount is represented as a negative value.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 6 (Amount to clear).</para>
        /// </remarks>
        [XmlIgnore()]
        public int AmountToClear
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the available credit level needed after clearing negative balances before repayable credits become enabled again.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 7 (Clearance threshold).</para>
        /// </remarks>
        [XmlIgnore()]
        public int ClearanceThreshold
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the sum still to collect from this account's fixed-total charges. Continuous charges are excluded.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 8 (Aggregated debt).</para>
        /// </remarks>
        [XmlIgnore()]
        public int AggregatedDebt
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the logical names of the Credit objects belonging to this account.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 9 (Credit references).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<string> CreditReferences
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the logical names of the Charge objects belonging to this account.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 10 (Charge references).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<string> ChargeReferences
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Links credits to charges and specifies the conditions under which charges may be collected from each credit.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 11 (Credit charge configurations).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXCreditChargeConfiguration> CreditChargeConfigurations
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines how incoming token credit is allocated among the referenced credits.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 12 (Token gateway configurations).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXTokenGatewayConfiguration> TokenGatewayConfigurations
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Records or schedules when the account becomes active.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 13 (Account activation time).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime AccountActivationTime
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Records or schedules when the account closes.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 14 (Account closure time).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime AccountClosureTime
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the currency name, monetary scale and currency unit used for account amounts.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 15 (Currency).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXCurrency Currency
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the warning level associated with the credit currently in use.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 16 (Low credit threshold).</para>
        /// </remarks>
        [XmlIgnore()]
        public int LowCreditThreshold
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the availability threshold for the next credit that may become usable.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 17 (Next credit available threshold).</para>
        /// </remarks>
        [XmlIgnore()]
        public int NextCreditAvailableThreshold
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits the total amount that payment-event charges can collect from top-ups during the provision period.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 18 (Max provision).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 MaxProvision
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the period, in seconds, over which the maximum provision limit applies.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAccount
        /// <para>COSEM attribute 19 (Max provision period).</para>
        /// </remarks>
        [XmlIgnore()]
        public int MaxProvisionPeriod
        {
            get;
            set;
        }


        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, new object[]{PaymentMode, AccountStatus }, CurrentCreditInUse,
       CurrentCreditStatus, AvailableCredit, AmountToClear, ClearanceThreshold,
        AggregatedDebt, CreditReferences, ChargeReferences, CreditChargeConfigurations,
TokenGatewayConfigurations, AccountActivationTime, AccountClosureTime, Currency,
LowCreditThreshold, NextCreditAvailableThreshold, MaxProvision, MaxProvisionPeriod };
        }

        /// <summary>
        /// Activate account.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Activate(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0);
        }

        /// <summary>
        /// Close account.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Close(GXDLMSClient client)
        {
            return client.Method(this, 2, (sbyte)0);
        }

        /// <summary>
        /// Reset account.
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 3, (sbyte)0);
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                AccountStatus = AccountStatus.AccountActive;
                AccountActivationTime = DateTime.Now;
            }
            else if (e.Index == 2)
            {
                AccountStatus = AccountStatus.AccountClosed;
                AccountClosureTime = DateTime.Now;
            }
            else if (e.Index == 3)
            {
                //Meter must handle this.
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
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
            //PaymentMode, AccountStatus
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //CurrentCreditInUse
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //CurrentCreditStatus
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //AvailableCredit
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //AmountToClear
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //ClearanceThreshold
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //AggregatedDebt
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            //CreditReferences
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //ChargeReferences
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            //CreditChargeConfigurations
            if (all || CanRead(11))
            {
                attributes.Add(11);
            }
            //TokenGatewayConfigurations
            if (all || CanRead(12))
            {
                attributes.Add(12);
            }
            //AccountActivationTime
            if (all || CanRead(13))
            {
                attributes.Add(13);
            }
            //AccountClosureTime
            if (all || CanRead(14))
            {
                attributes.Add(14);
            }
            //Currency
            if (all || CanRead(15))
            {
                attributes.Add(15);
            }
            //LowCreditThreshold
            if (all || CanRead(16))
            {
                attributes.Add(16);
            }
            //NextCreditAvailableThreshold
            if (all || CanRead(17))
            {
                attributes.Add(17);
            }
            //MaxProvision
            if (all || CanRead(18))
            {
                attributes.Add(18);
            }
            //MaxProvisionPeriod
            if (all || CanRead(19))
            {
                attributes.Add(19);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        public override DataType GetUIDataType(int index)
        {
            //AccountActivationTime or AccountClosureTime
            if (index == 13 || index == 14)
            {
                return DataType.DateTime;
            }
            return base.GetUIDataType(index);
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(),
                "Payment mode",
                "Current credit in use",
                "Current credit status",
                "Available credit",
                "Amount to clear",
                "Clearance threshold",
                "Aggregated debt",
                "Credit references",
                "Charge references",
                "Credit charge configurations",
                "Token gateway configurations",
                "Account activation time",
                "Account closure time",
                "Currency",
                "Low credit threshold",
                "Next credit available threshold",
                "Max provision",
                "Max provision period"};
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Activate account", "Close account", "Reset account" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }


        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 19;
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
                    return DataType.Structure;
                case 3:
                    return DataType.UInt8;
                case 4:
                    return DataType.BitString;
                case 5:
                    return DataType.Int32;
                case 6:
                    return DataType.Int32;
                case 7:
                    return DataType.Int32;
                case 8:
                    return DataType.Int32;
                case 9:
                    return DataType.Array;
                case 10:
                    return DataType.Array;
                case 11:
                    return DataType.Array;
                case 12:
                    return DataType.Array;
                case 13:
                    return DataType.OctetString;
                case 14:
                    return DataType.OctetString;
                case 15:
                    return DataType.Structure;
                case 16:
                    return DataType.Int32;
                case 17:
                    return DataType.Int32;
                case 18:
                    return DataType.UInt16;
                case 19:
                    return DataType.Int32;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            GXByteBuffer bb;
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    bb = new GXByteBuffer();
                    bb.SetUInt8(DataType.Structure);
                    bb.SetUInt8(2);
                    bb.SetUInt8(DataType.Enum);
                    bb.SetUInt8(PaymentMode);
                    bb.SetUInt8(DataType.Enum);
                    bb.SetUInt8(AccountStatus);
                    return bb.Array();
                case 3:
                    return CurrentCreditInUse;
                case 4:
                    return new GXBitString((UInt32)CurrentCreditStatus, 8);
                case 5:
                    return AvailableCredit;
                case 6:
                    return AmountToClear;
                case 7:
                    return ClearanceThreshold;
                case 8:
                    return AggregatedDebt;
                case 9:
                    bb = new GXByteBuffer();
                    bb.SetUInt8(DataType.Array);
                    if (CreditReferences == null)
                    {
                        bb.SetUInt8(0);
                    }
                    else
                    {
                        GXCommon.SetObjectCount(CreditReferences.Count, bb);
                        foreach (string it in CreditReferences)
                        {
                            bb.SetUInt8(DataType.OctetString);
                            bb.SetUInt8(6);
                            bb.Set(GXCommon.LogicalNameToBytes(it));
                        }
                    }
                    return bb.Array();
                case 10:
                    bb = new GXByteBuffer();
                    bb.SetUInt8(DataType.Array);
                    if (ChargeReferences == null)
                    {
                        bb.SetUInt8(0);
                    }
                    else
                    {
                        GXCommon.SetObjectCount(ChargeReferences.Count, bb);
                        foreach (string it in ChargeReferences)
                        {
                            bb.SetUInt8(DataType.OctetString);
                            bb.SetUInt8(6);
                            bb.Set(GXCommon.LogicalNameToBytes(it));
                        }
                    }
                    return bb.Array();
                case 11:
                    bb = new GXByteBuffer();
                    bb.SetUInt8(DataType.Array);
                    if (CreditChargeConfigurations == null)
                    {
                        bb.SetUInt8(0);
                    }
                    else
                    {
                        GXCommon.SetObjectCount(CreditChargeConfigurations.Count, bb);
                        foreach (GXCreditChargeConfiguration it in CreditChargeConfigurations)
                        {
                            bb.SetUInt8(DataType.Structure);
                            bb.SetUInt8(3);
                            bb.SetUInt8(DataType.OctetString);
                            bb.SetUInt8(6);
                            bb.Set(GXCommon.LogicalNameToBytes(it.CreditReference));
                            bb.SetUInt8(DataType.OctetString);
                            bb.SetUInt8(6);
                            bb.Set(GXCommon.LogicalNameToBytes(it.ChargeReference));
                            GXCommon.SetData(null, bb, DataType.BitString,
                                new GXBitString((UInt32)it.CollectionConfiguration, 3));
                        }
                    }
                    return bb.Array();
                case 12:
                    bb = new GXByteBuffer();
                    bb.SetUInt8(DataType.Array);
                    if (TokenGatewayConfigurations == null)
                    {
                        bb.SetUInt8(0);
                    }
                    else
                    {
                        GXCommon.SetObjectCount(TokenGatewayConfigurations.Count, bb);
                        foreach (GXTokenGatewayConfiguration it in TokenGatewayConfigurations)
                        {
                            bb.SetUInt8(DataType.Structure);
                            bb.SetUInt8(2);
                            bb.SetUInt8(DataType.OctetString);
                            bb.SetUInt8(6);
                            bb.Set(GXCommon.LogicalNameToBytes(it.CreditReference));
                            bb.SetUInt8(DataType.UInt8);
                            bb.SetUInt8(it.TokenProportion);
                        }
                    }
                    return bb.Array();
                case 13:
                    return AccountActivationTime;
                case 14:
                    return AccountClosureTime;
                case 15:
                    bb = new GXByteBuffer();
                    bb.SetUInt8(DataType.Structure);
                    bb.SetUInt8(3);
                    GXCommon.SetData(settings, bb, DataType.StringUTF8, Currency.Name);
                    GXCommon.SetData(settings, bb, DataType.Int8, Currency.Scale);
                    GXCommon.SetData(settings, bb, DataType.Enum, Currency.Unit);
                    return bb.Array();
                case 16:
                    return LowCreditThreshold;
                case 17:
                    return NextCreditAvailableThreshold;
                case 18:
                    return MaxProvision;
                case 19:
                    return MaxProvisionPeriod;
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
                    if (e.Value != null)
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
                        PaymentMode = (PaymentMode)Convert.ToByte(arr[0]);
                        AccountStatus = (AccountStatus)Convert.ToByte(arr[1]);
                    }
                    else
                    {
                        AccountStatus = AccountStatus.NewInactiveAccount;
                        PaymentMode = PaymentMode.Credit;
                    }
                    break;
                case 3:
                    CurrentCreditInUse = (byte)e.Value;
                    break;
                case 4:
                    CurrentCreditStatus = (AccountCreditStatus)Convert.ToByte(e.Value);
                    break;
                case 5:
                    AvailableCredit = (int)e.Value;
                    break;
                case 6:
                    AmountToClear = (int)e.Value;
                    break;
                case 7:
                    ClearanceThreshold = (int)e.Value;
                    break;
                case 8:
                    AggregatedDebt = (int)e.Value;
                    break;
                case 9:
                    CreditReferences.Clear();
                    if (e.Value != null)
                    {
                        foreach (object it in (IEnumerable<object>)e.Value)
                        {
                            CreditReferences.Add(GXCommon.ToLogicalName(it));
                        }
                    }
                    break;
                case 10:
                    ChargeReferences.Clear();
                    if (e.Value != null)
                    {
                        foreach (object it in (IEnumerable<object>)e.Value)
                        {
                            ChargeReferences.Add(GXCommon.ToLogicalName(it));
                        }
                    }
                    break;
                case 11:
                    CreditChargeConfigurations.Clear();
                    if (e.Value != null)
                    {
                        foreach (object tmp in (IEnumerable<object>)e.Value)
                        {
                            List<object> it;
                            if (tmp is List<object>)
                            {
                                it = (List<object>)tmp;
                            }
                            else
                            {
                                it = new List<object>((object[])tmp);
                            }
                            GXCreditChargeConfiguration item = new GXCreditChargeConfiguration();
                            item.CreditReference = GXCommon.ToLogicalName(it[0]);
                            item.ChargeReference = GXCommon.ToLogicalName(it[1]);
                            item.CollectionConfiguration = (CreditCollectionConfiguration)Convert.ToByte(it[2]);
                            CreditChargeConfigurations.Add(item);
                        }
                    }
                    break;
                case 12:
                    TokenGatewayConfigurations.Clear();
                    if (e.Value != null)
                    {
                        foreach (object tmp in (IEnumerable<object>)e.Value)
                        {
                            List<object> it;
                            if (tmp is List<object>)
                            {
                                it = (List<object>)tmp;
                            }
                            else
                            {
                                it = new List<object>((object[])tmp);
                            }
                            GXTokenGatewayConfiguration item = new GXTokenGatewayConfiguration();
                            item.CreditReference = GXCommon.ToLogicalName(it[0]);
                            item.TokenProportion = (byte)it[1];
                            TokenGatewayConfigurations.Add(item);
                        }
                    }
                    break;
                case 13:
                    if (e.Value == null)
                    {
                        AccountActivationTime = new GXDateTime(DateTime.MinValue);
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
                            AccountActivationTime = (GXDateTime)e.Value;
                        }
                    }
                    break;
                case 14:
                    if (e.Value == null)
                    {
                        AccountClosureTime = new GXDateTime(DateTime.MinValue);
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
                            AccountClosureTime = (GXDateTime)e.Value;
                        }
                    }
                    break;
                case 15:
                    if (e.Value != null)
                    {
                        List<object> tmp;
                        if (e.Value is List<object>)
                        {
                            tmp = (List<object>)e.Value;
                        }
                        else
                        {
                            tmp = new List<object>((object[])e.Value);
                        }
                        //The currency name should be utf8-string, but some meters send it as an octet-string.
                        if (tmp[0] is byte[] ba)
                        {
                            Currency.Name = ASCIIEncoding.ASCII.GetString(ba);
                        }
                        else
                        {
                            Currency.Name = (string)tmp[0];
                        }
                        Currency.Scale = (sbyte)tmp[1];
                        Currency.Unit = (Currency)Convert.ToByte(tmp[2]);
                    }
                    else
                    {
                        Currency.Name = null;
                        Currency.Scale = 0;
                        Currency.Unit = 0;
                    }
                    break;
                case 16:
                    LowCreditThreshold = (int)e.Value;
                    break;
                case 17:
                    NextCreditAvailableThreshold = (int)e.Value;
                    break;
                case 18:
                    MaxProvision = (UInt16)e.Value;
                    break;
                case 19:
                    MaxProvisionPeriod = (int)e.Value;
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>
        /// Reads referenced object logical names from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <param name="name">The enclosing XML element name.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        private static void LoadReferences(GXXmlReader reader, string name, List<string> list)
        {
            list.Clear();
            if (reader.IsStartElement(name, true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    list.Add(reader.ReadElementContentAsString("Name"));
                }
                reader.ReadEndElement(name);
            }
        }

        /// <summary>
        /// Reads credit-to-charge allocation configurations from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        private static void LoadCreditChargeConfigurations(GXXmlReader reader, List<GXCreditChargeConfiguration> list)
        {
            list.Clear();
            if (reader.IsStartElement("CreditChargeConfigurations", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXCreditChargeConfiguration it = new GXCreditChargeConfiguration();
                    it.CreditReference = reader.ReadElementContentAsString("Credit");
                    it.ChargeReference = reader.ReadElementContentAsString("Charge");
                    it.CollectionConfiguration = (CreditCollectionConfiguration)reader.ReadElementContentAsInt("Configuration");
                    list.Add(it);
                }
                reader.ReadEndElement("CreditChargeConfigurations");
            }
        }
        /// <summary>
        /// Reads token-to-credit allocation configurations from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        private static void LoadTokenGatewayConfigurations(GXXmlReader reader, List<GXTokenGatewayConfiguration> list)
        {
            list.Clear();
            if (reader.IsStartElement("TokenGatewayConfigurations", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXTokenGatewayConfiguration it = new GXTokenGatewayConfiguration();
                    it.CreditReference = reader.ReadElementContentAsString("Credit");
                    it.TokenProportion = (byte)reader.ReadElementContentAsInt("Token");
                    list.Add(it);
                }
                reader.ReadEndElement("TokenGatewayConfigurations");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            PaymentMode = (PaymentMode)reader.ReadElementContentAsInt("PaymentMode");
            AccountStatus = (AccountStatus)reader.ReadElementContentAsInt("AccountStatus");
            CurrentCreditInUse = (byte)reader.ReadElementContentAsInt("CurrentCreditInUse");
            CurrentCreditStatus = (AccountCreditStatus)reader.ReadElementContentAsInt("CurrentCreditStatus");
            AvailableCredit = reader.ReadElementContentAsInt("AvailableCredit");
            AmountToClear = reader.ReadElementContentAsInt("AmountToClear");
            ClearanceThreshold = reader.ReadElementContentAsInt("ClearanceThreshold");
            AggregatedDebt = reader.ReadElementContentAsInt("AggregatedDebt");
            LoadReferences(reader, "CreditReferences", CreditReferences);
            LoadReferences(reader, "ChargeReferences", ChargeReferences);
            LoadCreditChargeConfigurations(reader, CreditChargeConfigurations);
            LoadTokenGatewayConfigurations(reader, TokenGatewayConfigurations);
            AccountActivationTime = reader.ReadElementContentAsDateTime("AccountActivationTime");
            AccountClosureTime = reader.ReadElementContentAsDateTime("AccountClosureTime");
            Currency.Name = reader.ReadElementContentAsString("CurrencyName");
            Currency.Scale = (sbyte)reader.ReadElementContentAsInt("CurrencyScale");
            Currency.Unit = (Currency)reader.ReadElementContentAsInt("CurrencyUnit");
            LowCreditThreshold = reader.ReadElementContentAsInt("LowCreditThreshold");
            NextCreditAvailableThreshold = reader.ReadElementContentAsInt("NextCreditAvailableThreshold");
            MaxProvision = (UInt16)reader.ReadElementContentAsInt("MaxProvision");
            MaxProvisionPeriod = reader.ReadElementContentAsInt("MaxProvisionPeriod");
        }

        /// <summary>
        /// Writes referenced object logical names to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        /// <param name="name">The enclosing XML element name.</param>
        private void SaveReferences(GXXmlWriter writer, List<string> list, string name)
        {
            writer.WriteStartElement(name);
            if (list != null)
            {
                foreach (string it in list)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Name", it);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
        }

        /// <summary>
        /// Writes credit-to-charge allocation configurations to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        private void SaveCreditChargeConfigurations(GXXmlWriter writer, List<GXCreditChargeConfiguration> list)
        {
            writer.WriteStartElement("CreditChargeConfigurations");
            if (list != null)
            {
                foreach (GXCreditChargeConfiguration it in list)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Credit", it.CreditReference);
                    writer.WriteElementString("Charge", it.ChargeReference);
                    writer.WriteElementString("Configuration", (int)it.CollectionConfiguration);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
        }

        /// <summary>
        /// Writes token-to-credit allocation configurations to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        private void SaveTokenGatewayConfigurations(GXXmlWriter writer, List<GXTokenGatewayConfiguration> list)
        {
            if (list != null)
            {
                writer.WriteStartElement("TokenGatewayConfigurations");
                foreach (GXTokenGatewayConfiguration it in list)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Credit", it.CreditReference);
                    writer.WriteElementString("Token", it.TokenProportion);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
        }
        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("PaymentMode", (int)PaymentMode);
            writer.WriteElementString("AccountStatus", (int)AccountStatus);
            writer.WriteElementString("CurrentCreditInUse", CurrentCreditInUse);
            writer.WriteElementString("CurrentCreditStatus", (byte)CurrentCreditStatus);
            writer.WriteElementString("AvailableCredit", AvailableCredit);
            writer.WriteElementString("AmountToClear", AmountToClear);
            writer.WriteElementString("ClearanceThreshold", ClearanceThreshold);
            writer.WriteElementString("AggregatedDebt", AggregatedDebt);
            SaveReferences(writer, CreditReferences, "CreditReferences");
            SaveReferences(writer, ChargeReferences, "ChargeReferences");
            SaveCreditChargeConfigurations(writer, CreditChargeConfigurations);
            SaveTokenGatewayConfigurations(writer, TokenGatewayConfigurations);
            writer.WriteElementString("AccountActivationTime", AccountActivationTime);
            writer.WriteElementString("AccountClosureTime", AccountClosureTime);
            writer.WriteElementString("CurrencyName", Currency.Name);
            writer.WriteElementString("CurrencyScale", Currency.Scale);
            writer.WriteElementString("CurrencyUnit", (int)Currency.Unit);
            writer.WriteElementString("LowCreditThreshold", LowCreditThreshold);
            writer.WriteElementString("NextCreditAvailableThreshold", NextCreditAvailableThreshold);
            writer.WriteElementString("MaxProvision", MaxProvision);
            writer.WriteElementString("MaxProvisionPeriod", MaxProvisionPeriod);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
