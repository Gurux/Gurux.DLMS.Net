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

    /// <summary>Identifies the device joining state, connection history and join failure status.</summary>
    public enum LoRaWanState
    {

        /// <summary>Has not connected to the network.</summary>
        NotConnected = 0,

        /// <summary>Is attempting the network join procedure.</summary>
        Joining = 1,

        /// <summary>Is disconnected after at least one successful connection.</summary>
        PreviouslyConnected = 2,

        /// <summary>Has successfully joined the network.</summary>
        Connected = 3,

        /// <summary>Failed the network join procedure.</summary>
        JoinError = 4
    }
}
