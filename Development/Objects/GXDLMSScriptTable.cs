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
using Gurux.DLMS.Objects.Enums;
using System.Globalization;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// <para>A script table stores named sequences of operations on other objects. Schedules, monitors and other controls can refer to a script by its selector.</para>
    /// </summary>
    /// <remarks>
    /// <para><b>When to use it</b></para>
    /// <para>Use it to define the actions required for a tariff change or billing-period reset.</para>
    /// <para>Online help: <see href="https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSScriptTable" />.</para>
    /// <para>COSEM interface class 9.</para>
    /// </remarks>
    public class GXDLMSScriptTable : GXDLMSObject, IGXDLMSBase
    {
        private const int MaxNestingDepth = 64;

        [ThreadStatic]
        private static Stack<(GXDLMSScriptTable Table, int Id)> runningScripts;

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSScriptTable" /> class.
        /// </summary>
        public GXDLMSScriptTable()
        : this("0.0.10.0.100.255", 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSScriptTable" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        public GXDLMSScriptTable(string ln)
        : this(ln, 0)
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSScriptTable" /> class.
        /// </summary>
        /// <param name="ln">The six-part OBIS logical name identifying this object instance.</param>
        /// <param name="sn">The base address for short-name referencing, or zero when using logical-name referencing.</param>
        public GXDLMSScriptTable(string ln, ushort sn)
        : base(ObjectType.ScriptTable, ln, sn)
        {
            Scripts = new List<GXDLMSScript>();
        }

        /// <summary>
        /// <para>Lists the script selectors and their ordered actions. Each action identifies the target object, attribute or method, and the parameter to use.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM attribute 2 (Scripts).</para>
        /// </remarks>
        [XmlIgnore()]
        public List<GXDLMSScript> Scripts
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override object[] GetValues()
        {
            return new object[] { LogicalName, Scripts };
        }

        #region IGXDLMSBase Members


        /// <inheritdoc />
        byte[] IGXDLMSBase.Invoke(GXDLMSSettings settings, ValueEventArgs e)
        {
            if (e.Index != 1)
            {
                e.Error = ErrorCode.ReadWriteDenied;
                return null;
            }

            long id = e.Parameters switch
            {
                byte value => value,
                sbyte value => value,
                ushort value => value,
                short value => value,
                uint value => value,
                int value => value,
                ulong value when value <= ushort.MaxValue => (long)value,
                long value => value,
                _ => -1
            };
            if (id < 0 || id > ushort.MaxValue)
            {
                e.Error = ErrorCode.UnmatchedType;
                return null;
            }

            GXDLMSScript script = Scripts?.Find(item => item != null && item.Id == id);
            if (script == null)
            {
                e.Error = ErrorCode.UndefinedObject;
                return null;
            }
            if (script.Actions == null)
            {
                e.Error = ErrorCode.InconsistentClass;
                return null;
            }

            var stack = runningScripts ??= new Stack<(GXDLMSScriptTable, int)>();
            var key = (this, (int)id);
            if (stack.Count >= MaxNestingDepth || stack.Contains(key))
            {
                e.Error = ErrorCode.TemporaryFailure;
                return null;
            }

            stack.Push(key);
            try
            {
                foreach (GXDLMSScriptAction action in script.Actions)
                {
                    e.Error = ExecuteAction(settings, e, action);
                    if (e.Error != ErrorCode.Ok)
                    {
                        break;
                    }
                }
            }
            catch (GXDLMSException ex)
            {
                e.Error = (ErrorCode)ex.ErrorCode;
            }
            catch (Exception ex) when (ex is ArgumentException || ex is InvalidCastException ||
                ex is FormatException || ex is OverflowException)
            {
                e.Error = ErrorCode.UnmatchedType;
            }
            finally
            {
                stack.Pop();
            }
            return null;
        }

        internal static ErrorCode ExecuteAction(GXDLMSSettings settings, ValueEventArgs parent, GXDLMSScriptAction action)
        {
            if (action == null || (action.Type != ScriptActionType.Write && action.Type != ScriptActionType.Execute))
            {
                return ErrorCode.InconsistentClass;
            }

            GXDLMSServer server = parent.Server;
            GXDLMSObject target = ResolveTarget(settings, server, action);
            if (!(target is IGXDLMSBase api))
            {
                return ErrorCode.UndefinedObject;
            }

            bool write = action.Type == ScriptActionType.Write;
            int index = action.Index;
            if (index < 1 || index > sbyte.MaxValue || index > (write ? api.GetAttributeCount() : api.GetMethodCount()))
            {
                return ErrorCode.ReadWriteDenied;
            }

            object parameter = CopyParameter(action.Parameter, MaxNestingDepth);
            ValueEventArgs child = server == null
                ? new ValueEventArgs(settings, target, index, 0, write ? null : parameter)
                : new ValueEventArgs(server, target, index, 0, write ? null : parameter);
            child.InvokeId = parent.InvokeId;
            child.action = !write;
            child.Internal = parent.Internal;
            if (server != null && !parent.Internal)
            {
                int access = write ? server.NotifyGetAttributeAccess(child) : server.NotifyGetMethodAccess(child);
                int permission = write ? (int)AccessMode.Write : (int)MethodAccessMode.Access;
                if ((access & permission) == 0 || !server.CheckSignedAccess(child, access, !write, parent.CipheredCommand))
                {
                    return ErrorCode.ReadWriteDenied;
                }
                parent.SigningAccess |= child.SigningAccess;
            }
            ValueEventArgs[] args = { child };
            if (write)
            {
                child.Value = parameter;
                server?.NotifyWrite(args);
                if (child.Error == ErrorCode.Ok && !child.Handled)
                {
                    child.action = true;
                    api.SetValue(settings, child);
                    if (child.Error == ErrorCode.Ok)
                    {
                        server?.NotifyPostWrite(args);
                    }
                }
            }
            else
            {
                server?.NotifyPreAction(args);
                if (child.Error == ErrorCode.Ok && !child.Handled)
                {
                    api.Invoke(settings, child);
                    if (child.Error == ErrorCode.Ok)
                    {
                        server?.NotifyPostAction(args);
                    }
                }
            }
            parent.SigningAccess |= child.SigningAccess;
            return child.Error;
        }

        private static GXDLMSObject ResolveTarget(GXDLMSSettings settings, GXDLMSServer server, GXDLMSScriptAction action)
        {
#pragma warning disable CS0618
            ObjectType type = action.Target?.ObjectType ?? action.ObjectType;
            string logicalName = action.Target?.LogicalName ?? action.LogicalName;
#pragma warning restore CS0618
            if (type != ObjectType.None && !string.IsNullOrEmpty(logicalName))
            {
                GXDLMSObject target = settings?.Objects.FindByLN(type, logicalName);
                if (target != null)
                {
                    return target;
                }
                if (server != null)
                {
                    return server.NotifyFindObject(type, 0, logicalName);
                }
            }
            // A local caller can supply a direct object without a server object collection.
            return server == null ? action.Target : null;
        }

        private static object CopyParameter(object value, int remainingDepth)
        {
            if (remainingDepth == 0)
            {
                throw new ArgumentException("Script parameter nesting is too deep.");
            }
            if (value is Array array)
            {
                Array copy = (Array)array.Clone();
                if (copy is object[] items)
                {
                    for (int pos = 0; pos < items.Length; ++pos)
                    {
                        items[pos] = CopyParameter(items[pos], remainingDepth - 1);
                    }
                }
                return copy;
            }
            if (value is List<object> list)
            {
                List<object> copy = value is GXArray ? new GXArray() :
                    value is GXStructure ? new GXStructure() : new List<object>(list.Count);
                foreach (object item in list)
                {
                    copy.Add(CopyParameter(item, remainingDepth - 1));
                }
                return copy;
            }
            return value switch
            {
                GXDateTime dateTime => dateTime.CopyExact(),
                GXBitString bits => bits.Value == null ? new GXBitString() :
                    new GXBitString((byte[])bits.Value.Clone(), bits.PadBits),
                GXEnum enumeration => new GXEnum(enumeration.Value),
                GXDeltaInt8 delta => new GXDeltaInt8(delta.Value),
                GXDeltaInt16 delta => new GXDeltaInt16(delta.Value),
                GXDeltaInt32 delta => new GXDeltaInt32(delta.Value),
                GXDeltaUInt8 delta => new GXDeltaUInt8(delta.Value),
                GXDeltaUInt16 delta => new GXDeltaUInt16(delta.Value),
                GXDeltaUInt32 delta => new GXDeltaUInt32(delta.Value),
                _ => value
            };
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
            //Scripts
            if (all || !base.IsRead(2))
            {
                attributes.Add(2);
            }
            return attributes.ToArray();
        }

        /// <summary>
        /// Builds the request to invoke the execute action.
        /// <para>Executes given script.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="script">The script whose identifier selects the script to execute.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Execute(GXDLMSClient client, GXDLMSScript script)
        {
            return client.Method(this, 1, (UInt16)script.Id);
        }

        /// <summary>
        /// Builds the request to invoke the execute action.
        /// <para>Executes given script.</para>
        /// </summary>
        /// <remarks>
        /// <para>COSEM action 1. The returned frames must be sent to the device to execute the action.</para>
        /// </remarks>
        /// <param name="client">The DLMS client used to encode the action request.</param>
        /// <param name="scriptId">The identifier of the script to execute from the script table.</param>
        /// <returns>The encoded DLMS request frames to send to the device.</returns>
        public byte[][] Execute(GXDLMSClient client, UInt16 scriptId)
        {
            return client.Method(this, 1, scriptId);
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetNames()
        {
            return new string[] { Internal.GXCommon.GetLogicalNameString(), "Scripts" };
        }

        /// <inheritdoc />
        string[] IGXDLMSBase.GetMethodNames()
        {
            return new string[] { "Execute" };
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMaxSupportedVersion()
        {
            return 0;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetAttributeCount()
        {
            return 2;
        }

        /// <inheritdoc />
        int IGXDLMSBase.GetMethodCount()
        {
            return 1;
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
                return DataType.Array;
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
            if (e.Index == 2)
            {
                int cnt = Scripts.Count;
                GXByteBuffer data = new GXByteBuffer();
                data.SetUInt8((byte)DataType.Array);
                //Add count
                GXCommon.SetObjectCount(cnt, data);
                foreach (GXDLMSScript it in Scripts)
                {
                    data.SetUInt8((byte)DataType.Structure);
                    data.SetUInt8(2); //Count
                    GXCommon.SetData(settings, data, DataType.UInt16, it.Id); //Script_identifier:
                    data.SetUInt8((byte)DataType.Array);
                    data.SetUInt8((byte)it.Actions.Count); //Count
                    foreach (GXDLMSScriptAction a in it.Actions)
                    {
                        data.SetUInt8((byte)DataType.Structure);
                        //Count
                        data.SetUInt8(5);
                        //service_id
                        GXCommon.SetData(settings, data, DataType.Enum, a.Type);
                        if (a.Target == null)
                        {
#pragma warning disable CS0618
                            //class_id
                            GXCommon.SetData(settings, data, DataType.UInt16, a.ObjectType);
                            //logical_name
                            GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(a.LogicalName));
#pragma warning restore CS0618
                        }
                        else
                        {
                            //class_id
                            GXCommon.SetData(settings, data, DataType.UInt16, a.Target.ObjectType);
                            //logical_name
                            GXCommon.SetData(settings, data, DataType.OctetString, GXCommon.LogicalNameToBytes(a.Target.LogicalName));
                        }
                        //index
                        GXCommon.SetData(settings, data, DataType.Int8, a.Index);
                        //parameter
                        DataType tp = a.ParameterDataType;
                        if (tp == DataType.None)
                        {
                            tp = GXDLMSConverter.GetDLMSDataType(a.Parameter);
                        }
                        GXCommon.SetData(settings, data, tp, a.Parameter);
                    }
                }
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
                Scripts.Clear();
                //Fix Xemex bug here.
                //Xemex meters do not return array as they should be according standard.
                if (e.Value is IEnumerable<object>)
                {
                    List<object> arr, arr1;
                    if (e.Value is List<object>)
                    {
                        arr1 = (List<object>)e.Value;
                    }
                    else
                    {
                        arr1 = new List<object>((object[])e.Value);
                    }
                    if (arr1.Count != 0)
                    {
                        if (arr1[0] is IEnumerable<object>)
                        {
                            foreach (object tmp in (IEnumerable<object>)e.Value)
                            {
                                List<object> item;
                                if (tmp is List<object>)
                                {
                                    item = (List<object>)tmp;
                                }
                                else
                                {
                                    item = new List<object>((object[])tmp);
                                }
                                GXDLMSScript script = new GXDLMSScript();
                                script.Id = Convert.ToInt32(item[0]);
                                Scripts.Add(script);
                                foreach (object tmp2 in (IEnumerable<object>)item[1])
                                {
                                    if (tmp2 is List<object>)
                                    {
                                        arr = (List<object>)tmp2;
                                    }
                                    else
                                    {
                                        arr = new List<object>((object[])tmp2);
                                    }
                                    GXDLMSScriptAction it = new GXDLMSScriptAction();
                                    it.Type = (ScriptActionType)Convert.ToInt32(arr[0]);
                                    ObjectType ot = (ObjectType)Convert.ToInt32(arr[1]);
                                    String ln = GXCommon.ToLogicalName(arr[2]);
                                    it.Target = settings.Objects.FindByLN(ot, ln);
                                    if (it.Target == null)
                                    {
                                        it.Target = GXDLMSClient.CreateObject(ot);
                                        it.Target.LogicalName = ln;
                                    }
                                    it.Index = Convert.ToInt32(arr[3]);
                                    it.Parameter = arr[4];
                                    if (it.Parameter != null)
                                    {
                                        it.ParameterDataType = GXDLMSConverter.GetDLMSDataType(it.Parameter);
                                    }
                                    script.Actions.Add(it);
                                }
                            }
                        }
                        else //Read Xemex meter here.
                        {
                            GXDLMSScript script = new GXDLMSScript();
                            if (e.Value is List<object>)
                            {
                                arr1 = (List<object>)e.Value;
                            }
                            else
                            {
                                arr1 = new List<object>((object[])e.Value);
                            }

                            script.Id = Convert.ToInt32(arr1[0]);
                            Scripts.Add(script);
                            if (arr1[1] is List<object>)
                            {
                                arr = (List<object>)arr1[1];
                            }
                            else
                            {
                                arr = new List<object>((object[])arr1[1]);
                            }
                            GXDLMSScriptAction it = new GXDLMSScriptAction();
                            it.Type = (ScriptActionType)Convert.ToInt32(arr[0]);
                            ObjectType ot = (ObjectType)Convert.ToInt32(arr[1]);
                            String ln = GXCommon.ToLogicalName(arr[2]);
                            it.Target = settings.Objects.FindByLN(ot, ln);
                            if (it.Target == null)
                            {
#pragma warning disable CS0618
                                it.ObjectType = ot;
                                it.LogicalName = ln;
#pragma warning restore CS0618
                            }

                            it.Index = Convert.ToInt32(arr[3]);
                            it.Parameter = arr[4];
                            script.Actions.Add(it);
                        }
                    }
                }
            }
            else
            {
                e.Error = ErrorCode.ReadWriteDenied;
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Load(GXXmlReader reader)
        {
            Scripts.Clear();
            if (reader.IsStartElement("Scripts", true))
            {
                while (reader.IsStartElement("Script", true))
                {
                    GXDLMSScript it = new GXDLMSScript();
                    Scripts.Add(it);
                    it.Id = reader.ReadElementContentAsInt("ID");
                    if (reader.IsStartElement("Actions", true))
                    {
                        while (reader.IsStartElement("Action", true))
                        {
                            GXDLMSScriptAction a = new Objects.GXDLMSScriptAction();
                            a.Type = (ScriptActionType)reader.ReadElementContentAsInt("Type");
                            ObjectType ot = (ObjectType)reader.ReadElementContentAsInt("ObjectType");
                            string ln = reader.ReadElementContentAsString("LN");
                            a.Index = reader.ReadElementContentAsInt("Index");
                            a.Target = reader.Objects.FindByLN(ot, ln);
                            if (a.Target == null)
                            {
                                a.Target = GXDLMSClient.CreateObject(ot);
                                a.Target.LogicalName = ln;
                            }
                            a.ParameterDataType = (DataType)reader.ReadElementContentAsInt("ParameterDataType");
                            a.Parameter = reader.ReadElementContentAsString("Parameter", null);
                            if (a.ParameterDataType != DataType.None)
                            {
                                a.Parameter = GXDLMSConverter.ChangeType(a.Parameter, a.ParameterDataType, CultureInfo.InvariantCulture);
                            }
                            it.Actions.Add(a);
                        }
                        reader.ReadEndElement("Actions");
                    }
                }
                reader.ReadEndElement("Scripts");
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.Save(GXXmlWriter writer)
        {
            if (Scripts != null)
            {
                writer.WriteStartElement("Scripts");
                foreach (GXDLMSScript it in Scripts)
                {
                    writer.WriteStartElement("Script");
                    writer.WriteElementString("ID", it.Id.ToString());
                    writer.WriteStartElement("Actions");
                    foreach (GXDLMSScriptAction a in it.Actions)
                    {
                        writer.WriteStartElement("Action");
                        writer.WriteElementString("Type", ((int)a.Type).ToString());
                        if (a.Target == null)
                        {
                            writer.WriteElementString("ObjectType", (int)ObjectType.None);
                            writer.WriteElementString("LN", "0.0.0.0.0.0");
                            writer.WriteElementString("Index", "0");
                            writer.WriteElementString("ParameterDataType", (int)DataType.None);
                            writer.WriteElementString("Parameter", "");
                        }
                        else
                        {
                            writer.WriteElementString("ObjectType", (int)a.Target.ObjectType);
                            writer.WriteElementString("LN", a.Target.LogicalName);
                            writer.WriteElementString("Index", a.Index);
                            writer.WriteElementString("ParameterDataType", (int)a.ParameterDataType);
                            if (a.Parameter is byte[])
                            {
                                writer.WriteElementString("Parameter", GXCommon.ToHex((byte[])a.Parameter, false));
                            }
                            else
                            {
                                writer.WriteElementString("Parameter", Convert.ToString(a.Parameter));
                            }
                        }
                        writer.WriteEndElement();
                    }
                    writer.WriteEndElement();//Actions
                    writer.WriteEndElement();//Script
                }
                writer.WriteEndElement();//Scripts
            }
        }

        /// <inheritdoc />
        void IGXDLMSBase.PostLoad(GXXmlReader reader)
        {
        }

        #endregion
    }
}
