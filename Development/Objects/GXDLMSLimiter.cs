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
using Gurux.DLMS.Internal;
using Gurux.DLMS.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>A limiter watches a measurement against a threshold and can trigger actions after a sustained crossing. It supports normal and emergency operating limits.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to limit power when demand remains above a permitted level for a configured time.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSLimiter" />.</para>
    /// <para>COSEM interface class 71.</para>
    /// </remarks>
    public class GXDLMSLimiter : GXDLMSObject, IGXDLMSBase
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSLimiter" /> class.
        /// </summary>
        public GXDLMSLimiter()
        : this("0.0.17.0.0.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSLimiter" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSLimiter(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSLimiter" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSLimiter(string ln, ushort sn)
        : base(ObjectType.Limiter, ln, sn)
        {
            EmergencyProfile = new GXDLMSEmergencyProfile();
            ActionOverThreshold = new GXDLMSActionItem();
            ActionUnderThreshold = new GXDLMSActionItem();
        }

        /// <summary>
        /// Gets or sets the COSEM object whose attribute is compared with the limiter thresholds.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Monitored value).</para>
        /// </remarks>
        [XmlIgnore()]
        public GXDLMSObject MonitoredValue
        {
            get;
            set;
        }

        /// <summary>
        /// Selects the one-based attribute index of <see cref="MonitoredValue" /> whose value is compared with the thresholds.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Monitored value).</para>
        /// </remarks>
        [XmlIgnore()]
        public int MonitoredAttributeIndex
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows the threshold currently in effect.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 3 (Active threshold).</para>
        /// </remarks>
        public object ThresholdActive
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the threshold used during normal operation.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 4 (Normal threshold).</para>
        /// </remarks>
        public object ThresholdNormal
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines the threshold used while an emergency profile is active.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 5 (Emergency threshold).</para>
        /// </remarks>
        public object ThresholdEmergency
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how long the measurement must remain above the limit before the over-limit action occurs.</para>
        /// <para>The duration is expressed in seconds.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 6 (Threshold duration min over).</para>
        /// </remarks>
        public UInt32 MinOverThresholdDuration
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Sets how long the measurement must remain below the limit before the under-limit action occurs.</para>
        /// <para>The duration is expressed in seconds.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 7 (Threshold duration min under).</para>
        /// </remarks>
        public UInt32 MinUnderThresholdDuration
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Defines an emergency profile identifier, start time and duration.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 8 (Emergency profile).</para>
        /// </remarks>
        public GXDLMSEmergencyProfile EmergencyProfile
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Lists the emergency profile identifiers applicable to this limiter.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 9 (Emergency profile group).</para>
        /// </remarks>
        public UInt16[] EmergencyProfileGroupIDs
        {
            get;
            set;
        }

        /// <summary>
        /// <para>Shows whether emergency limiting is currently active.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 10 (Emergency profile active).</para>
        /// </remarks>
        public bool EmergencyProfileActive
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the script executed after the monitored value remains above the active threshold for the configured duration.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 11 (Actions).</para>
        /// </remarks>
        public GXDLMSActionItem ActionOverThreshold
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the script executed after the monitored value remains below the active threshold for the configured duration.
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 11 (Actions).</para>
        /// </remarks>
        public GXDLMSActionItem ActionUnderThreshold
        {
            get;
            set;
        }



        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, MonitoredValue, ThresholdActive, ThresholdNormal, ThresholdEmergency,
                              MinOverThresholdDuration, MinUnderThresholdDuration, EmergencyProfile, EmergencyProfileGroupIDs,
                              EmergencyProfileActive, new object[] {ActionOverThreshold, ActionUnderThreshold}
                            };
        }

        #region IGXDLMSBase Members

        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        int[] IGXDLMSBase.GetAttributeIndexToRead(bool all)
        {
            List<int> attributes = new List<int>();
            //LN is static and read only once.
            if (all || string.IsNullOrEmpty(LogicalName))
            {
                attributes.Add(1);
            }
            //MonitoredValue
            if (all || CanRead(2))
            {
                attributes.Add(2);
            }

            //ThresholdActive
            if (all || CanRead(3))
            {
                attributes.Add(3);
            }

            //ThresholdNormal
            if (all || CanRead(4))
            {
                attributes.Add(4);
            }

            //ThresholdEmergency
            if (all || CanRead(5))
            {
                attributes.Add(5);
            }

            //MinOverThresholdDuration
            if (all || CanRead(6))
            {
                attributes.Add(6);
            }

            //MinUnderThresholdDuration
            if (all || CanRead(7))
            {
                attributes.Add(7);
            }

            //EmergencyProfile
            if (all || CanRead(8))
            {
                attributes.Add(8);
            }
            //EmergencyProfileGroup
            if (all || CanRead(9))
            {
                attributes.Add(9);
            }

            //EmergencyProfileActive
            if (all || CanRead(10))
            {
                attributes.Add(10);
            }
            //Actions
            if (all || CanRead(11))
            {
                attributes.Add(11);
            }
            return attributes.ToArray();
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] {Internal.GXCommon.GetLogicalNameString(), "Monitored Value",
                             "Active Threshold", "Normal Threshold", "Emergency Threshold", "Threshold Duration Min Over",
                             "Threshold Duration Min Under", "Emergency Profile", "Emergency Profile Group",
                             "Emergency Profile Active", "Actions"
                            };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[0];
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 11;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 0;
        }

        /// <inheritdoc />
        public override DataType GetDataType(int index)
        {
            if (index == 1)
            {
                return DataType.OctetString;
            }
            if (index == 2)
            {
                return DataType.Structure;
            }
            if (index == 3)
            {
                return base.GetDataType(index);
            }
            if (index == 4)
            {
                return base.GetDataType(index);
            }
            if (index == 5)
            {
                return base.GetDataType(index);
            }
            if (index == 6)
            {
                return DataType.UInt32;
            }
            if (index == 7)
            {
                return DataType.UInt32;
            }
            if (index == 8)
            {
                return DataType.Structure;
            }
            if (index == 9)
            {
                return DataType.Array;
            }
            if (index == 10)
            {
                return DataType.Boolean;
            }
            if (index == 11)
            {
                return DataType.Structure;
            }
            throw new ArgumentException("GetDataType failed. Invalid attribute index.");
        }

        /// <inheritdoc />
        object IGXDLMSBase.GetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                return GXCommon.LogicalNameToBytes(LogicalName);
            }
            else if (e.Index == 2)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8(3);
                if (MonitoredValue == null)
                {
                    GXCommon.SetData(settings, data, DataType.UInt16, 0);
                    GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(null));
                    GXCommon.SetData(settings, data, DataType.Int8, 0);
                }
                else
                {
                    GXCommon.SetData(settings, data, DataType.UInt16, MonitoredValue.ObjectType);
                    GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(MonitoredValue.LogicalName));
                    GXCommon.SetData(settings, data, DataType.Int8, MonitoredAttributeIndex);

                }
                return data.Array();
            }
            else if (e.Index == 3)
            {
                return ThresholdActive;
            }
            else if (e.Index == 4)
            {
                return ThresholdNormal;
            }
            else if (e.Index == 5)
            {
                return ThresholdEmergency;
            }
            else if (e.Index == 6)
            {
                return MinOverThresholdDuration;
            }
            else if (e.Index == 7)
            {
                return MinUnderThresholdDuration;
            }
            else if (e.Index == 8)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8(3);
                GXCommon.SetData(settings, data, DataType.UInt16, EmergencyProfile.ID);
                GXCommon.SetData(settings, data, DataType.OctetString, EmergencyProfile.ActivationTime);
                GXCommon.SetData(settings, data, DataType.UInt32, EmergencyProfile.Duration);
                return data.Array();
            }
            else if (e.Index == 9)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                if (EmergencyProfileGroupIDs == null)
                {
                    data.SetUInt8(0);
                }
                else
                {
                    data.SetUInt8((byte)EmergencyProfileGroupIDs.Length);
                    foreach (object it in EmergencyProfileGroupIDs)
                    {
                        GXCommon.SetData(settings, data, DataType.UInt16, it);
                    }
                }

                return data.Array();
            }
            else if (e.Index == 10)
            {
                return EmergencyProfileActive;
            }
            else if (e.Index == 11)
            {
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8(2);
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8(2);
                GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(ActionOverThreshold.LogicalName));
                GXCommon.SetData(settings, data, DataType.UInt16, ActionOverThreshold.ScriptSelector);
                data.SetUInt8((byte)DataType.Structure);
                data.SetUInt8(2);
                GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(ActionUnderThreshold.LogicalName));
                GXCommon.SetData(settings, data, DataType.UInt16, ActionUnderThreshold.ScriptSelector);
                return data.Array();
            }
            e.Error = ErrorCode.ReadWriteDenied;
            return null;
        }

        /// <inheritdoc />
        void IGXDLMSBase.SetValue(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index == 1)
            {
                LogicalName = GXCommon.ToLogicalName(e.Value);
            }
            else if (e.Index == 2)
            {
                List<object> tmp;
                if (e.Value is List<object>)
                {
                    tmp = (List<object>)e.Value;
                }
                else
                {
                    tmp = new List<object>((object[])e.Value);
                }
                ObjectType ot = (ObjectType)Convert.ToInt16(tmp[0]);
                string ln = GXCommon.ToLogicalName(tmp[1]);
                int attIndex = Convert.ToInt32(tmp[2]);
                if (ot != ObjectType.None)
                {
                    MonitoredValue = settings.Objects.FindByLN(ot, ln);
                    if (MonitoredValue == null)
                    {
                        MonitoredValue = GXDLMSClient.CreateObject(ot);
                        MonitoredValue.LogicalName = ln;
                    }
                }
                else
                {
                    MonitoredValue = null;
                }
                MonitoredAttributeIndex = attIndex;
                if (MonitoredValue != null && attIndex != 0)
                {
                    try
                    {
                        DataType dt = MonitoredValue.GetDataType(attIndex);
                        if (dt != DataType.None)
                        {
                            // Convert all values before updating their declared
                            // types so failed conversions cannot leave mixed state.
                            object active = ConvertThreshold(ThresholdActive, dt);
                            object normal = ConvertThreshold(ThresholdNormal, dt);
                            object emergency = ConvertThreshold(ThresholdEmergency, dt);
                            ThresholdActive = active;
                            ThresholdNormal = normal;
                            ThresholdEmergency = emergency;
                            SetDataType(3, dt);
                            SetDataType(4, dt);
                            SetDataType(5, dt);
                        }
                    }
                    catch (Exception)
                    {
                        //It's OK if this fails.
                    }
                }
            }
            else if (e.Index == 3)
            {
                ThresholdActive = e.Value;
            }
            else if (e.Index == 4)
            {
                ThresholdNormal = e.Value;
            }
            else if (e.Index == 5)
            {
                ThresholdEmergency = e.Value;
            }
            else if (e.Index == 6)
            {
                MinOverThresholdDuration = Convert.ToUInt32(e.Value);
            }
            else if (e.Index == 7)
            {
                MinUnderThresholdDuration = Convert.ToUInt32(e.Value);
            }
            else if (e.Index == 8)
            {
                List<object> tmp;
                if (e.Value is List<object>)
                {
                    tmp = (List<object>)e.Value;
                }
                else
                {
                    tmp = new List<object>((object[])e.Value);
                }
                EmergencyProfile.ID = (UInt16)tmp[0];
                EmergencyProfile.ActivationTime = (GXDateTime)GXDLMSClient.ChangeType((byte[])tmp[1], DataType.DateTime, settings.UseUtc2NormalTime);
                EmergencyProfile.Duration = (UInt32)tmp[2];
            }
            else if (e.Index == 9)
            {
                List<UInt16> list = new List<UInt16>();
                if (e.Value != null)
                {
                    foreach (object it in (IEnumerable<object>)e.Value)
                    {
                        list.Add(Convert.ToUInt16(it));
                    }
                }
                EmergencyProfileGroupIDs = list.ToArray();
            }
            else if (e.Index == 10)
            {
                EmergencyProfileActive = Convert.ToBoolean(e.Value);
            }
            else if (e.Index == 11)
            {
                List<object> tmp, tmp1, tmp2;
                if (e.Value is List<object>)
                {
                    tmp = (List<object>)e.Value;
                }
                else
                {
                    tmp = new List<object>((object[])e.Value);
                }
                if (tmp[0] is List<object>)
                {
                    tmp1 = (List<object>)tmp[0];
                }
                else
                {
                    tmp1 = new List<object>((object[])tmp[0]);
                }
                if (tmp[1] is List<object>)
                {
                    tmp2 = (List<object>)tmp[1];
                }
                else
                {
                    tmp2 = new List<object>((object[])tmp[1]);
                }
                ActionOverThreshold.LogicalName = GXCommon.ToLogicalName(tmp1[0]);
                ActionOverThreshold.ScriptSelector = Convert.ToUInt16(tmp1[1]);
                ActionUnderThreshold.LogicalName = GXCommon.ToLogicalName((byte[])tmp2[0]);
                ActionUnderThreshold.ScriptSelector = Convert.ToUInt16(tmp2[1]);
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <summary>
        /// Converts a limiter threshold to the data type of the monitored attribute when necessary.
        /// </summary>
        /// <param name="value">The decoded protocol value or input value to convert.</param>
        /// <param name="type">The requested DLMS data type or certificate usage.</param>
        /// <returns>The unchanged value when null or already of the requested type; otherwise the converted threshold.</returns>
        private static object ConvertThreshold(object value, DataType type)
        {
            if (value == null || GXDLMSConverter.GetDLMSDataType(value) == type)
            {
                return value;
            }
            return GXDLMSConverter.ChangeType(value, type, System.Globalization.CultureInfo.InvariantCulture);
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            if (reader.IsStartElement("MonitoredValue", true))
            {
                ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("ObjectType");
                string ln = reader.ReadElementContentAsString("LN");

                MonitoredAttributeIndex = reader.ReadElementContentAsInt("Index");
                if (ot != ObjectType.None && ln != null)
                {
                    MonitoredValue = reader.Objects.FindByLN(ot, ln);
                    //If item is not serialized yet.
                    if (MonitoredValue == null)
                    {
                        MonitoredValue = GXDLMSClient.CreateObject(ot);
                        MonitoredValue.LogicalName = ln;
                    }
                }
                reader.ReadEndElement("MonitoredValue");
            }
            ThresholdActive = reader.ReadElementContentAsObject("ThresholdActive", null, this, 3);
            ThresholdNormal = reader.ReadElementContentAsObject("ThresholdNormal", null, this, 4);
            ThresholdEmergency = reader.ReadElementContentAsObject("ThresholdEmergency", null, this, 5);
            MinOverThresholdDuration = (UInt32)reader.ReadElementContentAsLong("MinOverThresholdDuration");
            MinUnderThresholdDuration = (UInt32)reader.ReadElementContentAsLong("MinUnderThresholdDuration");
            if (reader.IsStartElement("EmergencyProfile", true))
            {
                EmergencyProfile.ID = (UInt16)reader.ReadElementContentAsInt("ID");
                EmergencyProfile.ActivationTime = reader.ReadElementContentAsDateTime("Time");
                EmergencyProfile.Duration = (UInt16)reader.ReadElementContentAsInt("Duration");
                reader.ReadEndElement("EmergencyProfile");
            }
            List<UInt16> list = new List<ushort>();
            if (reader.IsStartElement("EmergencyProfileGroupIDs", true))
            {
                while (reader.IsStartElement("Value", false))
                {
                    list.Add((UInt16)reader.ReadElementContentAsInt("Value"));
                }
                reader.ReadEndElement("EmergencyProfileGroupIDs");
            }
            EmergencyProfileGroupIDs = list.ToArray();
            EmergencyProfileActive = reader.ReadElementContentAsInt("Active") != 0;

            if (reader.IsStartElement("ActionOverThreshold", true))
            {
                ActionOverThreshold.LogicalName = reader.ReadElementContentAsString("LN");
                ActionOverThreshold.ScriptSelector = (UInt16)reader.ReadElementContentAsInt("ScriptSelector");
                reader.ReadEndElement("ActionOverThreshold");
            }
            if (reader.IsStartElement("ActionUnderThreshold", true))
            {
                ActionUnderThreshold.LogicalName = reader.ReadElementContentAsString("LN");
                ActionUnderThreshold.ScriptSelector = (UInt16)reader.ReadElementContentAsInt("ScriptSelector");
                reader.ReadEndElement("ActionUnderThreshold");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            writer.WriteStartElement("MonitoredValue");
            if (MonitoredValue != null)
            {
                writer.WriteElementString("ObjectType", (int)MonitoredValue.ObjectType);
                writer.WriteElementString("LN", MonitoredValue.LogicalName);
                writer.WriteElementString("Index", MonitoredAttributeIndex);
            }
            writer.WriteEndElement();
            writer.WriteElementObject("ThresholdActive", ThresholdActive);
            writer.WriteElementObject("ThresholdNormal", ThresholdNormal);
            writer.WriteElementObject("ThresholdEmergency", ThresholdEmergency);
            writer.WriteElementString("MinOverThresholdDuration", MinOverThresholdDuration);
            writer.WriteElementString("MinUnderThresholdDuration", MinUnderThresholdDuration);
            writer.WriteStartElement("EmergencyProfile");
            if (EmergencyProfile != null)
            {
                writer.WriteElementString("ID", EmergencyProfile.ID);
                writer.WriteElementString("Time", EmergencyProfile.ActivationTime);
                writer.WriteElementString("Duration", EmergencyProfile.Duration);
            }
            writer.WriteEndElement();
            writer.WriteStartElement("EmergencyProfileGroupIDs");
            if (EmergencyProfileGroupIDs != null)
            {
                foreach (UInt16 it in EmergencyProfileGroupIDs)
                {
                    writer.WriteElementString("Value", it);
                }
            }
            writer.WriteEndElement();
            writer.WriteElementString("Active", EmergencyProfileActive);
            writer.WriteStartElement("ActionOverThreshold");
            if (ActionOverThreshold != null)
            {
                writer.WriteElementString("LN", ActionOverThreshold.LogicalName);
                writer.WriteElementString("ScriptSelector", ActionOverThreshold.ScriptSelector);
            }
            writer.WriteEndElement();

            writer.WriteStartElement("ActionUnderThreshold");
            if (ActionUnderThreshold != null)
            {
                writer.WriteElementString("LN", ActionUnderThreshold.LogicalName);
                writer.WriteElementString("ScriptSelector", ActionUnderThreshold.ScriptSelector);
            }
            writer.WriteEndElement();
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
            //Upload Monitored Value after load.
            if (MonitoredValue != null)
            {
                GXDLMSObject target = reader.Objects.FindByLN(MonitoredValue.ObjectType, MonitoredValue.LogicalName);
                if (target != null && target != MonitoredValue)
                {
                    MonitoredValue = target;
                }
            }
        }
        #endregion
    }
}
