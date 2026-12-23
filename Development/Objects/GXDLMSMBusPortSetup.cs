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
using System.Globalization;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>
    /// <para>Configures an M-Bus port through which a device provides its DLMS server. It includes addressing, packet size and listening periods.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, configure a battery powered wireless meter to listen during scheduled communication windows.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSMBusPortSetup" />.</para>
    /// <para>COSEM interface class 76.</para>
    /// </remarks>
    public class GXDLMSMBusPortSetup : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusPortSetup" /> class.
        /// </summary>
        public GXDLMSMBusPortSetup()
        : this("0.0.24.8.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusPortSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSMBusPortSetup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusPortSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSMBusPortSetup(string ln, ushort sn)
        : base(ObjectType.MBusPortSetup, ln, sn)
        {
            ListeningWindow = new List<KeyValuePair<GXDateTime, GXDateTime>>();
        }

        /// <summary>
        /// <para>Selects the wired or wireless M-Bus communication profile used by the port.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Profile selection).</para>
        /// </remarks>
        [XmlIgnore()]
        public string ProfileSelection
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports whether the port is available for communication and its current communication state.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Port communication status).</para>
        /// </remarks>
        [XmlIgnore()]
        public MBusPortCommunicationState PortCommunicationStatus
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects the format of the M-Bus header carried before the application data.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Data header type).</para>
        /// </remarks>
        [XmlIgnore()]
        public MBusDataHeaderType DataHeaderType
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the short M-Bus address used to address the device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Primary address).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte PrimaryAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the device identification number used in its M-Bus identity.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Identification number).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 IdentificationNumber
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the manufacturer code in the M-Bus identity.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Manufacturer Id).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 ManufacturerId
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the device revision used in the M-Bus identity.</para>
        /// </summary>
        [XmlIgnore()]
        public byte MBusVersion
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the device category or measured medium in the M-Bus identity.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Device type).</para>
        /// </remarks>
        [XmlIgnore()]
        public MBusDeviceType DeviceType
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the largest protocol data unit that the port can handle.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (Max PDU size).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 MaxPduSize
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the time periods during which the port listens for incoming communication.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 11 (Listening window).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<KeyValuePair<GXDateTime, GXDateTime>> ListeningWindow
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, ProfileSelection, PortCommunicationStatus, DataHeaderType, PrimaryAddress, IdentificationNumber,
            ManufacturerId, MBusVersion, DeviceType, MaxPduSize, ListeningWindow };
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
            //ProfileSelection
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //PortCommunicationStatus
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //DataHeaderType
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //PrimaryAddress
            if (all || !base.IsRead(5))
            {
                attributes.Add(5);
            }
            //IdentificationNumber            
            if (all || !base.IsRead(6))
            {
                attributes.Add(6);
            }
            //ManufacturerId
            if (all || !base.IsRead(7))
            {
                attributes.Add(7);
            }
            //MBusVersion
            if (all || !base.IsRead(8))
            {
                attributes.Add(8);
            }
            //DeviceType
            if (all || !base.IsRead(9))
            {
                attributes.Add(9);
            }
            //MaxPduSize, 
            if (all || !base.IsRead(10))
            {
                attributes.Add(10);
            }
            //ListeningWindow
            if (all || !base.IsRead(11))
            {
                attributes.Add(11);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(),  Properties.Resources.CosemProfileSelection, Properties.Resources.CosemPortCommunicationStatus,
                Properties.Resources.CosemDataHeaderType, Properties.Resources.CosemPrimaryAddress, Properties.Resources.CosemIdentificationNumber,
            Properties.Resources.CosemManufacturerId, Properties.Resources.CosemMBusVersion, Properties.Resources.CosemDeviceType, Properties.Resources.CosemMaxPDUSize, Properties.Resources.CosemListeningWindow};
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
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
                    return DataType.OctetString;
                case 3:
                    return DataType.Enum;
                case 4:
                    return DataType.Enum;
                case 5:
                    return DataType.UInt8;
                case 6:
                    return DataType.UInt32;
                case 7:
                    return DataType.UInt16;
                case 8:
                    return DataType.UInt8;
                case 9:
                    return DataType.UInt8;
                case 10:
                    return DataType.UInt16;
                case 11:
                    return DataType.Array;
                default:
                    throw new ArgumentException(Properties.Resources.GetDataTypeFailedInvalidAttributeIndex);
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
                    return GXCommon.LogicalNameToBytes(ProfileSelection);
                case 3:
                    return PortCommunicationStatus;
                case 4:
                    return DataHeaderType;
                case 5:
                    return PrimaryAddress;
                case 6:
                    return IdentificationNumber;
                case 7:
                    return ManufacturerId;
                case 8:
                    return MBusVersion;
                case 9:
                    return DeviceType;
                case 10:
                    return MaxPduSize;
                case 11:
                    int cnt = ListeningWindow.Count;
                    GXByteBuffer data = new GXByteBuffer();
                    data.SetUInt8((byte)DataType.Array);
                    //Add count
                    GXCommon.SetObjectCount(cnt, data);
                    if (cnt != 0)
                    {
                        foreach (var it in ListeningWindow)
                        {
                            data.SetUInt8((byte)DataType.Structure);
                            data.SetUInt8(2); //Count
                            //start_time
                            GXCommon.SetData(settings, data, DataType.OctetString, it.Key);
                            //end_time
                            GXCommon.SetData(settings, data, DataType.OctetString, it.Value); 
                        }
                    }
                    return data.Array();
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
                    ProfileSelection = GXCommon.ToLogicalName(e.Value);
                    break;
                case 3:
                    PortCommunicationStatus = (MBusPortCommunicationState)Convert.ToInt32(e.Value);
                    break;
                case 4:
                    DataHeaderType = (MBusDataHeaderType)Convert.ToInt32(e.Value);
                    break;
                case 5:
                    PrimaryAddress = Convert.ToByte(e.Value);
                    break;
                case 6:
                    IdentificationNumber = Convert.ToUInt32(e.Value);
                    break;
                case 7:
                    ManufacturerId = Convert.ToUInt16(e.Value);
                    break;
                case 8:
                    MBusVersion = Convert.ToByte(e.Value);
                    break;
                case 9:
                    DeviceType = (MBusDeviceType)Convert.ToByte(e.Value);
                    break;
                case 10:
                    MaxPduSize = Convert.ToUInt16(e.Value);
                    break;
                case 11:
                    ListeningWindow.Clear();
                    if (e.Value != null)
                    {
                        List<object> item;
                        foreach (object tmp in (IEnumerable<object>)e.Value)
                        {
                            if (tmp is List<object>)
                            {
                                item = (List<object>)tmp;
                            }
                            else
                            {
                                item = new List<object>((object[])tmp);
                            }
                            GXDateTime start = (GXDateTime)GXDLMSClient.ChangeType((byte[])item[0], DataType.DateTime, settings.UseUtc2NormalTime);
                            GXDateTime end = (GXDateTime)GXDLMSClient.ChangeType((byte[])item[1], DataType.DateTime, settings.UseUtc2NormalTime);
                            ListeningWindow.Add(new KeyValuePair<GXDateTime, GXDateTime>(start, end));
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
            ProfileSelection = reader.ReadElementContentAsString("ProfileSelection");
            PortCommunicationStatus = (MBusPortCommunicationState)reader.ReadElementContentAsInt("Status");
            DataHeaderType = (MBusDataHeaderType)reader.ReadElementContentAsInt("DataHeaderType");
            PrimaryAddress = (byte)reader.ReadElementContentAsInt("PrimaryAddress");
            IdentificationNumber = (UInt32)reader.ReadElementContentAsInt("IdentificationNumber");
            ManufacturerId = (UInt16)reader.ReadElementContentAsInt("ManufacturerId");
            MBusVersion = (byte)reader.ReadElementContentAsInt("MBusVersion");
            DeviceType = (MBusDeviceType)reader.ReadElementContentAsInt("DeviceType");
            MaxPduSize = (UInt16)reader.ReadElementContentAsInt("MaxPduSize");
            ListeningWindow.Clear();
            if (reader.IsStartElement("ListeningWindow", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    GXDateTime start = new GXDateTime(reader.ReadElementContentAsString("Start"), CultureInfo.InvariantCulture);
                    GXDateTime end = new GXDateTime(reader.ReadElementContentAsString("End"), CultureInfo.InvariantCulture);
                    ListeningWindow.Add(new KeyValuePair<DLMS.GXDateTime, DLMS.GXDateTime>(start, end));
                }
                reader.ReadEndElement("ListeningWindow");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("ProfileSelection", ProfileSelection);
            writer.WriteElementString("Status", (int)PortCommunicationStatus);
            writer.WriteElementString("DataHeaderType", (int)DataHeaderType);
            writer.WriteElementString("PrimaryAddress", PrimaryAddress);
            writer.WriteElementString("IdentificationNumber", IdentificationNumber);
            writer.WriteElementString("ManufacturerId", ManufacturerId);
            writer.WriteElementString("MBusVersion", MBusVersion);
            writer.WriteElementString("DeviceType", (int)DeviceType);
            writer.WriteElementString("MaxPduSize", MaxPduSize);
            writer.WriteStartElement("ListeningWindow");
            if (ListeningWindow != null)
            {
                foreach (KeyValuePair<GXDateTime, GXDateTime> it in ListeningWindow)
                {
                    writer.WriteStartElement("Item");
                    //Some meters are returning time here, not date-time.
                    writer.WriteElementString("Start", new GXDateTime(it.Key));
                    writer.WriteElementString("End", new GXDateTime(it.Value));
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();

        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
