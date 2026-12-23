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
    /// <para>This object protects a communication port by blocking access after repeated failed attempts. It also records failures and shows whether the port is currently locked.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to limit repeated unsuccessful access attempts on a meter's remote communication port.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCommunicationPortProtection" />.</para>
    /// <para>COSEM interface class 124.</para>
    /// </remarks>
    public class GXDLMSCommunicationPortProtection : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCommunicationPortProtection" /> class.
        /// </summary>
        public GXDLMSCommunicationPortProtection()
        : this("0.0.44.2.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCommunicationPortProtection" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSCommunicationPortProtection(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCommunicationPortProtection" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSCommunicationPortProtection(string ln, ushort sn)
        : base(ObjectType.CommunicationPortProtection, ln, sn)
        {
            ProtectionMode = ProtectionMode.LockedOnFailedAttempts;
            SteepnessFactor = 1;
            ProtectionStatus = ProtectionStatus.Unlocked;
        }

        /// <summary>
        /// <para>Selects permanent locking, locking after failed attempts or unrestricted access through the port.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Protection mode).</para>
        /// </remarks>
        [XmlIgnore()]
        public ProtectionMode ProtectionMode
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how many failed communication attempts are allowed before temporary locking starts.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Allowed failed attempts).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 AllowedFailedAttempts
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the initial temporary lock duration in seconds once the failure limit is reached.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Initial lockout time).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 InitialLockoutTime
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Controls how quickly lock durations grow as further failed attempts occur.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Steepness factor).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte SteepnessFactor
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits the duration of a temporary lock, in seconds.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Maximum lockout time).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 MaxLockoutTime
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the object representing the protected port. The reference can be empty when a separate port identification is not needed.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Port).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSObject Port
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows whether the port is unlocked, temporarily locked or permanently locked.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Protection status).</para>
        /// </remarks>
        [XmlIgnore()]
        public ProtectionStatus ProtectionStatus
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Counts failed communication attempts since the last reset, regardless of the protection mode.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Failed attempts).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 FailedAttempts
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Keeps the total failure count independently of the resettable failed attempts counter.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (Cumulative failed attempts).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt32 CumulativeFailedAttempts
        {
            get;
            set;
        }

        /// <summary>
        /// Resets failed attempts and current lockout time to zero.
        /// Protection status is set to unlocked.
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
            return new object[] { LogicalName, ProtectionMode, AllowedFailedAttempts, InitialLockoutTime , SteepnessFactor,
            MaxLockoutTime, Port, ProtectionStatus, FailedAttempts, CumulativeFailedAttempts};
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                FailedAttempts = 0;
                //TODO: Reset current lockout time.
                if (ProtectionMode == ProtectionMode.LockedOnFailedAttempts)
                {
                    ProtectionStatus = ProtectionStatus.Unlocked;
                }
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
            //ProtectionMode
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //AllowedFailedAttempts
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //InitialLockoutTime
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //SteepnessFactor
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //MaxLockoutTime
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //Port
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //ProtectionStatus
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            //FailedAttempts
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            //CumulativeFailedAttempts
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Protection mode",
                "Allowed failed attempts", "Initial lockout time", "Steepness factor",
            "Max lockout time", "Port", "Protection status", "Failed attempts", "Cumulative failed attempts" };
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
            return 10;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            DataType ret;
            switch (index)
            {
                case 1:
                    ret = DataType.OctetString;
                    break;
                case 2:
                    ret = DataType.Enum;
                    break;
                case 3:
                    ret = DataType.UInt16;
                    break;
                case 4:
                    ret = DataType.UInt32;
                    break;
                case 5:
                    ret = DataType.UInt8;
                    break;
                case 6:
                    ret = DataType.UInt32;
                    break;
                case 7:
                    ret = DataType.OctetString;
                    break;
                case 8:
                    ret = DataType.Enum;
                    break;
                case 9:
                    ret = DataType.UInt32;
                    break;
                case 10:
                    ret = DataType.UInt32;
                    break;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
            return ret;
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
                    ret = ProtectionMode;
                    break;
                case 3:
                    ret = AllowedFailedAttempts;
                    break;
                case 4:
                    ret = InitialLockoutTime;
                    break;
                case 5:
                    ret = SteepnessFactor;
                    break;
                case 6:
                    ret = MaxLockoutTime;
                    break;
                case 7:
                    if (Port == null)
                    {
                        ret = GXCommon.LogicalNameToBytes(null);
                    }
                    else
                    {
                        ret = GXCommon.LogicalNameToBytes(Port.LogicalName);
                    }
                    break;
                case 8:
                    ret = ProtectionStatus;
                    break;
                case 9:
                    ret = FailedAttempts;
                    break;
                case 10:
                    ret = CumulativeFailedAttempts;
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
                    ProtectionMode = (ProtectionMode)Convert.ToByte(e.Value);
                    break;
                case 3:
                    AllowedFailedAttempts = Convert.ToUInt16(e.Value);
                    break;
                case 4:
                    InitialLockoutTime = Convert.ToUInt32(e.Value);
                    break;
                case 5:
                    SteepnessFactor = Convert.ToByte(e.Value);
                    break;
                case 6:
                    MaxLockoutTime = Convert.ToUInt32(e.Value);
                    break;
                case 7:
                    Port = settings.Objects.FindByLN(ObjectType.None, GXCommon.ToLogicalName(e.Value));
                    break;
                case 8:
                    ProtectionStatus = (ProtectionStatus)Convert.ToByte(e.Value);
                    break;
                case 9:
                    FailedAttempts = Convert.ToUInt32(e.Value);
                    break;
                case 10:
                    CumulativeFailedAttempts = Convert.ToUInt32(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            ProtectionMode = (ProtectionMode)reader.ReadElementContentAsInt("ProtectionMode");
            AllowedFailedAttempts = (UInt16)reader.ReadElementContentAsInt("AllowedFailedAttempts");
            InitialLockoutTime = (UInt32)reader.ReadElementContentAsLong("InitialLockoutTime");
            SteepnessFactor = (byte)reader.ReadElementContentAsInt("SteepnessFactor");
            MaxLockoutTime = (UInt32)reader.ReadElementContentAsLong("MaxLockoutTime");
            string port = reader.ReadElementContentAsString("Port");
            if (string.IsNullOrEmpty(port))
            {
                Port = null;
            }
            else
            {
                Port = reader.Objects.FindByLN(ObjectType.None, port);
                //Save port object for data object if it's not loaded yet.
                if (Port == null)
                {
                    Port = GXDLMSClient.CreateObject(ObjectType.Data);
                    Port.Version = 0;
                    Port.LogicalName = port;
                }
            }
            ProtectionStatus = (ProtectionStatus)reader.ReadElementContentAsInt("ProtectionStatus");
            FailedAttempts = (UInt32)reader.ReadElementContentAsLong("FailedAttempts");
            CumulativeFailedAttempts = (UInt32)reader.ReadElementContentAsLong("CumulativeFailedAttempts");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("ProtectionMode", (int)ProtectionMode);
            writer.WriteElementString("AllowedFailedAttempts", AllowedFailedAttempts);
            writer.WriteElementString("InitialLockoutTime", InitialLockoutTime);
            writer.WriteElementString("SteepnessFactor", SteepnessFactor);
            writer.WriteElementString("MaxLockoutTime", MaxLockoutTime);
            if (Port == null)
            {
                writer.WriteElementString("Port", "");
            }
            else
            {
                writer.WriteElementString("Port", Port.LogicalName);
            }
            writer.WriteElementString("ProtectionStatus", (int)ProtectionStatus);
            writer.WriteElementString("FailedAttempts", FailedAttempts);
            writer.WriteElementString("CumulativeFailedAttempts", CumulativeFailedAttempts);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
            if (Port is GXDLMSData)
            {
                GXDLMSObject target = reader.Objects.FindByLN(ObjectType.None, Port.LogicalName);
                if (target != null)
                {
                    Port = target;
                }
            }
        }
        #endregion
    }
}
