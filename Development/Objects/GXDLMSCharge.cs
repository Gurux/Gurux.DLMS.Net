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
using System.Text;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{         
    /// <summary>
    /// <para>A charge defines how money is collected for consumption, elapsed time or a payment event. It holds the pricing settings and tracks the amounts collected.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to configure a standing charge or to collect part of each top-up toward an outstanding balance.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge" />.</para>
    /// <para>COSEM interface class 113.</para>
    /// </remarks>
    public class GXDLMSCharge : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCharge" /> class.
        /// </summary>
        public GXDLMSCharge()
        : this("0.0.19.20.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCharge" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSCharge(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCharge" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSCharge(string ln, ushort sn)
        : base(ObjectType.Charge, ln, sn)
        {
            UnitChargeActive = new GXUnitCharge();
            UnitChargePassive = new GXUnitCharge();
        }

        /// <summary>
        /// <para>Shows the total amount collected by this charge.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// <para>COSEM attribute 2 (Total amount paid).</para>
        /// </remarks>
        [XmlIgnore()]
        public Int32 TotalAmountPaid
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects whether collection is based on consumption, time or payment events.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// <para>COSEM attribute 3 (Charge type).</para>
        /// </remarks>
        [XmlIgnore()]
        public ChargeType ChargeType
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the collection priority relative to other charges.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// <para>COSEM attribute 4 (Priority).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte Priority
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the active commodity reference, scaling and price table.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// <para>COSEM attribute 5 (Unit charge active).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXUnitCharge UnitChargeActive

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains a replacement unit charge prepared for later activation.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// <para>COSEM attribute 6 (Unit charge passive).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXUnitCharge UnitChargePassive
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets when the passive unit charge becomes active.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// <para>COSEM attribute 7 (Unit charge activation time).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime UnitChargeActivationTime
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the collection period in seconds for periodic charging.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// <para>COSEM attribute 8 (Period).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 Period
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets options such as percentage-based collection and continuous collection.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// <para>COSEM attribute 9 (Charge configuration).</para>
        /// </remarks>
        [XmlIgnore()]
        public ChargeConfiguration ChargeConfiguration
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Records when the most recent collection occurred.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// <para>COSEM attribute 10 (Last collection time).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime LastCollectionTime
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the amount taken in the most recent collection.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// <para>COSEM attribute 11 (Last collection amount).</para>
        /// </remarks>
        [XmlIgnore()]
        public Int32 LastCollectionAmount
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows how much is still to be collected when collection has a fixed total.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// <para>COSEM attribute 12 (Total amount remaining).</para>
        /// </remarks>
        [XmlIgnore()]
        public Int32 TotalAmountRemaining
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the share of a top-up collected by a percentage-based payment-event charge. Values from 0 to 10,000 represent 0 to 100 percent.</para>
        /// </summary>
        /// <remarks>
        /// Online help:<br />
        /// https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// <para>COSEM attribute 13 (Proportion).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 Proportion
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName,  TotalAmountPaid, ChargeType, Priority,
    UnitChargeActive, UnitChargePassive, UnitChargeActivationTime, Period,
    ChargeConfiguration, LastCollectionTime, LastCollectionAmount, TotalAmountRemaining, Proportion };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    if (GetActionParameter(e.Parameters, DataType.Int16, 2) is short price)
                    {
                        e.Error = UpdatePassiveUnitCharge(price);
                    }
                    else
                    {
                        e.Error = ErrorCode.UnmatchedType;
                    }
                    break;
                case 2:
                    e.Error = ActivatePassiveUnitCharge();
                    break;
                case 4:
                    if (!(GetActionParameter(e.Parameters, DataType.Int32, 4) is int adjustment))
                    {
                        e.Error = ErrorCode.UnmatchedType;
                        break;
                    }
                    long remaining = (long)TotalAmountRemaining + adjustment;
                    if (remaining < int.MinValue || remaining > int.MaxValue)
                    {
                        e.Error = ErrorCode.InconsistentClass;
                        break;
                    }
                    TotalAmountRemaining = (int)remaining;
                    e.Error = ErrorCode.Ok;
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return null;
        }

        private static object GetActionParameter(object value, DataType type, int size)
        {
            if (!(value is byte[] data) || data.Length != size + 1 || data[0] != (byte)type)
            {
                return value;
            }
            return GXCommon.GetData(null, new GXByteBuffer(data), new GXDataInfo());
        }

        private ErrorCode UpdatePassiveUnitCharge(short price)
        {
            GXUnitCharge passive = UnitChargePassive;
            if (passive == null)
            {
                return ErrorCode.InconsistentClass;
            }
            GXChargeTable[] tables = passive.ChargeTables;
            if (tables != null)
            {
                if (Array.Exists(tables, row => row == null))
                {
                    return ErrorCode.InconsistentClass;
                }
                foreach (GXChargeTable row in tables)
                {
                    row.ChargePerUnit = price;
                }
            }
            return ErrorCode.Ok;
        }

        private ErrorCode ActivatePassiveUnitCharge()
        {
            GXUnitCharge passive = UnitChargePassive;
            if (passive?.ChargePerUnitScaling == null || passive.Commodity == null)
            {
                return ErrorCode.InconsistentClass;
            }
            GXChargeTable[] source = passive.ChargeTables;
            GXChargeTable[] tables = null;
            if (source != null)
            {
                tables = new GXChargeTable[source.Length];
                for (int index = 0; index < source.Length; ++index)
                {
                    GXChargeTable row = source[index];
                    if (row == null)
                    {
                        return ErrorCode.InconsistentClass;
                    }
                    tables[index] = new GXChargeTable { Index = row.Index, ChargePerUnit = row.ChargePerUnit };
                }
            }

            UnitChargeActive = new GXUnitCharge
            {
                ChargePerUnitScaling =
                {
                    CommodityScale = passive.ChargePerUnitScaling.CommodityScale,
                    PriceScale = passive.ChargePerUnitScaling.PriceScale
                },
                Commodity =
                {
                    Target = passive.Commodity.Target,
                    Index = passive.Commodity.Index
                },
                ChargeTables = tables
            };
            return ErrorCode.Ok;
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
            //TotalAmountPaid
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //ChargeType
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //Priority
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //UnitChargeActive
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //UnitChargePassive
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //UnitChargeActivationTime
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //Period
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            //ChargeConfiguration
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //LastCollectionTime
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            //LastCollectionAmount
            if (all || CanRead(11))
            {
                attributes.Add(11);
            }
            //TotalAmountRemaining
            if (all || CanRead(12))
            {
                attributes.Add(12);
            }
            //Proportion
            if (all || CanRead(13))
            {
                attributes.Add(13);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "TotalAmountPaid", "ChargeType", "Priority",
    "UnitChargeActive", "UnitChargePassive", "UnitChargeActivationTime", "Period",
    "ChargeConfiguration", "LastCollectionTime", "LastCollectionAmount", "TotalAmountRemaining", "Proportion"};
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] {"Update unit charge", "Activate passive unit charge",
                "Collect", "Update total amount remaining", "Set total amount remaining" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }
        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 13;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 5;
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
                    return DataType.Structure;
                case 6:
                    return DataType.Structure;
                case 7:
                    return DataType.OctetString;
                case 8:
                    return DataType.UInt32;
                case 9:
                    return DataType.BitString;
                case 10:
                    return DataType.DateTime;
                case 11:
                    return DataType.Int32;
                case 12:
                    return DataType.Int32;
                case 13:
                    return DataType.UInt16;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <summary>
        /// Encodes a unit-charge definition and its tariff entries as a DLMS array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="charge">The unit-charge definition to populate or encode.</param>
        /// <returns>The DLMS-encoded array of entries.</returns>
        private static byte[] GetUnitCharge(GXDLMSSettings settings, GXUnitCharge charge)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(3);
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(2);
            GXCommon.SetData(settings, bb, DataType.Int8, charge.ChargePerUnitScaling.CommodityScale);
            GXCommon.SetData(settings, bb, DataType.Int8, charge.ChargePerUnitScaling.PriceScale);
            bb.SetUInt8(DataType.Structure);
            bb.SetUInt8(3);
            if (charge.Commodity.Target == null)
            {
                GXCommon.SetData(settings, bb, DataType.UInt16, 0);
                bb.SetUInt8(DataType.OctetString);
                bb.SetUInt8(6);
                bb.SetUInt8(0);
                bb.SetUInt8(0);
                bb.SetUInt8(0);
                bb.SetUInt8(0);
                bb.SetUInt8(0);
                bb.SetUInt8(0);
                GXCommon.SetData(settings, bb, DataType.Int8, 0);
            }
            else
            {
                GXCommon.SetData(settings, bb, DataType.UInt16, charge.Commodity.Target.ObjectType);
                GXCommon.SetData(settings, bb, DataType.OctetString, GXCommon.LogicalNameToBytes(charge.Commodity.Target.LogicalName));
                GXCommon.SetData(settings, bb, DataType.Int8, charge.Commodity.Index);
            }
            bb.SetUInt8(DataType.Array);
            if (charge.ChargeTables == null)
            {
                bb.SetUInt8(0);
            }
            else
            {
                GXCommon.SetObjectCount(charge.ChargeTables.Length, bb);
                foreach (GXChargeTable it in charge.ChargeTables)
                {
                    bb.SetUInt8(DataType.Structure);
                    bb.SetUInt8(2);
                    GXCommon.SetData(settings, bb, DataType.OctetString, ASCIIEncoding.ASCII.GetBytes(it.Index));
                    GXCommon.SetData(settings, bb, DataType.Int16, it.ChargePerUnit);
                }
            }
            return bb.Array();
        }

        /// <inheritdoc />
        public override DataType GetUIDataType(int index)
        {
            if (index == 7 || index == 10)
            {
                return DataType.DateTime;
            }
            return base.GetUIDataType(index);
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    return TotalAmountPaid;
                case 3:
                    return ChargeType;
                case 4:
                    return Priority;
                case 5:
                    return GetUnitCharge(settings, UnitChargeActive);
                case 6:
                    return GetUnitCharge(settings, UnitChargePassive);
                case 7:
                    return UnitChargeActivationTime;
                case 8:
                    return Period;
                case 9:
                    return new GXBitString((UInt32)ChargeConfiguration, 2);
                case 10:
                    return LastCollectionTime ?? new GXDateTime(DateTime.MinValue);
                case 11:
                    return LastCollectionAmount;
                case 12:
                    return TotalAmountRemaining;
                case 13:
                    return Proportion;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return null;
        }

        /// <summary>
        /// Converts decoded DLMS structures into a unit-charge definition and its tariff entries.
        /// </summary>
        /// <param name="charge">The unit-charge definition to populate or encode.</param>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        private void SetUnitCharge(GXUnitCharge charge, object value)
        {
            if (value != null)
            {
                List<object> tmp, tmp2, it;
                if (value is List<object>)
                {
                    tmp = (List<object>)value;
                }
                else
                {
                    tmp = new List<object>((object[])value);
                }
                if (tmp[0] is List<object>)
                {
                    tmp2 = (List<object>)tmp[0];
                }
                else
                {
                    tmp2 = new List<object>((object[])tmp[0]);
                }
                charge.ChargePerUnitScaling.CommodityScale = (sbyte)tmp2[0];
                charge.ChargePerUnitScaling.PriceScale = (sbyte)tmp2[1];
                if (tmp[1] is List<object>)
                {
                    tmp2 = (List<object>)tmp[1];
                }
                else
                {
                    tmp2 = new List<object>((object[])tmp[1]);
                }
                ObjectType ot = (ObjectType)Convert.ToInt32(tmp2[0]);
                string ln = GXCommon.ToLogicalName(tmp2[1]);
                if (ot != ObjectType.None)
                {
                    if (Parent != null)
                    {
                        charge.Commodity.Target = Parent.FindByLN(ot, ln);
                        //If object is not found from the association view.
                        if (charge.Commodity.Target == null)
                        {
                            charge.Commodity.Target = GXDLMSClient.CreateObject(ot);
                            charge.Commodity.Target.LogicalName = ln;
                        }
                    }
                    else
                    {
                        charge.Commodity.Target = GXDLMSClient.CreateObject(ot);
                        charge.Commodity.Target.LogicalName = ln;
                    }
                }
                else
                {
                    charge.Commodity.Target = null;
                }
                charge.Commodity.Index = (sbyte)tmp2[2];
                List<GXChargeTable> list = new List<GXChargeTable>();
                foreach (object tmp3 in (IEnumerable<object>)tmp[2])
                {
                    if (tmp3 is List<object>)
                    {
                        it = (List<object>)tmp3;
                    }
                    else
                    {
                        it = new List<object>((object[])tmp3);
                    }
                    GXChargeTable item = new GXChargeTable();
                    item.Index = ASCIIEncoding.ASCII.GetString((byte[])it[0]);
                    item.ChargePerUnit = (Int16)it[1];
                    list.Add(item);
                }
                charge.ChargeTables = list.ToArray();
            }
            else
            {
                charge.ChargePerUnitScaling.CommodityScale = 0;
                charge.ChargePerUnitScaling.PriceScale = 0;
                charge.Commodity.Target = null;
                charge.Commodity.Index = 0;
                charge.ChargeTables = new GXChargeTable[0];
            }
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
                    TotalAmountPaid = (Int32)e.Value;
                    break;
                case 3:
                    ChargeType = (ChargeType)Convert.ToByte(e.Value);
                    break;
                case 4:
                    Priority = (byte)e.Value;
                    break;
                case 5:
                    SetUnitCharge(UnitChargeActive, e.Value);
                    break;
                case 6:
                    SetUnitCharge(UnitChargePassive, e.Value);
                    break;
                case 7:
                    if (e.Value is GXDateTime)
                    {
                        UnitChargeActivationTime = (GXDateTime)e.Value;
                    }
                    else if (e.Value is byte[])
                    {
                        UnitChargeActivationTime = (GXDateTime)GXDLMSClient.ChangeType((byte[])e.Value, DataType.DateTime, settings != null && settings.UseUtc2NormalTime);
                    }
                    else if (e.Value is string)
                    {
                        UnitChargeActivationTime = new GXDateTime((string)e.Value);
                    }
                    else
                    {
                        UnitChargeActivationTime = null;
                    }
                    break;
                case 8:
                    Period = (UInt32)e.Value;
                    break;
                case 9:
                    ChargeConfiguration = (ChargeConfiguration)Convert.ToInt32(e.Value);
                    break;
                case 10:
                    if (e.Value is GXDateTime)
                    {
                        LastCollectionTime = (GXDateTime)e.Value;
                    }
                    else if (e.Value is DateTime)
                    {
                        LastCollectionTime = (DateTime)e.Value;
                    }
                    else if (e.Value is byte[])
                    {
                        LastCollectionTime = (GXDateTime)GXDLMSClient.ChangeType((byte[])e.Value, DataType.DateTime, settings != null && settings.UseUtc2NormalTime);
                    }
                    else if (e.Value is string)
                    {
                        LastCollectionTime = new GXDateTime(e.Value as string);
                    }
                    else
                    {
                        LastCollectionTime = null;
                    }
                    break;
                case 11:
                    LastCollectionAmount = (Int32)e.Value;
                    break;
                case 12:
                    TotalAmountRemaining = (Int32)e.Value;
                    break;
                case 13:
                    Proportion = (UInt16)e.Value;
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>
        /// Reads the specified unit-charge definition from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <param name="name">The enclosing XML element name.</param>
        /// <param name="charge">The unit-charge definition to populate or encode.</param>
        private static void LoadUnitChargeActive(GXXmlReader reader, string name, GXUnitCharge charge)
        {
            if (reader.IsStartElement(name, true))
            {
                charge.ChargePerUnitScaling.CommodityScale = (sbyte)reader.ReadElementContentAsInt("Scale");
                charge.ChargePerUnitScaling.PriceScale = (sbyte)reader.ReadElementContentAsInt("PriceScale");
                ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("Type");
                string ln = reader.ReadElementContentAsString("Ln");
                charge.Commodity.Target = null;
                if (ot != ObjectType.None)
                {
                    charge.Commodity.Target = reader.Objects.FindByLN(ot, ln);
                    if (charge.Commodity.Target == null)
                    {
                        charge.Commodity.Target = GXDLMSClient.CreateObject(ot);
                        charge.Commodity.Target.LogicalName = ln;
                    }
                }
                charge.Commodity.Index = reader.ReadElementContentAsInt("Index");
                List<GXChargeTable> list = new List<GXChargeTable>();
                if (reader.IsStartElement("ChargeTables", true))
                {
                    while (reader.IsStartElement("Item", true))
                    {
                        GXChargeTable it = new GXChargeTable();
                        it.Index = reader.ReadElementContentAsString("Index");
                        it.ChargePerUnit = (short)reader.ReadElementContentAsInt("ChargePerUnit");
                        list.Add(it);
                    }
                    reader.ReadEndElement("ChargeTables");
                }
                reader.ReadEndElement(name);
                charge.ChargeTables = list.ToArray();
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            TotalAmountPaid = reader.ReadElementContentAsInt("TotalAmountPaid");
            ChargeType = (ChargeType)reader.ReadElementContentAsInt("ChargeType");
            Priority = (byte)reader.ReadElementContentAsInt("Priority");
            LoadUnitChargeActive(reader, "UnitChargeActive", UnitChargeActive);
            LoadUnitChargeActive(reader, "UnitChargePassive", UnitChargePassive);
            string tmp = reader.ReadElementContentAsString("UnitChargeActivationTime");
            if (tmp != null)
            {
                UnitChargeActivationTime = new GXDateTime(tmp, System.Globalization.CultureInfo.InvariantCulture);
            }
            Period = (UInt16)reader.ReadElementContentAsInt("Period");
            ChargeConfiguration = (ChargeConfiguration)reader.ReadElementContentAsInt("ChargeConfiguration");
            tmp = reader.ReadElementContentAsString("LastCollectionTime");
            if (tmp != null)
            {
                LastCollectionTime = new GXDateTime(tmp, System.Globalization.CultureInfo.InvariantCulture);
            }
            LastCollectionAmount = reader.ReadElementContentAsInt("LastCollectionAmount");
            TotalAmountRemaining = reader.ReadElementContentAsInt("TotalAmountRemaining");
            Proportion = (UInt16)reader.ReadElementContentAsInt("Proportion");
        }

        /// <summary>
        /// Writes a unit-charge definition and its tariff entries to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        /// <param name="name">The enclosing XML element name.</param>
        /// <param name="charge">The unit-charge definition to populate or encode.</param>
        private static void SaveUnitCharge(GXXmlWriter writer, string name, GXUnitCharge charge)
        {
            writer.WriteStartElement(name);
            writer.WriteElementString("Scale", charge.ChargePerUnitScaling.CommodityScale);
            writer.WriteElementString("PriceScale", charge.ChargePerUnitScaling.PriceScale);
            if (charge.Commodity.Target != null)
            {
                writer.WriteElementString("Type", (int)charge.Commodity.Target.ObjectType);
                writer.WriteElementString("Ln", charge.Commodity.Target.LogicalName);
            }
            else
            {
                writer.WriteElementString("Type", 0);
                writer.WriteElementString("Ln", "0.0.0.0.0.0");
            }
            writer.WriteElementString("Index", charge.Commodity.Index);
            writer.WriteStartElement("ChargeTables");
            if (charge.ChargeTables != null)
            {
                foreach (GXChargeTable it in charge.ChargeTables)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Index", it.Index);
                    writer.WriteElementString("ChargePerUnit", it.ChargePerUnit);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteEndElement();
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("TotalAmountPaid", TotalAmountPaid);
            writer.WriteElementString("ChargeType", (int)ChargeType);
            writer.WriteElementString("Priority", Priority);
            SaveUnitCharge(writer, "UnitChargeActive", UnitChargeActive);
            SaveUnitCharge(writer, "UnitChargePassive", UnitChargePassive);
            writer.WriteElementString("UnitChargeActivationTime", UnitChargeActivationTime);
            writer.WriteElementString("Period", Period);
            writer.WriteElementString("ChargeConfiguration", (int)ChargeConfiguration);
            writer.WriteElementString("LastCollectionTime", LastCollectionTime);
            writer.WriteElementString("LastCollectionAmount", LastCollectionAmount);
            writer.WriteElementString("TotalAmountRemaining", TotalAmountRemaining);
            writer.WriteElementString("Proportion", Proportion);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
            // Replace temporary references if their targets were loaded later.
            foreach (GXUnitCharge charge in new[] { UnitChargeActive, UnitChargePassive })
            {
                GXDLMSObject target = charge.Commodity.Target;
                if (target != null)
                {
                    GXDLMSObject loaded = reader.Objects.FindByLN(target.ObjectType, target.LogicalName);
                    if (loaded != null)
                    {
                        charge.Commodity.Target = loaded;
                    }
                }
            }
        }
        #endregion
    }
}
