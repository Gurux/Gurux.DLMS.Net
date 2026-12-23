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
    /// <para>This object reports mobile network registration, active services and radio cell information. It helps explain whether a meter's modem can communicate through the cellular network.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to investigate a meter that cannot register with its operator or has poor radio reception.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability depends on the object version reported by the meter (version 0: attributes 1-8; version 1: attributes 1-8; version 2: attributes 1-8). Use the version-specific descriptions above when an attribute's meaning or representation differs.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSGSMDiagnostic" />.</para>
    /// <para>COSEM interface class 47.</para>
    /// </remarks>
    public class GXDLMSGSMDiagnostic : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSGSMDiagnostic" /> class.
        /// </summary>
        public GXDLMSGSMDiagnostic()
        : this("0.0.25.6.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSGSMDiagnostic" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSGSMDiagnostic(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSGSMDiagnostic" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSGSMDiagnostic(string ln, ushort sn)
        : base(ObjectType.GSMDiagnostic, ln, sn)
        {
            CellInfo = new GXDLMSGSMCellInfo();
            AdjacentCells = new List<AdjacentCell>();
            Version = 2;
        }

        /// <summary>
        /// <para>Shows the name of the mobile network operator.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Operator).</para>
        /// </remarks>
        [XmlIgnore()]
        public string Operator
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows modem registration state, such as searching, registered at home, roaming or denied.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Status).</para>
        /// </remarks>
        [XmlIgnore()]
        public GsmStatus Status
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows whether the circuit switched service is inactive, receiving a call or active.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Circuit switch status).</para>
        /// </remarks>
        [XmlIgnore()]
        public GsmCircuitSwitchStatus CircuitSwitchStatus
        {
            get;
            set;
        }

        /// <summary>
        /// <para><b>Packet switch status (version 0)</b></para>
        /// <para>Reports inactive service, GPRS, EDGE, UMTS or HSDPA.</para>
        /// <para><b>Packet switch status (versions 1-2)</b></para>
        /// <para>Reports inactive service, GPRS, EDGE, UMTS, HSDPA, LTE or CDMA.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Packet switch status).</para>
        /// </remarks>
        [XmlIgnore()]
        public GsmPacketSwitchStatus PacketSwitchStatus
        {
            get;
            set;
        }

        /// <summary>
        /// <para><b>Cell information (version 0)</b></para>
        /// <para>Describes the serving cell using a 16-bit cell identifier, location area code, signal quality and bit error rate.</para>
        /// <para><b>Cell information (versions 1-2)</b></para>
        /// <para>Describes the serving cell using a 32-bit cell identifier, location or tracking area code, signal quality, bit error rate, mobile country code, mobile network code and radio channel number.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Cell information).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSGSMCellInfo CellInfo
        {
            get;
            set;
        }

        /// <summary>
        /// <para><b>Adjacent cells (version 0)</b></para>
        /// <para>Lists nearby cells using 16-bit cell identifiers and their signal quality.</para>
        /// <para><b>Adjacent cells (versions 1-2)</b></para>
        /// <para>Lists nearby cells using 32-bit cell identifiers and their signal quality.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Adjacent cells).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<AdjacentCell> AdjacentCells
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows when the diagnostic information was last captured.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Capture time).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDateTime CaptureTime
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Operator, Status, CircuitSwitchStatus, PacketSwitchStatus, CellInfo, AdjacentCells, CaptureTime };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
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
            //Operator
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //Status
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //CircuitSwitchStatus
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //PacketSwitchStatus
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //CellInfo
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //AdjacentCells
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //CaptureTime
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Operator", "Status", "CircuitSwitchStatus", "PacketSwitchStatus", "CellInfo", "AdjacentCells", "CaptureTime" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 2;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 8;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            switch (index)
            {
                case 1:
                    return DataType.OctetString;
                case 2:
                    return DataType.String;
                case 3:
                    return DataType.Enum;
                case 4:
                    return DataType.Enum;
                case 5:
                    return DataType.Enum;
                case 6:
                    return DataType.Structure;
                case 7:
                    return DataType.Array;
                case 8:
                    return DataType.DateTime;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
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
                    if (string.IsNullOrEmpty(Operator))
                    {
                        return null;
                    }
                    return ASCIIEncoding.ASCII.GetBytes(Operator);
                case 3:
                    return Status;
                case 4:
                    return CircuitSwitchStatus;
                case 5:
                    return PacketSwitchStatus;
                case 6:
                    bb = new GXByteBuffer();
                    bb.SetUInt8(DataType.Structure);
                    if (Version == 0)
                    {
                        bb.SetUInt8(4);
                        GXCommon.SetData(settings, bb, DataType.UInt16, CellInfo.CellId);
                    }
                    else
                    {
                        bb.SetUInt8(7);
                        GXCommon.SetData(settings, bb, DataType.UInt32, CellInfo.CellId);
                    }
                    GXCommon.SetData(settings, bb, DataType.UInt16, CellInfo.LocationId);
                    GXCommon.SetData(settings, bb, DataType.UInt8, CellInfo.SignalQuality);
                    GXCommon.SetData(settings, bb, DataType.UInt8, CellInfo.Ber);
                    if (Version > 0)
                    {
                        GXCommon.SetData(settings, bb, DataType.UInt16, CellInfo.MobileCountryCode);
                        GXCommon.SetData(settings, bb, DataType.UInt16, CellInfo.MobileNetworkCode);
                        GXCommon.SetData(settings, bb, DataType.UInt32, CellInfo.ChannelNumber);
                    }
                    return bb.Array();
                case 7:
                    bb = new GXByteBuffer();
                    bb.SetUInt8(DataType.Array);
                    if (AdjacentCells == null)
                    {
                        bb.SetUInt8(0);
                    }
                    else
                    {
                        bb.SetUInt8((byte)AdjacentCells.Count);
                    }
                    foreach (AdjacentCell it in AdjacentCells)
                    {
                        bb.SetUInt8(DataType.Structure);
                        bb.SetUInt8(2);
                        GXCommon.SetData(settings, bb, Version == 0 ? DataType.UInt16 : DataType.UInt32, it.CellId);
                        GXCommon.SetData(settings, bb, DataType.UInt8, it.SignalQuality);
                    }
                    return bb.Array();
                case 8:
                    return CaptureTime ?? new GXDateTime(DateTime.MinValue);
            }
            e.Error = ErrorCode.ReadWriteDenied;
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
                    if (e.Value is byte[])
                    {
                        Operator = ASCIIEncoding.ASCII.GetString((byte[])e.Value);
                    }
                    else
                    {
                        Operator = (string)e.Value;
                    }
                    break;
                case 3:
                    Status = (GsmStatus)Convert.ToByte(e.Value);
                    break;
                case 4:
                    CircuitSwitchStatus = (GsmCircuitSwitchStatus)Convert.ToByte(e.Value);
                    break;
                case 5:
                    PacketSwitchStatus = (GsmPacketSwitchStatus)Convert.ToByte(e.Value);
                    break;
                case 6:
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
                        CellInfo.CellId = Convert.ToUInt32(tmp[0]);
                        CellInfo.LocationId = (UInt16)tmp[1];
                        CellInfo.SignalQuality = (byte)tmp[2];
                        CellInfo.Ber = (byte)tmp[3];
                        if (Version > 0)
                        {
                            CellInfo.MobileCountryCode = (UInt16)tmp[4];
                            CellInfo.MobileNetworkCode = (UInt16)tmp[5];
                            CellInfo.ChannelNumber = (UInt32)tmp[6];
                        }
                    }
                    break;
                case 7:
                    AdjacentCells.Clear();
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
                            AdjacentCell ac = new Objects.AdjacentCell();
                            ac.CellId = Convert.ToUInt32(it[0]);
                            ac.SignalQuality = (byte)it[1];
                            AdjacentCells.Add(ac);
                        }
                    }
                    break;
                case 8:
                    if (e.Value is byte[])
                    {
                        e.Value = GXDLMSClient.ChangeType((byte[])e.Value, DataType.DateTime, settings.UseUtc2NormalTime);
                    }
                    else if (e.Value is string)
                    {
                        e.Value = new GXDateTime((string)e.Value);
                    }
                    else if (e.Value is DateTime)
                    {
                        e.Value = new GXDateTime((DateTime)e.Value);
                    }
                    CaptureTime = (GXDateTime)e.Value;
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            Operator = reader.ReadElementContentAsString("Operator");
            Status = (GsmStatus)reader.ReadElementContentAsInt("Status");
            CircuitSwitchStatus = (GsmCircuitSwitchStatus)reader.ReadElementContentAsInt("CircuitSwitchStatus");
            PacketSwitchStatus = (GsmPacketSwitchStatus)reader.ReadElementContentAsInt("PacketSwitchStatus");
            if (reader.IsStartElement("CellInfo", true))
            {
                CellInfo.CellId = (UInt16)reader.ReadElementContentAsInt("CellId");
                CellInfo.LocationId = (UInt16)reader.ReadElementContentAsInt("LocationId");
                CellInfo.SignalQuality = (byte)reader.ReadElementContentAsInt("SignalQuality");
                CellInfo.Ber = (byte)reader.ReadElementContentAsInt("Ber");
                reader.ReadEndElement("CellInfo");
            }
            AdjacentCells.Clear();
            if (reader.IsStartElement("AdjacentCells", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    AdjacentCell it = new Objects.AdjacentCell();
                    it.CellId = (UInt32)reader.ReadElementContentAsInt("CellId");
                    it.SignalQuality = (byte)reader.ReadElementContentAsInt("SignalQuality");
                    AdjacentCells.Add(it);
                }
                reader.ReadEndElement("AdjacentCells");
            }
            CaptureTime = reader.ReadElementContentAsDateTime("CaptureTime");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Operator", Operator);
            writer.WriteElementString("Status", (int)Status);
            writer.WriteElementString("CircuitSwitchStatus", (int)CircuitSwitchStatus);
            writer.WriteElementString("PacketSwitchStatus", (int)PacketSwitchStatus);
            writer.WriteStartElement("CellInfo");
            if (CellInfo != null)
            {
                writer.WriteElementString("CellId", CellInfo.CellId);
                writer.WriteElementString("LocationId", CellInfo.LocationId);
                writer.WriteElementString("SignalQuality", CellInfo.SignalQuality);
                writer.WriteElementString("Ber", CellInfo.Ber);
            }
            writer.WriteEndElement();
            writer.WriteStartElement("AdjacentCells");
            if (AdjacentCells != null)
            {
                foreach (AdjacentCell it in AdjacentCells)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("CellId", it.CellId);
                    writer.WriteElementString("SignalQuality", it.SignalQuality);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteElementString("CaptureTime", CaptureTime);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
