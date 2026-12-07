//
// --------------------------------------------------------------------------
//  Gurux Ltd
//
//
//
// Filename:        $HeadURL$
//
// Version:         $Revision$,
//                  $Date$
//                  $Author$
//
// Copyright (c) Gurux Ltd
//
//---------------------------------------------------------------------------
//
//  DESCRIPTION
//
// This file is a part of Gurux Device Framework.
//
// Gurux Device Framework is Open Source software; you can redistribute it
// and/or modify it under the terms of the GNU General Public License
// as published by the Free Software Foundation; version 2 of the License.
// Gurux Device Framework is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.
// See the GNU General Public License for more details.
//
// More information of Gurux products: https://www.gurux.org
//
// This code is licensed under the GNU General Public License v2.
// Full text may be retrieved at http://www.gnu.org/licenses/gpl-2.0.txt
//---------------------------------------------------------------------------

using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Configures the ISO/IEC 8802-2 LLC layer for unacknowledged connectionless operation.
    /// </summary>
    /// <remarks>COSEM interface class 57, version 0.</remarks>
    public class GXDLMSIec8802LlcType1Setup : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public GXDLMSIec8802LlcType1Setup()
        : this("0.0.27.0.0.255", 0)
        {
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="ln">Logical Name of the object.</param>
        public GXDLMSIec8802LlcType1Setup(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="ln">Logical Name of the object.</param>
        /// <param name="sn">Short Name of the object.</param>
        public GXDLMSIec8802LlcType1Setup(string ln, ushort sn)
        : base(ObjectType.Iec8802LlcType1Setup, ln, sn)
        {
            MaximumOctetsUiPdu = 128;
        }

        /// <summary>
        /// Maximum number of octets in a UI PDU.
        /// </summary>
        [XmlIgnore()]
        public UInt16 MaximumOctetsUiPdu
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, MaximumOctetsUiPdu };
        }

        #region IGXDLMSBase Members

        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = new List<int>();
            //LN is static and read only once.
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                attributes.Add(1);
            }
            //MaximumOctetsUiPdu
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "MaximumOctetsUiPdu" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
        }

        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        int IGXDLMSBase.GetAttributeCount()
        {
            return 2;
        }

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
                    return DataType.UInt16;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            switch (e.Index)
            {
                case 1:
                    return GXCommon.LogicalNameToBytes(LogicalName);
                case 2:
                    return MaximumOctetsUiPdu;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return null;
        }

        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            try
            {
                switch (e.Index)
                {
                    case 1:
                        LogicalName = GXCommon.ToLogicalName(e.Value);
                        break;
                    case 2:
                        MaximumOctetsUiPdu = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                        break;
                    default:
                        e.Error = ErrorCode.ReadWriteDenied;
                        break;
                }
            }
            catch (Exception ex) when (ex is OverflowException or FormatException or InvalidCastException or ArgumentException)
            {
                e.Error = ErrorCode.UnmatchedType;
            }
        }

        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            MaximumOctetsUiPdu = checked((UInt16)reader.ReadElementContentAsInt(nameof(MaximumOctetsUiPdu)));
        }

        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            // Write these fields even when zero so loading can distinguish them from an object saved without values.
            writer.WriteElementString(nameof(MaximumOctetsUiPdu), MaximumOctetsUiPdu.ToString(CultureInfo.InvariantCulture));
        }
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
