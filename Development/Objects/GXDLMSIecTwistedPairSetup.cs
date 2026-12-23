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
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object configures communication over a twisted pair line with carrier signalling. It defines how the meter participates in the network and which addressing information it accepts.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when commissioning meters on a shared twisted pair communication channel.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSIecTwistedPairSetup" />.</para>
    /// <para>COSEM interface class 24.</para>
    /// </remarks>
    public class GXDLMSIecTwistedPairSetup : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIecTwistedPairSetup" /> class.
        /// </summary>
        public GXDLMSIecTwistedPairSetup() : this("0.0.23.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIecTwistedPairSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSIecTwistedPairSetup(string ln) : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIecTwistedPairSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSIecTwistedPairSetup(string ln, ushort sn)
        : base(ObjectType.IecTwistedPairSetup, ln, sn)
        {
            PrimaryAddresses = new byte[0];
            Tabis = new sbyte[0];
        }

        /// <summary>
        /// <para>Selects whether the interface is inactive, always active or uses a manufacturer-specific operating mode.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Mode).</para>
        /// </remarks>
        [XmlIgnore()]
        public IecTwistedPairSetupMode Mode
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the communication rate supported by the port.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Speed).</para>
        /// </remarks>
        [XmlIgnore()]
        public BaudRate Speed
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the primary station addresses assigned to the device's logical devices.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Primary addresses).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] PrimaryAddresses
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the TAB(i) response values used when stations are discovered or called without their normal address.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (TABi values).</para>
        /// </remarks>
        [XmlIgnore()]
        public sbyte[] Tabis
        {
            get;
            set;
        }


        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Mode, Speed, PrimaryAddresses, Tabis };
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
            //Mode
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //Speed
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //PrimaryAddresses
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //Tabis
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Mode", "Speed", "PrimaryAddresses", "Tabis" };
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
            return 5;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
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
                case 3:
                    ret = DataType.Enum;
                    break;
                case 4:
                case 5:
                    ret = DataType.Array;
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
                    ret = (byte)Mode;
                    break;
                case 3:
                    ret = (byte)Speed;
                    break;
                case 4:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Array);
                        if (PrimaryAddresses == null)
                        {
                            data.SetUInt8(0);
                        }
                        else
                        {
                            data.SetUInt8((byte)PrimaryAddresses.Length);
                            foreach (byte it in PrimaryAddresses)
                            {
                                data.SetUInt8((byte)DataType.UInt8);
                                data.SetUInt8(it);
                            }
                        }
                        ret = data.Array();
                        break;
                    }
                case 5:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Array);
                        if (Tabis == null)
                        {
                            data.SetUInt8(0);
                        }
                        else
                        {
                            data.SetUInt8((byte)Tabis.Length);
                            foreach (sbyte it in Tabis)
                            {
                                data.SetUInt8((byte)DataType.Int8);
                                data.SetUInt8((byte)it);
                            }
                        }
                        ret = data.Array();
                        break;
                    }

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
                    Mode = (IecTwistedPairSetupMode)Convert.ToByte(e.Value);
                    break;
                case 3:
                    Speed = (BaudRate)Convert.ToByte(e.Value);
                    break;
                case 4:
                    {
                        GXByteBuffer list = new GXByteBuffer();
                        if (e.Value != null)
                        {
                            foreach (object it in (List<object>)e.Value)
                            {
                                list.Add((byte)it);
                            }
                        }
                        PrimaryAddresses = list.Array();
                        break;
                    }
                case 5:
                    {
                        List<sbyte> list = new List<sbyte>();
                        if (e.Value != null)
                        {
                            foreach (object it in (List<object>)e.Value)
                            {
                                list.Add((sbyte)it);
                            }
                        }
                        Tabis = list.ToArray();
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
            Mode = (IecTwistedPairSetupMode)reader.ReadElementContentAsInt("Mode");
            Speed = (BaudRate)reader.ReadElementContentAsInt("Speed");
            PrimaryAddresses = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("PrimaryAddresses"));
            byte[] tmp = GXDLMSTranslator.HexToBytes(reader.ReadElementContentAsString("Tabis"));
            Tabis = new sbyte[tmp.Length];
            if (tmp.Length != 0)
            {
                Buffer.BlockCopy(tmp, 0, Tabis, 0, tmp.Length);
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Mode", (int)Mode);
            writer.WriteElementString("Speed", (int)Speed);
            writer.WriteElementString("PrimaryAddresses", GXDLMSTranslator.ToHex(PrimaryAddresses));
            if (Tabis != null)
            {
                byte[] tmp = new byte[Tabis.Length];
                Buffer.BlockCopy(Tabis, 0, tmp, 0, Tabis.Length);
                writer.WriteElementString("Tabis", GXDLMSTranslator.ToHex(tmp));
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
