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

using Gurux.DLMS.Internal;
using Gurux.DLMS.Plc;
using Gurux.DLMS.Plc.Enums;
using System;
using System.Collections.Generic;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS
{
    /// <summary>
    /// PLC communication settings.
    /// </summary>
    public class GXPlcSettings
    {
        byte[] _systemTitle;
        private GXDLMSSettings settings;

        /// <summary>
        /// Initial credit (IC) tells how many times the frame must be repeated. Maximum value is 7.
        /// </summary>
        public byte InitialCredit
        {
            get;
            set;
        }

        /// <summary>
        /// The current credit (CC) initial value equal to IC and automatically decremented by the MAC layer after each repetition.
        /// Maximum value is 7.
        /// </summary>
        public byte CurrentCredit
        {
            get;
            set;
        }

        /// <summary>
        /// Delta credit (DC) is used by the system management application entity
        /// (SMAE) of the Client for credit management, while it has no meaning for a Server or a REPEATER.
        /// It represents the difference(IC-CC) of the last communication originated by the system identified by the DA address to the system identified by the SA address.
        ///  Maximum value is 3.
        /// </summary>
        public byte DeltaCredit
        {
            get;
            set;
        }

        /// <summary>
        /// IEC 61334-4-32 LLC uses 6 bytes long system title. IEC 61334-5-1 uses 8 bytes long system title so we can use the default one.
        /// </summary>
        public byte[] SystemTitle
        {
            get
            {
                if (settings != null && settings.InterfaceType != Enums.InterfaceType.Plc && settings.Cipher != null)
                {
                    return settings.Cipher.SystemTitle;
                }
                return _systemTitle;
            }
            set
            {
                if (settings != null && settings.InterfaceType != Enums.InterfaceType.Plc && settings.Cipher != null)
                {
                    settings.Cipher.SystemTitle = value;
                }
                _systemTitle = value;
            }
        }

        /// <summary>
        /// Source MAC address.
        /// </summary>
        public UInt16 MacSourceAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Destination MAC address.
        /// </summary>
        public UInt16 MacDestinationAddress
        {
            get;
            set;
        }

        /// <summary>
        /// Response probability.
        /// </summary>
        public byte ResponseProbability
        {
            get;
            set;
        }

        /// <summary>
        /// Allowed time slots.
        /// </summary>
        public UInt16 AllowedTimeSlots
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the client system title retained by the server.
        /// </summary>
        public byte[] ClientSystemTitle
        {
            get;
            set;
        }

        /// <summary>
        /// Set default values.
        /// </summary>
        public void Reset()
        {
            InitialCredit = 7;
            CurrentCredit = 7;
            DeltaCredit = 0;
            //New device addresses are used.
            if (settings.InterfaceType == Enums.InterfaceType.Plc)
            {
                if (settings.IsServer)
                {
                    MacSourceAddress = (UInt16)PlcSourceAddress.New;
                    MacDestinationAddress = (UInt16)PlcSourceAddress.Initiator;
                }
                else
                {
                    MacSourceAddress = (UInt16)PlcSourceAddress.Initiator;
                    MacDestinationAddress = (UInt16)PlcDestinationAddress.AllPhysical;
                }
            }
            else
            {
                if (settings.IsServer)
                {
                    MacSourceAddress = (UInt16)PlcSourceAddress.New;
                    MacDestinationAddress = (UInt16)PlcHdlcSourceAddress.Initiator;
                }
                else
                {
                    MacSourceAddress = (UInt16)PlcHdlcSourceAddress.Initiator;
                    MacDestinationAddress = (UInt16)PlcDestinationAddress.AllPhysical;
                }
            }
            ResponseProbability = 100;
            if (settings.InterfaceType == Enums.InterfaceType.Plc)
            {
                AllowedTimeSlots = 10;
            }
            else
            {
                AllowedTimeSlots = 0x14;
            }
        }

        /// <summary>
        /// Initializes PLC settings for the supplied DLMS connection and applies the default values.
        /// </summary>
        /// <param name="s">The DLMS connection that owns these PLC settings.</param>
        internal GXPlcSettings(GXDLMSSettings s)
        {
            settings = s;
            Reset();
        }

        /// <summary>
        /// Builds a PLC discovery request using the configured discovery parameters.
        /// </summary>
        /// <returns>Generated bytes.</returns>
        public byte[] DiscoverRequest()
        {
            GXByteBuffer bb = new GXByteBuffer();
            if (settings.InterfaceType != Enums.InterfaceType.Plc &&
                settings.InterfaceType != Enums.InterfaceType.PlcHdlc)
            {
                throw new ArgumentOutOfRangeException("Invalid interface type.");
            }
            if (settings.InterfaceType == Enums.InterfaceType.PlcHdlc)
            {
                bb.Set(GXCommon.LLCSendBytes);
            }
            bb.SetUInt8((byte)Command.DiscoverRequest);
            bb.SetUInt8(ResponseProbability);
            bb.SetUInt16(AllowedTimeSlots);
            //DiscoverReport initial credit
            bb.SetUInt8(0);
            // IC Equal credit
            bb.SetUInt8(0);
            int val = 0;
            int clientAddress = settings.ClientAddress;
            int serverAddress = settings.ServerAddress;
            UInt16 da = settings.Plc.MacDestinationAddress;
            UInt16 sa = settings.Plc.MacSourceAddress;
            try
            {
                //10.4.6.4 Source and destination APs and addresses of CI-PDUs
                //Client address is No-station in discoverReport.
                if (settings.InterfaceType == Enums.InterfaceType.PlcHdlc)
                {
                    settings.Plc.InitialCredit = 0;
                    settings.Plc.CurrentCredit = 0;
                    settings.Plc.MacSourceAddress = 0xC01;
                    settings.Plc.MacDestinationAddress = 0xFFF;
                    settings.ClientAddress = 0x66;
                    // All-station
                    settings.ServerAddress = 0x33FF;
                }
                else
                {
                    val = settings.Plc.InitialCredit << 5;
                    val |= settings.Plc.CurrentCredit << 2;
                    val |= settings.Plc.DeltaCredit & 0x3;
                    settings.Plc.MacSourceAddress = 0xC00;
                    settings.ClientAddress = 1;
                    settings.ServerAddress = 0;
                }
                return GXDLMS.GetMacFrame(settings, 0x13, (byte)val, bb);
            }
            finally
            {
                settings.ClientAddress = clientAddress;
                settings.ServerAddress = serverAddress;
                settings.Plc.MacDestinationAddress = da;
                settings.Plc.MacSourceAddress = sa;
            }
        }

        /// <summary>
        /// Builds a PLC discovery report for the supplied system title.
        /// </summary>
        /// <param name="systemTitle">System title</param>
        /// <param name="newMeter">Is this a new meter.</param>
        /// <returns>Generated bytes.</returns>
        public byte[] DiscoverReport(byte[] systemTitle, bool newMeter)
        {
            GXByteBuffer bb = new GXByteBuffer();
            if (settings.InterfaceType != Enums.InterfaceType.Plc &&
                settings.InterfaceType != Enums.InterfaceType.PlcHdlc)
            {
                throw new ArgumentOutOfRangeException("Invalid interface type.");
            }
            byte alarmDescription;
            if (settings.InterfaceType == Enums.InterfaceType.Plc)
            {
                alarmDescription = (byte)(newMeter ? 1 : 0x82);
            }
            else
            {
                alarmDescription = 0;
            }
            if (settings.InterfaceType == Enums.InterfaceType.PlcHdlc)
            {
                bb.Set(GXCommon.LLCReplyBytes);
            }
            bb.SetUInt8((byte)Command.DiscoverReport);
            bb.SetUInt8(1);
            bb.Set(systemTitle);
            if (alarmDescription != 0)
            {
                bb.SetUInt8(1);
            }
            bb.SetUInt8(alarmDescription);
            int clientAddress = settings.ClientAddress;
            int serverAddress = settings.ServerAddress;
            UInt16 macSourceAddress = settings.Plc.MacSourceAddress;
            UInt16 macTargetAddress = settings.Plc.MacDestinationAddress;
            try
            {
                //10.4.6.4 Source and destination APs and addresses of CI-PDUs
                //Client address is No-station in discoverReport.
                if (settings.InterfaceType == Enums.InterfaceType.PlcHdlc)
                {
                    settings.Plc.MacDestinationAddress = (UInt16) PlcHdlcSourceAddress.Initiator;
                }
                else
                {
                    settings.ClientAddress = 0;
                    settings.ServerAddress = 0xFD;
                }
                return GXDLMS.GetMacFrame(settings, 0x13, 0, bb);
            }
            finally
            {
                settings.ClientAddress = clientAddress;
                settings.ServerAddress = serverAddress;
                settings.Plc.MacSourceAddress = macSourceAddress;
                settings.Plc.MacDestinationAddress = macTargetAddress;
            }
        }

        /// <summary>
        /// Decodes the reported meters from a PLC discovery response.
        /// </summary>
        /// <param name="value">The received payload buffer, positioned at the first field to decode.</param>
        /// <returns>The discovered meters, including their system titles, MAC addresses, and any reported alarm descriptors.</returns>
        /// <param name="sa">The source MAC address.</param>
        /// <param name="da">The destination MAC address.</param>
        public List<GXDLMSPlcMeterInfo> ParseDiscover(GXByteBuffer value, UInt16 sa, UInt16 da)
        {
            List<GXDLMSPlcMeterInfo> list = new List<GXDLMSPlcMeterInfo>();
            byte count = value.GetUInt8();
            for (int pos = 0; pos != count; ++pos)
            {
                GXDLMSPlcMeterInfo info = new GXDLMSPlcMeterInfo();
                info.SourceAddress = sa;
                info.DestinationAddress = da;
                //Get System title.
                if (settings.InterfaceType == Enums.InterfaceType.PlcHdlc)
                {
                    info.SystemTitle = new byte[8];
                }
                else
                {
                    info.SystemTitle = new byte[6];
                }
                value.Get(info.SystemTitle);
                // Alarm descriptor of the reporting system.
                // Alarm-Descriptor presence flag
                if (value.GetUInt8() != 0)
                {
                    //Alarm-Descriptor
                    info.AlarmDescriptor = value.GetUInt8();
                }
                list.Add(info);
            }
            return list;
        }

        /// <summary>
        /// Builds a registration request associating a meter system title with the configured source MAC address.
        /// </summary>
        /// <param name="initiatorSystemTitle">The active initiator system title.</param>
        /// <param name="systemTitle">The system title.</param>
        /// <returns>Generated bytes.</returns>
        public byte[] RegisterRequest(byte[] initiatorSystemTitle, byte[] systemTitle)
        {
            GXByteBuffer bb = new GXByteBuffer();
            //Control byte.
            bb.SetUInt8((byte)Command.RegisterRequest);
            bb.Set(initiatorSystemTitle);
            //LEN
            bb.SetUInt8(0x1);
            bb.Set(systemTitle);
            //MAC address.
            bb.SetUInt16(MacSourceAddress);
            int val = settings.Plc.InitialCredit << 5;
            val |= settings.Plc.CurrentCredit << 2;
            val |= settings.Plc.DeltaCredit & 0x3;

            int clientAddress = settings.ClientAddress;
            int serverAddress = settings.ServerAddress;
            UInt16 macSourceAddress = settings.Plc.MacSourceAddress;
            UInt16 macTargetAddress = settings.Plc.MacDestinationAddress;
            try
            {
                //10.4.6.4 Source and destination APs and addresses of CI-PDUs
                //Client address is No-station in discoverReport.
                if (settings.InterfaceType == Enums.InterfaceType.PlcHdlc)
                {
                    settings.Plc.InitialCredit = 0;
                    settings.Plc.CurrentCredit = 0;
                    settings.Plc.MacSourceAddress = 0xC01;
                    settings.Plc.MacDestinationAddress = 0xFFF;
                    settings.ClientAddress = 0x66;
                    // All-station
                    settings.ServerAddress = 0x33FF;

                }
                else
                {
                    settings.ClientAddress = 1;
                    settings.ServerAddress = 0;
                    settings.Plc.MacSourceAddress = 0xC00;
                    settings.Plc.MacDestinationAddress = 0xFFF;
                }
                return GXDLMS.GetMacFrame(settings, 0x13, (byte)val, bb);
            }
            finally
            {
                settings.ClientAddress = clientAddress;
                settings.ServerAddress = serverAddress;
                settings.Plc.MacSourceAddress = macSourceAddress;
                settings.Plc.MacDestinationAddress = macTargetAddress;
            }
        }

        /// <summary>
        /// Decodes a registration request and updates the system title and source MAC address for each registered entry.
        /// </summary>
        /// <param name="value">The received payload buffer, positioned at the first field to decode.</param>
        public void ParseRegisterRequest(GXByteBuffer value)
        {
            //Get System title.
            byte[] st;
            if (settings.InterfaceType == Enums.InterfaceType.PlcHdlc)
            {
                st = new byte[8];
            }
            else
            {
                st = new byte[6];
            }
            value.Get(st);
            byte count = value.GetUInt8();
            for (int pos = 0; pos != count; ++pos)
            {
                //Get System title.
                if (settings.InterfaceType == Enums.InterfaceType.PlcHdlc)
                {
                    st = new byte[8];
                }
                else
                {
                    st = new byte[6];
                }
                value.Get(st);
                SystemTitle = st;
                //MAC address.
                MacSourceAddress = value.GetUInt16();
            }
        }

        /// <summary>
        /// Decodes the response probability, time slots, and credits from a discovery request.
        /// </summary>
        /// <param name="value">The received payload buffer, positioned at the first field to decode.</param>
        /// <returns>The decoded PLC discovery parameters.</returns>
        public GXDLMSPlcRegister ParseDiscoverRequest(GXByteBuffer value)
        {
            GXDLMSPlcRegister ret = new GXDLMSPlcRegister();
            ret.ResponseProbability = value.GetUInt8();
            ret.AllowedTimeSlots = value.GetUInt16();
            ret.DiscoverReportInitialCredit = value.GetUInt8();
            ret.ICEqualCredit = value.GetUInt8();
            return ret;
        }

        /// <summary>
        /// Builds a PLC ping request for the supplied system title.
        /// </summary>
        /// <returns>Generated bytes.</returns>
        /// <param name="systemTitle">The system title.</param>
        public byte[] PingRequest(byte[] systemTitle)
        {
            GXByteBuffer bb = new GXByteBuffer();
            //Control byte.
            bb.SetUInt8((byte)Command.PingRequest);
            bb.Set(systemTitle);
            return GXDLMS.GetMacFrame(settings, 0x13, 0, bb);
        }

        /// <summary>
        /// Extracts the six-byte destination system title from a PLC ping response.
        /// </summary>
        /// <param name="value">Received data.</param>
        /// <returns>The destination system title from the ping response.</returns>
        public byte[] ParsePing(GXByteBuffer value)
        {
            return value.SubArray(1, 6);
        }

        /// <summary>
        /// Builds a PLC repeater call request.
        /// </summary>
        /// <returns>Generated bytes.</returns>
        public byte[] RepeaterCallRequest()
        {
            GXByteBuffer bb = new GXByteBuffer();
            //Control byte.
            bb.SetUInt8((byte)Command.RepeatCallRequest);
            //MaxAdrMac.
            bb.SetUInt16(0x63);
            //Nb_Tslot_For_New
            bb.SetUInt8(0);
            //Reception-Threshold default value
            bb.SetUInt8(0);
            return GXDLMS.GetMacFrame(settings, 0x13, 0xFC, bb);
        }
    }
}