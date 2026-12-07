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

namespace Gurux.DLMS.Objects.Enums
{
    /// <summary>
    /// Identifies the kind of PPP Link Control Protocol option; its data field supplies the selected option parameters.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum PppSetupLcpOptionType
    {
        /// <summary>
        /// The option data specifies the maximum receive unit supported by the link.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        MaxRecUnit = 1,

        /// <summary>
        /// The option data identifies control characters that must be escaped on an asynchronous link.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        AsyncControlCharMap = 2,

        /// <summary>
        /// The option data selects the PPP authentication protocol and any protocol-specific parameters.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        AuthProtocol = 3,

        /// <summary>
        /// The option data supplies a magic number used to detect a looped-back link.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 5 (0x05).
        /// </remarks>
        MagicNumber = 5,

        /// <summary>
        /// Negotiates compression of the PPP protocol field.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 7 (0x07).
        /// </remarks>
        ProtocolFieldCompression = 7,

        /// <summary>
        /// Negotiates compression of the PPP address and control fields.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 8 (0x08).
        /// </remarks>
        AddressAndCtrCompression = 8,

        /// <summary>
        /// Negotiates an alternative frame check sequence.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 9 (0x09).
        /// </remarks>
        FCSAlternatives = 9,

        /// <summary>
        /// The option data selects how a callback destination is determined.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 13 (0x0D).
        /// </remarks>
        Callback = 13
    }
}
