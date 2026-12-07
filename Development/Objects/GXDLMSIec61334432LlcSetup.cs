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
using System.Globalization;
using System.Linq;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{

    /// <summary>Configures IEC 61334-4-32 frame length and exposes unread LLC reply buffers.</summary>
    public class GXDLMSIec61334432LlcSetup : GXDLMSObject, IGXDLMSBase
    {

        /// <summary>Maximum LLC frame length, in bytes.</summary>
        [XmlIgnore]
        public ushort MaxFrameLength { get; set; }

        /// <summary>L-SAP reply buffers containing unread reply data and their pending L-SDU lengths.</summary>
        [XmlIgnore]
        public GXDLMSLlcReplyStatus[] ReplyStatusList { get; set; }

        /// <summary>Initializes the standard logical-name instance.</summary>
        public GXDLMSIec61334432LlcSetup() : this("0.0.26.5.0.255", 0)
        {
        }

        /// <summary>Initializes an instance with the supplied logical name.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        public GXDLMSIec61334432LlcSetup(string ln) : this(ln, 0)
        {
        }

        /// <summary>Initializes a logical-name or short-name instance.</summary>
        /// <param name="ln">Six-component COSEM logical name.</param>
        /// <param name="sn">Base short name, or zero for logical-name referencing.</param>
        public GXDLMSIec61334432LlcSetup(string ln, ushort sn) : base(ObjectType.Iec61334_4_32LlcSetup, ln, sn)
        {
            Version = 1;
            MaxFrameLength = 134;
            ReplyStatusList = [];
        }

        /// <inheritdoc/>
        public override object[] GetValues()
        {
            if (Version == 0)
            {
                return [LogicalName, MaxFrameLength];
            }

            return [LogicalName, MaxFrameLength, ReplyStatusList];
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 1;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetAttributeCount()
        {
            return Version == 0 ? 2 : 3;
        }

        /// <inheritdoc/>
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc/>
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> indices = [];
            for (int index = 1; index <= ((IGXDLMSBase)this).GetAttributeCount(); ++index)
            {
                if (all || (index == 1 ? string.IsNullOrEmpty(LogicalName) : CanRead(index)))
                {
                    indices.Add(index);
                }
            }
            return [.. indices];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetNames()
        {
            if (Version == 0)
            {
                return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemPlcMaxFrameLength];
            }

            return [GXCommon.GetLogicalNameString(), Properties.Resources.CosemPlcMaxFrameLength, Properties.Resources.CosemPlcReplyStatusList];
        }

        /// <inheritdoc/>
        string[] IGXDLMSBase.GetMethodNames()
        {
            return [];
        }

        /// <inheritdoc/>
        /// <exception cref="ArgumentOutOfRangeException">The attribute is not supported by this object version.</exception>
        public override DataType GetDataType(int index)
        {
            if (index < 1 || index > ((IGXDLMSBase)this).GetAttributeCount())
            {
                throw new ArgumentOutOfRangeException(nameof(index), Properties.Resources.CosemPlcInvalidAttributeIndex);
            }
            return index switch
            {
                1 => DataType.OctetString,
                2 => DataType.UInt16,
                3 => DataType.Array,
                _ => throw new ArgumentOutOfRangeException(nameof(index), Properties.Resources.CosemPlcInvalidAttributeIndex),
            };
        }

        /// <inheritdoc/>
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > ((IGXDLMSBase)this).GetAttributeCount())
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }
            switch (e.Index)
            {
                case 1: return GXCommon.LogicalNameToBytes(LogicalName);
                case 2: return MaxFrameLength;
                case 3: e.ByteArray = true; return EncodeReplyStatusList(settings, ReplyStatusList);
                default: e.Error = ErrorCode.ReadWriteDenied; return null;
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index < 1 || e.Index > ((IGXDLMSBase)this).GetAttributeCount())
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return;
            }
            switch (e.Index)
            {
                case 1: LogicalName = GXCommon.ToLogicalName(e.Value);
                    break;
                case 2: MaxFrameLength = Convert.ToUInt16(e.Value, CultureInfo.InvariantCulture);
                    break;
                case 3:
                    {
                        List<GXDLMSLlcReplyStatus> entries = [];
                        if (e.Value != null)
                        {
                            foreach (object value in (IEnumerable<object>)e.Value)
                            {
                                IList<object> row = value is IList<object> list ? list : [.. (IEnumerable<object>)value];
                                if (row.Count != 2)
                                {
                                    e.Error = ErrorCode.UnmatchedType;
                                    return;
                                }
                                GXDLMSLlcReplyStatus entry = new();
                                entry.LSapSelector = Convert.ToByte(row[0], CultureInfo.InvariantCulture);
                                entry.LengthOfWaitingLSdu = Convert.ToByte(row[1], CultureInfo.InvariantCulture);
                                entries.Add(entry);
                            }
                        }
                        ReplyStatusList = [.. entries];
                        break;
                    }
                default: e.Error = ErrorCode.ReadWriteDenied;
                    break;
            }
        }

        /// <summary>Encodes the typed ReplyStatusList rows as an A-XDR array of structures.</summary>
        /// <param name="settings">Protocol settings used by the A-XDR encoder.</param>
        /// <param name="entries">Rows to serialize; null represents an empty array.</param>
        /// <returns>Complete A-XDR array including its type tag.</returns>
        private byte[] EncodeReplyStatusList(GXDLMSSettings settings, GXDLMSLlcReplyStatus[] entries)
        {
            GXByteBuffer data = new();
            data.SetUInt8(DataType.Array);
            GXCommon.SetObjectCount(entries == null ? 0 : entries.Length, data);
            if (entries != null)
            {
                foreach (GXDLMSLlcReplyStatus entry in entries)
                {
                    data.SetUInt8(DataType.Structure);
                    GXCommon.SetObjectCount(2, data);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.LSapSelector);
                    GXCommon.SetData(settings, data, DataType.UInt8, entry.LengthOfWaitingLSdu);
                }
            }
            return data.Array();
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
            MaxFrameLength = (ushort)reader.ReadElementContentAsInt("MaxFrameLength");
            if (Version > 0)
            {
                List<GXDLMSLlcReplyStatus> replyStatusList = [];
                if (reader.IsStartElement("ReplyStatusList", true))
                {
                    while (reader.IsStartElement("Item", true))
                    {
                        GXDLMSLlcReplyStatus entry = new();
                        entry.LSapSelector = (byte)reader.ReadElementContentAsInt("LSapSelector");
                        entry.LengthOfWaitingLSdu = (byte)reader.ReadElementContentAsInt("LengthOfWaitingLSdu");
                        replyStatusList.Add(entry);
                    }
                    reader.ReadEndElement("ReplyStatusList");
                }
                ReplyStatusList = [.. replyStatusList];
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteElementString("MaxFrameLength", MaxFrameLength);
            if (Version > 0)
            {
                writer.WriteStartElement("ReplyStatusList");
                if (ReplyStatusList != null)
                {
                    foreach (GXDLMSLlcReplyStatus entry in ReplyStatusList)
                    {
                        writer.WriteStartElement("Item");
                        writer.WriteElementString("LSapSelector", entry.LSapSelector);
                        writer.WriteElementString("LengthOfWaitingLSdu", entry.LengthOfWaitingLSdu);
                        writer.WriteEndElement();
                    }
                }
                writer.WriteEndElement();
            }
        }

        /// <inheritdoc/>
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }
    }
}
