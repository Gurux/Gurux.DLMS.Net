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
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;

using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>Reports RPL topology version, node rank, root identity and routing mode for COSEM class 97.</summary>
    /// <remarks>Initializes an instance with logical and short names.</remarks>
    /// <param name="ln">The six-component OBIS logical name.</param>
    /// <param name="sn">The short-name base address.</param>
    public class GXDLMSRplDiagnostic(string ln, ushort sn) : GXDLMSObject(ObjectType.RplDiagnostic, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSRplDiagnostic() : this("0.0.34.2.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">The six-component OBIS logical name.</param>
        public GXDLMSRplDiagnostic(string ln) : this(ln, 0)
        {
        }

        /// <summary>Gets or sets the RPL instance identifier: 0 through 127 are global and 128 through 191 are local.</summary>
        [XmlIgnore]
        public byte RplInstanceId { get; set; } = 191;

        /// <summary>Gets or sets the eight-bit topology version number issued by the DODAG root.</summary>
        [XmlIgnore]
        public byte DodagVersionNumber { get; set; }

        /// <summary>Gets or sets the signed COSEM long value reporting the node rank in its DODAG.</summary>
        [XmlIgnore]
        public short DodagRank { get; set; }

        /// <summary>Gets or sets whether the advertised DODAG satisfies the application-defined routing goal.</summary>
        [XmlIgnore]
        public bool Grounded { get; set; }

        /// <summary>Gets or sets the downward-route storage and multicast support provisioned by the RPL root.</summary>
        [XmlIgnore]
        public RplModeOfOperation ModeOfOperation { get; set; }

        /// <summary>Gets or sets the root preference from zero, least preferred, through seven, most preferred.</summary>
        [XmlIgnore]
        public byte DodagPreference { get; set; }

        /// <summary>Gets or sets the eight-bit DTSN used to maintain downward routes.</summary>
        [XmlIgnore]
        public byte DodagDestinationAdvertisementTriggerSequenceNumber { get; set; }

        /// <summary>Gets or sets the sixteen-octet routable IPv6 address uniquely identifying the DODAG root.</summary>
        [XmlIgnore]
        public byte[] DodagId { get; set; } = [];

        /// <summary>Returns the logical name followed by typed attribute values in COSEM order.</summary>
        /// <returns>The current attribute values.</returns>
        public override object[] GetValues()
        {
            return [LogicalName, RplInstanceId, DodagVersionNumber, DodagRank, Grounded, ModeOfOperation, DodagPreference, DodagDestinationAdvertisementTriggerSequenceNumber, DodagId];
        }

        /// <summary>Builds a request to reset the diagnostic attributes defined by this interface.</summary>
        /// <param name="client">The client used to encode the action request.</param>
        /// <returns>The request frames that the caller sends to the device.</returns>
        public byte[][] Reset(GXDLMSClient client)
        {
            return client.Method(this, 1, (sbyte)0, DataType.Int8);
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> result = [];
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                result.Add(1);
            }
            for (int index = 2; index <= 9; ++index)
            {
                if (all || CanRead(index))
                {
                    result.Add(index);
                }
            }
            return [.. result];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemRplInstanceId, Properties.Resources.CosemDodagVersionNumber, Properties.Resources.CosemDodagRank, Properties.Resources.CosemGrounded, Properties.Resources.CosemModeOfOperation, Properties.Resources.CosemDodagPreference, Properties.Resources.CosemDodagDestinationAdvertisementTriggerSequenceNumber, Properties.Resources.CosemDodagId];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [Properties.Resources.ResetLabel];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 9;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
        }

        /// <inheritdoc/>
        public override DataType GetDataType(int index)
        {
            return index switch
            {
                1 => DataType.OctetString,
                2 => DataType.UInt8,
                3 => DataType.UInt8,
                4 => DataType.Int16,
                5 => DataType.Boolean,
                6 => DataType.Enum,
                7 => DataType.UInt8,
                8 => DataType.UInt8,
                9 => DataType.OctetString,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex),
            };
        }

        /// <summary>Gets the native AXDR value before complex values are encoded.</summary>
        /// <param name="index">The one-based COSEM attribute index.</param>
        /// <returns>The value with nested structure and enumeration types preserved.</returns>
        private object GetNativeValue(int index)
        {
            return index switch
            {
                1 => GXCommon.LogicalNameToBytes(LogicalName),
                2 => RplInstanceId,
                3 => DodagVersionNumber,
                4 => DodagRank,
                5 => Grounded,
                6 => new GXEnum((byte)ModeOfOperation),
                7 => DodagPreference,
                8 => DodagDestinationAdvertisementTriggerSequenceNumber,
                9 => DodagId,
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex),
            };
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > 9)
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
            object value = GetNativeValue(e.Index);
            DataType type = GetDataType(e.Index);
            if (type == DataType.Array || type == DataType.Structure || e.Index == 0)
            {
                e.ByteArray = true;
                return GXLpwanCodec.Encode(settings, type, value);
            }
            return value;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            try
            {
                switch (e.Index)
                {
                    case 1: LogicalName = GXCommon.ToLogicalName(e.Value);
                        break;
                    case 2: RplInstanceId = Convert.ToByte(e.Value);
                        break;
                    case 3: DodagVersionNumber = Convert.ToByte(e.Value);
                        break;
                    case 4: DodagRank = Convert.ToInt16(e.Value);
                        break;
                    case 5: Grounded = Convert.ToBoolean(e.Value);
                        break;
                    case 6: ModeOfOperation = (RplModeOfOperation)Convert.ToByte(e.Value);
                        break;
                    case 7: DodagPreference = Convert.ToByte(e.Value);
                        break;
                    case 8: DodagDestinationAdvertisementTriggerSequenceNumber = Convert.ToByte(e.Value);
                        break;
                    case 9: DodagId = (byte[])e.Value;
                        break;
                    default: e.Error = ErrorCode.ReadWriteDenied;
                        break;
                }
            }
            catch (ArgumentException)
            {
                e.Error = ErrorCode.UnmatchedType;
            }
            catch (InvalidCastException)
            {
                e.Error = ErrorCode.UnmatchedType;
            }
            catch (FormatException)
            {
                e.Error = ErrorCode.UnmatchedType;
            }
            catch (OverflowException)
            {
                e.Error = ErrorCode.UnmatchedType;
            }
        }

        /// <inheritdoc/>
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1 && GXLpwanCodec.IsResetParameter(e.Parameters))
            {
                RplInstanceId = 191;
                DodagVersionNumber = default;
                DodagRank = default;
                Grounded = default;
                ModeOfOperation = default;
                DodagPreference = default;
                DodagDestinationAdvertisementTriggerSequenceNumber = default;
                DodagId = [];
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
            return null;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            RplInstanceId = Convert.ToByte(reader.ReadElementContentAsObject("RplInstanceId", null, null, 0));
            DodagVersionNumber = Convert.ToByte(reader.ReadElementContentAsObject("DodagVersionNumber", null, null, 0));
            DodagRank = Convert.ToInt16(reader.ReadElementContentAsObject("DodagRank", null, null, 0));
            Grounded = Convert.ToBoolean(reader.ReadElementContentAsObject("Grounded", null, null, 0));
            ModeOfOperation = (RplModeOfOperation)Convert.ToByte(reader.ReadElementContentAsObject("ModeOfOperation", null, null, 0));
            DodagPreference = Convert.ToByte(reader.ReadElementContentAsObject("DodagPreference", null, null, 0));
            DodagDestinationAdvertisementTriggerSequenceNumber = Convert.ToByte(reader.ReadElementContentAsObject("DodagDestinationAdvertisementTriggerSequenceNumber", null, null, 0));
            DodagId = (byte[])reader.ReadElementContentAsObject("DodagId", null, null, 0);
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementObject("RplInstanceId", GetNativeValue(2), GetDataType(2), GetDataType(2));
            writer.WriteElementObject("DodagVersionNumber", GetNativeValue(3), GetDataType(3), GetDataType(3));
            writer.WriteElementObject("DodagRank", GetNativeValue(4), GetDataType(4), GetDataType(4));
            writer.WriteElementObject("Grounded", GetNativeValue(5), GetDataType(5), GetDataType(5));
            writer.WriteElementObject("ModeOfOperation", GetNativeValue(6), GetDataType(6), GetDataType(6));
            writer.WriteElementObject("DodagPreference", GetNativeValue(7), GetDataType(7), GetDataType(7));
            writer.WriteElementObject("DodagDestinationAdvertisementTriggerSequenceNumber", GetNativeValue(8), GetDataType(8), GetDataType(8));
            writer.WriteElementObject("DodagId", GetNativeValue(9), GetDataType(9), GetDataType(9));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
