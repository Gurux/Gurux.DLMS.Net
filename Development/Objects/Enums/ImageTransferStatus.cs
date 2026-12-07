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
    /// Reports the current image-transfer, verification or activation stage and its result. A successful transfer does not by itself mean the image has been activated.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum ImageTransferStatus
    {
        /// <summary>
        /// No image transfer has been initiated.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        NotInitiated = 0,

        /// <summary>
        /// Image transfer has been initiated; this state does not indicate that all image blocks have arrived.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        TransferInitiated,

        /// <summary>
        /// Verification of the transferred image has started and has not yet reported a result.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        VerificationInitiated,

        /// <summary>
        /// The transferred image passed verification and can proceed to activation according to the device's rules.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        VerificationSuccessful,

        /// <summary>
        /// The transferred image failed verification.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 4 (0x04).
        /// </remarks>
        VerificationFailed,

        /// <summary>
        /// Activation of the verified image has started and has not yet reported a result.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 5 (0x05).
        /// </remarks>
        ActivationInitiated,

        /// <summary>
        /// The device reports successful image activation.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 6 (0x06).
        /// </remarks>
        ActivationSuccessful,

        /// <summary>
        /// The device reports failed image activation.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 7 (0x07).
        /// </remarks>
        ActivationFailed  
    }
}
