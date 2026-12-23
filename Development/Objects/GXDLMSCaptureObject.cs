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

using System.Collections.Generic;

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Identifies the attribute and optional data element to capture from a COSEM object.
    /// </summary>
    public class GXDLMSCaptureObject
    {
        /// <summary>
        /// Gets or sets the one-based index of the attribute to capture.
        /// </summary>
        public int AttributeIndex
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the data-element index within the captured attribute; zero selects the whole attribute.
        /// </summary>
        public int DataIndex
        {
            get;
            set;
        }

        /// <summary>
        /// Restriction element for compact or push data.
        /// </summary>
        public GXDLMSRestriction Restriction
        {
            get;
            set;
        }

        /// <summary>
        /// Push data columns.
        /// </summary>
        public List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>> Columns
        {
            get;
            set;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCaptureObject" /> class.
        /// </summary>
        public GXDLMSCaptureObject()
        {
            Restriction = new GXDLMSRestriction();
            Columns = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCaptureObject" /> class.
        /// </summary>
        /// <param name="attributeIndex">Attribute index.</param>
        /// <param name="dataIndex">Data-element index; zero selects the whole attribute.</param>
        public GXDLMSCaptureObject(int attributeIndex, int dataIndex)
        {
            AttributeIndex = attributeIndex;
            DataIndex = dataIndex;
            Restriction = new GXDLMSRestriction();
            Columns = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GXDLMSCaptureObject" /> class.
        /// </summary>
        /// <param name="attributeIndex">Attribute index.</param>
        /// <param name="dataIndex">Data-element index; zero selects the whole attribute.</param>
        /// <param name="restriction">Currently ignored; the constructor initializes a new restriction.</param>
        public GXDLMSCaptureObject(int attributeIndex, int dataIndex, GXDLMSRestriction restriction)
        {
            AttributeIndex = attributeIndex;
            DataIndex = dataIndex;
            Restriction = restriction;
            Restriction = new GXDLMSRestriction();
            Columns = new List<GXKeyValuePair<GXDLMSObject, GXDLMSCaptureObject>>();
        }
    }
}
