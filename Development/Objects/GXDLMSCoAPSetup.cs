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
    /// <para>This object configures the CoAP layer used to carry meter communication over UDP. It controls acknowledgements, retries, message concurrency and wrapper details.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when configuring a CoAP endpoint or adjusting retry timing for a network with long delays.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCoAPSetup" />.</para>
    /// <para>COSEM interface class 152.</para>
    /// </remarks>
    public class GXDLMSCoAPSetup : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCoAPSetup" /> class.
        /// </summary>
        public GXDLMSCoAPSetup()
        : this("0.0.25.16.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCoAPSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSCoAPSetup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCoAPSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSCoAPSetup(string ln, ushort sn)
        : base(ObjectType.CoAPSetup, ln, sn)
        {
        }

        /// <summary>
        /// <para>Identifies the TCP-UDP setup object providing the underlying UDP endpoint and port.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (UDP reference).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSTcpUdpSetup UdpReference
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the minimum initial wait for acknowledgement of a confirmable message, in milliseconds.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Acknowledgement timeout).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 AckTimeout
        {
            get;
            set;
        }


        /// <summary>
        /// <para>Sets the random variation applied to the initial acknowledgement timeout. The stored factor is expressed in hundredths.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Acknowledgement random factor).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 AckRandomFactor
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits how many times a confirmable message can be sent again without acknowledgement.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Maximum retransmissions).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 MaxRetransmit
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits the number of requests that may remain outstanding at the same time.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (NStart).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 NStart
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how long, in milliseconds, to wait for an application response before sending a separate acknowledgement.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Delayed acknowledgement timeout).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 DelayAckTimeout

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the factor that increases the delay between successive retransmissions. The stored factor is expressed in hundredths.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Exponential backoff).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 ExponentialBackOff

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Limits the average number of bytes per second sent to an endpoint that does not respond.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Probing rate).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 ProbingRate

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the resource path used by the meter communication wrapper.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (CoAP URI path).</para>
        /// </remarks>
        [XmlIgnore()]
        public string CoAPUriPath

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Selects support for reliable operation, unreliable operation or both.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 11 (Transport mode).</para>
        /// </remarks>
        [XmlIgnore()]
        public TransportMode TransportMode
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the version of the CoAP wrapper used for meter messages.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 12 (Wrapper version).</para>
        /// </remarks>
        [XmlIgnore()]
        public object WrapperVersion

        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets the number of bytes used for CoAP client tokens that match responses to requests.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 13 (Token length).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte TokenLength
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName,
                UdpReference,
                AckTimeout,
                AckRandomFactor,
                MaxRetransmit,
                NStart,
                DelayAckTimeout,
                ExponentialBackOff,
                ProbingRate,
                CoAPUriPath,
                TransportMode,
                WrapperVersion,
                TokenLength };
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
            // UdpReference,
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            // AckTimeout
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            // AckRandomFactor
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            // MaxRetransmit
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }
            // NStart
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }
            // DelayAckTimeout
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }
            // ExponentialBackOff
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            // ProbingRate
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }
            // CoAPUriPath
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            // TransportMode
            if (all || CanRead(11))
            {
                attributes.Add(11);
            }
            // WrapperVersion
            if (all || CanRead(12))
            {
                attributes.Add(12);
            }
            // TokenLength
            if (all || CanRead(13))
            {
                attributes.Add(13);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(),
                "Value",
                "UdpReference",
                "AckTimeout",
                "AckRandomFactor",
                "MaxRetransmit",
                "NStart",
                "DelayAckTimeout",
                "ExponentialBackOff",
                "ProbingRate",
                "CoAPUriPath",
                "TransportMode",
                "WrapperVersion",
                "TokenLength"};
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
            return 13;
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
                case 2:
                case 10:
                    return DataType.OctetString;
                case 3:
                case 4:
                case 5:
                case 6:
                case 7:
                case 8:
                case 9:
                    return DataType.UInt16;
                case 11:
                    return DataType.Enum;
                case 12:
                    DataType dt = base.GetDataType(index);
                    if (dt == DataType.None && WrapperVersion != null)
                    {
                        dt = GXCommon.GetDLMSDataType(WrapperVersion.GetType());
                    }
                    return dt;
                case 13:
                    return DataType.UInt8;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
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
                    if (UdpReference != null)
                    {
                        ret = GXCommon.LogicalNameToBytes(UdpReference.LogicalName);
                    }
                    else
                    {
                        ret = null;
                    }
                    break;
                case 3:
                    ret = AckTimeout;
                    break;
                case 4:
                    ret = AckRandomFactor;
                    break;
                case 5:
                    ret = MaxRetransmit;
                    break;
                case 6:
                    ret = NStart;
                    break;
                case 7:
                    ret = DelayAckTimeout;
                    break;
                case 8:
                    ret = ExponentialBackOff;
                    break;
                case 9:
                    ret = ProbingRate;
                    break;
                case 10:
                    ret = ASCIIEncoding.ASCII.GetBytes(CoAPUriPath ?? string.Empty);
                    break;
                case 11:
                    ret = TransportMode;
                    break;
                case 12:
                    ret = WrapperVersion;
                    break;
                case 13:
                    ret = TokenLength;
                    break;
                default:
                    ret = null;
                    e.Error = ErrorCode.ReadWriteDenied;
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
                    {
                        UdpReference = null;
                        string ln = GXCommon.ToLogicalName(e.Value);
                        UdpReference = (GXDLMSTcpUdpSetup)settings.Objects.FindByLN(ObjectType.TcpUdpSetup, ln);
                        if (UdpReference == null)
                        {
                            UdpReference = new GXDLMSTcpUdpSetup(ln);
                        }
                    }
                    break;
                case 3:
                    AckTimeout = Convert.ToUInt16(e.Value);
                    break;
                case 4:
                    AckRandomFactor = Convert.ToUInt16(e.Value);
                    break;
                case 5:
                    MaxRetransmit = Convert.ToUInt16(e.Value);
                    break;
                case 6:
                    NStart = Convert.ToUInt16(e.Value);
                    break;
                case 7:
                    DelayAckTimeout = Convert.ToUInt16(e.Value);
                    break;
                case 8:
                    ExponentialBackOff = Convert.ToUInt16(e.Value);
                    break;
                case 9:
                    ProbingRate = Convert.ToUInt16(e.Value);
                    break;
                case 10:
                    CoAPUriPath = ASCIIEncoding.ASCII.GetString((byte[])e.Value);
                    break;
                case 11:
                    TransportMode = (TransportMode)Convert.ToByte(e.Value);
                    break;
                case 12:
                    WrapperVersion = e.Value;
                    break;
                case 13:
                    TokenLength = Convert.ToByte(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            UdpReference = null;
            string ln = reader.ReadElementContentAsString("UdpReference");
            if (!string.IsNullOrEmpty(ln))
            {
                UdpReference = (GXDLMSTcpUdpSetup)reader.Objects.FindByLN(ObjectType.TcpUdpSetup, ln);
                if (UdpReference == null)
                {
                    UdpReference = new GXDLMSTcpUdpSetup(ln);
                }
            }
            AckTimeout = (UInt16)reader.ReadElementContentAsInt("AckTimeout");
            AckRandomFactor = (UInt16)reader.ReadElementContentAsInt("AckRandomFactor");
            MaxRetransmit = (UInt16)reader.ReadElementContentAsInt("MaxRetransmit");
            NStart = (UInt16)reader.ReadElementContentAsInt("NStart");
            DelayAckTimeout = (UInt16)reader.ReadElementContentAsInt("DelayAckTimeout");
            ExponentialBackOff = (UInt16)reader.ReadElementContentAsInt("ExponentialBackOff");
            ProbingRate = (UInt16)reader.ReadElementContentAsInt("ProbingRate");
            CoAPUriPath = reader.ReadElementContentAsString("CoAPUriPath");
            TransportMode = (TransportMode)reader.ReadElementContentAsInt("TransportMode");
            WrapperVersion = reader.ReadElementContentAsObject("WrapperVersion", null, this, 12);
            TokenLength = (byte)reader.ReadElementContentAsInt("TokenLength");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            if (UdpReference != null)
            {
                writer.WriteElementString("UdpReference", UdpReference.LogicalName);
            }
            writer.WriteElementString("AckTimeout", AckTimeout);
            writer.WriteElementString("AckRandomFactor", AckRandomFactor);
            writer.WriteElementString("MaxRetransmit", MaxRetransmit);
            writer.WriteElementString("NStart", NStart);
            writer.WriteElementString("DelayAckTimeout", DelayAckTimeout);
            writer.WriteElementString("ExponentialBackOff", ExponentialBackOff);
            writer.WriteElementString("ProbingRate", ProbingRate);
            writer.WriteElementString("CoAPUriPath", CoAPUriPath);
            writer.WriteElementString("TransportMode", (int)TransportMode);
            writer.WriteElementObject("WrapperVersion", WrapperVersion);
            writer.WriteElementString("TokenLength", TokenLength);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
            if (UdpReference != null)
            {
                GXDLMSTcpUdpSetup target = (GXDLMSTcpUdpSetup)reader.Objects.FindByLN(ObjectType.TcpUdpSetup,
                    UdpReference.LogicalName);
                if (target != null && target != UdpReference)
                {
                    UdpReference = target;
                }
            }
        }
        #endregion
    }
}

