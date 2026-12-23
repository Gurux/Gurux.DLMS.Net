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

using Gurux.DLMS.Compression;
using Gurux.DLMS.Ecdsa;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.ManufacturerSettings;
using Gurux.DLMS.Objects;
using Gurux.DLMS.Secure;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace Gurux.DLMS
{

    /// <summary>
    /// GXDLMSClient implements methods to communicate with DLMS/COSEM metering devices.
    /// </summary>
    /// <remarks>
    /// This class provides a complete implementation of the DLMS/COSEM protocol client,
    /// supporting both Logical Name (LN) and Short Name (SN) referencing modes.
    /// It handles connection establishment, data exchange, security, and disconnection
    /// with smart meters and other DLMS-compliant devices.
    /// </remarks>
    public class GXDLMSClient
    {

        /// <summary>
        /// Manufacturer ID (FLAG ID).
        /// </summary>
        /// <remarks>
        /// Three-character manufacturer identifier used for manufacturer-specific functionality.
        /// This ID is standardized and assigned by the DLMS User Association.
        /// </remarks>
        private string _manufacturerId;

        /// <summary>
        /// Translator for converting DLMS PDUs to/from XML format.
        /// </summary>
        protected GXDLMSTranslator translator;

        /// <summary>
        /// Initial challenge value that is restored after the connection is closed.
        /// </summary>
        /// <remarks>
        /// Used for High Level Security (HLS) authentication. The challenge is a random
        /// value used in the authentication process.
        /// </remarks>
        private byte[] _initializeChallenge;

        /// <summary>
        /// Initial PDU size that is restored after the connection is closed.
        /// </summary>
        /// <remarks>
        /// Stores the maximum PDU size negotiated during connection establishment.
        /// </remarks>
        private UInt16 _initializePduSize;

        /// <summary>PDU size used to validate the release response.</summary>
        private UInt16? _releasePduSize;

        /// <summary>Conformance flags expected in the release response.</summary>
        private Conformance? _releaseConformance;

        /// <summary>
        /// Initial maximum HDLC transmission window size that is restored after the connection is closed.
        /// </summary>
        /// <remarks>
        /// Defines the maximum information field size for transmitting HDLC frames.
        /// </remarks>
        private UInt16 _initializeMaxInfoTX;

        /// <summary>
        /// Initial maximum HDLC receive window size that is restored after the connection is closed.
        /// </summary>
        /// <remarks>
        /// Defines the maximum information field size for receiving HDLC frames.
        /// </remarks>
        private UInt16 _initializeMaxInfoRX;

        /// <summary>
        /// Initial maximum HDLC window size in transmission that is restored after the connection is closed.
        /// </summary>
        /// <remarks>
        /// Specifies the number of frames that can be transmitted before an acknowledgment is required.
        /// </remarks>
        private byte _initializeWindowSizeTX;

        /// <summary>
        /// Initial maximum HDLC window size in receive that is restored after the connection is closed.
        /// </summary>
        /// <remarks>
        /// Specifies the number of frames that can be received before an acknowledgment must be sent.
        /// </remarks>
        private byte _initializeWindowSizeRX;

        /// <summary>
        /// Controls whether XML client throws exceptions or serializes them as default.
        /// </summary>
        /// <remarks>
        /// When set to true, exceptions are thrown normally. When false (default),
        /// exceptions are serialized to XML format for XML-based clients.
        /// Useful for debugging and protocol analysis.
        /// </remarks>
        protected bool throwExceptions;

        /// <summary>
        /// Gets the DLMS settings object containing all communication parameters.
        /// </summary>
        /// <value>
        /// The settings object that maintains the state and configuration of the DLMS connection.
        /// </value>
        public GXDLMSSettings Settings
        {
            get;
            private set;
        }

        /// <summary>
        /// Gets or sets the manufacturer ID (FLAG ID).
        /// </summary>
        /// <value>
        /// A three-character string representing the manufacturer identifier.
        /// </value>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the value is not null/empty and is not exactly 3 characters long.
        /// </exception>
        /// <remarks>
        /// The manufacturer ID is used for manufacturer-specific functionality and must be
        /// exactly 3 characters. This identifier is standardized by the DLMS User Association.
        /// </remarks>
        public string ManufacturerId
        {
            get
            {
                return _manufacturerId;
            }
            set
            {
                if (!string.IsNullOrEmpty(value) && value.Length != 3)
                {
                    throw new ArgumentOutOfRangeException(Properties.Resources.ManufacturerIDIs3CharsLongString);
                }
                _manufacturerId = value;
            }
        }

        /// <summary>
        /// Dictionary of available COSEM object types.
        /// </summary>
        /// <remarks>
        /// Maps ObjectType enumeration values to their corresponding .NET Type implementations.
        /// Used internally for creating instances of DLMS objects.
        /// </remarks>
        private static Dictionary<ObjectType, Type> _availableObjectTypes = new Dictionary<ObjectType, Type>();

        /// <summary>
        /// Static constructor. Initializes available COSEM object types.
        /// </summary>
        /// <remarks>
        /// This is called only once when the class is first loaded. It populates the
        /// AvailableObjectTypes dictionary with all supported COSEM object implementations.
        /// </remarks>
        static GXDLMSClient()
        {
            GXDLMS.GetAvailableObjects(_availableObjectTypes);
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSClient"/> class.
        /// </summary>
        /// <remarks>
        /// Creates a client with default settings using Logical Name referencing.
        /// </remarks>
        public GXDLMSClient() : this(false)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSClient"/> class.
        /// </summary>
        /// <param name="useLogicalNameReferencing">
        /// If true, uses Logical Name (LN) referencing; otherwise uses Short Name (SN) referencing.
        /// </param>
        /// <remarks>
        /// Creates a client with the following default settings:
        /// - Client address: 16 (0x10)
        /// - Server address: 1
        /// - Authentication: None
        /// - Interface type: HDLC
        /// </remarks>
        public GXDLMSClient(bool useLogicalNameReferencing) : this(useLogicalNameReferencing, 16, 1, Authentication.None, null, InterfaceType.HDLC)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSClient"/> class with full configuration.
        /// </summary>
        /// <param name="useLogicalNameReferencing">
        /// If true, uses Logical Name (LN) referencing; otherwise uses Short Name (SN) referencing.
        /// </param>
        /// <param name="clientAddress">
        /// The client address. Default is 16 (0x10). Valid range depends on addressing mode.
        /// </param>
        /// <param name="serverAddress">
        /// The server address (meter address). Default is 1.
        /// </param>
        /// <param name="authentication">
        /// The authentication type to use. Default is None.
        /// </param>
        /// <param name="password">
        /// The password if authentication is used. For HLS, this is the shared secret.
        /// </param>
        /// <param name="interfaceType">
        /// The communication interface type (HDLC, WRAPPER, etc.). Default is HDLC.
        /// </param>
        /// <remarks>
        /// This constructor allows full customization of the client configuration.
        /// The password is converted to ASCII bytes if provided as a string.
        /// </remarks>
        public GXDLMSClient(bool useLogicalNameReferencing,
                            int clientAddress, int serverAddress, Authentication authentication,
                            string password, InterfaceType interfaceType)
        {
            Settings = new GXDLMSSettings(false, interfaceType);
            Settings.Objects.Parent = this;
            Settings.UseLogicalNameReferencing = useLogicalNameReferencing;
            Settings.Authentication = authentication;
            Settings.ServerAddress = serverAddress;
            Settings.ClientAddress = clientAddress;
            if (password != null)
            {
                Settings.Password = ASCIIEncoding.ASCII.GetBytes(password);
            }
            Settings.Plc.Reset();
            Settings.CryptoNotifier = new GXCryptoNotifier();
        }

        /// <summary>
        /// Occurs when a PDU is generated for transmission.
        /// </summary>
        /// <remarks>
        /// This event is raised whenever a Protocol Data Unit (PDU) is created,
        /// allowing inspection or logging of the generated data before transmission.
        /// Useful for debugging and protocol analysis.
        /// </remarks>
        public event Action<object, byte[]> OnPdu
        {
            add
            {
                Settings.CryptoNotifier.pdu += value;
            }
            remove
            {
                Settings.CryptoNotifier.pdu -= value;
            }
        }

        /// <summary>
        /// Occurs when a manufacturer-specific object is encountered.
        /// </summary>
        /// <remarks>
        /// This event is raised when the client encounters an object that is not part of
        /// the standard DLMS/COSEM specification. The event handler should create an instance
        /// of a custom object that derives from GXDLMSObject and implements IGXDLMSBase.
        /// This allows support for proprietary meter functionality.
        /// </remarks>
        public event Func<int, byte, GXDLMSObject> OnCustomObject
        {
            add
            {
                Settings.customObject += value;
            }
            remove
            {
                Settings.customObject -= value;
            }
        }

        /// <summary>
        /// Occurs when a custom non-DLMS PDU is encountered.
        /// </summary>
        /// <remarks>
        /// This event is raised when the client receives or sends a PDU that doesn't follow
        /// the standard DLMS protocol format. This allows handling of proprietary protocols
        /// or extensions.
        /// </remarks>
        public event Action<GXCustomPduArgs> OnCustomPdu
        {
            add
            {
                Settings.customPdu += value;
            }
            remove
            {
                Settings.customPdu -= value;
            }
        }

        /// <summary>
        /// Used to compress or decompress the data.
        /// </summary>
        public event Action<GXCompressionArgs> OnCompression
        {
            add
            {
                Settings.compression += value;
            }
            remove
            {
                Settings.compression -= value;
            }
        }

        /// <summary>
        /// Gets or sets the compression options used for data transmission.
        /// </summary>
        public GXCompressionOptions CompressionOptions
        {
            get
            {
                return Settings.CompressionOptions;
            }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(CompressionOptions));
                }
                Settings.CompressionOptions = value;
            }
        }

        /// <summary>
        /// Copies all client settings to another client instance.
        /// </summary>
        /// <param name="target">The target client to copy settings to.</param>
        /// <remarks>
        /// This method performs a deep copy of all configuration settings including
        /// authentication, addresses, security parameters, and object collections.
        /// Useful when creating multiple clients with similar configurations.
        /// </remarks>
        public void CopyTo(GXDLMSClient target)
        {
            Settings.CopyTo(target.Settings);
        }

        /// <summary>
        /// Gets or sets the collection of custom OBIS codes.
        /// </summary>
        /// <value>
        /// A collection of custom OBIS code definitions, or null if not used.
        /// </value>
        /// <remarks>
        /// This collection is used when reading the Association View from the meter
        /// to provide descriptions for objects. Custom OBIS codes can define manufacturer-specific
        /// or non-standard objects. If not set, descriptions for custom objects will be empty.
        /// </remarks>
        public GXObisCodeCollection CustomObisCodes
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the client address.
        /// </summary>
        /// <value>
        /// The logical or physical client address used in communication.
        /// </value>
        /// <remarks>
        /// The client address identifies this client to the server (meter).
        /// The valid range and format depend on the addressing mode:
        /// - One-byte addressing: 0-127
        /// - Two-byte addressing: 0-16383
        /// - Four-byte addressing: logical and physical address combination
        /// Default value is typically 16 (0x10) for public clients.
        /// </remarks>
        public int ClientAddress
        {
            get
            {
                return Settings.ClientAddress;
            }
            set
            {
                Settings.ClientAddress = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to use UTC to normal time conversion.
        /// </summary>
        /// <value>
        /// true if the meter uses UTC time zone (UTC to normal time); otherwise, false (normal time to UTC).
        /// </value>
        /// <remarks>
        /// The DLMS standard specifies that time zone is from normal time to UTC in minutes.
        /// However, some meters (e.g., Italy, Saudi Arabia, India) use UTC time zone instead.
        /// Set this to true for meters that are configured to use UTC time zone.
        /// This affects how date/time values are interpreted and converted.
        /// </remarks>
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
        /// Gets or sets the expected invocation (frame) counter value.
        /// </summary>
        /// <value>
        /// The expected invocation counter value. Set to 0 to disable validation.
        /// </value>
        /// <remarks>
        /// When using ciphered communication, the invocation counter ensures replay protection.
        /// If this value is set to a non-zero value, any received ciphered PDU with an
        /// invocation counter lower than this value will be rejected. Setting to 0 disables
        /// this validation. The counter automatically increments with each secured message.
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
        /// Gets or sets a value indicating whether to increase invocation counter for GMAC authentication.
        /// </summary>
        /// <value>
        /// true to increase the invocation counter when establishing connection with GMAC authentication;
        /// otherwise, false.
        /// </value>
        /// <remarks>
        /// Some meters expect that the invocation counter is increased when using GMAC (Galois Message
        /// Authentication Code) authentication during connection establishment. This behavior varies
        /// by manufacturer. Set this property based on the specific meter requirements.
        /// </remarks>
        public bool IncreaseInvocationCounterForGMacAuthentication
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
        /// Gets or sets the date/time fields to skip during serialization.
        /// </summary>
        /// <value>
        /// A combination of <see cref="DateTimeSkips"/> flags indicating which fields to skip.
        /// </value>
        /// <remarks>
        /// Some meters cannot handle certain date/time fields such as deviation or status.
        /// Use this property to skip problematic fields during date/time value encoding.
        /// Common scenarios include meters that don't support daylight saving time deviation
        /// or clock status flags.
        /// </remarks>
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
        /// Gets or sets a value indicating whether to use UTC to normal time conversion.
        /// </summary>
        /// <value>
        /// true if the meter uses UTC time zone; otherwise, false.
        /// </value>
        /// <remarks>
        /// This property is deprecated. Use <see cref="UseUtc2NormalTime"/> instead.
        /// </remarks>
        [Obsolete("Use UseUtc2NormalTime instead.")]
        public bool UtcTimeZone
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
        /// Gets or sets the DLMS standard version being used.
        /// </summary>
        /// <value>
        /// The DLMS standard (e.g., DLMS, India, Italy, SaudiArabia).
        /// </value>
        /// <remarks>
        /// Different countries and regions may have specific variations or extensions
        /// to the base DLMS/COSEM standard. This property allows the client to adapt
        /// to these variations, particularly for date/time handling and specific OBIS codes.
        /// </remarks>
        public Standard Standard
        {
            get
            {
                return Settings.Standard;
            }
            set
            {
                Settings.Standard = value;
            }
        }

        /// <summary>
        /// Gets or sets an optional converter that is reused when OBIS code information is resolved.
        /// </summary>
        /// <remarks>
        /// Creating a converter is expensive because it loads all standard OBIS codes.
        /// Keep one converter per <see cref="Enums.Standard"/> in the application and assign it here to avoid that.
        /// The standard of the given converter is used. If null, a new converter is created when needed.
        /// </remarks>
        public GXDLMSConverter Converter
        {
            get
            {
                return Settings.Converter;
            }
            set
            {
                Settings.Converter = value;
            }
        }

        /// <summary>
        /// Gets or sets a value indicating whether to force data to always be sent as blocks.
        /// </summary>
        /// <value>
        /// true to force all data transmission in blocks; otherwise, false.
        /// </value>
        /// <remarks>
        /// Some meters can only handle data in block transfer mode, even for small amounts of data.
        /// Setting this property to true forces the client to use block transfer for all data,
        /// regardless of size. This is useful for testing or working with meters that have
        /// strict requirements.
        /// </remarks>
        public bool ForceToBlocks
        {
            get
            {
                return Settings.ForceToBlocks;
            }
            set
            {
                Settings.ForceToBlocks = value;
            }
        }

        /// <summary>
        /// Gets or sets the quality of service parameter.
        /// </summary>
        /// <value>
        /// The quality of service value (0-255). Default is 0.
        /// </value>
        /// <remarks>
        /// Quality of Service (QoS) is used in some communication protocols to
        /// prioritize traffic or specify delivery requirements. The meaning and
        /// usage depend on the specific protocol and meter implementation.
        /// </remarks>
        [DefaultValue(0)]
        public byte QualityOfService
        {
            get
            {
                return Settings.QualityOfService;
            }
            set
            {
                Settings.QualityOfService = value;
            }
        }

        /// <summary>
        /// Gets or sets the user identifier.
        /// </summary>
        /// <value>
        /// The user ID (0-255), or -1 if not used. Default is -1.
        /// </value>
        /// <exception cref="ArgumentOutOfRangeException">
        /// Thrown when the value is less than -1 or greater than 255.
        /// </exception>
        /// <remarks>
        /// The user ID is used when the Association LN object has a user list configured.
        /// It identifies which user (authentication context) is being used for the connection.
        /// Value -1 indicates that user ID is not used.
        /// </remarks>
        [DefaultValue(-1)]
        public int UserId
        {
            get
            {
                return Settings.UserId;
            }
            set
            {
                if (value < -1 || value > 255)
                {
                    throw new ArgumentOutOfRangeException(Properties.Resources.InvalidUserId);
                }
                Settings.UserId = value;
            }
        }

        /// <summary>
        /// Gets or sets the server (meter) address.
        /// </summary>
        /// <value>
        /// The logical or physical server address.
        /// </value>
        /// <remarks>
        /// The server address identifies the target device (meter) in communication.
        /// The format depends on the addressing mode and can include logical and
        /// physical address components. Default is typically 1 for single-meter scenarios.
        /// </remarks>
        public int ServerAddress
        {
            get
            {
                return Settings.ServerAddress;
            }
            set
            {
                Settings.ServerAddress = value;
            }
        }

        /// <summary>
        /// Gets or sets the size of the server address in bytes.
        /// </summary>
        /// <value>
        /// The number of bytes used for the server address (1, 2, or 4).
        /// </value>
        /// <remarks>
        /// This property defines how many bytes are used to encode the server address
        /// in the HDLC frame. Common values:
        /// - 1 byte: Simple addressing (0-127)
        /// - 2 bytes: Extended addressing (0-16383)
        /// - 4 bytes: Full logical and physical addressing
        /// The value is typically auto-detected based on the addressing mode.
        /// </remarks>
        public byte ServerAddressSize
        {
            get
            {
                return Settings.ServerAddressSize;
            }
            set
            {
                Settings.ServerAddressSize = value;
            }
        }

        /// <summary>
        /// Gets the remote system title used for incoming ciphered messages and GMAC authentication.
        /// </summary>
        /// <remarks>
        /// Meter returns system title when ciphered connection is made or GMAC authentication is used.
        /// </remarks>
        public byte[] SourceSystemTitle
        {
            get
            {
                return Settings.SourceSystemTitle;
            }
        }

        /// <summary>
        /// Gets the DLMS application protocol version proposed or negotiated for the association.
        /// </summary>
        /// <remarks>
        /// Gurux DLMS component supports DLMS version number 6.
        /// </remarks>
        /// <seealso cref="SNRMRequest()"/>
        [DefaultValue(6)]
        public byte DLMSVersion
        {
            get
            {
                return Settings.DLMSVersion;
            }
        }

        /// <summary>
        /// Gets or sets the maximum DLMS PDU length, in bytes, that the client accepts.
        /// </summary>
        /// <remarks>
        /// PDU size tells maximum size of PDU packet.
        /// Value can be from 0 to 0xFFFF. By default the value is 0xFFFF.
        /// </remarks>
        /// <seealso cref="ClientAddress"/>
        /// <seealso cref="ServerAddress"/>
        /// <seealso cref="DLMSVersion"/>
        /// <seealso cref="UseLogicalNameReferencing"/>
        [DefaultValue(0xFFFF)]
        public ushort MaxReceivePDUSize
        {
            get
            {
                return Settings.MaxPduSize;
            }
            set
            {
                Settings.MaxPduSize = value;
            }
        }

        /// <summary>
        /// Gets or sets the number of general block transfer blocks allowed before an acknowledgment.
        /// </summary>
        [DefaultValue(1)]
        public byte GbtWindowSize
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
        /// Gets or sets whether objects are addressed by logical name (true) or short name (false).
        /// </summary>
        /// <remarks>
        /// Referencing depends on the device to communicate with.
        /// Normally, a device supports only either Logical or Short name referencing.
        /// The referencing is defined by the device manufacurer.
        /// If the referencing is wrong, the SNMR message will fail.
        /// </remarks>
        [DefaultValue(false)]
        public bool UseLogicalNameReferencing
        {
            get
            {
                return Settings.UseLogicalNameReferencing;
            }
            set
            {
                Settings.UseLogicalNameReferencing = value;
            }
        }

        /// <summary>
        /// Gets or sets a fixed client-to-server authentication challenge, or null to generate one automatically.
        /// </summary>
        /// <remarks>
        /// This is for debugging purposes. Reset custom challenge settings CtoSChallenge to null.
        /// </remarks>
        public byte[] CtoSChallenge
        {
            get
            {
                return Settings.CtoSChallenge;
            }
            set
            {
                Settings.UseCustomChallenge = value != null;
                Settings.CtoSChallenge = value;
            }
        }

        /// <summary>
        /// Gets or sets the password or shared secret used by the selected authentication mechanism.
        /// </summary>
        /// <remarks>
        /// If authentication is set to none, password is not used.
        /// For HighSHA1, HighMD5 and HighGMAC password is worked as a shared secret.
        /// </remarks>
        /// <seealso cref="Authentication"/>
        public byte[] Password
        {
            get
            {
                return Settings.Password;
            }
            set
            {
                Settings.Password = value;
            }
        }

        /// <summary>
        /// Gets or sets the DLMS services and capabilities proposed when establishing an association.
        /// </summary>
        public Conformance ProposedConformance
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
        /// Gets or sets the DLMS services and capabilities agreed with the server.
        /// </summary>
        public Conformance NegotiatedConformance
        {
            get
            {
                return Settings.NegotiatedConformance;
            }
            set
            {
                Settings.NegotiatedConformance = value;
            }
        }

        /// <summary>
        /// Gets or sets the association control protocol version bit string.
        /// </summary>
        public string ProtocolVersion
        {
            get
            {
                return Settings.protocolVersion;
            }
            set
            {
                Settings.protocolVersion = value;
            }
        }

        /// <summary>
        /// Gets or sets the authentication mechanism used when establishing an association.
        /// </summary>
        /// <remarks>
        /// By default authentication is not used. If authentication is used,
        /// set the password with the Password property.
        /// Note!
        /// For HLS authentication password (shared secret) is needed from the manufacturer.
        /// </remarks>
        /// <seealso cref="Password"/>
        /// <seealso cref="ClientAddress"/>
        /// <seealso cref="ServerAddress"/>
        /// <seealso cref="DLMSVersion"/>
        /// <seealso cref="UseLogicalNameReferencing"/>
        /// <seealso cref="MaxReceivePDUSize"/>
        [DefaultValue(Authentication.None)]
        public Authentication Authentication
        {
            get
            {
                return Settings.Authentication;
            }
            set
            {
                Settings.Authentication = value;
            }
        }

        /// <summary>
        /// Gets or sets the authentication challenge length in bytes, or zero to use the generated default size.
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
        /// Gets or sets the first application block number; the default is 1, while some meters require 0.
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
                Settings.ResetBlockIndex();
            }
        }

        /// <summary>
        /// Gets or sets the priority encoded in the xDLMS invocation identifier.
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
        /// Gets or sets whether xDLMS requests use confirmed or unconfirmed service.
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
        /// Gets or sets the invocation identifier used to correlate xDLMS requests and responses.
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
        /// Gets or sets whether the invocation identifier advances automatically for new requests.
        /// </summary>
        [DefaultValue(false)]
        public bool AutoIncreaseInvokeID
        {
            get
            {
                return Settings.AutoIncreaseInvokeID;
            }
            set
            {
                Settings.AutoIncreaseInvokeID = value;
            }
        }

        /// <summary>
        /// Gets or sets the transport framing used to exchange DLMS messages with the device.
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
            set
            {
                Settings.InterfaceType = value;
            }
        }

        /// <summary>
        /// Gets whether an existing association is used without AARQ or release messages.
        /// </summary>
        /// <remarks>
        /// AARQ or release messages are not used with pre-established connections.
        /// </remarks>
        public bool PreEstablishedConnection
        {
            get
            {
                return Settings.PreEstablishedSystemTitle != null;
            }
        }


        /// <summary>
        /// Gets the HDLC information field lengths and window sizes.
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
        /// Gets the HDLC information field lengths and window sizes.
        /// </summary>
        public GXHdlcSettings HdlcSettings
        {
            get
            {
                return Settings.Hdlc;
            }
        }

        /// <summary>
        /// Gets the PLC addressing and transport settings.
        /// </summary>
        public GXPlcSettings Plc
        {
            get
            {
                return Settings.Plc;
            }
        }

        /// <summary>
        /// Gets the M-Bus transport settings.
        /// </summary>
        public GXMBusSettings MBus
        {
            get
            {
                return Settings.MBus;
            }
        }

        /// <summary>
        /// Gets the settings used for DLMS PDUs transmitted without transport framing.
        /// </summary>
        public GXPduSettings Pdu
        {
            get
            {
                return Settings.Pdu;
            }
        }

        /// <summary>
        /// Gets the CoAP transport settings.
        /// </summary>
        public GXCoAPSettings Coap
        {
            get
            {
                return Settings.Coap;
            }
        }


        /// <summary>
        /// Gets or sets the gateway header settings used to address a downstream device.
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
        /// Gets or sets whether outgoing messages use broadcast protection and addressing.
        /// </summary>
        public bool Broacast
        {
            get
            {
                return Settings.Broacast;
            }
            set
            {
                Settings.Broacast = value;
            }
        }

        /// <summary>
        /// Gets the current link and application association state.
        /// </summary>
        public ConnectionState ConnectionState
        {
            get
            {
                return Settings.Connected;
            }
        }

        /// <summary>
        /// Generates SNRM request.
        /// </summary>
        /// <remarks>
        /// his method is used to generate send SNRMRequest.
        /// Before the SNRM request can be generated, at least the following
        /// properties must be set:
        /// <ul>
        /// <li>ClientAddress</li>
        /// <li>ServerAddress</li>
        /// </ul>
        /// <b>Note! </b>According to IEC 62056-47: when communicating using
        /// TCP/IP, the SNRM request is not send.
        /// </remarks>
        /// <returns>SNRM request as byte array.</returns>
        /// <seealso cref="ClientAddress"/>
        /// <seealso cref="ServerAddress"/>
        /// <seealso cref="ParseUAResponse"/>
        public byte[] SNRMRequest()
        {
            return SNRMRequest(false);
        }

        /// <summary>
        /// Generates SNRM request.
        /// </summary>
        /// <remarks>
        /// his method is used to generate send SNRMRequest.
        /// Before the SNRM request can be generated, at least the following
        /// properties must be set:
        /// <ul>
        /// <li>ClientAddress</li>
        /// <li>ServerAddress</li>
        /// </ul>
        /// <b>Note! </b>According to IEC 62056-47: when communicating using
        /// TCP/IP, the SNRM request is not send.
        /// </remarks>
        /// <param name="forceParameters">Are HDLC parameters forced. Some meters require this.</param>
        /// <returns>SNRM request as byte array.</returns>
        /// <seealso cref="ClientAddress"/>
        /// <seealso cref="ServerAddress"/>
        /// <seealso cref="ParseUAResponse"/>
        public byte[] SNRMRequest(bool forceParameters)
        {
            //Save default values.
            Settings.Closing = false;
            _initializeMaxInfoTX = HdlcSettings.MaxInfoTX;
            _initializeMaxInfoRX = HdlcSettings.MaxInfoRX;
            _initializeWindowSizeTX = HdlcSettings.WindowSizeTX;
            _initializeWindowSizeRX = HdlcSettings.WindowSizeRX;
            Settings.Connected = ConnectionState.None;
            Settings.PendingSignedResponse = false;
            Settings.SignedResponseRequirements.Clear();
            IsAuthenticationRequired = false;
            Settings.ResetFrameSequence();
            // SNRM request is not used for all communication channels.
            if (InterfaceType == InterfaceType.PlcHdlc)
            {
                return GXDLMS.GetMacHdlcFrame(Settings, (byte)Command.Snrm, 0, null);
            }
            if (InterfaceType != InterfaceType.HDLC && InterfaceType != InterfaceType.HdlcWithModeE)
            {
                return null;
            }
            GXByteBuffer data = new GXByteBuffer(25);
            data.SetUInt8(0x81); // FromatID
            data.SetUInt8(0x80); // GroupID
            data.SetUInt8(0); // Length.
            int maxInfoTX = HdlcSettings.MaxInfoTX, maxInfoRX = HdlcSettings.MaxInfoRX;
            if (HdlcSettings.UseFrameSize)
            {
                byte[] primaryAddress, secondaryAddress;
                primaryAddress = GXDLMS.GetHdlcAddressBytes(Settings.ServerAddress, Settings.ServerAddressSize);
                secondaryAddress = GXDLMS.GetHdlcAddressBytes(Settings.ClientAddress, 0);
                maxInfoTX -= (10 + secondaryAddress.Length);
                maxInfoRX -= (10 + primaryAddress.Length);
            }

            // If custom HDLC parameters are used.
            if (InterfaceType != InterfaceType.PlcHdlc &&
                (forceParameters ||
                GXHdlcSettingsDefault.DefaultMaxInfoTX != maxInfoTX ||
                GXHdlcSettingsDefault.DefaultMaxInfoRX != maxInfoRX ||
                GXHdlcSettingsDefault.DefaultWindowSizeTX != HdlcSettings.WindowSizeTX ||
                GXHdlcSettingsDefault.DefaultWindowSizeRX != HdlcSettings.WindowSizeRX))
            {
                data.SetUInt8((byte)HDLCInfo.MaxInfoTX);
                GXDLMS.AppendHdlcParameter(data, (UInt16)maxInfoTX);
                data.SetUInt8((byte)HDLCInfo.MaxInfoRX);
                GXDLMS.AppendHdlcParameter(data, (UInt16)maxInfoRX);
                data.SetUInt8((byte)HDLCInfo.WindowSizeTX);
                data.SetUInt8(4);
                data.SetUInt32(HdlcSettings.WindowSizeTX);
                data.SetUInt8((byte)HDLCInfo.WindowSizeRX);
                data.SetUInt8(4);
                data.SetUInt32(HdlcSettings.WindowSizeRX);
            }
            // If default HDLC parameters are not used.
            if (data.Size != 3)
            {
                data.SetUInt8(2, (byte)(data.Size - 3)); // Length.
            }
            else
            {
                data = null;
            }
            return GXDLMS.GetHdlcFrame(Settings, (byte)Command.Snrm, data);
        }

        /// <summary>
        /// Parses UAResponse from byte array.
        /// </summary>
        /// <remarks>
        /// </remarks>
        /// <param name="data">Received response bytes.</param>
        /// <seealso cref="ParseUAResponse"/>
        public void ParseUAResponse(GXByteBuffer data)
        {
            if (Settings.InterfaceType == InterfaceType.HDLC ||
                Settings.InterfaceType == InterfaceType.HdlcWithModeE ||
                Settings.InterfaceType == InterfaceType.PlcHdlc)
            {
                GXDLMS.ParseSnrmUaResponse(data, Settings);
                Settings.Connected = ConnectionState.Hdlc;
            }
        }

        /// <summary>
        /// Generate AARQ request.
        /// </summary>
        /// <returns>AARQ request as byte array.</returns>
        /// <seealso cref="ParseAAREResponse"/>
        public byte[][] AARQRequest()
        {
            if (PreEstablishedConnection)
            {
                // AARQ is not generate for pre-established connections.
                return null;
            }
            if (ProposedConformance == 0)
            {
                throw new Exception(Properties.Resources.InvalidConformance);
            }
            //Save default values.
            Settings.Closing = false;
            _initializePduSize = MaxReceivePDUSize;
            _initializeChallenge = Settings.CtoSChallenge;
            Settings.NegotiatedConformance = (Conformance)0;
            Settings.ResetBlockIndex();
            Settings.ServerPublicKeyCertificate = null;
            Settings.Connected &= ~ConnectionState.Dlms;
            GXByteBuffer buff = new GXByteBuffer(20);
            GXDLMS.CheckInit(Settings);
            Settings.StoCChallenge = null;
            if (AutoIncreaseInvokeID)
            {
                Settings.InvokeID = 0;
            }
            else
            {
                Settings.InvokeID = 1;
            }
            // Reset Ephemeral keys.
            Settings.EphemeralBlockCipherKey = null;
            Settings.EphemeralBroadcastBlockCipherKey = null;
            Settings.EphemeralAuthenticationKey = null;
            Settings.EphemeralKek = null;
            //If High authentication is used.
            if (Authentication > Authentication.Low)
            {
                if (!Settings.UseCustomChallenge)
                {
                    Settings.CtoSChallenge = GXSecure.GenerateChallenge(Settings.Authentication, Settings.ChallengeSize);
                }
            }
            else
            {
                Settings.CtoSChallenge = null;
            }
            GXAPDU.GenerateAarq(Settings, Settings.Cipher, null, buff);
            byte[][] reply;
            if (UseLogicalNameReferencing)
            {
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.Aarq, 0, buff, null, 0xff, Command.None);
                reply = GXDLMS.GetLnMessages(p);
            }
            else
            {
                reply = GXDLMS.GetSnMessages(new GXDLMSSNParameters(Settings, Command.Aarq, 0, 0, null, buff));
            }
            return reply;
        }

        /// <summary>
        /// Parses the AARE response.
        /// </summary>
        /// <param name="reply">Received response data.</param>
        /// <remarks>
        /// Parse method will update the following data:
        /// <ul>
        /// <li>DLMSVersion</li>
        /// <li>MaxReceivePDUSize</li>
        /// <li>UseLogicalNameReferencing</li>
        /// <li>LNSettings or SNSettings</li>
        /// </ul>
        /// LNSettings or SNSettings will be updated, depending on the referencing,
        /// Logical name or Short name.
        /// </remarks>
        /// <seealso cref="AARQRequest"/>
        /// <seealso cref="UseLogicalNameReferencing"/>
        /// <seealso cref="DLMSVersion"/>
        /// <seealso cref="MaxReceivePDUSize"/>
        public void ParseAAREResponse(GXByteBuffer reply)
        {
            object result = GXAPDU.ParsePDU(Settings, Settings.Cipher, reply, null, _manufacturerId);
            if (result is ExceptionServiceError serviceError && serviceError != ExceptionServiceError.None)
            {
                throw new GXDLMSExceptionResponse(ExceptionStateError.ServiceNotAllowed,
                    serviceError, Settings.ExpectedInvocationCounter);
            }
            if (Settings.LastInitiateCommand != Command.InitiateResponse || Settings.AssociationFields != 7)
            {
                throw new GXDLMSException(Properties.Resources.AssociationResponseIsMissingRequiredFields);
            }
            IsAuthenticationRequired = Convert.ToInt32(result) == (int)SourceDiagnostic.AuthenticationRequired;
            if (IsAuthenticationRequired)
            {
                System.Diagnostics.Debug.WriteLine("Authentication is required.");
            }
            else
            {
                Settings.Connected |= ConnectionState.Dlms;
            }
            System.Diagnostics.Debug.WriteLine("- Server max PDU size is " + MaxReceivePDUSize);
            if (DLMSVersion != 6)
            {
                throw new GXDLMSException(Properties.Resources.InvalidDLMSVersionNumber);
            }
        }

        /// <summary>
        /// Gets whether the association requires completion of high-level authentication.
        /// </summary>
        /// <seealso cref="GetApplicationAssociationRequest()"/>
        /// <seealso cref="ParseApplicationAssociationResponse"/>
        public bool IsAuthenticationRequired
        {
            get;
            private set;
        }

        /// <summary>
        /// Get challenge request if HLS authentication is used.
        /// </summary>
        /// <returns>Frames containing the HLS authentication request.</returns>
        /// <seealso cref="IsAuthenticationRequired"/>
        /// <seealso cref="ParseApplicationAssociationResponse"/>
        public byte[][] GetApplicationAssociationRequest()
        {
            return GetApplicationAssociationRequest(null);
        }

        /// <summary>
        /// Get challenge request if HLS authentication is used.
        /// </summary>
        /// <returns>Frames containing the HLS authentication request.</returns>
        /// <seealso cref="IsAuthenticationRequired"/>
        /// <seealso cref="ParseApplicationAssociationResponse"/>
        /// <param name="ln">Logical name of the association or object to read.</param>
        public byte[][] GetApplicationAssociationRequest(string ln)
        {
            if (Settings.Authentication != Authentication.HighECDSA &&
                Settings.Authentication != Authentication.HighGMAC &&
                    (Settings.Password == null || Settings.Password.Length == 0))
            {
                throw new ArgumentException(Properties.Resources.PasswordIsInvalid);
            }
            Settings.ResetBlockIndex();
            byte[] challenge;
            //Count challenge for Landis+Gyr. L+G is using custom way to count the challenge.
            if (_manufacturerId == "LGZ" && Settings.Authentication == Enums.Authentication.High)
            {
                challenge = EncryptLandisGyrHighLevelAuthentication(Settings.Password, Settings.StoCChallenge);
                if (UseLogicalNameReferencing)
                {
                    if (string.IsNullOrEmpty(ln))
                    {
                        ln = "0.0.40.0.0.255";
                    }
                    return Method(ln, ObjectType.AssociationLogicalName,
                                  1, challenge, DataType.OctetString);
                }
                return Method(0xFA00, ObjectType.AssociationShortName, 8, challenge, DataType.OctetString);
            }

            byte[] pw;
            if (Settings.Authentication == Enums.Authentication.HighGMAC)
            {
                pw = Settings.Cipher.SystemTitle;
            }
            else if (Settings.Authentication == Enums.Authentication.HighSHA256)
            {
                GXByteBuffer tmp = new GXByteBuffer();
                tmp.Set(Settings.Password);
                tmp.Set(Settings.Cipher.SystemTitle);
                tmp.Set(Settings.SourceSystemTitle);
                tmp.Set(Settings.StoCChallenge);
                tmp.Set(Settings.CtoSChallenge);
                pw = tmp.Array();
            }
            else if (Settings.Authentication == Enums.Authentication.HighECDSA)
            {
                if (Settings.Cipher.SigningKeyPair.Key == null)
                {
                    Settings.Cipher.SigningKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(
                        (GXPublicKey)Settings.GetKey(DLMS.Objects.Enums.CertificateType.DigitalSignature,
                    Settings.SourceSystemTitle, false),
                        Settings.Cipher.SigningKeyPair.Value);
                }
                if (Settings.Cipher.SigningKeyPair.Value == null)
                {
                    Settings.Cipher.SigningKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(Settings.Cipher.SigningKeyPair.Key,
                        (GXPrivateKey)Settings.GetKey(DLMS.Objects.Enums.CertificateType.DigitalSignature,
                    Settings.Cipher.SystemTitle, true));
                }
                GXByteBuffer tmp = new GXByteBuffer();
                tmp.Set(Settings.Cipher.SystemTitle);
                tmp.Set(Settings.SourceSystemTitle);
                tmp.Set(Settings.StoCChallenge);
                tmp.Set(Settings.CtoSChallenge);
                pw = tmp.Array();
            }
            else
            {
                pw = Settings.Password;
            }
            challenge = GXSecure.Secure(Settings, Settings.Cipher, Settings.Cipher.InvocationCounter,
                                               Settings.StoCChallenge, pw);
            if (Settings.Cipher != null && Settings.IncreaseInvocationCounterForGMacAuthentication)
            {
                ++Settings.Cipher.InvocationCounter;
            }
            if (UseLogicalNameReferencing)
            {
                if (string.IsNullOrEmpty(ln))
                {
                    ln = "0.0.40.0.0.255";
                }
                return Method(ln, ObjectType.AssociationLogicalName,
                              1, challenge, DataType.OctetString);
            }
            return Method(0xFA00, ObjectType.AssociationShortName, 8, challenge,
                          DataType.OctetString);
        }

        /// <summary>
        /// Parse server's challenge if HLS authentication is used.
        /// </summary>
        /// <param name="reply">Received response data.</param>
        /// <seealso cref="IsAuthenticationRequired"/>
        /// <seealso cref="GetApplicationAssociationRequest()"/>
        public void ParseApplicationAssociationResponse(GXByteBuffer reply)
        {
            //Landis+Gyr is not returning StoC.
            if (_manufacturerId == "LGZ" && Settings.Authentication == Enums.Authentication.High)
            {
                Settings.Connected |= ConnectionState.Dlms;
            }
            else
            {
                GXDataInfo info = new GXDataInfo();
                bool equals = false;
                byte[] value = (byte[])GXCommon.GetData(Settings, reply, info);
                if (value != null)
                {
                    byte[] secret;
                    UInt32 ic = 0;
                    if (Settings.Authentication == Enums.Authentication.HighECDSA)
                    {
#if !WINDOWS_UWP
                        if (Settings.Cipher.Equals(new KeyValuePair<byte[], byte[]>()))
                        {
                            throw new ArgumentNullException(Properties.Resources.SigningKeyPairIsEmpty);
                        }
                        GXByteBuffer tmp2 = new GXByteBuffer();
                        tmp2.Set(Settings.SourceSystemTitle);
                        tmp2.Set(Settings.Cipher.SystemTitle);
                        tmp2.Set(Settings.CtoSChallenge);
                        tmp2.Set(Settings.StoCChallenge);
                        GXEcdsa sig = new GXEcdsa(Settings.Cipher.SigningKeyPair.Key);
                        equals = sig.Verify(value, tmp2.Array());
#endif //!WINDOWS_UWP                    
                    }
                    else
                    {
                        if (Settings.Authentication == Authentication.HighGMAC)
                        {
                            secret = Settings.SourceSystemTitle;
                            GXByteBuffer bb = new GXByteBuffer(value);
                            bb.GetUInt8();
                            ic = bb.GetUInt32();
                        }
                        else if (Settings.Authentication == Enums.Authentication.HighSHA256)
                        {
                            GXByteBuffer tmp2 = new GXByteBuffer();
                            tmp2.Set(Settings.Password);
                            tmp2.Set(Settings.SourceSystemTitle);
                            tmp2.Set(Settings.Cipher.SystemTitle);
                            tmp2.Set(Settings.CtoSChallenge);
                            tmp2.Set(Settings.StoCChallenge);
                            secret = tmp2.Array();
                        }
                        else
                        {
                            secret = Settings.Password;
                        }
                        byte[] tmp = GXSecure.Secure(Settings, Settings.Cipher, ic,
                                                     Settings.CtoSChallenge, secret);
                        GXByteBuffer challenge = new GXByteBuffer(tmp);
                        equals = challenge.Compare(value);
                    }
                    Settings.Connected |= ConnectionState.Dlms;
                }
                if (!equals)
                {
                    Settings.Connected &= ~ConnectionState.Dlms;
                    throw new GXDLMSException(AssociationResult.PermanentRejected,
                        SourceDiagnostic.AuthenticationFailure);
                }
            }
        }

        /// <summary>
        /// The version can be used for backward compatibility.
        /// </summary>
        public int Version
        {
            get
            {
                return Settings.Version;
            }
            set
            {
                Settings.Version = value;
            }
        }

        /// <summary>
        /// Gets or sets whether an association release includes a protected xDLMS initiate request.
        /// </summary>
        /// <remarks>
        /// New DLMS Conformance Tests tests expect protected release.
        /// It's not optional anymore.
        /// </remarks>
        public bool UseProtectedRelease
        {
            get;
            set;
        } = true;

        /// <summary>
        /// Generates a request to release the connection.
        /// </summary>
        /// <returns>Release request, as byte array.</returns>
        public byte[][] ReleaseRequest()
        {
            return ReleaseRequest(false);
        }

        /// <summary>
        /// Generates a request to release the connection.
        /// </summary>
        /// <returns>Release request, as byte array.</returns>
        /// <param name="force">Whether to generate the request even if the connection is not established.</param>
        public byte[][] ReleaseRequest(bool force)
        {
            if (PreEstablishedConnection)
            {
                // Disconnect message is not used for pre-established connections.
                return null;
            }
            // If connection is not established, there is no need to send
            // DisconnectRequest.
            if (!force && (Settings.Connected & ConnectionState.Dlms) == 0)
            {
                return null;
            }
            _releasePduSize = Settings.MaxPduSize;
            _releaseConformance = Settings.NegotiatedConformance;
            GXByteBuffer buff = new GXByteBuffer();
            if (!UseProtectedRelease || Settings.Cipher.Security == Security.None)
            {
                buff.SetUInt8(3);
                buff.SetUInt8(0x80);
                buff.SetUInt8(1);
                buff.SetUInt8(0);
            }
            else
            {
                //Length.
                buff.SetUInt8(0);
                buff.SetUInt8(0x80);
                buff.SetUInt8(01);
                buff.SetUInt8(00);
                //Restore default PDU size for the release.
                MaxReceivePDUSize = _initializePduSize;
                Settings.NegotiatedConformance = Settings.ProposedConformance;
                GXAPDU.GenerateUserInformation(Settings, Settings.Cipher, null, buff);
                //Increase IC.
                if (Settings.IsCiphered(false))
                {
                    ++Settings.Cipher.InvocationCounter;
                }
                buff.SetUInt8(0, (byte)(buff.Size - 1));
            }
            byte[][] reply;
            if (UseLogicalNameReferencing)
            {
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.ReleaseRequest, 0, buff, null, 0xff, Command.None);
                reply = GXDLMS.GetLnMessages(p);
            }
            else
            {
                reply = GXDLMS.GetSnMessages(new GXDLMSSNParameters(Settings, Command.ReleaseRequest, 0xFF, 0xFF, null, buff));
            }
            Settings.Connected &= ~ConnectionState.Dlms;
            Settings.Closing = true;
            //Restore default values.
            MaxReceivePDUSize = _initializePduSize;
            Settings.CtoSChallenge = _initializeChallenge;
            return reply;
        }

        /// <summary>
        /// Parses the release response from the meter.
        /// </summary>
        /// <param name="value">Release request from the meter.</param>
        public void ParseRelease(GXByteBuffer value)
        {
            value.Position = 0;
            if (value.GetUInt8() != (byte)Command.ReleaseResponse)
            {
                throw new ArgumentException(Properties.Resources.InvalidReleaseResponse);
            }
            int length = GXCommon.GetObjectCount(value);
            if (length != value.Available)
            {
                throw new ArgumentException(Properties.Resources.InvalidReleaseResponseLength);
            }
            if (value.Available != 0 && value.GetUInt8(value.Position) == 0x80)
            {
                value.GetUInt8();
                if (GXCommon.GetObjectCount(value) != 1)
                {
                    throw new ArgumentException(Properties.Resources.InvalidReleaseResponseReason);
                }
                byte reason = value.GetUInt8();
                if (!Enum.IsDefined(typeof(ReleaseResponseReason), (ReleaseResponseReason)reason))
                {
                    throw new ArgumentException(Properties.Resources.InvalidReleaseResponseReason);
                }
            }
            if (value.Available != 0)
            {
                if (value.GetUInt8(value.Position) != 0xBE)
                {
                    throw new ArgumentException(Properties.Resources.InvalidReleaseResponse);
                }
                UInt16 expectedPduSize = _releasePduSize ?? Settings.MaxPduSize;
                Conformance expectedConformance = _releaseConformance ?? Settings.NegotiatedConformance;
                value.GetUInt8();
                ExceptionServiceError error = GXAPDU.ParseUserInformation(Settings, Settings.Cipher, value, null,
                    Settings.Cipher != null && Settings.Cipher.Security != Security.None);
                if (error != ExceptionServiceError.None)
                {
                    throw new GXDLMSExceptionResponse(ExceptionStateError.ServiceNotAllowed,
                        error, Settings.ExpectedInvocationCounter);
                }
                if (Settings.LastInitiateCommand != Command.InitiateResponse)
                {
                    throw new ArgumentException(Properties.Resources.InvalidReleaseResponseInitiateService);
                }
                if (expectedPduSize != Settings.MaxPduSize)
                {
                    throw new ArgumentException(Properties.Resources.InvalidReleaseResponse);
                }
                if (expectedConformance != Settings.NegotiatedConformance)
                {
                    throw new ArgumentException(Properties.Resources.InvalidReleaseResponse);
                }
            }
        }

        /// <summary>
        /// Generates a disconnect request.
        /// </summary>
        /// <returns>Disconnected request, as byte array.</returns>
        public byte[] DisconnectRequest()
        {
            return DisconnectRequest(false);
        }

        /// <summary>
        /// Generates a disconnect request.
        /// </summary>
        /// <returns>Disconnected request, as byte array.</returns>
        /// <param name="force">Whether to generate the request even if the connection is not established.</param>
        public byte[] DisconnectRequest(bool force)
        {
            if (!force && Settings.Connected == ConnectionState.None)
            {
                return null;
            }
            byte[] ret = null;
            if (GXDLMS.UseHdlc(Settings.InterfaceType))
            {
                if (Settings.InterfaceType == InterfaceType.PlcHdlc)
                {
                    ret = GXDLMS.GetMacHdlcFrame(Settings, (byte)Command.DisconnectRequest, 0, null);
                }
                else
                {
                    ret = GXDLMS.GetHdlcFrame(Settings, (byte)Command.DisconnectRequest, null);
                }
            }
            else if (force || Settings.Connected == ConnectionState.Dlms)
            {
                ret = ReleaseRequest(force)[0];
            }
            if (GXDLMS.UseHdlc(Settings.InterfaceType))
            {
                //Restore default HDLC values.
                HdlcSettings.MaxInfoTX = _initializeMaxInfoTX;
                HdlcSettings.MaxInfoRX = _initializeMaxInfoRX;
                HdlcSettings.WindowSizeTX = _initializeWindowSizeTX;
                HdlcSettings.WindowSizeRX = _initializeWindowSizeRX;
            }
            //Restore default values.
            MaxReceivePDUSize = _initializePduSize;
            Settings.Connected = ConnectionState.None;
            Settings.PendingSignedResponse = false;
            Settings.SignedResponseRequirements.Clear();
            Settings.ResetFrameSequence();
            Settings.Closing = true;
            return ret;
        }

        /// <summary>
        /// Returns object types.
        /// </summary>
        /// <returns>CLR types implementing the supported COSEM interface classes.</returns>
        /// <remarks>
        /// This can be used with serialization.
        /// </remarks>
        public static Type[] GetObjectTypes()
        {
            return GXDLMS.GetObjectTypes(_availableObjectTypes);
        }

        /// <summary>
        /// Returns object types and version numbers.
        /// </summary>
        /// <returns>Supported COSEM interface classes paired with their version numbers.</returns>
        /// <remarks>
        /// This can be used with serialization.
        /// </remarks>
        public static KeyValuePair<ObjectType, int>[] GetObjectTypes2()
        {
            return GXDLMS.GetObjectTypes2(_availableObjectTypes);
        }

        /// <summary>
        /// Creates and populates a COSEM object from an association view entry.
        /// </summary>
        /// <param name="ClassID">Class ID.</param>
        /// <param name="Version">Object version.</param>
        /// <param name="BaseName">Short name.</param>
        /// <param name="LN">Logical name.</param>
        /// <param name="AccessRights">Access rights.</param>
        /// <returns>The COSEM object populated from the association view entry.</returns>
        /// <param name="lnVersion">Logical name association version.</param>
        /// <param name="settings">DLMS communication settings.</param>
        internal static GXDLMSObject CreateDLMSObject(GXDLMSSettings settings, int ClassID, object Version, int BaseName, object LN, object AccessRights, int lnVersion)
        {
            ObjectType type = (ObjectType)ClassID;
            GXDLMSObject obj = GXDLMS.CreateObject(settings, (int)type, Convert.ToByte(Version), _availableObjectTypes);
            UpdateObjectData(obj, type, Version, BaseName, LN, AccessRights, lnVersion);
            return obj;
        }

        /// <summary>
        /// Decodes the association view and filters unsupported or inactive objects.
        /// </summary>
        /// <param name="buff">Encoded association view.</param>
        /// <param name="onlyKnownObjects">Whether to omit unsupported object types.</param>
        /// <param name="ignoreInactiveObjects">Whether to omit objects with an inactive logical name.</param>
        /// <returns>Objects retained from the association view.</returns>
        private GXDLMSObjectCollection ParseSNObjects(GXByteBuffer buff, bool onlyKnownObjects, bool ignoreInactiveObjects)
        {
            //Get array tag.
            byte size = buff.GetUInt8();
            //Check that data is in the array
            if (size != 0x01)
            {
                throw new GXDLMSException(Properties.Resources.InvalidResponse);
            }
            GXDLMSObjectCollection items = new GXDLMSObjectCollection(this);
            long cnt = GXCommon.GetObjectCount(buff);
            GXDataInfo info = new GXDataInfo();
            for (long objPos = 0; objPos != cnt; ++objPos)
            {
                // Some meters give wrong item count.
                if (buff.Position == buff.Size)
                {
                    break;
                }
                GXStructure objects = (GXStructure)GXCommon.GetData(Settings, buff, info);
                info.Clear();
                if (objects.Count != 4)
                {
                    throw new GXDLMSException(Properties.Resources.InvalidStructureFormat);
                }
                int ot = Convert.ToUInt16(objects[1]);
                int baseName = Convert.ToInt32(objects[0]) & 0xFFFF;
                int version = Convert.ToByte(objects[2]);
                if (!onlyKnownObjects || _availableObjectTypes.ContainsKey((ObjectType)ot))
                {
                    GXDLMSObject comp = CreateDLMSObject(Settings, ot, objects[2], baseName, objects[3], null, 2);
                    if (comp != null)
                    {
                        if (!ignoreInactiveObjects || comp.LogicalName != "0.0.127.0.0.0")
                        {
                            items.Add(comp);
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine(string.Format("Inactive object : {0} {1}", ot, baseName));
                        }
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine(string.Format("Unknown object : {0} {1}", ot, baseName));
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine(string.Format("Unknown object : {0} {1}", ot, baseName));
                }
            }
            return items;
        }

        /// <summary>
        /// Updates a COSEM object's identity, version and access rights from an association view entry.
        /// </summary>
        /// <param name="objectType">The COSEM interface class identifier.</param>
        /// <param name="version">The COSEM interface class version.</param>
        /// <param name="baseName">The object's short name base address.</param>
        /// <param name="logicalName">The object's six-byte logical name.</param>
        /// <param name="accessRights">The encoded attribute and method access rights from the association view.</param>
        /// <param name="lnVersion">The logical name association version governing access rights decoding.</param>
        /// <param name="obj">COSEM object to update.</param>
        internal static void UpdateObjectData(
            GXDLMSObject obj,
            ObjectType objectType,
            object version,
            object baseName,
            object logicalName,
            object accessRights,
            int lnVersion)
        {
            int tmp;
            obj.ObjectType = objectType;
            if (obj != null && obj.GetType() != typeof(GXDLMSObject))
            {
                //Some meters return only supported access rights.
                //All access rights are set to NoAccess.
                if (lnVersion < 3)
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
            }
            // Check access rights...
            if (accessRights is List<object> && ((List<object>)accessRights).Count == 2)
            {
                //access_rights: access_right
                List<object> access = (List<object>)accessRights;
                foreach (List<object> attributeAccess in (List<object>)access[0])
                {
                    int id = Convert.ToInt32(attributeAccess[0]);
                    tmp = Convert.ToInt32(attributeAccess[1]);
                    //With some meters id is negative.
                    if (id > 0)
                    {
                        if (lnVersion < 3)
                        {
                            obj.SetAccess(id, (AccessMode)tmp);
                        }
                        else
                        {
                            obj.SetAccess3(id, (AccessMode3)tmp);
                        }
                    }
                    if (attributeAccess.Count > 2 && attributeAccess[2] != null)
                    {
                        byte value = 0;
                        foreach (object it in (GXArray)attributeAccess[2])
                        {
                            value |= (byte)(1 << Convert.ToSByte(it));
                        }
                        obj.SetAccessSelector(id, value);
                    }
                }
                if (((List<object>)access[1]).Count != 0)
                {
                    if (((List<object>)access[1])[0] is List<object>)
                    {
                        foreach (List<object> methodAccess in (List<object>)access[1])
                        {
                            int id = Convert.ToInt32(methodAccess[0]);
                            //If version is 0.
                            if (methodAccess[1] is Boolean)
                            {
                                tmp = ((Boolean)methodAccess[1]) ? 1 : 0;
                            }
                            else//If version is 1.
                            {
                                tmp = Convert.ToInt32(methodAccess[1]);
                            }
                            if (id > 0)
                            {
                                if (lnVersion < 3)
                                {
                                    obj.SetMethodAccess(id, (MethodAccessMode)tmp);
                                }
                                else
                                {
                                    obj.SetMethodAccess3(id, (MethodAccessMode3)tmp);
                                }
                            }
                        }
                    }
                    else //All versions from Actaris SL 7000 do not return collection as standard says.
                    {
                        List<object> arr = (List<object>)access[1];
                        int id = Convert.ToInt32(arr[0]) + 1;
                        //If version is 0.
                        if (arr[1] is Boolean)
                        {
                            tmp = ((Boolean)arr[1]) ? 1 : 0;
                        }
                        else //If version is 1.
                        {
                            tmp = Convert.ToInt32(arr[1]);
                        }
                        if (lnVersion < 3)
                        {
                            obj.SetMethodAccess(id, (MethodAccessMode)tmp);
                        }
                        else
                        {
                            obj.SetMethodAccess3(id, (MethodAccessMode3)tmp);
                        }
                    }
                }
            }
            if (baseName != null)
            {
                obj.ShortName = Convert.ToUInt16(baseName);
            }
            if (version != null)
            {
                obj.Version = Convert.ToInt32(version);
            }
            if (logicalName is byte[])
            {
                obj.LogicalName = GXCommon.ToLogicalName((byte[])logicalName);
            }
            else
            {
                obj.LogicalName = logicalName.ToString();
            }
        }

        /// <summary>
        /// Gets the client's COSEM object collection, including objects loaded from the association view.
        /// </summary>
        public GXDLMSObjectCollection Objects
        {
            get
            {
                return Settings.Objects;
            }
        }

        /// <summary>
        /// Parses the COSEM objects of the received data.
        /// </summary>
        /// <param name="data">Received data, from the device, as byte array. </param>
        /// <param name="onlyKnownObjects">Parse only DLMS standard objects. Manufacture specific objects are ignored.</param>
        /// <returns>Collection of COSEM objects.</returns>
        public GXDLMSObjectCollection ParseObjects(
        GXByteBuffer data,
        bool onlyKnownObjects)
        {
            return ParseObjects(data, onlyKnownObjects, true);
        }

        /// <summary>
        /// Parses the COSEM objects of the received data.
        /// </summary>
        /// <param name="data">Received data, from the device, as byte array. </param>
        /// <param name="onlyKnownObjects">Parse only DLMS standard objects. Manufacture specific objects are ignored.</param>
        /// <param name="ignoreInactiveObjects">Inactive objects are ignored.</param>
        /// <returns>Collection of COSEM objects.</returns>
        public GXDLMSObjectCollection ParseObjects(
        GXByteBuffer data,
        bool onlyKnownObjects,
        bool ignoreInactiveObjects)
        {
            if (data == null || data.Size == 0)
            {
                throw new GXDLMSException(Properties.Resources.ParseObjectsFailedInvalidParameter);
            }
            GXDLMSObjectCollection objects = null;
            if (UseLogicalNameReferencing)
            {
                objects = ParseLNObjects(data, onlyKnownObjects, ignoreInactiveObjects);
            }
            else
            {
                objects = ParseSNObjects(data, onlyKnownObjects, ignoreInactiveObjects);
            }
            if (CustomObisCodes != null)
            {
                foreach (GXObisCode it in CustomObisCodes)
                {
                    if (it.Append)
                    {
                        GXDLMSObject obj = GXDLMSClient.CreateObject(it.ObjectType);
                        obj.Version = it.Version;
                        obj.LogicalName = it.LogicalName;
                        obj.Description = it.Description;
                        objects.Add(obj);
                    }
                }
            }
            GXDLMSConverter c = Converter ?? new GXDLMSConverter(Standard);
            c.UpdateOBISCodeInformation(objects);
            Settings.Objects = objects;
            Settings.Objects.Parent = this;
            return objects;
        }

        /// <summary>
        /// Returns collection of push objects.
        /// </summary>
        /// <param name="data">Received data.</param>
        /// <returns>Array of objects and called indexes.</returns>
        public List<KeyValuePair<GXDLMSObject, int>> ParsePushObjects(List<object> data)
        {
            List<KeyValuePair<GXDLMSObject, int>> objects = new List<KeyValuePair<GXDLMSObject, int>>();
            if (data != null)
            {
                GXDLMSConverter c = Converter ?? new GXDLMSConverter(Standard);
                foreach (object tmp in data)
                {
                    List<object> it;
                    if (tmp is List<object>)
                    {
                        it = (List<object>)tmp;
                    }
                    else
                    {
                        it = new List<object>((object[])tmp);
                    }
                    int classID = ((UInt16)(it[0])) & 0xFFFF;
                    if (classID > 0)
                    {
                        GXDLMSObject comp;
                        comp = this.Objects.FindByLN((ObjectType)classID, GXCommon.ToLogicalName(it[1] as byte[]));
                        if (comp == null)
                        {
                            comp = GXDLMSClient.CreateDLMSObject(Settings, classID, 0, 0, it[1], null, 2);
                            c.UpdateOBISCodeInformation(comp);
                        }
                        if ((comp is IGXDLMSBase))
                        {
                            objects.Add(new KeyValuePair<GXDLMSObject, int>(comp, (sbyte)it[2]));
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine(string.Format("Unknown object : {0} {1}",
                                classID, GXCommon.ToLogicalName((byte[])it[1])));
                        }
                    }
                }
            }
            return objects;
        }

        /// <summary>
        /// Decodes the association view and filters unsupported or inactive objects.
        /// </summary>
        /// <param name="buff">Encoded association view.</param>
        /// <param name="onlyKnownObjects">Whether to omit unsupported object types.</param>
        /// <param name="ignoreInactiveObjects">Whether to omit objects with an inactive logical name.</param>
        /// <returns>Objects retained from the association view.</returns>
        private GXDLMSObjectCollection ParseLNObjects(
        GXByteBuffer buff,
        bool onlyKnownObjects,
        bool ignoreInactiveObjects)
        {
            byte size = buff.GetUInt8();
            //Check that data is in the array.
            if (size != 0x01)
            {
                throw new GXDLMSException(Properties.Resources.InvalidResponse);
            }
            //get object count
            int cnt = GXCommon.GetObjectCount(buff);
            int objectCnt = 0;
            GXDLMSObjectCollection items = new GXDLMSObjectCollection(this);
            GXDataInfo info = new GXDataInfo();
            int lnVersion = 2;
            //Find LN Version because some meters don't add LN Association the first object.
            int pos = buff.Position;
            while (buff.Position != buff.Size && cnt != objectCnt)
            {
                info.Clear();
                GXStructure objects = (GXStructure)GXCommon.GetData(Settings, buff, info);
                if (objects.Count != 4)
                {
                    throw new GXDLMSException(Properties.Resources.InvalidStructureFormat);
                }
                ++objectCnt;
                int ot = Convert.ToInt16(objects[0]);
                //Get LN association version.
                if (ot == (int)ObjectType.AssociationLogicalName
                     && GXCommon.ToLogicalName((byte[])objects[2]) == "0.0.40.0.0.255")
                {
                    lnVersion = Convert.ToInt32(objects[1]);
                    break;
                }
            }
            objectCnt = 0;
            buff.Position = pos;
            //Some meters give wrong item count.
            while (buff.Position != buff.Size && cnt != objectCnt)
            {
                info.Clear();
                GXStructure objects = (GXStructure)GXCommon.GetData(Settings, buff, info);
                if (objects.Count != 4)
                {
                    throw new GXDLMSException(Properties.Resources.InvalidStructureFormat);
                }
                ++objectCnt;
                UInt16 ot = Convert.ToUInt16(objects[0]);
                int version = Convert.ToByte(objects[1]);
                if (!onlyKnownObjects || _availableObjectTypes.ContainsKey((ObjectType)ot))
                {
                    GXDLMSObject comp = CreateDLMSObject(Settings, ot, objects[1], 0, objects[2], objects[3], lnVersion);
                    if (comp != null)
                    {
                        if ((!ignoreInactiveObjects || comp.LogicalName != "0.0.127.0.0.0"))
                        {
                            items.Add(comp);
                        }
                        else
                        {
                            System.Diagnostics.Debug.WriteLine(string.Format("Inactive object : {0} {1}", ot, comp.LogicalName));
                        }
                    }
                }
                else
                {
                    GXDLMSObject comp = CreateDLMSObject(Settings, ot, objects[1], 0, objects[2], objects[3], lnVersion);
                    if (comp != null && comp.GetType() != typeof(GXDLMSObject))
                    {
                        items.Add(comp);
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine(string.Format("Unknown object : {0} {1}", ot, GXCommon.ToLogicalName((byte[])objects[2])));
                    }
                }
            }
            if (cnt != objectCnt)
            {
                System.Diagnostics.Debug.WriteLine(string.Format("Association expect size is {0} and actual size is {1}", cnt, objectCnt));
            }
            return items;
        }


        /// <summary>
        /// Get Value from byte array received from the meter.
        /// </summary>
        /// <param name="target">Target COSEM object.</param>
        /// <param name="attributeIndex">One-based attribute index.</param>
        /// <param name="value">Initial or converted value.</param>
        /// <returns>Updated attribute value.</returns>
        public object UpdateValue(
            GXDLMSObject target,
            int attributeIndex,
            object value)
        {
            return UpdateValue(target, attributeIndex, value, null);
        }

        /// <summary>
        /// Get Value from byte array received from the meter.
        /// </summary>
        /// <param name="target">Target COSEM object.</param>
        /// <param name="attributeIndex">One-based attribute index.</param>
        /// <param name="value">Initial or converted value.</param>
        /// <param name="columns">Selected capture objects for a profile generic value.</param>
        /// <returns>Updated attribute value.</returns>
        public object UpdateValue(
            GXDLMSObject target,
            int attributeIndex,
            object value,
            List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> columns)
        {
            //Update data type if value is readable.
            if (value != null && target.GetDataType(attributeIndex) == DataType.None)
            {
                try
                {
                    target.SetDataType(attributeIndex, GXCommon.GetDLMSDataType(value.GetType()));
                }
                catch (Exception)
                {
                    //It's ok if this fails.
                }
            }
            if (value is byte[])
            {
                DataType type = target.GetUIDataType(attributeIndex);
                if (type != DataType.None)
                {
                    if (type == DataType.DateTime && ((byte[])value).Length == 5)
                    {
                        type = DataType.Date;
                        target.SetUIDataType(attributeIndex, type);
                    }
                    value = ChangeType((byte[])value, type, UseUtc2NormalTime);
                }
            }
            ValueEventArgs e = new ValueEventArgs(Settings, target, attributeIndex, 0, columns);
            e.Value = value;
            (target as IGXDLMSBase).SetValue(Settings, e);
            target.ClearDirty(e.Index);
            return target.GetValues()[attributeIndex - 1];
        }

        /// <summary>
        /// Update list values.
        /// </summary>
        /// <param name="list">COSEM objects to update.</param>
        /// <param name="values">Received values.</param>
        public void UpdateValues(List<KeyValuePair<GXDLMSObject, int>> list, List<object> values)
        {
            int pos = 0;
            foreach (KeyValuePair<GXDLMSObject, int> it in list)
            {
                ValueEventArgs e = new ValueEventArgs(Settings, it.Key, it.Value, 0, null);
                e.Value = values[pos];
                DataType type;
                if (e.Value is byte[] && (type = it.Key.GetUIDataType(it.Value)) != DataType.None)
                {
                    e.Value = GXDLMSClient.ChangeType((byte[])e.Value, type, UseUtc2NormalTime);
                }
                (it.Key as IGXDLMSBase).SetValue(Settings, e);
                it.Key.ClearDirty(e.Index);
                ++pos;
            }
        }

        /// <summary>
        /// Parse access response.
        /// </summary>
        /// <param name="list">Collection of access items.</param>
        /// <param name="data">Received data from the meter.</param>
        /// <seealso cref="AccessRequest"/>
        public void ParseAccessResponse(
            List<GXDLMSAccessItem> list,
            GXByteBuffer data)
        {
            //Get count
            GXDataInfo info = new GXDataInfo();
            int cnt = GXCommon.GetObjectCount(data);
            if (list.Count != cnt)
            {
                throw new ArgumentOutOfRangeException(Properties.Resources.ValueCountMismatch);
            }
            foreach (GXDLMSAccessItem it in list)
            {
                info.Clear();
                it.Value = GXCommon.GetData(Settings, data, info);
            }
            //Get status codes.
            cnt = GXCommon.GetObjectCount(data);
            if (list.Count != cnt)
            {
                throw new ArgumentOutOfRangeException(Properties.Resources.ValueCountMismatch);
            }
            foreach (GXDLMSAccessItem it in list)
            {
                //Get access type.
                data.GetUInt8();
                //Get status.
                it.Error = (ErrorCode)data.GetUInt8();
                if (it.Command == AccessServiceCommandType.Get && it.Error == ErrorCode.Ok)
                {
                    UpdateValue(it.Target, it.Index, it.Value);
                }
            }
        }

        /// <summary>
        /// Finds the attribute settings for a COSEM object.
        /// </summary>
        /// <param name="item">COSEM object whose attribute settings are queried.</param>
        /// <param name="index">Index of the item to process.</param>
        /// <returns>Attribute settings, or null if the attribute has no settings.</returns>
        public static GXDLMSAttributeSettings GetAttributeInfo(
            GXDLMSObject item,
            int index)
        {
            GXDLMSAttributeSettings att = item.Attributes.Find(index);
            return att;
        }


        /// <summary>
        /// Changes byte array received from the meter to given type.
        /// </summary>
        /// <param name="value">Byte array received from the meter.</param>
        /// <param name="type">Wanted type.</param>
        /// <returns>Value changed by type.</returns>
        public static object ChangeType(byte[] value, DataType type)
        {
            return ChangeType(new GXByteBuffer(value), type, false);
        }

        /// <summary>
        /// Changes byte array received from the meter to given type.
        /// </summary>
        /// <param name="value">Byte array received from the meter.</param>
        /// <param name="type">Wanted type.</param>
        /// <param name="useUtc">Standard says that Time zone is from normal time to UTC in minutes.
        /// If meter is configured to use UTC time (UTC to normal time) set this to true.</param>
        /// <returns>Value changed by type.</returns>
        public static object ChangeType(byte[] value, DataType type, bool useUtc)
        {
            return ChangeType(new GXByteBuffer(value), type, useUtc);
        }

        /// <summary>
        /// Changes byte array received from the meter to given type.
        /// </summary>
        /// <param name="value">Byte array received from the meter.</param>
        /// <param name="type">Wanted type.</param>
        /// <returns>Value changed by type.</returns>
        public object ChangeType(GXByteBuffer value, DataType type)
        {
            return ChangeType(value, type, false);
        }

        /// <summary>
        /// Changes byte array received from the meter to given type.
        /// </summary>
        /// <param name="value">Byte array received from the meter.</param>
        /// <param name="type">Wanted type.</param>
        /// <param name="useUtc">Standard says that Time zone is from normal time to UTC in minutes.
        /// If meter is configured to use UTC time (UTC to normal time) set this to true.</param>
        /// <returns>Value changed by type.</returns>
        public static object ChangeType(GXByteBuffer value, DataType type, bool useUtc)
        {
            if ((value == null || value.Size == 0) && (type == DataType.String || type == DataType.OctetString))
            {
                return string.Empty;
            }
            if (value == null)
            {
                return null;
            }
            if (type == DataType.None)
            {
                return BitConverter.ToString(value.Data, value.Position, value.Size - value.Position).Replace('-', ' ');
            }
            if (type == DataType.OctetString)
            {
                return value.Array();
            }
            if (type == DataType.String && !value.IsAsciiString())
            {
                return value;
            }
            if (value.Size == 0
                    && (type == DataType.String || type == DataType.OctetString))
            {
                return "";
            }
            if (value.Size == 0 && type == DataType.DateTime)
            {
                return new GXDateTime(DateTime.MinValue);
            }
            if (value.Size == 0 && type == DataType.Date)
            {
                return new GXDate(DateTime.MinValue);
            }
            if (value.Size == 0 && type == DataType.Time)
            {
                return new GXTime(DateTime.MinValue);
            }

            GXDataInfo info = new GXDataInfo();
            info.Type = type;
            GXDLMSSettings settings = new GXDLMSSettings(false, InterfaceType.HDLC);
            settings.UseUtc2NormalTime = useUtc;
            Object ret = GXCommon.GetData(settings, value, info);
            if (!info.Complete)
            {
                throw new GXDLMSInsufficientDataException(GXCommon.GetObjectCount(value), value.Available);
            }
            return ret;
        }

        /// <summary>
        /// Reads the selected object from the device.
        /// </summary>
        /// <remarks>
        /// This method is used to get all registers in the device.
        /// </remarks>
        /// <returns>Read request, as byte array.</returns>
        public byte[][] GetObjectsRequest()
        {
            return GetObjectsRequest(null);
        }

        /// <summary>
        /// Reads the selected object from the device.
        /// </summary>
        /// <remarks>
        /// This method is used to get all registers in the device.
        /// </remarks>
        /// <returns>Read request, as byte array.</returns>
        /// <param name="ln">Logical name of the association or object to read.</param>
        public byte[][] GetObjectsRequest(string ln)
        {
            object name;
            Settings.ResetBlockIndex();
            if (UseLogicalNameReferencing)
            {
                if (string.IsNullOrEmpty(ln))
                {
                    name = "0.0.40.0.0.255";
                }
                else
                {
                    name = ln;
                }
            }
            else
            {
                name = (ushort)0xFA00;
            }
            return Read(name, ObjectType.AssociationLogicalName, 2, null, 0);
        }

        /// <summary>
        /// Generate Method (Action) request.
        /// </summary>
        /// <param name="item">object to write.</param>
        /// <param name="index">Attribute index where data is write.</param>
        /// <returns>The encoded action request frames to send to the device.</returns>
        /// <param name="data">Data to process.</param>
        public byte[][] Method(GXDLMSObject item, int index, Object data)
        {
            return Method(item.Name, item.ObjectType, index, data, DataType.None);
        }

        /// <summary>
        /// Generate Method (Action) request.
        /// </summary>
        /// <param name="item">object to write.</param>
        /// <param name="index">Attribute index where data is write.</param>
        /// <param name="data">Additional data.</param>
        /// <param name="type">Additional data type.</param>
        /// <returns>The encoded action request frames to send to the device.</returns>
        public byte[][] Method(GXDLMSObject item, int index, Object data, DataType type)
        {
            int mode = (int)item.GetMethodAccess3(index);
            return Method(item.Name, item.ObjectType, index, data, type, mode);
        }

        /// <summary>
        /// Generate Method (Action) request.
        /// </summary>
        /// <param name="name">Method object short name or Logical Name.</param>
        /// <param name="objectType">Object type.</param>
        /// <param name="index">Method index.</param>
        /// <param name="value">Additional data.</param>
        /// <param name="type">Additional data type.</param>
        /// <returns>The encoded action request frames to send to the device.</returns>
        public byte[][] Method(object name, ObjectType objectType, int index, Object value, DataType type)
        {
            return Method(name, objectType, index, value, type, 0);
        }

        /// <summary>
        /// Generate Method (Action) request.
        /// </summary>
        /// <param name="name">Method object short name or Logical Name.</param>
        /// <param name="objectType">Object type.</param>
        /// <param name="index">Method index.</param>
        /// <param name="value">Additional data.</param>
        /// <param name="type">Additional data type.</param>
        /// <returns>The encoded action request frames to send to the device.</returns>
        /// <param name="mode">Method access mode.</param>
        private byte[][] Method(object name, ObjectType objectType, int index, Object value, DataType type, int mode)
        {
            if (name == null || (index < 1 && Standard != Standard.Italy))
            {
                throw new ArgumentOutOfRangeException(Properties.Resources.InvalidParameter);
            }
            Settings.ResetBlockIndex();
            if (type == DataType.None && value != null)
            {
                type = GXDLMSConverter.GetDLMSDataType(value);
            }
            GXByteBuffer attributeDescriptor = new GXByteBuffer();
            GXByteBuffer data = new GXByteBuffer();
            // An absent LN invocation parameter has no data value on the wire.
            if (!UseLogicalNameReferencing || type != DataType.None)
            {
                GXCommon.SetData(Settings, data, type, value);
            }
            if (UseLogicalNameReferencing)
            {
                // CI
                attributeDescriptor.SetUInt16((UInt16)objectType);
                // Add LN
                attributeDescriptor.Set(GXCommon.LogicalNameToBytes((string)name));
                // Attribute ID.
                attributeDescriptor.SetUInt8((byte)index);
                // Method Invocation Parameters is not used.
                if (type == DataType.None)
                {
                    attributeDescriptor.SetUInt8(0);
                }
                else
                {
                    attributeDescriptor.SetUInt8(1);
                }
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.MethodRequest,
                    (byte)ActionRequestType.Normal, attributeDescriptor, data, 0xff, Command.None);
                p.AccessMode = mode;
                //GBT Window size or streaming is not used with method because there is no information available from the
                //GBT block number and client doesn't know when ACK is expected.
                return GXDLMS.GetLnMessages(p);
            }
            else
            {
                int ind, count;
                GXDLMS.GetActionInfo(objectType, out ind, out count);
                if (index > count)
                {
                    throw new ArgumentException("methodIndex");
                }
                UInt16 sn = Convert.ToUInt16(name);
                index = (ind + (index - 1) * 0x8);
                sn += (UInt16)index;
                // Add name.
                attributeDescriptor.SetUInt16(sn);
                // Add selector.
                if (type != DataType.None)
                {
                    attributeDescriptor.SetUInt8(1);
                }
                return GXDLMS.GetSnMessages(new GXDLMSSNParameters(Settings, Command.WriteRequest, 1, (byte)VariableAccessSpecification.VariableName, attributeDescriptor, data));
            }
        }

        /// <summary>
        /// Generates a write message.
        /// </summary>
        /// <param name="item">object to write.</param>
        /// <param name="index">Attribute index where data is write.</param>
        /// <returns>Frames containing the attribute write request.</returns>
        public byte[][] Write(
            GXDLMSObject item,
            int index)
        {
            if (item == null || index < 1)
            {
                throw new GXDLMSException(Properties.Resources.InvalidParameter);
            }
            Object value = (item as IGXDLMSBase).GetValue(Settings, new ValueEventArgs(Settings, item, index, 0, null));
            DataType type = item.GetDataType(index);
            if (type == DataType.None)
            {
                type = GXDLMSConverter.GetDLMSDataType(value);
            }
            //If values is show as string, but send as byte array.
            if (value is string && type == DataType.OctetString)
            {
                DataType tp = item.GetUIDataType(index);
                if (tp == DataType.String)
                {
                    value = ASCIIEncoding.ASCII.GetBytes((string)value);
                }
            }
            int mode = (int)item.GetAccess3(index);
            return Write2(item.Name, value, type, item.ObjectType, index, mode);
        }

        /// <summary>
        /// Generates a write message.
        /// </summary>
        /// <param name="name">Short or Logical Name.</param>
        /// <param name="value">Data to Write.</param>
        /// <param name="type">Data type of write object.</param>
        /// <param name="objectType">COSEM interface class of the target object.</param>
        /// <param name="index">Attribute index where data is write.</param>
        /// <returns>Generated write frames.</returns>
        [Obsolete("Use Write")]
        public byte[][] Write(object name, object value, DataType type, ObjectType objectType, int index)
        {
            return Write2(name, value, type, objectType, index, 0);
        }

        /// <summary>
        /// Builds an attribute write request using the selected object addressing and access mode.
        /// </summary>
        /// <returns>The encoded write request frames to send to the device.</returns>
        /// <param name="name">The logical name string or short name base address of the target object.</param>
        /// <param name="value">The attribute value to encode in the write request.</param>
        /// <param name="type">The DLMS data type to encode, or None to infer it from the value.</param>
        /// <param name="objectType">The target object's COSEM interface class identifier.</param>
        /// <param name="index">The one-based attribute index to write.</param>
        /// <param name="mode">The attribute access protection flags applied to the request.</param>
        private byte[][] Write2(object name, object value, DataType type, ObjectType objectType, int index, int mode)
        {
            Settings.ResetBlockIndex();
            if (type == DataType.None && value != null)
            {
                type = GXDLMSConverter.GetDLMSDataType(value);
                if (type == DataType.None)
                {
                    throw new ArgumentException(Properties.Resources.InvalidParameterUnknownValueType);
                }
            }
            GXByteBuffer attributeDescriptor = new GXByteBuffer();
            GXByteBuffer data = new GXByteBuffer();
            byte[][] reply;
            GXCommon.SetData(Settings, data, type, value);
            if (UseLogicalNameReferencing)
            {
                // Add CI.
                attributeDescriptor.SetUInt16((UInt16)objectType);
                // Add LN.
                attributeDescriptor.Set(GXCommon.LogicalNameToBytes((string)name));
                // Attribute ID.
                attributeDescriptor.SetUInt8((byte)index);
                // Access selection is not used.
                attributeDescriptor.SetUInt8(0);
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.SetRequest, (byte)SetRequestType.Normal, attributeDescriptor, data, 0xff, Command.None);
                p.AccessMode = mode;
                p.blockIndex = Settings.BlockIndex;
                p.blockNumberAck = Settings.BlockNumberAck;
                p.Streaming = false;
                //GBT Window size or streaming is not used with write because there is no information available from the
                //GBT block number and client doesn't know when ACK is expected.
                reply = GXDLMS.GetLnMessages(p);
            }
            else
            {
                // Add name.
                UInt16 sn = Convert.ToUInt16(name);
                sn += (UInt16)((index - 1) * 8);
                attributeDescriptor.SetUInt16(sn);
                //Data cnt.
                attributeDescriptor.SetUInt8(1);
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, Command.WriteRequest, 1,
                        (byte)VariableAccessSpecification.VariableName, attributeDescriptor, data);
                reply = GXDLMS.GetSnMessages(p);
            }
            return reply;
        }

        /// <summary>
        /// Builds an attribute read request, including any selective access descriptor.
        /// </summary>
        /// <param name="name">The logical name string or short name base address of the target object.</param>
        /// <param name="objectType">The target object's COSEM interface class identifier.</param>
        /// <param name="attributeOrdinal">The one-based attribute index to read.</param>
        /// <returns>The encoded read request frames to send to the device.</returns>
        [Obsolete("Use Read")]
        public byte[][] Read(object name, ObjectType objectType, int attributeOrdinal)
        {
            return Read(name, objectType, attributeOrdinal, null, 0);
        }

        /// <summary>
        /// Builds an attribute read request, including any selective access descriptor.
        /// </summary>
        /// <returns>The encoded read request frames to send to the device.</returns>
        /// <param name="name">The logical name string or short name base address of the target object.</param>
        /// <param name="objectType">The target object's COSEM interface class identifier.</param>
        /// <param name="attributeOrdinal">The one-based attribute index to read.</param>
        /// <param name="data">The encoded selective access descriptor, or null to read the entire attribute.</param>
        /// <param name="mode">The attribute access protection flags applied to the request.</param>
        private byte[][] Read(object name, ObjectType objectType, int attributeOrdinal, GXByteBuffer data, int mode)
        {
            if ((attributeOrdinal < 0))
            {
                throw new ArgumentException(Properties.Resources.InvalidParameter);
            }
            Settings.ResetBlockIndex();
            GXByteBuffer attributeDescriptor = new GXByteBuffer();
            byte[][] reply;
            if (UseLogicalNameReferencing)
            {
                // CI
                attributeDescriptor.SetUInt16((UInt16)objectType);
                // Add LN
                attributeDescriptor.Set(GXCommon.LogicalNameToBytes((string)name));
                // Attribute ID.
                attributeDescriptor.SetUInt8((byte)attributeOrdinal);
                if (data == null || data.Size == 0)
                {
                    // Access selection is not used.
                    attributeDescriptor.SetUInt8(0);
                }
                else
                {
                    // Access selection is used.
                    attributeDescriptor.SetUInt8(1);
                }
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.GetRequest, (byte)GetCommandType.Normal, attributeDescriptor, data, 0xff, Command.None);
                p.AccessMode = mode;
                reply = GXDLMS.GetLnMessages(p);
            }
            else
            {
                byte requestType;
                UInt16 sn = Convert.ToUInt16(name);
                sn += (UInt16)((attributeOrdinal - 1) * 8);
                attributeDescriptor.SetUInt16(sn);
                // parameterized-access
                if (data != null && data.Size != 0)
                {
                    requestType = (byte)VariableAccessSpecification.ParameterisedAccess;
                }
                else //variable-name
                {
                    requestType = (byte)VariableAccessSpecification.VariableName;
                }
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, Command.ReadRequest, 1, requestType, attributeDescriptor, data);
                reply = GXDLMS.GetSnMessages(p);
            }
            return reply;
        }

        /// <summary>
        /// Builds an attribute read request, including any selective access descriptor.
        /// </summary>
        /// <param name="item">DLMS object to read.</param>
        /// <param name="attributeOrdinal">The one-based attribute index to read.</param>
        /// <returns>The encoded read request frames to send to the device.</returns>
        public byte[][] Read(GXDLMSObject item, int attributeOrdinal)
        {
            int mode = (int)item.GetAccess3(attributeOrdinal);
            object name = UseLogicalNameReferencing ? (object)item.LogicalName : item.ShortName;
            return Read(name, item.ObjectType, attributeOrdinal, null, mode);
        }

        /// <summary>
        /// Builds an attribute read request, including any selective access descriptor.
        /// </summary>
        /// <param name="item">Object to read.</param>
        /// <param name="attributeOrdinal">The one-based attribute index to read.</param>
        /// <param name="selector">Nonzero access selector.</param>
        /// <param name="parameters">One complete A-XDR data value.</param>
        /// <returns>The encoded read request frames to send to the device.</returns>
        /// <remarks>This overload requires logical name referencing.</remarks>
        /// <exception cref="NotSupportedException">Short name referencing is enabled.</exception>
        /// <exception cref="ArgumentOutOfRangeException">The selector is zero.</exception>
        /// <exception cref="ArgumentException">The selection parameters are null or empty.</exception>
        public byte[][] Read(GXDLMSObject item, int attributeOrdinal, byte selector, byte[] parameters)
        {
            if (!UseLogicalNameReferencing)
            {
                throw new NotSupportedException(Properties.Resources.ThisSelectiveReadOverloadRequiresLNReferencing);
            }
            if (selector == 0)
            {
                throw new ArgumentOutOfRangeException("selector");
            }
            if (parameters == null || parameters.Length == 0)
            {
                throw new ArgumentException(Properties.Resources.SelectionParametersAreRequired, "parameters");
            }
            GXByteBuffer selection = new GXByteBuffer();
            selection.SetUInt8(selector);
            selection.Set(parameters);
            return Read(item.LogicalName, item.ObjectType, attributeOrdinal, selection, (int)item.GetAccess3(attributeOrdinal));
        }

        /// <summary>
        /// Read list of COSEM objects.
        /// </summary>
        /// <param name="list">List of COSEM object and attribute index to read.</param>
        /// <returns>Read List request as byte array.</returns>
        public byte[][] ReadList(List<KeyValuePair<GXDLMSObject, int>> list)
        {
            if ((NegotiatedConformance & Conformance.MultipleReferences) == 0)
            {
                throw new ArgumentOutOfRangeException(Properties.Resources.MultipleObjectReadUnsupported);
            }
            if (list == null || list.Count == 0)
            {
                throw new ArgumentOutOfRangeException(Properties.Resources.InvalidParameter);
            }
            Settings.ResetBlockIndex();
            List<byte[]> messages = new List<byte[]>();
            GXByteBuffer data = new GXByteBuffer();
            if (this.UseLogicalNameReferencing)
            {
                // Combine independent protection requirements for every target.
                int mode = 0;
                foreach (var it in list)
                {
                    int m = (int)it.Key.GetAccess3(it.Value);
                    mode |= m;
                }
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.GetRequest, (byte)GetCommandType.WithList, data, null, 0xff, Command.None);
                p.AccessMode = mode;
                //Request service primitive shall always fit in a single APDU.
                int protection = Settings.Cipher != null &&
                    (Settings.Cipher.Signing != Signing.None || (mode & (int)AccessMode3.DigitallySignedRequest) != 0)
                    ? GXDLMS.SigningEnvelopeSize(Settings.Cipher) : 0;
                int pos = 0, count = (Settings.MaxPduSize - 12 - protection) / 10;
                if (count < 1)
                {
                    throw new ArgumentOutOfRangeException(nameof(list), Properties.Resources.ProtectedReadDescriptorExceedsPdu);
                }
                if (list.Count < count)
                {
                    count = list.Count;
                }
                //All meters can handle 10 items.
                if (count > 10)
                {
                    count = 10;
                }
                // Add length.
                GXCommon.SetObjectCount(count, data);
                p.AccessMode = 0;
                foreach (KeyValuePair<GXDLMSObject, int> it in list)
                {
                    p.AccessMode |= (int)it.Key.GetAccess3(it.Value);
                    // CI.
                    data.SetUInt16((UInt16)it.Key.ObjectType);
                    String[] items = it.Key.LogicalName.Split('.');
                    if (items.Length != 6)
                    {
                        throw new ArgumentException(Properties.Resources.InvalidLogicalName);
                    }
                    foreach (String it2 in items)
                    {
                        data.SetUInt8(byte.Parse(it2));
                    }
                    // Attribute ID.
                    data.SetUInt8((byte)it.Value);
                    // Attribute selector is not used.
                    data.SetUInt8(0);
                    ++pos;
                    if (pos % count == 0 && list.Count != pos)
                    {
                        messages.AddRange(GXDLMS.GetLnMessages(p));
                        p.AccessMode = 0;
                        p.ResponseSigningQueued = false;
                        data.Clear();
                        if (list.Count - pos < count)
                        {
                            GXCommon.SetObjectCount(list.Count - pos, data);
                        }
                        else
                        {
                            GXCommon.SetObjectCount(count, data);
                        }
                    }
                }
                messages.AddRange(GXDLMS.GetLnMessages(p));
            }
            else
            {
                if (list.Count == 1)
                {
                    return Read(list[0].Key, list[0].Value);
                }
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, Command.ReadRequest, list.Count, 0xFF, data, null);
                foreach (KeyValuePair<GXDLMSObject, int> it in list)
                {
                    // Add variable type.
                    data.SetUInt8(VariableAccessSpecification.VariableName);
                    int sn = it.Key.ShortName;
                    sn += (it.Value - 1) * 8;
                    data.SetUInt16((UInt16)sn);
                    if (data.Size >= Settings.MaxPduSize)
                    {
                        messages.AddRange(GXDLMS.GetSnMessages(p));
                        data.Clear();
                    }
                }
                messages.AddRange(GXDLMS.GetSnMessages(p));
            }
            return messages.ToArray();
        }

        /// <summary>
        /// Write list of COSEM objects.
        /// </summary>
        /// <param name="list">List of COSEM object and attribute index to read.</param>
        /// <returns>Write List request as byte array.</returns>
        public byte[][] WriteList(List<KeyValuePair<GXDLMSObject, int>> list)
        {
            if ((NegotiatedConformance & Conformance.MultipleReferences) == 0)
            {
                throw new ArgumentOutOfRangeException(Properties.Resources.MultipleObjectWriteUnsupported);
            }
            if (list == null || list.Count == 0)
            {
                throw new ArgumentOutOfRangeException(Properties.Resources.InvalidParameter);
            }
            // Combine independent protection requirements for every target.
            int mode = 0;
            foreach (var it in list)
            {
                int m = (int)it.Key.GetAccess3(it.Value);
                mode |= m;
            }

            Settings.ResetBlockIndex();
            List<byte[]> messages = new List<byte[]>();
            GXByteBuffer data = new GXByteBuffer();
            if (UseLogicalNameReferencing)
            {
                GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.SetRequest, (byte)SetCommandType.WithList, null, data, 0xff, Command.None);
                p.AccessMode = mode;
                // Add length.
                GXCommon.SetObjectCount(list.Count, data);
                foreach (KeyValuePair<GXDLMSObject, int> it in list)
                {
                    // CI.
                    data.SetUInt16((UInt16)it.Key.ObjectType);
                    data.Set(GXCommon.LogicalNameToBytes(it.Key.LogicalName));
                    // Attribute ID.
                    data.SetUInt8((byte)it.Value);
                    // Attribute selector is not used.
                    data.SetUInt8(0);
                }
                // Add length.
                GXCommon.SetObjectCount(list.Count, data);
                foreach (KeyValuePair<GXDLMSObject, int> it in list)
                {
                    Object value = (it.Key as IGXDLMSBase).GetValue(Settings, new ValueEventArgs(Settings, it.Key, it.Value, 0, null));
                    DataType type = it.Key.GetDataType(it.Value);
                    if (type == DataType.None)
                    {
                        type = GXDLMSConverter.GetDLMSDataType(value);
                    }
                    //If values is show as string, but send as byte array.
                    if (value is string && type == DataType.OctetString)
                    {
                        DataType tp = it.Key.GetUIDataType(it.Value);
                        if (tp == DataType.String)
                        {
                            value = ASCIIEncoding.ASCII.GetBytes((string)value);
                        }
                    }
                    GXCommon.SetData(Settings, data, type, value);
                }
                messages.AddRange(GXDLMS.GetLnMessages(p));
            }
            else
            {
                GXDLMSSNParameters p = new GXDLMSSNParameters(Settings, Command.WriteRequest, list.Count, 0xFF, null, data);
                foreach (KeyValuePair<GXDLMSObject, int> it in list)
                {
                    // Add variable type.
                    data.SetUInt8(VariableAccessSpecification.VariableName);
                    int sn = it.Key.ShortName;
                    sn += (it.Value - 1) * 8;
                    data.SetUInt16((UInt16)sn);
                }
                // Add length.
                GXCommon.SetObjectCount(list.Count, data);
                p.count = list.Count;
                foreach (KeyValuePair<GXDLMSObject, int> it in list)
                {
                    Object value = (it.Key as IGXDLMSBase).GetValue(Settings, new ValueEventArgs(Settings, it.Key, it.Value, 0, null));
                    DataType type = it.Key.GetDataType(it.Value);
                    if (type == DataType.None)
                    {
                        type = GXDLMSConverter.GetDLMSDataType(value);
                    }
                    //If values is show as string, but send as byte array.
                    if (value is string && type == DataType.OctetString)
                    {
                        DataType tp = it.Key.GetUIDataType(it.Value);
                        if (tp == DataType.String)
                        {
                            value = ASCIIEncoding.ASCII.GetBytes((string)value);
                        }
                    }
                    GXCommon.SetData(Settings, data, type, value);
                }
                messages.AddRange(GXDLMS.GetSnMessages(p));
            }
            return messages.ToArray();
        }

        /// <summary>
        /// Generates the keep alive message.
        /// </summary>
        /// <remarks>
        /// Keepalive message is needed to keep the connection up. Connection is closed if keepalive is not sent in meter's inactivity timeout period.
        /// </remarks>
        /// <returns>Returns Keep alive message, as byte array.</returns>
        public byte[] GetKeepAlive()
        {
            Settings.ResetBlockIndex();
            if (UseLogicalNameReferencing)
            {
                GXDLMSAssociationLogicalName ln = new GXDLMSAssociationLogicalName();
                return Read(ln, 1)[0];
            }
            GXDLMSAssociationShortName sn = new GXDLMSAssociationShortName();
            return Read(sn, 1)[0];
        }

        /// <summary>
        /// Read rows by entry.
        /// </summary>
        /// <remarks>
        /// Check Conformance because all meters do not support this.
        /// </remarks>
        /// <param name="pg">Profile generic object to read.</param>
        /// <param name="index">One based start index.</param>
        /// <param name="count">Rows count to read.</param>
        /// <returns>Read message as byte array.</returns>
        public byte[][] ReadRowsByEntry(GXDLMSProfileGeneric pg, UInt32 index, UInt32 count)
        {
            return ReadRowsByEntry(pg, index, count, null);
        }

        /// <summary>
        /// Read rows by entry.
        /// </summary>
        /// <remarks>
        /// Check Conformance because all meters do not support this.
        /// </remarks>
        /// <param name="pg">Profile generic object to read.</param>
        /// <param name="index">One based start index.</param>
        /// <param name="count">Rows count to read.</param>
        /// <param name="columns">Columns to read.</param>
        /// <returns>Read message as byte array.</returns>
        public byte[][] ReadRowsByEntry(GXDLMSProfileGeneric pg, UInt32 index, UInt32 count,
                                        List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> columns)
        {
            int columnIndex = 1;
            int columnEnd = 0;
            int pos = 0;
            // If columns are given find indexes.
            if (columns != null && columns.Count != 0)
            {
                if (pg.CaptureObjects == null || pg.CaptureObjects.Count == 0)
                {
                    throw new Exception(Properties.Resources.ReadCaptureObjectsFirst);
                }
                columnIndex = pg.CaptureObjects.Count;
                columnEnd = 1;
                foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> c in columns)
                {
                    pos = 0;
                    bool found = false;
                    foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in pg.CaptureObjects)
                    {
                        ++pos;
                        if (it.Key.ObjectType == c.Key.ObjectType
                                && it.Key.LogicalName.CompareTo(c.Key.LogicalName) == 0
                                && it.Value.AttributeIndex == c.Value.AttributeIndex
                                && it.Value.DataIndex == c.Value.DataIndex)
                        {
                            found = true;
                            if (pos < columnIndex)
                            {
                                columnIndex = pos;
                            }
                            columnEnd = pos;
                            break;
                        }
                    }
                    if (!found)
                    {
                        throw new Exception(string.Format(System.Globalization.CultureInfo.CurrentCulture, Properties.Resources.InvalidColumn, c.Key.LogicalName));
                    }
                }
            }
            return ReadRowsByEntry(pg, index, count, columnIndex, columnEnd);
        }

        /// <summary>
        /// Read rows by entry.
        /// </summary>
        /// <remarks>
        /// Check Conformance because all meters do not support this.
        /// </remarks>
        /// <param name="pg">Profile generic object to read.</param>
        /// <param name="index">One based start index.</param>
        /// <param name="count">Rows count to read.</param>
        /// <param name="columnStart">One based column start index.</param>
        /// <param name="columnEnd">Column end index.</param>
        /// <returns>Read message as byte array.</returns>
        public byte[][] ReadRowsByEntry(GXDLMSProfileGeneric pg, UInt32 index, UInt32 count, int columnStart, int columnEnd)
        {
            if (index < 0)
            {
                throw new ArgumentOutOfRangeException("index");
            }
            if (count < 0)
            {
                throw new ArgumentOutOfRangeException("count");
            }
            if (columnStart < 1)
            {
                throw new ArgumentOutOfRangeException("columnStart");
            }
            if (columnEnd < 0)
            {
                throw new ArgumentOutOfRangeException("columnEnd");
            }
            if (pg.CaptureObjects.Count == 0)
            {
                throw new Exception(Properties.Resources.CaptureObjectsNotRead);
            }
            pg.Buffer.Clear();
            Settings.ResetBlockIndex();
            GXByteBuffer buff = new GXByteBuffer(19);
            // Add AccessSelector value
            buff.SetUInt8(0x02);
            // Add enum tag.
            buff.SetUInt8((byte)DataType.Structure);
            // Add item count
            buff.SetUInt8(0x04);
            // Add start index
            GXCommon.SetData(Settings, buff, DataType.UInt32, index);
            // Add Count
            if (count == 0)
            {
                GXCommon.SetData(Settings, buff, DataType.UInt32, count);
            }
            else
            {
                GXCommon.SetData(Settings, buff, DataType.UInt32, index + count - 1);
            }
            // Select columns to read.
            GXCommon.SetData(Settings, buff, DataType.UInt16, columnStart);
            GXCommon.SetData(Settings, buff, DataType.UInt16, columnEnd);
            int mode = (int)pg.GetAccess3(2);
            return Read(pg.Name, ObjectType.ProfileGeneric, 2, buff, mode);
        }

        /// <summary>
        /// Read rows by range.
        /// </summary>
        /// <remarks>
        /// Use this method to read Profile Generic table between dates.
        /// Check Conformance because all meters do not support this.
        /// Some meters return error if there are no data betweens start and end time.
        /// </remarks>
        /// <param name="pg">Profile generic object to read.</param>
        /// <param name="start">Start time.</param>
        /// <param name="end">End time.</param>
        /// <returns>Read message as byte array.</returns>
        public byte[][] ReadRowsByRange(GXDLMSProfileGeneric pg, DateTime start, DateTime end)
        {
            return ReadRowsByRange(pg, start, end, null);
        }

        /// <summary>
        /// Read rows by range.
        /// </summary>
        /// <remarks>
        /// Use this method to read Profile Generic table between dates.
        /// Check Conformance because all meters do not support this.
        /// Some meters return error if there are no data betweens start and end time.
        /// </remarks>
        /// <param name="pg">Profile generic object to read.</param>
        /// <param name="start">Start time.</param>
        /// <param name="end">End time.</param>
        /// <returns>Read message as byte array.</returns>
        public byte[][] ReadRowsByRange(GXDLMSProfileGeneric pg, GXDateTime start, GXDateTime end)
        {
            return ReadRowsByRange(pg, start, end, null);
        }

        /// <summary>
        /// Read rows by range.
        /// </summary>
        /// <remarks>
        /// Use this method to read Profile Generic table between dates.
        /// Check Conformance because all meters do not support this.
        /// Some meters return error if there are no data betweens start and end time.
        /// </remarks>
        /// <param name="pg">Profile generic object to read.</param>
        /// <param name="start">Start time.</param>
        /// <param name="end">End time.</param>
        /// <param name="columns">Columns to read.</param>
        /// <returns>Read message as byte array.</returns>
        public byte[][] ReadRowsByRange(GXDLMSProfileGeneric pg, DateTime start, DateTime end,
                                        List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> columns)
        {
            return ReadRowsByRange(pg, new GXDateTime(start), new GXDateTime(end), columns);
        }

        /// <summary>
        /// Read rows by range.
        /// </summary>
        /// <remarks>
        /// Use this method to read Profile Generic table between dates.
        /// Check Conformance because all meters do not support this.
        /// Some meters return error if there are no data betweens start and end time.
        /// </remarks>
        /// <param name="pg">Profile generic object to read.</param>
        /// <param name="start">Start time.</param>
        /// <param name="end">End time.</param>
        /// <param name="columns">Columns to read.</param>
        /// <returns>Read message as byte array.</returns>
        public byte[][] ReadRowsByRange(GXDLMSProfileGeneric pg, GXDateTime start, GXDateTime end,
                                        List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> columns)
        {

            if (pg.CaptureObjects.Count == 0)
            {
                throw new Exception(Properties.Resources.CaptureObjectsNotRead);
            }
            pg.Buffer.Clear();
            Settings.ResetBlockIndex();
            GXDLMSObject sort = pg.SortObject;
            if (sort == null)
            {
                sort = pg.CaptureObjects[0].Key;
            }
            string ln = "0.0.1.0.0.255";
            ObjectType type = ObjectType.Clock;
            ClockType clockType = ClockType.Clock;
            //If Unix time is used.
            if (sort is GXDLMSData && sort.LogicalName == "0.0.1.1.0.255")
            {
                clockType = ClockType.Unix;
                ln = "0.0.1.1.0.255";
                type = ObjectType.Data;
            }
            //If high resolution time is used.
            else if (sort is GXDLMSData && sort.LogicalName == "0.0.1.2.0.255")
            {
                clockType = ClockType.HighResolution;
                ln = "0.0.1.2.0.255";
                type = ObjectType.Data;
            }
            GXByteBuffer buff = new GXByteBuffer(51);
            // Add AccessSelector value.
            buff.SetUInt8(0x01);
            // Add enum tag.
            buff.SetUInt8((byte)DataType.Structure);
            // Add item count
            buff.SetUInt8(0x04);
            // Add enum tag.
            buff.SetUInt8((byte)DataType.Structure);
            // Add item count
            buff.SetUInt8(0x04);
            // CI
            GXCommon.SetData(Settings, buff, DataType.UInt16,
                             type);
            // LN
            GXCommon.SetData(Settings, buff, DataType.OctetString, GXCommon.LogicalNameToBytes(ln));
            // Add attribute index.
            GXCommon.SetData(Settings, buff, DataType.Int8, 2);
            // Add data index.
            GXCommon.SetData(Settings, buff, DataType.UInt16, 0);
            if (clockType == ClockType.Clock)
            {
                // Add start time.
                GXCommon.SetData(Settings, buff, DataType.OctetString, start);
                // Add end time.
                GXCommon.SetData(Settings, buff, DataType.OctetString, end);
            }
            else if (clockType == ClockType.Unix)
            {
                // Add start time.
                GXCommon.SetData(Settings, buff, DataType.UInt32, GXDateTime.ToUnixTime(start));
                // Add end time.
                GXCommon.SetData(Settings, buff, DataType.UInt32, GXDateTime.ToUnixTime(end));
            }
            else if (clockType == ClockType.HighResolution)
            {
                // Add start time.
                GXCommon.SetData(Settings, buff, DataType.UInt64, GXDateTime.ToHighResolutionTime(start));
                // Add end time.
                GXCommon.SetData(Settings, buff, DataType.UInt64, GXDateTime.ToHighResolutionTime(end));
            }

            // Add array of read columns.
            buff.SetUInt8(DataType.Array);
            if (columns == null)
            {
                // Add item count
                buff.SetUInt8(0x00);
            }
            else
            {
                GXCommon.SetObjectCount(columns.Count, buff);
                foreach (GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject> it in columns)
                {
                    buff.SetUInt8(DataType.Structure);
                    // Add items count.
                    buff.SetUInt8(4);
                    // CI
                    GXCommon.SetData(Settings, buff, DataType.UInt16, it.Key.ObjectType);
                    // LN
                    GXCommon.SetData(Settings, buff, DataType.OctetString, GXCommon.LogicalNameToBytes(it.Key.LogicalName));
                    // Add attribute index.
                    GXCommon.SetData(Settings, buff, DataType.Int8, it.Value.AttributeIndex);
                    // Add data index.
                    GXCommon.SetData(Settings, buff, DataType.UInt16, it.Value.DataIndex);
                }
            }
            int mode = (int)pg.GetAccess3(2);
            return Read(pg.Name, ObjectType.ProfileGeneric, 2, buff, mode);
        }

        /// <summary>
        /// Create given type of COSEM object.
        /// </summary>
        /// <param name="type">Object type.</param>
        /// <returns>COSEM object.</returns>
        public static GXDLMSObject CreateObject(ObjectType type)
        {
            return GXDLMS.CreateObject(null, (int)type, 0xFF, _availableObjectTypes);
        }

        /// <summary>
        /// Create given type of COSEM object.
        /// </summary>
        /// <param name="type">Object type.</param>
        /// <param name="version">Object version number.</param>
        /// <returns>COSEM object.</returns>
        public static GXDLMSObject CreateObject(ObjectType type, byte version)
        {
            return GXDLMS.CreateObject(null, (int)type, version, _availableObjectTypes);
        }

        /// <summary>
        /// Acknowledge a complete confirmed data notification (Push Setup v2).
        /// </summary>
        /// <param name="notify">Received data notification.</param>
        /// <returns>Confirmation frames for the configured transport.</returns>
        /// <exception cref="ArgumentNullException">The notification is null.</exception>
        /// <exception cref="ArgumentException">The reply is not a complete confirmed logical name notification.</exception>
        /// <exception cref="InvalidOperationException">The notification requires protection but the session has none.</exception>
        public byte[][] DataNotificationConfirm(GXReplyData notify)
        {
            if (notify == null)
            {
                throw new ArgumentNullException(nameof(notify));
            }
            if (!UseLogicalNameReferencing || !notify.IsComplete || notify.MoreData != RequestTypes.None ||
                notify.Error != 0 || notify.Command != Command.DataNotification || (notify.InvokeId & 0x40000000) == 0)
            {
                throw new ArgumentException(Properties.Resources.ExpectedACompleteConfirmedDataNotification, nameof(notify));
            }
            if (notify.CipheredCommand != Command.None && !Settings.IsCiphered(false))
            {
                throw new InvalidOperationException(Properties.Resources.ProtectedNotificationRequiresAProtectedConfirmation);
            }
            // Echo the service class and 24-bit invoke ID, with normal priority and no date-time.
            GXDLMSLNParameters p = new(Settings, notify.InvokeId & 0x40FFFFFF,
                Command.DataNotificationConfirm, 0, null, null, 0xFF, Command.None);
            return GXDLMS.GetLnMessages(p);
        }

        /// <summary>
        /// Generates an acknowledgment message, with which the server is informed to
        /// send next packets.
        /// </summary>
        /// <param name="type">Frame type</param>
        /// <returns>Acknowledgment message as byte array.</returns>
        [Obsolete()]
        public byte[] ReceiverReady(RequestTypes type)
        {
            return GXDLMS.ReceiverReady(Settings, type);
        }

        /// <summary>
        /// Generates an acknowledgment message, with which the server is informed to
        /// send next packets.
        /// </summary>
        /// <param name="reply">Reply data.</param>
        /// <returns>Acknowledgment message as byte array.</returns>
        public byte[] ReceiverReady(GXReplyData reply)
        {
            return GXDLMS.ReceiverReady(Settings, reply);
        }

        ///<summary>Removes the frame from the packet, and returns DLMS PDU.</summary>
        ///<param name="reply">The received data from the device.</param>
        ///<param name="data">Information from the received data.</param>
        ///<returns>Is frame complete.</returns>
        [Obsolete("Use GetData with notify parameter instead.")]
        public bool GetData(byte[] reply, GXReplyData data)
        {
            return GetData(new GXByteBuffer(reply), data);
        }

        ///<summary>Removes the frame from the packet, and returns DLMS PDU.</summary>
        ///<param name="reply">The received data from the device.</param>
        ///<param name="data">Information from the received data.</param>
        ///<returns>Is frame complete.</returns>
        /// <param name="notify">Receives an unsolicited notification, when present.</param>
        public bool GetData(byte[] reply, GXReplyData data, GXReplyData notify)
        {
            return GetData(new GXByteBuffer(reply), data, notify);
        }

        ///<summary>
        ///Removes the HDLC frame from the packet, and returns COSEM data only.
        ///</summary>
        ///<param name="reply">
        ///The received data from the device.
        ///</param>
        ///<param name="data">
        ///The exported reply information.
        ///</param>
        ///<returns>
        /// Is frame complete.
        ///</returns>
        public virtual bool GetData(GXByteBuffer reply, GXReplyData data)
        {
            return GetData(reply, data, null);
        }

        ///<summary>
        ///Removes the HDLC frame from the packet, and returns COSEM data only.
        ///</summary>
        ///<param name="reply">The received data from the device.</param>
        ///<param name="data">The exported reply information.</param>
        ///<param name="notify">Optional notify data.</param>
        ///<returns>Is frame complete.</returns>
        public virtual bool GetData(GXByteBuffer reply, GXReplyData data, GXReplyData notify)
        {
            data.Xml = null;
            bool ret;
            try
            {
                ret = GXDLMS.GetData(Settings, reply, data, notify);
            }
            catch
            {
                if (translator == null || throwExceptions)
                {
                    throw;
                }
                ret = true;
            }
            if (ret && translator != null && data.MoreData == RequestTypes.None)
            {
                if (data.Xml == null)
                {
                    data.Xml = new GXDLMSTranslatorStructure(translator.OutputType, translator.OmitXmlNameSpace, translator.Hex, translator.ShowStringAsHex, translator.Comments, translator.tags);
                }
                int pos = data.Data.Position;
                try
                {
                    GXByteBuffer data2 = data.Data;
                    if (data.Command == Command.GetResponse)
                    {
                        GXByteBuffer tmp = new GXByteBuffer((UInt16)(4 + data.Data.Size));
                        tmp.SetUInt8(data.Command);
                        tmp.SetUInt8(GetCommandType.Normal);
                        tmp.SetUInt8((byte)data.InvokeId);
                        tmp.SetUInt8(0);
                        tmp.Set(data.Data);
                        data.Data = tmp;
                    }
                    else if (data.Command == Command.MethodResponse)
                    {
                        GXByteBuffer tmp = new GXByteBuffer((UInt16)(6 + data.Data.Size));
                        tmp.SetUInt8(data.Command);
                        tmp.SetUInt8(GetCommandType.Normal);
                        tmp.SetUInt8((byte)data.InvokeId);
                        tmp.SetUInt8(0);
                        tmp.SetUInt8(1);
                        tmp.SetUInt8(0);
                        tmp.Set(data.Data);
                        data.Data = tmp;
                    }
                    else if (data.Command == Command.ReadResponse)
                    {
                        GXByteBuffer tmp = new GXByteBuffer((UInt16)(3 + data.Data.Size));
                        tmp.SetUInt8(data.Command);
                        tmp.SetUInt8(VariableAccessSpecification.VariableName);
                        tmp.SetUInt8((byte)data.InvokeId);
                        tmp.SetUInt8(0);
                        tmp.Set(data.Data);
                        data.Data = tmp;
                    }
                    data.Data.Position = 0;
                    if (data.Command == Command.Snrm || data.Command == Command.Ua)
                    {
                        data.Xml.AppendStartTag(data.Command);
                        if (data.Data.Size != 0)
                        {
                            translator.PduToXml(data.Xml, data.Data, translator.OmitXmlDeclaration, translator.OmitXmlNameSpace, true, null);
                        }
                        data.Xml.AppendEndTag(data.Command);
                    }
                    else
                    {
                        if (data.Data.Size != 0)
                        {
                            translator.PduToXml(data.Xml, data.Data, translator.OmitXmlDeclaration, translator.OmitXmlNameSpace, true, null);
                        }
                        data.Data = data2;
                    }
                }
                finally
                {
                    data.Data.Position = pos;
                }
            }
            return ret;
        }

        /// <summary>
        /// Get value from DLMS byte stream.
        /// </summary>
        /// <param name="data">Received data.</param>
        /// <returns>Parsed value.</returns>
        public static object GetValue(GXByteBuffer data)
        {
            return GetValue(data, DataType.None, false);
        }


        /// <summary>
        /// Get value from DLMS byte stream.
        /// </summary>
        /// <param name="data">Received data.</param>
        /// <param name="useUtc">Standard says that Time zone is from normal time to UTC in minutes.
        /// If meter is configured to use UTC time (UTC to normal time) set this to true.</param>
        /// <returns>Parsed value.</returns>
        public static object GetValue(GXByteBuffer data, bool useUtc)
        {
            return GetValue(data, DataType.None, useUtc);
        }

        /// <summary>
        /// Get value from DLMS byte stream.
        /// </summary>
        /// <param name="data">Received data.</param>
        /// <param name="type">Conversion type is used if returned data is byte array.</param>
        /// <returns>Parsed value.</returns>
        public static object GetValue(GXByteBuffer data, DataType type)
        {
            return GetValue(data, type, false);
        }

        /// <summary>
        /// Get value from DLMS byte stream.
        /// </summary>
        /// <param name="data">Received data.</param>
        /// <param name="type">Conversion type is used if returned data is byte array.</param>
        /// <param name="useUtc">Standard says that Time zone is from normal time to UTC in minutes.
        /// If meter is configured to use UTC time (UTC to normal time) set this to true.</param>
        /// <returns>Parsed value.</returns>
        public static object GetValue(GXByteBuffer data, DataType type, bool useUtc)
        {
            GXDataInfo info = new GXDataInfo();
            object value = GXCommon.GetData(null, data, info);
            if (value is byte[] && type != DataType.None)
            {
                value = GXDLMSClient.ChangeType((byte[])value, type, useUtc);
            }
            return value;
        }

        /// <summary>
        /// Convert physical address and logical address to server address.
        /// </summary>
        /// <param name="logicalAddress">Server logical address.</param>
        /// <param name="physicalAddress">Server physical address.</param>
        /// <returns>Server address.</returns>
        public static int GetServerAddress(int logicalAddress, int physicalAddress)
        {
            return GetServerAddress(logicalAddress, physicalAddress, 0);
        }

        /// <summary>
        /// Convert physical address and logical address to server address.
        /// </summary>
        /// <param name="logicalAddress">Server logical address.</param>
        /// <param name="physicalAddress">Server physical address.</param>
        /// <param name="addressSize">Address size in bytes.</param>
        /// <returns>Server address.</returns>
        public static int GetServerAddress(int logicalAddress, int physicalAddress, int addressSize)
        {
            int value;
            if (addressSize < 4 && physicalAddress < 0x80 && logicalAddress < 0x80)
            {
                value = logicalAddress << 7 | physicalAddress;
            }
            else if (physicalAddress < 0x4000 && logicalAddress < 0x4000)
            {
                value = logicalAddress << 14 | physicalAddress;
            }
            else
            {
                throw new ArgumentException(Properties.Resources.InvalidLogicalOrPhysicalAddress);
            }
            return value;
        }

        /// <summary>
        /// Converts meter serial number to server address.
        /// Default formula is used.
        /// </summary>
        /// <remarks>
        /// All meters do not use standard formula or support serial number addressing at all.
        /// </remarks>
        /// <param name="serialNumber">Meter serial number.</param>
        /// <returns>Server address.</returns>
        [Obsolete("Use GetServerAddressFromSerialNumber instead")]
        public static int GetServerAddress(int serialNumber)
        {
            return GetServerAddress(serialNumber, null);
        }

        /// <summary>
        /// Converts meter serial number to server address.
        /// </summary>
        /// <param name="serialNumber">Meter serial number.</param>
        /// <param name="formula">Formula used to convert serial number to server address.</param>
        /// <returns>Server address.</returns>
        /// <remarks>
        /// All meters do not use standard formula or support serial number addressing at all.
        /// </remarks>
        [Obsolete("Use GetServerAddressFromSerialNumber instead")]
        public static int GetServerAddress(int serialNumber, string formula)
        {
            //If formula is not given use default formula.
            //This formula is defined in DLMS specification.
            if (String.IsNullOrEmpty(formula))
            {
                formula = "SN % 10000 + 1000";
            }
            return 0x4000 | (int)SerialnumberCounter.Count(serialNumber, formula);
        }

        /// <summary>
        /// Converts meter serial number to server address.
        /// Default formula is used.
        /// </summary>
        /// <remarks>
        /// All meters do not use standard formula or support serial number addressing at all.
        /// </remarks>
        /// <param name="serialNumber">Meter serial number.</param>
        /// <param name="logicalAddress">Used logical address.</param>
        /// <returns>Server address.</returns>
        public static int GetServerAddressFromSerialNumber(long serialNumber, int logicalAddress)
        {
            return GetServerAddressFromSerialNumber(serialNumber, logicalAddress, null);
        }

        /// <summary>
        /// Converts meter serial number to server address.
        /// </summary>
        /// <param name="serialNumber">Meter serial number.</param>
        /// <param name="logicalAddress">Server logical address.</param>
        /// <param name="formula">Formula used to convert serial number to server address.</param>
        /// <returns>Server address.</returns>
        /// <remarks>
        /// All meters do not use standard formula or support serial number addressing at all.
        /// </remarks>
        public static int GetServerAddressFromSerialNumber(long serialNumber, int logicalAddress, string formula)
        {
            //If formula is not given use default formula.
            //This formula is defined in DLMS specification.
            if (String.IsNullOrEmpty(formula))
            {
                formula = "SN % 10000 + 1000";
            }
            if (logicalAddress == 0)
            {
                return (int)SerialnumberCounter.Count(serialNumber, formula);
            }
            return logicalAddress << 14 | (int)SerialnumberCounter.Count(serialNumber, formula);
        }

        /// <summary>
        /// Encrypt Landis+Gyr High level password.
        /// </summary>
        /// <param name="password">User password.</param>
        /// <param name="seed">Seed received from the meter.</param>
        /// <returns>Authentication response derived from the password and seed.</returns>
        public static byte[] EncryptLandisGyrHighLevelAuthentication(byte[] password, byte[] seed)
        {
            byte[] crypted = new byte[seed.Length];
            seed.CopyTo(crypted, 0);
            for (int pos = 0; pos != password.Length; ++pos)
            {
                if (password[pos] != 0x30)
                {
                    crypted[pos] += (byte)(password[pos] - 0x30);
                    //Convert to upper case letter.
                    if (crypted[pos] > '9' && crypted[pos] < 'A')
                    {
                        crypted[pos] += 7;
                    }
                    if (crypted[pos] > 'F')
                    {
                        crypted[pos] = (byte)('0' + crypted[pos] - 'G');
                    }
                }
            }
            return crypted;
        }

        /// <summary>
        /// Generates a access service message.
        /// </summary>
        /// <param name="time">Send time. Set to DateTime.MinValue is not used.</param>
        /// <param name="list">List of access operations to encode.</param>
        /// <returns>Access request as byte array.</returns>
        /// <seealso cref="ParseAccessResponse"/>
        public byte[][] AccessRequest(DateTime time, List<GXDLMSAccessItem> list)
        {
            int mode = 0;
            GXByteBuffer bb = new GXByteBuffer();
            GXCommon.SetObjectCount(list.Count, bb);
            foreach (GXDLMSAccessItem it in list)
            {
                bb.SetUInt8(it.Command);
                //Object type.
                bb.SetUInt16((ushort)it.Target.ObjectType);
                //LN
                bb.Set(GXCommon.LogicalNameToBytes(it.Target.LogicalName));
                // Attribute ID.
                bb.SetUInt8(it.Index);
                int m = it.Command == AccessServiceCommandType.Action
                    ? (int)it.Target.GetMethodAccess3(it.Index) : (int)it.Target.GetAccess3(it.Index);
                mode |= m;
            }
            //Data
            GXCommon.SetObjectCount(list.Count, bb);
            DateTime dt = DateTime.Now;
            foreach (GXDLMSAccessItem it in list)
            {
                if (it.Command == AccessServiceCommandType.Get)
                {
                    it.Target.SetLastReadTime(it.Index, dt);
                    bb.SetUInt8(0);
                }
                else if (it.Command == AccessServiceCommandType.Set)
                {
                    object value = (it.Target as IGXDLMSBase).GetValue(Settings, new ValueEventArgs(it.Target, it.Index, 0, null));
                    DataType type = it.Target.GetDataType(it.Index);
                    if (type == DataType.None)
                    {
                        type = GXDLMSConverter.GetDLMSDataType(value);
                    }
                    GXCommon.SetData(Settings, bb, type, value);
                }
                else
                {
                    throw new ArgumentOutOfRangeException(Properties.Resources.InvalidCommand);
                }
            }
            GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, Command.AccessRequest, 0xFF, null, bb, 0xff, Command.None);
            p.AccessMode = mode;
            p.time = new GXDateTime(time);
            return GXDLMS.GetLnMessages(p);
        }

        /// <summary>
        /// Get initial Conformance
        /// </summary>
        /// <param name="useLogicalNameReferencing">Is logical name referencing used.</param>
        /// <returns>Initial Conformance.</returns>
        public static Conformance GetInitialConformance(bool useLogicalNameReferencing)
        {
            if (useLogicalNameReferencing)
            {
                return Conformance.GeneralBlockTransfer |
                    Conformance.BlockTransferWithAction |
                           Conformance.BlockTransferWithSetOrWrite |
                           Conformance.BlockTransferWithGetOrRead |
                           Conformance.Set | Conformance.SelectiveAccess |
                           Conformance.Action | Conformance.MultipleReferences |
                           Conformance.Get | Conformance.Access |
                           Conformance.GeneralProtection |
                           Conformance.DeltaValueEncoding;
            }
            return Conformance.InformationReport |
                        Conformance.Read | Conformance.UnconfirmedWrite |
                        Conformance.Write | Conformance.ParameterizedAccess |
                        Conformance.MultipleReferences;
        }

        /// <summary>
        /// Parse received Information reports and Event notifications.
        /// </summary>
        /// <param name="reply">Reply.</param>
        /// <returns>Data notification data.</returns>
        /// <param name="list">Collection of reported objects and attribute indexes.</param>
        public object ParseReport(GXReplyData reply, List<KeyValuePair<GXDLMSObject, int>> list)
        {
            if (reply.Command == Command.EventNotification)
            {
                GXDLMSLNCommandHandler.HandleEventNotification(Settings, reply, list);
                return null;
            }
            else if (reply.Command == Command.InformationReport)
            {
                GXDLMSSNCommandHandler.HandleInformationReport(Settings, reply, list);
                return null;
            }
            else if (reply.Command == Command.DataNotification)
            {
                return reply.Value;
            }
            else
            {
                throw new ArgumentException(string.Format(System.Globalization.CultureInfo.CurrentCulture, Properties.Resources.InvalidCommandValue, reply.Command));
            }
        }

        /// <summary>
        /// Generates a invalid HDLC frame.
        /// </summary>
        /// <param name="command">HDLC command.</param>
        /// <param name="data">data</param>
        /// <returns>HDLC frame request, as byte array.</returns>
        /// <remarks>
        /// This method can be used for sending custom HDLC frames example in testing.
        /// </remarks>
        public byte[] CustomHdlcFrameRequest(byte command, GXByteBuffer data)
        {
            if (!GXDLMS.UseHdlc(Settings.InterfaceType))
            {
                throw new Exception(Properties.Resources.CustomFrameRequiresHdlc);
            }
            return GXDLMS.GetHdlcFrame(Settings, command, data, true);
        }

        /// <summary>
        /// Generates a custom HDLC frame.
        /// </summary>
        /// <param name="command">HDLC command.</param>
        /// <param name="data">data</param>
        /// <returns>HDLC frame request, as byte array.</returns>
        /// <remarks>
        /// This method can be used for sending custom HDLC frames example in testing.
        /// </remarks>
        public byte[][] CustomFrameRequest(Command command, GXByteBuffer data)
        {
            if (GXDLMS.UseHdlc(Settings.InterfaceType) ||
                Settings.InterfaceType == InterfaceType.WRAPPER)
            {
                byte[][] reply;
                if (command == Command.None)
                {
                    List<byte[]> messages = new List<byte[]>();
                    if (Settings.InterfaceType == Enums.InterfaceType.WRAPPER)
                    {
                        messages.Add(GXDLMS.GetWrapperFrame(Settings, command, data));
                    }
                    else if (GXDLMS.UseHdlc(Settings.InterfaceType))
                    {
                        messages.Add(GXDLMS.GetHdlcFrame(Settings, (byte)command, data));
                    }
                    reply = messages.ToArray();
                }
                else if (UseLogicalNameReferencing)
                {
                    GXDLMSLNParameters p = new GXDLMSLNParameters(Settings, 0, command, 0, data, null, 0xff, Command.None);
                    reply = GXDLMS.GetLnMessages(p);
                }
                else
                {
                    reply = GXDLMS.GetSnMessages(new GXDLMSSNParameters(Settings, command, 0, 0, null, data));
                }
                return reply;
            }
            throw new Exception(Properties.Resources.CustomFrameRequiresHdlcOrWrapper);
        }

        /// <summary>
        /// Get size of the frame.
        /// </summary>
        /// <remarks>
        /// When WRAPPER is used this method can be used to check how many bytes we need to read.
        /// </remarks>
        /// <param name="data">Received data.</param>
        /// <returns>Size of received bytes on the frame.</returns>
        public int GetFrameSize(GXByteBuffer data)
        {
            int ret;
            switch (InterfaceType)
            {
                case InterfaceType.HDLC:
                case InterfaceType.HdlcWithModeE:
                    {
                        ret = 0;
                        short ch;
                        int pos, index = data.Position;
                        try
                        {
                            // If whole frame is not received yet.
                            if (data.Available > 8)
                            {
                                // Find start of HDLC frame.
                                for (pos = data.Position; pos < data.Size; ++pos)
                                {
                                    ch = data.GetUInt8();
                                    if (ch == GXCommon.HDLCFrameStartEnd)
                                    {
                                        break;
                                    }
                                }
                                byte frame = data.GetUInt8();
                                // Check frame length.
                                if ((frame & 0x7) != 0)
                                {
                                    ret = ((frame & 0x7) << 8);
                                }
                                ret += 1 + data.GetUInt8();
                            }
                        }
                        finally
                        {
                            data.Position = index;
                        }
                    }
                    break;
                case InterfaceType.WRAPPER:
                    if (data.Available < 8 || data.GetUInt16(data.Position) != 1)
                    {
                        ret = 8 - data.Available;
                    }
                    else
                    {
                        ret = 8 + data.GetUInt16(data.Position + 6) - data.Available;
                    }
                    break;
                case InterfaceType.Plc:
                    if (data.Available < 2 || data.GetUInt8(data.Position) != 2)
                    {
                        ret = 2 - data.Available;
                    }
                    else
                    {
                        ret = 2 + data.GetUInt8(data.Position + 1) - data.Available;
                    }
                    break;
                case InterfaceType.PlcHdlc:
                    ret = GXDLMS.GetPlcSfskFrameSize(data);
                    if (ret == 0)
                    {
                        ret = 2;
                    }
                    break;
                default:
                    ret = 1;
                    break;
            }
            if (ret < 1)
            {
                ret = 1;
            }
            return ret;
        }

        /// <summary>
        /// Get HDLC sender and receiver address information.
        /// </summary>
        /// <param name="reply">Received data.</param>
        /// <param name="target">target (primary) address</param>
        /// <param name="source">Source (secondary) address.</param>
        /// <param name="type">DLMS frame type.</param>
        public static void GetHdlcAddressInfo(GXByteBuffer reply, out int target, out int source, out byte type)
        {
            GXDLMS.GetHdlcAddressInfo(reply, out target, out source, out type);
        }


        /// <summary>
        /// Gets or sets whether configured attribute access rights replace those reported in the association view.
        /// </summary>
        public bool OverwriteAttributeAccessRights
        {
            get
            {
                return Settings.OverwriteAttributeAccessRights;
            }
            set
            {
                Settings.OverwriteAttributeAccessRights = value;
            }
        }


        /// <summary>
        /// Can client read the object attribute index.
        /// </summary>
        /// <remarks>
        /// This method is added because Association Logical Name version #3 where access rights are defined with bitmask.
        /// </remarks>
        /// <param name="target">Object to read.</param>
        /// <param name="index">Attribute index.</param>
        /// <returns>True, if read is allowed.</returns>
        public bool CanRead(GXDLMSObject target, int index)
        {
            //Handle access rights for Association LN Version < 3.
            AccessMode access = target.GetAccess(index);
            if ((access & AccessMode.Read) == 0 &&
                access != AccessMode.AuthenticatedRead &&
                access != AccessMode.AuthenticatedReadWrite)
            {
                //If bit mask is used.
                AccessMode3 m = target.GetAccess3(index);
                if ((m & AccessMode3.Read) == 0)
                {
                    return false;
                }
                Security security = Security.None;
                Signing signing = Signing.None;
                if (Settings.Cipher != null)
                {
                    security = Settings.Cipher.Security;
                    signing = Settings.Cipher.Signing;
                }
                //If authenticatation is expected, but secured connection is not used.
                if ((m & (AccessMode3.AuthenticatedRequest | AccessMode3.AuthenticatedResponse)) != 0 && (security & (Security.Authentication)) == 0)
                {
                    return false;
                }
                //If encryption is expected, but secured connection is not used.
                if ((m & (AccessMode3.EncryptedRequest | AccessMode3.EncryptedResponse)) != 0 &&
                    (security & (Security.Encryption)) == 0)
                {
                    return false;
                }
                //If signing is expected, but it's not used.
                if ((m & (AccessMode3.DigitallySignedRequest | AccessMode3.DigitallySignedResponse)) != 0 &&
                    (signing & (Signing.GeneralSigning)) == 0)
                {
                    //If signing keys are not set.
                    if (Settings.Cipher.SigningKeyPair.Key == null ||
                        Settings.Cipher.SigningKeyPair.Value == null)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Can client write the object attribute index.
        /// </summary>
        /// <remarks>
        /// This method is added because Association Logical Name version #3 where access rights are defined with bitmask.
        /// </remarks>
        /// <param name="target">Object to write.</param>
        /// <param name="index">Attribute index.</param>
        /// <returns>True, if write is allowed.</returns>
        public bool CanWrite(GXDLMSObject target, int index)
        {
            //Handle access rights for Association LN Version < 3.
            AccessMode access = target.GetAccess(index);
            if ((access & AccessMode.Write) == 0 &&
                access != AccessMode.AuthenticatedWrite &&
                access != AccessMode.AuthenticatedReadWrite)
            {
                //If bit mask is used.
                AccessMode3 m = target.GetAccess3(index);
                if ((m & AccessMode3.Write) == 0)
                {
                    return false;
                }
                Security security = Security.None;
                Signing signing = Signing.None;
                if (Settings.Cipher != null)
                {
                    security = Settings.Cipher.Security;
                    signing = Settings.Cipher.Signing;
                }
                //If authentication is expected, but secured connection is not used.
                if ((m & (AccessMode3.AuthenticatedRequest | AccessMode3.AuthenticatedResponse)) != 0 && (security & (Security.Authentication)) == 0)
                {
                    return false;
                }
                //If encryption is expected, but secured connection is not used.
                if ((m & (AccessMode3.EncryptedRequest | AccessMode3.EncryptedResponse)) != 0 &&
                    (security & (Security.Encryption)) == 0)
                {
                    return false;
                }
                //If signing is expected, but it's not used.
                if ((m & (AccessMode3.DigitallySignedRequest | AccessMode3.DigitallySignedResponse)) != 0 &&
                    (signing & (Signing.GeneralSigning)) == 0)
                {
                    //If signing keys are not set.
                    if (Settings.Cipher.SigningKeyPair.Key == null ||
                        Settings.Cipher.SigningKeyPair.Value == null)
                    {
                        return false;
                    }
                }
            }
            return true;
        }

        /// <summary>
        /// Can client invoke server methods.
        /// </summary>
        /// <remarks>
        /// This method is added because Association Logical Name version #3 where access rights are defined with bitmask.
        /// </remarks>
        /// <param name="target">Object to invoke.</param>
        /// <param name="index">Method attribute index.</param>
        /// <returns>True, if client can access meter methods.</returns>
        public bool CanInvoke(GXDLMSObject target, int index)
        {
            //Handle access rights for Association LN Version < 3.
            if (target.GetMethodAccess(index) == MethodAccessMode.NoAccess)
            {
                //If bit mask is used.
                MethodAccessMode3 m = target.GetMethodAccess3(index);
                if ((m & MethodAccessMode3.Access) == 0)
                {
                    return false;
                }
                Security security = Security.None;
                Signing signing = Signing.None;
                if (Settings.Cipher != null)
                {
                    security = Settings.Cipher.Security;
                    signing = Settings.Cipher.Signing;
                }
                //If authentication is expected, but secured connection is not used.
                if ((m & (MethodAccessMode3.AuthenticatedRequest | MethodAccessMode3.AuthenticatedResponse)) != 0 && (security & (Security.Authentication)) == 0)
                {
                    return false;
                }
                //If encryption is expected, but secured connection is not used.
                if ((m & (MethodAccessMode3.EncryptedRequest | MethodAccessMode3.EncryptedResponse)) != 0 &&
                    (security & (Security.Encryption)) == 0)
                {
                    return false;
                }
                //If signing is expected, but it's not used.
                if ((m & (MethodAccessMode3.DigitallySignedRequest | MethodAccessMode3.DigitallySignedResponse)) != 0 &&
                    (signing & (Signing.GeneralSigning)) == 0)
                {
                    //If signing keys are not set.
                    if (Settings.Cipher.SigningKeyPair.Key == null ||
                        Settings.Cipher.SigningKeyPair.Value == null)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
