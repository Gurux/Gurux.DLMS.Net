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
using Gurux.DLMS.Objects.Enums;
using System.Text;
using System.Globalization;
using Gurux.DLMS.ManufacturerSettings;
using Gurux.DLMS.Ecdsa;

namespace Gurux.DLMS.Objects
{

    /// <summary>
    /// <para>This object describes the connection between a client and a meter when objects are addressed by logical name. It defines which objects and operations the client can use, together with authentication and session settings.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it when discovering the objects available to a meter reading client or checking why that client cannot write an attribute.</para>
    /// <para><b>Versions</b></para>
    /// <para>Attribute availability depends on the object version reported by the meter (version 0: attributes 1-8; version 1: attributes 1-9; version 2: attributes 1-11; version 3: attributes 1-11). Use the version-specific descriptions above when an attribute's meaning or representation differs.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSAssociationLogicalName" />.</para>
    /// <para>High-level authentication uses the challenge-response exchange exposed by <see cref="GXDLMSClient.GetApplicationAssociationRequest()" />.</para>
    /// <para>COSEM interface class 15.</para>
    /// </remarks>
    public class GXDLMSAssociationLogicalName : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>Attribute access modes indexed by associated object.</summary>
        private Dictionary<GXDLMSObject, int[]> _accessRights = new Dictionary<GXDLMSObject, int[]>();

        /// <summary>Method access modes indexed by associated object.</summary>
        private Dictionary<GXDLMSObject, int[]> _methodAccessRights = new Dictionary<GXDLMSObject, int[]>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAssociationLogicalName" /> class.
        /// </summary>
        public GXDLMSAssociationLogicalName()
        : this("0.0.40.0.0.255")
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSAssociationLogicalName" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSAssociationLogicalName(string ln)
        : base(ObjectType.AssociationLogicalName, ln, 0)
        {
            Version = 3;
            ObjectList = new GXDLMSObjectCollection();
            ApplicationContextName = new GXApplicationContextName();
            XDLMSContextInfo = new GXxDLMSContextType();
            AuthenticationMechanismName = new GXAuthenticationMechanismName();
            UserList = new List<KeyValuePair<byte, string>>();
        }

        /// <summary>
        /// Is this association including other association views.
        /// </summary>
        [XmlIgnore()]
        public bool MultipleAssociationViews
        {
            get;
            set;
        }

        /// <summary>
        /// <para><b>Object list (versions 0-2)</b></para>
        /// <para>Lists the objects visible through this association, including their class, version, logical name and attribute and method access rights.</para>
        /// <para><b>Object list (version 3)</b></para>
        /// <para>Lists the objects visible through this association, including their class, version, logical name and access rights. Access rights specify permitted operations and their authentication, encryption and digital signature requirements.</para>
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
        /// Identifies the client application partner's service access point in the associated partners ID attribute.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Associated partners ID).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte ClientSAP
        {
            get;
            set;
        }

        /// <summary>
        /// Identifies the server application partner's service access point in the associated partners ID attribute.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Associated partners ID).</para>
        /// </remarks>
        [XmlIgnore()]
        public UInt16 ServerSAP
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the application context, including logical name referencing and whether protected communication is used.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Application context name).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXApplicationContextName ApplicationContextName
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Describes supported services, message size limits and protocol settings used when establishing the session.</para>
        /// <para>The supported services are described by the <see href="https://www.gurux.fi/Gurux.DLMS.Conformance">conformance settings</see>.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (xDLMS context information).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXxDLMSContextType XDLMSContextInfo
        {
            get;
            set;
        }


        /// <summary>
        /// <para>Identifies the authentication method required to establish this association.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Authentication mechanism name).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXAuthenticationMechanismName AuthenticationMechanismName
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Holds the password or shared secret used by the selected authentication method. Some methods manage their keys through Security setup instead.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Secret).</para>
        /// </remarks>
        [XmlIgnore()]
        public byte[] Secret
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows whether the association is disconnected, being established or established.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Association status).</para>
        /// </remarks>
        [XmlIgnore()]
        public AssociationStatus AssociationStatus
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the Security setup object that manages protection for this association.</para>
        /// <para>See <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSSecuritySetup">Security setup</see> for the protection settings referenced by this association.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Security setup reference).</para>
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
            return new object[] { LogicalName, ObjectList, new object[]{ClientSAP, ServerSAP }, ApplicationContextName,
                              XDLMSContextInfo, AuthenticationMechanismName, Secret, AssociationStatus, SecuritySetupReference,
                            UserList, CurrentUser};
        }

        /// <summary>
        /// <para>Lists the user identifiers and names allowed to use the association. An empty list allows any user identifier.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (User list).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<KeyValuePair<byte, string>> UserList
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Identifies the user of the current association.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 11 (Current user).</para>
        /// </remarks>
        [XmlIgnore()]
        public KeyValuePair<byte, string> CurrentUser
        {
            get;
            set;
        }

        /// <summary>
        /// Builds the request to invoke the update secret action.
        /// <para>This action is used to change HLS password.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 2. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] UpdateSecret(GXDLMSClient client)
        {
            if (AuthenticationMechanismName.MechanismId == Authentication.None)
            {
                throw new ArgumentException(Properties.Resources.InvalidAuthenticationLevelInMechanismId);
            }
            if (AuthenticationMechanismName.MechanismId == Authentication.HighGMAC)
            {
                throw new ArgumentException(Properties.Resources.HighGMACSecretIsUpdatedUsingSecuritySetup);
            }
            if (AuthenticationMechanismName.MechanismId == Authentication.Low)
            {
                return client.Write(this, 7);
            }
            //Action is used to update High authentication password.
            return client.Method(this, 2, Secret, DataType.OctetString);
        }

        /// <summary>
        /// Builds the request to invoke the add object action.
        /// <para>Add new object to object list..</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 3. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="obj">The COSEM object to add to the association view, including its access rights.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] AddObject(GXDLMSClient client, GXDLMSObject obj)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Structure);
            //Add structure size.
            data.SetUInt8(4);
            //ClassID
            GXCommon.SetData(null, data, DataType.UInt16, obj.ObjectType);
            //Version
            GXCommon.SetData(null, data, DataType.UInt8, obj.Version);
            //LN
            GXCommon.SetData(null, data, DataType.OctetString, GXCommon.LogicalNameToBytes(obj.LogicalName));
            //Access rights.
            GetAccessRights(null, obj, null, data);
            return client.Method(this, 3, data.Array(), DataType.Structure);
        }

        /// <summary>
        /// Builds the request to invoke the remove object action.
        /// <para>Remove object from the object list..</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 4. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="obj">The COSEM object to remove from the association view.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] RemoveObject(GXDLMSClient client, GXDLMSObject obj)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Structure);
            //Add structure size.
            data.SetUInt8(4);
            //ClassID
            GXCommon.SetData(null, data, DataType.UInt16, obj.ObjectType);
            //Version
            GXCommon.SetData(null, data, DataType.UInt8, obj.Version);
            //LN
            GXCommon.SetData(null, data, DataType.OctetString, GXCommon.LogicalNameToBytes(obj.LogicalName));
            //Access rights.
            GetAccessRights(null, obj, null, data);
            return client.Method(this, 4, data.Array(), DataType.Structure);
        }


        /// <summary>
        /// Builds the request to invoke the add user action.
        /// <para>Add new user to user list..</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 5. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="id">The identifier of the user in the association user list.</param>
        /// <param name="name">The name of the user in the association user list.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] AddUser(GXDLMSClient client, byte id, string name)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Structure);
            //Add structure size.
            data.SetUInt8(2);
            GXCommon.SetData(null, data, DataType.UInt8, id);
            GXCommon.SetData(null, data, DataType.String, name);
            return client.Method(this, 5, data.Array(), DataType.Structure);
        }

        /// <summary>
        /// Builds the request to invoke the remove user action.
        /// <para>Remove user from the user list..</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 6. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="id">The identifier of the user in the association user list.</param>
        /// <param name="name">The name of the user in the association user list.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] RemoveUser(GXDLMSClient client, byte id, string name)
        {
            GXByteBuffer data = new GXByteBuffer();
            data.SetUInt8((byte)DataType.Structure);
            //Add structure size.
            data.SetUInt8(2);
            GXCommon.SetData(null, data, DataType.UInt8, id);
            GXCommon.SetData(null, data, DataType.String, name);
            return client.Method(this, 6, data.Array(), DataType.Structure);
        }


        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            //Check reply_to_HLS_authentication
            switch (e.Index)
            {
                case 1:
                    return ReplyToHlsAuthentication(settings, e);
                case 2:
                    ChangeHlsSecret(e);
                    break;
                case 3:
                    AddObject(settings, e);
                    break;
                case 4:
                    RemoveObject(settings, e);
                    break;
                case 5:
                    AddUser(e);
                    break;
                case 6:
                    RemoveUser(e);
                    break;
                default:
                    e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
            return null;
        }

        /// <summary>
        /// Verifies the client HLS authentication response and generates the server response.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        /// <returns>The server HLS response, or null when authentication fails.</returns>
        private byte[] ReplyToHlsAuthentication(GXDLMSSettings settings, ValueEventArgs e)
        {
            uint ic = 0;
            byte[] secret;
            bool equals = false;
            byte[] clientChallenge = (byte[])e.Parameters;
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
#if !WINDOWS_UWP
            else if (settings.Authentication == Authentication.HighECDSA)
            {
                secret = null;
                GXByteBuffer tmp = new GXByteBuffer();
                tmp.Set(Secret);
                tmp.Set(settings.SourceSystemTitle);
                tmp.Set(settings.Cipher.SystemTitle);
                tmp.Set(settings.StoCChallenge);
                tmp.Set(settings.CtoSChallenge);
                GXPrivateKey key = settings.Cipher.SigningKeyPair.Value;
                GXPublicKey pub = settings.Cipher.SigningKeyPair.Key;
                if (key == null)
                {
                    key = (GXPrivateKey)settings.GetKey(CertificateType.DigitalSignature, settings.Cipher.SystemTitle, true);
                    settings.Cipher.KeyAgreementKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(pub, key);
                }
                if (pub == null)
                {
                    pub = (GXPublicKey)settings.GetKey(CertificateType.DigitalSignature, settings.SourceSystemTitle, false);
                    settings.Cipher.KeyAgreementKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(pub, key);
                }
                if (key == null)
                {
                    throw new ArgumentNullException(Properties.Resources.SigningKeyIsNotSet);
                }
                System.Diagnostics.Debug.WriteLine("Public signed key: " + pub.ToHex());
                GXEcdsa sig = new GXEcdsa(pub);
                equals = sig.Verify(clientChallenge, tmp.Array());
            }
#endif //!WINDOWS_UWP
            else
            {
                secret = Secret;
            }
            if (settings.Authentication != Authentication.HighECDSA)
            {
                byte[] serverChallenge = GXSecure.Secure(settings, settings.Cipher, ic, settings.StoCChallenge, secret);
                equals = serverChallenge != null && clientChallenge != null && GXCommon.Compare(serverChallenge, clientChallenge);
            }
            if (equals)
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
                AssociationStatus = AssociationStatus.Associated;
                if (settings.Authentication == Authentication.HighSHA256 ||
                    settings.Authentication == Authentication.HighECDSA)
                {
                    GXByteBuffer tmp = new GXByteBuffer();
                    if (settings.Authentication == Authentication.HighSHA256)
                    {
                        tmp.Set(Secret);
                    }
                    tmp.Set(settings.Cipher.SystemTitle);
                    tmp.Set(settings.SourceSystemTitle);
                    tmp.Set(settings.CtoSChallenge);
                    tmp.Set(settings.StoCChallenge);
                    secret = tmp.Array();
                }
                return GXSecure.Secure(settings, settings.Cipher, ic, settings.CtoSChallenge, secret);
            }
            else //If the password does not match.
            {
                AssociationStatus = AssociationStatus.NonAssociated;
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
        }

        /// <summary>
        /// Removes the association user identified by the action parameters.
        /// </summary>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void RemoveUser(ValueEventArgs e)
        {
            List<object> tmp = e.Parameters as List<object>;
            if (tmp == null || tmp.Count != 2)
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            else
            {
                UserList.Remove(new KeyValuePair<byte, string>(Convert.ToByte(tmp[0]), Convert.ToString(tmp[1])));
            }
        }

        /// <summary>
        /// Adds the association user supplied in the action parameters.
        /// </summary>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void AddUser(ValueEventArgs e)
        {
            List<object> tmp = e.Parameters as List<object>;
            if (tmp == null || tmp.Count != 2)
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            else
            {
                UserList.Add(new KeyValuePair<byte, string>(Convert.ToByte(tmp[0]), Convert.ToString(tmp[1])));
            }
        }

        /// <summary>
        /// Removes the object identified by the action parameters from the association view.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void RemoveObject(GXDLMSSettings settings, ValueEventArgs e)
        {
            //Remove COSEM object.
            GXDLMSObject obj = GetObject(settings, e.Parameters as List<object>, false);
            //Unknown objects are not removed.
            if (obj is IGXDLMSBase)
            {
                GXDLMSObject t = ObjectList.FindByLN(obj.ObjectType, obj.LogicalName);
                if (t != null)
                {
                    ObjectList.Remove(t);
                }
            }
        }

        /// <summary>
        /// Adds the object described by the action parameters to the association view.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void AddObject(GXDLMSSettings settings, ValueEventArgs e)
        {
            //Add COSEM object.
            GXDLMSObject obj = GetObject(settings, e.Parameters as List<object>, true);
            //Unknown objects are not add.
            if (obj is IGXDLMSBase)
            {
                GXDLMSObject exists = ObjectList.FindByLN(obj.ObjectType, obj.LogicalName);
                //Add object to object list if it not exists yet.
                if (exists == null)
                {
                    ObjectList.Add(obj);
                }
                if (settings.IsServer)
                {
                    //Object can be added only once for the association view.
                    if (exists != null)
                    {
                        e.Error = ErrorCode.UndefinedObject;
                        return;
                    }
                    // Set default values from this LN.
                    if (obj is GXDLMSAssociationLogicalName ln)
                    {
                        if (obj.LogicalName == "0.0.40.0.0.255")
                        {
                            e.Error = ErrorCode.UndefinedObject;
                            return;
                        }
                        //All LN objects are using the same version.
                        obj.Version = Version;
                        ln.XDLMSContextInfo.Conformance = XDLMSContextInfo.Conformance;
                        ln.XDLMSContextInfo.MaxReceivePduSize = XDLMSContextInfo.MaxReceivePduSize;
                        ln.XDLMSContextInfo.MaxSendPduSize = XDLMSContextInfo.MaxSendPduSize;
                        if (exists == null)
                        {
                            ln.ObjectList.Add(ln);
                        }
                    }
                    else if (obj is GXDLMSSecuritySetup ss)
                    {
                        // Update server system title and keys.
                        ss.ServerSystemTitle = settings.Cipher.SystemTitle;
                        ss.Guek = settings.Cipher.BlockCipherKey;
                        ss.Gbek = settings.Cipher.BroadcastBlockCipherKey;
                        ss.Gak = settings.Cipher.AuthenticationKey;
                        ss.Kek = settings.Kek;
                    }
                    int count = ((IGXDLMSBase)obj).GetAttributeCount();
                    int[] list = new int[count];
                    for (int pos = 0; pos != count; ++pos)
                    {
                        if (Version == 3)
                        {
                            list[pos] = (int)obj.GetAccess3(1 + pos);
                        }
                        else
                        {
                            list[pos] = (int)obj.GetAccess(1 + pos);
                        }
                    }
                    _accessRights[obj] = list;
                    count = ((IGXDLMSBase)obj).GetMethodCount();
                    list = new int[count];
                    for (int pos = 0; pos != count; ++pos)
                    {
                        if (this.Version == 3)
                        {
                            list[pos] = (int)obj.GetMethodAccess3(1 + pos);
                        }
                        else
                        {
                            list[pos] = (int)obj.GetMethodAccess(1 + pos);
                        }
                    }
                    _methodAccessRights[obj] = list;
                }
            }
        }

        /// <summary>
        /// Updates the HLS secret from the action parameters.
        /// </summary>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void ChangeHlsSecret(ValueEventArgs e)
        {
            byte[] tmp = e.Parameters as byte[];
            if (tmp == null || tmp.Length == 0)
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            else
            {
                Secret = tmp;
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
            if (all || ObjectList.Count == 0)
            {
                attributes.Add(2);
            }

            //associated_partners_id is static and read only once.
            if (all || !base.IsRead(3))
            {
                attributes.Add(3);
            }
            //Application Context Name is static and read only once.
            if (all || !base.IsRead(4))
            {
                attributes.Add(4);
            }

            //xDLMS Context Info
            if (all || !base.IsRead(5))
            {
                attributes.Add(5);
            }

            // Authentication Mechanism Name
            if (all || !base.IsRead(6))
            {
                attributes.Add(6);
            }

            // LLS Secret
            if (all || !base.IsRead(7))
            {
                attributes.Add(7);
            }
            // Association Status
            if (all || !base.IsRead(8))
            {
                attributes.Add(8);
            }
            //Security Setup Reference is from version 1.
            if (Version > 0 && (all || !base.IsRead(9)))
            {
                attributes.Add(9);
            }
            //User list and current user are in version 2.
            if (Version > 1)
            {
                if (all || !base.IsRead(10))
                {
                    attributes.Add(10);
                }
                if (all || !base.IsRead(11))
                {
                    attributes.Add(11);
                }
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            if (Version == 0)
            {
                return new string[] {Internal.GXCommon.GetLogicalNameString(),
                                 Properties.Resources.CosemObjectList,
                                 Properties.Resources.CosemAssociatedPartnersId,
                                 Properties.Resources.CosemApplicationContextName,
                                 Properties.Resources.CosemXDLMSContextInfo,
                                 Properties.Resources.CosemAuthenticationMechanismName,
                                 Properties.Resources.CosemSecret,
                                 Properties.Resources.CosemAssociationStatus
                                };
            }
            if (Version == 1)
            {
                return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             Properties.Resources.CosemObjectList,
                             Properties.Resources.CosemAssociatedPartnersId,
                             Properties.Resources.CosemApplicationContextName,
                             Properties.Resources.CosemXDLMSContextInfo,
                             Properties.Resources.CosemAuthenticationMechanismName,
                             Properties.Resources.CosemSecret,
                             Properties.Resources.CosemAssociationStatus,
                             Properties.Resources.CosemSecuritySetupReference
                            };
            }
            return new string[] {Internal.GXCommon.GetLogicalNameString(),
                             Properties.Resources.CosemObjectList,
                             Properties.Resources.CosemAssociatedPartnersId,
                             Properties.Resources.CosemApplicationContextName,
                             Properties.Resources.CosemXDLMSContextInfo,
                             Properties.Resources.CosemAuthenticationMechanismName,
                             Properties.Resources.CosemSecret,
                             Properties.Resources.CosemAssociationStatus,
                             Properties.Resources.CosemSecuritySetupReference,
                             Properties.Resources.CosemUserList, Properties.Resources.CosemCurrentUser
                            };

        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            if (Version > 1)
            {
                return new string[] { Properties.Resources.CosemReplyToHLSAuthentication, Properties.Resources.CosemChangeHLSSecret,
                Properties.Resources.CosemAddObject, Properties.Resources.CosemRemoveObject, Properties.Resources.CosemAddUser, Properties.Resources.CosemRemoveUser};
            }
            return new string[] { Properties.Resources.CosemReplyToHLSAuthentication, Properties.Resources.CosemChangeHLSSecret,
                Properties.Resources.CosemAddObject, Properties.Resources.CosemRemoveObject};
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 3;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            if (Version > 1)
            {
                return 11;
            }
            //Security Setup Reference is from version 1.
            if (Version > 0)
            {
                return 9;
            }
            return 8;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            if (Version > 1)
            {
                return 6;
            }
            return 4;
        }

        /// <summary>
        /// Returns Association View.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <param name="e">The attribute-access arguments, including the value and block-transfer state.</param>
        /// <returns>Encoded portion of the association view for this transfer.</returns>
        private GXByteBuffer GetObjects(GXDLMSSettings settings, ValueEventArgs e)
        {
            bool found = false;
            GXByteBuffer data = new GXByteBuffer();
            //Add count only for first time.
            if (settings.Index == 0)
            {
                UInt16 count = (UInt16)ObjectList.Count;
                // Find current association and add it if's not found.
                if (AssociationStatus == AssociationStatus.Associated)
                {
                    foreach (GXDLMSObject it in ObjectList)
                    {
                        if ((it != this || !settings.IsServer) && it.ObjectType == ObjectType.AssociationLogicalName)
                        {
                            if (it.LogicalName == "0.0.40.0.0.255")
                            {
                                found = true;
                            }
                            else if (!MultipleAssociationViews)
                            {
                                // Remove extra association view.
                                --count;
                            }
                        }
                    }
                    if (!found)
                    {
                        ++count;
                    }
                }
                else
                {
                    found = true;
                }
                settings.Count = count;
                data.SetUInt8((byte)DataType.Array);
                GXCommon.SetObjectCount(count, data);
                // If default association view is not found.
                if (!found)
                {
                    //Remove added association view from total count.
                    --settings.Count;
                    data.SetUInt8(DataType.Structure);
                    // Count
                    data.SetUInt8(4);
                    // ClassID
                    GXCommon.SetData(settings, data, DataType.UInt16, ObjectType);
                    // Version
                    GXCommon.SetData(settings, data, DataType.UInt8, Version);
                    // LN
                    GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes("0.0.40.0.0.255"));
                    // Access rights.
                    GetAccessRights(settings, this, e.Server, data);
                }
            }
            ushort pos = 0;
            foreach (GXDLMSObject it in ObjectList)
            {
                ++pos;
                if (!(pos <= settings.Index))
                {
                    if (it.ObjectType == ObjectType.AssociationLogicalName)
                    {
                        if (!MultipleAssociationViews
                                && !(it == this || it.LogicalName == "0.0.40.0.0.255"))
                        {
                            ++settings.Index;
                            continue;
                        }
                    }
                    data.SetUInt8((byte)DataType.Structure);
                    data.SetUInt8((byte)4); //Count
                    GXCommon.SetData(settings, data, DataType.UInt16, it.ObjectType); //ClassID
                    GXCommon.SetData(settings, data, DataType.UInt8, it.Version); //Version
                    //LN
                    GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(it.LogicalName));
                    GetAccessRights(settings, it, e.Server, data); //Access rights.
                    ++settings.Index;
                    if (settings.IsServer)
                    {
                        //If PDU is full.
                        if ((settings.NegotiatedConformance & Conformance.GeneralBlockTransfer) == 0 && !e.SkipMaxPduSize && data.Size >= settings.MaxPduSize)
                        {
                            break;
                        }
                    }
                }
            }
            //If all objects are read.
            if (pos == ObjectList.Count)
            {
                settings.Count = settings.Index = 0;
            }
            return data;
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
            data.SetUInt8((byte)2);
            data.SetUInt8((byte)DataType.Array);
            int cnt = (item as IGXDLMSBase).GetAttributeCount();
            data.SetUInt8((byte)cnt);
            ValueEventArgs e;
            byte m;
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
                if (server != null)
                {
                    m = (byte)server.NotifyGetAttributeAccess(e);
                }
                else if (_accessRights.TryGetValue(item, out int[] attributeModes) && attributeModes != null)
                {
                    m = pos < attributeModes.Length ? (byte)attributeModes[pos] : (byte)0;
                }
                else
                {
                    if (Version < 3)
                    {
                        m = (byte)item.GetAccess(e.Index);
                    }
                    else
                    {
                        m = (byte)item.GetAccess3(e.Index);
                    }
                }
                //attribute_access_item
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8((byte)3);
                GXCommon.SetData(settings, data, DataType.Int8, e.Index);
                GXCommon.SetData(settings, data, DataType.Enum, m);
                byte accessSelector = item.GetAccessSelector(e.Index);
                if (accessSelector == 0)
                {
                    //Profile generic buffer can be read using entry and range.
                    if (item is GXDLMSProfileGeneric && e.Index == 2)
                    {
                        accessSelector = 3;
                    }
                }
                if (accessSelector != 0)
                {
                    List<object> list = new List<object>();
                    for (sbyte index = 0; index != 8; ++index)
                    {
                        if ((accessSelector & (1 << index)) != 0)
                        {
                            list.Add(index);
                        }
                    }
                    GXCommon.SetData(settings, data, DataType.Array, list);
                }
                else
                {
                    GXCommon.SetData(settings, data, DataType.None, null);
                }
            }
            data.SetUInt8((byte)DataType.Array);
            cnt = (item as IGXDLMSBase).GetMethodCount();
            data.SetUInt8((byte)cnt);
            for (int pos = 0; pos != cnt; ++pos)
            {
                e.Index = pos + 1;
                if (server != null)
                {
                    m = (byte)server.NotifyGetMethodAccess(e);
                }
                else if (_methodAccessRights.TryGetValue(item, out int[] methodModes) && methodModes != null)
                {
                    m = pos < methodModes.Length ? (byte)methodModes[pos] : (byte)0;
                }
                else
                {
                    if (Version < 3)
                    {
                        m = (byte)item.GetMethodAccess(e.Index);
                    }
                    else
                    {
                        m = (byte)item.GetMethodAccess3(e.Index);
                    }
                }
                //attribute_access_item
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8((byte)2);
                GXCommon.SetData(settings, data, DataType.Int8, pos + 1);
                GXCommon.SetData(settings, data, DataType.Enum, m);
            }
        }

        /// <summary>
        /// Applies decoded attribute and method access-right descriptions to association objects.
        /// </summary>
        /// <param name="obj">The COSEM object whose access rights are updated.</param>
        /// <param name="buff">The decoded access-right descriptions.</param>
        void UpdateAccessRights(GXDLMSObject obj, List<object> buff)
        {
            //Some meters return only supported access rights.
            //All access rights are set to NoAccess.
            if (Version < 3)
            {
                for (int pos = 0; pos != ((IGXDLMSBase)obj).GetAttributeCount(); ++pos)
                {
                    obj.SetAccess(pos + 1, AccessMode.NoAccess);
                }
                for (int pos = 0; pos != ((IGXDLMSBase)obj).GetMethodCount(); ++pos)
                {
                    obj.SetMethodAccess(pos + 1, MethodAccessMode.NoAccess);
                }
            }
            else
            {
                for (int pos = 0; pos != ((IGXDLMSBase)obj).GetAttributeCount(); ++pos)
                {
                    obj.SetAccess3(pos + 1, AccessMode3.NoAccess);
                }
                for (int pos = 0; pos != ((IGXDLMSBase)obj).GetMethodCount(); ++pos)
                {
                    obj.SetMethodAccess3(pos + 1, MethodAccessMode3.NoAccess);
                }
            }
            if (buff.Count != 0)
            {
                List<object> arr, it;
                if (buff[0] is List<object>)
                {
                    arr = (List<object>)buff[0];
                }
                else
                {
                    arr = new List<object>((object[])buff[0]);
                }
                foreach (object tmp in arr)
                {
                    if (tmp is List<object>)
                    {
                        it = (List<object>)tmp;
                    }
                    else
                    {
                        it = new List<object>((object[])tmp);
                    }
                    int id = Convert.ToInt32(it[0]);
                    int mode = Convert.ToInt32(it[1]);
                    if (Version < 3)
                    {
                        obj.SetAccess(id, (AccessMode)mode);
                    }
                    else
                    {
                        obj.SetAccess3(id, (AccessMode3)mode);
                    }
                }
                if (buff[1] is List<object>)
                {
                    arr = (List<object>)buff[1];
                }
                else
                {
                    arr = new List<object>((object[])buff[1]);
                }
                foreach (object tmp in arr)
                {
                    if (tmp is List<object>)
                    {
                        it = (List<object>)tmp;
                    }
                    else
                    {
                        it = new List<object>((object[])tmp);
                    }
                    int id = Convert.ToInt32(it[0]);
                    int tmp2;
                    //If version is 0.
                    if (it[1] is Boolean)
                    {
                        tmp2 = ((Boolean)it[1]) ? 1 : 0;
                    }
                    else//If version is 1.
                    {
                        tmp2 = Convert.ToInt32(it[1]);
                    }
                    if (Version < 3)
                    {
                        obj.SetMethodAccess(id, (MethodAccessMode)tmp2);
                    }
                    else
                    {
                        obj.SetMethodAccess3(id, (MethodAccessMode3)tmp2);
                    }
                }
            }
        }

        /// <summary>
        /// Returns User list.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <returns>Encoded user identifiers and names for the association.</returns>
        private GXByteBuffer GetUserList(GXDLMSSettings settings)
        {
            GXByteBuffer data = new GXByteBuffer();
            //Add count only for first time.
            if (settings.Index == 0)
            {
                settings.Count = (UInt16)UserList.Count;
                data.SetUInt8((byte)DataType.Array);
                GXCommon.SetObjectCount(UserList.Count, data);
            }
            ushort pos = 0;
            foreach (KeyValuePair<byte, string> it in UserList)
            {
                ++pos;
                if (!(pos <= settings.Index))
                {
                    ++settings.Index;
                    data.SetUInt8((byte)DataType.Structure);
                    data.SetUInt8(2); //Count
                    GXCommon.SetData(settings, data, DataType.UInt8, it.Key); //Id
                    GXCommon.SetData(settings, data, DataType.String, it.Value); //Name
                }
            }
            return data;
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
                return DataType.Array;
            }
            if (index == 3)
            {
                return DataType.Structure;
            }
            if (index == 4)
            {
                return DataType.Structure;
            }
            if (index == 5)
            {
                return DataType.Structure;
            }
            if (index == 6)
            {
                return DataType.Structure;
            }
            if (index == 7)
            {
                return DataType.OctetString;
            }
            if (index == 8)
            {
                return DataType.Enum;
            }
            if (Version > 0)
            {
                if (index == 9)
                {
                    return DataType.OctetString;
                }
            }
            if (Version > 1)
            {
                if (index == 10)
                {
                    return DataType.Array;
                }
                if (index == 11)
                {
                    return DataType.Structure;
                }
            }
            throw new ArgumentException(Properties.Resources.GetDataTypeFailedInvalidAttributeIndex);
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
                e.ByteArray = true;
                return GetObjects(settings, e).Array();
            }
            if (e.Index == 3)
            {
                e.ByteArray = true;
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                //Add count
                data.SetUInt8(2);
                data.SetUInt8((byte)DataType.Int8);
                data.SetUInt8(ClientSAP);
                data.SetUInt8((byte)DataType.UInt16);
                data.SetUInt16(ServerSAP);
                return data.Array();
            }
            if (e.Index == 4)
            {
                e.ByteArray = true;
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                //Add count
                data.SetUInt8(0x7);
                GXCommon.SetData(settings, data, DataType.UInt8, ApplicationContextName.JointIsoCtt);
                GXCommon.SetData(settings, data, DataType.UInt8, ApplicationContextName.Country);
                GXCommon.SetData(settings, data, DataType.UInt16, ApplicationContextName.CountryName);
                GXCommon.SetData(settings, data, DataType.UInt8, ApplicationContextName.IdentifiedOrganization);
                GXCommon.SetData(settings, data, DataType.UInt8, ApplicationContextName.DlmsUA);
                GXCommon.SetData(settings, data, DataType.UInt8, ApplicationContextName.ApplicationContext);
                GXCommon.SetData(settings, data, DataType.UInt8, ApplicationContextName.ContextId);
                return data.Array();
            }
            if (e.Index == 5)
            {
                e.ByteArray = true;
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8(6);
                GXCommon.SetData(settings, data, DataType.BitString, new GXBitString((UInt32)XDLMSContextInfo.Conformance, 24));
                GXCommon.SetData(settings, data, DataType.UInt16, XDLMSContextInfo.MaxReceivePduSize);
                GXCommon.SetData(settings, data, DataType.UInt16, XDLMSContextInfo.MaxSendPduSize);
                GXCommon.SetData(settings, data, DataType.UInt8, XDLMSContextInfo.DlmsVersionNumber);
                GXCommon.SetData(settings, data, DataType.Int8, XDLMSContextInfo.QualityOfService);
                GXCommon.SetData(settings, data, DataType.OctetString, XDLMSContextInfo.CypheringInfo);
                return data.Array();
            }
            if (e.Index == 6)
            {
                e.ByteArray = true;
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                //Add count
                data.SetUInt8(0x7);
                GXCommon.SetData(settings, data, DataType.UInt8, AuthenticationMechanismName.JointIsoCtt);
                GXCommon.SetData(settings, data, DataType.UInt8, AuthenticationMechanismName.Country);
                GXCommon.SetData(settings, data, DataType.UInt16, AuthenticationMechanismName.CountryName);
                GXCommon.SetData(settings, data, DataType.UInt8, AuthenticationMechanismName.IdentifiedOrganization);
                GXCommon.SetData(settings, data, DataType.UInt8, AuthenticationMechanismName.DlmsUA);
                GXCommon.SetData(settings, data, DataType.UInt8, AuthenticationMechanismName.AuthenticationMechanismName);
                GXCommon.SetData(settings, data, DataType.UInt8, AuthenticationMechanismName.MechanismId);
                return data.Array();
            }
            if (e.Index == 7)
            {
                return Secret;
            }
            if (e.Index == 8)
            {
                return AssociationStatus;
            }
            if (e.Index == 9)
            {
                return GXCommon.LogicalNameToBytes(SecuritySetupReference);
            }
            if (e.Index == 10)
            {
                return GetUserList(settings).Array();
            }
            if (e.Index == 11)
            {
                e.ByteArray = true;
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                //Add structure size.
                data.SetUInt8(2);
                GXCommon.SetData(settings, data, DataType.UInt8, CurrentUser.Key);
                GXCommon.SetData(settings, data, DataType.String, CurrentUser.Value);
                return data.Array();
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <summary>
        /// Get object.
        /// </summary>
        /// <param name="settings">The DLMS session settings used to encode or decode the values.</param>
        /// <param name="item">Received data.</param>
        /// <param name="add">Is data added to settings object list.</param>
        /// <returns>The object resolved from the association entry.</returns>
        private GXDLMSObject GetObject(GXDLMSSettings settings, List<object> item, bool add)
        {
            ObjectType type = (ObjectType)Convert.ToInt32(item[0]);
            int version = Convert.ToInt32(item[1]);
            string ln = GXCommon.ToLogicalName((byte[])item[2]);
            GXDLMSObject obj = null;
            if (settings != null && settings.Objects != null &&
                //There might be multiple association views with different associations.
                //For that readon only current association is read from the client settings.
                AssociationStatus == AssociationStatus.Associated)
            {
                obj = settings.Objects.FindByLN(type, ln);
            }
            if (obj == null)
            {
                obj = GXDLMSClient.CreateObject(type);
                obj.LogicalName = ln;
                obj.Version = version;
                if (add && settings.IsServer)
                {
                    settings.Objects.Add(obj);
                }
            }
            if (add && obj is IGXDLMSBase && item[3] != null)
            {
                List<object> arr;
                if (item[3] is List<object>)
                {
                    arr = (List<object>)item[3];
                }
                else
                {
                    arr = new List<object>((object[])item[3]);
                }
                UpdateAccessRights(obj, arr);
            }
            return obj;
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
                UpdateObjectList(settings, e);
            }
            else if (e.Index == 3)
            {
                if (e.Value != null)
                {
                    List<object> arr;
                    if (e.Value is List<object>)
                    {
                        arr = (List<object>)e.Value;
                    }
                    else
                    {
                        arr = new List<object>((object[])e.Value);
                    }
                    ClientSAP = Convert.ToByte(arr[0]);
                    ServerSAP = Convert.ToUInt16(arr[1]);
                }
            }
            else if (e.Index == 4)
            {
                //Value of the object identifier encoded in BER
                if (e.Value is byte[])
                {
                    GXByteBuffer arr = new GXByteBuffer(e.Value as byte[]);
                    if (arr.GetUInt8(0) == 0x60)
                    {
                        //BB 11.4.
                        byte val = arr.GetUInt8();
                        ApplicationContextName.JointIsoCtt = (byte)((val - 16) / 40);
                        ApplicationContextName.Country = 16;
                        int tmp = arr.GetUInt16();
                        tmp = ((tmp & 0x7F00) >> 1) | (tmp & 0x7F);
                        ApplicationContextName.CountryName = (UInt16)tmp;
                        ApplicationContextName.CountryName = (UInt16)tmp;
                        ApplicationContextName.IdentifiedOrganization = arr.GetUInt8();
                        ApplicationContextName.DlmsUA = arr.GetUInt8();
                        ApplicationContextName.ApplicationContext = arr.GetUInt8();
                        ApplicationContextName.ContextId = (ApplicationContextName)arr.GetUInt8();
                        if (ApplicationContextName.ContextId > Enums.ApplicationContextName.ShortNameWithCiphering)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                    }
                    else
                    {
                        //Get Tag and Len.
                        if (arr.GetUInt8() != (int)BerType.Integer && arr.GetUInt8() != 7)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        //Get tag
                        if (arr.GetUInt8() != 0x11)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        ApplicationContextName.JointIsoCtt = arr.GetUInt8();
                        //Get tag
                        if (arr.GetUInt8() != 0x11)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        ApplicationContextName.Country = arr.GetUInt8();
                        //Get tag
                        if (arr.GetUInt8() != 0x12)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        ApplicationContextName.CountryName = arr.GetUInt16();
                        //Get tag
                        if (arr.GetUInt8() != 0x11)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        ApplicationContextName.IdentifiedOrganization = arr.GetUInt8();
                        //Get tag
                        if (arr.GetUInt8() != 0x11)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        ApplicationContextName.DlmsUA = arr.GetUInt8();
                        //Get tag
                        if (arr.GetUInt8() != 0x11)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        ApplicationContextName.ApplicationContext = arr.GetUInt8();
                        //Get tag
                        if (arr.GetUInt8() != 0x11)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        ApplicationContextName.ContextId = (ApplicationContextName)arr.GetUInt8();
                    }
                }
                else if (e.Value != null)
                {
                    List<object> arr;
                    if (e.Value is List<object>)
                    {
                        arr = (List<object>)e.Value;
                    }
                    else
                    {
                        arr = new List<object>((object[])e.Value);
                    }
                    ApplicationContextName.JointIsoCtt = Convert.ToByte(arr[0]);
                    ApplicationContextName.Country = Convert.ToByte(arr[1]);
                    ApplicationContextName.CountryName = Convert.ToUInt16(arr[2]);
                    ApplicationContextName.IdentifiedOrganization = Convert.ToByte(arr[3]);
                    ApplicationContextName.DlmsUA = Convert.ToByte(arr[4]);
                    ApplicationContextName.ApplicationContext = Convert.ToByte(arr[5]);
                    ApplicationContextName.ContextId = (ApplicationContextName)Convert.ToByte(arr[6]);
                    if (ApplicationContextName.ContextId > Enums.ApplicationContextName.ShortNameWithCiphering)
                    {
                        throw new ArgumentOutOfRangeException();
                    }
                }
            }
            else if (e.Index == 5)
            {
                if (e.Value != null)
                {
                    List<object> arr;
                    if (e.Value is List<object>)
                    {
                        arr = (List<object>)e.Value;
                    }
                    else
                    {
                        arr = new List<object>((object[])e.Value);
                    }
                    XDLMSContextInfo.Conformance = (Conformance)((GXBitString)arr[0]).ToInteger();
                    XDLMSContextInfo.MaxReceivePduSize = Convert.ToUInt16(arr[1]);
                    XDLMSContextInfo.MaxSendPduSize = Convert.ToUInt16(arr[2]);
                    XDLMSContextInfo.DlmsVersionNumber = Convert.ToByte(arr[3]);
                    XDLMSContextInfo.QualityOfService = Convert.ToSByte(arr[4]);
                    XDLMSContextInfo.CypheringInfo = (byte[])arr[5];
                    if (XDLMSContextInfo.Conformance == Conformance.None)
                    {
                        throw new ArgumentOutOfRangeException();
                    }
                    if (XDLMSContextInfo.MaxReceivePduSize < 64 ||
                        XDLMSContextInfo.MaxSendPduSize < 64)
                    {
                        throw new ArgumentOutOfRangeException();
                    }
                }
            }
            else if (e.Index == 6)
            {
                //Value of the object identifier encoded in BER
                if (e.Value is byte[])
                {
                    GXByteBuffer arr = new GXByteBuffer(e.Value as byte[]);
                    if (arr.GetUInt8(0) == 0x60)
                    {
                        //BB 11.4.
                        byte val = arr.GetUInt8();
                        AuthenticationMechanismName.JointIsoCtt = (byte)((val - 16) / 40);
                        AuthenticationMechanismName.Country = 16;
                        int tmp = arr.GetUInt16();
                        tmp = ((tmp & 0x7F00) >> 1) | (tmp & 0x7F);
                        AuthenticationMechanismName.CountryName = (UInt16)tmp;
                        AuthenticationMechanismName.IdentifiedOrganization = arr.GetUInt8();
                        AuthenticationMechanismName.DlmsUA = arr.GetUInt8();
                        AuthenticationMechanismName.AuthenticationMechanismName = arr.GetUInt8();
                        AuthenticationMechanismName.MechanismId = (Authentication)arr.GetUInt8();
                        if (AuthenticationMechanismName.MechanismId > Authentication.HighECDSA)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                    }
                    else
                    {
                        //Get Tag and Len.
                        if (arr.GetUInt8() != (int)BerType.Integer && arr.GetUInt8() != 7)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        //Get tag
                        if (arr.GetUInt8() != 0x11)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        AuthenticationMechanismName.JointIsoCtt = arr.GetUInt8();
                        //Get tag
                        if (arr.GetUInt8() != 0x11)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        AuthenticationMechanismName.Country = arr.GetUInt8();
                        //Get tag
                        if (arr.GetUInt8() != 0x12)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        AuthenticationMechanismName.CountryName = arr.GetUInt16();
                        //Get tag
                        if (arr.GetUInt8() != 0x11)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        AuthenticationMechanismName.IdentifiedOrganization = arr.GetUInt8();
                        //Get tag
                        if (arr.GetUInt8() != 0x11)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        AuthenticationMechanismName.DlmsUA = arr.GetUInt8();
                        //Get tag
                        if (arr.GetUInt8() != 0x11)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        AuthenticationMechanismName.AuthenticationMechanismName = arr.GetUInt8();
                        //Get tag
                        if (arr.GetUInt8() != 0x11)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                        AuthenticationMechanismName.MechanismId = (Authentication)arr.GetUInt8();
                        if (AuthenticationMechanismName.MechanismId > Authentication.HighECDSA)
                        {
                            throw new ArgumentOutOfRangeException();
                        }
                    }
                }
                else if (e.Value != null)
                {
                    List<object> arr;
                    if (e.Value is List<object>)
                    {
                        arr = (List<object>)e.Value;
                    }
                    else
                    {
                        arr = new List<object>((object[])e.Value);
                    }
                    AuthenticationMechanismName.JointIsoCtt = Convert.ToByte(arr[0]);
                    AuthenticationMechanismName.Country = Convert.ToByte(arr[1]);
                    AuthenticationMechanismName.CountryName = Convert.ToUInt16(arr[2]);
                    AuthenticationMechanismName.IdentifiedOrganization = Convert.ToByte(arr[3]);
                    AuthenticationMechanismName.DlmsUA = Convert.ToByte(arr[4]);
                    AuthenticationMechanismName.AuthenticationMechanismName = Convert.ToByte(arr[5]);
                    AuthenticationMechanismName.MechanismId = (Authentication)Convert.ToByte(arr[6]);
                    if (AuthenticationMechanismName.MechanismId > Authentication.HighECDSA)
                    {
                        throw new ArgumentOutOfRangeException();
                    }
                }
            }
            else if (e.Index == 7)
            {
                Secret = (byte[])e.Value;
            }
            else if (e.Index == 8)
            {
                if (e.Value == null)
                {
                    AssociationStatus = AssociationStatus.NonAssociated;
                }
                else
                {
                    AssociationStatus = (AssociationStatus)Convert.ToInt32(e.Value);
                }
            }
            else if (e.Index == 9)
            {
                SecuritySetupReference = GXCommon.ToLogicalName(e.Value);
            }
            else if (e.Index == 10)
            {
                UserList.Clear();
                if (e.Value != null)
                {
                    List<object> item;
                    foreach (object tmp in (IEnumerable<object>)e.Value)
                    {
                        if (tmp is List<object>)
                        {
                            item = (List<object>)tmp;
                        }
                        else
                        {
                            item = new List<object>((object[])tmp);
                        }
                        UserList.Add(new KeyValuePair<byte, string>(Convert.ToByte(item[0]), (string)item[1]));
                    }
                }
            }
            else if (e.Index == 11)
            {
                if (e.Value != null)
                {
                    List<object> arr;
                    if (e.Value is List<object>)
                    {
                        arr = (List<object>)e.Value;
                    }
                    else
                    {
                        arr = new List<object>((object[])e.Value);
                    }
                    if (arr.Count == 1)
                    {
                        CurrentUser = new KeyValuePair<byte, string>(Convert.ToByte(arr[0]), null);
                    }
                    else
                    {
                        string user;
                        //Some meters are sending current user as a string.
                        if (arr[1] is byte[])
                        {
                            user = ASCIIEncoding.ASCII.GetString((byte[])arr[1]);
                        }
                        else
                        {
                            user = Convert.ToString(arr[1]);
                        }
                        CurrentUser = new KeyValuePair<byte, string>(Convert.ToByte(arr[0]), user);
                    }
                }
                else
                {
                    CurrentUser = new KeyValuePair<byte, string>(0, null);
                }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <summary>
        /// Replaces the association view with objects described by a decoded attribute value.
        /// </summary>
        /// <param name="settings">The session settings used for object resolution and protocol value conversion.</param>
        /// <param name="e">The action or attribute event arguments containing decoded input values and receiving the error result.</param>
        private void UpdateObjectList(GXDLMSSettings settings, ValueEventArgs e)
        {
            ObjectList.Clear();
            if (e.Value != null)
            {
                List<object> arr = null;
                if (e.Value is List<object>)
                {
                    arr = (List<object>)e.Value;
                }
                else if (e.Value != null)
                {
                    arr = new List<object>((object[])e.Value);
                }
                foreach (object tmp in arr)
                {
                    List<object> item = null;
                    if (tmp is List<object>)
                    {
                        item = (List<object>)tmp;
                    }
                    else if (tmp != null)
                    {
                        item = new List<object>((object[])tmp);
                    }
                    GXDLMSObject obj = GetObject(settings, item, true);
                    //Unknown objects are not shown.
                    if (obj is IGXDLMSBase)
                    {
                        ObjectList.Add(obj);
                    }
                }
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            string str;
            int[] buff;
            //Load objects.
            ObjectList.Clear();
            if (reader.IsStartElement("ObjectList", true))
            {
                string target;
                GXDLMSObject obj;
                while (!reader.EOF)
                {
                    obj = null;
                    if (reader.IsStartElement())
                    {
                        target = reader.Name;
                        if (target.StartsWith("GXDLMS"))
                        {
                            str = target.Substring(6);
                            reader.Read();
                            ObjectType type = GXXmlReader.ParseObjectType(str);
                            string ln = reader.ReadElementContentAsString("LN");
                            obj = reader.Objects.FindByLN(type, ln);
                            if (obj == null)
                            {
                                obj = GXDLMSClient.CreateObject(type);
                                obj.Version = 0;
                                obj.LogicalName = ln;
                                reader.Objects.Add(obj);
                            }
                            obj.Version = checked((byte)reader.ReadElementContentAsInt("Version", obj.Version));
                            ObjectList.Add(obj);
                            // methodAccessRights
                            string access = reader.ReadElementContentAsString("Access");
                            int pos = 0;
                            if (!string.IsNullOrEmpty(access))
                            {
                                buff = new int[access.Length];
                                foreach (byte it in access)
                                {
                                    buff[pos] = (it - 0x30);
                                    ++pos;
                                }
                                _accessRights[obj] = buff;
                                pos = 0;
                            }
                            access = reader.ReadElementContentAsString("Access3");
                            if (!string.IsNullOrEmpty(access))
                            {
                                buff = new int[access.Length / 4];
                                for (pos = 0; pos != buff.Length; ++pos)
                                {
                                    buff[pos] = int.Parse(access.Substring(4 * pos, 4), NumberStyles.HexNumber) & ~0x8000;
                                }
                                _accessRights[obj] = buff;
                                pos = 0;
                            }
                            access = reader.ReadElementContentAsString("MethodAccess");
                            if (!string.IsNullOrEmpty(access))
                            {
                                buff = new int[access.Length];
                                foreach (byte it in access)
                                {
                                    buff[pos] = (it - 0x30);
                                    ++pos;
                                }
                                _methodAccessRights[obj] = buff;
                            }
                            access = reader.ReadElementContentAsString("MethodAccess3");
                            if (!string.IsNullOrEmpty(access))
                            {
                                buff = new int[access.Length / 4];
                                for (pos = 0; pos != buff.Length; ++pos)
                                {
                                    buff[pos] = int.Parse(access.Substring(4 * pos, 4), NumberStyles.HexNumber) & ~0x8000;
                                }
                                _methodAccessRights[obj] = buff;
                            }
                        }
                    }
                    else
                    {
                        if (reader.Name == "ObjectList")
                        {
                            break;
                        }
                        reader.Read();
                    }
                }
                reader.ReadEndElement("ObjectList");
            }
            if (ObjectList.FindByLN(ObjectType.AssociationLogicalName, this.LogicalName) == null)
            {
                ObjectList.Add(this);
            }
            ClientSAP = (byte)reader.ReadElementContentAsInt("ClientSAP");
            ServerSAP = (byte)reader.ReadElementContentAsInt("ServerSAP");
            if (reader.IsStartElement("ApplicationContextName", true))
            {
                ApplicationContextName.JointIsoCtt = (byte)reader.ReadElementContentAsInt("JointIsoCtt");
                ApplicationContextName.Country = (byte)reader.ReadElementContentAsInt("Country");
                ApplicationContextName.CountryName = (UInt16)reader.ReadElementContentAsInt("CountryName");
                ApplicationContextName.IdentifiedOrganization = (byte)reader.ReadElementContentAsInt("IdentifiedOrganization");
                ApplicationContextName.DlmsUA = (byte)reader.ReadElementContentAsInt("DlmsUA");
                ApplicationContextName.ApplicationContext = (byte)reader.ReadElementContentAsInt("ApplicationContext");
                ApplicationContextName.ContextId = (ApplicationContextName)reader.ReadElementContentAsInt("ContextId");
                reader.ReadEndElement("ApplicationContextName");
            }

            if (reader.IsStartElement("XDLMSContextInfo", true))
            {
                XDLMSContextInfo.Conformance = (Conformance)reader.ReadElementContentAsInt("Conformance");
                XDLMSContextInfo.MaxReceivePduSize = (UInt16)reader.ReadElementContentAsInt("MaxReceivePduSize");
                XDLMSContextInfo.MaxSendPduSize = (UInt16)reader.ReadElementContentAsInt("MaxSendPduSize");
                XDLMSContextInfo.DlmsVersionNumber = (byte)reader.ReadElementContentAsInt("DlmsVersionNumber");
                XDLMSContextInfo.QualityOfService = (sbyte)reader.ReadElementContentAsInt("QualityOfService");
                str = reader.ReadElementContentAsString("CypheringInfo");
                if (str != null)
                {
                    XDLMSContextInfo.CypheringInfo = GXDLMSTranslator.HexToBytes(str);
                }
                reader.ReadEndElement("XDLMSContextInfo");
            }
            if (reader.IsStartElement("AuthenticationMechanismName", true) ||
                reader.IsStartElement("XDLMSContextInfo", true))
            {
                AuthenticationMechanismName.JointIsoCtt = (byte)reader.ReadElementContentAsInt("JointIsoCtt");
                AuthenticationMechanismName.Country = (byte)reader.ReadElementContentAsInt("Country");
                AuthenticationMechanismName.CountryName = (UInt16)reader.ReadElementContentAsInt("CountryName");
                AuthenticationMechanismName.IdentifiedOrganization = (byte)reader.ReadElementContentAsInt("IdentifiedOrganization");
                AuthenticationMechanismName.DlmsUA = (byte)reader.ReadElementContentAsInt("DlmsUA");
                AuthenticationMechanismName.AuthenticationMechanismName = (byte)reader.ReadElementContentAsInt("AuthenticationMechanismName");
                AuthenticationMechanismName.MechanismId = (Authentication)reader.ReadElementContentAsInt("MechanismId");
                reader.ReadEndElement("AuthenticationMechanismName");
                reader.ReadEndElement("XDLMSContextInfo");
            }
            str = reader.ReadElementContentAsString("Secret");
            if (str == null)
            {
                Secret = null;
            }
            else
            {
                Secret = GXDLMSTranslator.HexToBytes(str);
            }
            AssociationStatus = (AssociationStatus)reader.ReadElementContentAsInt("AssociationStatus");
            SecuritySetupReference = reader.ReadElementContentAsString("SecuritySetupReference");
            //Load users.
            UserList.Clear();
            if (reader.IsStartElement("Users", true))
            {
                while (reader.IsStartElement("Item", true))
                {
                    byte id = (byte)reader.ReadElementContentAsInt("Id");
                    string name = reader.ReadElementContentAsString("Name");
                    UserList.Add(new KeyValuePair<byte, string>(id, name));
                }
                reader.ReadEndElement("Users");
            }
            MultipleAssociationViews = reader.ReadElementContentAsInt("MultipleAssociationViews") != 0;
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            //Save objects.
            if (ObjectList != null)
            {
                writer.WriteStartElement("ObjectList");
                StringBuilder sb = new StringBuilder();
                foreach (GXDLMSObject it in ObjectList)
                {
                    // Preserve the position of a self reference without nesting its definition.
                    if (it == this || (it.ObjectType == ObjectType.AssociationLogicalName && it.LogicalName == LogicalName))
                    {
                        writer.WriteStartElement("GXDLMSAssociationLogicalName");
                        writer.WriteElementString("LN", LogicalName);
                        writer.WriteEndElement();
                        continue;
                    }
                    if (!(it.ObjectType == ObjectType.AssociationLogicalName
                            && (it.LogicalName == "0.0.40.0.0.255")))
                    {
                        if (MultipleAssociationViews || it.ObjectType != ObjectType.AssociationLogicalName)
                        {
                            writer.WriteStartElement("GXDLMS" + it.ObjectType.ToString());
                            // Add LN
                            writer.WriteElementString("LN", it.LogicalName);
                            if (it.Version != 0)
                            {
                                writer.WriteElementString("Version", it.Version);
                            }
                            if (!_accessRights.ContainsKey(it))
                            {
                                if (Version < 3)
                                {
                                    for (int pos = 1; pos != ((IGXDLMSBase)it).GetAttributeCount() + 1; ++pos)
                                    {
                                        SetAccess(it, pos, it.GetAccess(pos));
                                    }
                                }
                                else
                                {
                                    for (int pos = 1; pos != ((IGXDLMSBase)it).GetAttributeCount() + 1; ++pos)
                                    {
                                        SetAccess3(it, pos, it.GetAccess3(pos));
                                    }
                                }
                            }
                            // Add access rights if set.
                            if (_accessRights.ContainsKey(it))
                            {
                                int[] buff = _accessRights[it];
                                sb.Length = 0;
                                for (int pos = 0; pos != buff.Length; ++pos)
                                {
                                    if (Version < 3)
                                    {
                                        sb.Append(Convert.ToString(buff[pos]));
                                    }
                                    else
                                    {
                                        // Set highest bit so value is write with two byte.
                                        sb.Append((0x8000 | buff[pos]).ToString("X"));
                                    }
                                }
                                if (Version < 3)
                                {
                                    writer.WriteElementString("Access", sb.ToString());
                                }
                                else
                                {
                                    writer.WriteElementString("Access3", sb.ToString());
                                }
                            }
                            if (!_methodAccessRights.ContainsKey(it))
                            {
                                if (Version < 3)
                                {
                                    for (int pos = 1; pos != ((IGXDLMSBase)it).GetMethodCount() + 1; ++pos)
                                    {
                                        SetMethodAccess(it, pos, it.GetMethodAccess(pos));
                                    }
                                }
                                else
                                {
                                    for (int pos = 1; pos != ((IGXDLMSBase)it).GetMethodCount() + 1; ++pos)
                                    {
                                        SetMethodAccess3(it, pos, it.GetMethodAccess3(pos));
                                    }
                                }
                            }
                            if (_methodAccessRights.ContainsKey(it))
                            {
                                int[] buff = _methodAccessRights[it];
                                sb.Length = 0;
                                for (int pos = 0; pos != buff.Length; ++pos)
                                {
                                    if (Version < 3)
                                    {
                                        sb.Append(Convert.ToString(buff[pos]));
                                    }
                                    else
                                    {
                                        // Set highest bit so value is write with two byte.
                                        sb.Append((0x8000 | buff[pos]).ToString("X"));
                                    }
                                }
                                if (Version < 3)
                                {
                                    writer.WriteElementString("MethodAccess", sb.ToString());
                                }
                                else
                                {
                                    writer.WriteElementString("MethodAccess3", sb.ToString());
                                }
                            }
                            writer.WriteEndElement();
                        }
                    }
                }
                writer.WriteEndElement();
            }
            writer.WriteElementString("ClientSAP", ClientSAP);
            writer.WriteElementString("ServerSAP", ServerSAP);
            writer.WriteStartElement("ApplicationContextName");
            if (ApplicationContextName != null)
            {
                writer.WriteElementString("JointIsoCtt", ApplicationContextName.JointIsoCtt);
                writer.WriteElementString("Country", ApplicationContextName.Country);
                writer.WriteElementString("CountryName", ApplicationContextName.CountryName);
                writer.WriteElementString("IdentifiedOrganization", ApplicationContextName.IdentifiedOrganization);
                writer.WriteElementString("DlmsUA", ApplicationContextName.DlmsUA);
                writer.WriteElementString("ApplicationContext", ApplicationContextName.ApplicationContext);
                writer.WriteElementString("ContextId", (int)ApplicationContextName.ContextId);
            }
            writer.WriteEndElement();
            writer.WriteStartElement("XDLMSContextInfo");
            if (XDLMSContextInfo != null)
            {
                writer.WriteElementString("Conformance", (int)XDLMSContextInfo.Conformance);
                writer.WriteElementString("MaxReceivePduSize", XDLMSContextInfo.MaxReceivePduSize);
                writer.WriteElementString("MaxSendPduSize", XDLMSContextInfo.MaxSendPduSize);
                writer.WriteElementString("DlmsVersionNumber", XDLMSContextInfo.DlmsVersionNumber);
                writer.WriteElementString("QualityOfService", XDLMSContextInfo.QualityOfService);
                writer.WriteElementString("CypheringInfo", GXDLMSTranslator.ToHex(XDLMSContextInfo.CypheringInfo));
            }
            writer.WriteEndElement();
            writer.WriteStartElement("AuthenticationMechanismName");
            if (AuthenticationMechanismName != null)
            {
                writer.WriteElementString("JointIsoCtt", AuthenticationMechanismName.JointIsoCtt);
                writer.WriteElementString("Country", AuthenticationMechanismName.Country);
                writer.WriteElementString("CountryName", AuthenticationMechanismName.CountryName);
                writer.WriteElementString("IdentifiedOrganization", AuthenticationMechanismName.IdentifiedOrganization);
                writer.WriteElementString("DlmsUA", AuthenticationMechanismName.DlmsUA);
                writer.WriteElementString("AuthenticationMechanismName", AuthenticationMechanismName.AuthenticationMechanismName);
                writer.WriteElementString("MechanismId", (int)AuthenticationMechanismName.MechanismId);
            }
            writer.WriteEndElement();
            writer.WriteElementString("Secret", GXDLMSTranslator.ToHex(Secret));
            writer.WriteElementString("AssociationStatus", (int)AssociationStatus);
            if (string.IsNullOrEmpty(SecuritySetupReference))
            {
                writer.WriteElementString("SecuritySetupReference", "0.0.0.0.0.0");
            }
            else
            {
                writer.WriteElementString("SecuritySetupReference", SecuritySetupReference);
            }
            //Save users.
            if (UserList != null)
            {
                writer.WriteStartElement("Users");
                foreach (KeyValuePair<byte, string> it in UserList)
                {
                    writer.WriteStartElement("User");
                    writer.WriteElementString("Id", it.Key);
                    writer.WriteElementString("Name", it.Value);
                    writer.WriteEndElement();
                }
                writer.WriteEndElement();
            }
            writer.WriteElementString("MultipleAssociationViews", MultipleAssociationViews);
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
        #endregion

        /// <summary>
        /// Returns default attribute access mode for the selected object.
        /// </summary>
        /// <param name="target">target object.</param>
        /// <param name="attributeIndex">Attribute index.</param>
        /// <returns> Default access mode.</returns>

        private static int GetAttributeAccess(GXDLMSObject target, int attributeIndex)
        {
            if (attributeIndex == 1)
            {
                return (int)AccessMode.Read;
            }
            GXDLMSAttributeSettings att = target.Attributes.Find(attributeIndex);
            if (att != null)
            {
                return (int)att.Access;
            }
            switch (target.ObjectType)
            {
                case ObjectType.None:
                    break;
                case ObjectType.ActionSchedule:
                    break;
                case ObjectType.ActivityCalendar:
                    break;
                case ObjectType.AssociationLogicalName:
                    // Association Status
                    if (attributeIndex == 8)
                    {
                        return (int)AccessMode.Read;
                    }
                    break;
                case ObjectType.AssociationShortName:
                    break;
                case ObjectType.AutoAnswer:
                    break;
                case ObjectType.AutoConnect:
                    break;
                case ObjectType.Clock:
                    break;
                case ObjectType.Data:
                    break;
                case ObjectType.DemandRegister:
                    break;
                case ObjectType.MacAddressSetup:
                    break;
                case ObjectType.ExtendedRegister:
                    break;
                case ObjectType.GprsSetup:
                    break;
                case ObjectType.IecHdlcSetup:
                    break;
                case ObjectType.IecLocalPortSetup:
                    break;
                case ObjectType.IecTwistedPairSetup:
                    break;
                case ObjectType.Ip4Setup:
                    break;
                case ObjectType.GSMDiagnostic:
                    break;
                case ObjectType.Ip6Setup:
                    break;
                case ObjectType.MBusSlavePortSetup:
                    break;
                case ObjectType.ModemConfiguration:
                    break;
                case ObjectType.PushSetup:
                    break;
                case ObjectType.PppSetup:
                    break;
                case ObjectType.ProfileGeneric:
                    break;
                case ObjectType.Register:
                    break;
                case ObjectType.RegisterActivation:
                    break;
                case ObjectType.RegisterMonitor:
                    break;
                case ObjectType.DisconnectControl:
                    break;
                case ObjectType.Limiter:
                    break;
                case ObjectType.MBusClient:
                    break;
                case ObjectType.CompactData:
                    break;
                case ObjectType.ParameterMonitor:
                    break;
                case ObjectType.WirelessModeQchannel:
                    break;
                case ObjectType.MBusMasterPortSetup:
                    break;
                case ObjectType.LlcSscsSetup:
                    break;
                case ObjectType.PrimeNbOfdmPlcPhysicalLayerCounters:
                    break;
                case ObjectType.PrimeNbOfdmPlcMacSetup:
                    break;
                case ObjectType.PrimeNbOfdmPlcMacFunctionalParameters:
                    break;
                case ObjectType.PrimeNbOfdmPlcMacCounters:
                    break;
                case ObjectType.PrimeNbOfdmPlcMacNetworkAdministrationData:
                    break;
                case ObjectType.PrimeNbOfdmPlcApplicationsIdentification:
                    break;
                case ObjectType.RegisterTable:
                    break;
                case ObjectType.ZigBeeSasStartup:
                    break;
                case ObjectType.ZigBeeSasJoin:
                    break;
                case ObjectType.ZigBeeSasApsFragmentation:
                    break;
                case ObjectType.ZigBeeNetworkControl:
                    break;
                case ObjectType.DataProtection:
                    break;
                case ObjectType.Account:
                    break;
                case ObjectType.Credit:
                    break;
                case ObjectType.Charge:
                    break;
                case ObjectType.TokenGateway:
                    break;
                case ObjectType.SapAssignment:
                    break;
                case ObjectType.ImageTransfer:
                    break;
                case ObjectType.Schedule:
                    break;
                case ObjectType.ScriptTable:
                    break;
                case ObjectType.SmtpSetup:
                    break;
                case ObjectType.SpecialDaysTable:
                    break;
                case ObjectType.StatusMapping:
                    break;
                case ObjectType.SecuritySetup:
                    break;
                case ObjectType.TcpUdpSetup:
                    break;
                case ObjectType.UtilityTables:
                    break;
                case ObjectType.SFSKPhyMacSetUp:
                    break;
                case ObjectType.SFSKActiveInitiator:
                    break;
                case ObjectType.SFSKMacSynchronizationTimeouts:
                    break;
                case ObjectType.SFSKMacCounters:
                    break;
                case ObjectType.Iec61334_4_32LlcSetup:
                    break;
                case ObjectType.SFSKReportingSystemList:
                    break;
                case ObjectType.Arbitrator:
                    break;
                case ObjectType.G3PlcMacLayerCounters:
                    break;
                case ObjectType.G3PlcMacSetup:
                    break;
                case ObjectType.G3Plc6LoWPan:
                    break;
                case ObjectType.TariffPlan:
                    break;
            }
            return (int)AccessMode.ReadWrite;
        }

        /// <summary>
        /// Are access right sets for the given object.
        /// </summary>
        /// <param name="target">Target object.</param>
        /// <returns><see langword="true" /> when the requested condition holds; otherwise, <see langword="false" />.</returns>
        public bool IsAccessRightSet(GXDLMSObject target)
        {
            return _accessRights.ContainsKey(target);
        }

        /// <summary>
        /// Returns access mode for given object.
        /// </summary>
        /// <param name="target">COSEM object.</param>
        /// <param name="index">Attribute index.</param>
        /// <returns>Access mode.</returns>
        public AccessMode GetAccess(GXDLMSObject target, int index)
        {
            if (target == this || (target is GXDLMSAssociationLogicalName
                && target.LogicalName == "0.0.40.0.0.255"))
            {
                return GetAccess(index);
            }
            if (_accessRights.Count == 0)
            {
                return AccessMode.ReadWrite;
            }
            if (!_accessRights.ContainsKey(target))
            {
                return AccessMode.NoAccess;
            }
            int[] tmp = _accessRights[target];
            if (tmp == null)
            {
                return (AccessMode)GetAttributeAccess(target, index);
            }
            if (index <= tmp.Length)
            {
                return (AccessMode)tmp[index - 1];
            }
            return AccessMode.NoAccess;
        }

        /// <summary>
        /// Sets access mode for given object.
        /// </summary>
        /// <param name="target">COSEM object.</param>
        /// <param name="index">Attribute index.</param>
        /// <param name="access">Access mode.</param>
        public void SetAccess(GXDLMSObject target, int index, AccessMode access)
        {
            if (_accessRights.ContainsKey(target))
            {
                _accessRights[target][index - 1] = (int)access;
            }
            else
            {
                int[] list = new int[((IGXDLMSBase)target).GetAttributeCount()].Fill(3);
                list[index - 1] = (int)access;
                _accessRights[target] = list;
            }
        }

        /// <summary>
        /// Sets access mode for given object.
        /// </summary>
        /// <param name="target">COSEM object.</param>
        /// <param name="access">Access modes.</param>
        public void SetAccess(GXDLMSObject target, AccessMode[] access)
        {
            int count = ((IGXDLMSBase)target).GetAttributeCount();
            if (count < access.Length)
            {
                throw new Exception(Properties.Resources.InvalidAccessBuffer);
            }
            int[] buff = new int[count].Fill(3);
            for (int pos = 0; pos != access.Length; ++pos)
            {
                buff[pos] = (int)access[pos];
            }
            _accessRights[target] = buff;
        }

        /// <summary>
        /// Update default access mode for all objects in the association view.
        /// </summary>
        /// <remarks>
        /// Server can use this to set default access mode for all the objects.
        /// </remarks>
        /// <param name="mode">Defaule method access mode.</param>
        public void SetDefaultAccess(AccessMode mode)
        {
            if (this.Version > 2)
            {
                throw new ArgumentException(Properties.Resources.Version3AssociationMethodAccessRequired);
            }
            foreach (GXDLMSObject obj in ObjectList)
            {
                int count = ((IGXDLMSBase)obj).GetAttributeCount();
                int[] list = new int[count];
                for (int pos = 0; pos != count; ++pos)
                {
                    list[pos] = (int)mode;
                }
                _accessRights[obj] = list;
            }
        }

        /// <summary>
        /// Update default access mode for all objects in the association view.
        /// </summary>
        /// <remarks>
        /// Server can use this to set default access mode for all the objects.
        /// </remarks>
        /// <param name="mode">Defaule method access mode.</param>
        public void SetDefaultAccess3(AccessMode3 mode)
        {
            if (this.Version < 3)
            {
                throw new ArgumentException(Properties.Resources.Version3AssociationMethodAccess);
            }
            foreach (GXDLMSObject obj in ObjectList)
            {
                int count = ((IGXDLMSBase)obj).GetAttributeCount();
                int[] list = new int[count];
                for (int pos = 0; pos != count; ++pos)
                {
                    list[pos] = (int)mode;
                }
                _accessRights[obj] = list;
            }
        }

        /// <summary>
        /// Update default method access mode for all objects.
        /// </summary>
        /// <remarks>
        /// Server can use this to set default access mode for all the objects.
        /// </remarks>
        /// <param name="mode">Defaule method access mode.</param>
        public void SetDefaultMethodAccess(MethodAccessMode mode)
        {
            if (this.Version > 2)
            {
                throw new ArgumentException(Properties.Resources.Version3AssociationMethodAccessRequired);
            }
            foreach (GXDLMSObject obj in ObjectList)
            {
                int count = ((IGXDLMSBase)obj).GetMethodCount();
                int[] list = new int[count];
                for (int pos = 0; pos != count; ++pos)
                {
                    list[pos] = (int)mode;
                }
                _methodAccessRights[obj] = list;
            }
        }

        /// <summary>
        /// Update default method access mode for all objects.
        /// </summary>
        /// <remarks>
        /// Server can use this to set default access mode for all the objects.
        /// </remarks>
        /// <param name="mode">Defaule method access mode.</param>
        public void SetDefaultMethodAccess3(MethodAccessMode3 mode)
        {
            if (this.Version < 3)
            {
                throw new ArgumentException(Properties.Resources.LegacyAssociationMethodAccess);
            }
            foreach (GXDLMSObject obj in ObjectList)
            {
                int count = ((IGXDLMSBase)obj).GetMethodCount();
                int[] list = new int[count];
                for (int pos = 0; pos != count; ++pos)
                {
                    list[pos] = (int)mode;
                }
                _methodAccessRights[obj] = list;
            }
        }

        /// <summary>
        /// Returns method access mode for given object.
        /// </summary>
        /// <param name="target">COSEM object.</param>
        /// <param name="index">Attribute index.</param>
        /// <returns>Method access mode.</returns>
        public MethodAccessMode GetMethodAccess(GXDLMSObject target, int index)
        {
            if (!_methodAccessRights.ContainsKey(target))
            {
                return MethodAccessMode.Access;
            }
            if (target == this ||
                (target is GXDLMSAssociationLogicalName && target.LogicalName == "0.0.40.0.0.255")
                || _methodAccessRights[target] == null)
            {
                return this.GetMethodAccess(index);
            }
            if (index <= _methodAccessRights[target].Length)
            {
                return (MethodAccessMode)_methodAccessRights[target][index - 1];
            }
            return MethodAccessMode.NoAccess;
        }

        /// <summary>
        /// Sets method access mode for given object.
        /// </summary>
        /// <param name="target">COSEM object.</param>
        /// <param name="index"> Attribute index.</param>
        /// <param name="access">Method access mode.</param>
        public void SetMethodAccess(GXDLMSObject target, int index, MethodAccessMode access)
        {
            if (_methodAccessRights.ContainsKey(target))
            {
                _methodAccessRights[target][index - 1] = (int)access;
            }
            else
            {
                int[] list = new int[((IGXDLMSBase)target).GetMethodCount()].Fill(1);
                list[index - 1] = (int)access;
                _methodAccessRights[target] = list;
            }
        }

        /// <summary>
        /// Sets method access mode for given object.
        /// </summary>
        /// <param name="target">COSEM object.</param>
        /// <param name="access">Method access modes.</param>
        public void SetMethodAccess(GXDLMSObject target, MethodAccessMode[] access)
        {
            int count = ((IGXDLMSBase)target).GetMethodCount();
            if (count < access.Length)
            {
                throw new Exception(Properties.Resources.InvalidAccessBuffer);
            }
            int[] buff = new int[count].Fill(1);
            for (int pos = 0; pos != access.Length; ++pos)
            {
                buff[pos] = (int)access[pos];
            }
            _methodAccessRights[target] = buff;
        }

        /// <summary>
        /// Logical or Short Name of DLMS object.
        /// </summary>
        /// <returns>The text read from the XML input.</returns>
        public override string ToString()
        {
            string str = base.ToString();
            str += " " + AuthenticationMechanismName.MechanismId;
            return str;
        }

        /// <summary>
        /// Returns access mode for given object.
        /// </summary>
        /// <param name="target">COSEM object.</param>
        /// <param name="index">Attribute index.</param>
        /// <returns>Access mode.</returns>
        public AccessMode3 GetAccess3(GXDLMSObject target, int index)
        {
            if (target == this || (target is GXDLMSAssociationLogicalName
                && target.LogicalName == "0.0.40.0.0.255"))
            {
                return GetAccess3(index);
            }
            if (_accessRights.Count == 0)
            {
                return AccessMode3.Read | AccessMode3.Write;
            }
            int[] tmp;
            if (!_accessRights.TryGetValue(target, out tmp))
            {
                return AccessMode3.NoAccess;
            }
            if (tmp == null)
            {
                return (AccessMode3)GetAttributeAccess(target, index);
            }
            return (AccessMode3)tmp[index - 1];
        }

        /// <summary>
        /// Sets access mode for given object.
        /// </summary>
        /// <param name="target">COSEM object.</param>
        /// <param name="index">Attribute index.</param>
        /// <param name="access">Access mode.</param>
        public void SetAccess3(GXDLMSObject target, int index, AccessMode3 access)
        {
            if (_accessRights.ContainsKey(target))
            {
                _accessRights[target][index - 1] = (int)access;
            }
            else
            {
                int[] list = new int[((IGXDLMSBase)target).GetAttributeCount()].Fill(3);
                list[index - 1] = (int)access;
                _accessRights[target] = list;
            }
        }

        /// <summary>
        /// Sets access mode for given object.
        /// </summary>
        /// <param name="target">COSEM object.</param>
        /// <param name="access">Access modes.</param>
        public void SetAccess3(GXDLMSObject target, AccessMode3[] access)
        {
            int count = ((IGXDLMSBase)target).GetAttributeCount();
            if (count < access.Length)
            {
                throw new Exception(Properties.Resources.InvalidAccessBuffer);
            }
            int[] buff = new int[count].Fill(3);
            for (int pos = 0; pos != access.Length; ++pos)
            {
                buff[pos] = (int)access[pos];
            }
            _accessRights[target] = buff;
        }

        /// <summary>
        /// Returns method access mode for given object.
        /// </summary>
        /// <param name="target">COSEM object.</param>
        /// <param name="index">Attribute index.</param>
        /// <returns>Method access mode.</returns>
        public MethodAccessMode3 GetMethodAccess3(GXDLMSObject target, int index)
        {
            if (_methodAccessRights.Count == 0)
            {
                return MethodAccessMode3.Access;
            }
            if (target == this ||
                (target is GXDLMSAssociationLogicalName && target.LogicalName == "0.0.40.0.0.255"))
            {
                return (MethodAccessMode3)GetMethodAccess3(index);
            }
            if (!_methodAccessRights.TryGetValue(target, out int[] rights))
            {
                return MethodAccessMode3.NoAccess;
            }
            if (rights == null)
            {
                return (MethodAccessMode3)GetMethodAccess3(index);
            }
            return index > 0 && index <= rights.Length ? (MethodAccessMode3)rights[index - 1] : MethodAccessMode3.NoAccess;
        }

        /// <summary>
        /// Sets method access mode for given object.
        /// </summary>
        /// <param name="target">COSEM object.</param>
        /// <param name="index"> Attribute index.</param>
        /// <param name="access">Method access mode.</param>
        public void SetMethodAccess3(GXDLMSObject target, int index, MethodAccessMode3 access)
        {
            if (_methodAccessRights.ContainsKey(target))
            {
                _methodAccessRights[target][index - 1] = (int)access;
            }
            else
            {
                int[] list = new int[((IGXDLMSBase)target).GetMethodCount()].Fill(1);
                list[index - 1] = (int)access;
                _methodAccessRights[target] = list;
            }
        }

        /// <summary>
        /// Sets method access mode for given object.
        /// </summary>
        /// <param name="target">COSEM object.</param>
        /// <param name="access">Method access modes.</param>
        public void SetMethodAccess3(GXDLMSObject target, MethodAccessMode3[] access)
        {
            int count = ((IGXDLMSBase)target).GetMethodCount();
            if (count < access.Length)
            {
                throw new Exception(Properties.Resources.InvalidAccessBuffer);
            }
            int[] buff = new int[count].Fill(1);
            for (int pos = 0; pos != access.Length; ++pos)
            {
                buff[pos] = (int)access[pos];
            }
            _methodAccessRights[target] = buff;
        }

    }
}
