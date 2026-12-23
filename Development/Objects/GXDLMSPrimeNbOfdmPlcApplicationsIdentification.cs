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

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>Identifies the vendor, product and firmware of a PRIME power line communication implementation.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>For example, record the firmware revision before checking whether a group of meters needs a modem update.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSPrimeNbOfdmPlcApplicationsIdentification" />.</para>
    /// <para>COSEM interface class 86.</para>
    /// </remarks>
    public class GXDLMSPrimeNbOfdmPlcApplicationsIdentification : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcApplicationsIdentification" /> class.
        /// </summary>
        public GXDLMSPrimeNbOfdmPlcApplicationsIdentification()
        : this("0.0.28.7.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcApplicationsIdentification" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSPrimeNbOfdmPlcApplicationsIdentification(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSPrimeNbOfdmPlcApplicationsIdentification" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSPrimeNbOfdmPlcApplicationsIdentification(string ln, ushort sn)
        : base(ObjectType.PrimeNbOfdmPlcApplicationsIdentification, ln, sn)
        {
        }

        /// <summary>
        /// <para>Contains the firmware version of the PRIME implementation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (FirmwareVersion).</para>
        /// </remarks>
        [XmlIgnore()]
        public string FirmwareVersion
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the vendor of the PRIME implementation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (VendorId).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 VendorId
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the product within that vendor's product range.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (ProductId).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 ProductId
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, FirmwareVersion, VendorId, ProductId };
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
            //FirmwareVersion
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //VendorId
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }
            //ProductId
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "FirmwareVersion", "VendorId", "ProductId" };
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
            switch (index)
            {
                case 1:
                case 2:
                    return DataType.OctetString;
                case 3:
                case 4:
                    return DataType.UInt16;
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
                    if (FirmwareVersion != null)
                    {
                        return ASCIIEncoding.ASCII.GetBytes(FirmwareVersion);
                    }
                    break;
                case 3:
                    return VendorId;
                case 4:
                    return ProductId;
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
                    FirmwareVersion = ASCIIEncoding.ASCII.GetString((byte[])e.Value);
                    break;
                case 3:
                    VendorId = Convert.ToUInt16(e.Value);
                    break;
                case 4:
                    ProductId = Convert.ToUInt16(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            FirmwareVersion = reader.ReadElementContentAsString("FirmwareVersion");
            VendorId = (UInt16)reader.ReadElementContentAsInt("VendorId");
            ProductId = (UInt16)reader.ReadElementContentAsInt("ProductId");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("FirmwareVersion", FirmwareVersion);
            writer.WriteElementString("VendorId", VendorId);
            writer.WriteElementString("ProductId", ProductId);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
