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
using System.ComponentModel;
using Gurux.DLMS.Objects;
using Gurux.DLMS.Internal;
#if !WINDOWS_UWP
using System.Security.Cryptography;
#endif
using Gurux.DLMS.Enums;
using Gurux.DLMS.Secure;
using System.Diagnostics;
using Gurux.DLMS.Objects.Enums;
using System.Threading;
using System.Text;

namespace Gurux.DLMS
{

    /// <summary>
    /// GXDLMSServer implements methods to implement DLMS/COSEM meter/proxy.
    /// </summary>
    public abstract class GXDLMSServer
    {

        /// <summary>
        /// DLMS settings.
        /// </summary>
        public GXDLMSSettings Settings
        {
            get;
            private set;
        }

        /// <summary>Signals completion to the waiting server thread.</summary>
        EventWaitHandle _waiting = null;

        /// <summary>
        /// List of times when last objects are executed last time.
        /// </summary>
        public Dictionary<GXDLMSObject, DateTime> ExecutionTimes;


        /// <summary>Accumulates the current request across incoming frames.</summary>
        private readonly GXReplyData _info = new GXReplyData();

        /// <summary>
        /// Received data.
        /// </summary>
        private GXByteBuffer _receivedData = new GXByteBuffer();

        /// <summary>
        /// Reply data.
        /// </summary>
        private GXByteBuffer _replyData = new GXByteBuffer();

        /// <summary>Manufacturer FLAG identifier used in the meter identification response.</summary>
        private string _flaID;

        /// <summary>
        /// Client system title.
        /// </summary>
        /// <remarks>
        /// Client system title is optional and it's used when Pre-established Application Associations is used.
        /// </remarks>
        public byte[] ClientSystemTitle
        {
            get
            {
                return Settings.PreEstablishedSystemTitle;
            }
            set
            {
                Settings.PreEstablishedSystemTitle = value;
            }
        }

        /// <summary>
        /// Server is using push client address when sending push messages. Client address is used if PushAddress is zero.
        /// </summary>
        public int PushClientAddress
        {
            get
            {
                return Settings.PushClientAddress;
            }
            set
            {
                Settings.PushClientAddress = value;
            }
        }

        /// <summary>
        /// Flag ID is used when server is operating using optical probe.
        /// </summary>
        public string FlaID
        {
            get
            {
                return _flaID;
            }
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Length != 3)
                {
                    throw new ArgumentOutOfRangeException(Properties.Resources.InvalidFLAGID);
                }
                _flaID = value;
            }
        }

        /// <summary>
        /// Local port setup is used when communicating with optical probe.
        /// </summary>
        public GXDLMSIECLocalPortSetup LocalPortSetup
        {
            get;
            set;
        }

        /// <summary>
        /// Client connection state.
        /// </summary>
        public ConnectionState ConnectionState
        {
            get
            {
                return Settings.Connected;
            }
        }

        /// <summary>Tracks the active multi-block operation.</summary>
        internal GXDLMSLongTransaction transaction;

        /// <summary>Indicates whether the server object list has been initialized.</summary>
        bool _initialized = false;

        /// <summary>
        /// When data was received last time.
        /// </summary>
        DateTime _dataReceived = DateTime.MinValue;

        /// <summary>Connection details retained for server callbacks.</summary>
        private GXDLMSConnectionEventArgs _lastConnectionInfo;

        /// <summary>
        /// Find object.
        /// </summary>
        /// <param name="objectType">Object type. In Short Name referencing this is not used.</param>
        /// <param name="sn">Short Name. In Logical name referencing this is not used.</param>
        /// <param name="ln">Logical Name. In Short Name referencing this is not used.</param>
        /// <returns>Found object or null if object is not found.</returns>
        protected abstract GXDLMSObject FindObject(ObjectType objectType, int sn, String ln);

        /// <summary>
        /// Check is data sent to this server.
        /// </summary>
        /// <param name="serverAddress">Server address.</param>
        /// <param name="clientAddress">Client address.</param>
        /// <returns>True, if data is sent to this server.</returns>
        protected abstract bool IsTarget(int serverAddress, int clientAddress);

        /// <summary>
        /// Get attribute access mode.
        /// </summary>
        /// <param name="arg">Value event argument.</param>
        /// <returns>Access mode.</returns>
        protected abstract AccessMode GetAttributeAccess(ValueEventArgs arg);

        /// <summary>
        /// Get attribute access mode.
        /// </summary>
        /// <param name="arg">Value event argument.</param>
        /// <returns>Access mode.</returns>
        protected abstract AccessMode3 GetAttributeAccess3(ValueEventArgs arg);

        /// <summary>
        /// Get method access mode.
        /// </summary>
        /// <param name="arg">Value event argument.</param>
        /// <returns>Method access mode.</returns>
        protected abstract MethodAccessMode GetMethodAccess(ValueEventArgs arg);

        /// <summary>
        /// Get method access mode.
        /// </summary>
        /// <param name="arg">Value event argument.</param>
        /// <returns>Method access mode.</returns>
        protected abstract MethodAccessMode3 GetMethodAccess3(ValueEventArgs arg);

        /// <summary>
        /// Check whether the authentication and password are correct.
        /// </summary>
        /// <param name="authentication">Authentication level.</param>
        /// <param name="password">Password</param>
        /// <returns>Source diagnostic.</returns>
        protected abstract SourceDiagnostic ValidateAuthentication(
            Authentication authentication, byte[] password);

        /// <summary>
        /// Accepted connection is made for the server.
        /// </summary>
        /// <remarks>
        /// All initialization is done here.
        /// Example access level of the COSEM objects is good to update here.
        /// </remarks>
        /// <param name="connectionInfo">Connection information.</param>
        protected abstract void Connected(GXDLMSConnectionEventArgs connectionInfo);

        /// <summary>
        /// Client has try to made invalid connection. Password is incorrect.
        /// </summary>
        /// <param name="connectionInfo">Connection information.</param>
        protected abstract void InvalidConnection(GXDLMSConnectionEventArgs connectionInfo);

        /// <summary>
        /// Server has close the connection. All clean up is made here.
        /// </summary>
        /// <param name="connectionInfo">Connection information.</param>
        protected abstract void Disconnected(GXDLMSConnectionEventArgs connectionInfo);

        /// <summary>
        /// Pre get selected value.
        /// </summary>
        /// <param name="args">Event arguments.</param>
        [Obsolete("Use PreRead instead.")]
        public abstract void PreGet(ValueEventArgs[] args);

        /// <summary>
        /// Post get selected value.
        /// </summary>
        /// <param name="args">Event arguments.</param>
        [Obsolete("Use PostRead instead.")]
        public abstract void PostGet(ValueEventArgs[] args);

        /// <summary>
        /// Read selected item.
        /// </summary>
        /// <param name="args">Handled read requests.</param>
        protected abstract void PreRead(ValueEventArgs[] args);

        /// <summary>
        /// Write selected item.
        /// </summary>
        /// <param name="args">Handled write requests.</param>
        protected abstract void PreWrite(ValueEventArgs[] args);

        /// <summary>
        /// Action is occurred.
        /// </summary>
        /// <param name="args">Handled action requests.</param>
        protected abstract void PreAction(ValueEventArgs[] args);

        /// <summary>
        /// Read selected item.
        /// </summary>
        /// <param name="args">Handled read requests.</param>
        protected abstract void PostRead(ValueEventArgs[] args);

        /// <summary>
        /// Write selected item.
        /// </summary>
        /// <param name="args">Handled write requests.</param>
        protected abstract void PostWrite(ValueEventArgs[] args);

        /// <summary>
        /// Action is occurred.
        /// </summary>
        /// <param name="args">Handled action requests.</param>
        protected abstract void PostAction(ValueEventArgs[] args);


        /// <summary>
        /// Execute selected actions
        /// </summary>
        /// <param name="actions">List of actions to execute.</param>
        protected abstract void Execute(List<KeyValuePair<GXDLMSObject, int>> actions);

        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSServer"/> with default values.
        /// </summary>
        public GXDLMSServer()
        : this(false, InterfaceType.HDLC)
        {
        }

        /// <summary>
        /// Find object.
        /// </summary>
        /// <param name="objectType">Object type. In Short Name referencing this is not used.</param>
        /// <param name="sn">Short Name. In Logical name referencing this is not used.</param>
        /// <param name="ln">Logical Name. In Short Name referencing this is not used.</param>
        /// <returns>Found object or null if object is not found.</returns>
        internal GXDLMSObject NotifyFindObject(ObjectType objectType, int sn, String ln)
        {
            return FindObject(objectType, sn, ln);
        }

        /// <summary>
        /// Client has try to made invalid connection. Password is incorrect.
        /// </summary>
        /// <param name="connectionInfo">Connection information.</param>
        internal void NotifyInvalidConnection(GXDLMSConnectionEventArgs connectionInfo)
        {
            InvalidConnection(connectionInfo);
        }

        /// <summary>
        /// Get attribute access mode.
        /// </summary>
        /// <param name="arg">The target attribute or method and its access context.</param>
        /// <returns>Access mode.</returns>
        internal int NotifyGetAttributeAccess(ValueEventArgs arg)
        {
            if (arg.Index == 1)
            {
                return (int)AccessMode.Read;
            }
            if (AssignedAssociation is GXDLMSAssociationLogicalName ln)
            {
                if (ln.Version < 3)
                {
                    return (int)GetAttributeAccess(arg);
                }
                return (int)GetAttributeAccess3(arg);
            }
            return (int)GetAttributeAccess(arg);
        }

        /// <summary>
        /// Get method access mode.
        /// </summary>
        /// <param name="arg">The target attribute or method and its access context.</param>
        /// <returns>Method access mode</returns>
        internal int NotifyGetMethodAccess(ValueEventArgs arg)
        {
            if (AssignedAssociation is GXDLMSAssociationLogicalName ln)
            {
                if (ln.Version < 3)
                {
                    return (int)GetMethodAccess(arg);
                }
                return (int)GetMethodAccess3(arg);
            }
            return (int)GetMethodAccess(arg);
        }

        /// <summary>Returns whether the association's attribute access grants a read operation.</summary>
        /// <param name="access">Access flags for the requested operation.</param>
        /// <returns>True if the association permits reading.</returns>
        internal bool HasReadAccess(int access)
        {
            int allowed = AssignedAssociation is GXDLMSAssociationLogicalName association && association.Version >= 3
                ? (int)AccessMode3.Read
                : (int)(AccessMode.Read | AccessMode.AuthenticatedRead);
            return (access & allowed) != 0;
        }

        /// <summary>Checks a Version 3 operation's signing requirements before application callbacks run.</summary>
        /// <param name="arg">Operation receiving the admitted signing flags.</param>
        /// <param name="access">Access flags for the requested operation.</param>
        /// <param name="method">True for a method invocation, false for attribute access.</param>
        /// <param name="cipheredCommand">Protection command wrapping the received request.</param>
        /// <param name="minimumPlaintextLength">Minimum response size in bytes before signing.</param>
        /// <returns>True if the request and response meet the protection requirements.</returns>
        internal bool CheckSignedAccess(ValueEventArgs arg, int access, bool method, Command cipheredCommand, int minimumPlaintextLength = 5)
        {
            arg.CipheredCommand = cipheredCommand;
            if (Settings.SigningCounterExhausted &&
                (Settings.IsCiphered(true) || cipheredCommand != Command.None))
            {
                return false;
            }
            int required = cipheredCommand == Command.GeneralSigning || Settings.Cipher?.Signing == Signing.GeneralSigning
                ? (int)AccessMode3.DigitallySignedResponse : 0;
            if (AssignedAssociation is GXDLMSAssociationLogicalName association && association.Version >= 3)
            {
                int associationAccess = method
                    ? (int)association.GetMethodAccess3(arg.Target, arg.Index)
                    : (int)association.GetAccess3(arg.Target, arg.Index);
                int effective = access | associationAccess;
                required |= effective &
                    (int)(AccessMode3.DigitallySignedRequest | AccessMode3.DigitallySignedResponse);
                if (required != 0)
                {
                    required |= effective &
                        (int)(AccessMode3.AuthenticatedRequest | AccessMode3.EncryptedRequest |
                              AccessMode3.AuthenticatedResponse | AccessMode3.EncryptedResponse);
                }
            }
            if (!HasRequiredRequestProtection(required, cipheredCommand) ||
                !CanProtectSignedResponse(required, minimumPlaintextLength))
            {
                return false;
            }
            arg.SigningAccess = required;
            return true;
        }

        /// <summary>Checks that the response can satisfy the admitted signing and GCM requirements.</summary>
        /// <param name="access">Access flags for the requested operation.</param>
        /// <param name="minimumPlaintextLength">Minimum response size in bytes before signing.</param>
        /// <returns>True if the required response protection is available.</returns>
        internal bool CanProtectSignedResponse(int access, int minimumPlaintextLength = 5)
        {
            if ((access & (int)AccessMode3.DigitallySignedResponse) == 0)
            {
                return true;
            }
            Security security = Settings.Cipher?.Security ?? Security.None;
            return ((access & (int)AccessMode3.AuthenticatedResponse) == 0 || (security & Security.Authentication) != 0) &&
                ((access & (int)AccessMode3.EncryptedResponse) == 0 || (security & Security.Encryption) != 0) &&
                GXDLMS.CanSignResponse(Settings, minimumPlaintextLength);
        }

        /// <summary>Checks the protection actually applied to the received request.</summary>
        /// <param name="access">Access flags for the requested operation.</param>
        /// <param name="cipheredCommand">Protection command wrapping the received request.</param>
        /// <returns>True if all required request protections were applied.</returns>
        internal bool HasRequiredRequestProtection(int access, Command cipheredCommand)
        {
            return ((access & (int)AccessMode3.DigitallySignedRequest) == 0 || cipheredCommand == Command.GeneralSigning) &&
                ((access & (int)AccessMode3.AuthenticatedRequest) == 0 || (Settings.ReceivedSecurity & Security.Authentication) != 0) &&
                ((access & (int)AccessMode3.EncryptedRequest) == 0 || (Settings.ReceivedSecurity & Security.Encryption) != 0);
        }

        /// <summary>
        /// Read selected item.
        /// </summary>
        /// <param name="args">Handled read requests.</param>
        internal void NotifyRead(ValueEventArgs[] args)
        {
            PreRead(args);
        }

        /// <summary>
        /// Read selected item.
        /// </summary>
        /// <param name="args">Handled read requests.</param>
        internal void NotifyPostRead(ValueEventArgs[] args)
        {
            PostRead(args);
        }

        /// <summary>
        /// Action is occurred.
        /// </summary>
        /// <param name="args">Handled action requests.</param>
        internal void NotifyPreAction(ValueEventArgs[] args)
        {
            PreAction(args);
        }

        /// <summary>
        /// Action is occurred.
        /// </summary>
        /// <param name="args">Handled action requests.</param>
        internal void NotifyPostAction(ValueEventArgs[] args)
        {
            PostAction(args);
        }

        /// <summary>
        /// Write selected item.
        /// </summary>
        /// <param name="args">Handled write requests.</param>
        internal void NotifyWrite(ValueEventArgs[] args)
        {
            PreWrite(args);
        }

        /// <summary>
        /// Write selected item.
        /// </summary>
        /// <param name="args">Handled write requests.</param>
        internal void NotifyPostWrite(ValueEventArgs[] args)
        {
            PostWrite(args);
        }

        /// <summary>
        /// Notify client from connection.
        /// </summary>
        /// <param name="connectionInfo">The connection information supplied to the server callback.</param>
        internal void NotifyConnected(GXDLMSConnectionEventArgs connectionInfo)
        {
            Connected(connectionInfo);
        }

        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSServer"/> using the supplied values.
        /// </summary>
        /// <param name="logicalNameReferencing">Whether logical name referencing is used.</param>
        /// <param name="type">Transport interface type.</param>
        public GXDLMSServer(bool logicalNameReferencing, InterfaceType type)
        {
            Settings = new GXDLMSSettings(true, type);
            Settings.Plc.Reset();
            Settings.Objects.Parent = this;
            Settings.ServerAddress = 1;
            Settings.ClientAddress = 16;
            Settings.UseLogicalNameReferencing = logicalNameReferencing;
            Reset();
            ExecutionTimes = new Dictionary<GXDLMSObject, DateTime>();
            if (type == InterfaceType.Plc)
            {
                Settings.MaxServerPDUSize = 134;
            }
            Settings.CryptoNotifier = new GXCryptoNotifier();
        }


        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSServer"/> using the supplied values.
        /// </summary>
        /// <param name="ln">Logical name settings.</param>
        /// <param name="type">Interface type.</param>
        public GXDLMSServer(GXDLMSAssociationLogicalName ln, InterfaceType type) : this(true, type)
        {
            Settings.Objects.Add(ln);
        }

        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSServer"/> using the supplied values.
        /// </summary>
        /// <param name="sn">Short name settings.</param>
        /// <param name="type">Interface type.</param>
        public GXDLMSServer(GXDLMSAssociationShortName sn, InterfaceType type) : this(false, type)
        {
            Settings.Objects.Add(sn);
        }

        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSServer"/> using the supplied values.
        /// </summary>
        /// <param name="ln">Logical name settings.</param>
        /// <param name="hdlc">HDLC settings.</param>
        public GXDLMSServer(GXDLMSAssociationLogicalName ln, GXDLMSHdlcSetup hdlc) : this(true, InterfaceType.HDLC)
        {
            Settings.Objects.Add(ln);
            Settings.Objects.Add(hdlc);
            Hdlc = hdlc;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSServer"/> using the supplied values.
        /// </summary>
        /// <param name="sn">Short name settings.</param>
        /// <param name="hdlc">HDLC settings.</param>
        public GXDLMSServer(GXDLMSAssociationShortName sn, GXDLMSHdlcSetup hdlc) : this(false, InterfaceType.HDLC)
        {
            Settings.Objects.Add(sn);
            Settings.Objects.Add(hdlc);
            Hdlc = hdlc;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSServer"/> using the supplied values.
        /// </summary>
        /// <param name="ln">Logical name settings.</param>
        /// <param name="wrapper">WRAPPER settings.</param>
        public GXDLMSServer(GXDLMSAssociationLogicalName ln, GXDLMSTcpUdpSetup wrapper) : this(true, InterfaceType.WRAPPER)
        {
            Settings.Objects.Add(ln);
            Settings.Objects.Add(wrapper);
            Wrapper = wrapper;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSServer"/> using the supplied values.
        /// </summary>
        /// <param name="sn">Short name settings.</param>
        /// <param name="wrapper">WRAPPER settings.</param>
        public GXDLMSServer(GXDLMSAssociationShortName sn, GXDLMSTcpUdpSetup wrapper) : this(false, InterfaceType.WRAPPER)
        {
            Settings.Objects.Add(sn);
            Settings.Objects.Add(wrapper);
            Wrapper = wrapper;
        }


        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSServer"/> using the supplied values.
        /// </summary>
        /// <param name="sn">Short name settings.</param>
        /// <param name="mac">IEC 61334-4-512 settings.</param>
        public GXDLMSServer(GXDLMSAssociationShortName sn, GXDLMSSFSKPhyMacSetUp mac) : this(false, InterfaceType.PlcHdlc)
        {
            Settings.Objects.Add(sn);
            Settings.Objects.Add(mac);
        }

        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSServer"/> using the supplied values.
        /// </summary>
        ///
        /// <param name="mac">IEC 61334-4-512 settings.</param>
        /// <param name="ln">Logical name association.</param>
        public GXDLMSServer(GXDLMSAssociationLogicalName ln, GXDLMSSFSKPhyMacSetUp mac) : this(true, InterfaceType.PlcHdlc)
        {
            Settings.Objects.Add(ln);
            Settings.Objects.Add(mac);
        }

        /// <summary>
        /// List of objects that meter supports.
        /// </summary>
        public GXDLMSObjectCollection Items
        {
            get
            {
                return Settings.Objects;
            }
        }

        /// <summary>
        /// Used authentication.
        /// </summary>
        public Authentication Authentication
        {
            get
            {
                return Settings.Authentication;
            }
        }


        /// <summary>
        /// Challenge Size.
        /// </summary>
        /// <remarks>
        /// Random challenge is used if value is zero.
        /// </remarks>
        public byte ChallengeSize
        {
            get
            {
                return Settings.ChallengeSize;
            }
            set
            {
                Settings.ChallengeSize = value;
            }
        }

        /// <summary>
        /// HDLC settings.
        /// </summary>
        public GXDLMSHdlcSetup Hdlc
        {
            get;
            set;
        }

        /// <summary>
        /// Wrapper settings.
        /// </summary>
        public GXDLMSTcpUdpSetup Wrapper
        {
            get;
            set;
        }

        /// <summary>
        /// Gateway settings.
        /// </summary>
        public GXDLMSGateway Gateway
        {
            get
            {
                return Settings.Gateway;
            }
            set
            {
                Settings.Gateway = value;
            }
        }

        /// <summary>
        /// GBT window size.
        /// </summary>
        public byte GBTWindowSize
        {
            get
            {
                return Settings.GbtWindowSize;
            }
            set
            {
                Settings.GbtWindowSize = value;
            }
        }

        /// <summary>
        /// HDLC connection settings.
        /// </summary>
        [Obsolete("Use HdlcSettings instead.")]
        public GXHdlcSettings Limits
        {
            get
            {
                return (GXHdlcSettings)Settings.Hdlc;
            }
        }

        /// <summary>
        /// HDLC connection settings.
        /// </summary>
        public GXHdlcSettings HdlcSettings
        {
            get
            {
                return Settings.Hdlc;
            }
        }

        /// <summary>
        /// Standard says that Time zone is from normal time to UTC in minutes.
        /// If meter is configured to use UTC time (UTC to normal time) set this to true.
        /// Example. Italy, Saudi Arabia and India standards are using UTC time zone, not DLMS standard time zone.
        /// </summary>
        public bool UseUtc2NormalTime
        {
            get
            {
                return Settings.UseUtc2NormalTime;
            }
            set
            {
                Settings.UseUtc2NormalTime = value;
            }
        }

        /// <summary>
        /// Expected Invocation (Frame) counter value.
        /// </summary>
        /// <remarks>
        /// If this value is set ciphered PDUs that are using smaller invocation counter values are rejected.
        /// Invocation counter value is not validate if value is zero.
        /// </remarks>
        public UInt64 ExpectedInvocationCounter
        {
            get
            {
                return Settings.ExpectedInvocationCounter;
            }
            set
            {
                Settings.ExpectedInvocationCounter = value;
            }
        }

        /// <summary>
        /// Some meters expect that Invocation Counter is increased for Authentication when connection is established.
        /// </summary>
        public bool IncreaseInvocationCounterForAuthentication
        {
            get
            {
                return Settings.IncreaseInvocationCounterForGMacAuthentication;
            }
            set
            {
                Settings.IncreaseInvocationCounterForGMacAuthentication = value;
            }
        }

        /// <summary>
        /// Skipped date time fields. This value can be used if meter can't handle deviation or status.
        /// </summary>
        public DateTimeSkips DateTimeSkips
        {
            get
            {
                return Settings.DateTimeSkips;
            }
            set
            {
                Settings.DateTimeSkips = value;
            }
        }

        /// <summary>
        /// Retrieves the maximum size of PDU receiver.
        /// </summary>
        /// <remarks>
        /// PDU size tells maximum size of PDU packet.
        /// Value can be from 0 to 0xFFFF. By default the value is 0xFFFF.
        /// </remarks>
        /// <seealso cref="UseLogicalNameReferencing"/>
        [DefaultValue(0xFFFF)]
        public ushort MaxReceivePDUSize
        {
            get
            {
                return Settings.MaxServerPDUSize;
            }
            set
            {
                Settings.MaxServerPDUSize = value;
            }
        }

        /// <summary>
        /// Determines, whether Logical, or Short name, referencing is used.
        /// </summary>
        /// <remarks>
        /// Referencing depends on the device to communicate with.
        /// Normally, a device supports only either Logical or Short name referencing.
        /// The referencing is defined by the device manufacturer.
        /// If the referencing is wrong, the SNMR message will fail.
        /// </remarks>
        /// <seealso cref="MaxReceivePDUSize"/>
        [DefaultValue(false)]
        public bool UseLogicalNameReferencing
        {
            get
            {
                return Settings.UseLogicalNameReferencing;
            }
            internal set
            {
                Settings.UseLogicalNameReferencing = value;
            }
        }

        /// <summary>
        /// Used priority.
        /// </summary>
        public Priority Priority
        {
            get
            {
                return Settings.Priority;
            }
            set
            {
                Settings.Priority = value;
            }
        }

        /// <summary>
        /// Used service class.
        /// </summary>
        public ServiceClass ServiceClass
        {
            get
            {
                return Settings.ServiceClass;
            }
            set
            {
                Settings.ServiceClass = value;
            }
        }

        /// <summary>
        /// Assigned association for the server.
        /// </summary>
        protected object AssignedAssociation
        {
            get
            {
                return Settings.AssignedAssociation;
            }
            set
            {
                if (value == null || value is GXDLMSAssociationLogicalName || value is GXDLMSAssociationShortName)
                {
                    Settings.AssignedAssociation = value;
                }
                else
                {
                    throw new ArgumentOutOfRangeException(Properties.Resources.InvalidAssociationType);
                }
            }
        }

        /// <summary>
        /// Set starting packet index. Default is One based, but some meters use Zero based value. Usually this is not used.
        /// </summary>
        public UInt32 StartingBlockIndex
        {
            get
            {
                return Settings.StartingBlockIndex;
            }
            set
            {
                Settings.StartingBlockIndex = value;
            }
        }

        /// <summary>
        /// Invoke ID.
        /// </summary>
        public byte InvokeID
        {
            get
            {
                return Settings.InvokeID;
            }
            set
            {
                Settings.InvokeID = value;
            }
        }

        /// <summary>
        /// Determines the type of the connection
        /// </summary>
        /// <remarks>
        /// All DLMS meters do not support the IEC 62056-47 standard.
        /// If the device does not support the standard, and the connection is made
        /// using TCP/IP, set the type to InterfaceType.General.
        /// </remarks>
        public InterfaceType InterfaceType
        {
            get
            {
                return Settings.InterfaceType;
            }
            internal set
            {
                Settings.InterfaceType = value;
            }
        }

        /// <summary>
        /// Functionality what client is ask from the meter meter updates this value and tells what it can offer.
        /// </summary>
        /// <remarks>
        /// When connection is made client tells what kind of services it want's to use.
        /// Meter returns functionality what it can offer.
        /// </remarks>
        public Conformance NegotiatedConformance { get { return Settings.NegotiatedConformance; } }

        /// <summary>Gets or sets the proposed server services.</summary>
        public Conformance Conformance
        {
            get
            {
                return Settings.ProposedConformance;
            }
            set
            {
                Settings.ProposedConformance = value;
            }
        }

        /// <summary>
        ///  Close server.
        /// </summary>
        public virtual void Close()
        {
            foreach (GXDLMSObject it in Items)
            {
                it.Stop(this);
            }
        }

        /// <summary>
        ///  Initialize server.
        /// </summary>
        /// <remarks>
        /// This must call after server objects are set.
        /// </remarks>
        public void Initialize()
        {
            Initialize(false);
        }

        /// <summary>
        ///  Initialize server.
        /// </summary>
        /// <remarks>
        /// This must call after server objects are set.
        /// </remarks>
        /// <param name="manually">If true, server handle objects and all data are updated manually.</param>
        public void Initialize(bool manually)
        {
            GXDLMSObject associationObject = null;
            _initialized = true;
            if (manually)
            {
                return;
            }
            if (InterfaceType == InterfaceType.HdlcWithModeE)
            {
                if (string.IsNullOrEmpty(_flaID))
                {
                    throw new Exception(Properties.Resources.InvalidFLAGID);
                }
                if (LocalPortSetup == null)
                {
                    throw new Exception(Properties.Resources.DefaultLocalPortSetupIsNotSet);
                }

            }
            for (int pos = 0; pos != Items.Count; ++pos)
            {
                GXDLMSObject it = Items[pos];
                if (this.UseLogicalNameReferencing &&
                        (string.IsNullOrEmpty(it.LogicalName) || it.LogicalName.Split('.').Length != 6))
                {
                    throw new Exception(Properties.Resources.InvalidLogicalName);
                }
                it.Start(this);
                if (it is GXDLMSAssociationShortName && !UseLogicalNameReferencing)
                {
                    if ((it as GXDLMSAssociationShortName).ObjectList.Count == 0)
                    {
                        (it as GXDLMSAssociationShortName).ObjectList.AddRange(this.Items);
                    }
                    associationObject = it;
                }
                else if (it is GXDLMSAssociationLogicalName && UseLogicalNameReferencing)
                {
                    GXDLMSAssociationLogicalName ln = it as GXDLMSAssociationLogicalName;
                    if (ln.ObjectList.Count == 0)
                    {
                        ln.ObjectList.AddRange(this.Items);
                    }
                    associationObject = it;
                    if (Settings.ProposedConformance != 0)
                    {
                        ln.XDLMSContextInfo.Conformance = Settings.ProposedConformance;
                    }
                }
                else if (!(it is IGXDLMSBase))//Remove unsupported items.
                {
                    Debug.WriteLine(it.ObjectType.ToString() + " not supported.");
                    Items.RemoveAt(pos);
                    --pos;
                }
            }
            if (associationObject == null)
            {
                if (UseLogicalNameReferencing)
                {
                    GXDLMSAssociationLogicalName ln = new GXDLMSAssociationLogicalName();
                    ln.XDLMSContextInfo.MaxReceivePduSize = ln.XDLMSContextInfo.MaxSendPduSize = Settings.MaxServerPDUSize;
                    ln.XDLMSContextInfo.Conformance = Settings.ProposedConformance;
                    ln.ObjectList.AddRange(Items);
                    Items.Add(ln);
                }
                else
                {
                    GXDLMSAssociationShortName it = new GXDLMSAssociationShortName();
                    it.ObjectList.AddRange(Items);
                    Items.Add(it);
                }
            }
            //Arrange items by Short Name.
            UpdateShortNames(false);
        }

        /// <summary>
        /// Update short names.
        /// </summary>
        protected void UpdateShortNames()
        {
            UpdateShortNames(true);
        }

        /// <summary>
        /// Update short names.
        /// </summary>
        /// <param name="force">Whether to reassign existing short names.</param>
        private void UpdateShortNames(bool force)
        {
            //Arrange items by Short Name.
            int sn = 0xA0;
            int offset, count;
            if (!this.UseLogicalNameReferencing)
            {
                foreach (GXDLMSObject it in Items)
                {
                    if (!(it is GXDLMSAssociationShortName ||
                        it is GXDLMSAssociationLogicalName))
                    {
                        //Generate Short Name if not given.
                        if (force || it.ShortName == 0)
                        {
                            it.ShortName = (ushort)sn;
                            //Add method index addresses.
                            GXDLMS.GetActionInfo(it.ObjectType, out offset, out count);
                            if (count != 0)
                            {
                                sn += offset + (8 * count);
                            }
                            else //If there are no methods.
                            {
                                //Add attribute index addresses.
                                sn += 8 * (it as IGXDLMSBase).GetAttributeCount();
                            }
                        }
                        else
                        {
                            sn = it.ShortName;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Reset after connection is closed.
        /// </summary>
        public void Reset()
        {
            Reset(false);
        }

        /// <summary>
        /// Reset settings when connection is made or close.
        /// </summary>
        /// <param name="connected">Whether settings are reset for an established connection.</param>
        public void Reset(bool connected)
        {
            Settings.protocolVersion = null;
            // Reset Ephemeral keys.
            Settings.EphemeralBlockCipherKey = null;
            Settings.EphemeralBroadcastBlockCipherKey = null;
            Settings.EphemeralAuthenticationKey = null;
            Settings.EphemeralKek = null;
            transaction = null;
            Settings.BlockIndex = 1;
            Settings.Count = Settings.Index = 0;
            Settings.Connected = ConnectionState.None;
            Settings.PendingSignedResponse = false;
            Settings.ReceivedSecurity = Security.None;
            _replyData.Clear();
            _receivedData.Clear();
            Settings.Password = null;
            if (!connected)
            {
                _info.Clear();
                Settings.ServerAddress = 0;
                Settings.ClientAddress = 0;
                AssignedAssociation = null;
            }
            Settings.Authentication = Authentication.None;
            if (Settings.Cipher != null)
            {
                if (!connected)
                {
                    Settings.Cipher.Reset();
                }
                else
                {
                    Settings.Cipher.Security = (byte)Security.None;
                }
            }
            _dataReceived = DateTime.MinValue;
            _lastConnectionInfo = null;
            Settings.GbtCount = 0;
        }

        ///<summary>
        /// Handles client request.
        /// </summary>
        ///<param name="buff">Received data from the client. </param>
        ///<returns>
        ///Response to the request. Response is null if request packet is not complete.
        ///</returns>
        public virtual byte[] HandleRequest(byte[] buff)
        {
            return HandleRequest(buff, new GXDLMSConnectionEventArgs());
        }

        ///<summary>
        /// Handles client request.
        /// </summary>
        ///<param name="buff">
        /// Received data from the client. </param>
        ///<returns>
        ///Response to the request. Response is null if request packet is not complete.
        ///</returns>
        /// <param name="connectionInfo">Connection information for the request.</param>
        public virtual byte[] HandleRequest(byte[] buff, GXDLMSConnectionEventArgs connectionInfo)
        {
            GXServerReply sr = new GXServerReply(buff);
            sr.ConnectionInfo = connectionInfo;
            HandleRequest(sr);
            return sr.Reply;
        }

        /// <summary>
        /// Wraps a response PDU in the configured transport framing.
        /// </summary>
        /// <param name="cmd">The protocol command to examine or encode.</param>
        /// <param name="frame">The HDLC frame control byte.</param>
        /// <param name="data">The PDU buffer positioned at the fields to process.</param>
        /// <param name="final">Whether this is the final response frame.</param>
        /// <returns>The framed response bytes.</returns>
        private byte[] AddPduToFrame(Command cmd, byte frame, GXByteBuffer data, bool final)
        {
            byte[] reply;
            switch (InterfaceType)
            {
                case InterfaceType.WRAPPER:
                    reply = GXDLMS.GetWrapperFrame(Settings, cmd, data);
                    break;
                case InterfaceType.HDLC:
                case InterfaceType.HdlcWithModeE:
                    reply = GXDLMS.GetHdlcFrame(Settings, frame, data, final);
                    break;
                case InterfaceType.Plc:
                case InterfaceType.PlcHdlc:
                    reply = GXDLMS.GetMacFrame(Settings, frame, 0, data);
                    break;
                case InterfaceType.PDU:
                    reply = data.Array();
                    data.Clear();
                    break;
                case InterfaceType.CoAP:
                    reply = GXDLMS.GetCoAPFrame(Settings, cmd, data, RequestTypes.None);
                    break;
                default:
                    throw new Exception(string.Format(System.Globalization.CultureInfo.CurrentCulture, Properties.Resources.UnknownInterfaceType, InterfaceType));
            }
            return reply;
        }

        /// <summary>
        /// Find IEC frame. Sometimes there are extra bytes or multiple packets on the data so they are removed.
        /// </summary>
        /// <returns>True when a complete IEC packet has been found; otherwise, false.</returns>
        private bool GetIecPacket()
        {
            if (_receivedData.Size < 5)
            {
                return false;
            }
            int eop = -1;
            int bop = -1;
            //Find EOP.
            for (int pos = _receivedData.Size - 2; pos != 2; --pos)
            {
                if (_receivedData.GetUInt8(pos) == 0x0D &&
                    _receivedData.GetUInt8(pos + 1) == 0x0A)
                {
                    eop = pos;
                    break;
                }
            }
            if (eop == -1)
            {
                return false;
            }
            //Find BOP
            byte ch;
            for (int pos = eop - 1; pos != -1; --pos)
            {
                ch = _receivedData.GetUInt8(pos);
                if (ch == 6 ||
                    (pos + 2 < _receivedData.Size && ch == '/' &&
                        _receivedData.GetUInt8(pos + 1) == '?' &&
                        _receivedData.GetUInt8(pos + 2) == '!'))
                {
                    bop = pos;
                    break;
                }
            }
            if (bop == -1)
            {
                return false;
            }
            _receivedData.Position = bop;
            return true;
        }

        /// <summary>UTC arrival time of the last HDLC octet for inter-character timeout checks.</summary>
        private DateTime _lastHdlcOctet;

        /// <summary>Handles received transport bytes and produces a server reply.</summary>
        /// <param name="sr">Request bytes and transport reply state.</param>
        public virtual void HandleRequest(GXServerReply sr)
        {
            sr.Reply = null;
            if (!sr.IsStreaming && (sr.Data == null || sr.Data.Length == 0))
            {
                return;
            }
            if (!_initialized)
            {
                throw new Exception(Properties.Resources.ServerNotInitialized);
            }
            try
            {
                if (!sr.IsStreaming)
                {
                    if ((Settings.InterfaceType == InterfaceType.HDLC || Settings.InterfaceType == InterfaceType.HdlcWithModeE) &&
                        _receivedData.Size != 0 && (DateTime.UtcNow - _lastHdlcOctet).TotalMilliseconds >= (Hdlc == null ? 500 : Hdlc.InterCharachterTimeout))
                    {
                        _receivedData.Clear();
                    }
                    _lastHdlcOctet = DateTime.UtcNow;
                    _receivedData.Set(sr.Data);
                    bool first = Settings.ServerAddress == 0 && Settings.ClientAddress == 0;
                    //If using optical probe.
                    if (Settings.InterfaceType == InterfaceType.HdlcWithModeE)
                    {
                        if (Settings.Connected == ConnectionState.None)
                        {
                            //If IEC packet not found.
                            if (!GetIecPacket())
                            {
                                return;
                            }
                            if (_receivedData.GetUInt8(_receivedData.Position) == 6)
                            {
                                //User changes the baud rate.
                                //Only Mode E is allowed.
                                if (_receivedData.GetUInt8(_receivedData.Position + 1) != 0x32 || _receivedData.GetUInt8(_receivedData.Position + 3) != 0x32)
                                {
                                    _receivedData.Clear();
                                    return;
                                }
                                BaudRate baudrate = (BaudRate)_receivedData.GetUInt8(_receivedData.Position + 2) - '0';
                                if (baudrate > LocalPortSetup.ProposedBaudrate)
                                {
                                    baudrate = LocalPortSetup.ProposedBaudrate;
                                }
                                _receivedData.Clear();
                                //Return used baud rate.
                                Settings.Connected = ConnectionState.Iec;
                                //"2" //(HDLC protocol procedure) (Binary mode)
                                //Set mode E.
                                sr.Reply = new byte[] { 0x06,
                                    //"2" HDLC protocol procedure (Mode E)
                                    (byte)'2', 
                                    //Send Baud rate character
                                    (byte)('0' + baudrate), 
                                    //Mode control character
                                    (byte)'2', 13, 10 };
                                //Change the baud rate.
                                sr.NewBaudRate = 300 << (int)baudrate;
                            }
                            else if (_receivedData.GetUInt8(_receivedData.Position) == '/')
                            {
                                string meterAddress = ASCIIEncoding.ASCII.GetString(_receivedData.SubArray(_receivedData.Position + 3, _receivedData.Available - 5));
                                //If meter address is wrong.
                                if (meterAddress != "" && meterAddress != LocalPortSetup.DeviceAddress)
                                {
                                    _receivedData.Clear();
                                    return;
                                }
                                _receivedData.Clear();
                                _receivedData.SetUInt8((byte)'/');
                                //Add flag ID.
                                _receivedData.Set(ASCIIEncoding.ASCII.GetBytes(_flaID));
                                //Add proposed baud rate.
                                _receivedData.SetUInt8('0' + LocalPortSetup.ProposedBaudrate);
                                //Add device address.
                                _receivedData.Add(LocalPortSetup.DeviceAddress);
                                _receivedData.Add("\r\n");
                                sr.Reply = _receivedData.Array();
                                _receivedData.Clear();
                            }
                            return;
                        }
                    }
                    try
                    {
                        Settings.ReceivedSecurity = Security.None;
                        GXDLMS.GetData(Settings, _receivedData, _info, null);
                    }
                    catch (GXDLMSExceptionResponse ex)
                    {
                        _dataReceived = DateTime.Now;
                        _lastConnectionInfo = sr.ConnectionInfo;
                        _receivedData.Size = 0;
                        sr.Reply = ReportExceptionResponse(ex);
                        _info.Clear();
                        return;
                    }
                    catch (Exception)
                    {
                        _dataReceived = DateTime.Now;
                        _lastConnectionInfo = sr.ConnectionInfo;
                        _receivedData.Size = 0;
                        if (_info.Command == Command.GeneralSigning)
                        {
                            sr.Reply = ReportExceptionResponse(new GXDLMSExceptionResponse(ExceptionStateError.ServiceNotAllowed, ExceptionServiceError.DecipheringError, 0));
                        }
                        else if (!(GXDLMS.UseHdlc(Settings.InterfaceType) && _info.Command == Command.None))
                        {
                            sr.Reply = ReportError(_info.Command, ErrorCode.HardwareFault);
                        }
                        _info.Clear();
                        return;
                    }
                    //If all data is not received yet.
                    if (!_info.IsComplete)
                    {
                        return;
                    }
                    _receivedData.Clear();
                    sr.Command = _info.Command;
                    if (GXDLMS.UseHdlc(Settings.InterfaceType) && Hdlc != null && Hdlc.InactivityTimeout > 0 &&
                        _dataReceived != DateTime.MinValue && (DateTime.Now-_dataReceived).TotalSeconds >= Hdlc.InactivityTimeout)
                    {
                        Reset(true);
                        Settings.ResetFrameSequence();
                    }
                    if (_info.Command == Command.DisconnectRequest && Settings.Connected == ConnectionState.None)
                    {
                        // Check is data send to this server.
                        if (IsTarget(Settings.ServerAddress,
                                      Settings.ClientAddress))
                        {
                            sr.Reply = GXDLMS.GetHdlcFrame(Settings, (byte)Command.DisconnectMode, _replyData);
                        }
                        _info.Clear();
                        return;
                    }
                    if ((first || _info.Command == Command.Snrm ||
                        (Settings.InterfaceType == InterfaceType.WRAPPER && _info.Command == Command.Aarq)) &&
                        Settings.InterfaceType != InterfaceType.PDU)
                    {
                        // Check is data send to this server.
                        if (!IsTarget(Settings.ServerAddress,
                                      Settings.ClientAddress))
                        {
                            _info.Clear();
                            Settings.ClientAddress = Settings.ServerAddress = 0;
                            return;
                        }
                    }
                    if (GXDLMS.UseHdlc(Settings.InterfaceType) && _info.Command != Command.Snrm && _info.Command != Command.DisconnectRequest)
                    {
                        if ((Settings.Connected & ConnectionState.Hdlc) == 0)
                        {
                            sr.Reply=GXDLMS.GetHdlcFrame(Settings,(byte)Command.DisconnectMode,new GXByteBuffer()); _info.Clear(); return;
                        }
                        if (Settings.HdlcSequenceError != 0)
                        {
                            if (Settings.HdlcSequenceError == 2)
                            {
                                sr.Reply=GXDLMS.GetHdlcFrame(Settings,(byte)Command.UnacceptableFrame,new GXByteBuffer());
                            }
                            else
                            {
                                sr.Reply=GXDLMS.GetHdlcFrame(Settings,(byte)((((((Settings.ReceiverFrame>>1)&7)+1)&7)<<5)|0x11),new GXByteBuffer());
                            }
                            _info.Clear(); _dataReceived=DateTime.Now; return;
                        }
                    }
                    //If the next frame is request from the client.
                    if ((_info.MoreData & RequestTypes.Frame) == RequestTypes.Frame)
                    {
                        _dataReceived = DateTime.Now;
                        _lastConnectionInfo = sr.ConnectionInfo;
                        sr.Reply = GXDLMS.GetHdlcFrame(Settings, Settings.ReceiverReady(), _replyData);
                        return;
                    }
                    if (_info.IsComplete && _info.Command == Command.DataNotificationConfirm && _info.MoreData == RequestTypes.None)
                    {
                        foreach (GXDLMSObject item in Items)
                        {
                            if (item is GXDLMSPushSetup push && push.HandlePushConfirmation(_info))
                            {
                                break;
                            }
                        }
                        _info.Clear();
                        sr.Reply = null;
                        return;
                    }
                    //Update command if transaction and next frame is asked.
                    if (_info.Command == Command.None)
                    {
                        if (transaction != null)
                        {
                            _info.Command = transaction.command;
                        }
                        else if (_replyData.Size == 0)
                        {
                            sr.Reply = GXDLMS.GetHdlcFrame(Settings, Settings.KeepAlive(), _replyData);
                            _info.Clear();
                            _dataReceived = DateTime.Now;
                            return;
                        }
                    }
                    //Check inactivity time out.
                    if ((Settings.InterfaceType == InterfaceType.HDLC || 
                        Settings.InterfaceType == InterfaceType.HdlcWithModeE || 
                        Settings.InterfaceType == InterfaceType.PlcHdlc) &&
                        Hdlc != null && Hdlc.InactivityTimeout != 0)
                    {
                        if (_info.Command != Command.Snrm)
                        {
                            int elapsed = (int)(DateTime.Now - _dataReceived).TotalSeconds;
                            //If inactivity time out is elapsed.
                            if (elapsed >= Hdlc.InactivityTimeout)
                            {
                                Reset();
                                UpdateDefaultBaudRate(sr);
                                return;
                            }
                        }
                    }
                    else if (Settings.InterfaceType == InterfaceType.WRAPPER && 
                        Wrapper != null && Wrapper.InactivityTimeout != 0)
                    {
                        if (_info.Command != Command.Aarq)
                        {
                            int elapsed = (int)(DateTime.Now - _dataReceived).TotalSeconds;
                            //If inactivity time out is elapsed.
                            if (elapsed >= Wrapper.InactivityTimeout)
                            {
                                Reset();
                                return;
                            }
                        }
                    }
                }
                else
                {
                    if (sr.Command != Command.None)
                    {
                        _info.Command = sr.Command;
                    }
                    else
                    {
                        //If GBT is streaming.
                        _info.Command = Command.GeneralBlockTransfer;
                    }
                }
                try
                {
                    sr.Reply = HandleCommand(_info.Command, _info.Data, sr, _info.CipheredCommand, true);
                }
                catch (Exception)
                {
                    _receivedData.Size = 0;
                    if (InterfaceType == InterfaceType.HDLC || InterfaceType == InterfaceType.HdlcWithModeE)
                    {
                        sr.Reply = GXDLMS.GetHdlcFrame(Settings, (byte)Command.UnacceptableFrame, _replyData);
                    }
                }
                _info.Clear();
                _dataReceived = DateTime.Now;
                _lastConnectionInfo = sr.ConnectionInfo;
                // Save command if there is more data available.
                // This is needed when Windows size is bigger than one.
                if ((sr.MoreData & RequestTypes.Frame) != 0)
                {
                    _info.Command = sr.Command;
                    _info.MoreData |= RequestTypes.Frame;
                }
            }
            catch (GXDLMSConfirmedServiceError e)
            {
                Debug.WriteLine(e.ToString());
                _replyData.Clear();
                _replyData.Set(GenerateConfirmedServiceError(e.ConfirmedServiceError, e.ServiceError, e.ServiceErrorValue));
                _info.Clear();
                sr.Reply = AddPduToFrame(_info.Command, 0, _replyData, true);
            }
            catch (Exception ex)
            {
                Debug.WriteLine(ex.ToString());
                if (_info.Command != Command.None)
                {
                    sr.Reply = ReportError(_info.Command, ErrorCode.HardwareFault);
                    _info.Clear();
                }
                else
                {
                    Reset();
                    if (Settings.Connected == ConnectionState.Dlms)
                    {
                        Settings.Connected &= ~ConnectionState.Dlms;
                        Disconnected(sr.ConnectionInfo);
                        UpdateDefaultBaudRate(sr);
                    }
                }
            }
        }

        /// <summary>
        /// Restores the default local-port baud rate in the server reply when a mode change is needed.
        /// </summary>
        /// <param name="sr">The server reply and transport state to update.</param>
        private void UpdateDefaultBaudRate(GXServerReply sr)
        {
            if (Settings.InterfaceType == InterfaceType.HdlcWithModeE)
            {
                sr.NewBaudRate = 300 << (int)LocalPortSetup.DefaultBaudrate;
            }
        }

        /// <summary>
        /// Generate confirmed service error.
        /// </summary>
        /// <param name="service">Confirmed service error.</param>
        /// <param name="type">Service error.</param>
        /// <param name="code">code</param>
        /// <returns>The encoded confirmed-service-error PDU.</returns>
        internal static byte[] GenerateConfirmedServiceError(ConfirmedServiceError service, ServiceError type, byte code)
        {
            return new byte[] { (byte)Command.ConfirmedServiceError, (byte)service, (byte)type, code };
        }


        /// <summary>
        /// Handle received command.
        /// </summary>
        /// <param name="cmd">Command</param>
        /// <param name="data">Received data.</param>
        /// <param name="sr">The server reply containing transport, streaming, and connection state.</param>
        /// <param name="cipheredCommand">Ciphered command.</param>
        /// <param name="addFrame">Frame is not add when GBT is used.</param>
        /// <returns>The generated response bytes, with transport framing when requested.</returns>
        private byte[] HandleCommand(
            Command cmd,
            GXByteBuffer data,
            GXServerReply sr,
            Command cipheredCommand,
            bool addFrame)
        {
            if (cipheredCommand == Command.None)
            {
                Settings.ReceivedSecurity = Security.None;
            }
            byte frame = 0;
            if (GXDLMS.UseHdlc(Settings.InterfaceType) && _replyData.Size != 0)
            {
                //Get next frame.
                frame = Settings.NextSend(false);
            }
            if (Settings.UseLogicalNameReferencing && (cmd == Command.ReadRequest || cmd == Command.WriteRequest) ||
                !Settings.UseLogicalNameReferencing && (cmd == Command.GetRequest || cmd == Command.SetRequest || cmd == Command.MethodRequest))
            {
                if (GXDLMS.UseHdlc(Settings.InterfaceType))
                {
                    _replyData.Set(GXCommon.LLCReplyBytes);
                }
                _replyData.SetUInt8(Command.ExceptionResponse);
                _replyData.SetUInt8(ExceptionStateError.ServiceNotAllowed);
                _replyData.SetUInt8(ExceptionServiceError.ServiceNotSupported);
                cmd = Command.None;
            }
            switch (cmd)
            {
                case Command.AccessRequest:
                    if (data.Size != 0)
                    {
                        try
                        {
                            GXDLMSLNCommandHandler.HandleAccessRequest(Settings, this, data, _replyData, null, cipheredCommand);
                        }
                        catch (ArgumentException)
                        {
                            return ReportExceptionResponse(new GXDLMSExceptionResponse(ExceptionStateError.ServiceNotAllowed, ExceptionServiceError.ServiceNotSupported, 0));
                        }
                        if (_replyData.Size == 0)
                        {
                            if (GXDLMS.UseHdlc(Settings.InterfaceType))
                                Settings.ReceiverReady();
                            return null;
                        }
                    }
                    break;
                case Command.SetRequest:
                    GXDLMSLNCommandHandler.HandleSetRequest(Settings, this, data, _replyData, null, cipheredCommand);
                    break;
                case Command.WriteRequest:
                    GXDLMSSNCommandHandler.HandleWriteRequest(Settings, this, data, _replyData, null, cipheredCommand);
                    break;
                case Command.GetRequest:
                    if (data.Size != 0)
                    {
                        GXDLMSLNCommandHandler.HandleGetRequest(Settings, this, data, _replyData, null, cipheredCommand);
                    }
                    break;
                case Command.ReadRequest:
                    GXDLMSSNCommandHandler.HandleReadRequest(Settings, this, data, _replyData, null, cipheredCommand);
                    break;
                case Command.MethodRequest:
                    if (data.Size != 0)
                    {
                        GXDLMSLNCommandHandler.HandleMethodRequest(Settings, this, data, sr.ConnectionInfo, _replyData, null, cipheredCommand);
                    }
                    break;
                case Command.Snrm:
                    HandleSnrmRequest(data);
                    frame = (byte)Command.Ua;
                    Settings.Connected = ConnectionState.Hdlc;
                    break;
                case Command.Aarq:
                    HandleAarqRequest(data, sr.ConnectionInfo);
                    break;
                case Command.ReleaseRequest:
                    HandleReleaseRequest(data, sr.ConnectionInfo);
                    Settings.Connected &= ~ConnectionState.Dlms;
                    Disconnected(sr.ConnectionInfo);
                    AssignedAssociation = null;
                    break;
                case Command.DisconnectRequest:
                    GenerateDisconnectRequest();
                    if (Settings.Connected > ConnectionState.None)
                    {
                        if ((Settings.Connected & ConnectionState.Dlms) != 0)
                        {
                            Disconnected(sr.ConnectionInfo);
                        }
                        Settings.Connected = ConnectionState.None;
                        AssignedAssociation = null;
                        UpdateDefaultBaudRate(sr);
                    }
                    frame = (byte)Command.Ua;
                    break;
                case Command.GeneralBlockTransfer:
                    if (!HandleGeneralBlockTransfer(data, sr, cipheredCommand))
                    {
                        return null;
                    }
                    break;
                case Command.DiscoverRequest:
                    Settings.Plc.ParseDiscoverRequest(data);
                    bool newMeter = Settings.Plc.MacSourceAddress == 0xFFE && Settings.Plc.MacDestinationAddress == 0xFFF;
                    return Settings.Plc.DiscoverReport(Settings.Plc.SystemTitle, newMeter);
                case Command.RegisterRequest:
                    Settings.Plc.ParseRegisterRequest(data);
                    return Settings.Plc.DiscoverReport(Settings.Plc.SystemTitle, false);
                case Command.GeneralSigning:
                    break;
                case Command.PingRequest:
                    break;
                case Command.None:
                    //Get next frame.
                    break;
                default:
                    throw new Exception(string.Format(System.Globalization.CultureInfo.CurrentCulture, Properties.Resources.InvalidCommandValue, (int)cmd));
            }
            byte[] reply;
            if (addFrame)
            {
                bool final = true;
                if ((Settings.InterfaceType == InterfaceType.HDLC ||
                    Settings.InterfaceType == InterfaceType.HdlcWithModeE) &&
                    _replyData.Available > Settings.Hdlc.MaxInfoTX)
                {
                    sr.MoreData |= RequestTypes.Frame;
                    if (sr.HdlcWindowCount == 0 && Settings.Hdlc.WindowSizeTX != 1)
                    {
                        sr.HdlcWindowCount = Settings.Hdlc.WindowSizeTX;
                        if (frame == 0)
                        {
                            frame = Settings.NextSend(true);
                        }
                    }
                    if (sr.HdlcWindowCount != 0)
                    {
                        --sr.HdlcWindowCount;
                    }
                    //Reset final bit.
                    if (sr.HdlcWindowCount != 0)
                    {
                        final = false;
                    }
                }
                else
                {
                    sr.MoreData &= ~RequestTypes.Frame;
                    sr.HdlcWindowCount = 0;
                }
                sr.GbtCount = Settings.GbtCount;
                reply = AddPduToFrame(cmd, frame, _replyData, final);
            }
            else
            {
                reply = null;
            }
            if (cmd == Command.DisconnectRequest ||
                (cmd == Command.ReleaseRequest && !GXDLMS.UseHdlc(InterfaceType)))
            {
                Reset();
            }
            return reply;
        }

        /// <summary>
        /// Wraps a custom response PDU in a transport frame.
        /// </summary>
        /// <param name="command">DLMS command for the response.</param>
        /// <param name="data">Data to process.</param>
        /// <returns>Encoded response bytes.</returns>
        public byte[] CustomFrameRequest(Command command, GXByteBuffer data)
        {
            GXByteBuffer tmp = new GXByteBuffer();
            //If gateway is used.
            if (Settings.Gateway != null)
            {
                tmp.SetUInt8(Command.GatewayResponse);
                tmp.SetUInt8(Settings.Gateway.NetworkId);
                tmp.SetUInt8((byte)Settings.Gateway.PhysicalDeviceAddress.Length);
                tmp.Set(Settings.Gateway.PhysicalDeviceAddress);
            }
            tmp.Set(data);
            return AddPduToFrame(command, 0, tmp, true);
        }

        /// <summary>
        /// Processes general block transfer data, acknowledgements, and streaming response state.
        /// </summary>
        /// <param name="data">The PDU buffer positioned at the fields to process.</param>
        /// <param name="sr">The server reply and transport state to update.</param>
        /// <param name="cipheredCommand">The outer protected command, or None for an unprotected request.</param>
        /// <returns>True when a response frame can be generated; false when an acknowledgement is suppressed.</returns>
        private bool HandleGeneralBlockTransfer(GXByteBuffer data, GXServerReply sr, Command cipheredCommand)
        {
            //If GBT data is in multiple frames.
            if (_replyData.Available != 0)
            {
                return true;
            }
            //Next PDU is not generated streaming is on progress.
            if ((sr.MoreData & RequestTypes.Frame) == 0)
            {
                byte bc = 0;
                UInt16 blockNumberAck = 0, blockNumber = 0;
                if (!sr.IsStreaming && data.Available != 0)
                {
                    //BlockControl
                    bc = data.GetUInt8();
                    //Block number.
                    blockNumber = data.GetUInt16();
                    //Block number acknowledged.
                    blockNumberAck = data.GetUInt16();
                    int len = GXCommon.GetObjectCount(data);
                    if (len > data.Size - data.Position)
                    {
                        _replyData.Set(GXDLMSServer.GenerateConfirmedServiceError(ConfirmedServiceError.InitiateError,
                        ServiceError.Service, (byte)Service.Unsupported));
                    }
                }
                if (transaction != null)
                {
                    if (transaction.targets != null &&
                        (transaction.command == Command.GetRequest || transaction.command == Command.MethodResponse))
                    {
                        // Get request for next data block
                        if (sr.GbtCount == 0)
                        {
                            ++Settings.BlockNumberAck;
                            sr.GbtCount = (byte)(bc & 0x3F);
                        }
                        if (transaction.command == Command.GetRequest)
                        {
                            GXDLMSLNCommandHandler.GetRequestNextDataBlock(Settings, 0, this, data, _replyData, null, true, cipheredCommand);
                        }
                        else
                        {
                            GXDLMSLNCommandHandler.MethodRequestNextDataBlock(Settings, 0, this, data, _replyData, null, true, cipheredCommand);
                        }
                        if (sr.GbtCount != 0)
                        {
                            --sr.GbtCount;
                        }
                        if (transaction == null)
                        {
                            sr.GbtCount = 0;
                        }
                        //Save server GBT window size to settings because sr is lost.
                        if (Settings.IsServer)
                        {
                            Settings.GbtCount = sr.GbtCount;
                        }
                    }
                    else
                    {
                        transaction.AllBlocksSigned &= cipheredCommand == Command.GeneralSigning;
                        transaction.BlockSecurity &= Settings.ReceivedSecurity;
                        transaction.data.Set(data);
                        //Send ACK.
                        bool igonoreAck = (bc & 0x40) != 0 && (blockNumberAck * GBTWindowSize) + 1 > blockNumber;
                        UInt16 windowSize = Settings.GbtWindowSize;
                        UInt16 bn = (UInt16)Settings.BlockIndex;
                        if ((bc & 0x80) != 0)
                        {
                            CompleteGeneralBlockTransfer(sr, cipheredCommand);
                            return true;
                        }
                        if (igonoreAck)
                        {
                            return false;
                        }
                        _replyData.Clear();
                        if (GXDLMS.UseHdlc(Settings.InterfaceType))
                        {
                            _replyData.Set(GXCommon.LLCReplyBytes);
                        }
                        _replyData.SetUInt8(Command.GeneralBlockTransfer);
                        _replyData.SetUInt8((byte)(0x80 | windowSize));
                        ++Settings.BlockIndex;
                        _replyData.SetUInt16(bn);
                        _replyData.SetUInt16(blockNumber);
                        _replyData.SetUInt8(0);
                    }
                }
                else if (data.Available != 0)
                {
                    transaction = new GXDLMSLongTransaction(null, (Command)data.GetUInt8(), data)
                    {
                        AllBlocksSigned = cipheredCommand == Command.GeneralSigning,
                        BlockSecurity = Settings.ReceivedSecurity
                    };
                    //Send ACK.
                    bool igonoreAck = (bc & 0x40) != 0 && (blockNumberAck * GBTWindowSize) + 1 > blockNumber;
                    UInt16 windowSize = Settings.GbtWindowSize;
                    UInt16 bn = (UInt16)Settings.BlockIndex;
                    if ((bc & 0x80) != 0)
                    {
                        CompleteGeneralBlockTransfer(sr, cipheredCommand);
                        return true;
                    }
                    if (igonoreAck)
                    {
                        return false;
                    }
                    _replyData.Clear();
                    if (GXDLMS.UseHdlc(Settings.InterfaceType))
                    {
                        _replyData.Set(GXCommon.LLCReplyBytes);
                    }
                    _replyData.SetUInt8(Command.GeneralBlockTransfer);
                    _replyData.SetUInt8((byte)(0x80 | windowSize));
                    ++Settings.BlockIndex;
                    _replyData.SetUInt16(bn);
                    _replyData.SetUInt16(blockNumber);
                    _replyData.SetUInt8(0);
                }
            }
            return true;
        }

        /// <summary>Dispatches a complete GBT request after its outer protection is established.</summary>
        /// <param name="sr">Server request and reply state.</param>
        /// <param name="cipheredCommand">Protection command wrapping the received request.</param>
        private void CompleteGeneralBlockTransfer(GXServerReply sr, Command cipheredCommand)
        {
            GXDLMSLongTransaction completed = transaction;
            transaction = null;
            _replyData.Clear();
            Command command = completed.command;
            GXByteBuffer request = completed.data;
            if (command == Command.GeneralSigning)
            {
                GXByteBuffer envelope = new GXByteBuffer();
                envelope.SetUInt8(command);
                envelope.Set(request);
                GXReplyData decoded = new GXReplyData { Data = envelope, IsComplete = true };
                GXDLMS.GetPdu(Settings, decoded);
                if (decoded.CipheredCommand != Command.GeneralSigning)
                {
                    throw new GXDLMSCipherException(Properties.Resources.TheGBTRequestCouldNotBeVerified);
                }
                command = decoded.Command;
                request = decoded.Data;
                cipheredCommand = decoded.CipheredCommand;
            }
            else
            {
                Settings.ReceivedSecurity = completed.BlockSecurity;
                if (!completed.AllBlocksSigned && cipheredCommand == Command.GeneralSigning)
                {
                    cipheredCommand = Command.None;
                }
            }
            _replyData.Add(HandleCommand(command, request, sr, cipheredCommand, false));
        }

        /// <summary>
        /// Creates a framed DLMS exception response.
        /// </summary>
        /// <param name="ex">Exception response to encode.</param>
        /// <returns>Encoded response bytes.</returns>
        protected byte[] ReportExceptionResponse(GXDLMSExceptionResponse ex)
        {
            GXByteBuffer bb = new GXByteBuffer();
            // GetLNPdu and GetSNPdu add the LLC header when framing the response.
            bb.SetUInt8(ExceptionStateError.ServiceNotAllowed);
            bb.SetUInt8(ex.ExceptionServiceError);
            if (ex.ExceptionServiceError == ExceptionServiceError.InvocationCounterError)
            {
                _replyData.SetUInt32((UInt32)Settings.ExpectedInvocationCounter);
            }
            if (Settings.UseLogicalNameReferencing)
            {
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.ExceptionResponse, 1, bb, null, 0xFF, _info.CipheredCommand);
                GXDLMS.GetLNPdu(p, _replyData);
            }
            else
            {
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, Command.ExceptionResponse, 1, 0, null, bb);
                GXDLMS.GetSNPdu(p, _replyData);
            }
            return AddPduToFrame(Command.ExceptionResponse, 0, _replyData, true);
        }

        /// <summary>
        /// Creates a framed error response for the specified command.
        /// </summary>
        /// <param name="cmd">DLMS command for which an error is reported.</param>
        /// <param name="error">DLMS error code to include in the response.</param>
        /// <returns>Encoded response bytes.</returns>
        protected byte[] ReportError(Command cmd, ErrorCode error)
        {
            if (cmd == Command.GloGetRequest || cmd == Command.GloSetRequest || cmd == Command.GloMethodRequest ||
                cmd == Command.DedGetRequest || cmd == Command.DedSetRequest || cmd == Command.DedMethodRequest)
            {
                // The received protected PDU could not be decoded. Do not feed its
                // outer command to the plain-response ciphering mapper.
                _replyData.Clear();
                if (GXDLMS.UseHdlc(Settings.InterfaceType))
                {
                    _replyData.Set(GXCommon.LLCReplyBytes);
                }
                _replyData.SetUInt8(Command.ExceptionResponse);
                _replyData.SetUInt8(ExceptionStateError.ServiceNotAllowed);
                _replyData.SetUInt8(ExceptionServiceError.DecipheringError);
                return AddPduToFrame(Command.ExceptionResponse, 0, _replyData, true);
            }
            switch (cmd)
            {
                case Command.ReadRequest:
                    cmd = Command.ReadResponse;
                    break;
                case Command.WriteRequest:
                    cmd = Command.WriteResponse;
                    break;
                case Command.GetRequest:
                    cmd = Command.GetResponse;
                    break;
                case Command.SetRequest:
                    cmd = Command.SetResponse;
                    break;
                case Command.MethodRequest:
                    cmd = Command.MethodResponse;
                    break;
                case Command.GeneralSigning:
                case Command.GeneralCiphering:
                case Command.GeneralDedCiphering:
                case Command.GeneralGloCiphering:
                    cmd = Command.ExceptionResponse;
                    break;
                default:
                    //Return HW error and close connection..
                    break;
            }
            if (Settings.UseLogicalNameReferencing)
            {
                GXDLMS.GetLNPdu(new GXDLMSLNParameters(Settings, 0, cmd, 1, null, null, (byte)error, _info.CipheredCommand), _replyData);
            }
            else
            {
                GXByteBuffer bb = new GXByteBuffer();
                bb.SetUInt8(error);
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, cmd, 1, (byte)error, null, bb);
                GXDLMS.GetSNPdu(p, _replyData);
            }
            return AddPduToFrame(cmd, 0, _replyData, true);
        }

        ///<summary>
        ///Parse AARQ request that client send and returns AARE request.
        /// </summary>
        /// <param name="connectionInfo">The connection information supplied to server callbacks.</param>
        /// <param name="data">The received PDU buffer positioned at the request fields.</param>
        private void HandleAarqRequest(GXByteBuffer data, GXDLMSConnectionEventArgs connectionInfo)
        {
            GXByteBuffer error = null;
            AssociationResult result = AssociationResult.Accepted;
            Settings.CtoSChallenge = null;
            if (!Settings.UseCustomChallenge)
            {
                Settings.StoCChallenge = null;
            }
            // Reset settings for wrapper and raw PDU.
            if (Settings.InterfaceType == InterfaceType.WRAPPER ||
                Settings.InterfaceType == InterfaceType.PDU)
            {
                Reset(true);
            }
            object ret;
            byte name;
            try
            {
                ret = GXAPDU.ParsePDU(Settings, Settings.Cipher, data, null, null);
                if (Settings.DLMSVersion > 6)
                {
                    Settings.DLMSVersion = 6;
                }
                if (Convert.ToInt32(ret) == 0 &&
                    (Settings.LastInitiateCommand != Command.InitiateRequest || (Settings.AssociationFields & 1) == 0))
                {
                    throw new GXDLMSException(AssociationResult.PermanentRejected, SourceDiagnostic.NoReasonGiven);
                }
                if (ret is ExceptionServiceError e)
                {
                    if (GXDLMS.UseHdlc(Settings.InterfaceType))
                    {
                        _replyData.Set(GXCommon.LLCReplyBytes);
                    }
                    _replyData.SetUInt8(Command.ExceptionResponse);
                    _replyData.SetUInt8(ExceptionStateError.ServiceNotAllowed);
                    _replyData.SetUInt8(e);
                    if (e == ExceptionServiceError.InvocationCounterError)
                    {
                        _replyData.SetUInt32((UInt32)Settings.ExpectedInvocationCounter);
                    }
                    return;
                }
                if (!(ret is AcseServiceProvider))
                {
                    if (ret is ApplicationContextName)
                    {
                        name = (byte)ret;
                        result = AssociationResult.PermanentRejected;
                        ret = SourceDiagnostic.ApplicationContextNameNotSupported;
                    }
                    else if (Settings.NegotiatedConformance == Conformance.None)
                    {
                        result = AssociationResult.PermanentRejected;
                        ret = SourceDiagnostic.NoReasonGiven;
                        error = new GXByteBuffer();
                        error.SetUInt8(0xE);
                        error.SetUInt8(ConfirmedServiceError.InitiateError);
                        error.SetUInt8(ServiceError.Initiate);
                        error.SetUInt8(Initiate.IncompatibleConformance);
                    }
                    //If PDU is too low.
                    else if (Settings.MaxPduSize < 64)
                    {
                        result = AssociationResult.PermanentRejected;
                        ret = SourceDiagnostic.NoReasonGiven;
                        error = new GXByteBuffer();
                        error.SetUInt8(0xE);
                        error.SetUInt8(ConfirmedServiceError.InitiateError);
                        error.SetUInt8(ServiceError.Initiate);
                        error.SetUInt8(Initiate.PduSizeTooShort);
                    }
                    else if (Settings.DLMSVersion < 6)
                    {
                        Settings.DLMSVersion = 6;
                        result = AssociationResult.PermanentRejected;
                        ret = SourceDiagnostic.NoReasonGiven;
                        error = new GXByteBuffer();
                        error.SetUInt8(0xE);
                        error.SetUInt8(ConfirmedServiceError.InitiateError);
                        error.SetUInt8(ServiceError.Initiate);
                        error.SetUInt8(Initiate.DlmsVersionTooLow);
                    }
                    else if ((SourceDiagnostic)ret != SourceDiagnostic.None)
                    {
                        result = AssociationResult.PermanentRejected;
                        ret = SourceDiagnostic.ApplicationContextNameNotSupported;
                        InvalidConnection(connectionInfo);
                    }
                    else
                    {
                        if (AssignedAssociation is GXDLMSAssociationLogicalName ln2 &&
                            ln2.AuthenticationMechanismName.MechanismId != Settings.Authentication)
                        {
                            ret = SourceDiagnostic.AuthenticationFailure;
                        }
                        else
                        {
                            ret = ValidateAuthentication(Settings.Authentication, Settings.Password);
                        }
                        if ((SourceDiagnostic)ret != SourceDiagnostic.None)
                        {
                            result = AssociationResult.PermanentRejected;
                            InvalidConnection(connectionInfo);
                        }
                        else if (Settings.Authentication > Authentication.Low)
                        {
                            // If High authentication is used.
                            result = AssociationResult.Accepted;
                            ret = SourceDiagnostic.AuthenticationRequired;
                            if (UseLogicalNameReferencing)
                            {
                                GXDLMSAssociationLogicalName ln = null;
                                if (AssignedAssociation is GXDLMSAssociationLogicalName ln3)
                                {
                                    ln = ln3;
                                }
                                else
                                {
                                    ln = (GXDLMSAssociationLogicalName)Items.FindByLN(ObjectType.AssociationLogicalName, "0.0.40.0.0.255");
                                    if (ln == null)
                                    {
                                        ln = (GXDLMSAssociationLogicalName)NotifyFindObject(ObjectType.AssociationLogicalName, 0, "0.0.40.0.0.255");
                                    }
                                }
                                if (ln != null)
                                {
                                    ln.AssociationStatus = AssociationStatus.AssociationPending;
                                }
                                //Update association settings using system title.
                                //ECDSA needs this.
                                AssignedAssociation = ln;
                            }
                        }
                        else
                        {
                            if (UseLogicalNameReferencing)
                            {
                                GXDLMSAssociationLogicalName ln = null;
                                if (AssignedAssociation is GXDLMSAssociationLogicalName ln3)
                                {
                                    ln = ln3;
                                }
                                else
                                {
                                    if (ln == null)
                                    {
                                        ln = (GXDLMSAssociationLogicalName)Items.FindByLN(ObjectType.AssociationLogicalName, "0.0.40.0.0.255");
                                        if (ln == null)
                                        {
                                            ln = (GXDLMSAssociationLogicalName)NotifyFindObject(ObjectType.AssociationLogicalName, 0, "0.0.40.0.0.255");
                                        }
                                    }
                                }
                                if (ln != null)
                                {
                                    ln.AssociationStatus = AssociationStatus.Associated;
                                }
                            }
                            Connected(connectionInfo);
                            Settings.Connected |= ConnectionState.Dlms;
                        }
                    }
                }
                else if (result == AssociationResult.Accepted && Convert.ToByte(ret) != 0)
                {
                    result = AssociationResult.PermanentRejected;
                }
            }
            catch (GXDLMSConfirmedServiceError e)
            {
                result = AssociationResult.PermanentRejected;
                ret = SourceDiagnostic.NoReasonGiven;
                error = new GXByteBuffer(GenerateConfirmedServiceError(e.ConfirmedServiceError, e.ServiceError, e.ServiceErrorValue));
            }
            catch (GXDLMSException e)
            {
                result = e.Result;
                ret = (SourceDiagnostic)e.Diagnostic;
            }
            if (Settings.Authentication > Authentication.Low && !Settings.UseCustomChallenge)
            {
                // If High authentication is used.
                Settings.StoCChallenge = GXSecure.GenerateChallenge(Settings.Authentication, Settings.ChallengeSize);
            }
            if (GXDLMS.UseHdlc(Settings.InterfaceType))
            {
                _replyData.Set(GXCommon.LLCReplyBytes);
            }
            // Generate AARE packet.
            GXAPDU.GenerateAARE(Settings, _replyData, result, ret, Settings.Cipher, error, null);
        }

        /// <summary>
        /// Handles release request.
        /// </summary>
        /// <param name="data">Received data.</param>
        /// <param name="connectionInfo">Connection info.</param>
        private void HandleReleaseRequest(GXByteBuffer data, GXDLMSConnectionEventArgs connectionInfo)
        {
            //Return error if connection is not established.
            if ((Settings.Connected & ConnectionState.Dlms) == 0)
            {
                _replyData.Add(GenerateConfirmedServiceError(ConfirmedServiceError.InitiateError,
                              ServiceError.Service, (byte)Service.Unsupported));
                return;
            }
            int length = GXAPDU.GetAssociationLength(data);
            if (length != data.Available || data.GetUInt8() != 0x80 ||
                GXAPDU.GetAssociationLength(data) != 1)
            {
                throw new ArgumentException(Properties.Resources.InvalidReleaseRequest);
            }
            byte reason = data.GetUInt8();
            bool hasInformation = data.Available != 0;
            if (hasInformation)
            {
                if (data.GetUInt8() != 0xBE)
                {
                    throw new ArgumentException(Properties.Resources.InvalidReleaseUserInformation);
                }
                // Verify against a private copy: a rejected release must not
                // replace the active key, counter or negotiated parameters.
                GXDLMSSettings verification = new GXDLMSSettings(true, Settings.InterfaceType);
                verification.Cipher = Settings.Cipher == null ? null : new GXCiphering(Settings.Cipher.SystemTitle);
                Settings.CopyTo(verification);
                verification.CryptoNotifier = Settings.CryptoNotifier;
                Settings.CopyReceiveCounterTo(verification);
                if (verification.Cipher != null)
                {
                    verification.Cipher.DedicatedKey = Settings.Cipher.DedicatedKey;
                    verification.Cipher.SecurityPolicy = Settings.Cipher.SecurityPolicy;
                }
                ExceptionServiceError error = GXAPDU.ParseUserInformation(verification, verification.Cipher, data, null);
                if (error != ExceptionServiceError.None ||
                    verification.LastInitiateCommand != Command.InitiateRequest ||
                    verification.DLMSVersion != Settings.DLMSVersion ||
                    verification.ClientProposedConformance != Settings.ClientProposedConformance ||
                    verification.ClientPduSize != Settings.ClientPduSize ||
                    (Settings.Cipher != null &&
                    (verification.Cipher.Security != Settings.Cipher.Security ||
                    verification.Cipher.SecuritySuite != Settings.Cipher.SecuritySuite ||
                    !SameReleaseKey(verification.Cipher.DedicatedKey, Settings.Cipher.DedicatedKey))))
                {
                    throw new ArgumentException(Properties.Resources.ReleaseParametersDoNotMatchTheAssociation);
                }
            }
            else if (Settings.Cipher != null && Settings.Cipher.Security != Security.None)
            {
                throw new ArgumentException(Properties.Resources.ProtectedReleaseUserInformationIsRequired);
            }
            if (GXDLMS.UseHdlc(Settings.InterfaceType))
            {
                _replyData.Set(0, GXCommon.LLCReplyBytes);
            }
            GXByteBuffer body = new GXByteBuffer();
            body.SetUInt8(0x80);
            body.SetUInt8(1);
            body.SetUInt8(reason);
            if (hasInformation)
            {
                byte[] tmp = GXAPDU.GetUserInformation(Settings, Settings.Cipher);
                GXByteBuffer information = new GXByteBuffer();
                information.SetUInt8(4);
                GXCommon.SetObjectCount(tmp.Length, information);
                information.Set(tmp);
                body.SetUInt8(0xBE);
                GXCommon.SetObjectCount(information.Size, body);
                body.Set(information);
            }
            if (Settings.Gateway != null && Settings.Gateway.PhysicalDeviceAddress != null)
            {
                _replyData.SetUInt8(Command.GatewayResponse);
                _replyData.SetUInt8(Settings.Gateway.NetworkId);
                _replyData.SetUInt8((byte)Settings.Gateway.PhysicalDeviceAddress.Length);
                _replyData.Set(Settings.Gateway.PhysicalDeviceAddress);
            }

            _replyData.SetUInt8(0x63);
            GXCommon.SetObjectCount(body.Size, _replyData);
            _replyData.Set(body);
        }

        /// <summary>Compares the keys used during release.</summary>
        /// <param name="first">First key.</param>
        /// <param name="second">Second key.</param>
        /// <returns>True if both keys are absent or have equal contents.</returns>
        private static bool SameReleaseKey(byte[] first, byte[] second)
        {
            return first == null ? second == null : second != null && GXCommon.Compare(first, second);
        }

        ///<summary>
        /// Parses the SNRM request and negotiates HDLC link parameters.
        /// </summary>
        /// <param name="data">HDLC negotiation parameters from the client.</param>
        private void HandleSnrmRequest(GXByteBuffer data)
        {
            //Initialize default settings.
            if (Hdlc != null)
            {
                Settings.Hdlc.Update(Hdlc);
            }
            else
            {
                Settings.Hdlc.MaxInfoRX = GXHdlcSettingsDefault.DefaultMaxInfoRX;
                Settings.Hdlc.MaxInfoTX = GXHdlcSettingsDefault.DefaultMaxInfoTX;
                Settings.Hdlc.WindowSizeRX = GXHdlcSettingsDefault.DefaultWindowSizeRX;
                Settings.Hdlc.WindowSizeTX = GXHdlcSettingsDefault.DefaultWindowSizeTX;
            }
            GXDLMS.ParseSnrmUaResponse(data, Settings);
            Reset(true);
            if (Hdlc != null)
            {
                //If client wants send larger HDLC frames what meter accepts.
                if (Settings.Hdlc.MaxInfoTX > Hdlc.MaximumInfoLengthReceive)
                {
                    Settings.Hdlc.MaxInfoTX = (UInt16)Hdlc.MaximumInfoLengthReceive;
                }
                //If client wants receive larger HDLC frames what meter accepts.
                if (Settings.Hdlc.MaxInfoRX > Hdlc.MaximumInfoLengthTransmit)
                {
                    Settings.Hdlc.MaxInfoRX = (UInt16)Hdlc.MaximumInfoLengthTransmit;
                }
                //If client asks higher window size what meter accepts.
                if (Settings.Hdlc.WindowSizeTX > Hdlc.WindowSizeTransmit)
                {
                    Settings.Hdlc.WindowSizeTX = (byte)Hdlc.WindowSizeReceive;
                }
                //If client asks higher window size what meter accepts.
                if (Settings.Hdlc.WindowSizeRX > Hdlc.WindowSizeReceive)
                {
                    Settings.Hdlc.WindowSizeRX = (byte)Hdlc.WindowSizeTransmit;
                }
            }
            _replyData.SetUInt8(0x81); // FromatID
            _replyData.SetUInt8(0x80); // GroupID
            _replyData.SetUInt8(0); // Length
            _replyData.SetUInt8(HDLCInfo.MaxInfoTX);
            GXDLMS.AppendHdlcParameter(_replyData, Settings.Hdlc.MaxInfoTX);
            _replyData.SetUInt8(HDLCInfo.MaxInfoRX);
            GXDLMS.AppendHdlcParameter(_replyData, Settings.Hdlc.MaxInfoRX);
            _replyData.SetUInt8(HDLCInfo.WindowSizeTX);
            _replyData.SetUInt8(4);
            _replyData.SetUInt32(Settings.Hdlc.WindowSizeTX);
            _replyData.SetUInt8(HDLCInfo.WindowSizeRX);
            _replyData.SetUInt8(4);
            _replyData.SetUInt32(Settings.Hdlc.WindowSizeRX);
            _replyData.SetUInt8(2, (byte)(_replyData.Size - 3));
        }

        ///<summary>
        ///Generates disconnect request.
        /// </summary>
        private void GenerateDisconnectRequest()
        {
            //Return error if connection is not established.
            if ((Settings.Connected & ConnectionState.Hdlc) == 0)
            {
                _replyData.Add(GenerateConfirmedServiceError(ConfirmedServiceError.InitiateError,
                              ServiceError.Service, (byte)Service.Unsupported));
                return;
            }

            _replyData.SetUInt8(0x81); // FromatID
            _replyData.SetUInt8(0x80); // GroupID
            _replyData.SetUInt8(0); // Length

            _replyData.SetUInt8(HDLCInfo.MaxInfoTX);
            GXDLMS.AppendHdlcParameter(_replyData, Settings.Hdlc.MaxInfoTX);

            _replyData.SetUInt8(HDLCInfo.MaxInfoRX);
            GXDLMS.AppendHdlcParameter(_replyData, Settings.Hdlc.MaxInfoRX);

            _replyData.SetUInt8(HDLCInfo.WindowSizeTX);
            _replyData.SetUInt8(4);
            _replyData.SetUInt32(Settings.Hdlc.WindowSizeTX);

            _replyData.SetUInt8(HDLCInfo.WindowSizeRX);
            _replyData.SetUInt8(4);
            _replyData.SetUInt32(Settings.Hdlc.WindowSizeRX);

            int len = _replyData.Position - 3;
            _replyData.SetUInt8(2, (byte)len); // Length.
        }

        /// <summary>
        /// Add value of COSEM object to byte buffer.
        /// </summary>
        /// <param name="obj">COSEM object.</param>
        /// <param name="index">Attribute index.</param>
        /// <param name="buff">Byte buffer.</param>
        /// <remarks>
        /// AddData method can be used with GetDataNotificationMessage -method.
        /// DLMS spesification do not specify the structure of Data-Notification body.
        /// So each manufacture can sent different data.
        /// </remarks>
        /// <param name="settings">DLMS communication settings.</param>
        internal static void AddData(GXDLMSSettings settings, GXDLMSObject obj, int index, GXByteBuffer buff)
        {
            DataType dt;
            object value = (obj as IGXDLMSBase).GetValue(settings, new ValueEventArgs(settings, obj, index, 0, null));
            dt = obj.GetDataType(index);
            if (dt == DataType.None && value != null)
            {
                dt = GXDLMSConverter.GetDLMSDataType(value);
            }
            GXCommon.SetData(settings, buff, dt, value);
        }

        /// <summary>
        /// Add value of COSEM object to byte buffer.
        /// </summary>
        /// <param name="obj">COSEM object.</param>
        /// <param name="index">Attribute index.</param>
        /// <param name="buff">Byte buffer.</param>
        /// <remarks>
        /// AddData method can be used with GetDataNotificationMessage -method.
        /// DLMS spesification do not specify the structure of Data-Notification body.
        /// So each manufacture can sent different data.
        /// </remarks>
        /// <seealso cref="GenerateDataNotificationMessages(DateTime, byte[])"/>
        public void AddData(GXDLMSObject obj, int index, GXByteBuffer buff)
        {
            AddData(Settings, obj, index, buff);
        }

        /// <summary>
        /// Generates data notification message(s).
        /// </summary>
        /// <param name="time">Date time. Set To Min or Max if not added</param>
        /// <param name="data">Notification body.</param>
        /// <returns>Generated data notification message(s).</returns>
        public byte[][] GenerateDataNotificationMessages(DateTime time, byte[] data)
        {
            byte[][] reply;
            if (UseLogicalNameReferencing)
            {
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.DataNotification, 0, null, new GXByteBuffer(data), 0xff, Command.None);
                p.time = time;
                reply = GXDLMS.GetLnMessages(p);
            }
            else
            {
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, Command.DataNotification, 1, 0, new GXByteBuffer(data), null);
                reply = GXDLMS.GetSnMessages(p);
            }
            if ((Settings.ProposedConformance & Conformance.GeneralBlockTransfer) == 0 && reply.Length != 1)
            {
                throw new ArgumentException(Properties.Resources.DataIsNotFitToOnePDU);
            }
            return reply;
        }

        /// <summary>
        /// Generates data notification message(s).
        /// </summary>
        /// <param name="time">Date time. Set To Min or Max if not added</param>
        /// <param name="data">Notification body.</param>
        /// <returns>Generated data notification message(s).</returns>
        public byte[][] GenerateDataNotificationMessages(DateTime time, GXByteBuffer data)
        {
            byte[][] reply;
            if (UseLogicalNameReferencing)
            {
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.DataNotification, 0, null, data, 0xff, Command.None);
                p.time = time;
                p.time.Skip |= DateTimeSkips.Ms;
                reply = GXDLMS.GetLnMessages(p);
            }
            else
            {
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, Command.DataNotification, 1, 0, data, null);
                reply = GXDLMS.GetSnMessages(p);
            }
            return reply;
        }

        /// <summary>Poll from the transport loop. Send returned frames, if any, on the original connection.</summary>
        /// <param name="push">Push setup holding the pending notification and retry policy.</param>
        /// <param name="timeoutSeconds">Seconds to wait for confirmation before applying the repetition delay.</param>
        /// <returns>Frames to resend on the original connection, or an empty array when no retry is due.</returns>
        /// <exception cref="InvalidOperationException">Logical name referencing is disabled or the protection mode has changed.</exception>
        public byte[][] RetryPush(GXDLMSPushSetup push, uint timeoutSeconds)
        {
            return GXDLMSNotify.SendConfirmed(Settings, push, default, null, timeoutSeconds);
        }

        /// <summary>
        /// Generates push setup message.
        /// </summary>
        /// <param name="date"> Date time. Set To Min or Max if not added.</param>
        /// <param name="push">Target Push object.</param>
        /// <returns>Generated data notification message(s).</returns>
        public byte[][] GeneratePushSetupMessages(DateTime date, GXDLMSPushSetup push)
        {
            if (push == null)
            {
                throw new ArgumentNullException("push");
            }
            GXByteBuffer buff = new GXByteBuffer();
            buff.SetUInt8((byte)DataType.Structure);
            GXCommon.SetObjectCount(push.PushObjectList.Count, buff);
            foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in push.PushObjectList)
            {
                AddData(it.Key, it.Value.AttributeIndex, buff);
            }
            if (push.Version >= 2 && push.PushOperationMethod == Gurux.DLMS.Objects.Enums.PushOperationMethod.Confirmed)
            {
                return GXDLMSNotify.SendConfirmed(Settings, push, date, buff.Array());
            }
            var previous = Settings.ServiceClass;
            try
            {
                Settings.ServiceClass = ServiceClass.UnConfirmed;
                return GenerateDataNotificationMessages(date, buff);
            }
            finally
            {
                Settings.ServiceClass = previous;
            }
        }

        /// <summary>
        /// Run the background processes.
        /// </summary>
        /// <returns>Wait time in seconds before the next event is triggered.</returns>
        /// <param name="wait">Wait handle used by the background process.</param>
        public int Run(EventWaitHandle wait)
        {
            _waiting = wait;
            return Run(DateTime.Now);
        }

        /// <summary>
        /// Runs due server tasks synchronously using UTC meter time.
        /// </summary>
        /// <param name="now">Current meter time, including its UTC offset.</param>
        /// <returns>The delay until the next check, or null if no task is pending.</returns>
        /// <remarks>
        /// Serialize calls with request processing. Schedules are evaluated at whole-second
        /// precision, but the delay accounts for the fractional part of the current second.
        /// </remarks>
        public TimeSpan? Run(DateTimeOffset now)
        {
            DateTime utc = now.UtcDateTime;
            DateTime currentSecond = utc.AddTicks(-(utc.Ticks % TimeSpan.TicksPerSecond));
            DateTime next = RunTasks(currentSecond, DateTime.MaxValue);
            if (next == DateTime.MaxValue)
            {
                return null;
            }
            return next > utc ? next - utc : TimeSpan.Zero;
        }

        /// <summary>Runs due tasks at whole-second precision.</summary>
        /// <param name="now">Current meter time.</param>
        /// <returns>Seconds until the next check, capped at one day.</returns>
        internal int Run(DateTime now)
        {
            now = now.AddTicks(-(now.Ticks % TimeSpan.TicksPerSecond));
            DateTime next = RunTasks(now, now.AddDays(1));
            return (int)Math.Ceiling((next - now).TotalSeconds);
        }

        /// <summary>Processes due meter tasks and connection timeouts.</summary>
        /// <param name="now">Current meter time.</param>
        /// <param name="next">Upper bound for the next check.</param>
        /// <returns>Earliest deadline found or the supplied upper bound.</returns>
        private DateTime RunTasks(DateTime now, DateTime next)
        {
            foreach (GXDLMSProfileGeneric it in Items.GetObjects(ObjectType.ProfileGeneric))
            {
                if (it.CapturePeriod != 0)
                {
                    long seconds = new DateTimeOffset(now).ToUnixTimeSeconds();
                    long remainder = seconds % it.CapturePeriod;
                    UpdateNext(ref next, now.AddSeconds(it.CapturePeriod - remainder));
                    if (remainder == 0)
                    {
                        ExecutionTimes[it] = now;
                        InvokeScheduledAction(it, 2, null);
                    }
                }
            }

            foreach (GXDLMSActionSchedule it in Items.GetObjects(ObjectType.ActionSchedule))
            {
                if (it.Target == null || it.ExecutionTime == null)
                {
                    continue;
                }
                ExecutionTimes.TryGetValue(it, out DateTime executed);
                foreach (GXDateTime time in it.ExecutionTime)
                {
                    if (time == null)
                    {
                        continue;
                    }
                    bool due = MatchesSchedule(time, now);
                    bool run = executed < now && due;
                    UpdateNext(ref next, NextScheduledDate(due ? now.AddSeconds(1) : now, time));
                    if (run)
                    {
                        foreach (GXDLMSScript script in it.Target.Scripts)
                        {
                            if (script.Id != it.ExecutedScriptSelector)
                            {
                                continue;
                            }
                            foreach (GXDLMSScriptAction action in script.Actions)
                            {
                                if (action == null)
                                {
                                    break;
                                }
                                if (action.Target is GXDLMSPushSetup push &&
                                    !IsPushWindowActive(push, now))
                                {
                                    ExecutionTimes[it] = now;
                                    continue;
                                }
                                ExecutionTimes[it] = now;
                                ValueEventArgs parent = new ValueEventArgs(this, it.Target, 1, 0, it.ExecutedScriptSelector);
                                parent.Internal = true;
                                if (GXDLMSScriptTable.ExecuteAction(Settings, parent, action) != ErrorCode.Ok)
                                {
                                    break;
                                }
                            }
                        }
                    }
                }
            }

            foreach (GXDLMSActivityCalendar it in Items.GetObjects(ObjectType.ActivityCalendar))
            {
                RunActivityCalendar(it, now, ref next);
            }

            List<KeyValuePair<GXDLMSObject, int>> list = new List<KeyValuePair<GXDLMSObject, int>>();
            List<ValueEventArgs> connectionActions = new List<ValueEventArgs>();
            foreach (GXDLMSAutoConnect it in Items.GetObjects(ObjectType.AutoConnect))
            {
                foreach (var time in it.CallingWindow)
                {
                    if (CompareWindow(time.Key, now) != 1 && CompareWindow(time.Value, now) != -1)
                    {
                        if (!ExecutionTimes.TryGetValue(it, out DateTime executed) || executed < now)
                        {
                            ExecutionTimes[it] = now;
                            ValueEventArgs e = new ValueEventArgs(this, it, 1, 0, null);
                            e.action = true;
                            e.Internal = true;
                            PreAction(new ValueEventArgs[] { e });
                            if (!e.Handled && e.Error == ErrorCode.Ok)
                            {
                                // Keep the existing hook for opening outbound connections.
                                list.Add(new KeyValuePair<GXDLMSObject, int>(it, e.Index));
                                connectionActions.Add(e);
                            }
                        }
                    }
                    UpdateNext(ref next, NextScheduledDate(now.AddSeconds(1), time.Key));
                }
            }
            if (list.Count != 0)
            {
                Execute(list);
                foreach (ValueEventArgs e in connectionActions)
                {
                    PostAction(new ValueEventArgs[] { e });
                }
            }

            if (Settings.PreEstablishedSystemTitle != null || (Settings.Connected & ConnectionState.Dlms) != 0)
            {
                int timeout = 0;
                if (GXDLMS.UseHdlc(InterfaceType) && Hdlc != null)
                {
                    timeout = Hdlc.InactivityTimeout;
                }
                else if (InterfaceType == InterfaceType.WRAPPER && Wrapper != null)
                {
                    timeout = Wrapper.InactivityTimeout;
                }
                if (timeout != 0)
                {
                    DateTime received = now.Kind == DateTimeKind.Utc ? _dataReceived.ToUniversalTime() : _dataReceived;
                    DateTime expires = received.AddSeconds(timeout);
                    if (expires <= now)
                    {
                        Disconnected(_lastConnectionInfo ?? new GXDLMSConnectionEventArgs { ServerAddress = Settings.ServerAddress });
                        Reset();
                    }
                    else
                    {
                        UpdateNext(ref next, expires);
                    }
                }
            }
            return next;
        }

        /// <summary>Keeps the earlier of two task deadlines.</summary>
        /// <param name="next">Earliest known deadline, updated when an earlier task is found.</param>
        /// <param name="value">Candidate deadline.</param>
        private static void UpdateNext(ref DateTime next, DateTime value)
        {
            if (value < next)
            {
                next = value;
            }
        }

        /// <summary>Resolves the next occurrence of a meter schedule.</summary>
        /// <param name="now">Current meter time.</param>
        /// <param name="time">Schedule to evaluate.</param>
        /// <returns>Next occurrence or the maximum date if none is scheduled.</returns>
        private static DateTime NextScheduledDate(DateTime now, GXDateTime time)
        {
            if (time == null || ((time.Skip & DateTimeSkips.Year) == 0 && time.Value.Year < now.Year))
            {
                return DateTime.MaxValue;
            }
            GXDateTime template = time.CopyExact();
            template.Skip |= DateTimeSkips.Ms;
            try
            {
                return GXDateTime.GetNextScheduledDate(now, template, true);
            }
            catch (ArgumentOutOfRangeException)
            {
                return DateTime.MaxValue;
            }
        }

        /// <summary>Tests whether a scheduled action is due.</summary>
        /// <param name="time">Scheduled action time.</param>
        /// <param name="now">Current meter time.</param>
        /// <returns>True if the schedule matches the current time.</returns>
        private static bool MatchesSchedule(GXDateTime time, DateTime now)
        {
            return NextScheduledDate(now, time) == now;
        }

        /// <summary>Compares a window boundary using the meter clock fields.</summary>
        /// <param name="value">Window boundary.</param>
        /// <param name="now">Current meter time.</param>
        /// <returns>Comparison result for the boundary relative to the meter time.</returns>
        private static int CompareWindow(GXDateTime value, DateTime now)
        {
            if (now.Kind == DateTimeKind.Utc)
            {
                // Compare uses LocalDateTime. Keep the meter fields unchanged.
                value = value.CopyExact();
                value.Value = new DateTimeOffset(DateTime.SpecifyKind(value.Value.DateTime, DateTimeKind.Local));
            }
            return value.Compare(now);
        }

        /// <summary>Tests the configured push communication windows.</summary>
        /// <param name="push">Push setup defining the windows.</param>
        /// <param name="now">Current meter time.</param>
        /// <returns>True if the push may be sent now.</returns>
        private static bool IsPushWindowActive(GXDLMSPushSetup push, DateTime now)
        {
            if (push.CommunicationWindow.Count == 0)
            {
                return true;
            }
            foreach (var window in push.CommunicationWindow)
            {
                if (CompareWindow(window.Key, now) != 1 && CompareWindow(window.Value, now) == 1)
                {
                    return true;
                }
            }
            return false;
        }

        /// <summary>Invokes a scheduled COSEM method through the server callbacks.</summary>
        /// <param name="target">Object receiving the action.</param>
        /// <param name="index">Method index.</param>
        /// <param name="parameter">Method argument.</param>
        private void InvokeScheduledAction(GXDLMSObject target, int index, object parameter)
        {
            ValueEventArgs e = new ValueEventArgs(this, target, index, 0, parameter);
            e.action = true;
            e.Internal = true;
            ValueEventArgs[] args = { e };
            PreAction(args);
            if (!e.Handled && e.Error == ErrorCode.Ok)
            {
                ((IGXDLMSBase)target).Invoke(Settings, e);
                PostAction(args);
            }
        }

        /// <summary>Runs due calendar actions and updates the next check.</summary>
        /// <param name="calendar">Activity calendar to evaluate.</param>
        /// <param name="now">Current meter time.</param>
        /// <param name="next">Earliest known deadline, updated when an earlier task is found.</param>
        private void RunActivityCalendar(GXDLMSActivityCalendar calendar, DateTime now, ref DateTime next)
        {
            const DateTimeSkips fields = DateTimeSkips.Year | DateTimeSkips.Month | DateTimeSkips.Day |
                DateTimeSkips.Hour | DateTimeSkips.Minute | DateTimeSkips.Second;
            if (calendar.Time != null && (calendar.Time.Skip & fields) != fields)
            {
                bool activate = MatchesSchedule(calendar.Time, now);
                if (activate)
                {
                    InvokeScheduledAction(calendar, 1, (sbyte)0);
                }
                UpdateNext(ref next, NextScheduledDate(activate ? now.AddSeconds(1) : now, calendar.Time));
            }

            int dayId = -1;
            foreach (GXDLMSSpecialDaysTable table in Items.GetObjects(ObjectType.SpecialDaysTable))
            {
                if (table.Entries == null)
                {
                    continue;
                }
                foreach (GXDLMSSpecialDay day in table.Entries)
                {
                    if (day.Date != null && MatchesSchedule(day.Date, now.Date))
                    {
                        dayId = day.DayId;
                        break;
                    }
                }
                if (dayId != -1)
                {
                    break;
                }
            }
            if (dayId == -1 && calendar.SeasonProfileActive != null && calendar.SeasonProfileActive.Length != 0)
            {
                GXDLMSSeasonProfile season = calendar.SeasonProfileActive[calendar.SeasonProfileActive.Length - 1];
                foreach (GXDLMSSeasonProfile candidate in calendar.SeasonProfileActive)
                {
                    if (candidate.Start == null || (candidate.Start.Skip & fields) == fields)
                    {
                        continue;
                    }
                    GXDateTime start = candidate.Start.CopyExact();
                    // Season starts use the meter's date fields; deviation is ignored.
                    start.Value = new DateTimeOffset(DateTime.SpecifyKind(start.Value.DateTime, DateTimeKind.Local));
                    start.Skip |= DateTimeSkips.Hour | DateTimeSkips.Minute | DateTimeSkips.Second | DateTimeSkips.Ms;
                    if (start.Compare(now) != 1)
                    {
                        season = candidate;
                    }
                }
                if (calendar.WeekProfileTableActive != null)
                {
                    foreach (GXDLMSWeekProfile week in calendar.WeekProfileTableActive)
                    {
                        if (week.Name == season.WeekName || GXCommon.Compare(week.Name, season.WeekName))
                        {
                            int[] days = { week.Sunday, week.Monday, week.Tuesday, week.Wednesday,
                                week.Thursday, week.Friday, week.Saturday };
                            dayId = days[(int)now.DayOfWeek];
                            break;
                        }
                    }
                }
            }
            if (calendar.DayProfileTableActive != null)
            {
                foreach (GXDLMSDayProfile day in calendar.DayProfileTableActive)
                {
                    if (day.DaySchedules == null)
                    {
                        continue;
                    }
                    foreach (GXDLMSDayProfileAction action in day.DaySchedules)
                    {
                        if (day.DayId == dayId && action.StartTime != null && MatchesSchedule(action.StartTime, now))
                        {
                            GXDLMSObject script = Items.FindByLN(ObjectType.ScriptTable, action.ScriptLogicalName);
                            if (script != null)
                            {
                                InvokeScheduledAction(script, 1, action.ScriptSelector);
                            }
                        }
                        UpdateNext(ref next, NextScheduledDate(now.AddSeconds(1), action.StartTime));
                    }
                }
            }
        }

        /// <summary>
        /// Server to Client challenge.
        /// </summary>
        public byte[] StoCChallenge
        {
            get
            {
                return Settings.StoCChallenge;
            }
            set
            {
                Settings.UseCustomChallenge = value != null;
                Settings.StoCChallenge = value;
            }
        }

        /// <summary>
        /// Is value of the object changed with action instead of write.
        /// </summary>
        /// <param name="objectType">Object type.</param>
        /// <param name="methodIndex">Method index.</param>
        /// <returns>Returns true if object is modified with action.</returns>
        public bool IsChangedWithAction(ObjectType objectType, int methodIndex)
        {
            if ((objectType == ObjectType.AssociationLogicalName && methodIndex != 1) ||
                (objectType == ObjectType.SecuritySetup && (methodIndex == 1 || methodIndex == 2 || methodIndex == 4 || methodIndex == 6 || methodIndex == 8)))
            {
                return true;
            }
            //SAP assignment is added or removed.
            if (objectType == ObjectType.SapAssignment ||
            //Connection state is changed.
            objectType == ObjectType.DisconnectControl ||
            objectType == ObjectType.SpecialDaysTable ||
            objectType == ObjectType.RegisterActivation ||
            objectType == ObjectType.FunctionControl ||
            objectType == ObjectType.Ip6Setup)
            {
                return true;
            }
            if (objectType == ObjectType.NtpSetup && methodIndex != 1)
            {
                return true;
            }
            return false;
        }

        /// <summary>
        /// Invokes the server read callback before attribute values are retrieved.
        /// </summary>
        /// <param name="args">The attribute read operations passed to the callback.</param>
        internal void InvokePreRead(ValueEventArgs[] args)
        {
            PreRead(args);
        }

        /// <summary>
        /// Invokes the server callback after attribute values have been retrieved.
        /// </summary>
        /// <param name="args">The attribute read operations passed to the callback.</param>
        internal void InvokePostRead(ValueEventArgs[] args)
        {
            PostRead(args);
        }
    }
}


