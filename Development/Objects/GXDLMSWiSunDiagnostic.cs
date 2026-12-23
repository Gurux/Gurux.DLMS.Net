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

    /// <summary>Reports Wi-SUN interface counters, one-hop neighbours and link transmission quality for COSEM class 96.</summary>
    /// <remarks>Initializes an instance with logical and short names.</remarks>
    /// <param name="ln">The six-component OBIS logical name.</param>
    /// <param name="sn">The short-name base address.</param>
    public class GXDLMSWiSunDiagnostic(string ln, ushort sn) : GXDLMSObject(ObjectType.WiSunDiagnostic, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSWiSunDiagnostic() : this("0.0.34.1.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">The six-component OBIS logical name.</param>
        public GXDLMSWiSunDiagnostic(string ln) : this(ln, 0)
        {
        }

        /// <summary>Gets or sets the printable ASCII description of the system hardware, operating system and networking software.</summary>
        [XmlIgnore]
        public byte[] SystemDescription { get; set; } = [];

        /// <summary>Gets or sets the number of physical-device interfaces represented by the interface table.</summary>
        [XmlIgnore]
        public sbyte InterfaceNumber { get; set; } = 1;

        /// <summary>Gets or sets the RFC 1213 network-interface descriptions, addresses and traffic counters.</summary>
        [XmlIgnore]
        public List<GXWiSunInterface> InterfaceTable { get; set; } = [];

        /// <summary>Gets or sets one-hop neighbours, with the preferred parent first and secondary parents thereafter.</summary>
        [XmlIgnore]
        public List<GXWiSunNeighbour> NeighbourTableInformation { get; set; } = [];

        /// <summary>Gets or sets the per-interface reception and acknowledged transmission counters.</summary>
        [XmlIgnore]
        public List<GXWiSunTransmission> TransmissionInformation { get; set; } = [];

        /// <summary>Returns the logical name followed by typed attribute values in COSEM order.</summary>
        /// <returns>The current attribute values.</returns>
        public override object[] GetValues()
        {
            return [LogicalName, SystemDescription, InterfaceNumber, InterfaceTable, NeighbourTableInformation, TransmissionInformation];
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
            for (int index = 2; index <= 6; ++index)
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
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemSystemDescription, Properties.Resources.CosemInterfaceNumber, Properties.Resources.CosemInterfaceTable, Properties.Resources.CosemNeighbourTableInformation, Properties.Resources.CosemTransmissionInformation];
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
            return 6;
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
                2 => DataType.OctetString,
                3 => DataType.Int8,
                4 => DataType.Array,
                5 => DataType.Array,
                6 => DataType.Array,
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
                2 => SystemDescription,
                3 => InterfaceNumber,
                4 => GXLpwanCodec.Array(InterfaceTable, item => item.ToStructure()),
                5 => GXLpwanCodec.Array(NeighbourTableInformation, item => item.ToStructure()),
                6 => GXLpwanCodec.Array(TransmissionInformation, item => item.ToStructure()),
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex),
            };
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > 6)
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
                    case 2: SystemDescription = (byte[])e.Value;
                        break;
                    case 3: InterfaceNumber = Convert.ToSByte(e.Value);
                        break;
                    case 4: InterfaceTable = GXLpwanCodec.List(e.Value, item => GXWiSunInterface.FromStructure(item));
                        break;
                    case 5: NeighbourTableInformation = GXLpwanCodec.List(e.Value, item => GXWiSunNeighbour.FromStructure(item));
                        break;
                    case 6: TransmissionInformation = GXLpwanCodec.List(e.Value, item => GXWiSunTransmission.FromStructure(item));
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
                SystemDescription = [];
                InterfaceNumber = 0;
                InterfaceTable.Clear();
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
            SystemDescription = (byte[])reader.ReadElementContentAsObject("SystemDescription", null, null, 0);
            InterfaceNumber = Convert.ToSByte(reader.ReadElementContentAsObject("InterfaceNumber", null, null, 0));
            InterfaceTable = GXLpwanCodec.List(reader.ReadElementContentAsObject("InterfaceTable", null, null, 0), item => GXWiSunInterface.FromStructure(item));
            NeighbourTableInformation = GXLpwanCodec.List(reader.ReadElementContentAsObject("NeighbourTableInformation", null, null, 0), item => GXWiSunNeighbour.FromStructure(item));
            TransmissionInformation = GXLpwanCodec.List(reader.ReadElementContentAsObject("TransmissionInformation", null, null, 0), item => GXWiSunTransmission.FromStructure(item));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementObject("SystemDescription", GetNativeValue(2), GetDataType(2), GetDataType(2));
            writer.WriteElementObject("InterfaceNumber", GetNativeValue(3), GetDataType(3), GetDataType(3));
            writer.WriteElementObject("InterfaceTable", GetNativeValue(4), GetDataType(4), GetDataType(4));
            writer.WriteElementObject("NeighbourTableInformation", GetNativeValue(5), GetDataType(5), GetDataType(5));
            writer.WriteElementObject("TransmissionInformation", GetNativeValue(6), GetDataType(6), GetDataType(6));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
