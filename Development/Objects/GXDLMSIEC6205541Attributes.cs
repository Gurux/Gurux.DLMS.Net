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
    /// <para>This object exposes the identity and key management settings of a meter that accepts STS payment tokens. It helps a payment system select tokens compatible with that meter.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when commissioning a token payment meter or checking its supply group and key revision before issuing tokens.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSIEC6205541Attributes" />.</para>
    /// <para>COSEM interface class 116.</para>
    /// </remarks>
    public class GXDLMSIEC6205541Attributes : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIEC6205541Attributes" /> class.
        /// </summary>
        public GXDLMSIEC6205541Attributes()
        : this("0.0.19.60.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIEC6205541Attributes" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSIEC6205541Attributes(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSIEC6205541Attributes" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSIEC6205541Attributes(string ln, ushort sn)
        : base(ObjectType.IEC6205541Attributes, ln, sn)
        {
            MeterPan = new GXDLMSMeterPrimaryAccountNumber();
        }

        /// <summary>
        /// <para>Identifies the meter's primary account number using the issuer identifier, decoder reference and check digit. It is set during manufacture.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Meter PAN).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSMeterPrimaryAccountNumber MeterPan
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies what the meter supplies, such as electricity, water, gas or time. Together with the account currency it determines token units.</para>
        /// </summary>
        /// <remarks>
        /// This can be ELECTRICITY, WATER, GAS, or TIME.
        /// <para>COSEM attribute 3 (Commodity).</para>
        /// </remarks>
        public string Commodity
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the supported ways in which tokens can be carried or presented to the meter.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Token carrier types).</para>
        /// </remarks>
        public byte[] TokenCarrierTypes
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the algorithm used to protect payment token information.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Encryption algorithm).</para>
        /// </remarks>
        public byte EncryptionAlgorithm
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the meter's supply group for token key management. Key change tokens can update it.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Supply group code).</para>
        /// </remarks>
        public UInt32 SupplyGroupCode
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the tariff selection used in token key management. It is updated through key change tokens.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Tariff index).</para>
        /// </remarks>
        public byte TariffIndex
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the revision of the token decoding key. It is updated through key change tokens.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Key revision number).</para>
        /// </remarks>
        public byte KeyRevisionNumber
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the type of token decoding key currently used by the meter.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Key type).</para>
        /// </remarks>
        public byte KeyType
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the expiry setting associated with the token decoding key. It is updated through key change tokens.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (Key expiry number).</para>
        /// </remarks>
        public byte KeyExpiryNumber
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows how many tokens the meter supports in a key change sequence.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 11 (Supported key change tokens).</para>
        /// </remarks>
        public byte KctSupported
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Holds the meter's STS conformance certificate number. It can change when firmware is upgraded.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 12 (STS certificate).</para>
        /// </remarks>
        public string StsCertificate
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, MeterPan, Commodity,
                TokenCarrierTypes,EncryptionAlgorithm, SupplyGroupCode,
            TariffIndex, KeyRevisionNumber, KeyType, KeyExpiryNumber,
            KctSupported, StsCertificate};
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
            //MeterPan
            if (all || !IsRead(2))
            {
                attributes.Add(2);
            }
            //Commodity
            if (all || !IsRead(3))
            {
                attributes.Add(3);
            }
            //Token carrier types.
            if (all || !IsRead(4))
            {
                attributes.Add(4);
            }
            //Encryption algorithm.
            if (all || !IsRead(5))
            {
                attributes.Add(5);
            }
            // Supply group code.
            if (all || !CanRead(6))
            {
                attributes.Add(6);
            }
            // Tariff index.
            if (all || !CanRead(7))
            {
                attributes.Add(7);
            }
            // Key revision number.
            if (all || !CanRead(8))
            {
                attributes.Add(8);
            }
            //Key type.
            if (all || !CanRead(9))
            {
                attributes.Add(9);
            }
            //Key expiry number.
            if (all || !CanRead(10))
            {
                attributes.Add(10);
            }
            // Kct supported.
            if (all || !base.IsRead(11))
            {
                attributes.Add(11);
            }
            //Sts sertificate.
            if (all || !base.IsRead(12))
            {
                attributes.Add(12);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(),
            "MeterPan", "Commodity", "TokenCarrierTypes",
                "EncryptionAlgorithm", "SupplyGroupCode",
                "TariffIndex", "KeyRevisionNumber", "KeyType", "KeyExpiryNumber",
                "KctSupported", "StsCertificate"};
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
            return 12;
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
                    return DataType.Structure;
                case 3:
                case 12:
                    return DataType.String;
                case 4:
                    return DataType.Array;
                case 5:
                case 7:
                case 8:
                case 9:
                case 10:
                case 11:
                    return DataType.UInt8;
                case 6:
                    return DataType.UInt32;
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
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8(DataType.Structure);
                        data.SetUInt8(3);
                        GXCommon.SetData(settings, data, DataType.UInt32, MeterPan.IssuerId);
                        GXCommon.SetData(settings, data, DataType.UInt64, MeterPan.DecoderReferenceNumber);
                        GXCommon.SetData(settings, data, DataType.UInt8, MeterPan.PanCheckDigit);
                        return data.Array();
                    }
                case 3:
                    return Commodity;
                case 4:
                    {
                        GXByteBuffer data = new GXByteBuffer();
                        data.SetUInt8((byte)DataType.Array);
                        if (TokenCarrierTypes == null)
                        {
                            //Object count is zero.
                            data.SetUInt8(0);
                        }
                        else
                        {
                            GXCommon.SetObjectCount(TokenCarrierTypes.Length, data);
                            foreach (byte it in TokenCarrierTypes)
                            {
                                GXCommon.SetData(settings, data, DataType.UInt8, it);
                            }
                        }
                        return data.Array();
                    }
                case 5:
                    return EncryptionAlgorithm;
                case 6:
                    return SupplyGroupCode;
                case 7:
                    return TariffIndex;
                case 8:
                    return KeyRevisionNumber;
                case 9:
                    return KeyType;
                case 10:
                    return KeyExpiryNumber;
                case 11:
                    return KctSupported;
                case 12:
                    return StsCertificate;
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
                    {
                        if (e.Value is GXStructure s)
                        {
                            MeterPan.IssuerId = (UInt32)s[0];
                            MeterPan.DecoderReferenceNumber = (UInt64)s[1];
                            MeterPan.PanCheckDigit = (byte)s[2];
                        }
                    }
                    break;
                case 3:
                    Commodity = (string)e.Value;
                    break;
                case 4:
                    {
                        List<byte> data = new List<byte>();
                        if (e.Value is List<object>)
                        {
                            foreach (object it in (List<object>)e.Value)
                            {
                                data.Add((byte)it);
                            }
                        }
                        TokenCarrierTypes = data.ToArray();
                    }
                    break;
                case 5:
                    EncryptionAlgorithm = (byte)e.Value;
                    break;
                case 6:
                    SupplyGroupCode = (UInt32)e.Value;
                    break;
                case 7:
                    TariffIndex = (byte)e.Value;
                    break;
                case 8:
                    KeyRevisionNumber = (byte)e.Value;
                    break;
                case 9:
                    KeyType = (byte)e.Value;
                    break;
                case 10:
                    KeyExpiryNumber = (byte)e.Value;
                    break;
                case 11:
                    KctSupported = (byte)e.Value;
                    break;
                case 12:
                    StsCertificate = (string)e.Value;
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            MeterPan.IssuerId = (UInt32)reader.ReadElementContentAsULong("IssuerId");
            MeterPan.DecoderReferenceNumber = reader.ReadElementContentAsULong("DecoderReferenceNumber");
            MeterPan.PanCheckDigit = (byte)reader.ReadElementContentAsInt("PanCheckDigit");
            Commodity = reader.ReadElementContentAsString("Commodity");
            List<byte> list = new List<byte>();
            if (reader.IsStartElement("TokenCarrierTypes", true))
            {
                while (reader.IsStartElement("Value", false))
                {
                    list.Add((byte)reader.ReadElementContentAsInt("Value"));
                }
                reader.ReadEndElement("TokenCarrierTypes");
            }
            TokenCarrierTypes = list.ToArray();
            EncryptionAlgorithm = (byte)reader.ReadElementContentAsInt("EncryptionAlgorithm");
            SupplyGroupCode = (UInt32)reader.ReadElementContentAsULong("SupplyGroupCode");
            TariffIndex = (byte)reader.ReadElementContentAsULong("TariffIndex");
            KeyRevisionNumber = (byte)reader.ReadElementContentAsULong("KeyRevisionNumber");
            KeyType = (byte)reader.ReadElementContentAsULong("KeyType");
            KeyExpiryNumber = (byte)reader.ReadElementContentAsULong("KeyExpiryNumber");
            KctSupported = (byte)reader.ReadElementContentAsULong("KctSupported");
            StsCertificate = reader.ReadElementContentAsString("StsCertificate");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("IssuerId", MeterPan.IssuerId);
            writer.WriteElementString("DecoderReferenceNumber", MeterPan.DecoderReferenceNumber);
            writer.WriteElementString("PanCheckDigit", MeterPan.PanCheckDigit);
            writer.WriteElementString("Commodity", Commodity);
            writer.WriteStartElement("TokenCarrierTypes");
            if (TokenCarrierTypes != null)
            {
                foreach (byte it in TokenCarrierTypes)
                {
                    writer.WriteElementString("Value", Convert.ToString(it));
                }
            }
            writer.WriteEndElement();
            writer.WriteElementString("EncryptionAlgorithm", EncryptionAlgorithm);
            writer.WriteElementString("SupplyGroupCode", SupplyGroupCode);
            writer.WriteElementString("TariffIndex", TariffIndex);
            writer.WriteElementString("KeyRevisionNumber", KeyRevisionNumber);
            writer.WriteElementString("KeyType", KeyType);
            writer.WriteElementString("KeyExpiryNumber", KeyExpiryNumber);
            writer.WriteElementString("KctSupported", KctSupported);
            writer.WriteElementString("StsCertificate", StsCertificate);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
