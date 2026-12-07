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

namespace Gurux.DLMS.Objects
{ 
    /// <summary>
    /// Activity Calendar's Day Profile Action is defined on the standard.
    /// </summary>
    public class GXDLMSDayProfileAction
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDayProfileAction" /> class.
        /// </summary>
        public GXDLMSDayProfileAction()
        {

        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSDayProfileAction" /> class.
        /// </summary>
        /// <param name="startTime">The time of day at which to execute the script.</param>
        /// <param name="scriptLogicalName">The logical name of the Script table object containing the action.</param>
        /// <param name="scriptSelector">The identifier of the script to execute in the Script table.</param>
        public GXDLMSDayProfileAction(GXTime startTime, string scriptLogicalName, UInt16 scriptSelector)
        {
            StartTime = startTime;
            ScriptLogicalName = scriptLogicalName;
            ScriptSelector = scriptSelector;
        }

        /// <summary>
        /// Defines the time when the script is to be executed.
        /// </summary>
        public GXTime StartTime
        {
            get;
            set;
        }

        /// <summary>
        /// Defines the logical name of the “Script table” object;
        /// </summary>
        public string ScriptLogicalName
        {
            get;
            set;
        }

        /// <summary>
        /// Defines the script_identifier of the script to be executed.
        /// </summary>
        public UInt16 ScriptSelector
        {
            get;
            set;
        }

        /// <inheritdoc />
        public override string ToString()
        {
            return StartTime.ToString() + " " + ScriptLogicalName + " " + ScriptSelector;
        }
    }
}
