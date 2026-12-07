//
// --------------------------------------------------------------------------
//  Gurux Ltd
// 
//
//
// Filename:        $HeadURL$
//
// Version:         $Revision$,
//                  $Date$
//                  $Author$
//
// Copyright (c) Gurux Ltd
//
//---------------------------------------------------------------------------
//
//  DESCRIPTION
//
// This file is a part of Gurux Device Framework.
//
// Gurux Device Framework is Open Source software; you can redistribute it
// and/or modify it under the terms of the GNU General Public License 
// as published by the Free Software Foundation; version 2 of the License.
// Gurux Device Framework is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of 
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE. 
// See the GNU General Public License for more details.
//
// More information of Gurux products: https://www.gurux.org
//
// This code is licensed under the GNU General Public License v2. 
// Full text may be retrieved at http://www.gnu.org/licenses/gpl-2.0.txt
//---------------------------------------------------------------------------

using System.Xml.Serialization;

namespace Gurux.DLMS.Objects.Enums
{
    /// <summary>
    /// Identifies the M-Bus device medium or meter category; the code is not a DLMS/COSEM class identifier.
    /// </summary>
    /// <remarks>
    /// Select one named value. Numeric values are protocol identifiers, not an ordering or a permission hierarchy.
    /// </remarks>
    public enum MBusDeviceType : byte
    {
        /// <summary>
        /// Reports an M-Bus device outside the listed meter categories.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 0 (0x00).
        /// </remarks>
        [XmlEnum("0")]
        Other,
        /// <summary>
        /// Reports the M-Bus medium or meter category as oil.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 1 (0x01).
        /// </remarks>
        [XmlEnum("1")]
        Oil,
        /// <summary>
        /// Reports the M-Bus medium or meter category as electricity.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 2 (0x02).
        /// </remarks>
        [XmlEnum("2")]
        Electricity,
        /// <summary>
        /// Reports the M-Bus medium or meter category as gas.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 3 (0x03).
        /// </remarks>
        [XmlEnum("3")]
        Gas,
        /// <summary>
        /// Reports the M-Bus medium or meter category as heat.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 4 (0x04).
        /// </remarks>
        [XmlEnum("4")]
        Heat,
        /// <summary>
        /// Reports the M-Bus medium or meter category as steam.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 5 (0x05).
        /// </remarks>
        [XmlEnum("5")]
        Steam,
        /// <summary>
        /// Reports the M-Bus medium or meter category as hot water.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 6 (0x06).
        /// </remarks>
        [XmlEnum("6")]
        HotWater,
        /// <summary>
        /// Reports the M-Bus medium or meter category as water.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 7 (0x07).
        /// </remarks>
        [XmlEnum("7")]
        Water,
        /// <summary>
        /// Reports the M-Bus medium or meter category as heat cost allocator.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 8 (0x08).
        /// </remarks>
        [XmlEnum("8")]
        HeatCostAllocator,
        /// <summary>
        /// Reserved medium code; no meter category is assigned.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 9 (0x09).
        /// </remarks>
        [XmlEnum("9")]
        Reserved,
        /// <summary>
        /// Reports the M-Bus medium or meter category as gas mode 2.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 10 (0x0A).
        /// </remarks>
        [XmlEnum("10")]
        GasMode2,
        /// <summary>
        /// Reports the M-Bus medium or meter category as heat mode 2.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 11 (0x0B).
        /// </remarks>
        [XmlEnum("11")]
        HeatMode2,
        /// <summary>
        /// Reports the M-Bus medium or meter category as hot water mode 2.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 12 (0x0C).
        /// </remarks>
        [XmlEnum("12")]
        HotWaterMode2,
        /// <summary>
        /// Reports the M-Bus medium or meter category as water mode 2.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 13 (0x0D).
        /// </remarks>
        [XmlEnum("13")]
        WaterMode2,
        /// <summary>
        /// Reports the M-Bus medium or meter category as heat cost allocator mode 2.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 14 (0x0E).
        /// </remarks>
        [XmlEnum("14")]
        HeatCostAllocatorMode2,
        /// <summary>
        /// Reserved medium code; no meter category is assigned.
        /// </summary>
        /// <remarks>
        /// COSEM enumeration code: 15 (0x0F).
        /// </remarks>
        [XmlEnum("15")]
        Reserved2
    }
}
