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
using Gurux.DLMS.Internal;
using Gurux.DLMS.Secure;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>
    /// <para>This object describes a client connection that accesses meter attributes through short addresses. It provides the address information needed to find objects in that connection.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when connecting to a meter that uses short name referencing and building its object list.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability in the supplied component help depends on the object version (version 0: attributes 1-2; version 1: attributes 1-2; version 2: attributes 1-4). Use the version-specific descriptions above where provided.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAssociationShortName" />.</para>
    /// <para>Attribute 3 exposes access rights on the objects in <see cref="ObjectList" />. Use their attribute and method access APIs to inspect those rights.</para>
    /// <para>COSEM interface class 12.</para>
    /// </remarks>
    public class GXDLMSAssociationShortName : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAssociationShortName" /> class.
        /// </summary>
        public GXDLMSAssociationShortName()
        : this("0.0.40.0.0.255", 0xFA00)
        {
        }

        /// <summary>
        /// Initializes a short-name association identified by its logical name only.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name. The short address defaults to zero.</param>
        public GXDLMSAssociationShortName(string ln)
            : this(ln, 0xFA00)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAssociationShortName" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSAssociationShortName(string ln, ushort sn)
        : base(ObjectType.AssociationShortName, ln, sn)
        {
            Version = 2;
            ObjectList = new GXDLMSObjectCollection();
        }

        /// <summary>
        /// Secret used in Authentication
        /// </summary>
        [XmlIgnore()]
        public byte[] Secret
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the objects visible to the client, with each object's base short name, class, version and logical name.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Object list).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSObjectCollection ObjectList
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the Security setup object responsible for this association's communication protection.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Security setup reference).</para>
        /// </remarks>
        [XmlIgnore()]
        public string SecuritySetupReference
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, ObjectList, null, SecuritySetupReference };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            //Check reply_to_HLS_authentication
            if (e.Index == 8)
            {
                UInt32 ic = 0;
                byte[] secret;
                if (settings.Authentication == Authentication.HighGMAC)
                {
                    secret = settings.SourceSystemTitle;
                    GXByteBuffer bb = new GXByteBuffer(e.Parameters as byte[]);
                    bb.GetUInt8();
                    ic = bb.GetUInt32();
                }
                else if (settings.Authentication == Authentication.HighSHA256)
                {
                    GXByteBuffer tmp = new GXByteBuffer();
                    tmp.Set(Secret);
                    tmp.Set(settings.SourceSystemTitle);
                    tmp.Set(settings.Cipher.SystemTitle);
                    tmp.Set(settings.StoCChallenge);
                    tmp.Set(settings.CtoSChallenge);
                    secret = tmp.Array();
                }
                else
                {
                    secret = Secret;
                }
                byte[] serverChallenge = GXSecure.Secure(settings, settings.Cipher, ic, settings.StoCChallenge, secret);
                byte[] clientChallenge = (byte[])e.Parameters;
                if (GXCommon.Compare(serverChallenge, clientChallenge))
                {
                    if (settings.Authentication == Authentication.HighGMAC)
                    {
                        secret = settings.Cipher.SystemTitle;
                        ic = settings.Cipher.InvocationCounter;
                        ++settings.Cipher.InvocationCounter;
                    }
                    else
                    {
                        secret = Secret;
                    }
                    settings.Connected |= ConnectionState.Dlms;
                    if (settings.Authentication == Authentication.HighSHA256)
                    {
                        GXByteBuffer tmp = new GXByteBuffer();
                        tmp.Set(Secret);
                        tmp.Set(settings.Cipher.SystemTitle);
                        tmp.Set(settings.SourceSystemTitle);
                        tmp.Set(settings.CtoSChallenge);
                        tmp.Set(settings.StoCChallenge);
                        secret = tmp.Array();
                    }
                    return GXSecure.Secure(settings, settings.Cipher, ic, settings.CtoSChallenge, secret);
                }
                else
                {
                    // If the password does not match.
                    settings.Connected &= ~ConnectionState.Dlms;
                    return null;
                }

            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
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
            //ObjectList is static and read only once.
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            if (Version > 1)
            {
                //AccessRightsList is static and read only once.
                if (all || !base.IsRead(3))
                {
                    attributes.Add(3);
                }
                //SecuritySetupReference is static and read only once.
                if (all || !base.IsRead(4))
                {
                    attributes.Add(4);
                }
                if (Version > 2)
                {
                    //user_list
                    // current_user
                }
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            if (Version < 2)
            {
                return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             Properties.Resources.CosemObjectList};
            }
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             Properties.Resources.CosemObjectList,
                             Properties.Resources.CosemAccessRightsList,
                             Properties.Resources.CosemSecuritySetupReference
                            };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { Properties.Resources.CosemGetlistByClassid, Properties.Resources.CosemGetobjByLogicalname,
                Properties.Resources.CosemReadByLogicalname, Properties.Resources.CosemGetAttributesServices, Properties.Resources.CosemChangeLLSSecret,
                Properties.Resources.CosemChangeHLSSecret, Properties.Resources.CosemGetHLSChallenge, Properties.Resources.CosemReplyToHLSChallenge,
                Properties.Resources.CosemAddUser, Properties.Resources.CosemRemoveUser};
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 2;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            if (Version < 2)
            {
                return 2;
            }
            return 4;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 8;
        }

        /// <summary>
        /// Encodes the attribute and method access rights of an association-view object.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="item">The association-view object whose access rights are encoded.</param>
        /// <param name="server">The server providing capture values or access-right callbacks.</param>
        /// <param name="data">The destination or source buffer containing DLMS-encoded data.</param>
        private void GetAccessRights(GXDLMSSettings settings, GXDLMSObject item, GXDLMSServer server, GXByteBuffer data)
        {
            data.SetUInt8((byte)DataType.Structure);
            data.SetUInt8((byte)3);
            GXCommon.SetData(settings, data, DataType.Int16, item.ShortName);

            int cnt = (item as IGXDLMSBase).GetAttributeCount();
            data.SetUInt8((byte)DataType.Array);
            data.SetUInt8((byte)cnt);
            ValueEventArgs e;
            if (server != null)
            {
                e = new DLMS.ValueEventArgs(server, item, 0, 0, null);
            }
            else
            {
                e = new DLMS.ValueEventArgs(settings, item, 0, 0, null);
            }
            for (int pos = 0; pos != cnt; ++pos)
            {
                e.Index = pos + 1;
                int m;
                if (server != null)
                {
                    m = server.NotifyGetAttributeAccess(e);
                }
                else
                {
                    m = (int)item.GetAccess(e.Index);
                }
                //attribute_access_item
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8((byte)2);
                GXCommon.SetData(settings, data, DataType.Int8, e.Index);
                GXCommon.SetData(settings, data, DataType.Enum, m);
            }
            cnt = (item as IGXDLMSBase).GetMethodCount();
            data.SetUInt8((byte)DataType.Array);
            data.SetUInt8((byte)cnt);
            for (int pos = 0; pos != cnt; ++pos)
            {
                e.Index = pos + 1;
                int m;
                if (server != null)
                {
                    m = server.NotifyGetMethodAccess(e);
                }
                else
                {
                    m = (int)item.GetMethodAccess(e.Index);
                }
                //attribute_access_item
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8((byte)2);
                GXCommon.SetData(settings, data, DataType.Int8, e.Index);
                GXCommon.SetData(settings, data, DataType.Enum, m);
            }
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            if (index == 1)
            {
                return DataType.OctetString;
            }
            else if (index == 2)
            {
                return DataType.Array;
            }
            else if (index == 3)
            {
                return DataType.Array;
            }
            else if (index == 4)
            {
                return DataType.OctetString;
            }
            throw new ArgumentException(Properties.Resources.GetDataTypeFailedInvalidAttributeIndex);
        }

        /// <summary>
        /// Returns Association View.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <param name="e">The attribute-access arguments, including the value and block-transfer state.</param>
        /// <returns>Encoded portion of the association view for this transfer.</returns>
        private GXByteBuffer GetObjects(GXDLMSSettings settings, ValueEventArgs e)
        {
            int cnt = ObjectList.Count;
            GXByteBuffer data = new GXByteBuffer();
            //Add count only for first time.
            if (settings.Index == 0)
            {
                settings.Count = (UInt16)cnt;
                data.SetUInt8((byte)DataType.Array);
                GXCommon.SetObjectCount(cnt, data);
            }
            ushort pos = 0;
            foreach (GXDLMSObject it in ObjectList)
            {
                ++pos;
                if (!(pos <= settings.Index))
                {
                    data.SetUInt8((byte)DataType.Structure);
                    //Count
                    data.SetUInt8((byte)4);
                    //base address.
                    GXCommon.SetData(settings, data, DataType.Int16, it.ShortName);
                    //ClassID
                    GXCommon.SetData(settings, data, DataType.UInt16, it.ObjectType);
                    //Version
                    GXCommon.SetData(settings, data, DataType.UInt8, it.Version);
                    GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(it.LogicalName));
                    ++settings.Index;
                    if (settings.IsServer)
                    {
                        //If PDU is full.
                        if (!e.SkipMaxPduSize && data.Size >= settings.MaxPduSize)
                        {
                            break;
                        }
                    }
                }
            }
            return data;
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (ObjectList == null)
            {
                ObjectList = new GXDLMSObjectCollection();
            }
            if (e.Index == 1)
            {
                return GXCommon.LogicalNameToBytes(LogicalName);
            }
            else if (e.Index == 2)
            {
                return GetObjects(settings, e).Array();
            }
            else if (e.Index == 3)
            {
                bool lnExists = ObjectList.FindBySN(this.ShortName) != null;
                //Add count
                int cnt = ObjectList.Count;
                if (!lnExists)
                {
                    ++cnt;
                }
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                GXCommon.SetObjectCount(cnt, data);
                foreach (GXDLMSObject it in ObjectList)
                {
                    GetAccessRights(settings, it, e.Server, data);
                }
                if (!lnExists)
                {
                    GetAccessRights(settings, this, e.Server, data);
                }
                return data.Array();
            }
            else if (e.Index == 4)
            {
                return GXCommon.LogicalNameToBytes(SecuritySetupReference);
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <summary>
        /// Applies decoded attribute and method access-right descriptions to association objects.
        /// </summary>
        /// <param name="buff">The decoded access-right descriptions.</param>
        void UpdateAccessRights(List<object> buff)
        {
            foreach (List<object> access in buff)
            {
                ushort sn = (ushort)((short)access[0] & 0xFFFF);
                GXDLMSObject obj = ObjectList.FindBySN(sn);
                if (obj == null && (sn == ShortName || (ShortName == 0 && sn == 0xFA00)))
                {
                    ShortName = sn;
                    obj = this;
                }
                if (obj != null)
                {
                    foreach (List<object> attributeAccess in (List<object>)access[1])
                    {
                        int id = Convert.ToInt32(attributeAccess[0]);
                        int mode = Convert.ToInt32(attributeAccess[1]);
                        obj.SetAccess(id, (AccessMode)mode);
                    }
                    foreach (List<object> methodAccess in (List<object>)access[2])
                    {
                        int id = Convert.ToInt32(methodAccess[0]);
                        int mode = Convert.ToInt32(methodAccess[1]);
                        obj.SetMethodAccess(id, (MethodAccessMode)mode);
                    }
                }
            }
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
                ObjectList.Clear();
                if (e.Value != null)
                {
                    foreach (List<object> item in (List<object>)e.Value)
                    {
                        ushort sn = (ushort)(Convert.ToInt32(item[0]) & 0xFFFF);
                        ObjectType type = (ObjectType)Convert.ToInt32(item[1]);
                        int version = Convert.ToInt32(item[2]);
                        String ln = GXCommon.ToLogicalName((byte[])item[3]);
                        GXDLMSObject obj = null;
                        if (settings.Objects != null)
                        {
                            obj = settings.Objects.FindBySN(sn);
                        }
                        if (obj == null)
                        {
                            obj = Gurux.DLMS.GXDLMSClient.CreateObject(type);
                            if (obj != null)
                            {
                                obj.LogicalName = ln;
                                obj.ShortName = sn;
                                obj.Version = version;
                            }
                        }
                        //Unknown objects are not shown.
                        if (obj is IGXDLMSBase)
                        {
                            ObjectList.Add(obj);
                        }
                    }
                }
            }
            else if (e.Index == 3)
            {
                if (e.Value == null)
                {
                    foreach (GXDLMSObject it in ObjectList)
                    {
                        for (int pos = 1; pos != (it as IGXDLMSBase).GetAttributeCount(); ++pos)
                        {
                            it.SetAccess(pos, AccessMode.NoAccess);
                        }
                    }
                }
                else
                {
                    UpdateAccessRights((List<object>)e.Value);
                }
            }
            else if (e.Index == 4)
            {
                SecuritySetupReference = GXCommon.ToLogicalName(e.Value);
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            string str = reader.ReadElementContentAsString("Secret");
            if (str == null)
            {
                Secret = null;
            }
            else
            {
                Secret = GXDLMSTranslator.HexToBytes(str);
            }
            SecuritySetupReference = reader.ReadElementContentAsString("SecuritySetupReference");
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("Secret", GXDLMSTranslator.ToHex(Secret));
            writer.WriteElementString("SecuritySetupReference", SecuritySetupReference);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion
    }
}
