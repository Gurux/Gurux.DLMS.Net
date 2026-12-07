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

using System.Xml.Serialization;

namespace Gurux.DLMS.Enums
{
    /// <summary>
    /// Identifies a COSEM interface class by its class ID. The logical name identifies an instance; this value does not identify an instance or its version.
    /// </summary>
    /// <remarks>
    /// Class IDs identify the interface, not device support. Read the association object list for the classes, versions, logical names and access rights actually exposed by the device.
    /// </remarks>
    public enum ObjectType : int
    {
        /// <summary>
        /// No COSEM interface class is selected; this is the library unset value.
        /// </summary>
        /// <remarks>
        /// Library unset value: 0 (0x00); this does not select a usable protocol operation or class.
        /// </remarks>
        [XmlEnum("0")]
        None = 0,

        /// <summary>
        /// An action schedule runs a selected script at configured dates and times. It is useful for timed operations that do not need a full tariff calendar.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 22 (0x16).
        /// </remarks>
        [XmlEnum("22")]
        ActionSchedule = 22,

        /// <summary>
        /// An activity calendar chooses daily actions through season, week and day profiles. Separate active and passive calendars allow a new timetable to be prepared before it takes effect.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 20 (0x14).
        /// </remarks>
        [XmlEnum("20")]
        ActivityCalendar = 20,

        /// <summary>
        /// This object describes the connection between a client and a meter when objects are addressed by logical name. It defines which objects and operations the client can use, together with authentication and session settings.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 15 (0x0F).
        /// </remarks>
        [XmlEnum("15")]
        AssociationLogicalName = 15,

        /// <summary>
        /// This object describes a client connection that accesses meter attributes through short addresses. It provides the address information needed to find objects in that connection.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 12 (0x0C).
        /// </remarks>
        [XmlEnum("12")]
        AssociationShortName = 12,

        /// <summary>
        /// This object controls how a meter answers incoming modem calls. It can share a telephone line by limiting answering times, accepted calls and ring counts.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 28 (0x1C).
        /// </remarks>
        [XmlEnum("28")]
        AutoAnswer = 28,

        /// <summary>
        /// This object controls outgoing connections or messages initiated by a meter. It defines connection timing, retry behavior and destinations.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 29 (0x1D).
        /// </remarks>
        [XmlEnum("29")]
        AutoConnect = 29,

        /// <summary>
        /// A clock exposes the device date and time together with time-zone, daylight-saving and clock-quality settings. Other objects use this time for schedules and recorded timestamps.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 8 (0x08).
        /// </remarks>
        [XmlEnum("8")]
        Clock = 8,

        /// <summary>
        /// A Data object holds a value whose meaning is identified by its logical name. The value may be a simple item or a structured collection.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 1 (0x01).
        /// </remarks>
        [XmlEnum("1")]
        Data = 1,

        /// <summary>
        /// A demand register calculates an average measurement over a defined interval. It keeps the current calculation and the result of the previous completed interval.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 5 (0x05).
        /// </remarks>
        [XmlEnum("5")]
        DemandRegister = 5,

        /// <summary>
        /// This object holds the hardware address used by a network interface. The MAC address identifies the interface on its local link.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 43 (0x2B).
        /// </remarks>
        [XmlEnum("43")]
        MacAddressSetup = 43,

        /// <summary>
        /// An extended register adds status and a capture timestamp to a scaled measurement. This helps a reader interpret both the value and the circumstances of its capture.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 4 (0x04).
        /// </remarks>
        [XmlEnum("4")]
        ExtendedRegister = 4,

        /// <summary>
        /// This object holds the settings a cellular modem needs to obtain a GPRS packet data connection. It includes the mobile network access point and requested service characteristics.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 45 (0x2D).
        /// </remarks>
        [XmlEnum("45")]
        GprsSetup = 45,

        /// <summary>
        /// To determine the HDLC = High-level Data Link Control settings, use the IecHdlcSetup object.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 23 (0x17).
        /// </remarks>
        [XmlEnum("23")]
        IecHdlcSetup = 23,

        /// <summary>
        /// This object configures the meter's local communication port, including its opening procedure, negotiated speed and local access passwords.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 19 (0x13).
        /// </remarks>
        [XmlEnum("19")]
        IecLocalPortSetup = 19,

        /// <summary>
        /// This object configures communication over a twisted pair line with carrier signalling. It defines how the meter participates in the network and which addressing information it accepts.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 24 (0x18).
        /// </remarks>
        [XmlEnum("24")]
        IecTwistedPairSetup = 24,

        /// <summary>
        /// This object holds the IPv4 network settings for a meter interface. It connects IP addressing and routing to the underlying communication link.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 42 (0x2A).
        /// </remarks>
        [XmlEnum("42")]
        Ip4Setup = 42,

        /// <summary>
        /// This object reports mobile network registration, active services and radio cell information. It helps explain whether a meter's modem can communicate through the cellular network.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 47 (0x2F).
        /// </remarks>
        [XmlEnum("47")]
        GSMDiagnostic = 47,

        /// <summary>
        /// This object holds IPv6 addressing and network behavior for a meter interface. An interface can have several addresses and gateway entries.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 48 (0x30).
        /// </remarks>
        [XmlEnum("48")]
        Ip6Setup = 48,

        /// <summary>
        /// Configures the speed and address of a device responding as an M-Bus slave.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 25 (0x19).
        /// </remarks>
        [XmlEnum("25")]
        MBusSlavePortSetup = 25,

        /// <summary>
        /// This object configures communication between a meter and its modem. It supplies the serial rate, startup commands and modem-specific response strings.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 27 (0x1B).
        /// </remarks>
        [XmlEnum("27")]
        ModemConfiguration = 27,

        /// <summary>
        /// Push setup defines which object values a device sends automatically, where it sends them and how delivery is retried. It supports event-driven reporting without a separate read request for every value.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 40 (0x28).
        /// </remarks>
        [XmlEnum("40")]
        PushSetup = 40,

        /// <summary>
        /// This object configures a point-to-point connection that can carry IP communication. It links the physical port to link negotiation, IP negotiation and authentication settings.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 44 (0x2C).
        /// </remarks>
        [XmlEnum("44")]
        PppSetup = 44,

        /// <summary>
        /// A profile stores rows of captured object values. Its capture list defines the columns, while capture and sorting settings control how rows are collected and retained.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 7 (0x07).
        /// </remarks>
        [XmlEnum("7")]
        ProfileGeneric = 7,

        /// <summary>
        /// A register holds a measurement together with its scale and physical unit. The scale tells a reader how to convert the stored number into the displayed engineering value.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 3 (0x03).
        /// </remarks>
        [XmlEnum("3")]
        Register = 3,

        /// <summary>
        /// Register activation selects which registers in an assigned group are active. Named masks allow different subsets to be selected without rebuilding the group.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 6 (0x06).
        /// </remarks>
        [XmlEnum("6")]
        RegisterActivation = 6,

        /// <summary>
        /// A register monitor compares a selected measurement with one or more thresholds. It associates upward and downward crossings with script actions.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 21 (0x15).
        /// </remarks>
        [XmlEnum("21")]
        RegisterMonitor = 21,

        /// <summary>
        /// Disconnect control represents a supply switch and the rules governing disconnection and reconnection. It distinguishes the physical output from the control state.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 70 (0x46).
        /// </remarks>
        [XmlEnum("70")]
        DisconnectControl = 70,

        /// <summary>
        /// A limiter watches a measurement against a threshold and can trigger actions after a sustained crossing. It supports normal and emergency operating limits.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 71 (0x47).
        /// </remarks>
        [XmlEnum("71")]
        Limiter = 71,

        /// <summary>
        /// Represents an M-Bus device read by a DLMS meter or gateway. It links the communication port, selected data records and identity of the attached device.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 72 (0x48).
        /// </remarks>
        [XmlEnum("72")]
        MBusClient = 72,

        /// <summary>
        /// Compact data stores captured values in a compact binary representation. A template describes the data types so a reader can decode the buffer without repeated type information.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 62 (0x3E).
        /// </remarks>
        [XmlEnum("62")]
        CompactData = 62,


        /// <summary>
        /// A parameter monitor records a change to one of a configured set of attributes. It provides the changed parameter and the time of that change.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 65 (0x41).
        /// </remarks>
        [XmlEnum("65")]
        ParameterMonitor = 65,

        /// <summary>
        /// Configures the device and group addressing used by a wireless mode Q communication channel.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 73 (0x49).
        /// </remarks>
        [XmlEnum("73")]
        WirelessModeQchannel = 73,

        /// <summary>
        /// Sets the communication speed of a wired M-Bus port acting as the master.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 74 (0x4A).
        /// </remarks>
        [XmlEnum("74")]
        MBusMasterPortSetup = 74,

        /// <summary>
        /// Configures an M-Bus port through which a device provides its DLMS server. It includes addressing, packet size and listening periods.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 76 (0x4C).
        /// </remarks>
        [XmlEnum("76")]
        MBusPortSetup = 76,

        /// <summary>
        /// Shows the health and traffic statistics of an M-Bus communication link.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 77 (0x4D).
        /// </remarks>
        [XmlEnum("77")]
        MBusDiagnostic = 77,

        /// <summary>
        /// Shows the addresses assigned when a service node registers with a base node on a power line network.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 80 (0x50).
        /// </remarks>
        [XmlEnum("80")]
        LlcSscsSetup = 80,

        /// <summary>
        /// Records corrupted bursts and queue overflows in the PRIME physical layer.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 81 (0x51).
        /// </remarks>
        [XmlEnum("81")]
        PrimeNbOfdmPlcPhysicalLayerCounters = 81,

        /// <summary>
        /// Configures how a PRIME node discovers switches, advertises beacons and retries link control messages.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 82 (0x52).
        /// </remarks>
        [XmlEnum("82")]
        PrimeNbOfdmPlcMacSetup = 82,

        /// <summary>
        /// Shows a PRIME node's assigned identities, network role and current beacon arrangement.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 83 (0x53).
        /// </remarks>
        [XmlEnum("83")]
        PrimeNbOfdmPlcMacFunctionalParameters = 83,

        /// <summary>
        /// Records successful traffic and channel access problems in the PRIME link layer.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 84 (0x54).
        /// </remarks>
        [XmlEnum("84")]
        PrimeNbOfdmPlcMacCounters = 84,

        /// <summary>
        /// Shows the tables used to manage PRIME multicast, forwarding and active communications.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 85 (0x55).
        /// </remarks>
        [XmlEnum("85")]
        PrimeNbOfdmPlcMacNetworkAdministrationData = 85,

        /// <summary>
        /// Identifies the vendor, product and firmware of a PRIME power line communication implementation.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 86 (0x56).
        /// </remarks>
        [XmlEnum("86")]
        PrimeNbOfdmPlcApplicationsIdentification = 86,

        /// <summary>
        /// RegisterTable stores identical attributes of objects, in a selected collection of objects. All the objects in the collection need to be of the same type. Also, the value in value groups A to D and F in their logical name = OBIS identification code needs to be identical. Clause 5 determines the possible values in value group E, as a table, where header = the common part, and each cell = a possible E value, of the OBIS code.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 61 (0x3D).
        /// </remarks>
        [XmlEnum("61")]
        RegisterTable = 61,

        /// <summary>
        /// This object configures time synchronization with an NTP server. It defines the server endpoint and any authentication needed to trust its time responses.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 100 (0x64).
        /// </remarks>
        [XmlEnum("100")]
        NtpSetup = 100,

        /// <summary>
        /// Configure a ZigBee PRO device with information necessary to create or join the network.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 101 (0x65).
        /// </remarks>
        [XmlEnum("101")]
        ZigBeeSasStartup = 101,

        /// <summary>
        /// Configure the behaviour of a ZigBee PRO device on joining or loss of connection to the network.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 102 (0x66).
        /// </remarks>
        [XmlEnum("102")]
        ZigBeeSasJoin = 102,

        /// <summary>
        /// Configure the fragmentation feature of ZigBee PRO transport layer.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 103 (0x67).
        /// </remarks>
        [XmlEnum("103")]
        ZigBeeSasApsFragmentation = 103,

        /// <summary>
        /// Configures and controls a ZigBee network.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 104 (0x68).
        /// </remarks>
        [XmlEnum("104")]
        ZigBeeNetworkControl = 104,

        /// <summary>
        /// Data protection applies security to a selected group of object attributes. It allows those values to be exchanged as a protected payload.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 30 (0x1E).
        /// </remarks>
        [XmlEnum("30")]
        DataProtection = 30,

        /// <summary>
        /// An account brings together the credit balances, charges and payment settings used to manage a supply contract. It provides an overall view of the money available and the debts linked to that account.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 111 (0x6F).
        /// </remarks>
        [XmlEnum("111")]
        Account = 111,

        /// <summary>
        /// A credit object represents one source of spendable credit, such as purchased credit, emergency credit or an allowance. Its settings control when that credit can be selected and used.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 112 (0x70).
        /// </remarks>
        [XmlEnum("112")]
        Credit = 112,

        /// <summary>
        /// A charge defines how money is collected for consumption, elapsed time or a payment event. It holds the pricing settings and tracks the amounts collected.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 113 (0x71).
        /// </remarks>
        [XmlEnum("113")]
        Charge = 113,

        /// <summary>
        /// A token gateway receives and processes tokens for a payment application. It reports the received token, its origin and the processing result.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 115 (0x73).
        /// </remarks>
        [XmlEnum("115")]
        TokenGateway = 115,

        /// <summary>
        /// This object exposes the identity and key management settings of a meter that accepts STS payment tokens. It helps a payment system select tokens compatible with that meter.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 116 (0x74).
        /// </remarks>
        [XmlEnum("116")]
        IEC6205541Attributes = 116,

        /// <summary>
        /// An array manager provides a common way to access and maintain arrays stored in other objects. Each managed array is assigned a small identifier.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 123 (0x7B).
        /// </remarks>
        [XmlEnum("123")]
        ArrayManager = 123,

        /// <summary>
        /// SAP assignment maps server service access points to logical device names. This helps a client identify the logical devices available through a physical device.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 17 (0x11).
        /// </remarks>
        [XmlEnum("17")]
        SapAssignment = 17,

        /// <summary>
        /// This object manages downloading and activating a software or firmware image in a meter. It exposes block transfer progress separately from image verification and activation.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 18 (0x12).
        /// </remarks>
        [XmlEnum("18")]
        ImageTransfer = 18,

        /// <summary>
        /// A schedule contains individual entries that run scripts at specified times under weekday, date-range and special-day conditions. Each entry can be enabled independently.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 10 (0x0A).
        /// </remarks>
        [XmlEnum("10")]
        Schedule = 10,

        /// <summary>
        /// A script table stores named sequences of operations on other objects. Schedules, monitors and other controls can refer to a script by its selector.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 9 (0x09).
        /// </remarks>
        [XmlEnum("9")]
        ScriptTable = 9,

        /// <summary>
        /// To determine the SMTP protocol settings, use the SmtpSetup object.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 46 (0x2E).
        /// </remarks>
        [XmlEnum("46")]
        SmtpSetup = 46,

        /// <summary>
        /// A special days table assigns day identifiers to calendar dates. Calendar and schedule objects can use these identifiers to apply exceptions to the normal weekday program.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 11 (0x0B).
        /// </remarks>
        [XmlEnum("11")]
        SpecialDaysTable = 11,

        /// <summary>
        /// This object explains the bits in a meter status word by linking them to entries in a status reference table. It separates the current status value from the meaning of each bit.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 63 (0x3F).
        /// </remarks>
        [XmlEnum("63")]
        StatusMapping = 63,

        /// <summary>
        /// This object manages application communication protection for one or more associations. It identifies the required security policy, cryptographic suite and communicating systems.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 64 (0x40).
        /// </remarks>
        [XmlEnum("64")]
        SecuritySetup = 64,

        /// <summary>
        /// This object configures the transport endpoint used for meter communication over an IP network. It links the listening port to IP settings and defines connection limits.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 41 (0x29).
        /// </remarks>
        [XmlEnum("41")]
        TcpUdpSetup = 41,

        /// <summary>
        /// Utility tables exposes a table identified by a table number as a sequence of bytes. The meaning of those bytes belongs to the table format used by the device.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 26 (0x1A).
        /// </remarks>
        [XmlEnum("26")]
        UtilityTables = 26,

        /// <summary>
        /// Configures the radio frequency signalling used over the power line and the device's link layer addressing and repeater behaviour.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 50 (0x32).
        /// </remarks>
        [XmlEnum("50")]
        SFSKPhyMacSetUp = 50,

        /// <summary>
        /// Identifies the initiator currently responsible for an S-FSK server on a power line network.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 51 (0x33).
        /// </remarks>
        [XmlEnum("51")]
        SFSKActiveInitiator = 51,

        /// <summary>
        /// Configures when an S-FSK device selects an initiator or abandons an inactive or invalid connection.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 52 (0x34).
        /// </remarks>
        [XmlEnum("52")]
        SFSKMacSynchronizationTimeouts = 52,

        /// <summary>
        /// Records synchronisation history, repeated traffic and frame integrity results on an S-FSK network.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 53 (0x35).
        /// </remarks>
        [XmlEnum("53")]
        SFSKMacCounters = 53,

        /// <summary>
        /// IEC 61334-4-32 LLC setup
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 55 (0x37).
        /// </remarks>
        [XmlEnum("55")]
        Iec61334_4_32LlcSetup = 55,

        /// <summary>
        /// Lists S-FSK systems that have reported their presence and are still waiting to be registered.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 56 (0x38).
        /// </remarks>
        [XmlEnum("56")]
        SFSKReportingSystemList = 56,

        /// <summary>
        /// Configures the ISO/IEC 8802-2 LLC Type 1 layer.
        /// </summary>
        [XmlEnum("57")]
        Iec8802LlcType1Setup = 57,

        /// <summary>
        /// Configures the ISO/IEC 8802-2 LLC Type 2 layer.
        /// </summary>
        [XmlEnum("58")]
        Iec8802LlcType2Setup = 58,

        /// <summary>
        /// Configures the ISO/IEC 8802-2 LLC Type 3 layer.
        /// </summary>
        [XmlEnum("59")]
        Iec8802LlcType3Setup = 59,

        /// <summary>
        /// An arbitrator resolves competing requests for a set of actions. Permissions and priorities determine which requested action is selected.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 68 (0x44).
        /// </remarks>
        [XmlEnum("68")]
        Arbitrator = 68,

        /// <summary>
        /// Records traffic and communication problems at the G3 power line link layer. Comparing readings over time helps reveal congestion or poor links.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 90 (0x5A).
        /// </remarks>
        [XmlEnum("90")]
        G3PlcMacLayerCounters = 90,

        /// <summary>
        /// Configures addressing, security and access to the shared power line channel for a G3 modem. Neighbour information helps the modem choose suitable transmission settings.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 91 (0x5B).
        /// </remarks>
        [XmlEnum("91")]
        G3PlcMacSetup = 91,

        /// <summary>
        /// Controls how IPv6 traffic is carried and routed over a G3 power line network. It includes route discovery, network membership and link security settings.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 92 (0x5C).
        /// </remarks>
        [XmlEnum("92")]
        G3Plc6LoWPan = 92,

        /// <summary>
        /// Function control groups device features into named functional blocks that can be enabled or disabled together. A block can refer to several objects.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 122 (0x7A).
        /// </remarks>
        [XmlEnum("122")]
        FunctionControl = 122,

        /// <summary>
        /// This object protects a communication port by blocking access after repeated failed attempts. It also records failures and shows whether the port is currently locked.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 124 (0x7C).
        /// </remarks>
        [XmlEnum("124")]
        CommunicationPortProtection = 124,

        /// <summary>
        /// This object reports LTE network timers and radio service quality.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 151 (0x97).
        /// </remarks>
        [XmlEnum("151")]
        LteMonitoring = 151,

        /// <summary>
        /// This object configures the CoAP layer used to carry meter communication over UDP. It controls acknowledgements, retries, message concurrency and wrapper details.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 152 (0x98).
        /// </remarks>
        [XmlEnum("152")]
        CoAPSetup = 152,

        /// <summary>
        /// This object reports activity and problems in the meter's CoAP communication layers. Its counters help distinguish message delivery problems from request handling or block transfer failures.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 153 (0x99).
        /// </remarks>
        [XmlEnum("153")]
        CoAPDiagnostic = 153,

        /// <summary>
        /// G3-PLC Hybrid RF MAC layer counters.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 160 (0xA0).
        /// </remarks>
        [XmlEnum("160")]
        G3PlcHybridRfMacLayerCounters = 160,

        /// <summary>
        /// G3-PLC Hybrid RF MAC setup.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 161 (0xA1).
        /// </remarks>
        [XmlEnum("161")]
        G3PlcHybridRfMacSetup = 161,

        /// <summary>
        /// G3-PLC Hybrid 6LoWPAN adaptation layer setup.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 162 (0xA2).
        /// </remarks>
        [XmlEnum("162")]
        G3PlcHybrid6LoWPANAdaptationLayerSetup = 162,

        /// <summary>
        /// A tariff plan holds a tariff-switching program with its activation settings. The plan describes the periods and day rules used by the supported device tariff scheme.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 8192 (0x2000).
        /// </remarks>
        [XmlEnum("8192")]
        TariffPlan = 8192,

        /// <summary>
        /// Captures waveform samples around a trigger with timing and scaling information.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 66.
        /// </remarks>
        [XmlEnum("66")]
        MeasurementDataMonitoring = 66,

        /// <summary>
        /// Exposes a sensor's identity, raw and processed measurements, thresholds and script actions.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 67.
        /// </remarks>
        [XmlEnum("67")]
        SensorManager = 67,

        /// <summary>
        /// Configures the Wi-SUN network interface.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 95.
        /// </remarks>
        [XmlEnum("95")]
        WiSunSetup = 95,

        /// <summary>
        /// Reports Wi-SUN network identity and communication state.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 96.
        /// </remarks>
        [XmlEnum("96")]
        WiSunDiagnostic = 96,

        /// <summary>
        /// Reports the RPL instance, DODAG identity, rank and routing configuration.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 97.
        /// </remarks>
        [XmlEnum("97")]
        RplDiagnostic = 97,

        /// <summary>
        /// Exposes multicast protocol forwarding controls and Trickle timer parameters.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 98.
        /// </remarks>
        [XmlEnum("98")]
        MplDiagnostic = 98,

        /// <summary>
        /// Configures the ZigBee tunnel carrying DLMS communication.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 105.
        /// </remarks>
        [XmlEnum("105")]
        ZigBeeTunnelSetup = 105,

        /// <summary>
        /// Configures static context header compression for LPWAN communication.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 126.
        /// </remarks>
        [XmlEnum("126")]
        SchcLpwanSetup = 126,

        /// <summary>
        /// Reports SCHC LPWAN transmission and reception state.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 127.
        /// </remarks>
        [XmlEnum("127")]
        SchcLpwanDiagnostic = 127,

        /// <summary>
        /// Configures the LoRaWAN network interface.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 128.
        /// </remarks>
        [XmlEnum("128")]
        LoRaWanSetup = 128,

        /// <summary>
        /// Reports LoRaWAN network and radio diagnostics.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 129.
        /// </remarks>
        [XmlEnum("129")]
        LoRaWanDiagnostic = 129,

        /// <summary>
        /// Identifies an ISO/IEC 14908 network device.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 130.
        /// </remarks>
        [XmlEnum("130")]
        IsoIec14908Identification = 130,

        /// <summary>
        /// Configures ISO/IEC 14908 communication parameters.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 131.
        /// </remarks>
        [XmlEnum("131")]
        IsoIec14908ProtocolSetup = 131,

        /// <summary>
        /// Reports ISO/IEC 14908 protocol status.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 132.
        /// </remarks>
        [XmlEnum("132")]
        IsoIec14908Status = 132,

        /// <summary>
        /// Reports ISO/IEC 14908 communication diagnostics.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 133.
        /// </remarks>
        [XmlEnum("133")]
        IsoIec14908Diagnostic = 133,

        /// <summary>
        /// Configures the high-speed PLC MAC layer.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 140.
        /// </remarks>
        [XmlEnum("140")]
        HsplcMacSetup = 140,

        /// <summary>
        /// Configures high-speed PLC channel access.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 141.
        /// </remarks>
        [XmlEnum("141")]
        HsplcCpasSetup = 141,

        /// <summary>
        /// Configures the high-speed PLC IP service-specific adaptation sublayer.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 142.
        /// </remarks>
        [XmlEnum("142")]
        HsplcIpSsasSetup = 142,

        /// <summary>
        /// Configures the high-speed PLC HDLC service-specific adaptation sublayer.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 143.
        /// </remarks>
        [XmlEnum("143")]
        HsplcHdlcSsasSetup = 143,

        /// <summary>
        /// Exposes an attestation token and the request used to obtain evidence.
        /// </summary>
        /// <remarks>
        /// COSEM class identifier: 170.
        /// </remarks>
        [XmlEnum("170")]
        Attestation = 170,
    }
}
