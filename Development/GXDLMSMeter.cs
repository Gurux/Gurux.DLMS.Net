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
using System.ComponentModel;
using Gurux.DLMS.Objects;
using Gurux.DLMS.ManufacturerSettings;
using Gurux.DLMS.Enums;
using System.Xml.Serialization;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS
{
    /// <summary>
    /// Stores meter connection settings, addressing information and security configuration.
    /// </summary>
    public class GXDLMSMeterBase
    {
        /// <summary>
        /// Gets or sets the reply timeout in seconds.
        /// </summary>
        [DefaultValue(5)]
        public int WaitTime
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the number of retransmission attempts.
        /// </summary>
        [DefaultValue(3)]
        public int ResendCount
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets the maximum permitted serial baud rate in bits per second.
        /// </summary>
        [DefaultValue(0)]
        public int MaximumBaudRate
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the DLMS authentication mechanism.
        /// </summary>
        [DefaultValue(Authentication.None)]
        [Description("Authentication Level.")]
        public Authentication Authentication
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the display name of the authentication configuration.
        /// </summary>
        [Description("Name of authentication level.")]
        public string AuthenticationName
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the DLMS standard or national profile used by the meter.
        /// </summary>
        [DefaultValue(Standard.DLMS)]
        public Standard Standard
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the text password used by the selected authentication mechanism.
        /// </summary>
        [DefaultValue(null)]
        public string Password
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the authentication password as raw bytes.
        /// </summary>
        [DefaultValue(null)]
        public byte[] HexPassword
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the authentication and encryption protection applied to messages.
        /// </summary>
        [DefaultValue(Security.None)]
        public Security Security
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the cryptographic algorithm suite.
        /// </summary>
        [DefaultValue(Objects.Enums.SecuritySuite.Suite0)]
        public SecuritySuite SecuritySuite
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets the legacy key agreement scheme.
        /// </summary>
        /// This legacy setting is obsolete.
        public KeyAgreementScheme KeyAgreementScheme
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the client system title in its configured text representation.
        /// </summary>
        [DefaultValue(null)]
        [Description("Client system title.")]
        public string SystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the server system title in its configured text representation.
        /// </summary>
        [DefaultValue(null)]
        public string ServerSystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the dedicated key used for the application association.
        /// </summary>
        [DefaultValue(null)]
        public string DedicatedKey
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether communication uses a pre-established application association.
        /// </summary>
        /// <seealso cref="IgnoreSNRMWithPreEstablished"/>
        [DefaultValue(false)]
        public bool PreEstablished
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether to omit SNRM when using a pre-established association.
        /// </summary>
        /// <remarks>
        /// DLMS standard defines that SNRM message is sent with pre-established connections,
        /// but there are some meters that don't follow the standard.
        /// </remarks>
        /// <seealso cref="PreEstablished"/>
        [DefaultValue(false)]
        public bool IgnoreSNRMWithPreEstablished
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the block cipher key used for message encryption.
        /// </summary>
        [DefaultValue(null)]
        [Description("Block cipher key.")]
        public virtual string BlockCipherKey
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the key used for message authentication.
        /// </summary>
        [DefaultValue(null)]
        public virtual string AuthenticationKey
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the block cipher key used for broadcast messages.
        /// </summary>
        [DefaultValue(null)]
        public virtual string BroadcastKey
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the invocation counter used for protected outgoing messages.
        /// </summary>
        [DefaultValue(0)]
        public UInt32 InvocationCounter
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the logical name of the meter counter object used to synchronize the invocation counter.
        /// </summary>
        [DefaultValue(null)]
        public string FrameCounter
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets a fixed authentication challenge.
        /// </summary>
        [DefaultValue(null)]
        public string Challenge
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the digital signing mode.
        /// </summary>
        public Signing Signing
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the client signing key configuration.
        /// </summary>
        [DefaultValue(null)]
        public string ClientSigningKey
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the client key agreement configuration.
        /// </summary>
        [DefaultValue(null)]
        public string ClientAgreementKey
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the server signing key configuration.
        /// </summary>
        [DefaultValue(null)]
        public string ServerSigningKey
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the server key agreement configuration.
        /// </summary>
        [DefaultValue(null)]
        public string ServerAgreementKey
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the physical component of the server HDLC address.
        /// </summary>
        /// <remarks>
        /// Server HDLC Address (Logical + Physical address)  might be 1,2 or 4 bytes long.
        /// </remarks>
        [DefaultValue(1)]
        virtual public int PhysicalAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the logical component of the server HDLC address.
        /// </summary>
        [DefaultValue(0)]
        public int LogicalAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Standard says that Time zone is from normal time to UTC in minutes.
        /// If meter is configured to use UTC time (UTC to normal time) set this to true.
        /// Example. Italy, Saudi Arabia and India standards are using UTC time zone, not DLMS standard time zone.
        /// </summary>
        [DefaultValue(false)]
        [Description("Use UTC time zone.")]
        public bool UtcTimeZone
        {
            get;
            set;
        }

        /// <summary>
        /// Skipped date time fields. This value can be used if meter can't handle deviation or status.
        /// </summary>
        [DefaultValue(DateTimeSkips.None)]
        [Description("Skipped date time fields. This value can be used if meter can't handle deviation or status.")]
        public DateTimeSkips DateTimeSkips
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the client address used to identify the application association.
        /// </summary>
        /// <remarks>
        /// Client ID is always 1 byte long in HDLC and 2 bytes long when WRAPPER is used.
        /// </remarks>
        [DefaultValue(0x10)]
        [Description("Client address.")]
        public int ClientAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the protocol used to start a serial connection.
        /// </summary>
        [DefaultValue(StartProtocolType.IEC)]
        public StartProtocolType StartProtocol
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether a TCP/IP or UDP converter provides access to the serial port.
        /// </summary>
        [DefaultValue(false)]
        public bool UseRemoteSerial
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the transport framing used for DLMS messages.
        /// </summary>
        [Description("Interface type.")]
        [DefaultValue(InterfaceType.HDLC)]
        public InterfaceType InterfaceType
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether the HDLC transmit and receive limits apply to the complete frame rather than its information field.
        /// </summary>
        [DefaultValue(false)]
        public bool UseFrameSize
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the maximum transmitted HDLC information field length in bytes.
        /// </summary>
        /// <remarks>
        /// DefaultValue is 128. Minimum value is 32 and max value is 2030.
        /// </remarks>
        [DefaultValue(128)]
        public UInt16 MaxInfoTX
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the maximum received HDLC information field length in bytes.
        /// </summary>
        /// <remarks>
        /// DefaultValue is 128. Minimum value is 32 and max value is 2030.
        /// </remarks>
        [DefaultValue(128)]
        public UInt16 MaxInfoRX
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the maximum number of transmitted HDLC frames that may remain unacknowledged.
        /// </summary>
        /// <remarks>
        /// DefaultValue is 1.
        /// </remarks>
        [DefaultValue(1)]
        public byte WindowSizeTX
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the maximum number of received HDLC frames before an acknowledgement is required.
        /// </summary>
        /// <remarks>
        /// DefaultValue is 1.
        /// </remarks>
        [DefaultValue(1)]
        public byte WindowSizeRX
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the PLC source MAC address.
        /// </summary>
        /// <remarks>
        /// DefaultValue is 0xC00.
        /// </remarks>
        [DefaultValue(0xC00)]
        public UInt16 MACSourceAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the PLC destination MAC address.
        /// </summary>
        public UInt16 MacDestinationAddress
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets the proposed maximum PDU size in bytes.
        /// </summary>
        /// <remarks>
        /// DefaultValue is 0xFFFF.
        /// </remarks>
        [DefaultValue(0xFFFF)]
        public UInt16 PduSize
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the association user identifier; -1 disables the identifier.
        /// </summary>
        /// <remarks>
        /// The default value is -1, which omits the user identifier.
        /// </remarks>
        [DefaultValue(-1)]
        public short UserId
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the network identifier used for communication.
        /// </summary>
        [DefaultValue(0)]
        public byte NetworkId
        {
            get;
            set;
        }
        
        /// <summary>
        /// Gets or sets whether messages use broadcast addressing.
        /// </summary>
        [DefaultValue(false)]
        public bool Broadcast
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the physical device address used by the communication medium.
        /// </summary>
        [DefaultValue(null)]
        public string PhysicalDeviceAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the connection inactivity timeout.
        /// </summary>
        public int InactivityTimeout
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the delay between transmitted frames in milliseconds.
        /// </summary>
        public int FrameDelay
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the delay between object operations in milliseconds.
        /// </summary>
        public int ObjectDelay
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether requests use confirmed or unconfirmed service.
        /// </summary>
        [DefaultValue(ServiceClass.Confirmed)]
        public ServiceClass ServiceClass
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the priority encoded in DLMS requests.
        /// </summary>
        [DefaultValue(Priority.High)]
        public Priority Priority
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets the fixed server HDLC address size in bytes; zero selects the size automatically.
        /// </summary>
        /// <remarks>
        /// By default the address size is selected automatically. Some meters require a fixed encoded server address size.
        /// </remarks>
        [DefaultValue(0)]
        public byte ServerAddressSize
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the authentication challenge length in bytes.
        /// </summary>
        ///
        [DefaultValue(16)]
        public byte ChallengeSize
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether association establishment messages include the public key certificate.
        /// </summary>
        ///
        [DefaultValue(false)]
        public bool PublicKeyInInitialize
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether the initiate request and response are digitally signed.
        /// </summary>
        ///
        [DefaultValue(false)]
        public bool SignInitiateRequestResponse
        {
            get;
            set;
        }


        /// <summary>
        /// Gets or sets whether configured attribute rights override the rights reported by the association view.
        /// </summary>
        [DefaultValue(false)]
        public bool OverwriteAttributeAccessRights
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether GMAC authentication increases the invocation counter during association establishment.
        /// </summary>
        [DefaultValue(false)]
        public bool IncreaseInvocationCounterForGMacAuthentication
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the order in which digital signing and ciphering are applied.
        /// </summary>
        public SignCipherOrder SignCipherOrder
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the meter display name.
        /// </summary>
        [Description("Device Name.")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether the communication medium uses verbose output.
        /// </summary>
        [DefaultValue(false)]
        public bool Verbose
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the proposed DLMS conformance flags as an integer bit mask.
        /// </summary>
        [Description("Proposed Conformance.")]
        public int Conformance
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the manufacturer FLAG identifier.
        /// </summary>
        [Description("FLAG ID.")]
        public string Manufacturer
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the method used to calculate the server HDLC address.
        /// </summary>
        public HDLCAddressType HDLCAddressing
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether the release request includes a ciphered xDLMS initiate request.
        /// </summary>
        public bool UseProtectedRelease
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether changes to the security level are rejected during a connection.
        /// </summary>
        public bool SecurityChangeCheck
        {
            get;
            set;
        }

        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSMeterBase"/> with default values.
        /// </summary>
        public GXDLMSMeterBase()
        {
            StartProtocol = StartProtocolType.IEC;
            Standard = Standard.DLMS;
            ClientAddress = 0x10; // Public client (lowest security level).
            PhysicalAddress = 1;
            Password = null;
            Authentication = Authentication.None;
            WaitTime = 5;
            ResendCount = 3;
            InactivityTimeout = 120;
            WindowSizeRX = WindowSizeTX = 1;
            MaxInfoRX = MaxInfoTX = 128;
            PduSize = 0xFFFF;
            ServiceClass = ServiceClass.Confirmed;
            Priority = Priority.High;
            UserId = -1;
            MACSourceAddress = 0xC00;
            ChallengeSize = 16;
        }

        /// <summary>
        /// Gets or sets the communication medium type name.
        /// </summary>
        public virtual string MediaType
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the serialized communication medium settings.
        /// </summary>
        public string MediaSettings
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets whether logical-name referencing is used instead of short-name referencing.
        /// </summary>
        [XmlElement("UseLN")]
        public bool UseLogicalNameReferencing
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the IEC serial number used with HDLC framing.
        /// </summary>
        public string IecSerialNumber
        {
            get;
            set;
        }

        /// <summary>
        /// Copies the stored meter settings from the source instance to the target instance.
        /// </summary>
        /// <param name="target">Destination object.</param>
        /// <param name="source">Source object to copy.</param>
        public static void Copy(GXDLMSMeterBase target, GXDLMSMeterBase source)
        {
            target.WaitTime = source.WaitTime;
            target.ResendCount = source.ResendCount;
            target.MaximumBaudRate = source.MaximumBaudRate;
            target.Authentication = source.Authentication;
            target.Standard = source.Standard;
            target.Password = source.Password;
            target.HexPassword = source.HexPassword;
            target.Security = source.Security;
            target.SystemTitle = source.SystemTitle;
            target.ServerSystemTitle = source.ServerSystemTitle;
            target.DedicatedKey = source.DedicatedKey;
            target.PreEstablished = source.PreEstablished;
            target.BlockCipherKey = source.BlockCipherKey;
            target.AuthenticationKey = source.AuthenticationKey;
            target.InvocationCounter = source.InvocationCounter;
            target.FrameCounter = source.FrameCounter;
            target.Challenge = source.Challenge;
            target.PhysicalAddress = source.PhysicalAddress;
            target.LogicalAddress = source.LogicalAddress;
            target.UtcTimeZone = source.UtcTimeZone;
            target.ClientAddress = source.ClientAddress;
            target.StartProtocol = source.StartProtocol;
            target.UseRemoteSerial = source.UseRemoteSerial;
            target.InterfaceType = source.InterfaceType;
            target.UseFrameSize = source.UseFrameSize;
            target.MaxInfoTX = source.MaxInfoTX;
            target.MaxInfoRX = source.MaxInfoRX;
            target.WindowSizeTX = source.WindowSizeTX;
            target.WindowSizeRX = source.WindowSizeRX;
            target.PduSize = source.PduSize;
            target.UserId = source.UserId;
            target.NetworkId = source.NetworkId;
            target.PhysicalDeviceAddress = source.PhysicalDeviceAddress;
            target.InactivityTimeout = source.InactivityTimeout;
            target.ServiceClass = source.ServiceClass;
            target.Priority = source.Priority;
            target.ServerAddressSize = source.ServerAddressSize;
            target.Name = source.Name;
            target.Verbose = source.Verbose;
            target.Conformance = source.Conformance;
            target.Manufacturer = source.Manufacturer;
            target.HDLCAddressing = source.HDLCAddressing;
            target.MediaType = source.MediaType;
            target.MediaSettings = source.MediaSettings;
            target.UseLogicalNameReferencing = source.UseLogicalNameReferencing;
            target.UseProtectedRelease = source.UseProtectedRelease;
        }
    }

    /// <summary>
    /// Stores meter configuration together with its COSEM object collection.
    /// </summary>
    public class GXDLMSMeter : GXDLMSMeterBase
    {
        private GXDLMSObjectCollection objects;

        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSMeter"/> with default values.
        /// </summary>
        public GXDLMSMeter() : base()
        {
            Objects = new GXDLMSObjectCollection();
            PduWaitTime = 100;
            GbtWindowSize = 1;
        }


        /// <summary>
        /// Gets or sets application-defined data associated with the meter.
        /// </summary>
#if !WINDOWS_UWP
        [ReadOnly(true)]
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
#endif
        [System.Xml.Serialization.XmlIgnore()]
        [EditorBrowsable(EditorBrowsableState.Never)]
        public object Tag
        {
            get;
            set;
        }

        /// <summary>
        /// Copies meter settings and shares the source object collection and application tag with the target.
        /// </summary>
        /// <param name="target">Destination object.</param>
        /// <param name="source">Source object to copy.</param>
        public void Copy(GXDLMSMeter target, GXDLMSMeter source)
        {
            GXDLMSMeterBase.Copy(target, source);
            target.Objects = source.Objects;
            target.Tag = source.Tag;
            target.PduWaitTime = source.PduWaitTime;
        }

        /// <summary>
        /// Gets or sets the COSEM objects exposed by the meter.
        /// </summary>
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        [XmlArray("Objects2")]
        public virtual GXDLMSObjectCollection Objects
        {
            get
            {
                return objects;
            }
            set
            {
                objects = value;
            }
        }

        /// <summary>
        /// Gets or sets the wait interval used to detect completion of an unframed PDU.
        /// </summary>
        [DefaultValue(100)]
        public int PduWaitTime
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the maximum number of general block transfer blocks sent before acknowledgement.
        /// </summary>
        /// <remarks>
        /// DefaultValue is 1.
        /// </remarks>
        [DefaultValue(1)]
        public byte GbtWindowSize
        {
            get;
            set;
        }
    }
}