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

using Gurux.DLMS.ASN;
using Gurux.DLMS.ASN.Enums;
using Gurux.DLMS.Compression;
using Gurux.DLMS.Ecdsa;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects;
using Gurux.DLMS.Objects.Enums;
using Gurux.DLMS.Secure;
using System;
using System.Collections.Generic;

namespace Gurux.DLMS
{
    /// <summary>
    /// This class includes DLMS communication settings.
    /// </summary>
    public class GXDLMSSettings
    {
        /// <summary>
        /// General Block Transfer window size.
        /// </summary>
        private byte gbtWindowSize;

        /// <summary>
        /// Assigned association for the server.
        /// </summary>
        private object assignedAssociation;

        private bool useLogicalNameReferencing;

        ///<summary>
        /// Default Max received PDU size.
        ///</summary>
        private const UInt16 DefaultMaxReceivePduSize = 0xFFFF;

        /// <summary>
        /// Invoke ID.
        /// </summary>
        private byte invokeID = 0x1;

        /// <summary>
        /// Invoke ID.
        /// </summary>
        internal UInt32 longInvokeID = 0x1;

        ///<summary>
        ///Client to server challenge.
        ///</summary>
        private byte[] ctoSChallenge;

        byte challengeSize = 16;

        ///<summary>
        ///Server to Client challenge.
        ///</summary>
        private byte[] stoCChallenge;

        /// <summary>
        /// HDLC sender frame sequence number.
        /// </summary>
        internal byte SenderFrame;

        /// <summary>
        /// HDLC receiver frame sequence number.
        /// </summary>
        internal byte ReceiverFrame;

        byte[] _sourceSystemTitle;

        /// <summary>
        /// Optional ECDSA public key certificate that is send in part of AARQ.
        /// </summary>
        internal GXx509Certificate ClientPublicKeyCertificate;

        /// <summary>
        /// Optional ECDSA public key certificate that is send in part of AARE.
        /// </summary>
        internal GXx509Certificate ServerPublicKeyCertificate;

        /// <summary>
        /// Determines whether the configured security or optional general signing protects application messages.
        /// </summary>
        /// <param name="checkGeneralSigning">Whether general signing also counts as protected communication.</param>
        /// <returns>True when protected communication is indicated; otherwise, false.</returns>
        internal bool IsCiphered(bool checkGeneralSigning)
        {
            if (Cipher == null)
            {
                return false;
            }
            return Cipher.Security != Security.None ||
                (checkGeneralSigning && Cipher.Signing == Signing.GeneralSigning);
        }

        /// <summary>
        /// Source system title.
        /// </summary>
        internal byte[] SourceSystemTitle
        {
            get
            {
                if (Cipher != null)
                {
                    return Cipher.RecipientSystemTitle;
                }
                return _sourceSystemTitle;
            }
            set
            {
                if (Cipher is GXCiphering cipher)
                {
                    cipher.SetReceivedSystemTitle(value);
                }
                else if (Cipher != null)
                {
                    Cipher.RecipientSystemTitle = value;
                }
                _sourceSystemTitle = value;
            }
        }

        /// <summary>
        /// Pre-established system title.
        /// </summary>
        internal byte[] PreEstablishedSystemTitle;


        /// <summary>
        /// Key Encrypting Key, also known as Master key.
        /// </summary>
        internal byte[] Kek;

        /// <summary>
        /// Long data count.
        /// </summary>
        internal UInt32 Count;

        /// <summary>
        /// Long data index.
        /// </summary>
        internal UInt32 Index;

        /// <summary>
        /// Target ephemeral public key.
        /// </summary>
        public GXPublicKey TargetEphemeralKey;


        /// <summary>
        /// Maximum PDU size that other party can receive.
        /// </summary>
        internal UInt16 maxReceivePDUSize;

        /// <summary>
        /// Protocol version.
        /// </summary>
        internal string protocolVersion = null;

        /// <summary>
        /// When connection is made client tells what kind of services it want's to use.
        /// </summary>
        internal Conformance ProposedConformance
        {
            get;
            set;
        }

        /// <summary>
        /// Server tells what functionality is available and client will know it.
        /// </summary>
        internal Conformance NegotiatedConformance;

        /// <summary>Original client proposal before applying the server's conformance and receive-size limits.</summary>
        internal Conformance ClientProposedConformance;
        internal ushort ClientPduSize;
        internal Command LastInitiateCommand;
        /// <summary>Required association fields decoded in the current APDU (context, result and diagnostic).</summary>
        internal byte AssociationFields;

        /// <summary>Client title configured by the currently assigned security setup.</summary>
        internal byte[] ExpectedClientSystemTitle;

        /// <summary>
        /// Cipher interface.
        /// </summary>
        /// <remarks>
        /// GXDLMSAssociationShortName and GXDLMSAssociationLogicalName use this is GMAC authentication is used.
        /// </remarks>
        internal GXICipher Cipher
        {
            get;
            set;
        }

        /// <summary>
        /// User id is the identifier of the user.
        /// </summary>
        /// <remarks>
        /// This value is used if user list on Association LN is used.
        /// </remarks>
        public int UserId
        {
            get;
            set;
        }

        /// <summary>
        /// Quality of service.
        /// </summary>
        public byte QualityOfService
        {
            get;
            set;
        }

        /// <summary>
        /// Standard says that Time zone is from normal time to UTC in minutes.
        /// If meter is configured to use UTC time (UTC to normal time) set this to true.
        /// </summary>
        public bool UseUtc2NormalTime
        {
            get;
            set;
        }

        /// <summary>
        /// Some meters expect that invocation counter is not increased
        /// for the authentication when connection is established.
        /// </summary>
        public bool IncreaseInvocationCounterForGMacAuthentication
        {
            get;
            set;
        } = true;

        /// <summary>
        /// Skipped date time fields. This value can be used if meter can't handle deviation or status.
        /// </summary>
        public DateTimeSkips DateTimeSkips
        {
            get;
            set;
        }

        /// <summary>
        /// Force that data is always sent as blocks.
        /// </summary>
        internal bool ForceToBlocks
        {
            get;
            set;
        }

        /// <summary>
        /// Used standard.
        /// </summary>
        public Standard Standard
        {
            get;
            set;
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
            get;
            set;
        }

        /// <summary>
        /// Last executed command.
        /// </summary>
        public Command Command
        {
            get;
            set;
        }

        /// <summary>
        /// Last executed command type.
        /// </summary>
        public byte CommandType
        {
            get;
            set;
        }

        private UInt64 expectedInvocationCounter;

        /// <summary>Copies the receive floor for verification without sharing the live counter object.</summary>
        internal void CopyReceiveCounterTo(GXDLMSSettings target)
        {
            target.expectedInvocationCounter = expectedInvocationCounter;
            target.InvocationCounter = InvocationCounter == null ? null : new GXDLMSData { Value = InvocationCounter.Value };
        }

        /// <summary>
        /// Expected Invocation (Frame) counter value.
        /// </summary>
        /// <remarks>
        /// Expected Invocation counter is not check if value is zero.
        /// </remarks>
        public UInt64 ExpectedInvocationCounter
        {
            get
            {
                if (InvocationCounter != null && (InvocationCounter.Value is UInt32 || InvocationCounter.Value is UInt64))
                {
                    return Convert.ToUInt64(InvocationCounter.Value);
                }
                return expectedInvocationCounter;
            }
            set
            {
                if (InvocationCounter != null)
                {
                    InvocationCounter.Value = value <= uint.MaxValue ? (object)(uint)value : value;
                }
                else
                {
                    expectedInvocationCounter = value;
                }
            }
        }

        /// <summary>
        /// Ephemeral KEK.
        /// </summary>
        public byte[] EphemeralKek
        {
            get;
            set;
        }

        /// <summary>
        /// Ephemeral Block cipher key.
        /// </summary>
        public byte[] EphemeralBlockCipherKey
        {
            get;
            set;
        }

        /// <summary>
        /// Ephemeral broadcast block cipherKey.
        /// </summary>
        public byte[] EphemeralBroadcastBlockCipherKey
        {
            get;
            set;
        }

        /// <summary>
        /// Ephemeral authentication key.
        /// </summary>
        public byte[] EphemeralAuthenticationKey
        {
            get;
            set;
        }

        /// <summary>
        /// XML needs list of certificates to decrypt the data.
        /// </summary>
        public List<KeyValuePair<GXPkcs8, GXx509Certificate>> Keys
        {
            get;
            set;
        }

        ///<summary>
        /// Initializes connection settings for an HDLC client.
        ///</summary>
        public GXDLMSSettings() : this(false, InterfaceType.HDLC)
        {

        }

        ///<summary>
        /// Initializes connection settings for the specified endpoint role and transport.
        ///</summary>
        internal GXDLMSSettings(bool server, InterfaceType interfaceType)
        {
            CompressionOptions = new GXCompressionOptions();
            InterfaceType = interfaceType;
            UseCustomChallenge = false;
            StartingBlockIndex = BlockIndex = 1;
            DLMSVersion = 6;
            InvokeID = 0x1;
            Priority = Priority.High;
            ServiceClass = ServiceClass.Confirmed;
            MaxServerPDUSize = MaxPduSize = DefaultMaxReceivePduSize;
            IsServer = server;
            Objects = new GXDLMSObjectCollection();
            //This is removed later.
            Hdlc = new GXHdlcSettings(this);
            Gateway = null;
            ProposedConformance = GXDLMSClient.GetInitialConformance(false);
            if (server)
            {
                ProposedConformance |= Conformance.GeneralProtection;
            }
            ResetFrameSequence();
            GbtWindowSize = 1;
            UserId = -1;
            Standard = Standard.DLMS;
            Plc = new GXPlcSettings(this);
            MBus = new GXMBusSettings();
            Pdu = new GXPduSettings();
            Coap = new GXCoAPSettings();
        }

        /// <summary>
        /// Copies all settings to target.
        /// </summary>
        /// <param name="target">The settings instance that receives the copied values.</param>
        internal void CopyTo(GXDLMSSettings target)
        {
            target.UseCustomChallenge = UseCustomChallenge;
            target.StartingBlockIndex = StartingBlockIndex;
            target.DLMSVersion = DLMSVersion;
            target.BlockIndex = BlockIndex;
            target.IsServer = IsServer;
            target.useLogicalNameReferencing = useLogicalNameReferencing;
            target.ClientAddress = ClientAddress;
            target.ServerAddress = ServerAddress;
            target.PushClientAddress = PushClientAddress;
            target.ServerAddressSize = ServerAddressSize;
            target.Authentication = Authentication;
            target.Password = Password;
            target.ProposedConformance = ProposedConformance;
            target.InvokeID = InvokeID;
            target.longInvokeID = longInvokeID;
            target.Priority = Priority;
            target.ServiceClass = ServiceClass;
            target.ctoSChallenge = ctoSChallenge;
            target.stoCChallenge = stoCChallenge;
            target.SenderFrame = SenderFrame;
            target.ReceiverFrame = ReceiverFrame;
            target.SourceSystemTitle = SourceSystemTitle;
            target.PendingSignedResponse = false;
            target.SigningCounterExhausted = SigningCounterExhausted;
            target.SignedResponseRequirements.Clear();
            target.ReceivedSecurity = Security.None;
            target.Kek = Kek;
            target.Count = Count;
            target.Index = Index;
            target.maxReceivePDUSize = maxReceivePDUSize;
            target.MaxServerPDUSize = MaxServerPDUSize;
            target.ProposedConformance = ProposedConformance;
            target.NegotiatedConformance = NegotiatedConformance;
            target.ClientProposedConformance = ClientProposedConformance;
            target.ClientPduSize = ClientPduSize;
            target.LastInitiateCommand = LastInitiateCommand;
            target.AssociationFields = AssociationFields;
            target.ExpectedClientSystemTitle = ExpectedClientSystemTitle;
            if (Cipher != null && target.Cipher != null)
            {
                ((GXCiphering)Cipher).CopyTo((GXCiphering)target.Cipher);
            }
            target.UserId = UserId;
            target.Converter = Converter;
            target.UseUtc2NormalTime = UseUtc2NormalTime;
            target.GbtWindowSize = GbtWindowSize;
            target.Objects.Clear();
            target.Objects.AddRange(Objects);
            target.Hdlc.MaxInfoRX = Hdlc.MaxInfoRX;
            target.Hdlc.MaxInfoTX = Hdlc.MaxInfoTX;
            target.Hdlc.WindowSizeRX = Hdlc.WindowSizeRX;
            target.Hdlc.WindowSizeTX = Hdlc.WindowSizeTX;
            if (Gateway != null)
            {
                target.Gateway = new GXDLMSGateway();
                target.Gateway.NetworkId = Gateway.NetworkId;
                target.Gateway.PhysicalDeviceAddress = Gateway.PhysicalDeviceAddress;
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
                return challengeSize;
            }
            set
            {
                if (Authentication == Authentication.HighECDSA && value < 32)
                {
                    throw new ArgumentOutOfRangeException("Invalid challenge size. ECDSA Challenge must be between 32 to 64 bytes.");
                }
                else if (value < 8 || value > 64)
                {
                    throw new ArgumentOutOfRangeException("Invalid challenge size. Challenge must be between 8 to 64 bytes.");
                }
                challengeSize = value;
            }
        }

        /// <summary>
        /// Client to Server challenge.
        /// </summary>
        public byte[] CtoSChallenge
        {
            get
            {
                return ctoSChallenge;
            }
            set
            {
                ctoSChallenge = value;
            }
        }

        /// <summary>
        /// Server to Client challenge.
        /// </summary>
        public byte[] StoCChallenge
        {
            get
            {
                return stoCChallenge;
            }
            set
            {
                stoCChallenge = value;
            }
        }

        /// <summary>
        /// Used authentication.
        /// </summary>
        public Authentication Authentication
        {
            get;
            set;
        }

        /// <summary>
        /// Client password.
        /// </summary>
        public byte[] Password
        {
            get;
            set;
        }

        /// <summary>
        /// Some meters might return invalid data when disconnect is called and cause infinity loop.
        /// This property is used to ignore it.
        /// </summary>
        internal bool Closing;


        internal ConnectionState Connected = ConnectionState.None;

        /// <summary>Whether the current client operation requires a verified signed response.</summary>
        internal bool PendingSignedResponse;

        /// <summary>The last available signing transmit counter was consumed in this context.</summary>
        internal bool SigningCounterExhausted;

        /// <summary>Response requirements of complete client requests encoded ahead of transmission.</summary>
        internal readonly Queue<int> SignedResponseRequirements = new Queue<int>();

        /// <summary>Nesting of gateway and GBT PDU parsing in this session.</summary>
        internal int PduParsingDepth;

        /// <summary>The authenticated and encrypted flags of the current decoded request.</summary>
        internal Security ReceivedSecurity;

        ///<summary>
        /// Increase receiver sequence.
        ///</summary>
        ///<param name="value">
        /// Frame value.
        ///</param>
        ///<returns>
        /// Increased receiver frame sequence.
        ///</returns>
        static byte IncreaseReceiverSequence(byte value)
        {
            return (byte)(value + 0x20 | 0x10 | value & 0xE);
        }

        ///<summary>
        ///Increase sender sequence.
        ///</summary>
        ///<param name="value">
        /// Increase frame value.
        ///</param>
        ///<returns>
        /// Increased sender frame sequence.
        ///</returns>
        static byte IncreaseSendSequence(byte value)
        {
            return (byte)(value & 0xF0 | (value + 0x2) & 0xE);
        }

        internal int HdlcSequenceError;

        ///<summary>Resets HDLC send and receive sequence numbers.</summary>
        public void ResetFrameSequence()
        {
            if (IsServer)
            {
                SenderFrame = 0x1E;
                ReceiverFrame = 0xEE;
            }
            else
            {
                SenderFrame = 0xFE;
                ReceiverFrame = 0xE;
            }
        }

        /// <summary>
        /// Validates an HDLC control field against the expected send and receive sequence state.
        /// </summary>
        /// <param name="frame">The HDLC frame control byte.</param>
        /// <param name="Xml">The optional XML translator context used while validating the frame.</param>
        /// <returns>True when the control field is accepted; otherwise, false.</returns>
        internal bool CheckFrame(byte frame, GXDLMSTranslatorStructure Xml)
        {
            if (IsServer && Xml == null)
            {
                HdlcSequenceError = 0;
                if ((frame & 3) == 3) { if (frame == 0x93) ResetFrameSequence(); return true; }
                int nextReceive = (((ReceiverFrame >> 1) & 7) + 1) & 7;
                int nextSend = (((SenderFrame >> 1) & 7) + 1) & 7;
                if ((frame & 1) == 0 && ((frame >> 1) & 7) == ((ReceiverFrame >> 1) & 7)) HdlcSequenceError = 3;
                else if (((frame >> 5) & 7) != nextSend) HdlcSequenceError = 2;
                else if ((frame & 1) == 0 && ((frame >> 1) & 7) != nextReceive) HdlcSequenceError = 1;
                else if ((frame & 1) == 0) ReceiverFrame = frame;
                return true;
            }

            //If notify
            if (frame == 0x13)
            {
                return true;
            }
            //If U frame.
            if ((frame & (byte)HdlcFrameType.Uframe) == (byte)HdlcFrameType.Uframe)
            {
                if (frame == 0x93)
                {
                    bool isEcho = !IsServer && frame == 0x93 &&
                        (SenderFrame == 0x10 || SenderFrame == 0xfe) && ReceiverFrame == 0xE;
                    ResetFrameSequence();
                    return !isEcho;
                }
                if (frame == 0x73 && !IsServer)
                {
                    return SenderFrame == 0xFE && ReceiverFrame == 0xE;
                }
                return true;
            }
            //If S -frame.
            if ((frame & (byte)HdlcFrameType.Sframe) == (byte)HdlcFrameType.Sframe)
            {
                //If echo.
                if (frame == (SenderFrame & 0xF1))
                {
                    return false;
                }
                ReceiverFrame = IncreaseReceiverSequence(ReceiverFrame);
                return true;
            }
            //Handle I-frame.
            byte expected;
            if ((SenderFrame & 0x1) == 0)
            {
                expected = IncreaseReceiverSequence(IncreaseSendSequence(ReceiverFrame));
                if (frame == expected)
                {
                    ReceiverFrame = frame;
                    return true;
                }
                //If the final bit is not set.
                if (frame == (expected & ~0x10) && Hdlc.WindowSizeRX != 1)
                {
                    ReceiverFrame = frame;
                    return true;
                }
                //If Final bit is not set for the previous message.
                if ((ReceiverFrame & 0x10) == 0 && Hdlc.WindowSizeRX != 1)
                {
                    expected = (byte)(0x10 | IncreaseSendSequence(ReceiverFrame));
                    if (frame == expected)
                    {
                        ReceiverFrame = frame;
                        return true;
                    }
                    //If the final bit is not set.
                    if (frame == (expected & ~0x10))
                    {
                        ReceiverFrame = frame;
                        return true;
                    }
                }
            }
            //If answer for RR.
            else
            {
                expected = IncreaseSendSequence(ReceiverFrame);
                if (frame == expected)
                {
                    ReceiverFrame = frame;
                    return true;
                }
                if (frame == (expected & ~0x10))
                {
                    ReceiverFrame = frame;
                    return true;
                }
                if (Hdlc.WindowSizeRX != 1)
                {
                    //If HDLC window size is bigger than one.
                    if (frame == (expected | 0x10))
                    {
                        ReceiverFrame = frame;
                        return true;
                    }
                }
            }
            //If try to find data from bytestream and not real communicating.
            if (Xml != null && ((!IsServer && ReceiverFrame == 0xE) ||
                (IsServer && ReceiverFrame == 0xEE)))
            {
                ReceiverFrame = frame;
                return true;
            }
            System.Diagnostics.Debug.WriteLine("Invalid HDLC Frame: " + frame.ToString("X") + ". Expected: " + expected.ToString("X"));
            return false;
        }

        ///<summary>
        /// Generates I-frame.
        ///</summary>
        internal byte NextSend(bool first)
        {
            if (first)
            {
                SenderFrame = IncreaseReceiverSequence(IncreaseSendSequence(SenderFrame));
            }
            else
            {
                SenderFrame = IncreaseSendSequence(SenderFrame);
            }
            return SenderFrame;
        }

        ///<summary>
        ///Generates Receiver Ready S-frame.
        ///</summary>
        internal byte ReceiverReady()
        {
            SenderFrame = (byte)(IncreaseReceiverSequence(SenderFrame) | 1);
            return (byte)(SenderFrame & 0xF1);
        }

        ///<summary>
        ///Generates Keep Alive S-frame.
        ///</summary>
        internal byte KeepAlive()
        {
            SenderFrame = (byte)(SenderFrame | 1);
            return (byte)(SenderFrame & 0xF1);
        }

        ///<summary>
        ///Current block index.
        ///</summary>
        public UInt32 BlockIndex
        {
            get;
            internal set;
        }

        /// <summary>
        ///  Gets starting block index. Default is One based, but some meters use Zero based value.
        ///  Usually this is not used.
        /// </summary>
        public UInt32 StartingBlockIndex
        {
            get;
            internal set;
        }


        ///<summary>
        /// Block number acknowledged in GBT.
        ///</summary>
        public UInt16 BlockNumberAck
        {
            get;
            set;
        }

        ///<summary>
        /// Resets block index to default value.
        ///</summary>
        internal void ResetBlockIndex()
        {
            BlockIndex = StartingBlockIndex;
            BlockNumberAck = 0;
        }

        ///<summary>
        /// Increases block index.
        ///</summary>
        internal void IncreaseBlockIndex()
        {
            BlockIndex += 1;
        }

        /// <summary>
        /// Is this server or client settings.
        /// </summary>
        internal bool IsServer
        {
            get;
            set;
        }

        /// <summary>
        /// If association view tells wrong access rights and they are overwritten.
        /// </summary>
        internal bool OverwriteAttributeAccessRights
        {
            get;
            set;
        }

        /// <summary>
        /// HDLC framing settings.
        /// </summary>
        public GXHdlcSettings Hdlc
        {
            get;
            internal set;
        }

        /// <summary>
        /// Gateway settings.
        /// </summary>
        public GXDLMSGateway Gateway
        {
            get;
            internal set;
        }

        /// <summary>
        /// PLC settings.
        /// </summary>
        public GXPlcSettings Plc
        {
            get;
            internal set;
        }

        /// <summary>
        /// M-Bus settings.
        /// </summary>
        public GXMBusSettings MBus
        {
            get;
            internal set;
        }

        /// <summary>
        /// PDU settings.
        /// </summary>
        public GXPduSettings Pdu
        {
            get;
            internal set;
        }

        /// <summary>
        /// CoAP settings.
        /// </summary>
        public GXCoAPSettings Coap
        {
            get;
            internal set;
        }


        /// <summary>
        /// Is data send as a broadcast or unicast.
        /// </summary>
        public bool Broacast
        {
            get;
            set;
        }
       
        /// <summary>
        /// Used interface.
        /// </summary>
        public InterfaceType InterfaceType
        {
            get;
            set;
        }

        /// <summary>
        /// Client address.
        /// </summary>
        public int ClientAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Server is using push client address when sending push messages. Client address is used if PushAddress is zero.
        /// </summary>
        /// <seealso cref="ClientAddress"/>
        public int PushClientAddress
        {
            get;
            set;
        }

        /// <summary>
        /// General Block Transfer window size.
        /// </summary>
        public byte GbtWindowSize
        {
            get
            {
                return gbtWindowSize;
            }
            set
            {
                if (gbtWindowSize > 63)
                {
                    throw new ArgumentOutOfRangeException("Maximum size for GBT Window is 63 messages.");
                }
                gbtWindowSize = value;
            }
        }

        /// <summary>
        /// General Block Transfer count in server.
        /// </summary>
        public byte GbtCount
        {
            get;
            set;
        }

        /// <summary>
        /// Server address.
        /// </summary>
        public int ServerAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Size of Server address.
        /// </summary>
        public byte ServerAddressSize
        {
            get;
            set;
        }

        /// <summary>
        /// DLMS version number.
        /// </summary>
        public byte DLMSVersion
        {
            get;
            set;
        }

        /// <summary>
        /// Maximum PDU size.
        /// </summary>
        public UInt16 MaxPduSize
        {
            get
            {
                return maxReceivePDUSize;
            }
            set
            {
                if (value < 64 && value != 0)
                {
                    throw new ArgumentOutOfRangeException("MaxReceivePDUSize");
                }
                maxReceivePDUSize = value;
            }
        }

        UInt16 maxServerPDUSize;

        /// <summary>
        /// Server maximum PDU size.
        /// </summary>
        public UInt16 MaxServerPDUSize
        {
            get
            {
                return maxServerPDUSize;
            }
            set
            {
                if (InterfaceType == InterfaceType.Plc)
                {
                    value = 134;
                }
                maxServerPDUSize = value;
            }
        }

        /// <summary>
        /// The version can be used for backward compatibility.
        /// </summary>
        public int Version
        {
            get;
            set;
        }

        /// <summary>
        /// Is Logical Name Referencing used.
        /// </summary>
        public bool UseLogicalNameReferencing
        {
            get
            {
                return useLogicalNameReferencing;
            }
            set
            {
                if (useLogicalNameReferencing != value)
                {
                    useLogicalNameReferencing = value;
                    ProposedConformance = GXDLMSClient.GetInitialConformance(value);
                    if (IsServer)
                    {
                        ProposedConformance |= Conformance.GeneralProtection;
                    }
                }
            }
        }

        /// <summary>
        /// Used priority.
        /// </summary>
        public Priority Priority
        {
            get;
            set;
        }

        /// <summary>
        /// Used service class.
        /// </summary>
        public ServiceClass ServiceClass
        {
            get;
            set;
        }

        /// <summary>
        /// Assigned association for the server.
        /// </summary>
        internal object AssignedAssociation
        {
            get
            {
                return assignedAssociation;
            }
            set
            {
                if (assignedAssociation is GXDLMSAssociationLogicalName ln)
                {
                    ln.AssociationStatus = AssociationStatus.NonAssociated;
                    ln.XDLMSContextInfo.CypheringInfo = null;
                    InvocationCounter = null;
                    if (Cipher != null)
                    {
                        Cipher.SecurityPolicy = SecurityPolicy.None;
                        Cipher.SecuritySuite = SecuritySuite.Suite0;
                        Cipher.Signing = Signing.None;
                    }
                    EphemeralBlockCipherKey = null;
                    EphemeralBroadcastBlockCipherKey = null;
                    EphemeralAuthenticationKey = null;
                }
                assignedAssociation = value;
                ExpectedClientSystemTitle = null;
                if (assignedAssociation is GXDLMSAssociationLogicalName ln2)
                {
                    ProposedConformance = ln2.XDLMSContextInfo.Conformance;
                    MaxServerPDUSize = ln2.XDLMSContextInfo.MaxReceivePduSize;
                    Authentication = ln2.AuthenticationMechanismName.MechanismId;
                    UpdateSecuritySettings(null);
                }
            }
        }

        /// <summary>
        /// Invoke ID.
        /// </summary>
        public byte InvokeID
        {
            get
            {
                return invokeID;
            }
            set
            {
                if (value > 0xF)
                {
                    throw new System.ArgumentException("Invalid InvokeID");
                }
                invokeID = value;
            }
        }

        /// <summary>
        /// Auto increase Invoke ID.
        /// </summary>
        public bool AutoIncreaseInvokeID
        {
            get;
            set;
        }

        /// <summary>
        /// Update invoke ID and priority.
        /// </summary>
        /// <param name="value">The encoded invoke identifier, priority, and service class byte.</param>
        internal void UpdateInvokeId(byte value)
        {
            if ((value & 0x80) != 0)
            {
                Priority = Priority.High;
            }
            else
            {
                Priority = Priority.Normal;
            }
            if ((value & 0x40) != 0)
            {
                ServiceClass = ServiceClass.Confirmed;
            }
            else
            {
                ServiceClass = ServiceClass.UnConfirmed;
            }
            invokeID = (byte)(value & 0xF);
        }

        /// <summary>
        /// Collection of the objects.
        /// </summary>
        public GXDLMSObjectCollection Objects
        {
            get;
            internal set;
        }

        ///<summary>
        /// Is custom challenges used. If custom challenge is used new challenge is
        /// not generated if it is set. This is for debugging purposes.
        ///</summary>
        internal bool UseCustomChallenge
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the invocation counter object used for secure communication.
        /// </summary>
        public GXDLMSData InvocationCounter
        {
            get;
            private set;
        }

        /// <summary>
        /// Loads keys, policy, certificates, system titles, and invocation counter settings from a security setup object.
        /// </summary>
        /// <param name="systemTitle">The system title identifying the peer or requested key.</param>
        /// <param name="ss">The security setup to apply, or null to clear the ciphered application context.</param>
        private void UpdateSecurity(byte[] systemTitle, GXDLMSSecuritySetup ss)
        {
            if (ss != null)
            {
                byte[] clientTitle = ss.ClientSystemTitle;
                ExpectedClientSystemTitle = clientTitle != null &&
                    (clientTitle.Length == 0 || (clientTitle.Length == 8 && Array.TrueForAll(clientTitle, b => b == 0)))
                    ? null : clientTitle;
                Cipher.SecuritySuite = ss.SecuritySuite;
                Cipher.SecurityPolicy = ss.SecurityPolicy;
                if (ss.Guek != null)
                {
                    Cipher.BlockCipherKey = EphemeralBlockCipherKey = ss.Guek;
                }
                if (ss.Gbek != null)
                {
                    Cipher.BroadcastBlockCipherKey = EphemeralBroadcastBlockCipherKey = ss.Gbek;
                }
                if (ss.Gak != null)
                {
                    Cipher.AuthenticationKey = EphemeralAuthenticationKey = ss.Gak;
                }
                if (ss.Kek != null)
                {
                    Kek = ss.Kek;
                }
                // Update certificates for pre-established connections.
                byte[] st;
                if (systemTitle == null)
                {
                    st = ExpectedClientSystemTitle;
                    if (st == null)
                    {
                        st = SourceSystemTitle;
                    }
                }
                else
                {
                    st = systemTitle;
                }
                if (st != null)
                {
                    GXx509Certificate cert = ss.ServerCertificates.FindBySystemTitle(st, KeyUsage.DigitalSignature);
                    if (cert != null)
                    {
                        Cipher.SigningKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(cert.PublicKey, ss.SigningKey.Value.Value);
                    }
                    cert = ss.ServerCertificates.FindBySystemTitle(st, KeyUsage.KeyAgreement);
                    if (cert != null && ss.KeyAgreementKey != null)
                    {
                        Cipher.KeyAgreementKeyPair = new KeyValuePair<GXPublicKey, GXPrivateKey>(cert.PublicKey, ss.KeyAgreementKey.Value.Value);
                    }
                    SourceSystemTitle = st;
                }
                Cipher.SystemTitle = ss.ServerSystemTitle;
                // Find Invocation counter and use it if it exists.
                String ln = "0.0.43.1." + ss.LogicalName.Split(new char[] { '.' })[4] + ".255";
                InvocationCounter = (GXDLMSData)Objects.FindByLN(ObjectType.Data, ln);
                if (InvocationCounter != null && InvocationCounter.Value == null)
                {
                    if (InvocationCounter.GetDataType(2) == DataType.None)
                    {
                        InvocationCounter.SetDataType(2, DataType.UInt32);
                    }
                    InvocationCounter.Value = 0;
                }
            }
            else
            {
                if (assignedAssociation is GXDLMSAssociationLogicalName ln)
                {
                    ln.ApplicationContextName.ContextId = ApplicationContextName.LogicalName;
                }
            }
        }

        /// <summary>
        /// Refreshes security settings from the assigned logical-name association and its security setup reference.
        /// </summary>
        /// <param name="systemTitle">The system title identifying the peer or requested key.</param>
        void UpdateSecuritySettings(byte[] systemTitle)
        {
            if (assignedAssociation is GXDLMSAssociationLogicalName ln)
            {
                // Update security settings.
                if (ln.SecuritySetupReference != null &&
                   (ln.ApplicationContextName.ContextId == ApplicationContextName.LogicalNameWithCiphering ||
                   ln.AuthenticationMechanismName.MechanismId == Authentication.HighGMAC ||
                   ln.AuthenticationMechanismName.MechanismId == Authentication.HighECDSA))
                {
                    GXDLMSSecuritySetup ss = (GXDLMSSecuritySetup)ln.ObjectList.FindByLN(ObjectType.SecuritySetup, ln.SecuritySetupReference);
                    UpdateSecurity(systemTitle, ss);
                }
                else
                {
                    GXDLMSSecuritySetup ss = (GXDLMSSecuritySetup)ln.ObjectList.FindByLN(ObjectType.SecuritySetup,
                        ln.SecuritySetupReference);
                    UpdateSecurity(systemTitle, ss);
                }
            }
        }

        /// <summary>
        /// Gets or sets the callback container used for external key retrieval and cryptographic operations.
        /// </summary>
        internal GXCryptoNotifier CryptoNotifier
        {
            get;
            set;
        }

        /// <summary>
        /// This event is invoked when custom manufacturer object is created.
        /// </summary>
        internal Func<int, byte, GXDLMSObject> customObject;

        /// <summary>
        /// This event is invoked when custom PDU is handled.
        /// </summary>
        internal Action<GXCustomPduArgs> customPdu;

        /// <summary>
        /// This event is invoked to compress or decompress data.
        /// </summary>
        internal Action<GXCompressionArgs> compression;

        /// <summary>
        /// Gets or sets the compression options used for data transmission.
        /// </summary>
        internal GXCompressionOptions CompressionOptions;

        //Encrypt or decrypt the data using external Hardware Security Module.
        /// <summary>
        /// Requests encryption or decryption from the configured external cryptographic callback.
        /// </summary>
        /// <param name="certificateType">The certificate purpose identifying the required key.</param>
        /// <param name="Data">The plaintext to encrypt or protected data to decrypt.</param>
        /// <param name="encrypt">True to encrypt plaintext; false to decrypt protected data.</param>
        /// <param name="keyType">The cryptographic key type requested by the operation.</param>
        /// <param name="requiredPolicy">Additional per-operation protection the provider must enforce.</param>
        /// <returns>The callback result, or null when no cryptographic callback is registered.</returns>
        internal byte[] Crypt(CertificateType certificateType,
          byte[] Data,
          bool encrypt,
          CryptoKeyType keyType,
          SecurityPolicy requiredPolicy = (SecurityPolicy)0)
        {
            if (CryptoNotifier.crypto != null)
            {
                GXCryptoKeyParameter args = new GXCryptoKeyParameter();
                args.KeyType = keyType;
                args.Encrypt = encrypt;
                args.SystemTitle = Cipher.SystemTitle;
                args.RecipientSystemTitle = SourceSystemTitle;
                args.CertificateType = certificateType;
                args.InvocationCounter = Cipher.InvocationCounter;
                args.SecuritySuite = Cipher.SecuritySuite;
                args.SecurityPolicy = Cipher.SecurityPolicy | requiredPolicy;
                if (!encrypt && !IsServer && SignedResponseRequirements.Count != 0)
                {
                    args.SecurityPolicy |= (SecurityPolicy)(SignedResponseRequirements.Peek() & 0xE0);
                }
                if (encrypt)
                {
                    args.PlainText = Data;
                }
                else
                {
                    args.Encrypted = Data;
                }
                args.AuthenticationKey = Cipher.AuthenticationKey;
                if (Cipher.DedicatedKey != null && Cipher.DedicatedKey.Length == 16 &&
                    (Connected & ConnectionState.Dlms) != 0)
                {
                    args.BlockCipherKey = Cipher.DedicatedKey;
                }
                else
                {
                    args.BlockCipherKey = Cipher.BlockCipherKey;
                }
                CryptoNotifier.crypto(CryptoNotifier, args);
                if (encrypt)
                {
                    return args.Encrypted;
                }
                else
                {
                    return args.PlainText;
                }
            }
            return null;
        }

        /// <summary>
        /// Resolves a signing or key-agreement key from configured keys, security setup certificates, or the external key callback.
        /// </summary>
        /// <param name="certificateType">The certificate purpose identifying the required key.</param>
        /// <param name="systemTitle">The system title identifying the peer or requested key.</param>
        /// <param name="encrypt">True for an outgoing operation using a private key; false for an incoming operation using a public key.</param>
        /// <returns>The private key for an outgoing operation or the public key for an incoming operation.</returns>
        internal object GetKey(CertificateType certificateType,
          byte[] systemTitle,
          bool encrypt)
        {
            if (CryptoNotifier == null)
            {
                throw new Exception("Failed to get the certificate.");
            }
            if (certificateType == CertificateType.DigitalSignature)
            {
                if (encrypt)
                {
                    if (Cipher.SigningKeyPair.Value != null)
                    {
                        return Cipher.SigningKeyPair.Value;
                    }
                }
                else if (Cipher.SigningKeyPair.Key != null)
                {
                    return Cipher.SigningKeyPair.Key;
                }
            }
            else if (certificateType == CertificateType.KeyAgreement)
            {
                if (encrypt)
                {
                    if (Cipher.KeyAgreementKeyPair.Value != null)
                    {
                        return Cipher.KeyAgreementKeyPair.Value;
                    }
                }
                else if (Cipher.KeyAgreementKeyPair.Key != null)
                {
                    return Cipher.KeyAgreementKeyPair.Key;
                }
            }
            //Find keys from security setup object.
            if (assignedAssociation is GXDLMSAssociationLogicalName ln && systemTitle != null)
            {
                GXDLMSSecuritySetup ss = (GXDLMSSecuritySetup)ln.ObjectList.FindByLN(ObjectType.SecuritySetup, ln.SecuritySetupReference);
                if (ss != null)
                {
                    GXx509Certificate cert;
                    if (certificateType == CertificateType.DigitalSignature)
                    {
                        cert = ss.ServerCertificates.FindBySystemTitle(systemTitle, KeyUsage.DigitalSignature);
                        if (cert != null && ss.SigningKey != null)
                        {
                            if (encrypt)
                            {
                                if (ss.SigningKey.Value.Value != null)
                                {
                                    return ss.SigningKey.Value.Value;
                                }
                            }
                            else if (cert.PublicKey != null)
                            {
                                return cert.PublicKey;
                            }
                        }
                    }
                    else if (certificateType == CertificateType.KeyAgreement)
                    {
                        cert = ss.ServerCertificates.FindBySystemTitle(systemTitle, KeyUsage.KeyAgreement);
                        if (cert != null && ss.KeyAgreementKey != null)
                        {
                            if (encrypt)
                            {
                                if (ss.KeyAgreementKey.Value.Value != null)
                                {
                                    return ss.KeyAgreementKey.Value.Value;
                                }
                            }
                            else if (cert.PublicKey != null)
                            {
                                return cert.PublicKey;
                            }
                        }
                    }
                }
            }

            GXCryptoKeyParameter args = new GXCryptoKeyParameter();
            args.Encrypt = encrypt;
            args.SecuritySuite = Cipher.SecuritySuite;
            args.CertificateType = certificateType;
            args.SystemTitle = systemTitle;
            if (CryptoNotifier.keys != null)
            {
                CryptoNotifier.keys(CryptoNotifier, args);
            }
            if (encrypt)
            {
                return args.PrivateKey;
            }
            else
            {
                return args.PublicKey;
            }
        }
    }
}

