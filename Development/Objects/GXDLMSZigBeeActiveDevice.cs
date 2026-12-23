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
using Gurux.DLMS.Enums;
namespace Gurux.DLMS.Objects
{

    /// <summary>Fourteen-field ZigBee active device diagnostic record.</summary>
    public class GXDLMSZigBeeActiveDevice
    {

        /// <summary>Eight-octet device MAC address.</summary>
        public byte[] MacAddress { get; set; } = new byte[8];

        /// <summary>Eight-bit authorization and activity status.</summary>
        public GXBitString Status { get; set; } = new GXBitString("00000000");

        /// <summary>Maximum RSSI during the previous day.</summary>
        public sbyte MaxRssi { get; set; } = 0;

        /// <summary>Average RSSI during the previous day.</summary>
        public sbyte AverageRssi { get; set; } = 0;

        /// <summary>Minimum RSSI during the previous day.</summary>
        public sbyte MinRssi { get; set; } = 0;

        /// <summary>Maximum link quality during the previous day.</summary>
        public byte MaxLqi { get; set; } = 0;

        /// <summary>Average link quality during the previous day.</summary>
        public byte AverageLqi { get; set; } = 0;

        /// <summary>Minimum link quality during the previous day.</summary>
        public byte MinLqi { get; set; } = 0;

        /// <summary>Date and time of the last device communication.</summary>
        public GXDateTime LastCommunication { get; set; } = new GXDateTime();

        /// <summary>Routing hop count.</summary>
        public byte NumberOfHops { get; set; } = 0;

        /// <summary>Failed transmission count.</summary>
        public byte TransmissionFailures { get; set; } = 0;

        /// <summary>Successful transmission count.</summary>
        public byte TransmissionSuccesses { get; set; } = 0;

        /// <summary>ZigBee application version.</summary>
        public byte ApplicationVersion { get; set; } = 0;

        /// <summary>ZigBee stack version.</summary>
        public byte StackVersion { get; set; } = 0;

        /// <summary>Builds the normative active_device structure.</summary>
        /// <returns>Typed fields in their wire order.</returns>
        internal GXStructure ToStructure()
        {
            return [MacAddress, Status, MaxRssi, AverageRssi, MinRssi, MaxLqi, AverageLqi, MinLqi, DateTimeBytes(), NumberOfHops, TransmissionFailures, TransmissionSuccesses, ApplicationVersion, StackVersion];
        }

        /// <summary>Encodes last communication using COSEM date-time octets.</summary>
        /// <returns>Twelve date-time octets.</returns>
        private byte[] DateTimeBytes()
        {
            GXByteBuffer data = new();
            Gurux.DLMS.Internal.GXCommon.SetData(null, data, DataType.OctetString, LastCommunication);
            byte[] result = new byte[12];
            Array.Copy(data.Array(), 2, result, 0, 12);
            return result;
        }

        /// <summary>Decodes a COSEM active device structure.</summary>
        /// <param name="value">Fourteen decoded fields.</param>
        /// <returns>A typed active device diagnostic record.</returns>
        internal static GXDLMSZigBeeActiveDevice FromStructure(object value)
        {
            IList<object> fields = (IList<object>)value;
            return new GXDLMSZigBeeActiveDevice
            {
                MacAddress = (byte[])fields[0],
                Status = fields[1] is GXBitString bits ? bits : new GXBitString(Convert.ToString(fields[1])),
                MaxRssi = Convert.ToSByte(fields[2]),
                AverageRssi = Convert.ToSByte(fields[3]),
                MinRssi = Convert.ToSByte(fields[4]),
                MaxLqi = Convert.ToByte(fields[5]),
                AverageLqi = Convert.ToByte(fields[6]),
                MinLqi = Convert.ToByte(fields[7]),
                LastCommunication = (GXDateTime)GXDLMSClient.ChangeType((byte[])fields[8], DataType.DateTime, false),
                NumberOfHops = Convert.ToByte(fields[9]),
                TransmissionFailures = Convert.ToByte(fields[10]),
                TransmissionSuccesses = Convert.ToByte(fields[11]),
                ApplicationVersion = Convert.ToByte(fields[12]),
                StackVersion = Convert.ToByte(fields[13]),
            };
        }
    }
}
