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

using Gurux.DLMS.Enums;

namespace Gurux.DLMS
{
    /// <summary>
    /// Tracks the data type, element count and completion state while decoding a DLMS value.
    /// </summary>
    class GXDataInfo
    {
        ///<summary>
        /// Gets or sets the current collection element index while decoding an array or structure.
        /// </summary>
        public int Index
        {
            get;
            internal set;
        }

        ///<summary>
        /// Gets or sets the number of elements expected in the decoded collection.
        /// </summary>
        public int Count
        {
            get;
            internal set;
        }

        ///<summary>
        /// Gets or sets the DLMS data type being decoded.
        /// </summary>
        public DataType Type
        {
            get;
            internal set;
        }

        ///<summary>
        /// Gets or sets whether enough bytes were available to decode the current value completely.
        /// </summary>
        public bool Complete
        {
            get;
            internal set;
        }

        /// <summary>
        /// Gets or sets the XML output used while decoding the value.
        /// </summary>
        public GXDLMSTranslatorStructure xml
        {
            get;
            internal set;
        }

        /// <summary>
        /// Clear settings.
        /// </summary>
        public virtual void Clear()
        {
            Index = 0;
            Count = 0;
            Type = DataType.None;
            Complete = true;
        }
    }
}
