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
using System.Text;
using System.Xml.Serialization;
using Gurux.DLMS.Enums;
using Gurux.DLMS.Internal;
using Gurux.DLMS.Objects.Enums;

namespace Gurux.DLMS.Objects
{  
    /// <summary>
    ///  Online help:<br/>
    ///  https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
    /// </summary>
    public class GXUnitCharge
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="GXUnitCharge" /> class.
        /// </summary>
        public GXUnitCharge()
        {
            ChargePerUnitScaling = new GXChargePerUnitScaling();
            Commodity = new GXCommodity();
        }

        /// <summary>
        /// Charge per unit scaling.
        /// </summary>
        /// <remarks>
        ///  Online help:<br/>
        ///  https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// </remarks>
        public GXChargePerUnitScaling ChargePerUnitScaling
        {
            get;
            set;
        }

        /// <summary>
        /// Gets or sets the object attribute that measures the commodity billed by this unit charge.
        /// </summary>
        /// <remarks>
        ///  Online help:<br/>
        ///  https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// </remarks>
        public GXCommodity Commodity
        {
            get;
            set;
        }

        /// <summary>
        /// Charge tables.
        /// </summary>
        /// <remarks>
        ///  Online help:<br/>
        ///  https://www.gurux.fi/Gurux.DLMS.Objects.GXDLMSCharge
        /// </remarks>
        public GXChargeTable[] ChargeTables
        {
            get;
            set;
        }
    }   
}
