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
using Gurux.DLMS.Enums;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Describes an attribute write or method invocation performed by a COSEM script.
    /// </summary>
    public class GXDLMSScriptAction
    {
        /// <summary>
        /// Gets or sets the object on which the action operates.
        /// </summary>
        public GXDLMSObject Target
        {
            get;
            set;
        }

        /// <summary>
        /// Defines which action to be applied to the referenced object.
        /// </summary>
        public ScriptActionType Type
        {
            get;
            set;
        }

        /// <summary>
        /// Executed object type.
        /// </summary>
        [ObsoleteAttribute("Use Target.")]
        public ObjectType ObjectType
        {
            get;
            set;
        }

        /// <summary>
        /// Logical name of executed object.
        /// </summary>
        [ObsoleteAttribute("Use Target.")]
        public string LogicalName
        {
            get;
            set;
        }

        /// <summary>
        /// Defines which attribute of the selected object is affected;
        /// or which specific method is to be executed.
        /// </summary>
        public int Index
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the value to write or the argument passed to the invoked method.
        /// </summary>
        public Object Parameter
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the DLMS data type used to encode the action parameter.
        /// </summary>
        public DataType ParameterDataType
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            string tmp;
            if (Parameter is byte[])
            {
                tmp = BitConverter.ToString((byte[])Parameter).Replace("-", " ");
            }
            else
            {
                tmp = Convert.ToString(Parameter);
            }
            if (Target != null)
            {
                return Type.ToString() + " " + Target.ObjectType.ToString() + " " + Target.LogicalName + " " +
                       Index.ToString() + " " + tmp;
            }
#pragma warning disable CS0618
            return Type.ToString() + " " + ObjectType.ToString() + " " + LogicalName + " " +
                   Index.ToString() + " " + tmp;
#pragma warning restore CS0618
        }
    }
}
