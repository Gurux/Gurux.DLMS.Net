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
using Gurux.DLMS.Internal;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>Represents an M-Bus device read by a DLMS meter or gateway. It links the communication port, selected data records and identity of the attached device.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, configure a gateway to collect water meter readings every hour and map them to its DLMS objects.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability depends on the object version reported by the meter (version 0: attributes 1-12; version 1: attributes 1-14). Use the version-specific descriptions above when an attribute's meaning or representation differs.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSMBusClient" />.</para>
    /// <para>COSEM interface class 72.</para>
    /// </remarks>
    public class GXDLMSMBusClient : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>COSEM attribute 15, version 2 and later.</summary>
        public byte ConfigurationExtension { get; set; } = 0;

        /// <summary>COSEM attribute 16, version 2 and later.</summary>
        public GXArray InvocationStatus { get; set; } = new GXArray();

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusClient" /> class.
        /// </summary>
        public GXDLMSMBusClient()
        : this(null)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusClient" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSMBusClient(string ln)
        : this(ln, 0)
        {
            CaptureDefinition = new List<KeyValuePair<string, string>>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSMBusClient" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSMBusClient(string ln, ushort sn)
        : base(ObjectType.MBusClient, ln, sn)
        {
            CaptureDefinition = new List<KeyValuePair<string, string>>();
            Version = 1;
        }

        /// <summary>
        /// <para>Identifies the M-Bus port object used to communicate with the attached device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (MBus Port Reference).</para>
        /// </remarks>
        [XmlIgnore()]
        public string MBusPortReference
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the M-Bus data records to capture using their data-information and value-information blocks.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Capture Definition).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<KeyValuePair<string, string>> CaptureDefinition
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the interval between automatic data collections in seconds. A zero value disables periodic collection.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Capture Period).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 CapturePeriod
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the short M-Bus address used to select the attached device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Primary Address).</para>
        /// </remarks>
        [XmlIgnore()]
        public int PrimaryAddress
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the identification number reported by the attached device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Identification Number).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 IdentificationNumber
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the manufacturer code reported in the M-Bus device identity.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Manufacturer ID).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 ManufacturerID
        {
            get;
            set;
        }


        /// <summary>
        /// Returns EN 61107 manufacturer from the manufacturer ID
        /// </summary>
        /// <param name="value">The value to encode or assign.</param>
        /// <returns>The text read from the XML input.</returns>
        public static string GetManufacturerName(UInt16 value)
        {
            return GXCommon.DecryptManufacturer(value);
        }

        /// <summary>
        /// <para>Contains the M-Bus product or device revision reported by the attached device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Version).</para>
        /// </remarks>
        [XmlIgnore()]
        public int DataHeaderVersion
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the type of device or measured medium, such as water, heat or gas.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Device Type).</para>
        /// </remarks>
        [XmlIgnore()]
        public MBusDeviceType DeviceType
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains the access number from the last M-Bus response, which helps identify successive telegrams.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (Access Number).</para>
        /// </remarks>
        [XmlIgnore()]
        public int AccessNumber
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains status flags reported by the attached device, such as temporary or permanent errors.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 11 (Status).</para>
        /// </remarks>
        [XmlIgnore()]
        public int Status
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Contains alarm information reported by the attached device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 12 (Alarm).</para>
        /// </remarks>
        [XmlIgnore()]
        public int Alarm
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the configuration field received from the M-Bus device, including its encryption mode and number of encrypted bytes. Updated on each device readout.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 13 (Configuration).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 Configuration
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Reports the state of the encryption key used with the attached device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 14 (Encryption Key Status).</para>
        /// </remarks>
        [XmlIgnore()]
        public MBusEncryptionKeyStatus EncryptionKeyStatus
        {
            get;
            set;
        }

        /// <summary>
        /// Builds the request to invoke the slave install action.
        /// <para>Installs a unconfigured slave device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="primaryAddress">The primary M-Bus address assigned to the installed slave.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] SlaveInstall(GXDLMSClient client, byte primaryAddress)
        {
            return client.Method(this, 1, primaryAddress, DataType.Int8);
        }

        /// <summary>
        /// Builds the request to invoke the slave de install action.
        /// <para>De-installs the slave device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] SlaveDeInstall(GXDLMSClient client)
        {
            return client.Method(this, 2, 0, DataType.Int8);
        }

        /// <summary>
        /// Builds the request to invoke the capture action.
        /// <para>Capture values.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Capture(GXDLMSClient client)
        {
            return client.Method(this, 3, 0, DataType.Int8);
        }

        /// <summary>
        /// Builds the request to invoke the reset alarm action.
        /// <para>Reset alarm state of the M-Bus slave device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 4. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] ResetAlarm(GXDLMSClient client)
        {
            return client.Method(this, 4, 0, DataType.Int8);
        }

        /// <summary>
        /// Builds the request to invoke the synchronize clock action.
        /// <para>Synchronize the clock of the M-Bus slave device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 5. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] SynchronizeClock(GXDLMSClient client)
        {
            return client.Method(this, 5, 0, DataType.Int8);
        }

        /// <summary>
        /// Builds the request to invoke the send data action.
        /// <para>Send data to the M-Bus slave device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 6. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="data">The M-Bus data records to send to the slave.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] SendData(GXDLMSClient client, GXMBusClientData[] data)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.Array);
            GXCommon.SetObjectCount(data.Length, bb);
            foreach (GXMBusClientData it in data)
            {
                bb.SetUInt8(DataType.Structure);
                bb.SetUInt8(3);
                bb.SetUInt8(DataType.OctetString);
                GXCommon.SetObjectCount(it.DataInformation.Length, bb);
                bb.Set(it.DataInformation);
                bb.SetUInt8(DataType.OctetString);
                GXCommon.SetObjectCount(it.ValueInformation.Length, bb);
                bb.Set(it.ValueInformation);
                GXCommon.SetData(client.Settings, bb, GXDLMSConverter.GetDLMSDataType(it.Data), it.Data);
            }
            return client.Method(this, 6, bb.Array(), DataType.Array);
        }

        /// <summary>
        /// Builds the request to invoke the set encryption key action.
        /// <para>Sets encryption key to be used with the M-Bus slave device.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 7. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="encryptionKey">The M-Bus encryption key to configure in the client.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] SetEncryptionKey(GXDLMSClient client, byte[] encryptionKey)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.OctetString);
            if (encryptionKey == null)
            {
                bb.SetUInt8(0);
            }
            else
            {
                GXCommon.SetObjectCount(encryptionKey.Length, bb);
                bb.Set(encryptionKey);
            }
            return client.Method(this, 7, bb.Array(), DataType.Array);
        }

        /// <summary>
        /// Builds the request to invoke the transfer key action.
        /// <para>Transfers an encryption key to the M-Bus slave.</para>
        /// <para>.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 8. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="encryptionKey">The encryption key to transfer to the M-Bus slave.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] TransferKey(GXDLMSClient client, byte[] encryptionKey)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(DataType.OctetString);
            if (encryptionKey == null)
            {
                bb.SetUInt8(0);
            }
            else
            {
                GXCommon.SetObjectCount(encryptionKey.Length, bb);
                bb.Set(encryptionKey);
            }
            return client.Method(this, 8, bb.Array(), DataType.Array);
        }

        /// <summary>Builds a version 2 SITP transfer request for the attached M-Bus device.</summary>
        public byte[][] TransferSecurityInformation(GXDLMSClient client, byte[] command)
        {
            if (Version < 2) throw new InvalidOperationException();
            if (command == null) throw new ArgumentNullException(nameof(command));
            return client.Method(this, 9, command, DataType.OctetString);
        }

        /// <summary>Resets all (0), successful (1), failed (2) or pending (3) invocations.</summary>
        public byte[][] InvocationsReset(GXDLMSClient client, sbyte selection)
        {
            if (Version < 2) throw new InvalidOperationException();
            if (selection < 0 || selection > 3) throw new ArgumentOutOfRangeException(nameof(selection));
            return client.Method(this, 10, selection, DataType.Int8);
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            if (Version == 0)
            {
                return [ LogicalName, MBusPortReference, CaptureDefinition, CapturePeriod,
                              PrimaryAddress, IdentificationNumber, ManufacturerID, DataHeaderVersion, DeviceType, AccessNumber,
                              Status, Alarm
                            ];
            }
            object[] result = [ LogicalName, MBusPortReference, CaptureDefinition, CapturePeriod,
                              PrimaryAddress, IdentificationNumber, ManufacturerID, DataHeaderVersion, DeviceType, AccessNumber,
                              Status, Alarm, Configuration, EncryptionKeyStatus
                            ];
            if (Version >= 2)
            {
                System.Array.Resize(ref result, 16);
                result[14] = ConfigurationExtension;
                result[15] = InvocationStatus;
            }
            return result;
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
            //MBusPortReference
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //CaptureDefinition
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //CapturePeriod
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //PrimaryAddress
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //IdentificationNumber
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //ManufacturerID
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //Version
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            //DeviceType
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //AccessNumber
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            //Status
            if (all || CanRead(11))
            {
                attributes.Add(11);
            }
            //Alarm
            if (all || CanRead(12))
            {
                attributes.Add(12);
            }
            if (Version > 0)
            {
                //Configuration
                if (all || CanRead(13))
                {
                    attributes.Add(13);
                }
                //EncryptionKeyStatus
                if (all || CanRead(14))
                {
                    attributes.Add(14);
                }
            }
            if (Version >= 2)
            {
                for (int i = 15; i <= 16; ++i)
                {
                    if (all || CanRead(i)) { attributes.Add(i); }
                }
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            if (Version == 0)
            {
                return new string[] {Internal.GXCommon.GetLogicalNameString(), "MBus Port Reference",
                                 "Capture Definition", "Capture Period", "Primary Address", "Identification Number",
                                 "Manufacturer ID", "Version", "Device Type", "Access Number", "Status", "Alarm"
                                };
            }
            string[] result = new string[] {Internal.GXCommon.GetLogicalNameString(), "MBus Port Reference",
                             "Capture Definition", "Capture Period", "Primary Address", "Identification Number",
                             "Manufacturer ID", "Version", "Device Type", "Access Number", "Status", "Alarm",
                             "Configuration", "Encryption Key Status"
                            };
            if (Version >= 2)
            {
                System.Array.Resize(ref result, 16);
                result[14] = "Configuration extension";
                result[15] = "Invocation status";
            }
            return result;
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            if (Version >= 2)
            {
                return new string[] { "Slave install", "Slave deinstall", "Capture",
                            "Reset alarm", "Synchronize clock", "Data send", "Set encryption key", "Transfer key", "Transfer security information", "Invocations reset" };
            }
            return new string[] { "Slave install", "Slave deinstall", "Capture",
                "Reset alarm", "Synchronize clock", "Data send", "Set encryption key", "Transfer key"};
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 2;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            if (Version >= 2) { return 16; }
            if (Version == 0)
            {
                return 12;
            }
            return 14;

        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            if (Version >= 2) { return 10; }
            return 8;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            if (Version >= 2)
            {
                switch (index)
                {
                    case 15: return DataType.UInt8;
                    case 16: return DataType.Array;
                    default: break;
                }
            }
            if (index == 1)
            {
                return DataType.OctetString;
            }
            if (index == 2)
            {
                return DataType.OctetString;
            }
            if (index == 3)
            {
                return DataType.Array;
            }
            if (index == 4)
            {
                return DataType.UInt32;
            }
            if (index == 5)
            {
                return DataType.UInt8;
            }
            if (index == 6)
            {
                return DataType.UInt32;
            }
            if (index == 7)
            {
                return DataType.UInt16;
            }
            if (index == 8)
            {
                return DataType.UInt8;
            }
            if (index == 9)
            {
                return DataType.UInt8;
            }
            if (index == 10)
            {
                return DataType.UInt8;
            }
            if (index == 11)
            {
                return DataType.UInt8;
            }
            if (index == 12)
            {
                return DataType.UInt8;
            }
            if (Version > 0)
            {
                if (index == 13)
                {
                    return DataType.UInt16;
                }
                if (index == 14)
                {
                    return DataType.Enum;
                }
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (Version >= 2)
            {
                switch (e.Index)
                {
                    case 15: return ConfigurationExtension;
                    case 16: return InvocationStatus;
                    default: break;
                }
            }
            if (e.Index == 1)
            {
                return GXCommon.LogicalNameToBytes(LogicalName);
            }
            if (e.Index == 2)
            {
                return GXCommon.LogicalNameToBytes(MBusPortReference);
            }
            if (e.Index == 3)
            {
                GXByteBuffer buff = new GXByteBuffer();
                buff.SetUInt8((byte)DataType.Array);
                GXCommon.SetObjectCount(CaptureDefinition.Count, buff);
                foreach (KeyValuePair<string, string> it in CaptureDefinition)
                {
                    buff.SetUInt8((byte)DataType.Structure);
                    buff.SetUInt8(2);
                    GXCommon.SetData(settings, buff, DataType.OctetString, GXCommon.HexToBytes(it.Key ?? string.Empty));
                    GXCommon.SetData(settings, buff, DataType.OctetString, GXCommon.HexToBytes(it.Value ?? string.Empty));
                }
                return buff.Array();
            }
            if (e.Index == 4)
            {
                return CapturePeriod;
            }
            if (e.Index == 5)
            {
                return PrimaryAddress;
            }
            if (e.Index == 6)
            {
                return IdentificationNumber;
            }
            if (e.Index == 7)
            {
                return ManufacturerID;
            }
            if (e.Index == 8)
            {
                return DataHeaderVersion;
            }
            if (e.Index == 9)
            {
                return DeviceType;
            }
            if (e.Index == 10)
            {
                return AccessNumber;
            }
            if (e.Index == 11)
            {
                return Status;
            }
            if (e.Index == 12)
            {
                return Alarm;
            }
            if (Version > 0)
            {
                if (e.Index == 13)
                {
                    return Configuration;
                }
                if (e.Index == 14)
                {
                    return EncryptionKeyStatus;
                }
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (Version >= 2)
            {
                switch (e.Index)
                {
                    case 15: ConfigurationExtension = Convert.ToByte(e.Value); return;
                    case 16: InvocationStatus = (GXArray)e.Value; return;
                    default: break;
                }
            }
            if (e.Index == 1)
            {
                LogicalName = GXCommon.ToLogicalName(e.Value);
            }
            else if (e.Index == 2)
            {
                MBusPortReference = GXCommon.ToLogicalName(e.Value);
            }
            else if (e.Index == 3)
            {
                CaptureDefinition.Clear();
                if (e.Value != null)
                {
                    foreach (object tmp in (IEnumerable<object>)e.Value)
                    {
                        IList<object> it = tmp as IList<object>;
                        if (it == null || it.Count != 2 || !(it[0] is byte[]) || !(it[1] is byte[]))
                        {
                            CaptureDefinition.Clear();
                            e.Error = ErrorCode.UnmatchedType;
                            return;
                        }
                        CaptureDefinition.Add(new KeyValuePair<string, string>(
                            GXCommon.ToHex((byte[])it[0], true), GXCommon.ToHex((byte[])it[1], true)));
                    }
                }
            }
            else if (e.Index == 4)
            {
                CapturePeriod = Convert.ToUInt32(e.Value);
            }
            else if (e.Index == 5)
            {
                PrimaryAddress = Convert.ToByte(e.Value);
            }
            else if (e.Index == 6)
            {
                IdentificationNumber = Convert.ToUInt32(e.Value);
            }
            else if (e.Index == 7)
            {
                ManufacturerID = Convert.ToUInt16(e.Value);
            }
            else if (e.Index == 8)
            {
                DataHeaderVersion = Convert.ToByte(e.Value);
            }
            else if (e.Index == 9)
            {
                DeviceType = (MBusDeviceType)Convert.ToByte(e.Value);
            }
            else if (e.Index == 10)
            {
                AccessNumber = Convert.ToByte(e.Value);
            }
            else if (e.Index == 11)
            {
                Status = Convert.ToByte(e.Value);
            }
            else if (e.Index == 12)
            {
                Alarm = Convert.ToByte(e.Value);
            }
            else if (Version > 0)
            {
                if (e.Index == 13)
                {
                    Configuration = Convert.ToUInt16(e.Value);
                }
                else if (e.Index == 14)
                {
                    EncryptionKeyStatus = (MBusEncryptionKeyStatus)Convert.ToInt32(e.Value);
                }
                else
                {
                    e.Error = ErrorCode.ReadWriteDenied;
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
            MBusPortReference = reader.ReadElementContentAsString("MBusPortReference");
            CaptureDefinition.Clear();
            if (reader.IsStartElement("CaptureDefinition", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    string d = reader.ReadElementContentAsString("Data");
                    string v = reader.ReadElementContentAsString("Value");
                    CaptureDefinition.Add(new KeyValuePair<string, string>(d, v));
                }
                reader.ReadEndElement("CaptureDefinition");
            }
            CapturePeriod = (UInt16)reader.ReadElementContentAsInt("CapturePeriod");
            PrimaryAddress = reader.ReadElementContentAsInt("PrimaryAddress");
            IdentificationNumber = (UInt16)reader.ReadElementContentAsInt("IdentificationNumber");
            ManufacturerID = (UInt16)reader.ReadElementContentAsInt("ManufacturerID");
            DataHeaderVersion = reader.ReadElementContentAsInt("DataHeaderVersion");
            DeviceType = (MBusDeviceType)reader.ReadElementContentAsInt("DeviceType");
            AccessNumber = reader.ReadElementContentAsInt("AccessNumber");

            Status = reader.ReadElementContentAsInt("Status");
            Alarm = reader.ReadElementContentAsInt("Alarm");
            if (Version > 0)
            {
                Configuration = (UInt16)reader.ReadElementContentAsInt("Configuration");
                EncryptionKeyStatus = (MBusEncryptionKeyStatus)reader.ReadElementContentAsInt("EncryptionKeyStatus");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("MBusPortReference", MBusPortReference);
            writer.WriteStartElement("CaptureDefinition");
            if (CaptureDefinition != null)
            {
                foreach (KeyValuePair<string, string> it in CaptureDefinition)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("Data", it.Key);
                    writer.WriteElementString("Value", it.Value);
                    writer.WriteEndElement();
                }
            }
            writer.WriteEndElement();
            writer.WriteElementString("CapturePeriod", CapturePeriod);
            writer.WriteElementString("PrimaryAddress", PrimaryAddress);
            writer.WriteElementString("IdentificationNumber", IdentificationNumber);
            writer.WriteElementString("ManufacturerID", ManufacturerID);
            writer.WriteElementString("DataHeaderVersion", DataHeaderVersion);
            writer.WriteElementString("DeviceType", (int)DeviceType);
            writer.WriteElementString("AccessNumber", AccessNumber);
            writer.WriteElementString("Status", Status);
            writer.WriteElementString("Alarm", Alarm);
            if (Version > 0)
            {
                writer.WriteElementString("Configuration", Configuration);
                writer.WriteElementString("EncryptionKeyStatus", (int)EncryptionKeyStatus);
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
