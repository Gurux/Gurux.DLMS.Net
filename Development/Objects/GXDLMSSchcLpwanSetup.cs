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

    /// <summary>Configures SCHC header compression and fragmentation for the referenced LPWAN transport, COSEM class 126.</summary>
    /// <remarks>Initializes an instance with logical and short names.</remarks>
    /// <param name="ln">The six-component OBIS logical name.</param>
    /// <param name="sn">The short-name base address.</param>
    public class GXDLMSSchcLpwanSetup(string ln, ushort sn) : GXDLMSObject(ObjectType.SchcLpwanSetup, ln, sn), IGXDLMSBase
    {

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSSchcLpwanSetup() : this("0.0.25.12.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">The six-component OBIS logical name.</param>
        public GXDLMSSchcLpwanSetup(string ln) : this(ln, 0)
        {
        }

        /// <summary>Gets or sets the six-component logical name of the technology-specific LPWAN setup object.</summary>
        [XmlIgnore]
        public string LpwanReference { get; set; } = "0.0.0.0.0.0";

        /// <summary>Gets or sets the SCHC static-context header compression and decompression rules.</summary>
        [XmlIgnore]
        public List<GXSchcCompressionRule> CompressionDecompressionRules { get; set; } = [];

        /// <summary>Gets or sets the SCHC packet sizing, padding, window and reliability parameters.</summary>
        [XmlIgnore]
        public GXSchcFragmentationParameters FragmentationReassemblyParameters { get; set; } = new GXSchcFragmentationParameters();

        /// <summary>Returns the logical name followed by typed attribute values in COSEM order.</summary>
        /// <returns>The current attribute values.</returns>
        public override object[] GetValues()
        {
            return [LogicalName, LpwanReference, CompressionDecompressionRules, FragmentationReassemblyParameters];
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> result = [];
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                result.Add(1);
            }
            for (int index = 2; index <= 4; ++index)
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
            return [Properties.Resources.LogicalNameTxt, Properties.Resources.CosemLpwanReference, Properties.Resources.CosemCompressionDecompressionRules, Properties.Resources.CosemFragmentationReassemblyParameters];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return 4;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc/>
        public override DataType GetDataType(int index)
        {
            return index switch
            {
                1 => DataType.OctetString,
                2 => DataType.OctetString,
                3 => DataType.Array,
                4 => DataType.Structure,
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
                2 => GXCommon.LogicalNameToBytes(LpwanReference),
                3 => GXLpwanCodec.Array(CompressionDecompressionRules, item => item.ToStructure()),
                4 => FragmentationReassemblyParameters.ToStructure(),
                _ => throw new ArgumentException(Properties.Resources.CosemInvalidAttributeIndex),
            };
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > 4)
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
                    case 2: LpwanReference = GXCommon.ToLogicalName(e.Value);
                        break;
                    case 3: CompressionDecompressionRules = GXLpwanCodec.List(e.Value, item => GXSchcCompressionRule.FromStructure(item));
                        break;
                    case 4: FragmentationReassemblyParameters = GXSchcFragmentationParameters.FromStructure(e.Value);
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
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            LpwanReference = GXCommon.ToLogicalName(reader.ReadElementContentAsObject("LpwanReference", null, null, 0));
            CompressionDecompressionRules = GXLpwanCodec.List(GXLpwanCodec.ReadChoiceXml(reader, "CompressionDecompressionRules"), item => GXSchcCompressionRule.FromStructure(item));
            FragmentationReassemblyParameters = GXSchcFragmentationParameters.FromStructure(reader.ReadElementContentAsObject("FragmentationReassemblyParameters", null, null, 0));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementObject("LpwanReference", GetNativeValue(2), GetDataType(2), GetDataType(2));
            GXLpwanCodec.WriteChoiceXml(writer, "CompressionDecompressionRules", GetNativeValue(3));
            writer.WriteElementObject("FragmentationReassemblyParameters", GetNativeValue(4), GetDataType(4), GetDataType(4));
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
