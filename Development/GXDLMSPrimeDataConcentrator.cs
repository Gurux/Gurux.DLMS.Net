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

using Gurux.DLMS.Enums;
using System;

namespace Gurux.DLMS
{
    /// <summary>
    /// Stores addressing and connection information for communicating through a PRIME data concentrator.
    /// </summary>
    public class GXDLMSPrimeDataConcentrator
    {
        /// <summary>
        /// Initializes a new instance of <see cref="GXDLMSPrimeDataConcentrator"/> with default values.
        /// </summary>
        public GXDLMSPrimeDataConcentrator()
        {
        }

        /// <summary>
        /// Notification message type.
        /// </summary>
        public PrimeDcMsgType Type
        {
            get;
            set;
        }

        /// <summary>
        /// Device identifier that will be used to address the device this
        /// notification refers to, both in custom messages and in the
        /// standard DLMS/TCP communications.
        /// </summary>
        public UInt16 DeviceID
        {
            get;
            set;
        }

        /// <summary>
        /// Flags with the capabilities of the device.
        /// </summary>
        public UInt16 Capabilities
        {
            get;
            set;
        }

        /// <summary>
        /// DLMS Identifier of the reported device.
        /// </summary>
        public byte[] DlmsId
        {
            get;
            set;
        }

        /// <summary>
        /// EUI48 of the reported device.
        /// </summary>
        public byte[] Eui48
        {
            get;
            set;
        }

        /// <summary>
        /// Returns the XML representation of the data concentrator message.
        /// </summary>
        /// <returns>String representation of the value.</returns>
        public override string ToString()
        {
            GXByteBuffer bb = new GXByteBuffer();
            switch (Type)
            {
                case PrimeDcMsgType.NewDeviceNotification:
                    bb.Set(GenerateNewDeviceNotification(null));
                    break;
                case PrimeDcMsgType.RemoveDeviceNotification:
                    bb.Set(GenerateRemoveDeviceNotification(null));
                    break;
                case PrimeDcMsgType.StartReportingMeters:
                    bb.Set(GenerateStartReportingMeters(null));
                    break;
                case PrimeDcMsgType.DeleteMeters:
                    bb.Set(GenerateDeleteMetersNotification(null));
                    break;
                case PrimeDcMsgType.EnableAutoClose:
                    bb.Set(GenerateEnableAutoCloseNotification(null));
                    break;
                case PrimeDcMsgType.DisableAutoClose:
                    bb.Set(GenerateDisableAutoCloseNotification(null));
                    break;
                default:
                    return nameof(GXDLMSPrimeDataConcentrator);
            }
            GXDLMSTranslator t = new GXDLMSTranslator();
            return t.PduToXml(bb, InterfaceType.PrimeDcWrapper);
        }

        /// <summary>
        /// This method generates new device notification message.
        /// </summary>
        /// <param name="client">DLMS client settings.</param>
        /// <returns>Generated message.</returns>
        public byte[] GenerateNewDeviceNotification(GXDLMSClient client)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(PrimeDcMsgType.NewDeviceNotification);
            bb.SetUInt16(DeviceID);
            bb.SetUInt16(Capabilities);
            bb.SetUInt8((byte)DlmsId.Length);
            bb.Set(DlmsId);
            bb.Set(Eui48);
            if (client == null)
            {
                return bb.Array();
            }
            return GXDLMS.GetWrapperFrame(client.Settings, Command.DataNotification, bb);
        }

        /// <summary>
        /// This method generates remove device notification message.
        /// </summary>
        /// <param name="client">DLMS client settings.</param>
        /// <returns>Generated message.</returns>
        public byte[] GenerateRemoveDeviceNotification(GXDLMSClient client)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(PrimeDcMsgType.RemoveDeviceNotification);
            bb.SetUInt16(DeviceID);
            if (client == null)
            {
                return bb.Array();
            }
            return GXDLMS.GetWrapperFrame(client.Settings, Command.DataNotification, bb);
        }

        /// <summary>
        /// This method generates start reporting meters message.
        /// </summary>
        /// <param name="client">DLMS client settings.</param>
        /// <returns>Generated message.</returns>
        public byte[] GenerateStartReportingMeters(GXDLMSClient client)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(PrimeDcMsgType.StartReportingMeters);
            if (client == null)
            {
                return bb.Array();
            }
            return GXDLMS.GetWrapperFrame(client.Settings, Command.SetRequest, bb);
        }

        /// <summary>
        /// This method generates delete meters notification message.
        /// </summary>
        /// <param name="client">DLMS client settings.</param>
        /// <returns>Generated message.</returns>
        public byte[] GenerateDeleteMetersNotification(GXDLMSClient client)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(PrimeDcMsgType.DeleteMeters);
            bb.SetUInt16(DeviceID);
            if (client == null)
            {
                return bb.Array();
            }
            return GXDLMS.GetWrapperFrame(client.Settings, Command.SetRequest, bb);
        }

        /// <summary>
        /// This method generates enable auto close notification message.
        /// </summary>
        /// <param name="client">DLMS client settings.</param>
        /// <returns>Generated message.</returns>
        public byte[] GenerateEnableAutoCloseNotification(GXDLMSClient client)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(PrimeDcMsgType.EnableAutoClose);
            bb.SetUInt16(DeviceID);
            if (client == null)
            {
                return bb.Array();
            }
            return GXDLMS.GetWrapperFrame(client.Settings, Command.SetRequest, bb);
        }

        /// <summary>
        /// This method generates disable auto close notification message.
        /// </summary>
        /// <param name="client">DLMS client settings.</param>
        /// <returns>Generated message.</returns>
        public byte[] GenerateDisableAutoCloseNotification(GXDLMSClient client)
        {
            GXByteBuffer bb = new GXByteBuffer();
            bb.SetUInt8(PrimeDcMsgType.DisableAutoClose);
            bb.SetUInt16(DeviceID);
            if (client == null)
            {
                return bb.Array();
            }
            return GXDLMS.GetWrapperFrame(client.Settings, Command.SetRequest, bb);
        }
    }
}