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

namespace Gurux.DLMS.Objects
{
    /// <summary>
    /// Defines attribute access, method invocation and XML persistence for COSEM objects.
    /// </summary>
    public interface IGXDLMSBase
    {
        /// <summary>
        /// Returns the one-based indices of the attributes that should be read.
        /// </summary>
        /// <remarks>
        /// Implementations can omit attributes that are already read or unavailable when all is false.
        /// </remarks>
        /// <param name="all">Whether to include attributes that have already been read.</param>
        /// <returns>Collection of attributes to read.</returns>
        int[] GetAttributeIndexToRead(bool all);

        /// <summary>
        /// Returns the number of attributes supported by this object version.
        /// </summary>
        /// <returns>Count of attributes.</returns>
        int GetAttributeCount();

        /// <summary>
        /// Returns the number of methods supported by this object version.
        /// </summary>
        /// <returns>The number of COSEM methods.</returns>
        int GetMethodCount();

        /// <summary>
        /// Returns the DLMS data type of the selected attribute.
        /// </summary>
        /// <param name="index">The one-based attribute index.</param>
        /// <returns>The DLMS data type of the attribute.</returns>
        DataType GetDataType(int index);

        /// <summary>
        /// Returns attribute names in attribute-index order.
        /// </summary>
        /// <returns>Attribute names in attribute-index order.</returns>
        string[] GetNames();

        /// <summary>
        /// Returns method names in method-index order.
        /// </summary>
        /// <returns>Method names in method-index order.</returns>
        string[] GetMethodNames();

        /// <summary>
        /// Returns the protocol representation of the attribute selected by the event arguments.
        /// </summary>
        /// <remarks>
        /// Implementations can convert between the local representation and the protocol representation, such as applying a register scaler.
        /// </remarks>
        /// <param name="settings">DLMS settings.</param>
        /// <param name="e">The read arguments, including the one-based attribute index and any selective-access parameters; Error receives the access result.</param>
        /// <returns>The attribute value, or null when the attribute cannot be read or has no value.</returns>
        Object GetValue(GXDLMSSettings settings, ValueEventArgs e);

        /// <summary>
        /// Updates the attribute selected by the event arguments from its protocol representation.
        /// </summary>
        /// <remarks>
        /// Implementations can convert between the local representation and the protocol representation, such as applying a register scaler.
        /// </remarks>
        /// <param name="settings">DLMS settings.</param>
        /// <param name="e">The write arguments, including the one-based attribute index and decoded Value; Error receives the access result.</param>
        void SetValue(GXDLMSSettings settings, ValueEventArgs e);

        /// <summary>
        /// Invokes the COSEM method identified by the event arguments.
        /// </summary>
        /// <param name="settings">DLMS settings.</param>
        /// <param name="e">The action arguments: Index selects the one-based COSEM action, Parameters contains its decoded arguments, and Error receives the invocation result.</param>
        /// <returns>The encoded method response, or null when no response data is returned.</returns>
        byte[] Invoke(GXDLMSSettings settings, ValueEventArgs e);

        /// <summary>
        /// Load object content from XML.
        /// </summary>
        /// <param name="reader">XML reader.</param>
        void Load(GXXmlReader reader);

        /// <summary>
        /// Save object content to XML.
        /// </summary>
        /// <param name="writer">XML writer.</param>
        void Save(GXXmlWriter writer);

        /// <summary>
        /// Resolves object references and performs other initialization after XML loading.
        /// </summary>
        /// <param name="reader">XML reader.</param>
        void PostLoad(GXXmlReader reader);

        /// <summary>
        /// Returns the highest COSEM interface-class version supported by this implementation.
        /// </summary>
        /// <returns>The highest supported interface-class version.</returns>
        int GetMaxSupportedVersion();
    }
}
