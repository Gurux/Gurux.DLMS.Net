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

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>This object holds the settings a cellular modem needs to obtain a GPRS packet data connection. It includes the mobile network access point and requested service characteristics.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when provisioning a meter's SIM and mobile data service for communication with a collection system.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSGprsSetup" />.</para>
    /// <para>COSEM interface class 45.</para>
    /// </remarks>
    public class GXDLMSGprsSetup : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSGprsSetup" /> class.
        /// </summary>
        public GXDLMSGprsSetup()
        : this("0.0.25.4.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSGprsSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSGprsSetup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSGprsSetup" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSGprsSetup(string ln, ushort sn)
        : base(ObjectType.GprsSetup, ln, sn)
        {
            DefaultQualityOfService = new GXDLMSQosElement();
            RequestedQualityOfService = new GXDLMSQosElement();
        }

        /// <summary>
        /// <para>Sets the access point name used to reach the mobile packet data network.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (APN).</para>
        /// </remarks>
        [XmlIgnore()]
        public string APN
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Holds the SIM personal identification number needed by the modem.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (PIN code).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 PINCode
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the default quality-of-service parameters for the GPRS connection.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Default and requested quality of service).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSQosElement DefaultQualityOfService
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the quality-of-service parameters requested for the GPRS connection.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Default and requested quality of service).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSQosElement RequestedQualityOfService
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, APN, PINCode,
                              new object[] { DefaultQualityOfService, RequestedQualityOfService }
                            };
        }

        #region IGXDLMSBase Members


        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        public override DataType GetUIDataType(int index)
        {
            if (index == 2)
            {
                return DataType.String;
            }
            return base.GetUIDataType(index);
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
            //APN
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            //PINCode
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //DefaultQualityOfService + RequestedQualityOfService
            if (all || !base.IsRead(4))
            {
                attributes.Add(4);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             "APN", "PIN Code",
                             "Default Quality Of Service and Requested Quality Of Service"
                            };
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
            return 4;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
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
                return DataType.UInt16;
            }
            if (index == 4)
            {
                return DataType.Array;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                return GXCommon.LogicalNameToBytes(LogicalName);
            }
            if (e.Index == 2)
            {
                if (APN != null)
                {
                    return ASCIIEncoding.ASCII.GetBytes(APN);
                }
                return null;
            }
            if (e.Index == 3)
            {
                return PINCode;
            }
            if (e.Index == 4)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                //Add count
                data.SetUInt8((byte)2);
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8((byte)5);
                if (DefaultQualityOfService != null)
                {
                    GXCommon.SetData(settings, data, DataType.UInt8, DefaultQualityOfService.Precedence);
                    GXCommon.SetData(settings, data, DataType.UInt8, DefaultQualityOfService.Delay);
                    GXCommon.SetData(settings, data, DataType.UInt8, DefaultQualityOfService.Reliability);
                    GXCommon.SetData(settings, data, DataType.UInt8, DefaultQualityOfService.PeakThroughput);
                    GXCommon.SetData(settings, data, DataType.UInt8, DefaultQualityOfService.MeanThroughput);
                }
                else
                {
                    GXCommon.SetData(settings, data, DataType.UInt8, 0);
                    GXCommon.SetData(settings, data, DataType.UInt8, 0);
                    GXCommon.SetData(settings, data, DataType.UInt8, 0);
                    GXCommon.SetData(settings, data, DataType.UInt8, 0);
                    GXCommon.SetData(settings, data, DataType.UInt8, 0);
                }
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8((byte)5);
                if (RequestedQualityOfService != null)
                {
                    GXCommon.SetData(settings, data, DataType.UInt8, RequestedQualityOfService.Precedence);
                    GXCommon.SetData(settings, data, DataType.UInt8, RequestedQualityOfService.Delay);
                    GXCommon.SetData(settings, data, DataType.UInt8, RequestedQualityOfService.Reliability);
                    GXCommon.SetData(settings, data, DataType.UInt8, RequestedQualityOfService.PeakThroughput);
                    GXCommon.SetData(settings, data, DataType.UInt8, RequestedQualityOfService.MeanThroughput);
                }
                else
                {
                    GXCommon.SetData(settings, data, DataType.UInt8, 0);
                    GXCommon.SetData(settings, data, DataType.UInt8, 0);
                    GXCommon.SetData(settings, data, DataType.UInt8, 0);
                    GXCommon.SetData(settings, data, DataType.UInt8, 0);
                    GXCommon.SetData(settings, data, DataType.UInt8, 0);
                }
                return data.Array();
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                LogicalName = GXCommon.ToLogicalName(e.Value);
            }
            else if (e.Index == 2)
            {
                if (e.Value is string)
                {
                    APN = e.Value.ToString();
                }
                else
                {
                    APN = ASCIIEncoding.ASCII.GetString((byte[])e.Value);
                }
            }
            else if (e.Index == 3)
            {
                PINCode = Convert.ToUInt16(e.Value);
            }
            else if (e.Index == 4)
            {
                DefaultQualityOfService.Precedence = DefaultQualityOfService.Delay = DefaultQualityOfService.Reliability = DefaultQualityOfService.PeakThroughput = DefaultQualityOfService.MeanThroughput = 0;
                RequestedQualityOfService.Precedence = RequestedQualityOfService.Delay = RequestedQualityOfService.Reliability = RequestedQualityOfService.PeakThroughput = RequestedQualityOfService.MeanThroughput = 0;
                if (e.Value != null)
                {
                    List<object> tmp, t;
                    if (e.Value is List<object>)
                    {
                        tmp = (List<object>)e.Value;
                    }
                    else
                    {
                        tmp = new List<object>((object[])e.Value);
                    }
                    if (tmp[0] is List<object>)
                    {
                        t = (List<object>)tmp[0];
                    }
                    else
                    {
                        t = new List<object>((object[])tmp[0]);
                    }
                    DefaultQualityOfService.Precedence = Convert.ToByte(t[0]);
                    DefaultQualityOfService.Delay = Convert.ToByte(t[1]);
                    DefaultQualityOfService.Reliability = Convert.ToByte(t[2]);
                    DefaultQualityOfService.PeakThroughput = Convert.ToByte(t[3]);
                    DefaultQualityOfService.MeanThroughput = Convert.ToByte(t[4]);
                    if (tmp[1] is List<object>)
                    {
                        t = (List<object>)tmp[1];
                    }
                    else
                    {
                        t = new List<object>((object[])tmp[1]);
                    }
                    RequestedQualityOfService.Precedence = Convert.ToByte(t[0]);
                    RequestedQualityOfService.Delay = Convert.ToByte(t[1]);
                    RequestedQualityOfService.Reliability = Convert.ToByte(t[2]);
                    RequestedQualityOfService.PeakThroughput = Convert.ToByte(t[3]);
                    RequestedQualityOfService.MeanThroughput = Convert.ToByte(t[4]);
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
            APN = reader.ReadElementContentAsString("APN");
            PINCode = (UInt16)reader.ReadElementContentAsInt("PINCode");
            if (reader.IsStartElement("DefaultQualityOfService", true))
            {
                DefaultQualityOfService.Precedence = (byte)reader.ReadElementContentAsInt("Precedence");
                DefaultQualityOfService.Delay = (byte)reader.ReadElementContentAsInt("Delay");
                DefaultQualityOfService.Reliability = (byte)reader.ReadElementContentAsInt("Reliability");
                DefaultQualityOfService.PeakThroughput = (byte)reader.ReadElementContentAsInt("PeakThroughput");
                DefaultQualityOfService.MeanThroughput = (byte)reader.ReadElementContentAsInt("MeanThroughput");
                reader.ReadEndElement("DefaultQualityOfService");
            }
            if (reader.IsStartElement("RequestedQualityOfService", true))
            {
                RequestedQualityOfService.Precedence = (byte)reader.ReadElementContentAsInt("Precedence");
                RequestedQualityOfService.Delay = (byte)reader.ReadElementContentAsInt("Delay");
                RequestedQualityOfService.Reliability = (byte)reader.ReadElementContentAsInt("Reliability");
                RequestedQualityOfService.PeakThroughput = (byte)reader.ReadElementContentAsInt("PeakThroughput");
                RequestedQualityOfService.MeanThroughput = (byte)reader.ReadElementContentAsInt("MeanThroughput");
                reader.ReadEndElement("DefaultQualityOfService");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("APN", APN);
            writer.WriteElementString("PINCode", PINCode);
            writer.WriteStartElement("DefaultQualityOfService");
            if (DefaultQualityOfService != null)
            {
                writer.WriteElementString("Precedence", DefaultQualityOfService.Precedence);
                writer.WriteElementString("Delay", DefaultQualityOfService.Delay);
                writer.WriteElementString("Reliability", DefaultQualityOfService.Reliability);
                writer.WriteElementString("PeakThroughput", DefaultQualityOfService.PeakThroughput);
                writer.WriteElementString("MeanThroughput", DefaultQualityOfService.MeanThroughput);
            }
            writer.WriteEndElement();
            writer.WriteStartElement("RequestedQualityOfService");
            if (RequestedQualityOfService != null)
            {
                writer.WriteElementString("Precedence", RequestedQualityOfService.Precedence);
                writer.WriteElementString("Delay", RequestedQualityOfService.Delay);
                writer.WriteElementString("Reliability", RequestedQualityOfService.Reliability);
                writer.WriteElementString("PeakThroughput", RequestedQualityOfService.PeakThroughput);
                writer.WriteElementString("MeanThroughput", RequestedQualityOfService.MeanThroughput);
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
