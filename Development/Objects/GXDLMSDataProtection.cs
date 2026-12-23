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
    /// <para>Data protection applies security to a selected group of object attributes. It allows those values to be exchanged as a protected payload.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when a group of readings or settings must retain protection while passing through an intermediate system.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSDataProtection" />.</para>
    /// <para>COSEM interface class 30.</para>
    /// </remarks>
    public class GXDLMSDataProtection : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDataProtection" /> class.
        /// </summary>
        public GXDLMSDataProtection()
        : this("0.0.43.2.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDataProtection" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSDataProtection(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDataProtection" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSDataProtection(string ln, ushort sn)
        : base(ObjectType.DataProtection, ln, sn)
        {
            Objects = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
            GetParameters = new List<GXDLMSDataProtectionParameter>();
            SetParameters = new List<GXDLMSDataProtectionParameter>();
        }

        /// <summary>
        /// <para>Contains the protected payload. Reading captures and protects the configured attributes; writing verifies the payload before applying its values.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Buffer).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] Buffer
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the objects, attributes and optional selections included in the protected exchange.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Object list).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> Objects
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the security and key parameters used to protect data returned by a read.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Get parameters).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXDLMSDataProtectionParameter> GetParameters
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the security and key parameters used to verify and process written data.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Set parameters).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXDLMSDataProtectionParameter> SetParameters
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Specifies the protection required for protected reads, writes and method requests.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Required protection).</para>
        /// </remarks>
        [XmlIgnore()]
        public RequiredProtection RequiredProtection
        {
            get;
            set;
        }

        /// <summary>
        /// Get protected attributes.
        /// </summary>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>No value is returned because this operation is not implemented.</returns>
        /// <param name="objects">The DLMS objects whose attributes or methods are to be protected.</param>
        /// <param name="parameters">The protection settings and key information for the requested operation.</param>
        /// <exception cref="NotImplementedException">This operation is not implemented.</exception>
        public byte[][] GetProtectedAttributes(GXDLMSClient client, List<GXDLMSObject> objects, List<GXDLMSDataProtectionParameter> parameters)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Parse Get protected attributes response.
        /// </summary>
        /// <param name="data">Received data from the meter.</param>
        /// <param name="objects">The DLMS objects whose attributes or methods are to be protected.</param>
        /// <param name="parameters">The protection settings and key information for the requested operation.</param>
        /// <exception cref="NotImplementedException">This operation is not implemented.</exception>
        public void ParseGetProtectedAttributes(byte[] data, List<GXDLMSObject> objects, List<GXDLMSDataProtectionParameter> parameters)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Set protected attributes.
        /// </summary>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>No value is returned because this operation is not implemented.</returns>
        /// <param name="objects">The DLMS objects whose attributes or methods are to be protected.</param>
        /// <param name="parameters">The protection settings and key information for the requested operation.</param>
        /// <param name="attributes">The encoded attribute values or method arguments to protect.</param>
        /// <exception cref="NotImplementedException">This operation is not implemented.</exception>
        public byte[][] SetProtectedAttributes(GXDLMSClient client, List<GXDLMSObject> objects, List<GXDLMSDataProtectionParameter> parameters, byte[] attributes)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Invokes a method using data protection.
        /// </summary>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>No value is returned because this operation is not implemented.</returns>
        /// <param name="objects">The DLMS objects whose attributes or methods are to be protected.</param>
        /// <param name="parameters">The protection settings and key information for the requested operation.</param>
        /// <param name="attributes">The encoded attribute values or method arguments to protect.</param>
        /// <exception cref="NotImplementedException">This operation is not implemented.</exception>
        public byte[][] InvokeProtectedMethod(GXDLMSClient client, List<GXDLMSObject> objects, List<GXDLMSDataProtectionParameter> parameters, byte[] attributes)
        {
            throw new NotImplementedException();
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Buffer, Objects, GetParameters, SetParameters, RequiredProtection };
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
            //Buffer
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }
            //Objects
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //GetParameters
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }
            //SetParameters
            if (all || !base.IsRead(5))
            {
                attributes.Add(5);
            }
            //RequiredProtection
            if (all || !base.IsRead(6))
            {
                attributes.Add(6);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(),
                "Buffer",
                "Object list",
                "Get parameters",
                "Set parameters",
                "Required protection"};
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "GetProtectedAttributes", "SetProtectedAttributes", "InvokeProtectedMethod" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 6;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 3;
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
                case 5:
                    return DataType.Array;
                case 6:
                    return DataType.Enum;
                default:
                    throw new ArgumentException("GetDataType failed. Invalid attribute index.");
            }
        }

        /// <summary>
        /// Encodes the selected data-protection parameter structures as a DLMS array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        /// <returns>The DLMS-encoded array of protection parameter structures.</returns>
        private static byte[] GetProtectionParameters(GXDLMSSettings settings, List<GXDLMSDataProtectionParameter> list)
        {
            GXByteBuffer buff = new GXByteBuffer();
            buff.SetUInt8(DataType.Array);
            if (list == null)
            {
                GXCommon.SetObjectCount(0, buff);
            }
            else
            {
                GXCommon.SetObjectCount(list.Count, buff);
                foreach (var it in list)
                {
                    buff.SetUInt8(DataType.Structure);
                    buff.SetUInt8(2);
                    GXCommon.SetData(settings, buff, DataType.Enum, it.ProtectionType);
                    buff.SetUInt8(DataType.Structure);
                    buff.SetUInt8(5);
                    GXCommon.SetData(settings, buff, DataType.OctetString, it.TransactionId);
                    GXCommon.SetData(settings, buff, DataType.OctetString, it.OriginatorSystemTitle);
                    GXCommon.SetData(settings, buff, DataType.OctetString, it.RecipientSystemTitle);
                    GXCommon.SetData(settings, buff, DataType.OctetString, it.OtherInformation);
                    buff.SetUInt8(DataType.Structure);
                    buff.SetUInt8(2);
                    GXCommon.SetData(settings, buff, DataType.Enum, it.KeyInfo.DataProtectionKeyType);
                    if (it.KeyInfo.DataProtectionKeyType == DataProtectionKeyType.Identified)
                    {
                        // Identified key options are the enum CHOICE itself.
                        GXCommon.SetData(settings, buff, DataType.Enum, it.KeyInfo.IdentifiedKey.KeyType);
                    }
                    else if (it.KeyInfo.DataProtectionKeyType == DataProtectionKeyType.Wrapped)
                    {
                        buff.SetUInt8(DataType.Structure);
                        buff.SetUInt8(2);
                        GXCommon.SetData(settings, buff, DataType.Enum, it.KeyInfo.WrappedKey.KeyType);
                        GXCommon.SetData(settings, buff, DataType.OctetString, it.KeyInfo.WrappedKey.Key);
                    }
                    else if (it.KeyInfo.DataProtectionKeyType == DataProtectionKeyType.Agreed)
                    {
                        buff.SetUInt8(DataType.Structure);
                        buff.SetUInt8(2);
                        GXCommon.SetData(settings, buff, DataType.OctetString, it.KeyInfo.AgreedKey.Parameters);
                        GXCommon.SetData(settings, buff, DataType.OctetString, it.KeyInfo.AgreedKey.Data);
                    }
                }
            }
            return buff.Array();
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
                    ret = Buffer;
                    break;
                case 3:
                    ret = GetObjectList(settings);
                    break;
                case 4:
                    ret = GetProtectionParameters(settings, GetParameters);
                    break;
                case 5:
                    ret = GetProtectionParameters(settings, SetParameters);
                    break;
                case 6:
                    ret = RequiredProtection;
                    break;
                default:
                    ret = null;
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return ret;
        }

        /// <summary>
        /// Encodes the protected-object capture descriptors as a DLMS array.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <returns>The DLMS-encoded array of object capture descriptors.</returns>
        private byte[] GetObjectList(GXDLMSSettings settings)
        {
            GXByteBuffer buff = new GXByteBuffer();
            buff.SetUInt8(DataType.Array);
            GXCommon.SetObjectCount(Objects.Count, buff);
            foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in Objects)
            {
                buff.SetUInt8(DataType.Structure);
                buff.SetUInt8(5);
                GXCommon.SetData(settings, buff, DataType.UInt16, it.Key.ObjectType);
                GXCommon.SetData(settings, buff, DataType.OctetString, GXCommon.LogicalNameToBytes(it.Key.LogicalName));
                GXCommon.SetData(settings, buff, DataType.Int8, it.Value.AttributeIndex);
                GXCommon.SetData(settings, buff, DataType.UInt16, it.Value.DataIndex);
                //restriction_element
                buff.SetUInt8(DataType.Structure);
                buff.SetUInt8(2);
                GXCommon.SetData(settings, buff, DataType.Enum, it.Value.Restriction.Type);
                switch (it.Value.Restriction.Type)
                {
                    case RestrictionType.None:
                        GXCommon.SetData(settings, buff, DataType.None, null);
                        break;
                    case RestrictionType.Date:
                        buff.SetUInt8(DataType.Structure);
                        buff.SetUInt8(2);
                        GXCommon.SetData(settings, buff, DataType.OctetString, it.Value.Restriction.From);
                        GXCommon.SetData(settings, buff, DataType.OctetString, it.Value.Restriction.To);
                        break;
                    case RestrictionType.Entry:
                        buff.SetUInt8(DataType.Structure);
                        buff.SetUInt8(2);
                        GXCommon.SetData(settings, buff, DataType.UInt32, it.Value.Restriction.From);
                        GXCommon.SetData(settings, buff, DataType.UInt32, it.Value.Restriction.To);
                        break;
                }
            }
            return buff.Array();
        }

        /// <summary>
        /// Resolves decoded object descriptors and updates the protected-object list.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void SetObjects(GXDLMSSettings settings, ValueEventArgs e)
        {
            Objects.Clear();
            if (e.Value != null)
            {
                foreach (GXStructure it in (GXArray)e.Value)
                {
                    ObjectType type = (ObjectType)Convert.ToUInt16(it[0]);
                    string ln = GXCommon.ToLogicalName(it[1]);
                    GXDLMSObject obj = settings.Objects.FindByLN(type, ln);
                    if (obj == null)
                    {
                        obj = GXDLMSClient.CreateObject(type);
                        obj.LogicalName = ln;
                    }
                    GXDLMSCaptureObject co = new GXDLMSCaptureObject(Convert.ToInt32(it[2]), Convert.ToInt32(it[3]));
                    Objects.Add(new GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>(obj, co));
                    GXStructure restriction = (GXStructure)it[4];
                    co.Restriction.Type = (RestrictionType)Convert.ToInt32(restriction[0]);
                    switch (co.Restriction.Type)
                    {
                        case RestrictionType.None:
                            break;
                        case RestrictionType.Date:
                            {
                                if (restriction[1] is GXStructure s1)
                                {
                                    if (s1[0] is byte[] from)
                                    {
                                        co.Restriction.From = (GXDateTime)GXDLMSClient.ChangeType(from, DataType.DateTime, settings.UseUtc2NormalTime); ;
                                    }
                                    else
                                    {
                                        co.Restriction.From = s1[0];
                                    }
                                    if (s1[1] is byte[] to)
                                    {
                                        co.Restriction.To = (GXDateTime)GXDLMSClient.ChangeType(to, DataType.DateTime, settings.UseUtc2NormalTime); ;
                                    }
                                    else
                                    {
                                        co.Restriction.To = s1[1];
                                    }
                                }
                                else
                                {
                                    co.Restriction.From = co.Restriction.To = null;
                                }
                            }
                            break;
                        case RestrictionType.Entry:
                            {
                                if (restriction[1] is GXStructure s1)
                                {
                                    co.Restriction.From = Convert.ToInt32(s1[0]);
                                    co.Restriction.To = Convert.ToInt32(s1[1]);
                                }
                            }
                            break;
                        default:
                            throw new ArgumentOutOfRangeException("Invalid restriction type.");
                    }
                }
            }
        }

        /// <summary>
        /// Converts decoded data-protection structures into local parameter objects.
        /// </summary>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        /// <returns>The protection parameter objects decoded from the attribute value.</returns>
        private List<GXDLMSDataProtectionParameter> SetProtectionParameters(ValueEventArgs e)
        {
            List<GXDLMSDataProtectionParameter> list = new List<GXDLMSDataProtectionParameter>();
            if (e.Value != null)
            {
                foreach (GXStructure it in (GXArray)e.Value)
                {
                    GXDLMSDataProtectionParameter p = new GXDLMSDataProtectionParameter();
                    p.ProtectionType = (ProtectionType)Convert.ToInt32(it[0]);
                    GXStructure options = (GXStructure)it[1];
                    p.TransactionId = (byte[])options[0];
                    p.OriginatorSystemTitle = (byte[])options[1];
                    p.RecipientSystemTitle = (byte[])options[2];
                    p.OtherInformation = (byte[])options[3];
                    GXStructure keyInfo = (GXStructure)options[4];
                    p.KeyInfo.DataProtectionKeyType = (DataProtectionKeyType)Convert.ToInt32(keyInfo[0]);
                    if (p.KeyInfo.DataProtectionKeyType == DataProtectionKeyType.Identified)
                    {
                        // Accept the old single-field wrapper on input only.
                        object identified = keyInfo[1];
                        if (identified is GXStructure legacy)
                        {
                            if (legacy.Count != 1)
                                throw new ArgumentException("Identified key options must be an enum or a single-field legacy structure.");
                            identified = legacy[0];
                        }
                        p.KeyInfo.IdentifiedKey.KeyType = (DataProtectionIdentifiedKeyType)Convert.ToInt32(identified);
                    }
                    else if (p.KeyInfo.DataProtectionKeyType == DataProtectionKeyType.Wrapped)
                    {
                        GXStructure data = (GXStructure)keyInfo[1];
                        p.KeyInfo.WrappedKey.KeyType = (DataProtectionWrappedKeyType)Convert.ToInt32(data[0]);
                        p.KeyInfo.WrappedKey.Key = (byte[])data[1];
                    }
                    else if (p.KeyInfo.DataProtectionKeyType == DataProtectionKeyType.Agreed)
                    {
                        GXStructure data = (GXStructure)keyInfo[1];
                        p.KeyInfo.AgreedKey.Parameters = (byte[])data[0];
                        p.KeyInfo.AgreedKey.Data = (byte[])data[1];
                    }
                    list.Add(p);
                }
            }
            return list;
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
                    Buffer = (byte[])e.Value;
                    break;
                case 3:
                    SetObjects(settings, e);
                    break;
                case 4:
                    GetParameters = SetProtectionParameters(e);
                    break;
                case 5:
                    SetParameters = SetProtectionParameters(e);
                    break;
                case 6:
                    RequiredProtection = (RequiredProtection)Convert.ToByte(e.Value);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>
        /// Reads data-protection parameter structures from the persisted XML content.
        /// </summary>
        /// <param name="reader">The XML reader positioned at the persisted object content.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        /// <param name="name">The enclosing XML element name.</param>
        private static void LoadParameters(GXXmlReader reader, List<GXDLMSDataProtectionParameter> list, string name)
        {
            if (reader.IsStartElement(name, true))
            {
                list.Clear();
                while (reader.IsStartElement("Item", true))
                {
                    GXDLMSDataProtectionParameter it = new GXDLMSDataProtectionParameter();
                    it.ProtectionType = (ProtectionType)reader.ReadElementContentAsInt("ProtectionType");
                    it.TransactionId = GXCommon.HexToBytes(reader.ReadElementContentAsString("TransactionId"));
                    it.OriginatorSystemTitle = GXCommon.HexToBytes(reader.ReadElementContentAsString("OriginatorSystemTitle"));
                    it.RecipientSystemTitle = GXCommon.HexToBytes(reader.ReadElementContentAsString("RecipientSystemTitle"));
                    it.OtherInformation = GXCommon.HexToBytes(reader.ReadElementContentAsString("OtherInformation"));
                    it.KeyInfo.DataProtectionKeyType = (DataProtectionKeyType)reader.ReadElementContentAsInt("DataProtectionKeyType");
                    it.KeyInfo.IdentifiedKey.KeyType = (DataProtectionIdentifiedKeyType)reader.ReadElementContentAsInt("IdentifiedKey");
                    it.KeyInfo.WrappedKey.KeyType = (DataProtectionWrappedKeyType)reader.ReadElementContentAsInt("WrappedKeyType");
                    it.KeyInfo.WrappedKey.Key = GXCommon.HexToBytes(reader.ReadElementContentAsString("WrappedKey"));
                    it.KeyInfo.AgreedKey.Parameters = GXCommon.HexToBytes(reader.ReadElementContentAsString("WrappedKeyParameters"));
                    it.KeyInfo.AgreedKey.Data = GXCommon.HexToBytes(reader.ReadElementContentAsString("AgreedKeyData"));
                    list.Add(it);
                }
                reader.ReadEndElement(name);
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            string str = reader.ReadElementContentAsString("Buffer");
            if (string.IsNullOrEmpty(str))
            {
                Buffer = null;
            }
            else
            {
                Buffer = GXDLMSTranslator.HexToBytes(str);
            }
            Objects.Clear();
            if (reader.IsStartElement("Objects", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("ObjectType");
                    string ln = reader.ReadElementContentAsString("LN");
                    int ai = reader.ReadElementContentAsInt("AI");
                    int di = reader.ReadElementContentAsInt("DI");
                    reader.ReadEndElement("Item");
                    GXDLMSCaptureObject co = new GXDLMSCaptureObject(ai, di);
                    GXDLMSObject obj = reader.Objects.FindByLN(ot, ln);
                    if (obj == null)
                    {
                        obj = GXDLMSClient.CreateObject(ot);
                        obj.LogicalName = ln;
                    }
                    Objects.Add(new GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>(obj, co));
                }
                reader.ReadEndElement("Objects");
            }
            LoadParameters(reader, GetParameters, "GetParameters");
            LoadParameters(reader, SetParameters, "SetParameters");
            RequiredProtection = (RequiredProtection)reader.ReadElementContentAsInt("RequiredProtection", 0);
        }

        /// <summary>
        /// Writes data-protection parameter structures to the persisted XML content.
        /// </summary>
        /// <param name="writer">The XML writer receiving the persisted object content.</param>
        /// <param name="list">The collection of entries to populate or serialize.</param>
        /// <param name="name">The enclosing XML element name.</param>
        private static void SaveParameters(GXXmlWriter writer, List<GXDLMSDataProtectionParameter> list, string name)
        {
            if (list != null)
            {
                writer.WriteStartElement(name);
                foreach (var it in list)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("ProtectionType", (byte)it.ProtectionType);
                    writer.WriteElementString("TransactionId", GXCommon.ToHex(it.TransactionId, false));
                    writer.WriteElementString("OriginatorSystemTitle", GXCommon.ToHex(it.OriginatorSystemTitle, false));
                    writer.WriteElementString("RecipientSystemTitle", GXCommon.ToHex(it.RecipientSystemTitle, false));
                    writer.WriteElementString("OtherInformation", GXCommon.ToHex(it.OtherInformation, false));
                    writer.WriteElementString("DataProtectionKeyType", (int)it.KeyInfo.DataProtectionKeyType);
                    writer.WriteElementString("IdentifiedKey", (int)it.KeyInfo.IdentifiedKey.KeyType);
                    writer.WriteElementString("WrappedKeyType", (int)it.KeyInfo.WrappedKey.KeyType);
                    writer.WriteElementString("WrappedKey", GXCommon.ToHex(it.KeyInfo.WrappedKey.Key, false));
                    writer.WriteElementString("WrappedKeyParameters", GXCommon.ToHex(it.KeyInfo.AgreedKey.Parameters, false));
                    writer.WriteElementString("AgreedKeyData", GXCommon.ToHex(it.KeyInfo.AgreedKey.Data, false));
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Buffer", GXDLMSTranslator.ToHex(Buffer));
            if (Objects != null)
            {
                writer.WriteStartElement("Objects");
                foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in Objects)
                {
                    writer.WriteStartElement("Item");
                    writer.WriteElementString("ObjectType", (int)it.Key.ObjectType);
                    writer.WriteElementString("LN", it.Key.LogicalName);
                    writer.WriteElementString("AI", it.Value.AttributeIndex);
                    writer.WriteElementString("DI", it.Value.DataIndex);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
            SaveParameters(writer, GetParameters, "GetParameters");
            SaveParameters(writer, SetParameters, "SetParameters");
            writer.WriteElementString("RequiredProtection", (int)RequiredProtection);
        }
        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
