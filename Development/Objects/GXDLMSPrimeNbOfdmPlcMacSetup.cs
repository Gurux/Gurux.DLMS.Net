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

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>Configures how a PRIME node discovers switches, advertises beacons and retries link control messages.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, adjust discovery and retry timing when commissioning service nodes on a busy power line.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSPrimeNbOfdmPlcMacSetup" />.</para>
    /// <para>COSEM interface class 82.</para>
    /// </remarks>
    public class GXDLMSPrimeNbOfdmPlcMacSetup : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcMacSetup" /> class.
        /// </summary>
        public GXDLMSPrimeNbOfdmPlcMacSetup()
        : this("0.0.28.2.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcMacSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSPrimeNbOfdmPlcMacSetup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcMacSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSPrimeNbOfdmPlcMacSetup(string ln, ushort sn)
        : base(ObjectType.PrimeNbOfdmPlcMacSetup, ln, sn)
        {
        }

        /// <summary>
        /// <para>Sets how many seconds a disconnected service node scans for beacons before requesting switch promotion.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (MacMinSwitchSearchTime).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MacMinSwitchSearchTime
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits the number of promotion request packets that a service node may send within the configured period.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (MacMaxPromotionPdu).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MacMaxPromotionPdu
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the period, in seconds, over which the promotion request packet limit applies.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (MacPromotionPduTxPeriod).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MacPromotionPduTxPeriod
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits the number of beacon slots that a base node may allocate in each frame.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (MacBeaconsPerFrame).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MacBeaconsPerFrame
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits channel access attempts when earlier attempts found the channel busy.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (MacScpMaxTxAttempts).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MacScpMaxTxAttempts
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how many seconds to wait for acknowledgement of a link control packet before retrying.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (MacCtlReTxTimer).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MacCtlReTxTimer
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits retransmissions of a link control packet that has not been acknowledged.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (MacMaxCtlReTx).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte MacMaxCtlReTx
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, MacMinSwitchSearchTime, MacMaxPromotionPdu, MacPromotionPduTxPeriod, MacBeaconsPerFrame,
            MacScpMaxTxAttempts, MacCtlReTxTimer, MacMaxCtlReTx};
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
            //MacMinSwitchSearchTime
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //MacMaxPromotionPdu
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //MacPromotionPduTxPeriod
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //MacBeaconsPerFrame
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            //MacScpMaxTxAttempts
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            //MacCtlReTxTimer
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            //MacMaxCtlReTx
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "MacMinSwitchSearchTime", "MacMaxPromotionPdu",
                "MacPromotionPduTxPeriod", "MacBeaconsPerFrame", "MacScpMaxTxAttempts", "MacCtlReTxTimer", "MacMaxCtlReTx" };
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
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                case 8:
                    return DataType.UInt8;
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
                    return MacMinSwitchSearchTime;
                case 3:
                    return MacMaxPromotionPdu;
                case 4:
                    return MacPromotionPduTxPeriod;
                case 5:
                    return MacBeaconsPerFrame;
                case 6:
                    return MacScpMaxTxAttempts;
                case 7:
                    return MacCtlReTxTimer;
                case 8:
                    return MacMaxCtlReTx;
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
                    MacMinSwitchSearchTime = Convert.ToByte(e.Value);
                    break;
                case 3:
                    MacMaxPromotionPdu = Convert.ToByte(e.Value);
                    break;
                case 4:
                    MacPromotionPduTxPeriod = Convert.ToByte(e.Value);
                    break;
                case 5:
                    MacBeaconsPerFrame = Convert.ToByte(e.Value);
                    break;
                case 6:
                    MacScpMaxTxAttempts = Convert.ToByte(e.Value);
                    break;
                case 7:
                    MacCtlReTxTimer = Convert.ToByte(e.Value);
                    break;
                case 8:
                    MacMaxCtlReTx = Convert.ToByte(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            MacMinSwitchSearchTime = (byte)reader.ReadElementContentAsInt("MacMinSwitchSearchTime");
            MacMaxPromotionPdu = (byte)reader.ReadElementContentAsInt("MacMaxPromotionPdu");
            MacPromotionPduTxPeriod = (byte)reader.ReadElementContentAsInt("MacPromotionPduTxPeriod");
            MacBeaconsPerFrame = (byte)reader.ReadElementContentAsInt("MacBeaconsPerFrame");
            MacScpMaxTxAttempts = (byte)reader.ReadElementContentAsInt("MacScpMaxTxAttempts");
            MacCtlReTxTimer = (byte)reader.ReadElementContentAsInt("MacCtlReTxTimer");
            MacMaxCtlReTx = (byte)reader.ReadElementContentAsInt("MacMaxCtlReTx");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("MacMinSwitchSearchTime", MacMinSwitchSearchTime);
            writer.WriteElementString("MacMaxPromotionPdu", MacMaxPromotionPdu);
            writer.WriteElementString("MacPromotionPduTxPeriod", MacPromotionPduTxPeriod);
            writer.WriteElementString("MacBeaconsPerFrame", MacBeaconsPerFrame);
            writer.WriteElementString("MacScpMaxTxAttempts", MacScpMaxTxAttempts);
            writer.WriteElementString("MacCtlReTxTimer", MacCtlReTxTimer);
            writer.WriteElementString("MacMaxCtlReTx", MacMaxCtlReTx);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
